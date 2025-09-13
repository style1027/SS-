using System;
using System.Collections.Generic;
using System.Linq;
using Engine;
using Game.NetWork;
using Game.NetWork.Packages;
using GameEntitySystem;
using TemplatesDatabase;

namespace Game
{
	// Token: 0x0200021A RID: 538
	public class ComponentBody : ComponentFrame, IUpdateable
	{
		// Token: 0x1700014D RID: 333
		// (get) Token: 0x060010ED RID: 4333 RVA: 0x000A794B File Offset: 0x000A5B4B
		// (set) Token: 0x060010EE RID: 4334 RVA: 0x000A7954 File Offset: 0x000A5B54
		public float TargetCrouchFactor
		{
			get
			{
				return this.m_targetCrouchFactor;
			}
			set
			{
				if (this.StandingOnValue == null || !this.CanCrouch)
				{
					value = 0f;
				}
				this.m_targetCrouchFactor = value;
			}
		}

		// Token: 0x1700014E RID: 334
		// (get) Token: 0x060010EF RID: 4335 RVA: 0x000A7987 File Offset: 0x000A5B87
		// (set) Token: 0x060010F0 RID: 4336 RVA: 0x000A7990 File Offset: 0x000A5B90
		public float CrouchFactor
		{
			get
			{
				return this.m_crouchFactor;
			}
			set
			{
				if (this.StandingOnValue == null || !this.CanCrouch)
				{
					value = 0f;
				}
				this.m_crouchFactor = value;
				this.m_targetCrouchFactor = value;
			}
		}

		// Token: 0x1700014F RID: 335
		// (get) Token: 0x060010F1 RID: 4337 RVA: 0x000A79CA File Offset: 0x000A5BCA
		// (set) Token: 0x060010F2 RID: 4338 RVA: 0x000A79D9 File Offset: 0x000A5BD9
		public bool IsSneaking
		{
			get
			{
				return this.CrouchFactor > 0f;
			}
			set
			{
				this.TargetCrouchFactor = (value > false);
			}
		}

		// Token: 0x17000150 RID: 336
		// (get) Token: 0x060010F3 RID: 4339 RVA: 0x000A79E8 File Offset: 0x000A5BE8
		public Vector3 StanceBoxSize
		{
			get
			{
				return new Vector3(this.BoxSize.X, ((this.CrouchFactor >= 1f) ? 0.4f : 1f) * this.BoxSize.Y, this.BoxSize.Z);
			}
		}

		// Token: 0x17000151 RID: 337
		// (get) Token: 0x060010F4 RID: 4340 RVA: 0x000A7A35 File Offset: 0x000A5C35
		// (set) Token: 0x060010F5 RID: 4341 RVA: 0x000A7A3D File Offset: 0x000A5C3D
		public Vector3 BoxSize { get; set; }

		// Token: 0x17000152 RID: 338
		// (get) Token: 0x060010F6 RID: 4342 RVA: 0x000A7A46 File Offset: 0x000A5C46
		// (set) Token: 0x060010F7 RID: 4343 RVA: 0x000A7A4E File Offset: 0x000A5C4E
		public float Mass { get; set; }

		// Token: 0x17000153 RID: 339
		// (get) Token: 0x060010F8 RID: 4344 RVA: 0x000A7A57 File Offset: 0x000A5C57
		// (set) Token: 0x060010F9 RID: 4345 RVA: 0x000A7A5F File Offset: 0x000A5C5F
		public float Density { get; set; }

		// Token: 0x17000154 RID: 340
		// (get) Token: 0x060010FA RID: 4346 RVA: 0x000A7A68 File Offset: 0x000A5C68
		// (set) Token: 0x060010FB RID: 4347 RVA: 0x000A7A70 File Offset: 0x000A5C70
		public Vector2 AirDrag { get; set; }

		// Token: 0x17000155 RID: 341
		// (get) Token: 0x060010FC RID: 4348 RVA: 0x000A7A79 File Offset: 0x000A5C79
		// (set) Token: 0x060010FD RID: 4349 RVA: 0x000A7A81 File Offset: 0x000A5C81
		public Vector2 WaterDrag { get; set; }

		// Token: 0x17000156 RID: 342
		// (get) Token: 0x060010FE RID: 4350 RVA: 0x000A7A8A File Offset: 0x000A5C8A
		// (set) Token: 0x060010FF RID: 4351 RVA: 0x000A7A92 File Offset: 0x000A5C92
		public float WaterSwayAngle { get; set; }

		// Token: 0x17000157 RID: 343
		// (get) Token: 0x06001100 RID: 4352 RVA: 0x000A7A9B File Offset: 0x000A5C9B
		// (set) Token: 0x06001101 RID: 4353 RVA: 0x000A7AA3 File Offset: 0x000A5CA3
		public float WaterTurnSpeed { get; set; }

		// Token: 0x17000158 RID: 344
		// (get) Token: 0x06001102 RID: 4354 RVA: 0x000A7AAC File Offset: 0x000A5CAC
		// (set) Token: 0x06001103 RID: 4355 RVA: 0x000A7AB4 File Offset: 0x000A5CB4
		public float ImmersionDepth { get; set; }

		// Token: 0x17000159 RID: 345
		// (get) Token: 0x06001104 RID: 4356 RVA: 0x000A7ABD File Offset: 0x000A5CBD
		// (set) Token: 0x06001105 RID: 4357 RVA: 0x000A7AC5 File Offset: 0x000A5CC5
		public float ImmersionFactor { get; set; }

		// Token: 0x1700015A RID: 346
		// (get) Token: 0x06001106 RID: 4358 RVA: 0x000A7ACE File Offset: 0x000A5CCE
		// (set) Token: 0x06001107 RID: 4359 RVA: 0x000A7AD6 File Offset: 0x000A5CD6
		public FluidBlock ImmersionFluidBlock { get; set; }

		// Token: 0x1700015B RID: 347
		// (get) Token: 0x06001108 RID: 4360 RVA: 0x000A7ADF File Offset: 0x000A5CDF
		// (set) Token: 0x06001109 RID: 4361 RVA: 0x000A7AE7 File Offset: 0x000A5CE7
		public int? StandingOnValue { get; set; }

		// Token: 0x1700015C RID: 348
		// (get) Token: 0x0600110A RID: 4362 RVA: 0x000A7AF0 File Offset: 0x000A5CF0
		// (set) Token: 0x0600110B RID: 4363 RVA: 0x000A7AF8 File Offset: 0x000A5CF8
		public ComponentBody StandingOnBody { get; set; }

		// Token: 0x1700015D RID: 349
		// (get) Token: 0x0600110C RID: 4364 RVA: 0x000A7B01 File Offset: 0x000A5D01
		// (set) Token: 0x0600110D RID: 4365 RVA: 0x000A7B09 File Offset: 0x000A5D09
		public Vector3 StandingOnVelocity { get; set; }

		// Token: 0x1700015E RID: 350
		// (get) Token: 0x0600110E RID: 4366 RVA: 0x000A7B14 File Offset: 0x000A5D14
		// (set) Token: 0x0600110F RID: 4367 RVA: 0x000A7B74 File Offset: 0x000A5D74
		public Vector3 Velocity
		{
			get
			{
				if (this.m_velocity.LengthSquared() < 1E-05f)
				{
					this.m_velocity = Vector3.Zero;
				}
				if (this.lastVelocity != this.m_velocity)
				{
					this.lastVelocity = this.m_velocity;
					this.SendVelocity = new Vector3?(this.m_velocity);
				}
				return this.m_velocity;
			}
			set
			{
				if (value.LengthSquared() > 625f)
				{
					this.m_velocity = 25f * Vector3.Normalize(value);
					return;
				}
				this.m_velocity = value;
			}
		}

		// Token: 0x1700015F RID: 351
		// (get) Token: 0x06001110 RID: 4368 RVA: 0x000A7BA2 File Offset: 0x000A5DA2
		// (set) Token: 0x06001111 RID: 4369 RVA: 0x000A7BAA File Offset: 0x000A5DAA
		public bool IsGravityEnabled { get; set; }

		// Token: 0x17000160 RID: 352
		// (get) Token: 0x06001112 RID: 4370 RVA: 0x000A7BB3 File Offset: 0x000A5DB3
		// (set) Token: 0x06001113 RID: 4371 RVA: 0x000A7BBB File Offset: 0x000A5DBB
		public bool IsGroundDragEnabled { get; set; }

		// Token: 0x17000161 RID: 353
		// (get) Token: 0x06001114 RID: 4372 RVA: 0x000A7BC4 File Offset: 0x000A5DC4
		// (set) Token: 0x06001115 RID: 4373 RVA: 0x000A7BCC File Offset: 0x000A5DCC
		public bool IsWaterDragEnabled { get; set; }

		// Token: 0x17000162 RID: 354
		// (get) Token: 0x06001116 RID: 4374 RVA: 0x000A7BD5 File Offset: 0x000A5DD5
		// (set) Token: 0x06001117 RID: 4375 RVA: 0x000A7BDD File Offset: 0x000A5DDD
		public bool IsSmoothRiseEnabled { get; set; }

		// Token: 0x17000163 RID: 355
		// (get) Token: 0x06001118 RID: 4376 RVA: 0x000A7BE6 File Offset: 0x000A5DE6
		// (set) Token: 0x06001119 RID: 4377 RVA: 0x000A7BEE File Offset: 0x000A5DEE
		public float MaxSmoothRiseHeight { get; set; }

