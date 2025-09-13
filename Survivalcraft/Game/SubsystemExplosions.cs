using System;
using System.Collections.Generic;
using Engine;
using Game.NetWork;
using Game.NetWork.Packages;
using Game.Server.Event;
using GameEntitySystem;
using TemplatesDatabase;

namespace Game
{
	// Token: 0x020001CB RID: 459
	public class SubsystemExplosions : Subsystem, IUpdateable
	{
		// Token: 0x17000095 RID: 149
		// (get) Token: 0x06000D4D RID: 3405 RVA: 0x00083EB4 File Offset: 0x000820B4
		public UpdateOrder UpdateOrder
		{
			get
			{
				return UpdateOrder.Default;
			}
		}

		// Token: 0x06000D4E RID: 3406 RVA: 0x00083EB7 File Offset: 0x000820B7
		public virtual bool TryExplodeBlock(int x, int y, int z, int value, PlayerData miner = null)
		{
			return CommonLib.WorkType != WorkType.Client && this.TryNetExplodeBlock(x, y, z, value, miner);
		}

		// Token: 0x06000D4F RID: 3407 RVA: 0x00083ED0 File Offset: 0x000820D0
		public virtual bool TryNetExplodeBlock(int x, int y, int z, int value, PlayerData miner = null)
		{
			int num = Terrain.ExtractContents(value);
			Block obj = BlocksManager.Blocks[num];
			float explosionPressure = obj.GetExplosionPressure(value);
			bool explosionIncendiary = obj.GetExplosionIncendiary(value);
			if (explosionPressure > 0f)
			{
				this.AddExplosion(x, y, z, explosionPressure, explosionIncendiary, false, miner);
				return true;
			}
			return false;
		}

		// Token: 0x06000D50 RID: 3408 RVA: 0x00083F18 File Offset: 0x00082118
		public virtual void AddExplosion(int x, int y, int z, float pressure, bool isIncendiary, bool noExplosionSound, PlayerData miner = null)
		{
			if (CommonLib.WorkType == WorkType.Client)
			{
				return;
			}
			ExplodeEventManager.Explode(x, y, z, ref pressure, isIncendiary, noExplosionSound, miner);
			if (pressure > 0f)
			{
				this.m_queuedExplosions.Add(new SubsystemExplosions.ExplosionData
				{
					X = x,
					Y = y,
					Z = z,
					Pressure = pressure,
					IsIncendiary = isIncendiary,
					NoExplosionSound = noExplosionSound,
					Miner = miner
				});
			}
		}

		// Token: 0x06000D51 RID: 3409 RVA: 0x00083F98 File Offset: 0x00082198
		public virtual void Update(float dt)
		{
			if (this.m_queuedExplosions.Count <= 0)
			{
				return;
			}
			int x = this.m_queuedExplosions[0].X;
			int y = this.m_queuedExplosions[0].Y;
			int z = this.m_queuedExplosions[0].Z;
			this.m_pressureByPoint = new SubsystemExplosions.SparseSpatialArray<float>(x, y, z, 0f);
			this.m_surroundingPressureByPoint = new SubsystemExplosions.SparseSpatialArray<SubsystemExplosions.SurroundingPressurePoint>(x, y, z, new SubsystemExplosions.SurroundingPressurePoint
			{
				IsIncendiary = false,
				Pressure = 0f
			});
			this.m_projectilesCount = 0;
			this.m_generatedProjectiles.Clear();
			bool flag = false;
			int num = 0;
			while (num < this.m_queuedExplosions.Count)
			{
				SubsystemExplosions.ExplosionData explosionData = this.m_queuedExplosions[num];
				if (MathUtils.Abs(explosionData.X - x) <= 4 && MathUtils.Abs(explosionData.Y - y) <= 4 && MathUtils.Abs(explosionData.Z - z) <= 4)
				{
					this.m_queuedExplosions.RemoveAt(num);
					this.SimulateExplosion(explosionData.X, explosionData.Y, explosionData.Z, explosionData.Pressure, explosionData.IsIncendiary, explosionData.Miner);
					flag |= !explosionData.NoExplosionSound;
				}
				else
				{
					num++;
				}
			}
			this.PostprocessExplosions(flag);
			if (!this.ShowExplosionPressure)
			{
				this.m_pressureByPoint = null;
				this.m_surroundingPressureByPoint = null;
			}
			if (CommonLib.WorkType != WorkType.Client)
			{
				CommonLib.Net.QueuePackage(new ExplosionsPackage(this.m_explosionCells));
				this.m_explosionCells.Clear();
			}
		}

