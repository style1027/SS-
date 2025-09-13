using System;
using Engine;
using GameEntitySystem;
using TemplatesDatabase;

namespace Game
{
	// Token: 0x02000211 RID: 529
	public class ComponentAutoJump : Component, IUpdateable
	{
		// Token: 0x17000137 RID: 311
		// (get) Token: 0x06001099 RID: 4249 RVA: 0x000A4BAF File Offset: 0x000A2DAF
		public UpdateOrder UpdateOrder
		{
			get
			{
				return UpdateOrder.Default;
			}
		}

		// Token: 0x0600109A RID: 4250 RVA: 0x000A4BB4 File Offset: 0x000A2DB4
		public void Update(float dt)
		{
			if ((SettingsManager.AutoJump || this.m_alwaysEnabled) && this.m_subsystemTime.GameTime - this.m_lastAutoJumpTime > 0.25)
			{
				Vector2? lastWalkOrder = this.m_componentCreature.ComponentLocomotion.LastWalkOrder;
				if (lastWalkOrder != null)
				{
					Vector2 vector = new Vector2(this.m_componentCreature.ComponentBody.CollisionVelocityChange.X, this.m_componentCreature.ComponentBody.CollisionVelocityChange.Z);
					if (vector != Vector2.Zero && !this.m_collidedWithBody)
					{
						Vector2 v = Vector2.Normalize(vector);
						Vector3 vector2 = this.m_componentCreature.ComponentBody.Matrix.Right * lastWalkOrder.Value.X + this.m_componentCreature.ComponentBody.Matrix.Forward * lastWalkOrder.Value.Y;
						Vector2 v2 = Vector2.Normalize(new Vector2(vector2.X, vector2.Z));
						bool flag = false;
						Vector3 v3 = Vector3.Zero;
						Vector3 vector3 = Vector3.Zero;
						Vector3 vector4 = Vector3.Zero;
						if (Vector2.Dot(v2, -v) > 0.6f)
						{
							if (Vector2.Dot(v2, Vector2.UnitX) > 0.6f)
							{
								v3 = this.m_componentCreature.ComponentBody.Position + Vector3.UnitX;
								vector3 = v3 - Vector3.UnitZ;
								vector4 = v3 + Vector3.UnitZ;
								flag = true;
							}
							else if (Vector2.Dot(v2, -Vector2.UnitX) > 0.6f)
							{
								v3 = this.m_componentCreature.ComponentBody.Position - Vector3.UnitX;
								vector3 = v3 - Vector3.UnitZ;
								vector4 = v3 + Vector3.UnitZ;
								flag = true;
							}
							else if (Vector2.Dot(v2, Vector2.UnitY) > 0.6f)
							{
								v3 = this.m_componentCreature.ComponentBody.Position + Vector3.UnitZ;
								vector3 = v3 - Vector3.UnitX;
								vector4 = v3 + Vector3.UnitX;
								flag = true;
							}
							else if (Vector2.Dot(v2, -Vector2.UnitY) > 0.6f)
							{
								v3 = this.m_componentCreature.ComponentBody.Position - Vector3.UnitZ;
								vector3 = v3 - Vector3.UnitX;
								vector4 = v3 + Vector3.UnitX;
								flag = true;
							}
						}
						if (flag)
						{
							int cellContents = this.m_subsystemTerrain.Terrain.GetCellContents(Terrain.ToCell(v3.X), Terrain.ToCell(v3.Y), Terrain.ToCell(v3.Z));
							int cellContents2 = this.m_subsystemTerrain.Terrain.GetCellContents(Terrain.ToCell(vector3.X), Terrain.ToCell(vector3.Y), Terrain.ToCell(vector3.Z));
							int cellContents3 = this.m_subsystemTerrain.Terrain.GetCellContents(Terrain.ToCell(vector4.X), Terrain.ToCell(vector4.Y), Terrain.ToCell(vector4.Z));
							int cellContents4 = this.m_subsystemTerrain.Terrain.GetCellContents(Terrain.ToCell(v3.X), Terrain.ToCell(v3.Y) + 1, Terrain.ToCell(v3.Z));
							int cellContents5 = this.m_subsystemTerrain.Terrain.GetCellContents(Terrain.ToCell(vector3.X), Terrain.ToCell(vector3.Y) + 1, Terrain.ToCell(vector3.Z));
							int cellContents6 = this.m_subsystemTerrain.Terrain.GetCellContents(Terrain.ToCell(vector4.X), Terrain.ToCell(vector4.Y) + 1, Terrain.ToCell(vector4.Z));
							Block block = BlocksManager.Blocks[cellContents];
							Block block2 = BlocksManager.Blocks[cellContents2];
							Block block3 = BlocksManager.Blocks[cellContents3];
							Block block4 = BlocksManager.Blocks[cellContents4];
							Block block5 = BlocksManager.Blocks[cellContents5];
							Block block6 = BlocksManager.Blocks[cellContents6];
							if (!block.NoAutoJump && ((block.IsCollidable && !block4.IsCollidable) || (block2.IsCollidable && !block5.IsCollidable) || (block3.IsCollidable && !block6.IsCollidable)))
							{
								this.m_componentCreature.ComponentLocomotion.JumpOrder = MathUtils.Max(this.m_jumpStrength, this.m_componentCreature.ComponentLocomotion.JumpOrder);
								this.m_lastAutoJumpTime = this.m_subsystemTime.GameTime;
							}
						}
					}
				}
			}
			this.m_collidedWithBody = false;
		}

		// Token: 0x0600109B RID: 4251 RVA: 0x000A5064 File Offset: 0x000A3264
		public override void Load(ValuesDictionary valuesDictionary, IdToEntityMap idToEntityMap)
		{
			this.m_subsystemTerrain = base.Project.FindSubsystem<SubsystemTerrain>(true);
			this.m_subsystemTime = base.Project.FindSubsystem<SubsystemTime>(true);
			this.m_componentCreature = base.Entity.FindComponent<ComponentCreature>(true);
			this.m_alwaysEnabled = valuesDictionary.GetValue<bool>("AlwaysEnabled");
			this.m_jumpStrength = valuesDictionary.GetValue<float>("JumpStrength");
			ComponentBody componentBody = this.m_componentCreature.ComponentBody;
			componentBody.CollidedWithBody = (Action<ComponentBody>)Delegate.Combine(componentBody.CollidedWithBody, new Action<ComponentBody>(delegate(ComponentBody <p0>)
			{
				this.m_collidedWithBody = true;
			}));
		}

		// Token: 0x040009ED RID: 2541
		public SubsystemTime m_subsystemTime;

		// Token: 0x040009EE RID: 2542
		public SubsystemTerrain m_subsystemTerrain;

		// Token: 0x040009EF RID: 2543
		public ComponentCreature m_componentCreature;

		// Token: 0x040009F0 RID: 2544
		public double m_lastAutoJumpTime;

		// Token: 0x040009F1 RID: 2545
		public bool m_alwaysEnabled;

		// Token: 0x040009F2 RID: 2546
		public float m_jumpStrength;

		// Token: 0x040009F3 RID: 2547
		public bool m_collidedWithBody;
	}
}
