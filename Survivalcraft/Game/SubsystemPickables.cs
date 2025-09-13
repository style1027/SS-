using System;
using System.Collections.Generic;
using System.Linq;
using Engine;
using Engine.Graphics;
using Game.NetWork;
using Game.NetWork.Packages;
using GameEntitySystem;
using TemplatesDatabase;

namespace Game
{
	// Token: 0x020001ED RID: 493
	public class SubsystemPickables : Subsystem, IDrawable, IUpdateable
	{
		// Token: 0x170000CA RID: 202
		// (get) Token: 0x06000EB7 RID: 3767 RVA: 0x00091B88 File Offset: 0x0008FD88
		public ReadOnlyList<Pickable> Pickables
		{
			get
			{
				return new ReadOnlyList<Pickable>(this.m_pickables);
			}
		}

		// Token: 0x170000CB RID: 203
		// (get) Token: 0x06000EB8 RID: 3768 RVA: 0x00091B95 File Offset: 0x0008FD95
		public int[] DrawOrders
		{
			get
			{
				return SubsystemPickables.m_drawOrders;
			}
		}

		// Token: 0x170000CC RID: 204
		// (get) Token: 0x06000EB9 RID: 3769 RVA: 0x00091B9C File Offset: 0x0008FD9C
		public UpdateOrder UpdateOrder
		{
			get
			{
				return UpdateOrder.Default;
			}
		}

		// Token: 0x14000008 RID: 8
		// (add) Token: 0x06000EBA RID: 3770 RVA: 0x00091BA0 File Offset: 0x0008FDA0
		// (remove) Token: 0x06000EBB RID: 3771 RVA: 0x00091BD8 File Offset: 0x0008FDD8
		public event Action<Pickable> PickableAdded;

		// Token: 0x14000009 RID: 9
		// (add) Token: 0x06000EBC RID: 3772 RVA: 0x00091C10 File Offset: 0x0008FE10
		// (remove) Token: 0x06000EBD RID: 3773 RVA: 0x00091C48 File Offset: 0x0008FE48
		public event Action<Pickable> PickableRemoved;

		// Token: 0x06000EBE RID: 3774 RVA: 0x00091C80 File Offset: 0x0008FE80
		public Pickable AddPickable(int value, int count, Vector3 position, Vector3? velocity, Matrix? stuckMatrix)
		{
			if (CommonLib.WorkType == WorkType.Client)
			{
				return null;
			}
			Pickable pickable = this.CreatePickable(null, value, count, position, velocity, stuckMatrix);
			pickable.Net_ToRemove = true;
			CommonLib.Net.QueuePackage(new PickablePackage(pickable, PickablePackage.PickType.Create));
			return pickable;
		}

		// Token: 0x06000EBF RID: 3775 RVA: 0x00091CC8 File Offset: 0x0008FEC8
		public Pickable CreatePickable(ushort? id, int value, int count, Vector3 position, Vector3? velocity, Matrix? stuckMatrix)
		{
			Pickable pickable = new Pickable();
			pickable.Id = ((id != null) ? id.Value : this.FindAvailableId());
			pickable.Value = value;
			pickable.Count = count;
			pickable.Position = position;
			pickable.StuckMatrix = stuckMatrix;
			pickable.CreationTime = this.m_subsystemGameInfo.TotalElapsedGameTime;
			if (velocity != null)
			{
				pickable.Velocity = velocity.Value;
			}
			else if (Terrain.ExtractContents(value) == 248)
			{
				Vector2 vector = this.m_random.Vector2(1.5f, 2f);
				pickable.Velocity = new Vector3(vector.X, 3f, vector.Y);
			}
			else
			{
				pickable.Velocity = new Vector3(this.m_random.Float(-0.5f, 0.5f), this.m_random.Float(1f, 1.2f), this.m_random.Float(-0.5f, 0.5f));
			}
			Action<Pickable> pickableAdded = this.PickableAdded;
			if (pickableAdded != null)
			{
				pickableAdded(pickable);
			}
			this.m_pickables.Add(pickable);
			return pickable;
		}

