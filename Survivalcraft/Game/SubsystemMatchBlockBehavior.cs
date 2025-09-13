using System;
using Engine;
using Game.Server.Event;
using TemplatesDatabase;

namespace Game
{
	// Token: 0x020001E2 RID: 482
	public class SubsystemMatchBlockBehavior : SubsystemBlockBehavior
	{
		// Token: 0x170000BD RID: 189
		// (get) Token: 0x06000E38 RID: 3640 RVA: 0x0008CA43 File Offset: 0x0008AC43
		public override int[] HandledBlocks
		{
			get
			{
				return new int[]
				{
					108
				};
			}
		}

		// Token: 0x06000E39 RID: 3641 RVA: 0x0008CA50 File Offset: 0x0008AC50
		public override bool OnUse(Ray3 ray, ComponentMiner componentMiner)
		{
			object obj = componentMiner.Raycast(ray, RaycastMode.Digging, true, true, true);
			if (obj is TerrainRaycastResult)
			{
				CellFace cellFace = ((TerrainRaycastResult)obj).CellFace;
				if (!FireEventManager.FireTerrain(cellFace, componentMiner))
				{
					return false;
				}
				if (this.m_subsystemExplosivesBlockBehavior.IgniteFuse(cellFace.X, cellFace.Y, cellFace.Z, componentMiner.ComponentPlayer.PlayerData))
				{
					this.m_subsystemAudio.PlaySound("Audio/Match", 1f, this.m_random.Float(-0.1f, 0.1f), ray.Position, 1f, true);
					componentMiner.RemoveActiveTool(1);
					return true;
				}
				if (this.m_subsystemFireBlockBehavior.SetCellOnFire(cellFace.X, cellFace.Y, cellFace.Z, 1f, componentMiner))
				{
					this.m_subsystemAudio.PlaySound("Audio/Match", 1f, this.m_random.Float(-0.1f, 0.1f), ray.Position, 1f, true);
					componentMiner.RemoveActiveTool(1);
					return true;
				}
			}
			else if (obj is BodyRaycastResult)
			{
				if (!FireEventManager.Fire(ray, componentMiner))
				{
					return false;
				}
				ComponentOnFire componentOnFire = ((BodyRaycastResult)obj).ComponentBody.Entity.FindComponent<ComponentOnFire>();
				if (componentOnFire != null)
				{
					if (this.m_subsystemGameInfo.WorldSettings.GameMode < GameMode.Challenging || this.m_random.Float(0f, 1f) < 0.33f)
					{
						componentOnFire.SetOnFire(componentMiner.ComponentCreature, this.m_random.Float(6f, 8f));
					}
					this.m_subsystemAudio.PlaySound("Audio/Match", 1f, this.m_random.Float(-0.1f, 0.1f), ray.Position, 1f, true);
					componentMiner.RemoveActiveTool(1);
					return true;
				}
			}
			return false;
		}

		// Token: 0x06000E3A RID: 3642 RVA: 0x0008CC20 File Offset: 0x0008AE20
		public override void Load(ValuesDictionary valuesDictionary)
		{
			base.Load(valuesDictionary);
			this.m_subsystemAudio = base.Project.FindSubsystem<SubsystemAudio>(true);
			this.m_subsystemGameInfo = base.Project.FindSubsystem<SubsystemGameInfo>(true);
			this.m_subsystemFireBlockBehavior = base.Project.FindSubsystem<SubsystemFireBlockBehavior>(true);
			this.m_subsystemExplosivesBlockBehavior = base.Project.FindSubsystem<SubsystemExplosivesBlockBehavior>(true);
		}

		// Token: 0x04000857 RID: 2135
		public SubsystemAudio m_subsystemAudio;

		// Token: 0x04000858 RID: 2136
		public SubsystemGameInfo m_subsystemGameInfo;

		// Token: 0x04000859 RID: 2137
		public SubsystemFireBlockBehavior m_subsystemFireBlockBehavior;

		// Token: 0x0400085A RID: 2138
		public SubsystemExplosivesBlockBehavior m_subsystemExplosivesBlockBehavior;

		// Token: 0x0400085B RID: 2139
		public Game.Random m_random = new Game.Random();
	}
}