		// Token: 0x06000D52 RID: 3410 RVA: 0x00084130 File Offset: 0x00082330
		public override void Load(ValuesDictionary valuesDictionary)
		{
			this.m_subsystemAudio = base.Project.FindSubsystem<SubsystemAudio>(true);
			this.m_subsystemParticles = base.Project.FindSubsystem<SubsystemParticles>(true);
			this.m_subsystemTerrain = base.Project.FindSubsystem<SubsystemTerrain>(true);
			this.m_subsystemNoise = base.Project.FindSubsystem<SubsystemNoise>(true);
			this.m_subsystemBodies = base.Project.FindSubsystem<SubsystemBodies>(true);
			this.m_subsystemPickables = base.Project.FindSubsystem<SubsystemPickables>(true);
			this.m_subsystemProjectiles = base.Project.FindSubsystem<SubsystemProjectiles>(true);
			this.m_subsystemBlockBehaviors = base.Project.FindSubsystem<SubsystemBlockBehaviors>(true);
			this.m_subsystemFireBlockBehavior = base.Project.FindSubsystem<SubsystemFireBlockBehavior>(true);
			this.m_explosionParticleSystem = new ExplosionParticleSystem();
			this.m_subsystemParticles.AddParticleSystem(this.m_explosionParticleSystem);
		}

		// Token: 0x06000D53 RID: 3411 RVA: 0x000841FC File Offset: 0x000823FC
		public virtual void SimulateExplosion(int x, int y, int z, float pressure, bool isIncendiary, PlayerData miner = null)
		{
			int explosionPointValue = this.m_subsystemTerrain.Terrain.GetCellValue(x, y, z);
			float num = MathUtils.Max(0.13f * MathUtils.Pow(pressure, 0.5f), 1f);
			this.m_subsystemTerrain.ChangeCell(x, y, z, 0, true, null);
			SubsystemExplosions.SparseSpatialArray<bool> processed = new SubsystemExplosions.SparseSpatialArray<bool>(x, y, z, true);
			List<SubsystemExplosions.ProcessPoint> list = new List<SubsystemExplosions.ProcessPoint>();
			List<SubsystemExplosions.ProcessPoint> list2 = new List<SubsystemExplosions.ProcessPoint>();
			List<SubsystemExplosions.ProcessPoint> list3 = new List<SubsystemExplosions.ProcessPoint>();
			this.TryAddPoint(x, y, z, -1, pressure, isIncendiary, list, processed, miner);
			int num2 = 0;
			int num3 = 0;
			if (Terrain.ExtractContents(explosionPointValue) != 0)
			{
				ModsManager.HookAction("OnBlockExploded", delegate(ModLoader loader)
				{
					loader.OnBlockExploded(this.m_subsystemTerrain, x, y, z, explosionPointValue);
					return false;
				});
			}
			while (list.Count > 0 || list2.Count > 0)
			{
				num2 += list.Count;
				num3++;
				float num4 = 5f * (float)MathUtils.Max(num3 - 7, 0);
				float num5 = pressure / (MathUtils.Pow((float)num2, 0.66f) + num4);
				if (num5 >= num)
				{
					foreach (SubsystemExplosions.ProcessPoint item in list)
					{
						float num6 = this.m_pressureByPoint.Get(item.X, item.Y, item.Z);
						float num7 = num5 + num6;
						this.m_pressureByPoint.Set(item.X, item.Y, item.Z, num7);
						if (item.Axis == 0)
						{
							this.TryAddPoint(item.X - 1, item.Y, item.Z, 0, num7, isIncendiary, list3, processed, miner);
							this.TryAddPoint(item.X + 1, item.Y, item.Z, 0, num7, isIncendiary, list3, processed, miner);
							this.TryAddPoint(item.X, item.Y - 1, item.Z, -1, num7, isIncendiary, list2, processed, miner);
							this.TryAddPoint(item.X, item.Y + 1, item.Z, -1, num7, isIncendiary, list2, processed, miner);
							this.TryAddPoint(item.X, item.Y, item.Z - 1, -1, num7, isIncendiary, list2, processed, miner);
							this.TryAddPoint(item.X, item.Y, item.Z + 1, -1, num7, isIncendiary, list2, processed, miner);
						}
						else if (item.Axis == 1)
						{
							this.TryAddPoint(item.X - 1, item.Y, item.Z, -1, num7, isIncendiary, list2, processed, miner);
							this.TryAddPoint(item.X + 1, item.Y, item.Z, -1, num7, isIncendiary, list2, processed, miner);
							this.TryAddPoint(item.X, item.Y - 1, item.Z, 1, num7, isIncendiary, list3, processed, miner);
							this.TryAddPoint(item.X, item.Y + 1, item.Z, 1, num7, isIncendiary, list3, processed, miner);
							this.TryAddPoint(item.X, item.Y, item.Z - 1, -1, num7, isIncendiary, list2, processed, miner);
							this.TryAddPoint(item.X, item.Y, item.Z + 1, -1, num7, isIncendiary, list2, processed, miner);
						}
						else if (item.Axis == 2)
						{
							this.TryAddPoint(item.X - 1, item.Y, item.Z, -1, num7, isIncendiary, list2, processed, miner);
							this.TryAddPoint(item.X + 1, item.Y, item.Z, -1, num7, isIncendiary, list2, processed, miner);
							this.TryAddPoint(item.X, item.Y - 1, item.Z, -1, num7, isIncendiary, list2, processed, miner);
							this.TryAddPoint(item.X, item.Y + 1, item.Z, -1, num7, isIncendiary, list2, processed, miner);
							this.TryAddPoint(item.X, item.Y, item.Z - 1, 2, num7, isIncendiary, list3, processed, miner);
							this.TryAddPoint(item.X, item.Y, item.Z + 1, 2, num7, isIncendiary, list3, processed, miner);
						}
						else
						{
							this.TryAddPoint(item.X - 1, item.Y, item.Z, 0, num7, isIncendiary, list3, processed, miner);
							this.TryAddPoint(item.X + 1, item.Y, item.Z, 0, num7, isIncendiary, list3, processed, miner);
							this.TryAddPoint(item.X, item.Y - 1, item.Z, 1, num7, isIncendiary, list3, processed, miner);
							this.TryAddPoint(item.X, item.Y + 1, item.Z, 1, num7, isIncendiary, list3, processed, miner);
							this.TryAddPoint(item.X, item.Y, item.Z - 1, 2, num7, isIncendiary, list3, processed, miner);
							this.TryAddPoint(item.X, item.Y, item.Z + 1, 2, num7, isIncendiary, list3, processed, miner);
						}
					}
				}
				List<SubsystemExplosions.ProcessPoint> list4 = list;
				list4.Clear();
				list = list2;
				list2 = list3;
				list3 = list4;
			}
		}