		// Token: 0x06000EC0 RID: 3776 RVA: 0x00091DF0 File Offset: 0x0008FFF0
		public ushort FindAvailableId()
		{
			for (ushort i = 1; i < 65535; i += 1)
			{
				if (!this.useMaps.Contains(i))
				{
					this.useMaps.Add(i);
					return i;
				}
			}
			return 0;
		}

		// Token: 0x06000EC1 RID: 3777 RVA: 0x00091E2C File Offset: 0x0009002C
		public void Draw(Camera camera, int drawOrder)
		{
			double totalElapsedGameTime = this.m_subsystemGameInfo.TotalElapsedGameTime;
			this.m_drawBlockEnvironmentData.SubsystemTerrain = this.m_subsystemTerrain;
			Matrix matrix = Matrix.CreateRotationY((float)MathUtils.Remainder(totalElapsedGameTime, 6.2831854820251465));
			float num = MathUtils.Min(this.m_subsystemSky.VisibilityRange, 30f);
			foreach (Pickable pickable in this.m_pickables)
			{
				Vector3 position = pickable.Position;
				float num2 = Vector3.Dot(camera.ViewDirection, position - camera.ViewPosition);
				if (num2 > -0.5f && num2 < num)
				{
					int num3 = Terrain.ExtractContents(pickable.Value);
					Block block = BlocksManager.Blocks[num3];
					float num4 = (float)(totalElapsedGameTime - pickable.CreationTime);
					if (pickable.StuckMatrix == null)
					{
						position.Y += 0.25f * MathUtils.Saturate(3f * num4);
					}
					int x = Terrain.ToCell(position.X);
					int num5 = Terrain.ToCell(position.Y);
					int z = Terrain.ToCell(position.Z);
					TerrainChunk chunkAtCell = this.m_subsystemTerrain.Terrain.GetChunkAtCell(x, z);
					if (chunkAtCell != null && chunkAtCell.State >= TerrainChunkState.InvalidVertices1 && num5 >= 0 && num5 < 255)
					{
						this.m_drawBlockEnvironmentData.Humidity = this.m_subsystemTerrain.Terrain.GetSeasonalHumidity(x, z);
						this.m_drawBlockEnvironmentData.Temperature = this.m_subsystemTerrain.Terrain.GetSeasonalTemperature(x, z) + SubsystemWeather.GetTemperatureAdjustmentAtHeight(num5);
						float f = MathUtils.Max(position.Y - (float)num5 - 0.75f, 0f) / 0.25f;
						int num6 = pickable.Light = (int)MathUtils.Lerp((float)this.m_subsystemTerrain.Terrain.GetCellLightFast(x, num5, z), (float)this.m_subsystemTerrain.Terrain.GetCellLightFast(x, num5 + 1, z), f);
					}
					this.m_drawBlockEnvironmentData.Light = pickable.Light;
					this.m_drawBlockEnvironmentData.BillboardDirection = new Vector3?(pickable.Position - camera.ViewPosition);
					this.m_drawBlockEnvironmentData.InWorldMatrix.Translation = position;
					if (pickable.StuckMatrix != null)
					{
						Matrix matrix2 = pickable.StuckMatrix.Value;
						block.DrawBlock(this.m_primitivesRenderer, pickable.Value, Color.White, 0.3f, ref matrix2, this.m_drawBlockEnvironmentData);
					}
					else
					{
						matrix.Translation = position + new Vector3(0f, 0.04f * MathUtils.Sin(3f * num4), 0f);
						block.DrawBlock(this.m_primitivesRenderer, pickable.Value, Color.White, 0.3f, ref matrix, this.m_drawBlockEnvironmentData);
					}
				}
			}
			this.m_primitivesRenderer.Flush(camera.ViewProjectionMatrix, true, int.MaxValue);
		}

