using System;
using System.Linq;
using Engine;
using Game.NetWork;
using Game.NetWork.Packages;
using GameEntitySystem;
using TemplatesDatabase;

namespace Game
{
	// Token: 0x02000253 RID: 595
	public class ComponentRider : Component, IUpdateable
	{
		// Token: 0x1700027C RID: 636
		// (get) Token: 0x06001530 RID: 5424 RVA: 0x000CA7A5 File Offset: 0x000C89A5
		// (set) Token: 0x06001531 RID: 5425 RVA: 0x000CA7AD File Offset: 0x000C89AD
		public ComponentCreature ComponentCreature { get; set; }

		// Token: 0x1700027D RID: 637
		// (get) Token: 0x06001532 RID: 5426 RVA: 0x000CA7B6 File Offset: 0x000C89B6
		public ComponentMount Mount
		{
			get
			{
				if (this.ComponentCreature.ComponentBody.ParentBody != null)
				{
					return this.ComponentCreature.ComponentBody.ParentBody.Entity.FindComponent<ComponentMount>();
				}
				return null;
			}
		}

		// Token: 0x1700027E RID: 638
		// (get) Token: 0x06001533 RID: 5427 RVA: 0x000CA7E6 File Offset: 0x000C89E6
		public UpdateOrder UpdateOrder
		{
			get
			{
				return UpdateOrder.Default;
			}
		}

		// Token: 0x06001534 RID: 5428 RVA: 0x000CA7EC File Offset: 0x000C89EC
		public ComponentMount FindNearestMount()
		{
			Vector2 point = new Vector2(this.ComponentCreature.ComponentBody.Position.X, this.ComponentCreature.ComponentBody.Position.Z);
			this.m_componentBodies.Clear();
			this.m_subsystemBodies.FindBodiesAroundPoint(point, 2.5f, this.m_componentBodies);
			float num = 0f;
			ComponentMount result = null;
			foreach (ComponentMount item in from b in this.m_componentBodies
			select b.Entity.FindComponent<ComponentMount>() into m
			where m != null && m.Entity != base.Entity
			select m)
			{
				float num2 = this.ScoreMount(item, 2.5f);
				if (num2 > num)
				{
					num = num2;
					result = item;
				}
			}
			return result;
		}

		// Token: 0x06001535 RID: 5429 RVA: 0x000CA8E0 File Offset: 0x000C8AE0
		public void StartNetMounting(ComponentMount componentMount)
		{
			this.m_isAnimating = true;
			this.m_animationTime = 0f;
			this.m_isDismounting = false;
			this.ComponentCreature.ComponentBody.ParentBody = componentMount.ComponentBody;
			this.ComponentCreature.ComponentBody.ParentBodyPositionOffset = Vector3.Transform(this.ComponentCreature.ComponentBody.Position - componentMount.ComponentBody.Position, Quaternion.Conjugate(componentMount.ComponentBody.Rotation));
			this.ComponentCreature.ComponentBody.ParentBodyRotationOffset = Quaternion.Conjugate(componentMount.ComponentBody.Rotation) * this.ComponentCreature.ComponentBody.Rotation;
			this.m_targetPositionOffset = componentMount.MountOffset + this.m_riderOffset;
			this.m_targetRotationOffset = Quaternion.Identity;
			this.ComponentCreature.ComponentLocomotion.IsCreativeFlyEnabled = false;
		}

		// Token: 0x06001536 RID: 5430 RVA: 0x000CA9CC File Offset: 0x000C8BCC
		public void StartMounting(ComponentMount componentMount)
		{
			if (!this.m_isAnimating && this.Mount == null)
			{
				ComponentPlayer componentPlayer = base.Entity.FindComponent<ComponentPlayer>();
				if (componentPlayer != null)
				{
					Vector2 v = componentMount.ComponentBody.Position.XZ;
					Territoriy territoriy;
					if (SubsystemBedrockBlockBehavior.CheckIsInTerritoriy((int)MathUtils.Floor(v.X), (int)MathUtils.Floor(v.Y), out territoriy) && !SubsystemBedrockBlockBehavior.AllowPlayerAction(componentPlayer, territoriy))
					{
						componentPlayer.ComponentGui.DisplaySmallMessage("领地内的载具不可乘骑", Color.Yellow, false, false);
						return;
					}
				}
				if (CommonLib.WorkType != WorkType.Client)
				{
					this.StartNetMounting(componentMount);
					CommonLib.Net.QueuePackage(new ComponentMountPackage(this, componentMount, false));
					return;
				}
				CommonLib.Net.QueuePackage(new ComponentMountPackage(this, componentMount, true));
			}
		}