		// Token: 0x06000D54 RID: 3412 RVA: 0x000847F4 File Offset: 0x000829F4
		public virtual void TryAddPoint(int x, int y, int z, int axis, float currentPressure, bool isIncendiary, List<SubsystemExplosions.ProcessPoint> toProcess, SubsystemExplosions.SparseSpatialArray<bool> processed, PlayerData playerData = null)
		{
			Territoriy territoriy;
			if (SubsystemBedrockBlockBehavior.CheckIsInTerritoriy(x, z, out territoriy) && (playerData == null || !SubsystemBedrockBlockBehavior.AllowPlayerAction(playerData.ComponentPlayer, territoriy)))
			{
				if (playerData != null)
				{
					ComponentPlayer componentPlayer = playerData.ComponentPlayer;
					if (componentPlayer == null)
					{
						return;
					}
					componentPlayer.ComponentGui.DisplaySmallMessage(LanguageControl.Get(base.GetType().Name, 1), Color.Yellow, false, true);
				}
				return;
			}
			if (processed.Get(x, y, z))
			{
				return;
			}
			int cellValue = this.m_subsystemTerrain.Terrain.GetCellValue(x, y, z);
			int num = Terrain.ExtractContents(cellValue);
			if (num != 0)
			{
				int num2 = (int)(MathUtils.Hash((uint)(x + 913 * y + 217546 * z)) % 100U);
				float num3 = MathUtils.Lerp(1f, 2f, (float)num2 / 100f);
				if (num2 % 8 == 0)
				{
					num3 *= 3f;
				}
				Block block = BlocksManager.Blocks[num];
				float num4 = this.m_pressureByPoint.Get(x - 1, y, z) + this.m_pressureByPoint.Get(x + 1, y, z) + this.m_pressureByPoint.Get(x, y - 1, z) + this.m_pressureByPoint.Get(x, y + 1, z) + this.m_pressureByPoint.Get(x, y, z - 1) + this.m_pressureByPoint.Get(x, y, z + 1);
				float num5 = MathUtils.Max(block.ExplosionResilience * num3, 1f);
				float num6 = num4 / num5;
				if (num6 > 1f)
				{
					int newValue = Terrain.MakeBlockValue(0);
					SubsystemTerrain subsystemTerrain = this.m_subsystemTerrain;
					int toolLevel = 0;
					int x2 = x;
					int y2 = y;
					int z2 = z;
					int newValue2 = newValue;
					bool noDrop = true;
					bool noParticleSystem = true;
					ComponentMiner miner;
					if (playerData == null)
					{
						miner = null;
					}
					else
					{
						ComponentPlayer componentPlayer2 = playerData.ComponentPlayer;
						miner = ((componentPlayer2 != null) ? componentPlayer2.ComponentMiner : null);
					}
					subsystemTerrain.DestroyCell(toolLevel, x2, y2, z2, newValue2, noDrop, noParticleSystem, miner);
					bool flag = false;
					float probability = (num6 > 5f) ? 0.95f : 0.75f;
					if (SubsystemExplosions.m_random.Bool(probability))
					{
						flag = this.TryNetExplodeBlock(x, y, z, cellValue, null);
					}
					if (!flag)
					{
						Vector3 impulse;
						float num11;
						this.CalculateImpulseAndDamage(new Vector3((float)x + 0.5f, (float)y + 0.5f, (float)z + 0.5f), 60f, new float?(2f * num4), out impulse, out num11);
						bool flag2 = false;
						List<BlockDropValue> list = new List<BlockDropValue>();
						bool flag3;
						block.GetDropValues(this.m_subsystemTerrain, cellValue, newValue, 0, list, out flag3);
						ModsManager.HookAction("OnBlockExploded", delegate(ModLoader loader)
						{
							loader.OnBlockExploded(this.m_subsystemTerrain, x, y, z, cellValue);
							return false;
						});
						if (list.Count == 0)
						{
							list.Add(new BlockDropValue
							{
								Value = cellValue,
								Count = 1
							});
							flag2 = true;
						}
						foreach (BlockDropValue item in list)
						{
							int num7 = Terrain.ExtractContents(item.Value);
							Block block2 = BlocksManager.Blocks[num7];
							if (!(BlocksManager.Blocks[num7] is FluidBlock))
							{
								float num8 = (this.m_projectilesCount < 40 || block2.IsExplosionTransparent) ? 1f : ((this.m_projectilesCount < 60) ? 0.5f : ((this.m_projectilesCount >= 80) ? 0.125f : 0.25f));
								if (SubsystemExplosions.m_random.Float(0f, 1f) < num8)
								{
									Vector3 velocity = impulse + SubsystemExplosions.m_random.Vector3(0.05f * impulse.Length());
									if (this.m_projectilesCount >= 1)
									{
										velocity *= SubsystemExplosions.m_random.Float(0.5f, 1f);
										velocity += SubsystemExplosions.m_random.Vector3(0.2f * velocity.Length());
									}
									float num9 = flag2 ? 0f : (block2.IsExplosionTransparent ? 1f : MathUtils.Lerp(1f, 0f, (float)this.m_projectilesCount / 25f));
									Projectile projectile = this.m_subsystemProjectiles.AddProjectile(item.Value, new Vector3((float)x + 0.5f, (float)y + 0.5f, (float)z + 0.5f), velocity, SubsystemExplosions.m_random.Vector3(0f, 20f), null);
									projectile.ProjectileStoppedAction = ((SubsystemExplosions.m_random.Float(0f, 1f) >= num9) ? ProjectileStoppedAction.Disappear : ProjectileStoppedAction.TurnIntoPickable);
									if (SubsystemExplosions.m_random.Float(0f, 1f) < 0.5f && this.m_projectilesCount < 35)
									{
										float num10 = (num4 > 60f) ? SubsystemExplosions.m_random.Float(3f, 7f) : SubsystemExplosions.m_random.Float(1f, 3f);
										if (isIncendiary)
										{
											num10 += 10f;
										}
										this.m_subsystemProjectiles.AddTrail(projectile, Vector3.Zero, new SmokeTrailParticleSystem(15, SubsystemExplosions.m_random.Float(0.75f, 1.5f), num10, isIncendiary ? new Color(255, 140, 192) : Color.White));
										projectile.IsIncendiary = isIncendiary;
									}
									this.m_generatedProjectiles.Add(projectile, true);
									this.m_projectilesCount++;
								}
							}
						}
					}
				}
			}
			toProcess.Add(new SubsystemExplosions.ProcessPoint
			{
				X = x,
				Y = y,
				Z = z,
				Axis = axis
			});
			processed.Set(x, y, z, true);
		}