		// Token: 0x06000EC2 RID: 3778 RVA: 0x0009216C File Offset: 0x0009036C
		public void OnPlayerGetPickable(Pickable pickable, ComponentPlayer tmpPlayer, Vector3 PositionFix, float distance)
		{
			bool flag = Terrain.ExtractContents(pickable.Value) == 248;
			IInventory inventory = tmpPlayer.ComponentMiner.Inventory;
			if (flag || ComponentInventoryBase.FindAcquireSlotForItem(inventory, pickable.Value) >= 0)
			{
				if (distance < 1f)
				{
					if (flag)
					{
						tmpPlayer.ComponentLevel.AddExperience(pickable.Count, true);
						pickable.ToRemove = true;
						return;
					}
					pickable.Count = ComponentInventoryBase.AcquireItems(inventory, pickable.Value, pickable.Count);
					if (pickable.Count == 0 || CommonLib.WorkType == WorkType.Client)
					{
						pickable.ToRemove = true;
						pickable.PlaySound = true;
						this.PlayPickableCollectedSound(pickable);
						return;
					}
				}
				else if (pickable.StuckMatrix == null)
				{
					pickable.FlyToPosition = new Vector3?(PositionFix + 0.1f * MathUtils.Sqrt(distance) * tmpPlayer.ComponentBody.Velocity);
					CommonLib.Net.QueuePackage(new PickablePackage(pickable, PickablePackage.PickType.SetFlyToPosition));
				}
			}
		}

		// Token: 0x06000EC3 RID: 3779 RVA: 0x0009225D File Offset: 0x0009045D
		public void PlayPickableCollectedSound(Pickable pickable)
		{
			this.m_subsystemAudio.PlaySound("Audio/PickableCollected", 0.7f, -0.4f, pickable.Position, 2f, false);
		}

		// Token: 0x06000EC4 RID: 3780 RVA: 0x00092288 File Offset: 0x00090488
		public bool PickableAction(ushort id, Action<Pickable> action, bool requestSync = true)
		{
			bool flag = false;
			for (int i = 0; i < this.m_pickables.Count; i++)
			{
				if (this.m_pickables[i].Id == id)
				{
					if (action != null)
					{
						action(this.m_pickables[i]);
					}
					flag = true;
					break;
				}
			}
			if (!flag && CommonLib.WorkType == WorkType.Client && requestSync)
			{
				CommonLib.Net.QueuePackage(new PickablePackage(new Pickable
				{
					Id = id
				}, PickablePackage.PickType.RequestSync));
			}
			return flag;
		}

