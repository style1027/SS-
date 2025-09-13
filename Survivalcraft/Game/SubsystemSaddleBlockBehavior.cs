using System;
using Engine;
using Game.NetWork;
using GameEntitySystem;
using TemplatesDatabase;

namespace Game
{
	// Token: 0x020001F7 RID: 503
	public class SubsystemSaddleBlockBehavior : SubsystemBlockBehavior
	{
		// Token: 0x170000DB RID: 219
		// (get) Token: 0x06000F37 RID: 3895 RVA: 0x000985F8 File Offset: 0x000967F8
		public override int[] HandledBlocks
		{
			get
			{
				return new int[]
				{
					158
				};
			}
		}

		// Token: 0x06000F38 RID: 3896 RVA: 0x00098608 File Offset: 0x00096808
		public override bool OnUse(Ray3 ray, ComponentMiner componentMiner)
		{
			BodyRaycastResult? bodyRaycastResult = componentMiner.Raycast<BodyRaycastResult>(ray, RaycastMode.Interaction, true, true, true);
			if (bodyRaycastResult != null)
			{
				ComponentHealth componentHealth = bodyRaycastResult.Value.ComponentBody.Entity.FindComponent<ComponentHealth>();
				if (componentHealth == null || componentHealth.Health > 0f)
				{
					string entityTemplateName = bodyRaycastResult.Value.ComponentBody.Entity.ValuesDictionary.DatabaseObject.Name + "_Saddled";
					Entity entity = DatabaseManager.CreateEntity(base.Project, entityTemplateName, false);
					if (entity != null && CommonLib.WorkType != WorkType.Client)
					{
						ComponentBody componentBody = entity.FindComponent<ComponentBody>(true);
						componentBody.Position = bodyRaycastResult.Value.ComponentBody.Position;
						componentBody.Rotation = bodyRaycastResult.Value.ComponentBody.Rotation;
						componentBody.Velocity = bodyRaycastResult.Value.ComponentBody.Velocity;
						entity.FindComponent<ComponentSpawn>(true).SpawnDuration = 0f;
						base.Project.RemoveEntity(bodyRaycastResult.Value.ComponentBody.Entity, true);
						base.Project.AddEntity(entity);
						this.m_subsystemAudio.PlaySound("Audio/BlockPlaced", 1f, this.m_random.Float(-0.1f, 0.1f), ray.Position, 1f, true);
						componentMiner.RemoveActiveTool(1);
					}
				}
				return true;
			}
			return false;
		}

		// Token: 0x06000F39 RID: 3897 RVA: 0x0009876C File Offset: 0x0009696C
		public override void Load(ValuesDictionary valuesDictionary)
		{
			base.Load(valuesDictionary);
			this.m_subsystemAudio = base.Project.FindSubsystem<SubsystemAudio>(true);
		}

		// Token: 0x04000900 RID: 2304
		public SubsystemAudio m_subsystemAudio;

		// Token: 0x04000901 RID: 2305
		public Game.Random m_random = new Game.Random();
	}
}