		// Token: 0x06000D55 RID: 3413 RVA: 0x00084E8C File Offset: 0x0008308C
		public virtual void PostprocessExplosions(bool playExplosionSound)
		{
			Point3 point = Point3.Zero;
			float num = float.MaxValue;
			float num2 = 0f;
			foreach (KeyValuePair<Point3, float> item in this.m_pressureByPoint.ToDictionary())
			{
				num2 += item.Value;
				float num3 = this.m_subsystemAudio.CalculateListenerDistance(new Vector3(item.Key));
				if (num3 < num)
				{
					num = num3;
					point = item.Key;
				}
				float num4 = 0.001f * MathUtils.Pow(num2, 0.5f);
				float num5 = MathUtils.Saturate(item.Value / 15f - num4) * SubsystemExplosions.m_random.Float(0.2f, 1f);
				if (num5 > 0.1f)
				{
					if (CommonLib.WorkType == WorkType.Server)
					{
						Point2 chunk = new Point2(item.Key.X >> 4, item.Key.Z >> 4);
						if (!this.m_explosionCells.ContainsKey(chunk))
						{
							this.m_explosionCells.Add(chunk, new List<ValueTuple<Point3, float>>());
						}
						this.m_explosionCells[chunk].Add(new ValueTuple<Point3, float>(item.Key, num5));
					}
					this.m_explosionParticleSystem.SetExplosionCell(item.Key, num5);
				}
			}
			foreach (KeyValuePair<Point3, SubsystemExplosions.SurroundingPressurePoint> item2 in this.m_surroundingPressureByPoint.ToDictionary())
			{
				int cellValue = this.m_subsystemTerrain.Terrain.GetCellValue(item2.Key.X, item2.Key.Y, item2.Key.Z);
				int num6 = Terrain.ExtractContents(cellValue);
				SubsystemBlockBehavior[] blockBehaviors = this.m_subsystemBlockBehaviors.GetBlockBehaviors(num6, null, null);
				if (blockBehaviors.Length != 0)
				{
					for (int i = 0; i < blockBehaviors.Length; i++)
					{
						blockBehaviors[i].OnExplosion(cellValue, item2.Key.X, item2.Key.Y, item2.Key.Z, item2.Value.Pressure);
					}
				}
				float probability = item2.Value.IsIncendiary ? 0.5f : 0.2f;
				Block block = BlocksManager.Blocks[num6];
				if (block.FireDuration > 0f && item2.Value.Pressure / block.ExplosionResilience > 0.2f && SubsystemExplosions.m_random.Bool(probability))
				{
					float f = item2.Value.IsIncendiary ? 1f : 0.3f;
					this.m_subsystemFireBlockBehavior.SetCellOnFire(item2.Key.X, item2.Key.Y, item2.Key.Z, f, null);
				}
			}
			foreach (ComponentBody body in this.m_subsystemBodies.Bodies)
			{
				Vector3 impulse;
				float damage;
				this.CalculateImpulseAndDamage(body, null, out impulse, out damage);
				impulse *= SubsystemExplosions.m_random.Float(0.5f, 1.5f);
				damage *= SubsystemExplosions.m_random.Float(0.5f, 1.5f);
				body.ApplyImpulse(impulse);
				ComponentHealth componentHealth = body.Entity.FindComponent<ComponentHealth>();
				if (componentHealth != null)
				{
					componentHealth.Injure(damage, null, false, LanguageControl.Get(base.GetType().Name, 0));
				}
				ComponentDamage componentDamage = body.Entity.FindComponent<ComponentDamage>();
				if (componentDamage != null)
				{
					componentDamage.Damage(damage);
				}
				ComponentOnFire componentOnFire = body.Entity.FindComponent<ComponentOnFire>();
				if (componentOnFire != null && SubsystemExplosions.m_random.Float(0f, 1f) < MathUtils.Min(damage - 0.1f, 0.5f))
				{
					float duration = SubsystemExplosions.m_random.Float(6f, 8f);
					componentOnFire.SetOnFire(null, duration);
				}
			}
			foreach (Pickable pickable in this.m_subsystemPickables.Pickables)
			{
				Block block2 = BlocksManager.Blocks[Terrain.ExtractContents(pickable.Value)];
				Vector3 impulse2;
				float damage2;
				this.CalculateImpulseAndDamage(pickable.Position + new Vector3(0f, 0.5f, 0f), 20f, null, out impulse2, out damage2);
				if (damage2 / block2.ExplosionResilience > 0.1f)
				{
					this.TryNetExplodeBlock(Terrain.ToCell(pickable.Position.X), Terrain.ToCell(pickable.Position.Y), Terrain.ToCell(pickable.Position.Z), pickable.Value, null);
					pickable.ToRemove = true;
				}
				else
				{
					Vector3 vector = (impulse2 + new Vector3(0f, 0.1f * impulse2.Length(), 0f)) * SubsystemExplosions.m_random.Float(0.75f, 1f);
					if (vector.Length() > 10f)
					{
						Projectile projectile = this.m_subsystemProjectiles.AddProjectile(pickable.Value, pickable.Position, pickable.Velocity + vector, SubsystemExplosions.m_random.Vector3(0f, 20f), null);
						if (SubsystemExplosions.m_random.Float(0f, 1f) < 0.33f)
						{
							this.m_subsystemProjectiles.AddTrail(projectile, Vector3.Zero, new SmokeTrailParticleSystem(15, SubsystemExplosions.m_random.Float(0.75f, 1.5f), SubsystemExplosions.m_random.Float(1f, 6f), Color.White));
						}
						pickable.ToRemove = true;
					}
					else
					{
						pickable.Velocity += vector;
					}
				}
			}
			foreach (Projectile projectile2 in this.m_subsystemProjectiles.Projectiles)
			{
				if (!this.m_generatedProjectiles.ContainsKey(projectile2))
				{
					Vector3 impulse3;
					float num7;
					this.CalculateImpulseAndDamage(projectile2.Position + new Vector3(0f, 0.5f, 0f), 20f, null, out impulse3, out num7);
					projectile2.Velocity += (impulse3 + new Vector3(0f, 0.1f * impulse3.Length(), 0f)) * SubsystemExplosions.m_random.Float(0.75f, 1f);
				}
			}
			if (CommonLib.WorkType != WorkType.Client)
			{
				Vector3 position = new Vector3((float)point.X, (float)point.Y, (float)point.Z);
				float delay = this.m_subsystemAudio.CalculateDelay(num);
				this.PlayExplosionSound(position, num2, delay, playExplosionSound);
				if (playExplosionSound)
				{
					CommonLib.Net.QueuePackage(new ExplosionsPackage(position, num2, delay));
				}
			}
		}

