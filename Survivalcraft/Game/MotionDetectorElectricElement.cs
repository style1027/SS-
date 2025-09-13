using System;
using Engine;

namespace Game
{
	// Token: 0x02000308 RID: 776
	public class MotionDetectorElectricElement : MountedElectricElement
	{
		// Token: 0x06001A2B RID: 6699 RVA: 0x000F22E4 File Offset: 0x000F04E4
		public MotionDetectorElectricElement(SubsystemElectricity subsystemElectricity, CellFace cellFace) : base(subsystemElectricity, cellFace)
		{
			this.m_subsystemBodies = subsystemElectricity.Project.FindSubsystem<SubsystemBodies>(true);
			this.m_subsystemMovingBlocks = subsystemElectricity.Project.FindSubsystem<SubsystemMovingBlocks>(true);
			this.m_subsystemProjectiles = subsystemElectricity.Project.FindSubsystem<SubsystemProjectiles>(true);
			this.m_subsystemPickables = subsystemElectricity.Project.FindSubsystem<SubsystemPickables>(true);
			this.m_center = new Vector3((float)cellFace.X, (float)cellFace.Y, (float)cellFace.Z) + new Vector3(0.5f) - 0.25f * this.m_direction;
			this.m_direction = CellFace.FaceToVector3(cellFace.Face);
			Vector3 vector = Vector3.One - new Vector3(MathUtils.Abs(this.m_direction.X), MathUtils.Abs(this.m_direction.Y), MathUtils.Abs(this.m_direction.Z));
			Vector3 vector2 = this.m_center - 8f * vector;
			Vector3 vector3 = this.m_center + 8f * (vector + this.m_direction);
			this.m_corner1 = new Vector2(vector2.X, vector2.Z);
			this.m_corner2 = new Vector2(vector3.X, vector3.Z);
		}

		// Token: 0x06001A2C RID: 6700 RVA: 0x000F2448 File Offset: 0x000F0648
		public override float GetOutputVoltage(int face)
		{
			return this.m_voltage;
		}

		// Token: 0x06001A2D RID: 6701 RVA: 0x000F2450 File Offset: 0x000F0650
		public override bool Simulate()
		{
			float voltage = this.m_voltage;
			this.m_voltage = this.CalculateMotionVoltage();
			if (this.m_voltage > 0f && voltage == 0f)
			{
				base.SubsystemElectricity.SubsystemAudio.PlaySound("Audio/MotionDetectorClick", 1f, 0f, this.m_center, 1f, true);
			}
			float num = 0.25f * (0.9f + 0.00020000001f * (float)(this.GetHashCode() % 1000));
			base.SubsystemElectricity.QueueElectricElementForSimulation(this, base.SubsystemElectricity.CircuitStep + MathUtils.Max((int)(num / 0.01f), 1));
			return this.m_voltage != voltage;
		}

		// Token: 0x06001A2E RID: 6702 RVA: 0x000F2504 File Offset: 0x000F0704
		public float CalculateMotionVoltage()
		{
			float num = 0f;
			this.m_bodies.Clear();
			this.m_subsystemBodies.FindBodiesInArea(this.m_corner1, this.m_corner2, this.m_bodies);
			for (int i = 0; i < this.m_bodies.Count; i++)
			{
				ComponentBody componentBody = this.m_bodies.Array[i];
				if (componentBody.Velocity.LengthSquared() >= 0.0625f)
				{
					num = MathUtils.Max(num, this.TestPoint(componentBody.Position + new Vector3(0f, 0.5f * componentBody.BoxSize.Y, 0f)));
				}
			}
			foreach (IMovingBlockSet movingBlockSet in this.m_subsystemMovingBlocks.MovingBlockSets)
			{
				if (movingBlockSet.CurrentVelocity.LengthSquared() >= 0.0625f && BoundingBox.Distance(movingBlockSet.BoundingBox(false), this.m_center) <= 8f)
				{
					foreach (MovingBlock block in movingBlockSet.Blocks)
					{
						num = MathUtils.Max(num, this.TestPoint(movingBlockSet.Position + new Vector3(block.Offset) + new Vector3(0.5f)));
					}
				}
			}
			foreach (Projectile projectile in this.m_subsystemProjectiles.Projectiles)
			{
				if (projectile.Velocity.LengthSquared() >= 0.0625f)
				{
					num = MathUtils.Max(num, this.TestPoint(projectile.Position));
				}
			}
			foreach (Pickable pickable in this.m_subsystemPickables.Pickables)
			{
				if (pickable.Velocity.LengthSquared() >= 0.0625f)
				{
					num = MathUtils.Max(num, this.TestPoint(pickable.Position));
				}
			}
			if (num <= 0f)
			{
				return 0f;
			}
			return MathUtils.Lerp(0.51f, 1f, MathUtils.Saturate(num * 1.1f));
		}

		// Token: 0x06001A2F RID: 6703 RVA: 0x000F27A8 File Offset: 0x000F09A8
		public float TestPoint(Vector3 p)
		{
			float num = Vector3.DistanceSquared(p, this.m_center);
			if (num < 64f && Vector3.Dot(Vector3.Normalize(p - (this.m_center - 0.75f * this.m_direction)), this.m_direction) > 0.5f)
			{
				if (base.SubsystemElectricity.SubsystemTerrain.Raycast(this.m_center, p, false, true, delegate(int value, float d)
				{
					Block block = BlocksManager.Blocks[Terrain.ExtractContents(value)];
					return block.IsCollidable && block.BlockIndex != 15 && block.BlockIndex != 60 && block.BlockIndex != 44 && block.BlockIndex != 18;
				}) == null)
				{
					return MathUtils.Saturate(1f - MathUtils.Sqrt(num) / 8f);
				}
			}
			return 0f;
		}

		// Token: 0x040011C2 RID: 4546
		public const float m_range = 8f;

		// Token: 0x040011C3 RID: 4547
		public const float m_speedThreshold = 0.25f;

		// Token: 0x040011C4 RID: 4548
		public const float m_pollingPeriod = 0.25f;

		// Token: 0x040011C5 RID: 4549
		public SubsystemBodies m_subsystemBodies;

		// Token: 0x040011C6 RID: 4550
		public SubsystemMovingBlocks m_subsystemMovingBlocks;

		// Token: 0x040011C7 RID: 4551
		public SubsystemProjectiles m_subsystemProjectiles;

		// Token: 0x040011C8 RID: 4552
		public SubsystemPickables m_subsystemPickables;

		// Token: 0x040011C9 RID: 4553
		public float m_voltage;

		// Token: 0x040011CA RID: 4554
		public Vector3 m_center;

		// Token: 0x040011CB RID: 4555
		public Vector3 m_direction;

		// Token: 0x040011CC RID: 4556
		public Vector2 m_corner1;

		// Token: 0x040011CD RID: 4557
		public Vector2 m_corner2;

		// Token: 0x040011CE RID: 4558
		public DynamicArray<ComponentBody> m_bodies = new DynamicArray<ComponentBody>();
	}
}
