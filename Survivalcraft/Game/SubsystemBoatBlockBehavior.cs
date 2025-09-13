using System;
using System.Linq;
using Engine;
using TemplatesDatabase;

namespace Game
{
	// Token: 0x020001B5 RID: 437
	public class SubsystemBoatBlockBehavior : SubsystemBlockBehavior
	{
		// Token: 0x17000074 RID: 116
		// (get) Token: 0x06000B79 RID: 2937 RVA: 0x00074929 File Offset: 0x00072B29
		public override int[] HandledBlocks
		{
			get
			{
				return new int[]
				{
					178
				};
			}
		}

		// Token: 0x06000B7A RID: 2938 RVA: 0x0007493C File Offset: 0x00072B3C
		public override bool OnUse(Ray3 ray, ComponentMiner componentMiner)
		{
			IInventory inventory = componentMiner.Inventory;
			if (Terrain.ExtractContents(componentMiner.ActiveBlockValue) == 178)
			{
				TerrainRaycastResult? terrainRaycastResult = componentMiner.Raycast<TerrainRaycastResult>(ray, RaycastMode.Digging, true, true, true);
				if (terrainRaycastResult != null)
				{
					Vector3 position = terrainRaycastResult.Value.HitPoint(0f);
					DynamicArray<ComponentBody> dynamicArray = new DynamicArray<ComponentBody>();
					this.m_subsystemBodies.FindBodiesInArea(new Vector2(position.X, position.Z) - new Vector2(8f), new Vector2(position.X, position.Z) + new Vector2(8f), dynamicArray);
					if (dynamicArray.Count((ComponentBody b) => b.Entity.ValuesDictionary.DatabaseObject.Name == "Boat") < 6)
					{
						this.m_creatureSpawn.SpawnCreature("Boat", position, true);
						componentMiner.RemoveActiveTool(1);
					}
					else
					{
						ComponentPlayer componentPlayer = componentMiner.ComponentPlayer;
						if (componentPlayer != null)
						{
							componentPlayer.ComponentGui.DisplaySmallMessage(LanguageControl.Get(SubsystemBoatBlockBehavior.fName, 1), Color.White, true, false);
						}
					}
					return true;
				}
			}
			return false;
		}

		// Token: 0x06000B7B RID: 2939 RVA: 0x00074A53 File Offset: 0x00072C53
		public override void Load(ValuesDictionary valuesDictionary)
		{
			base.Load(valuesDictionary);
			this.m_subsystemAudio = base.Project.FindSubsystem<SubsystemAudio>(true);
			this.m_subsystemBodies = base.Project.FindSubsystem<SubsystemBodies>(true);
			this.m_creatureSpawn = base.Project.FindSubsystem<SubsystemCreatureSpawn>();
		}

		// Token: 0x04000760 RID: 1888
		public SubsystemAudio m_subsystemAudio;

		// Token: 0x04000761 RID: 1889
		public SubsystemBodies m_subsystemBodies;

		// Token: 0x04000762 RID: 1890
		public SubsystemCreatureSpawn m_creatureSpawn;

		// Token: 0x04000763 RID: 1891
		public Game.Random m_random = new Game.Random();

		// Token: 0x04000764 RID: 1892
		public static string fName = "SubsystemBoatBlockBehavior";
	}
}