		// Token: 0x06000D56 RID: 3414 RVA: 0x0008564C File Offset: 0x0008384C
		public virtual void PlayExplosionSound(Vector3 position, float level, float delay, bool playExplosionSound)
		{
			if (level > 1000000f)
			{
				if (playExplosionSound)
				{
					this.m_subsystemAudio.PlaySound("Audio/ExplosionEnormous", 1f, SubsystemExplosions.m_random.Float(-0.1f, 0.1f), position, 40f, delay);
				}
				this.m_subsystemNoise.MakeNoise(position, 1f, 100f);
				return;
			}
			if (level > 100000f)
			{
				if (playExplosionSound)
				{
					this.m_subsystemAudio.PlaySound("Audio/ExplosionHuge", 1f, SubsystemExplosions.m_random.Float(-0.2f, 0.2f), position, 30f, delay);
				}
				this.m_subsystemNoise.MakeNoise(position, 1f, 70f);
				return;
			}
			if (level > 20000f)
			{
				if (playExplosionSound)
				{
					this.m_subsystemAudio.PlaySound("Audio/ExplosionLarge", 1f, SubsystemExplosions.m_random.Float(-0.2f, 0.2f), position, 26f, delay);
				}
				this.m_subsystemNoise.MakeNoise(position, 1f, 50f);
				return;
			}
			if (level > 4000f)
			{
				if (playExplosionSound)
				{
					this.m_subsystemAudio.PlaySound("Audio/ExplosionMedium", 1f, SubsystemExplosions.m_random.Float(-0.2f, 0.2f), position, 24f, delay);
				}
				this.m_subsystemNoise.MakeNoise(position, 1f, 40f);
				return;
			}
			if (level > 100f)
			{
				if (playExplosionSound)
				{
					this.m_subsystemAudio.PlaySound("Audio/ExplosionSmall", 1f, SubsystemExplosions.m_random.Float(-0.2f, 0.2f), position, 22f, delay);
				}
				this.m_subsystemNoise.MakeNoise(position, 1f, 35f);
				return;
			}
			if (level > 0f)
			{
				if (playExplosionSound)
				{
					this.m_subsystemAudio.PlaySound("Audio/ExplosionTiny", 1f, SubsystemExplosions.m_random.Float(-0.2f, 0.2f), position, 20f, delay);
				}
				this.m_subsystemNoise.MakeNoise(position, 1f, 30f);
			}
		}