		// Token: 0x17000164 RID: 356
		// (get) Token: 0x0600111A RID: 4378 RVA: 0x000A7BF7 File Offset: 0x000A5DF7
		// (set) Token: 0x0600111B RID: 4379 RVA: 0x000A7BFF File Offset: 0x000A5DFF
		public Vector3 CollisionVelocityChange { get; set; }

		// Token: 0x17000165 RID: 357
		// (get) Token: 0x0600111C RID: 4380 RVA: 0x000A7C08 File Offset: 0x000A5E08
		public BoundingBox BoundingBox
		{
			get
			{
				Vector3 stanceBoxSize = this.StanceBoxSize;
				Vector3 position = base.Position;
				return new BoundingBox(position - new Vector3(stanceBoxSize.X / 2f, 0f, stanceBoxSize.Z / 2f), position + new Vector3(stanceBoxSize.X / 2f, stanceBoxSize.Y, stanceBoxSize.Z / 2f));
			}
		}

		// Token: 0x17000166 RID: 358
		// (get) Token: 0x0600111D RID: 4381 RVA: 0x000A7C79 File Offset: 0x000A5E79
		public ReadOnlyList<ComponentBody> ChildBodies
		{
			get
			{
				return new ReadOnlyList<ComponentBody>(this.m_childBodies);
			}
		}

		// Token: 0x17000167 RID: 359
		// (get) Token: 0x0600111E RID: 4382 RVA: 0x000A7C86 File Offset: 0x000A5E86
		// (set) Token: 0x0600111F RID: 4383 RVA: 0x000A7C90 File Offset: 0x000A5E90
		public ComponentBody ParentBody
		{
			get
			{
				return this.m_parentBody;
			}
			set
			{
				if (value != this.m_parentBody)
				{
					if (this.m_parentBody != null)
					{
						this.m_parentBody.m_childBodies.Remove(this);
					}
					this.m_parentBody = value;
					if (this.m_parentBody != null)
					{
						this.m_parentBody.m_childBodies.Add(this);
					}
				}
			}
		}

		// Token: 0x17000168 RID: 360
		// (get) Token: 0x06001120 RID: 4384 RVA: 0x000A7CE0 File Offset: 0x000A5EE0
		// (set) Token: 0x06001121 RID: 4385 RVA: 0x000A7CE8 File Offset: 0x000A5EE8
		public Vector3 ParentBodyPositionOffset { get; set; }

		// Token: 0x17000169 RID: 361
		// (get) Token: 0x06001122 RID: 4386 RVA: 0x000A7CF1 File Offset: 0x000A5EF1
		// (set) Token: 0x06001123 RID: 4387 RVA: 0x000A7CF9 File Offset: 0x000A5EF9
		public Quaternion ParentBodyRotationOffset { get; set; }

		// Token: 0x1700016A RID: 362
		// (get) Token: 0x06001124 RID: 4388 RVA: 0x000A7D02 File Offset: 0x000A5F02
		public UpdateOrder UpdateOrder
		{
			get
			{
				if (this.m_parentBody == null)
				{
					return UpdateOrder.Body;
				}
				return this.m_parentBody.UpdateOrder + 1;
			}
		}

		// Token: 0x06001125 RID: 4389 RVA: 0x000A7D1C File Offset: 0x000A5F1C
		static ComponentBody()
		{
			List<Vector3> list = new List<Vector3>();
			for (int i = -2; i <= 2; i++)
			{
				for (int j = -2; j <= 2; j++)
				{
					for (int k = -2; k <= 2; k++)
					{
						Vector3 item = new Vector3(0.25f * (float)i, 0.25f * (float)j, 0.25f * (float)k);
						list.Add(item);
					}
				}
			}
			list.Sort((Vector3 o1, Vector3 o2) => Comparer<float>.Default.Compare(o1.LengthSquared(), o2.LengthSquared()));
			ComponentBody.m_freeSpaceOffsets = list.ToArray();
		}

		// Token: 0x06001126 RID: 4390 RVA: 0x000A7D9E File Offset: 0x000A5F9E
		public void ApplyImpulse(Vector3 impulse)
		{
			if (CommonLib.WorkType != WorkType.Client)
			{
				CommonLib.Net.QueuePackage(new SubsystemBodyPackage(this, impulse));
				this.ApplyImpulseNet(impulse);
			}
		}

		// Token: 0x06001127 RID: 4391 RVA: 0x000A7DC0 File Offset: 0x000A5FC0
		public void ApplyImpulseNet(Vector3 impulse)
		{
			this.m_totalImpulse += impulse;
		}

		// Token: 0x06001128 RID: 4392 RVA: 0x000A7DD4 File Offset: 0x000A5FD4
		public void ApplyDirectMove(Vector3 directMove)
		{
			this.m_directMove += directMove;
		}

		// Token: 0x06001129 RID: 4393 RVA: 0x000A7DE8 File Offset: 0x000A5FE8
		public bool IsChildOfBody(ComponentBody componentBody)
		{
			return this.ParentBody == componentBody || (this.ParentBody != null && this.ParentBody.IsChildOfBody(componentBody));
		}

		// Token: 0x0600112A RID: 4394 RVA: 0x000A7E0C File Offset: 0x000A600C
		public override void Load(ValuesDictionary valuesDictionary, IdToEntityMap idToEntityMap)
		{
			base.Load(valuesDictionary, idToEntityMap);
			this.m_subsystemTime = base.Project.FindSubsystem<SubsystemTime>(true);
			this.m_subsystemTerrain = base.Project.FindSubsystem<SubsystemTerrain>(true);
			this.m_subsystemBodies = base.Project.FindSubsystem<SubsystemBodies>(true);
			this.m_subsystemMovingBlocks = base.Project.FindSubsystem<SubsystemMovingBlocks>(true);
			this.m_subsystemAudio = base.Project.FindSubsystem<SubsystemAudio>(true);
			this.m_subsystemParticles = base.Project.FindSubsystem<SubsystemParticles>(true);
			this.m_subsystemBlockBehaviors = base.Project.FindSubsystem<SubsystemBlockBehaviors>(true);
			this.m_subsystemFluidBlockBehavior = base.Project.FindSubsystem<SubsystemFluidBlockBehavior>(true);
			this.CanCrouch = (base.Entity.FindComponent<ComponentPlayer>() != null);
			this.BoxSize = valuesDictionary.GetValue<Vector3>("BoxSize");
			this.Mass = valuesDictionary.GetValue<float>("Mass");
			this.Density = valuesDictionary.GetValue<float>("Density");
			this.AirDrag = valuesDictionary.GetValue<Vector2>("AirDrag");
			this.WaterDrag = valuesDictionary.GetValue<Vector2>("WaterDrag");
			this.WaterSwayAngle = valuesDictionary.GetValue<float>("WaterSwayAngle");
			this.WaterTurnSpeed = valuesDictionary.GetValue<float>("WaterTurnSpeed");
			this.Velocity = valuesDictionary.GetValue<Vector3>("Velocity");
			this.MaxSmoothRiseHeight = valuesDictionary.GetValue<float>("MaxSmoothRiseHeight");
			object i = valuesDictionary.GetValue<object>("ParentBody");
			if (i is ushort)
			{
				this.parentEntityId = (ushort)i;
			}
			this.ParentBodyPositionOffset = valuesDictionary.GetValue<Vector3>("ParentBodyPositionOffset");
			this.ParentBodyRotationOffset = valuesDictionary.GetValue<Quaternion>("ParentBodyRotationOffset");
			this.IsSmoothRiseEnabled = true;
			this.IsGravityEnabled = true;
			this.IsGroundDragEnabled = true;
			this.IsWaterDragEnabled = true;
			this.Player = base.Entity.FindComponent<ComponentPlayer>();
			this.Locomotion = base.Entity.FindComponent<ComponentLocomotion>();
			this.BirdModel = base.Entity.FindComponent<ComponentBirdModel>();
			if (this.parentEntityId > 0)
			{
				Entity entity = idToEntityMap.FindEntity((int)this.parentEntityId);
				if (entity != null)
				{
					this.ParentBody = entity.FindComponent<ComponentBody>();
				}
			}
			this.m_crushInjureTime = 1f;
			this.netPosition = new NetPosition(this.Position);
			this.netRotation = new NetRotation(base.Rotation);
			this.netVelocity = new NetVelocity(this.Velocity);
		}

		// Token: 0x0600112B RID: 4395 RVA: 0x000A8054 File Offset: 0x000A6254
		public override void Save(ValuesDictionary valuesDictionary, EntityToIdMap entityToIdMap)
		{
			base.Save(valuesDictionary, entityToIdMap);
			if (this.Velocity != Vector3.Zero)
			{
				valuesDictionary.SetValue<Vector3>("Velocity", this.Velocity);
			}
			if (this.ParentBody != null)
			{
				valuesDictionary.SetValue<ushort>("ParentBody", this.ParentBody.Entity.EntityId);
				valuesDictionary.SetValue<Vector3>("ParentBodyPositionOffset", this.ParentBodyPositionOffset);
				valuesDictionary.SetValue<Quaternion>("ParentBodyRotationOffset", this.ParentBodyRotationOffset);
				return;
			}
			valuesDictionary.SetValue<int>("ParentBody", 0);
		}