		// Token: 0x06000EC5 RID: 3781 RVA: 0x0009230C File Offset: 0x0009050C
		public void Update(float dt)
		{
			double totalElapsedGameTime = this.m_subsystemGameInfo.TotalElapsedGameTime;
			float num = MathUtils.Pow(0.5f, dt);
			float num2 = MathUtils.Pow(0.001f, dt);
			this.m_tmpPlayers.Clear();
			foreach (ComponentPlayer componentPlayer in this.m_subsystemPlayers.ComponentPlayers)
			{
				if (componentPlayer.ComponentHealth.Health > 0f)
				{
					this.m_tmpPlayers.Add(componentPlayer);
				}
			}
			foreach (Pickable pickable in this.m_pickables)
			{
				if (pickable.ToRemove)
				{
					this.m_pickablesToRemove.Add(pickable);
				}
				else
				{
					Block block = BlocksManager.Blocks[Terrain.ExtractContents(pickable.Value)];
					int num3 = this.m_pickables.Count - this.m_pickablesToRemove.Count;
					float num4 = MathUtils.Lerp(300f, 90f, MathUtils.Saturate((float)num3 / 60f));
					double num5 = totalElapsedGameTime - pickable.CreationTime;
					if (num5 > (double)num4)
					{
						pickable.ToRemove = true;
					}
					else
					{
						TerrainChunk chunkAtCell = this.m_subsystemTerrain.Terrain.GetChunkAtCell(Terrain.ToCell(pickable.Position.X), Terrain.ToCell(pickable.Position.Z));
						if (chunkAtCell != null && chunkAtCell.State > TerrainChunkState.InvalidContents4)
						{
							Vector3 position = pickable.Position;
							Vector3 vector = position + pickable.Velocity * dt;
							if (pickable.FlyToPosition == null && num5 > 0.5)
							{
								foreach (ComponentPlayer tmpPlayer in this.m_tmpPlayers)
								{
									ComponentBody componentBody = tmpPlayer.ComponentBody;
									Vector3 v = componentBody.Position + new Vector3(0f, 0.75f, 0f);
									float num6 = (v - pickable.Position).LengthSquared();
									if (num6 < 3.0625f)
									{
										pickable.GetPickPlayer = tmpPlayer.PlayerData.ClientId;
										pickable.PostionFix = v;
										pickable.distance = num6;
										if (CommonLib.WorkType != WorkType.Client)
										{
											this.OnPlayerGetPickable(pickable, tmpPlayer, v, num6);
										}
									}
								}
							}
							if (pickable.FlyToPosition != null)
							{
								Vector3 v2 = pickable.FlyToPosition.Value - pickable.Position;
								float num7 = v2.LengthSquared();
								if (num7 >= 0.25f)
								{
									pickable.Velocity = 6f * v2 / MathUtils.Sqrt(num7);
								}
								else
								{
									pickable.FlyToPosition = null;
								}
							}
							else
							{
								FluidBlock surfaceBlock;
								float? surfaceHeight;
								Vector2? vector2 = this.m_subsystemFluidBlockBehavior.CalculateFlowSpeed(Terrain.ToCell(pickable.Position.X), Terrain.ToCell(pickable.Position.Y + 0.1f), Terrain.ToCell(pickable.Position.Z), out surfaceBlock, out surfaceHeight);
								if (pickable.StuckMatrix == null)
								{
									TerrainRaycastResult? terrainRaycastResult = this.m_subsystemTerrain.Raycast(position, vector, false, true, (int value, float distance) => BlocksManager.Blocks[Terrain.ExtractContents(value)].IsCollidable);
									if (terrainRaycastResult != null)
									{
										int contents = Terrain.ExtractContents(this.m_subsystemTerrain.Terrain.GetCellValue(terrainRaycastResult.Value.CellFace.X, terrainRaycastResult.Value.CellFace.Y, terrainRaycastResult.Value.CellFace.Z));
										SubsystemBlockBehavior[] blockBehaviors = this.m_subsystemBlockBehaviors.GetBlockBehaviors(contents, null, null);
										for (int i = 0; i < blockBehaviors.Length; i++)
										{
											blockBehaviors[i].OnHitByProjectile(terrainRaycastResult.Value.CellFace, pickable);
										}
										if (this.m_subsystemTerrain.Raycast(position, position, false, true, (int value2, float distance) => BlocksManager.Blocks[Terrain.ExtractContents(value2)].IsCollidable) != null)
										{
											int num8 = Terrain.ToCell(position.X);
											int num9 = Terrain.ToCell(position.Y);
											int num10 = Terrain.ToCell(position.Z);
											int num11 = 0;
											int num12 = 0;
											int num13 = 0;
											int? num14 = null;
											for (int j = -3; j <= 3; j++)
											{
												for (int k = -3; k <= 3; k++)
												{
													for (int l = -3; l <= 3; l++)
													{
														if (!BlocksManager.Blocks[this.m_subsystemTerrain.Terrain.GetCellContents(j + num8, k + num9, l + num10)].IsCollidable)
														{
															int num15 = j * j + k * k + l * l;
															if (num14 == null || num15 < num14.Value)
															{
																num11 = j + num8;
																num12 = k + num9;
																num13 = l + num10;
																num14 = new int?(num15);
															}
														}
													}
												}
											}
											if (num14 != null)
											{
												pickable.FlyToPosition = new Vector3?(new Vector3((float)num11, (float)num12, (float)num13) + new Vector3(0.5f));
											}
											else
											{
												pickable.ToRemove = true;
											}
										}
										else
										{
											Plane plane = terrainRaycastResult.Value.CellFace.CalculatePlane();
											bool flag2 = vector2 != null && vector2.Value != Vector2.Zero;
											if (plane.Normal.X != 0f)
											{
												float num16 = (flag2 || MathUtils.Sqrt(MathUtils.Sqr(pickable.Velocity.Y) + MathUtils.Sqr(pickable.Velocity.Z)) > 10f) ? 0.95f : 0.25f;
												pickable.Velocity *= new Vector3(0f - num16, num16, num16);
											}
											if (plane.Normal.Y != 0f)
											{
												float num17 = (flag2 || MathUtils.Sqrt(MathUtils.Sqr(pickable.Velocity.X) + MathUtils.Sqr(pickable.Velocity.Z)) > 10f) ? 0.95f : 0.25f;
												pickable.Velocity *= new Vector3(num17, 0f - num17, num17);
												if (flag2)
												{
													Pickable pickable2 = pickable;
													pickable2.Velocity.Y = pickable2.Velocity.Y + 0.1f * plane.Normal.Y;
												}
											}
											if (plane.Normal.Z != 0f)
											{
												float num18 = (flag2 || MathUtils.Sqrt(MathUtils.Sqr(pickable.Velocity.X) + MathUtils.Sqr(pickable.Velocity.Y)) > 10f) ? 0.95f : 0.25f;
												pickable.Velocity *= new Vector3(num18, num18, 0f - num18);
											}
											vector = position;
										}
									}
								}
								else
								{
									Vector3 vector3 = pickable.StuckMatrix.Value.Translation + pickable.StuckMatrix.Value.Up * block.ProjectileTipOffset;
									if (this.m_subsystemTerrain.Raycast(vector3, vector3, false, true, (int value, float distance) => BlocksManager.Blocks[Terrain.ExtractContents(value)].IsCollidable) == null)
									{
										pickable.Position = pickable.StuckMatrix.Value.Translation;
										pickable.Velocity = Vector3.Zero;
										pickable.StuckMatrix = null;
									}
								}
								if (surfaceBlock is WaterBlock && !pickable.SplashGenerated)
								{
									this.m_subsystemParticles.AddParticleSystem(new WaterSplashParticleSystem(this.m_subsystemTerrain, pickable.Position, false));
									this.m_subsystemAudio.PlayRandomSound("Audio/Splashes", 1f, this.m_random.Float(-0.2f, 0.2f), pickable.Position, 6f, true);
									pickable.SplashGenerated = true;
								}
								else if (surfaceBlock is MagmaBlock && !pickable.SplashGenerated)
								{
									this.m_subsystemParticles.AddParticleSystem(new MagmaSplashParticleSystem(this.m_subsystemTerrain, pickable.Position, false));
									this.m_subsystemAudio.PlayRandomSound("Audio/Sizzles", 1f, this.m_random.Float(-0.2f, 0.2f), pickable.Position, 3f, true);
									pickable.ToRemove = true;
									pickable.SplashGenerated = true;
									this.m_subsystemExplosions.TryExplodeBlock(Terrain.ToCell(pickable.Position.X), Terrain.ToCell(pickable.Position.Y), Terrain.ToCell(pickable.Position.Z), pickable.Value, null);
								}
								else if (surfaceBlock == null)
								{
									pickable.SplashGenerated = false;
								}
								if (this.m_subsystemTime.PeriodicGameTimeEvent(1.0, (double)(pickable.GetHashCode() % 100) / 100.0) && (this.m_subsystemTerrain.Terrain.GetCellContents(Terrain.ToCell(pickable.Position.X), Terrain.ToCell(pickable.Position.Y + 0.1f), Terrain.ToCell(pickable.Position.Z)) == 104 || this.m_subsystemFireBlockBehavior.IsCellOnFire(Terrain.ToCell(pickable.Position.X), Terrain.ToCell(pickable.Position.Y + 0.1f), Terrain.ToCell(pickable.Position.Z))))
								{
									this.m_subsystemAudio.PlayRandomSound("Audio/Sizzles", 1f, this.m_random.Float(-0.2f, 0.2f), pickable.Position, 3f, true);
									pickable.ToRemove = true;
									this.m_subsystemExplosions.TryExplodeBlock(Terrain.ToCell(pickable.Position.X), Terrain.ToCell(pickable.Position.Y), Terrain.ToCell(pickable.Position.Z), pickable.Value, null);
								}
								if (pickable.StuckMatrix == null)
								{
									if (vector2 != null && surfaceHeight != null)
									{
										float num19 = surfaceHeight.Value - pickable.Position.Y;
										float num20 = MathUtils.Saturate(3f * num19);
										Pickable pickable3 = pickable;
										pickable3.Velocity.X = pickable3.Velocity.X + 4f * dt * (vector2.Value.X - pickable.Velocity.X);
										Pickable pickable4 = pickable;
										pickable4.Velocity.Y = pickable4.Velocity.Y - 10f * dt;
										Pickable pickable5 = pickable;
										pickable5.Velocity.Y = pickable5.Velocity.Y + 10f * (1f / block.Density * num20) * dt;
										Pickable pickable6 = pickable;
										pickable6.Velocity.Z = pickable6.Velocity.Z + 4f * dt * (vector2.Value.Y - pickable.Velocity.Z);
										Pickable pickable7 = pickable;
										pickable7.Velocity.Y = pickable7.Velocity.Y * num2;
									}
									else
									{
										Pickable pickable8 = pickable;
										pickable8.Velocity.Y = pickable8.Velocity.Y - 10f * dt;
										pickable.Velocity *= num;
									}
								}
							}
							pickable.Position = vector;
						}
					}
				}
			}
			if (CommonLib.WorkType != WorkType.Client)
			{
				foreach (Pickable item in this.m_pickablesToRemove)
				{
					this.m_pickables.Remove(item);
					Action<Pickable> pickableRemoved = this.PickableRemoved;
					if (pickableRemoved != null)
					{
						pickableRemoved(item);
					}
					this.useMaps.Remove(item.Id);
					CommonLib.Net.QueuePackage(new PickablePackage(item, PickablePackage.PickType.Delete));
				}
				this.m_pickablesToRemove.Clear();
			}
		}