		// Token: 0x06000D57 RID: 3415 RVA: 0x0008584C File Offset: 0x00083A4C
		public virtual void CalculateImpulseAndDamage(ComponentBody componentBody, float? obstaclePressure, out Vector3 impulse, out float damage)
		{
			this.CalculateImpulseAndDamage(0.5f * (componentBody.BoundingBox.Min + componentBody.BoundingBox.Max), componentBody.Mass, obstaclePressure, out impulse, out damage);
		}

		// Token: 0x06000D58 RID: 3416 RVA: 0x00085894 File Offset: 0x00083A94
		public virtual void CalculateImpulseAndDamage(Vector3 position, float mass, float? obstaclePressure, out Vector3 impulse, out float damage)
		{
			Point3 point = Terrain.ToCell(position);
			if (obstaclePressure == null)
			{
				obstaclePressure = new float?(this.m_pressureByPoint.Get(point.X, point.Y, point.Z));
			}
			float num = 0f;
			Vector3 zero = Vector3.Zero;
			for (int i = -1; i <= 1; i++)
			{
				for (int j = -1; j <= 1; j++)
				{
					for (int k = -1; k <= 1; k++)
					{
						int num2 = point.X + i;
						int num3 = point.Y + j;
						int num4 = point.Z + k;
						float num5 = (this.m_subsystemTerrain.Terrain.GetCellContents(num2, num3, num4) != 0) ? obstaclePressure.Value : this.m_pressureByPoint.Get(num2, num3, num4);
						if (i != 0 || j != 0 || k != 0)
						{
							zero += num5 * Vector3.Normalize(new Vector3((float)(point.X - num2), (float)(point.Y - num3), (float)(point.Z - num4)));
						}
						num += num5;
					}
				}
			}
			float num6 = MathUtils.Max(MathUtils.Pow(mass, 0.5f), 1f);
			impulse = 5.5555553f * Vector3.Normalize(zero) * MathUtils.Sqrt(zero.Length()) / num6;
			damage = 2.5925925f * MathUtils.Sqrt(num) / num6;
		}