		// Token: 0x0600112C RID: 4396 RVA: 0x000A80E0 File Offset: 0x000A62E0
		public override void OnEntityRemoved()
		{
			this.ParentBody = null;
			ComponentBody[] array = this.ChildBodies.ToArray<ComponentBody>();
			for (int i = 0; i < array.Length; i++)
			{
				array[i].ParentBody = null;
			}
		}

		// Token: 0x0600112D RID: 4397 RVA: 0x000A811C File Offset: 0x000A631C
		public void ApplyShaking(float strength)
		{
			this.m_shakingStrength += strength;
		}

		// Token: 0x0600112E RID: 4398 RVA: 0x000A812C File Offset: 0x000A632C
		public void Update(float dt)
		{
			if (CommonLib.WorkType == WorkType.Client)
			{
				if ((this.Player != null && !this.Player.PlayerData.IsMainPlayer && this.Player.ComponentBody.ParentBody == null) || (this.Player == null && this.ChildBodies.Count == 0) || (this.ChildBodies.Count > 0 && this.ChildBodies[0].Player != null && !this.ChildBodies[0].Player.PlayerData.IsMainPlayer))
				{
					this.Position = this.netPosition.Get(dt);
					base.Rotation = this.netRotation.Get(dt);
					this.Velocity = this.netVelocity.Get(dt);
				}
				else
				{
					this.netPosition.SetNext(this.Position);
					this.netRotation.SetNext(base.Rotation);
					this.netVelocity.SetNext(this.Velocity);
				}
			}
			if (CommonLib.WorkType == WorkType.Server)
			{
				if ((this.Player != null && !this.Player.PlayerData.IsMainPlayer && this.Player.ComponentBody.ParentBody == null) || (this.Player == null && this.ChildBodies.Count > 0 && this.ChildBodies[0].Player != null && !this.ChildBodies[0].Player.PlayerData.IsMainPlayer))
				{
					this.Position = this.netPosition.Get(dt);
					base.Rotation = this.netRotation.Get(dt);
					this.Velocity = this.netVelocity.Get(dt);
				}
				else
				{
					this.netPosition.SetNext(this.Position);
					this.netRotation.SetNext(base.Rotation);
					this.netVelocity.SetNext(this.Velocity);
				}
			}
			this.Velocity += this.m_totalImpulse;
			this.m_totalImpulse = Vector3.Zero;
			if (this.m_parentBody != null || this.m_velocity.LengthSquared() > 9.9999994E-11f || this.m_directMove != Vector3.Zero || this.m_targetCrouchFactor != this.m_crouchFactor)
			{
				this.m_stoppedTime = 0f;
			}
			else
			{
				this.m_stoppedTime += dt;
				if (this.m_stoppedTime > 0.5f && !Time.PeriodicEvent(0.25, 0.0))
				{
					return;
				}
			}
			if (this.m_targetCrouchFactor > this.m_crouchFactor)
			{
				this.Velocity += new Vector3(0f, 1E-06f, 0f);
				this.m_crouchFactor = MathUtils.Min(this.m_crouchFactor + 2f * dt, this.m_targetCrouchFactor);
			}
			if (this.m_targetCrouchFactor < this.m_crouchFactor)
			{
				this.Velocity += new Vector3(0f, 1E-06f, 0f);
				if (base.Entity.FindComponent<ComponentRider>().Mount == null)
				{
					this.m_crouchFactor = MathUtils.Max(this.m_crouchFactor - 2f * dt, this.m_targetCrouchFactor);
				}
			}
			Vector3 position = base.Position;
			TerrainChunk chunkAtCell = this.m_subsystemTerrain.Terrain.GetChunkAtCell(Terrain.ToCell(position.X), Terrain.ToCell(position.Z));
			if (chunkAtCell == null || chunkAtCell.State <= TerrainChunkState.InvalidContents4)
			{
				this.Velocity = Vector3.Zero;
				return;
			}
			this.m_bodiesCollisionBoxes.Clear();
			this.FindBodiesCollisionBoxes(position, this.m_bodiesCollisionBoxes);
			this.m_movingBlocksCollisionBoxes.Clear();
			this.FindMovingBlocksCollisionBoxes(position, this.m_movingBlocksCollisionBoxes);
			if (!this.MoveToFreeSpace(0.6f))
			{
				this.m_crouchFactor = (this.CanCrouch ? 1f : 0f);
				this.m_targetCrouchFactor = (this.CanCrouch ? 1f : 0f);
				if (!this.MoveToFreeSpace(float.PositiveInfinity))
				{
					ComponentHealth componentHealth = base.Entity.FindComponent<ComponentHealth>();
					if (componentHealth != null)
					{
						if (this.m_crushInjureTime >= 1f)
						{
							componentHealth.Injure(0.15f, null, true, "Crushed");
							ComponentPlayer componentPlayer = base.Entity.FindComponent<ComponentPlayer>();
							if (componentPlayer != null)
							{
								componentPlayer.ComponentGui.DisplaySmallMessage("你卡住了", Color.White, true, true);
							}
							this.m_crushInjureTime = 0f;
						}
						componentHealth.m_redScreenFactor = 1f;
						this.m_crushInjureTime += dt;
						return;
					}
					base.Project.RemoveEntity(base.Entity, true);
					return;
				}
				else
				{
					this.m_crushInjureTime = 1f;
				}
			}
			if (this.IsGravityEnabled)
			{
				this.m_velocity.Y = this.m_velocity.Y - 10f * dt;
				if (this.ImmersionFactor > 0f)
				{
					float num = this.ImmersionFactor * (1f + 0.03f * MathUtils.Sin((float)MathUtils.Remainder(2.0 * this.m_subsystemTime.GameTime, 6.2831854820251465)));
					this.m_velocity.Y = this.m_velocity.Y + 10f * (1f / this.Density * num) * dt;
				}
			}
			float num2 = MathUtils.Saturate(this.AirDrag.X * dt);
			float num3 = MathUtils.Saturate(this.AirDrag.Y * dt);
			this.m_velocity.X = this.m_velocity.X * (1f - num2);
			this.m_velocity.Y = this.m_velocity.Y * (1f - num3);
			this.m_velocity.Z = this.m_velocity.Z * (1f - num2);
			if (this.IsWaterDragEnabled && this.ImmersionFactor > 0f && this.ImmersionFluidBlock != null)
			{
				Vector2? vector = this.m_subsystemFluidBlockBehavior.CalculateFlowSpeed(Terrain.ToCell(position.X), Terrain.ToCell(position.Y), Terrain.ToCell(position.Z));
				Vector3 vector2 = (vector != null) ? new Vector3(vector.Value.X, 0f, vector.Value.Y) : Vector3.Zero;
				float num4 = 1f;
				if (this.ImmersionFluidBlock.FrictionFactor != 1f)
				{
					num4 = ((SimplexNoise.Noise((float)MathUtils.Remainder(6.0 * Time.FrameStartTime + (double)(this.GetHashCode() % 1000), 1000.0)) > 0.5f) ? this.ImmersionFluidBlock.FrictionFactor : 1f);
				}
				float f = MathUtils.Saturate(this.WaterDrag.X * num4 * this.ImmersionFactor * dt);
				float f2 = MathUtils.Saturate(this.WaterDrag.Y * num4 * dt);
				this.m_velocity.X = MathUtils.Lerp(this.m_velocity.X, vector2.X, f);
				this.m_velocity.Y = MathUtils.Lerp(this.m_velocity.Y, vector2.Y, f2);
				this.m_velocity.Z = MathUtils.Lerp(this.m_velocity.Z, vector2.Z, f);
				if (this.m_parentBody == null && vector != null && this.StandingOnValue == null)
				{
					if (this.WaterTurnSpeed > 0f)
					{
						float s = MathUtils.Saturate(MathUtils.Lerp(1f, 0f, this.m_velocity.Length()));
						Vector2 vector3 = Vector2.Normalize(vector.Value) * s;
						base.Rotation *= Quaternion.CreateFromAxisAngle(Vector3.UnitY, this.WaterTurnSpeed * (-1f * vector3.X + 0.71f * vector3.Y) * dt);
					}
					if (this.WaterSwayAngle > 0f)
					{
						base.Rotation *= Quaternion.CreateFromAxisAngle(Vector3.UnitX, this.WaterSwayAngle * (float)MathUtils.Sin((double)(200f / this.Mass) * this.m_subsystemTime.GameTime));
					}
				}
			}
			if (this.m_parentBody != null)
			{
				Vector3 v = Vector3.Transform(this.ParentBodyPositionOffset, this.m_parentBody.Rotation) + this.m_parentBody.Position - position;
				this.m_velocity = ((dt > 0f) ? (v / dt) : Vector3.Zero);
				base.Rotation = this.ParentBodyRotationOffset * this.m_parentBody.Rotation;
			}
			this.StandingOnValue = null;
			this.StandingOnBody = null;
			this.StandingOnVelocity = Vector3.Zero;
			Vector3 velocity = this.m_velocity;
			float num5 = this.m_velocity.Length();
			if (num5 > 0f)
			{
				float x = 0.45f * MathUtils.Min(this.StanceBoxSize.X, this.StanceBoxSize.Y, this.StanceBoxSize.Z) / num5;
				float num7;
				for (float num6 = dt; num6 > 0f; num6 -= num7)
				{
					num7 = MathUtils.Min(num6, x);
					this.MoveWithCollision(num7, this.m_velocity * num7 + this.m_directMove);
					this.m_directMove = Vector3.Zero;
				}
			}
			this.CollisionVelocityChange = this.m_velocity - velocity;
			if (this.m_shakingStrength > 1f)
			{
				Vector3 vector4 = default(Vector3);
				vector4.X = this.m_shakingStrength * MathUtils.Sin((float)MathUtils.Remainder(31.0 * this.m_subsystemTime.GameTime, 6.283185307179586));
				vector4.Y = 0.4f * this.m_shakingStrength * MathUtils.Sin((float)MathUtils.Remainder(23.3 * this.m_subsystemTime.GameTime, 6.283185307179586));
				vector4.Z = this.m_shakingStrength * MathUtils.Sin((float)MathUtils.Remainder(27.6 * this.m_subsystemTime.GameTime, 6.283185307179586));
				this.Velocity += vector4 * dt;
				this.m_shakingStrength *= MathUtils.Saturate(1f - 3.5f * dt);
			}
			else
			{
				this.m_shakingStrength = 0f;
			}
			if (this.IsGroundDragEnabled && this.StandingOnValue != null)
			{
				this.m_velocity = Vector3.Lerp(this.m_velocity, this.StandingOnVelocity, 6f * dt);
			}
			if (this.StandingOnValue == null)
			{
			}
			this.UpdateImmersionData();
			if (this.ImmersionFluidBlock is WaterBlock && this.ImmersionDepth > 0.3f && !this.m_fluidEffectsPlayed)
			{
				this.m_fluidEffectsPlayed = true;
				this.m_subsystemAudio.PlayRandomSound("Audio/WaterFallIn", this.m_random.Float(0.75f, 1f), this.m_random.Float(-0.3f, 0f), position, 4f, true);
				this.m_subsystemParticles.AddParticleSystem(new WaterSplashParticleSystem(this.m_subsystemTerrain, position, (this.BoundingBox.Max - this.BoundingBox.Min).Length() > 0.8f));
				return;
			}
			if (this.ImmersionFluidBlock is MagmaBlock && this.ImmersionDepth > 0f && !this.m_fluidEffectsPlayed)
			{
				this.m_fluidEffectsPlayed = true;
				this.m_subsystemAudio.PlaySound("Audio/SizzleLong", 1f, 0f, position, 4f, true);
				this.m_subsystemParticles.AddParticleSystem(new MagmaSplashParticleSystem(this.m_subsystemTerrain, position, (this.BoundingBox.Max - this.BoundingBox.Min).Length() > 0.8f));
				return;
			}
			if (this.ImmersionFluidBlock == null)
			{
				this.m_fluidEffectsPlayed = false;
			}
		}