		// Token: 0x06000EC6 RID: 3782 RVA: 0x00092FDC File Offset: 0x000911DC
		public override void Load(ValuesDictionary valuesDictionary)
		{
			this.m_subsystemAudio = base.Project.FindSubsystem<SubsystemAudio>(true);
			this.m_subsystemPlayers = base.Project.FindSubsystem<SubsystemPlayers>(true);
			this.m_subsystemTerrain = base.Project.FindSubsystem<SubsystemTerrain>(true);
			this.m_subsystemSky = base.Project.FindSubsystem<SubsystemSky>(true);
			this.m_subsystemTime = base.Project.FindSubsystem<SubsystemTime>(true);
			this.m_subsystemGameInfo = base.Project.FindSubsystem<SubsystemGameInfo>(true);
			this.m_subsystemParticles = base.Project.FindSubsystem<SubsystemParticles>(true);
			this.m_subsystemExplosions = base.Project.FindSubsystem<SubsystemExplosions>(true);
			this.m_subsystemBlockBehaviors = base.Project.FindSubsystem<SubsystemBlockBehaviors>(true);
			this.m_subsystemFireBlockBehavior = base.Project.FindSubsystem<SubsystemFireBlockBehavior>(true);
			this.m_subsystemFluidBlockBehavior = base.Project.FindSubsystem<SubsystemFluidBlockBehavior>(true);
			foreach (object obj in from v in valuesDictionary.GetValue<ValuesDictionary>("Pickables").Values
			where v is ValuesDictionary
			select v)
			{
				ValuesDictionary item = (ValuesDictionary)obj;
				Pickable pickable = new Pickable();
				pickable.Id = item.GetValue<ushort>("Id", pickable.Id);
				pickable.Value = item.GetValue<int>("Value", pickable.Value);
				pickable.Count = item.GetValue<int>("Count", pickable.Count);
				pickable.Position = item.GetValue<Vector3>("Position", pickable.Position);
				pickable.Velocity = item.GetValue<Vector3>("Velocity", pickable.Velocity);
				pickable.CreationTime = item.GetValue<double>("CreationTime", pickable.CreationTime);
				if (pickable.Id == 0)
				{
					pickable.Id = this.FindAvailableId();
				}
				else
				{
					this.useMaps.Add(pickable.Id);
				}
				if (item.ContainsKey("StuckMatrix"))
				{
					pickable.StuckMatrix = item.GetValue<Matrix?>("StuckMatrix", pickable.StuckMatrix);
				}
				this.m_pickables.Add(pickable);
			}
		}