		// Token: 0x040007E2 RID: 2018
		public SubsystemTerrain m_subsystemTerrain;

		// Token: 0x040007E3 RID: 2019
		public SubsystemAudio m_subsystemAudio;

		// Token: 0x040007E4 RID: 2020
		public SubsystemParticles m_subsystemParticles;

		// Token: 0x040007E5 RID: 2021
		public SubsystemNoise m_subsystemNoise;

		// Token: 0x040007E6 RID: 2022
		public SubsystemBodies m_subsystemBodies;

		// Token: 0x040007E7 RID: 2023
		public SubsystemPickables m_subsystemPickables;

		// Token: 0x040007E8 RID: 2024
		public SubsystemProjectiles m_subsystemProjectiles;

		// Token: 0x040007E9 RID: 2025
		public SubsystemBlockBehaviors m_subsystemBlockBehaviors;

		// Token: 0x040007EA RID: 2026
		public SubsystemFireBlockBehavior m_subsystemFireBlockBehavior;

		// Token: 0x040007EB RID: 2027
		public List<SubsystemExplosions.ExplosionData> m_queuedExplosions = new List<SubsystemExplosions.ExplosionData>();

		// Token: 0x040007EC RID: 2028
		public SubsystemExplosions.SparseSpatialArray<float> m_pressureByPoint;

		// Token: 0x040007ED RID: 2029
		public SubsystemExplosions.SparseSpatialArray<SubsystemExplosions.SurroundingPressurePoint> m_surroundingPressureByPoint;

		// Token: 0x040007EE RID: 2030
		public int m_projectilesCount;

		// Token: 0x040007EF RID: 2031
		public Dictionary<Projectile, bool> m_generatedProjectiles = new Dictionary<Projectile, bool>();

		// Token: 0x040007F0 RID: 2032
		public static Game.Random m_random = new Game.Random();

		// Token: 0x040007F1 RID: 2033
		public ExplosionParticleSystem m_explosionParticleSystem;

		// Token: 0x040007F2 RID: 2034
		public bool ShowExplosionPressure;

		// Token: 0x040007F3 RID: 2035
		private Dictionary<Point2, List<ValueTuple<Point3, float>>> m_explosionCells = new Dictionary<Point2, List<ValueTuple<Point3, float>>>();

		// Token: 0x020005C8 RID: 1480
		public class SparseSpatialArray<T>
		{
			// Token: 0x06002DBB RID: 11707 RVA: 0x0015FDA0 File Offset: 0x0015DFA0
			public SparseSpatialArray(int centerX, int centerY, int centerZ, T outside)
			{
				this.m_data = new T[4096][];
				this.m_originX = centerX - 128;
				this.m_originY = centerY - 128;
				this.m_originZ = centerZ - 128;
				this.m_outside = outside;
			}

			// Token: 0x06002DBC RID: 11708 RVA: 0x0015FDF4 File Offset: 0x0015DFF4
			public T Get(int x, int y, int z)
			{
				x -= this.m_originX;
				y -= this.m_originY;
				z -= this.m_originZ;
				if (x < 0 || x >= 256 || y < 0 || y >= 256 || z < 0 || z >= 256)
				{
					return this.m_outside;
				}
				int num = x >> 4;
				int num2 = y >> 4;
				int num3 = z >> 4;
				int num4 = num + (num2 << 4) + (num3 << 4 << 4);
				T[] array = this.m_data[num4];
				if (array != null)
				{
					int num5 = x & 15;
					int num6 = y & 15;
					int num7 = z & 15;
					int num8 = num5 + (num6 << 4) + (num7 << 4 << 4);
					return array[num8];
				}
				return default(T);
			}