		// Token: 0x0600112F RID: 4399 RVA: 0x000A8D78 File Offset: 0x000A6F78
		public void UpdateImmersionData()
		{
			Vector3 position = base.Position;
			int x = Terrain.ToCell(position.X);
			int y = Terrain.ToCell(position.Y + 0.01f);
			int z = Terrain.ToCell(position.Z);
			FluidBlock surfaceFluidBlock;
			float? surfaceHeight = this.m_subsystemFluidBlockBehavior.GetSurfaceHeight(x, y, z, out surfaceFluidBlock);
			if (surfaceHeight != null)
			{
				int cellValue = this.m_subsystemTerrain.Terrain.GetCellValue(x, y, z);
				this.ImmersionDepth = MathUtils.Max(surfaceHeight.Value - position.Y, 0f);
				this.ImmersionFactor = MathUtils.Saturate(MathUtils.Pow(this.ImmersionDepth / this.StanceBoxSize.Y, 0.7f));
				this.ImmersionFluidBlock = BlocksManager.FluidBlocks[Terrain.ExtractContents(cellValue)];
				return;
			}
			this.ImmersionDepth = 0f;
			this.ImmersionFactor = 0f;
			this.ImmersionFluidBlock = null;
		}

		// Token: 0x06001130 RID: 4400 RVA: 0x000A8E5C File Offset: 0x000A705C
		public bool MoveToFreeSpace(float maxMoveDistance)
		{
			Vector3 stanceBoxSize = this.StanceBoxSize;
			Vector3 position = base.Position;
			for (int i = 0; i < ComponentBody.m_freeSpaceOffsets.Length; i++)
			{
				Vector3? vector = null;
				Vector3 vector2 = position + ComponentBody.m_freeSpaceOffsets[i];
				if (!(Terrain.ToCell(vector2) != Terrain.ToCell(position)))
				{
					BoundingBox box = new BoundingBox(vector2 - new Vector3(stanceBoxSize.X / 2f, 0f, stanceBoxSize.Z / 2f), vector2 + new Vector3(stanceBoxSize.X / 2f, stanceBoxSize.Y, stanceBoxSize.Z / 2f));
					box.Min += new Vector3(0.01f, this.MaxSmoothRiseHeight + 0.01f, 0.01f);
					box.Max -= new Vector3(0.01f);
					this.m_collisionBoxes.Clear();
					this.FindTerrainCollisionBoxes(box, this.m_collisionBoxes);
					this.m_collisionBoxes.AddRange(this.m_movingBlocksCollisionBoxes);
					this.m_collisionBoxes.AddRange(this.m_bodiesCollisionBoxes);
					if (this.IsColliding(box, this.m_collisionBoxes))
					{
						this.m_stoppedTime = 0f;
						ComponentBody.CollisionBox pushingCollisionBox;
						float num = this.CalculatePushBack(box, 0, this.m_collisionBoxes, out pushingCollisionBox);
						ComponentBody.CollisionBox pushingCollisionBox2;
						float num2 = this.CalculatePushBack(box, 1, this.m_collisionBoxes, out pushingCollisionBox2);
						ComponentBody.CollisionBox pushingCollisionBox3;
						float num3 = this.CalculatePushBack(box, 2, this.m_collisionBoxes, out pushingCollisionBox3);
						float num4 = num * num;
						float num5 = num2 * num2;
						float num6 = num3 * num3;
						List<Vector3> list = new List<Vector3>();
						if (num4 <= num5 && num4 <= num6)
						{
							list.Add(vector2 + new Vector3(num, 0f, 0f));
							if (num5 <= num6)
							{
								list.Add(vector2 + new Vector3(0f, num2, 0f));
								list.Add(vector2 + new Vector3(0f, 0f, num3));
							}
							else
							{
								list.Add(vector2 + new Vector3(0f, 0f, num3));
								list.Add(vector2 + new Vector3(0f, num2, 0f));
							}
						}
						else if (num5 <= num4 && num5 <= num6)
						{
							list.Add(vector2 + new Vector3(0f, num2, 0f));
							if (num4 <= num6)
							{
								list.Add(vector2 + new Vector3(num, 0f, 0f));
								list.Add(vector2 + new Vector3(0f, 0f, num3));
							}
							else
							{
								list.Add(vector2 + new Vector3(0f, 0f, num3));
								list.Add(vector2 + new Vector3(num, 0f, 0f));
							}
						}
						else
						{
							list.Add(vector2 + new Vector3(0f, 0f, num3));
							if (num4 <= num5)
							{
								list.Add(vector2 + new Vector3(num, 0f, 0f));
								list.Add(vector2 + new Vector3(0f, num2, 0f));
							}
							else
							{
								list.Add(vector2 + new Vector3(0f, num2, 0f));
								list.Add(vector2 + new Vector3(num, 0f, 0f));
							}
						}
						using (List<Vector3>.Enumerator enumerator = list.GetEnumerator())
						{
							while (enumerator.MoveNext())
							{
								Vector3 item = enumerator.Current;
								box = new BoundingBox(item - new Vector3(stanceBoxSize.X / 2f, 0f, stanceBoxSize.Z / 2f), item + new Vector3(stanceBoxSize.X / 2f, stanceBoxSize.Y, stanceBoxSize.Z / 2f));
								box.Min += new Vector3(0.02f, this.MaxSmoothRiseHeight + 0.02f, 0.02f);
								box.Max -= new Vector3(0.02f);
								this.m_collisionBoxes.Clear();
								this.FindTerrainCollisionBoxes(box, this.m_collisionBoxes);
								this.m_collisionBoxes.AddRange(this.m_movingBlocksCollisionBoxes);
								this.m_collisionBoxes.AddRange(this.m_bodiesCollisionBoxes);
								if (!this.IsColliding(box, this.m_collisionBoxes))
								{
									vector = new Vector3?(item);
									break;
								}
							}
							goto IL_4E9;
						}
						goto IL_4E0;
					}
					goto IL_4E0;
					IL_4E9:
					if (vector != null && Vector3.Distance(vector.Value, base.Position) <= maxMoveDistance)
					{
						base.Position = vector.Value;
						return true;
					}
					goto IL_516;
					IL_4E0:
					vector = new Vector3?(vector2);
					goto IL_4E9;
				}
				IL_516:;
			}
			return false;
		}