		// Token: 0x06000EC7 RID: 3783 RVA: 0x00093214 File Offset: 0x00091414
		public override void Save(ValuesDictionary valuesDictionary)
		{
			ValuesDictionary valuesDictionary2 = new ValuesDictionary();
			valuesDictionary.SetValue<ValuesDictionary>("Pickables", valuesDictionary2);
			int num = 0;
			foreach (Pickable pickable in this.m_pickables)
			{
				ValuesDictionary valuesDictionary3 = new ValuesDictionary();
				valuesDictionary2.SetValue<ValuesDictionary>(num.ToString(), valuesDictionary3);
				valuesDictionary3.SetValue<ushort>("Id", pickable.Id);
				valuesDictionary3.SetValue<int>("Value", pickable.Value);
				valuesDictionary3.SetValue<int>("Count", pickable.Count);
				valuesDictionary3.SetValue<Vector3>("Position", pickable.Position);
				valuesDictionary3.SetValue<Vector3>("Velocity", pickable.Velocity);
				valuesDictionary3.SetValue<double>("CreationTime", pickable.CreationTime);
				if (pickable.StuckMatrix != null)
				{
					valuesDictionary3.SetValue<Matrix>("StuckMatrix", pickable.StuckMatrix.Value);
				}
				num++;
			}
		}