			// Token: 0x06002DBD RID: 11709 RVA: 0x0015FEA8 File Offset: 0x0015E0A8
			public void Set(int x, int y, int z, T value)
			{
				x -= this.m_originX;
				y -= this.m_originY;
				z -= this.m_originZ;
				if (x >= 0 && x < 256 && y >= 0 && y < 256 && z >= 0 && z < 256)
				{
					int num = x >> 4;
					int num2 = y >> 4;
					int num3 = z >> 4;
					int num4 = num + (num2 << 4) + (num3 << 4 << 4);
					T[] array = this.m_data[num4];
					if (array == null)
					{
						array = new T[4096];
						this.m_data[num4] = array;
					}
					int num5 = x & 15;
					int num6 = y & 15;
					int num7 = z & 15;
					int num8 = num5 + (num6 << 4) + (num7 << 4 << 4);
					array[num8] = value;
				}
			}

			// Token: 0x06002DBE RID: 11710 RVA: 0x0015FF68 File Offset: 0x0015E168
			public void Clear()
			{
				for (int i = 0; i < this.m_data.Length; i++)
				{
					this.m_data[i] = null;
				}
			}

			// Token: 0x06002DBF RID: 11711 RVA: 0x0015FF94 File Offset: 0x0015E194
			public Dictionary<Point3, T> ToDictionary()
			{
				Dictionary<Point3, T> dictionary = new Dictionary<Point3, T>();
				for (int i = 0; i < this.m_data.Length; i++)
				{
					T[] array = this.m_data[i];
					if (array != null)
					{
						int num = this.m_originX + ((i & 15) << 4);
						int num2 = this.m_originY + ((i >> 4 & 15) << 4);
						int num3 = this.m_originZ + ((i >> 8 & 15) << 4);
						for (int j = 0; j < array.Length; j++)
						{
							if (!object.Equals(array[j], default(T)))
							{
								int num4 = j & 15;
								int num5 = j >> 4 & 15;
								int num6 = j >> 8 & 15;
								dictionary.Add(new Point3(num + num4, num2 + num5, num3 + num6), array[j]);
							}
						}
					}
				}
				return dictionary;
			}

			// Token: 0x04001F64 RID: 8036
			public const int m_bits1 = 4;

			// Token: 0x04001F65 RID: 8037
			public const int m_bits2 = 4;

			// Token: 0x04001F66 RID: 8038
			public const int m_mask1 = 15;

			// Token: 0x04001F67 RID: 8039
			public const int m_mask2 = 15;

			// Token: 0x04001F68 RID: 8040
			public const int m_diameter = 256;

			// Token: 0x04001F69 RID: 8041
			public int m_originX;

			// Token: 0x04001F6A RID: 8042
			public int m_originY;

			// Token: 0x04001F6B RID: 8043
			public int m_originZ;

			// Token: 0x04001F6C RID: 8044
			public T[][] m_data;

			// Token: 0x04001F6D RID: 8045
			public T m_outside;
		}

		// Token: 0x020005C9 RID: 1481
		public struct ExplosionData
		{
			// Token: 0x04001F6E RID: 8046
			public int X;

			// Token: 0x04001F6F RID: 8047
			public int Y;

			// Token: 0x04001F70 RID: 8048
			public int Z;

			// Token: 0x04001F71 RID: 8049
			public float Pressure;

			// Token: 0x04001F72 RID: 8050
			public bool IsIncendiary;

			// Token: 0x04001F73 RID: 8051
			public bool NoExplosionSound;

			// Token: 0x04001F74 RID: 8052
			public PlayerData Miner;
		}

		// Token: 0x020005CA RID: 1482
		public struct ProcessPoint
		{
			// Token: 0x04001F75 RID: 8053
			public int X;

			// Token: 0x04001F76 RID: 8054
			public int Y;

			// Token: 0x04001F77 RID: 8055
			public int Z;

			// Token: 0x04001F78 RID: 8056
			public int Axis;
		}

		// Token: 0x020005CB RID: 1483
		public struct SurroundingPressurePoint
		{
			// Token: 0x04001F79 RID: 8057
			public float Pressure;

			// Token: 0x04001F7A RID: 8058
			public bool IsIncendiary;
		}
	}
}