		// Token: 0x06001131 RID: 4401 RVA: 0x000A93B0 File Offset: 0x000A75B0
		public bool MoveToFreeSpace()
		{
			Vector3 boxSize = this.BoxSize;
			Vector3 position = this.Position;
			for (int i = 0; i < ComponentBody.m_freeSpaceOffsets.Length; i++)
			{
				Vector3? vector = null;
				Vector3 vector2 = position + ComponentBody.m_freeSpaceOffsets[i];
				if (!(Terrain.ToCell(vector2) != Terrain.ToCell(position)))
				{
					BoundingBox box = new BoundingBox(vector2 - new Vector3(boxSize.X / 2f, 0f, boxSize.Z / 2f), vector2 + new Vector3(boxSize.X / 2f, boxSize.Y, boxSize.Z / 2f));
					box.Min += new Vector3(0.01f, this.MaxSmoothRiseHeight + 0.01f, 0.01f);
					box.Max -= new Vector3(0.01f);
					this.m_collisionBoxes.Clear();
					this.FindTerrainCollisionBoxes(box, this.m_collisionBoxes);
					this.m_collisionBoxes.AddRange(this.m_movingBlocksCollisionBoxes);
					this.m_collisionBoxes.AddRange(this.m_bodiesCollisionBoxes);
					if (!this.IsColliding(box, this.m_collisionBoxes))
					{
						vector = new Vector3?(vector2);
					}
					else
					{
						this.m_stoppedTime = 0f;
						ComponentBody.CollisionBox pushingCollisionBox;
						float num = this.CalculatePushBack(box, 0, this.m_collisionBoxes, out pushingCollisionBox);
						ComponentBody.CollisionBox pushingCollisionBox2;
						float num2 = this.CalculatePushBack(box, 1, this.m_collisionBoxes, out pushingCollisionBox2);
						ComponentBody.CollisionBox pushingCollisionBox3;
						float num3 = this.CalculatePushBack(box, 2, this.m_collisionBoxes, out pushingCollisionBox3);
						float num4 = num * num;
						float num5 = num2 * num2;
						float num6 = num3 * num3;
						List<Vector3> list = new List<Vector3>();
						if (num4 <= num5 && num4 <= num6)
						{
							list.Add(vector2 + new Vector3(num, 0f, 0f));
							if (num5 <= num6)
							{
								list.Add(vector2 + new Vector3(0f, num2, 0f));
								list.Add(vector2 + new Vector3(0f, 0f, num3));
							}
							else
							{
								list.Add(vector2 + new Vector3(0f, 0f, num3));
								list.Add(vector2 + new Vector3(0f, num2, 0f));
							}
						}
						else if (num5 <= num4 && num5 <= num6)
						{
							list.Add(vector2 + new Vector3(0f, num2, 0f));
							if (num4 <= num6)
							{
								list.Add(vector2 + new Vector3(num, 0f, 0f));
								list.Add(vector2 + new Vector3(0f, 0f, num3));
							}
							else
							{
								list.Add(vector2 + new Vector3(0f, 0f, num3));
								list.Add(vector2 + new Vector3(num, 0f, 0f));
							}
						}
						else
						{
							list.Add(vector2 + new Vector3(0f, 0f, num3));
							if (num4 <= num5)
							{
								list.Add(vector2 + new Vector3(num, 0f, 0f));
								list.Add(vector2 + new Vector3(0f, num2, 0f));
							}
							else
							{
								list.Add(vector2 + new Vector3(0f, num2, 0f));
								list.Add(vector2 + new Vector3(num, 0f, 0f));
							}
						}
						foreach (Vector3 item in list)
						{
							box = new BoundingBox(item - new Vector3(boxSize.X / 2f, 0f, boxSize.Z / 2f), item + new Vector3(boxSize.X / 2f, boxSize.Y, boxSize.Z / 2f));
							box.Min += new Vector3(0.02f, this.MaxSmoothRiseHeight + 0.02f, 0.02f);
							box.Max -= new Vector3(0.02f);
							this.m_collisionBoxes.Clear();
							this.FindTerrainCollisionBoxes(box, this.m_collisionBoxes);
							this.m_collisionBoxes.AddRange(this.m_movingBlocksCollisionBoxes);
							this.m_collisionBoxes.AddRange(this.m_bodiesCollisionBoxes);
							if (!this.IsColliding(box, this.m_collisionBoxes))
							{
								vector = new Vector3?(item);
								break;
							}
						}
					}
					if (vector != null)
					{
						this.Position = vector.Value;
						return true;
					}
				}
			}
			return false;
		}

		// Token: 0x06001132 RID: 4402 RVA: 0x000A98F0 File Offset: 0x000A7AF0
		public void MoveWithCollision(float dt, Vector3 move)
		{
			Vector3 position = base.Position;
			bool isSmoothRising = this.IsSmoothRiseEnabled && this.MaxSmoothRiseHeight > 0f && this.HandleSmoothRise(ref move, position, dt);
			this.HandleAxisCollision(1, move.Y, ref position, isSmoothRising);
			this.HandleAxisCollision(0, move.X, ref position, isSmoothRising);
			this.HandleAxisCollision(2, move.Z, ref position, isSmoothRising);
			this.Position = position;
		}

		// Token: 0x06001133 RID: 4403 RVA: 0x000A9960 File Offset: 0x000A7B60
		public bool HandleSmoothRise(ref Vector3 move, Vector3 position, float dt)
		{
			Vector3 boxSize = this.StanceBoxSize;
			BoundingBox box = new BoundingBox(position - new Vector3(boxSize.X / 2f, 0f, boxSize.Z / 2f), position + new Vector3(boxSize.X / 2f, boxSize.Y, boxSize.Z / 2f));
			box.Min += new Vector3(0.04f, 0f, 0.04f);
			box.Max -= new Vector3(0.04f, 0f, 0.04f);
			this.m_collisionBoxes.Clear();
			this.FindTerrainCollisionBoxes(box, this.m_collisionBoxes);
			this.m_collisionBoxes.AddRange(this.m_movingBlocksCollisionBoxes);
			ComponentBody.CollisionBox pushingCollisionBox;
			float num = MathUtils.Max(this.CalculatePushBack(box, 1, this.m_collisionBoxes, out pushingCollisionBox), 0f);
			if (!BlocksManager.Blocks[Terrain.ExtractContents(pushingCollisionBox.BlockValue)].NoSmoothRise && num > 0.04f)
			{
				float x = MathUtils.Min(4.5f * dt, num);
				move.Y = MathUtils.Max(move.Y, x);
				this.m_velocity.Y = MathUtils.Max(this.m_velocity.Y, 0f);
				this.StandingOnValue = new int?(pushingCollisionBox.BlockValue);
				this.StandingOnBody = pushingCollisionBox.ComponentBody;
				this.m_stoppedTime = 0f;
				return true;
			}
			return false;
		}