		// Token: 0x040008A5 RID: 2213
		public SubsystemAudio m_subsystemAudio;

		// Token: 0x040008A6 RID: 2214
		public SubsystemPlayers m_subsystemPlayers;

		// Token: 0x040008A7 RID: 2215
		public SubsystemTerrain m_subsystemTerrain;

		// Token: 0x040008A8 RID: 2216
		public SubsystemSky m_subsystemSky;

		// Token: 0x040008A9 RID: 2217
		public SubsystemTime m_subsystemTime;

		// Token: 0x040008AA RID: 2218
		public SubsystemGameInfo m_subsystemGameInfo;

		// Token: 0x040008AB RID: 2219
		public SubsystemParticles m_subsystemParticles;

		// Token: 0x040008AC RID: 2220
		public SubsystemExplosions m_subsystemExplosions;

		// Token: 0x040008AD RID: 2221
		public SubsystemBlockBehaviors m_subsystemBlockBehaviors;

		// Token: 0x040008AE RID: 2222
		public SubsystemFireBlockBehavior m_subsystemFireBlockBehavior;

		// Token: 0x040008AF RID: 2223
		public SubsystemFluidBlockBehavior m_subsystemFluidBlockBehavior;

		// Token: 0x040008B0 RID: 2224
		public List<ComponentPlayer> m_tmpPlayers = new List<ComponentPlayer>();

		// Token: 0x040008B1 RID: 2225
		public List<Pickable> m_pickables = new List<Pickable>();

		// Token: 0x040008B2 RID: 2226
		public List<Pickable> m_pickablesToRemove = new List<Pickable>();

		// Token: 0x040008B3 RID: 2227
		public PrimitivesRenderer3D m_primitivesRenderer = new PrimitivesRenderer3D();

		// Token: 0x040008B4 RID: 2228
		public Game.Random m_random = new Game.Random();

		// Token: 0x040008B5 RID: 2229
		public DrawBlockEnvironmentData m_drawBlockEnvironmentData = new DrawBlockEnvironmentData();

		// Token: 0x040008B6 RID: 2230
		public static int[] m_drawOrders = new int[]
		{
			10
		};

		// Token: 0x040008B7 RID: 2231
		public List<ushort> useMaps = new List<ushort>();
	}
}