		// Token: 0x06001537 RID: 5431 RVA: 0x000CAA88 File Offset: 0x000C8C88
		public void StartNetDismounting()
		{
			ComponentLocomotion lo = this.ComponentCreature.ComponentBody.Entity.FindComponent<ComponentLocomotion>();
			float x = 0f;
			if (this.Mount == null)
			{
				return;
			}
			if (this.Mount.DismountOffset.X > 0f)
			{
				float s = this.Mount.DismountOffset.X + 0.5f;
				Vector3 vector = 0.5f * (this.ComponentCreature.ComponentBody.BoundingBox.Min + this.ComponentCreature.ComponentBody.BoundingBox.Max);
				TerrainRaycastResult? terrainRaycastResult = this.m_subsystemTerrain.Raycast(vector, vector - s * this.ComponentCreature.ComponentBody.Matrix.Right, false, true, null);
				TerrainRaycastResult? terrainRaycastResult2 = this.m_subsystemTerrain.Raycast(vector, vector + s * this.ComponentCreature.ComponentBody.Matrix.Right, false, true, null);
				x = ((terrainRaycastResult == null) ? (-this.Mount.DismountOffset.X) : ((terrainRaycastResult2 == null) ? this.Mount.DismountOffset.X : ((terrainRaycastResult.Value.Distance <= terrainRaycastResult2.Value.Distance) ? MathUtils.Min(terrainRaycastResult2.Value.Distance, this.Mount.DismountOffset.X) : (0f - MathUtils.Min(terrainRaycastResult.Value.Distance, this.Mount.DismountOffset.X)))));
			}
			this.m_isAnimating = true;
			this.m_animationTime = 0f;
			this.m_isDismounting = true;
			this.m_targetPositionOffset = this.Mount.MountOffset + this.m_riderOffset + new Vector3(x, this.Mount.DismountOffset.Y, this.Mount.DismountOffset.Z);
			this.m_targetRotationOffset = Quaternion.CreateFromAxisAngle(Vector3.UnitY, MathUtils.Sign(x) * MathUtils.DegToRad(60f));
		}

		// Token: 0x06001538 RID: 5432 RVA: 0x000CACBC File Offset: 0x000C8EBC
		public void StartDismounting()
		{
			if (!this.m_isAnimating && this.Mount != null)
			{
				if (CommonLib.WorkType != WorkType.Client)
				{
					this.StartNetDismounting();
					CommonLib.Net.QueuePackage(new ComponentMountPackage(this, false));
					return;
				}
				CommonLib.Net.QueuePackage(new ComponentMountPackage(this, true));
			}
		}