		// Token: 0x06001134 RID: 4404 RVA: 0x000A9AEC File Offset: 0x000A7CEC
		public void HandleAxisCollision(int axis, float move, ref Vector3 position, bool isSmoothRising)
		{
			Vector3 boxSize = this.StanceBoxSize;
			this.m_collisionBoxes.Clear();
			if (this.ImmersionFactor <= 0f && this.m_crouchFactor >= 1f && axis != 1)
			{
				this.FindSneakCollisionBoxes(position, new Vector2(boxSize.X - 0.08f, boxSize.Z - 0.08f), this.m_collisionBoxes);
			}
			Vector3 v;
			if (axis != 0)
			{
				if (axis != 1)
				{
					position.Z += move;
					v = new Vector3(0.04f, 0.04f, 0f);
				}
				else
				{
					position.Y += move;
					v = new Vector3(0.04f, 0f, 0.04f);
				}
			}
			else
			{
				position.X += move;
				v = new Vector3(0f, 0.04f, 0.04f);
			}
			BoundingBox boundingBox = new BoundingBox(position - new Vector3(boxSize.X / 2f, 0f, boxSize.Z / 2f) + v, position + new Vector3(boxSize.X / 2f, boxSize.Y, boxSize.Z / 2f) - v);
			this.FindTerrainCollisionBoxes(boundingBox, this.m_collisionBoxes);
			this.m_collisionBoxes.AddRange(this.m_movingBlocksCollisionBoxes);
			ComponentBody.CollisionBox pushingCollisionBox;
			float num;
			if (axis != 1 || isSmoothRising)
			{
				BoundingBox smoothRiseBox = boundingBox;
				Vector3 min = smoothRiseBox.Min;
				min.Y += this.MaxSmoothRiseHeight;
				smoothRiseBox.Min = min;
				num = this.CalculateSmoothRisePushBack(boundingBox, smoothRiseBox, axis, this.m_collisionBoxes, out pushingCollisionBox);
			}
			else
			{
				num = this.CalculatePushBack(boundingBox, axis, this.m_collisionBoxes, out pushingCollisionBox);
			}
			BoundingBox box = new BoundingBox(position - new Vector3(boxSize.X / 2f, 0f, boxSize.Z / 2f) + v, position + new Vector3(boxSize.X / 2f, boxSize.Y, boxSize.Z / 2f) - v);
			ComponentBody.CollisionBox pushingCollisionBox2;
			float num2 = this.CalculatePushBack(box, axis, this.m_bodiesCollisionBoxes, out pushingCollisionBox2);
			if (MathUtils.Abs(num) > MathUtils.Abs(num2))
			{
				if (num == 0f)
				{
					return;
				}
				int num3 = Terrain.ExtractContents(pushingCollisionBox.BlockValue);
				if (BlocksManager.Blocks[num3].HasCollisionBehavior)
				{
					SubsystemBlockBehavior[] blockBehaviors = this.m_subsystemBlockBehaviors.GetBlockBehaviors(num3, null, null);
					for (int i = 0; i < blockBehaviors.Length; i++)
					{
						Vector3 vector = (pushingCollisionBox.Box.Min + pushingCollisionBox.Box.Max) / 2f;
						CellFace cellFace = CellFace.FromAxisAndDirection(Terrain.ToCell(vector.X), Terrain.ToCell(vector.Y), Terrain.ToCell(vector.Z), axis, 0f - ComponentBody.GetVectorComponent(this.m_velocity, axis));
						blockBehaviors[i].OnCollide(cellFace, ComponentBody.GetVectorComponent(this.m_velocity, axis), this);
					}
				}
				if (axis == 0)
				{
					position.X += num;
					this.m_velocity.X = pushingCollisionBox.BlockVelocity.X;
					return;
				}
				if (axis != 1)
				{
					position.Z += num;
					this.m_velocity.Z = pushingCollisionBox.BlockVelocity.Z;
					return;
				}
				position.Y += num;
				this.m_velocity.Y = pushingCollisionBox.BlockVelocity.Y;
				if (move < 0f)
				{
					this.StandingOnValue = new int?(pushingCollisionBox.BlockValue);
					this.StandingOnBody = pushingCollisionBox.ComponentBody;
					this.StandingOnVelocity = pushingCollisionBox.BlockVelocity;
					return;
				}
			}
			else
			{
				if (num2 == 0f)
				{
					return;
				}
				ComponentBody componentBody = pushingCollisionBox2.ComponentBody;
				if (axis != 0)
				{
					if (axis != 1)
					{
						ComponentBody.InelasticCollision(this.m_velocity.Z, componentBody.m_velocity.Z, this.Mass, componentBody.Mass, 0.5f, out this.m_velocity.Z, out componentBody.m_velocity.Z);
						position.Z += num2;
					}
					else
					{
						ComponentBody.InelasticCollision(this.m_velocity.Y, componentBody.m_velocity.Y, this.Mass, componentBody.Mass, 0.5f, out this.m_velocity.Y, out componentBody.m_velocity.Y);
						position.Y += num2;
						if (move < 0f)
						{
							this.StandingOnValue = new int?(pushingCollisionBox2.BlockValue);
							this.StandingOnBody = pushingCollisionBox2.ComponentBody;
							this.StandingOnVelocity = new Vector3(componentBody.m_velocity.X, 0f, componentBody.m_velocity.Z);
						}
					}
				}
				else
				{
					ComponentBody.InelasticCollision(this.m_velocity.X, componentBody.m_velocity.X, this.Mass, componentBody.Mass, 0.5f, out this.m_velocity.X, out componentBody.m_velocity.X);
					position.X += num2;
				}
				if (CommonLib.WorkType == WorkType.Client && this.Player != null && this.Player.PlayerData.IsMainPlayer)
				{
					CommonLib.Net.QueuePackage(new SubsystemBodyPackage(this, componentBody, componentBody.m_velocity));
				}
				Action<ComponentBody> collidedWithBody = this.CollidedWithBody;
				if (collidedWithBody != null)
				{
					collidedWithBody(componentBody);
				}
				Action<ComponentBody> collidedWithBody2 = componentBody.CollidedWithBody;
				if (collidedWithBody2 == null)
				{
					return;
				}
				collidedWithBody2(this);
			}
		}

		// Token: 0x06001135 RID: 4405 RVA: 0x000AA090 File Offset: 0x000A8290
		public void FindBodiesCollisionBoxes(Vector3 position, DynamicArray<ComponentBody.CollisionBox> result)
		{
			this.m_componentBodies.Clear();
			this.m_subsystemBodies.FindBodiesAroundPoint(new Vector2(position.X, position.Z), 4f, this.m_componentBodies);
			for (int i = 0; i < this.m_componentBodies.Count; i++)
			{
				ComponentBody componentBody = this.m_componentBodies.Array[i];
				if (componentBody != this && componentBody != this.m_parentBody && componentBody.m_parentBody != this)
				{
					result.Add(new ComponentBody.CollisionBox
					{
						Box = componentBody.BoundingBox,
						ComponentBody = componentBody
					});
				}
			}
		}

		// Token: 0x06001136 RID: 4406 RVA: 0x000AA130 File Offset: 0x000A8330
		public void FindMovingBlocksCollisionBoxes(Vector3 position, DynamicArray<ComponentBody.CollisionBox> result)
		{
			Vector3 boxSize = this.StanceBoxSize;
			BoundingBox boundingBox = new BoundingBox(position - new Vector3(boxSize.X / 2f, 0f, boxSize.Z / 2f), position + new Vector3(boxSize.X / 2f, boxSize.Y, boxSize.Z / 2f));
			boundingBox.Min -= new Vector3(1f);
			boundingBox.Max += new Vector3(1f);
			this.m_movingBlockSets.Clear();
			this.m_subsystemMovingBlocks.FindMovingBlocks(boundingBox, false, this.m_movingBlockSets);
			for (int i = 0; i < this.m_movingBlockSets.Count; i++)
			{
				IMovingBlockSet movingBlockSet = this.m_movingBlockSets.Array[i];
				for (int j = 0; j < movingBlockSet.Blocks.Count; j++)
				{
					MovingBlock movingBlock = movingBlockSet.Blocks[j];
					int num = Terrain.ExtractContents(movingBlock.Value);
					Block block = BlocksManager.Blocks[num];
					if (block.IsCollidable)
					{
						BoundingBox[] customCollisionBoxes = block.GetCustomCollisionBoxes(this.m_subsystemTerrain, movingBlock.Value);
						Vector3 v = new Vector3(movingBlock.Offset) + movingBlockSet.Position;
						for (int k = 0; k < customCollisionBoxes.Length; k++)
						{
							result.Add(new ComponentBody.CollisionBox
							{
								Box = new BoundingBox(v + customCollisionBoxes[k].Min, v + customCollisionBoxes[k].Max),
								BlockValue = movingBlock.Value,
								BlockVelocity = movingBlockSet.CurrentVelocity
							});
						}
					}
				}
			}
		}

		// Token: 0x06001137 RID: 4407 RVA: 0x000AA31C File Offset: 0x000A851C
		public void FindTerrainCollisionBoxes(BoundingBox box, DynamicArray<ComponentBody.CollisionBox> result)
		{
			Point3 point = Terrain.ToCell(box.Min);
			Point3 point2 = Terrain.ToCell(box.Max);
			point.Y = MathUtils.Max(point.Y, 0);
			point2.Y = MathUtils.Min(point2.Y, 255);
			if (point.Y > point2.Y)
			{
				return;
			}
			for (int i = point.X; i <= point2.X; i++)
			{
				for (int j = point.Z; j <= point2.Z; j++)
				{
					TerrainChunk chunkAtCell = this.m_subsystemTerrain.Terrain.GetChunkAtCell(i, j);
					if (chunkAtCell != null)
					{
						int num = TerrainChunk.CalculateCellIndex(i & 15, point.Y, j & 15);
						int num2 = point.Y;
						int x = chunkAtCell.Coords.X * 16 + (i & 15);
						int z = chunkAtCell.Coords.Y * 16 + (j & 15);
						if (!this.AllowPlayerPass(x, z))
						{
							Block block = BlocksManager.Blocks[46];
							BoundingBox[] customCollisionBoxes = block.GetCustomCollisionBoxes(this.m_subsystemTerrain, 46);
							Vector3 v = new Vector3((float)i, (float)num2, (float)j);
							for (int k = 0; k < customCollisionBoxes.Length; k++)
							{
								result.Add(new ComponentBody.CollisionBox
								{
									Box = new BoundingBox(v + customCollisionBoxes[k].Min, v + customCollisionBoxes[k].Max),
									BlockValue = 46
								});
							}
						}
						else
						{
							while (num2 <= point2.Y)
							{
								int cellValueFast = chunkAtCell.GetCellValueFast(num);
								int num3 = Terrain.ExtractContents(cellValueFast);
								if (num3 != 0)
								{
									Block block2 = BlocksManager.Blocks[num3];
									if (block2.IsCollidable)
									{
										BoundingBox[] customCollisionBoxes2 = block2.GetCustomCollisionBoxes(this.m_subsystemTerrain, cellValueFast);
										Vector3 v2 = new Vector3((float)i, (float)num2, (float)j);
										for (int l = 0; l < customCollisionBoxes2.Length; l++)
										{
											result.Add(new ComponentBody.CollisionBox
											{
												Box = new BoundingBox(v2 + customCollisionBoxes2[l].Min, v2 + customCollisionBoxes2[l].Max),
												BlockValue = cellValueFast
											});
										}
									}
								}
								num2++;
								num++;
							}
						}
					}
				}
			}
		}

