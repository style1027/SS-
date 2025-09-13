using System;
using Engine;
using Game.NetWork;
using TemplatesDatabase;

namespace Game
{
	// Token: 0x020001DA RID: 474
	public class SubsystemHammerBlockBehavior : SubsystemBlockBehavior
	{
		// Token: 0x170000B2 RID: 178
		// (get) Token: 0x06000E08 RID: 3592 RVA: 0x0008BB98 File Offset: 0x00089D98
		public override int[] HandledBlocks
		{
			get
			{
				return new int[0];
			}
		}

		// Token: 0x06000E09 RID: 3593 RVA: 0x0008BBA0 File Offset: 0x00089DA0
		public override bool OnUse(Ray3 ray, ComponentMiner componentMiner)
		{
			TerrainRaycastResult? terrainRaycastResult = componentMiner.Raycast<TerrainRaycastResult>(ray, RaycastMode.Digging, true, true, true);
			if (terrainRaycastResult != null)
			{
				if (CommonLib.WorkType == WorkType.Local || componentMiner.ComponentPlayer.PlayerData.IsMainPlayer)
				{
					this.m_subsystemFurnitureBlockBehavior.ScanDesign(terrainRaycastResult.Value.CellFace, ray.Direction, componentMiner);
				}
				return true;
			}
			return false;
		}

		// Token: 0x06000E0A RID: 3594 RVA: 0x0008BBFC File Offset: 0x00089DFC
		public override void Load(ValuesDictionary valuesDictionary)
		{
			base.Load(valuesDictionary);
			this.m_subsystemFurnitureBlockBehavior = base.Project.FindSubsystem<SubsystemFurnitureBlockBehavior>(true);
		}

		// Token: 0x04000847 RID: 2119
		public SubsystemFurnitureBlockBehavior m_subsystemFurnitureBlockBehavior;
	}
}