		// Token: 0x06001539 RID: 5433 RVA: 0x000CAD0C File Offset: 0x000C8F0C
		public void Update(float dt)
		{
			if (this.m_isAnimating)
			{
				float f = 8f * dt;
				ComponentBody componentBody = this.ComponentCreature.ComponentBody;
				componentBody.ParentBodyPositionOffset = Vector3.Lerp(componentBody.ParentBodyPositionOffset, this.m_targetPositionOffset, f);
				componentBody.ParentBodyRotationOffset = Quaternion.Slerp(componentBody.ParentBodyRotationOffset, this.m_targetRotationOffset, f);
				this.m_animationTime += dt;
				if (Vector3.DistanceSquared(componentBody.ParentBodyPositionOffset, this.m_targetPositionOffset) < 0.010000001f || this.m_animationTime > 0.75f)
				{
					this.m_isAnimating = false;
					if (this.m_isDismounting)
					{
						if (componentBody.ParentBody != null)
						{
							componentBody.Velocity = componentBody.ParentBody.Velocity;
							componentBody.ParentBody = null;
						}
					}
					else
					{
						componentBody.ParentBodyPositionOffset = this.m_targetPositionOffset;
						componentBody.ParentBodyRotationOffset = this.m_targetRotationOffset;
						this.m_outOfMountTime = 0f;
					}
				}
			}
			ComponentMount mount = this.Mount;
			if (mount != null && !this.m_isAnimating)
			{
				ComponentBody componentBody2 = this.ComponentCreature.ComponentBody;
				ComponentBody parentBody = this.ComponentCreature.ComponentBody.ParentBody;
				float distance = Vector3.DistanceSquared(parentBody.Position + Vector3.Transform(componentBody2.ParentBodyPositionOffset, parentBody.Rotation), componentBody2.Position);
				if (distance > 0.16000001f)
				{
					this.m_outOfMountTime += dt;
				}
				else
				{
					this.m_outOfMountTime = 0f;
				}
				ComponentHealth componentHealth = mount.Entity.FindComponent<ComponentHealth>();
				if ((this.m_outOfMountTime > 0.1f || (componentHealth != null && componentHealth.Health <= 0f) || this.ComponentCreature.ComponentHealth.Health <= 0f) && (CommonLib.WorkType == WorkType.Local || this.ComponentCreature.ComponentBody.Player == null || this.ComponentCreature.ComponentBody.Player.PlayerData.IsMainPlayer))
				{
					this.StartDismounting();
				}
				Vector3 positionOffset = mount.MountOffset + this.m_riderOffset;
				if (this.ComponentCreature.ComponentBody.IsSneaking)
				{
					positionOffset += new Vector3(0f, 0.5f, 0.1f);
				}
				this.ComponentCreature.ComponentBody.ParentBodyPositionOffset = positionOffset;
				this.ComponentCreature.ComponentBody.ParentBodyRotationOffset = Quaternion.Identity;
			}
		}

		// Token: 0x0600153A RID: 5434 RVA: 0x000CAF5C File Offset: 0x000C915C
		public override void Load(ValuesDictionary valuesDictionary, IdToEntityMap idToEntityMap)
		{
			this.m_subsystemBodies = base.Project.FindSubsystem<SubsystemBodies>(true);
			this.m_subsystemTerrain = base.Project.FindSubsystem<SubsystemTerrain>(true);
			this.ComponentCreature = base.Entity.FindComponent<ComponentCreature>(true);
			this.m_riderOffset = valuesDictionary.GetValue<Vector3>("RiderOffset");
		}

		// Token: 0x0600153B RID: 5435 RVA: 0x000CAFB0 File Offset: 0x000C91B0
		public float ScoreMount(ComponentMount componentMount, float maxDistance)
		{
			if (componentMount.ComponentBody.Velocity.LengthSquared() < 1f)
			{
				Vector3 v = componentMount.ComponentBody.Position + Vector3.Transform(componentMount.MountOffset, componentMount.ComponentBody.Rotation) - this.ComponentCreature.ComponentCreatureModel.EyePosition;
				if (v.Length() < maxDistance)
				{
					Vector3 forward = Matrix.CreateFromQuaternion(this.ComponentCreature.ComponentCreatureModel.EyeRotation).Forward;
					if (Vector3.Dot(Vector3.Normalize(v), forward) > 0.33f)
					{
						return maxDistance - v.Length();
					}
				}
			}
			return 0f;
		}

		// Token: 0x04000DCE RID: 3534
		public SubsystemBodies m_subsystemBodies;

		// Token: 0x04000DCF RID: 3535
		public SubsystemTerrain m_subsystemTerrain;

		// Token: 0x04000DD0 RID: 3536
		public DynamicArray<ComponentBody> m_componentBodies = new DynamicArray<ComponentBody>();

		// Token: 0x04000DD1 RID: 3537
		public Vector3 m_riderOffset;

		// Token: 0x04000DD2 RID: 3538
		public float m_animationTime;

		// Token: 0x04000DD3 RID: 3539
		public bool m_isAnimating;

		// Token: 0x04000DD4 RID: 3540
		public bool m_isDismounting;

		// Token: 0x04000DD5 RID: 3541
		public Vector3 m_targetPositionOffset;

		// Token: 0x04000DD6 RID: 3542
		public Quaternion m_targetRotationOffset;

		// Token: 0x04000DD7 RID: 3543
		public float m_outOfMountTime;
	}
}