		// Token: 0x06001138 RID: 4408 RVA: 0x000AA588 File Offset: 0x000A8788
		public bool AllowPlayerPass(int x, int z)
		{
			Territoriy territoriy;
			if (this.Player == null || !SubsystemBedrockBlockBehavior.CheckIsInTerritoriyBorder(x, z, out territoriy) || !territoriy.IsVisible)
			{
				return true;
			}
			if (SubsystemBedrockBlockBehavior.AllowPlayerAction(this.Player, territoriy))
			{
				return true;
			}
			if (this.m_subsystemTime.PeriodicGameTimeEvent(1.0, 0.0))
			{
				this.Player.ComponentGui.DisplaySmallMessage("你没有通过该领地的权限", Color.Yellow, false, true);
			}
			return false;
		}

		// Token: 0x06001139 RID: 4409 RVA: 0x000AA600 File Offset: 0x000A8800
		public void FindSneakCollisionBoxes(Vector3 position, Vector2 overhang, DynamicArray<ComponentBody.CollisionBox> result)
		{
			int num = Terrain.ToCell(position.X);
			int num2 = Terrain.ToCell(position.Y);
			int num3 = Terrain.ToCell(position.Z);
			if (BlocksManager.Blocks[this.m_subsystemTerrain.Terrain.GetCellContents(num, num2 - 1, num3)].IsCollidable)
			{
				return;
			}
			bool num4 = position.X < (float)num + 0.5f;
			bool flag = position.Z < (float)num3 + 0.5f;
			if (num4)
			{
				if (flag)
				{
					bool isCollidable = BlocksManager.Blocks[this.m_subsystemTerrain.Terrain.GetCellContents(num, num2 - 1, num3 - 1)].IsCollidable;
					bool isCollidable2 = BlocksManager.Blocks[this.m_subsystemTerrain.Terrain.GetCellContents(num - 1, num2 - 1, num3)].IsCollidable;
					bool isCollidable3 = BlocksManager.Blocks[this.m_subsystemTerrain.Terrain.GetCellContents(num - 1, num2 - 1, num3 - 1)].IsCollidable;
					if ((isCollidable && !isCollidable2) || (!isCollidable && !isCollidable2 && isCollidable3))
					{
						ComponentBody.CollisionBox item = new ComponentBody.CollisionBox
						{
							Box = new BoundingBox(new Vector3((float)num, (float)num2, (float)num3 + overhang.Y), new Vector3((float)(num + 1), (float)(num2 + 1), (float)(num3 + 1))),
							BlockValue = 0
						};
						result.Add(item);
					}
					if ((!isCollidable && isCollidable2) || (!isCollidable && !isCollidable2 && isCollidable3))
					{
						ComponentBody.CollisionBox item = new ComponentBody.CollisionBox
						{
							Box = new BoundingBox(new Vector3((float)num + overhang.X, (float)num2, (float)num3), new Vector3((float)(num + 1), (float)(num2 + 1), (float)(num3 + 1))),
							BlockValue = 0
						};
						result.Add(item);
					}
					if (isCollidable && isCollidable2)
					{
						ComponentBody.CollisionBox item = new ComponentBody.CollisionBox
						{
							Box = new BoundingBox(new Vector3((float)num + overhang.X, (float)num2, (float)num3 + overhang.Y), new Vector3((float)(num + 1), (float)(num2 + 1), (float)(num3 + 1))),
							BlockValue = 0
						};
						result.Add(item);
						return;
					}
				}
				else
				{
					bool isCollidable4 = BlocksManager.Blocks[this.m_subsystemTerrain.Terrain.GetCellContents(num, num2 - 1, num3 + 1)].IsCollidable;
					bool isCollidable5 = BlocksManager.Blocks[this.m_subsystemTerrain.Terrain.GetCellContents(num - 1, num2 - 1, num3)].IsCollidable;
					bool isCollidable6 = BlocksManager.Blocks[this.m_subsystemTerrain.Terrain.GetCellContents(num - 1, num2 - 1, num3 + 1)].IsCollidable;
					if ((isCollidable4 && !isCollidable5) || (!isCollidable4 && !isCollidable5 && isCollidable6))
					{
						ComponentBody.CollisionBox item = new ComponentBody.CollisionBox
						{
							Box = new BoundingBox(new Vector3((float)num, (float)num2, (float)num3), new Vector3((float)(num + 1), (float)(num2 + 1), (float)(num3 + 1) - overhang.Y)),
							BlockValue = 0
						};
						result.Add(item);
					}
					if ((!isCollidable4 && isCollidable5) || (!isCollidable4 && !isCollidable5 && isCollidable6))
					{
						ComponentBody.CollisionBox item = new ComponentBody.CollisionBox
						{
							Box = new BoundingBox(new Vector3((float)num + overhang.X, (float)num2, (float)num3), new Vector3((float)(num + 1), (float)(num2 + 1), (float)(num3 + 1))),
							BlockValue = 0
						};
						result.Add(item);
					}
					if (isCollidable4 && isCollidable5)
					{
						ComponentBody.CollisionBox item = new ComponentBody.CollisionBox
						{
							Box = new BoundingBox(new Vector3((float)num + overhang.X, (float)num2, (float)num3), new Vector3((float)(num + 1), (float)(num2 + 1), (float)(num3 + 1) - overhang.Y)),
							BlockValue = 0
						};
						result.Add(item);
						return;
					}
				}
			}
			else if (flag)
			{
				bool isCollidable7 = BlocksManager.Blocks[this.m_subsystemTerrain.Terrain.GetCellContents(num, num2 - 1, num3 - 1)].IsCollidable;
				bool isCollidable8 = BlocksManager.Blocks[this.m_subsystemTerrain.Terrain.GetCellContents(num + 1, num2 - 1, num3)].IsCollidable;
				bool isCollidable9 = BlocksManager.Blocks[this.m_subsystemTerrain.Terrain.GetCellContents(num + 1, num2 - 1, num3 - 1)].IsCollidable;
				if ((isCollidable7 && !isCollidable8) || (!isCollidable7 && !isCollidable8 && isCollidable9))
				{
					ComponentBody.CollisionBox item = new ComponentBody.CollisionBox
					{
						Box = new BoundingBox(new Vector3((float)num, (float)num2, (float)num3 + overhang.Y), new Vector3((float)(num + 1), (float)(num2 + 1), (float)(num3 + 1))),
						BlockValue = 0
					};
					result.Add(item);
				}
				if ((!isCollidable7 && isCollidable8) || (!isCollidable7 && !isCollidable8 && isCollidable9))
				{
					ComponentBody.CollisionBox item = new ComponentBody.CollisionBox
					{
						Box = new BoundingBox(new Vector3((float)num, (float)num2, (float)num3), new Vector3((float)(num + 1) - overhang.X, (float)(num2 + 1), (float)(num3 + 1))),
						BlockValue = 0
					};
					result.Add(item);
				}
				if (isCollidable7 && isCollidable8)
				{
					ComponentBody.CollisionBox item = new ComponentBody.CollisionBox
					{
						Box = new BoundingBox(new Vector3((float)num, (float)num2, (float)num3 + overhang.Y), new Vector3((float)(num + 1) - overhang.X, (float)(num2 + 1), (float)(num3 + 1))),
						BlockValue = 0
					};
					result.Add(item);
					return;
				}
			}
			else
			{
				bool isCollidable10 = BlocksManager.Blocks[this.m_subsystemTerrain.Terrain.GetCellContents(num, num2 - 1, num3 + 1)].IsCollidable;
				bool isCollidable11 = BlocksManager.Blocks[this.m_subsystemTerrain.Terrain.GetCellContents(num + 1, num2 - 1, num3)].IsCollidable;
				bool isCollidable12 = BlocksManager.Blocks[this.m_subsystemTerrain.Terrain.GetCellContents(num + 1, num2 - 1, num3 + 1)].IsCollidable;
				if ((isCollidable10 && !isCollidable11) || (!isCollidable10 && !isCollidable11 && isCollidable12))
				{
					ComponentBody.CollisionBox item = new ComponentBody.CollisionBox
					{
						Box = new BoundingBox(new Vector3((float)num, (float)num2, (float)num3), new Vector3((float)(num + 1), (float)(num2 + 1), (float)(num3 + 1) - overhang.Y)),
						BlockValue = 0
					};
					result.Add(item);
				}
				if ((!isCollidable10 && isCollidable11) || (!isCollidable10 && !isCollidable11 && isCollidable12))
				{
					ComponentBody.CollisionBox item = new ComponentBody.CollisionBox
					{
						Box = new BoundingBox(new Vector3((float)num, (float)num2, (float)num3), new Vector3((float)(num + 1) - overhang.X, (float)(num2 + 1), (float)(num3 + 1))),
						BlockValue = 0
					};
					result.Add(item);
				}
				if (isCollidable10 && isCollidable11)
				{
					ComponentBody.CollisionBox item = new ComponentBody.CollisionBox
					{
						Box = new BoundingBox(new Vector3((float)num, (float)num2, (float)num3), new Vector3((float)(num + 1) - overhang.X, (float)(num2 + 1), (float)(num3 + 1) - overhang.Y)),
						BlockValue = 0
					};
					result.Add(item);
				}
			}
		}

		// Token: 0x0600113A RID: 4410 RVA: 0x000AACDC File Offset: 0x000A8EDC
		public bool IsColliding(BoundingBox box, DynamicArray<ComponentBody.CollisionBox> collisionBoxes)
		{
			for (int i = 0; i < collisionBoxes.Count; i++)
			{
				if (box.Intersection(collisionBoxes.Array[i].Box))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x0600113B RID: 4411 RVA: 0x000AAD18 File Offset: 0x000A8F18
		public float CalculatePushBack(BoundingBox box, int axis, DynamicArray<ComponentBody.CollisionBox> collisionBoxes, out ComponentBody.CollisionBox pushingCollisionBox)
		{
			pushingCollisionBox = default(ComponentBody.CollisionBox);
			float num = 0f;
			for (int i = 0; i < collisionBoxes.Count; i++)
			{
				float num2 = ComponentBody.CalculateBoxBoxOverlap(ref box, ref collisionBoxes.Array[i].Box, axis);
				if (MathUtils.Abs(num2) > MathUtils.Abs(num))
				{
					num = num2;
					pushingCollisionBox = collisionBoxes.Array[i];
				}
			}
			return num;
		}

		// Token: 0x0600113C RID: 4412 RVA: 0x000AAD84 File Offset: 0x000A8F84
		public float CalculateSmoothRisePushBack(BoundingBox normalBox, BoundingBox smoothRiseBox, int axis, DynamicArray<ComponentBody.CollisionBox> collisionBoxes, out ComponentBody.CollisionBox pushingCollisionBox)
		{
			pushingCollisionBox = default(ComponentBody.CollisionBox);
			float num = 0f;
			for (int i = 0; i < collisionBoxes.Count; i++)
			{
				float num2 = (!BlocksManager.Blocks[Terrain.ExtractContents(collisionBoxes.Array[i].BlockValue)].NoSmoothRise) ? ComponentBody.CalculateBoxBoxOverlap(ref smoothRiseBox, ref collisionBoxes.Array[i].Box, axis) : ComponentBody.CalculateBoxBoxOverlap(ref normalBox, ref collisionBoxes.Array[i].Box, axis);
				if (MathUtils.Abs(num2) > MathUtils.Abs(num))
				{
					num = num2;
					pushingCollisionBox = collisionBoxes.Array[i];
				}
			}
			return num;
		}

		// Token: 0x0600113D RID: 4413 RVA: 0x000AAE38 File Offset: 0x000A9038
		public static float CalculateBoxBoxOverlap(ref BoundingBox b1, ref BoundingBox b2, int axis)
		{
			if (b1.Max.X <= b2.Min.X || b1.Min.X >= b2.Max.X || b1.Max.Y <= b2.Min.Y || b1.Min.Y >= b2.Max.Y || b1.Max.Z <= b2.Min.Z || b1.Min.Z >= b2.Max.Z)
			{
				return 0f;
			}
			if (axis == 0)
			{
				float num13 = b1.Min.X + b1.Max.X;
				float num14 = b2.Min.X + b2.Max.X;
				float num15 = b1.Max.X - b1.Min.X;
				float num16 = b2.Max.X - b2.Min.X;
				float num17 = num14 - num13;
				float num18 = num15 + num16;
				return 0.5f * ((num17 > 0f) ? (num17 - num18) : (num17 + num18));
			}
			if (axis != 1)
			{
				float num19 = b1.Min.Z + b1.Max.Z;
				float num20 = b2.Min.Z + b2.Max.Z;
				float num21 = b1.Max.Z - b1.Min.Z;
				float num22 = b2.Max.Z - b2.Min.Z;
				float num23 = num20 - num19;
				float num24 = num21 + num22;
				return 0.5f * ((num23 > 0f) ? (num23 - num24) : (num23 + num24));
			}
			float num25 = b1.Min.Y + b1.Max.Y;
			float num26 = b2.Min.Y + b2.Max.Y;
			float num27 = b1.Max.Y - b1.Min.Y;
			float num28 = b2.Max.Y - b2.Min.Y;
			float num29 = num26 - num25;
			float num30 = num27 + num28;
			return 0.5f * ((num29 > 0f) ? (num29 - num30) : (num29 + num30));
		}

		// Token: 0x0600113E RID: 4414 RVA: 0x000AB08B File Offset: 0x000A928B
		public static float GetVectorComponent(Vector3 v, int axis)
		{
			if (axis == 0)
			{
				return v.X;
			}
			if (axis != 1)
			{
				return v.Z;
			}
			return v.Y;
		}

		// Token: 0x0600113F RID: 4415 RVA: 0x000AB0AC File Offset: 0x000A92AC
		public static void InelasticCollision(float v1, float v2, float m1, float m2, float cr, out float result1, out float result2)
		{
			float num = 1f / (m1 + m2);
			result1 = (cr * m2 * (v2 - v1) + m1 * v1 + m2 * v2) * num;
			result2 = (cr * m1 * (v1 - v2) + m1 * v1 + m2 * v2) * num;
		}

		// Token: 0x04000A38 RID: 2616
		public SubsystemTime m_subsystemTime;

		// Token: 0x04000A39 RID: 2617
		public SubsystemTerrain m_subsystemTerrain;

		// Token: 0x04000A3A RID: 2618
		public SubsystemBodies m_subsystemBodies;

		// Token: 0x04000A3B RID: 2619
		public SubsystemMovingBlocks m_subsystemMovingBlocks;

		// Token: 0x04000A3C RID: 2620
		public SubsystemAudio m_subsystemAudio;

		// Token: 0x04000A3D RID: 2621
		public SubsystemParticles m_subsystemParticles;

		// Token: 0x04000A3E RID: 2622
		public SubsystemBlockBehaviors m_subsystemBlockBehaviors;

		// Token: 0x04000A3F RID: 2623
		public SubsystemFluidBlockBehavior m_subsystemFluidBlockBehavior;

		// Token: 0x04000A40 RID: 2624
		public Game.Random m_random = new Game.Random();

		// Token: 0x04000A41 RID: 2625
		public DynamicArray<ComponentBody.CollisionBox> m_collisionBoxes = new DynamicArray<ComponentBody.CollisionBox>();

		// Token: 0x04000A42 RID: 2626
		public DynamicArray<ComponentBody> m_componentBodies = new DynamicArray<ComponentBody>();

		// Token: 0x04000A43 RID: 2627
		public DynamicArray<IMovingBlockSet> m_movingBlockSets = new DynamicArray<IMovingBlockSet>();

		// Token: 0x04000A44 RID: 2628
		public DynamicArray<ComponentBody.CollisionBox> m_bodiesCollisionBoxes = new DynamicArray<ComponentBody.CollisionBox>();

		// Token: 0x04000A45 RID: 2629
		public DynamicArray<ComponentBody.CollisionBox> m_movingBlocksCollisionBoxes = new DynamicArray<ComponentBody.CollisionBox>();

		// Token: 0x04000A46 RID: 2630
		public ComponentBody m_parentBody;

		// Token: 0x04000A47 RID: 2631
		public List<ComponentBody> m_childBodies = new List<ComponentBody>();

		// Token: 0x04000A48 RID: 2632
		public Vector3 m_velocity;

		// Token: 0x04000A49 RID: 2633
		public Vector3 m_totalImpulse;

		// Token: 0x04000A4A RID: 2634
		public Vector3 m_directMove;

		// Token: 0x04000A4B RID: 2635
		public bool m_fluidEffectsPlayed;

		// Token: 0x04000A4C RID: 2636
		public float m_stoppedTime;

		// Token: 0x04000A4D RID: 2637
		public static Vector3[] m_freeSpaceOffsets;

		// Token: 0x04000A4E RID: 2638
		public static bool DrawBodiesBounds;

		// Token: 0x04000A4F RID: 2639
		public const float SleepThresholdSpeed = 1E-05f;

		// Token: 0x04000A50 RID: 2640
		public const float MaxSpeed = 25f;

		// Token: 0x04000A51 RID: 2641
		public float m_crouchFactor;

		// Token: 0x04000A52 RID: 2642
		public float m_targetCrouchFactor;

		// Token: 0x04000A53 RID: 2643
		public bool CanCrouch;

		// Token: 0x04000A55 RID: 2645
		public float m_crushInjureTime;

		// Token: 0x04000A62 RID: 2658
		public Vector3? SendVelocity;

		// Token: 0x04000A63 RID: 2659
		public Vector3 lastVelocity;

		// Token: 0x04000A6C RID: 2668
		public Action<ComponentBody> CollidedWithBody;

		// Token: 0x04000A6D RID: 2669
		public ComponentPlayer Player;

		// Token: 0x04000A6E RID: 2670
		public ComponentLocomotion Locomotion;

		// Token: 0x04000A6F RID: 2671
		public ComponentBirdModel BirdModel;

		// Token: 0x04000A70 RID: 2672
		private ushort parentEntityId;

		// Token: 0x04000A71 RID: 2673
		public NetPosition netPosition;

		// Token: 0x04000A72 RID: 2674
		public NetRotation netRotation;

		// Token: 0x04000A73 RID: 2675
		public NetVelocity netVelocity;

		// Token: 0x04000A74 RID: 2676
		private float m_shakingStrength;

		// Token: 0x02000605 RID: 1541
		public struct CollisionBox
		{
			// Token: 0x04002059 RID: 8281
			public int BlockValue;

			// Token: 0x0400205A RID: 8282
			public Vector3 BlockVelocity;

			// Token: 0x0400205B RID: 8283
			public ComponentBody ComponentBody;

			// Token: 0x0400205C RID: 8284
			public BoundingBox Box;
		}
	}
}
