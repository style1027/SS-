using System;
using Engine;
using TemplatesDatabase;

namespace Game
{
	// Token: 0x020001BA RID: 442
	public class SubsystemBucketBlockBehavior : SubsystemBlockBehavior
	{
		// Token: 0x1700007B RID: 123
		// (get) Token: 0x06000BA3 RID: 2979 RVA: 0x00076071 File Offset: 0x00074271
		public override int[] HandledBlocks
		{
			get
			{
				return new int[]
				{
					90,
					91,
					93,
					110,
					245,
					251,
					252,
					129,
					128
				};
			}
		}

		// Token: 0x06000BA4 RID: 2980 RVA: 0x00076088 File Offset: 0x00074288
		public override bool OnUse(Ray3 ray, ComponentMiner componentMiner)
		{
			IInventory inventory = componentMiner.Inventory;
			int activeBlockValue = componentMiner.ActiveBlockValue;
			int num = Terrain.ExtractContents(activeBlockValue);
			if (num <= 110)
			{
				switch (num)
				{
				case 90:
				{
					object obj = componentMiner.Raycast(ray, RaycastMode.Gathering, true, true, true);
					if (obj is TerrainRaycastResult)
					{
						CellFace cellFace = ((TerrainRaycastResult)obj).CellFace;
						int cellValue = base.SubsystemTerrain.Terrain.GetCellValue(cellFace.X, cellFace.Y, cellFace.Z);
						int num2 = Terrain.ExtractContents(cellValue);
						int data = Terrain.ExtractData(cellValue);
						Block block = BlocksManager.Blocks[num2];
						if (block is WaterBlock && FluidBlock.GetLevel(data) == 0)
						{
							int value = Terrain.ReplaceContents(activeBlockValue, 91);
							inventory.RemoveNetSlotItems(inventory.ActiveSlotIndex, inventory.GetSlotCount(inventory.ActiveSlotIndex));
							if (inventory.GetSlotCount(inventory.ActiveSlotIndex) == 0)
							{
								inventory.AddNetSlotItems(inventory.ActiveSlotIndex, value, 1);
							}
							base.SubsystemTerrain.DestroyCell(0, cellFace.X, cellFace.Y, cellFace.Z, 0, false, false, componentMiner);
							return true;
						}
						if (block is MagmaBlock && FluidBlock.GetLevel(data) == 0)
						{
							int value2 = Terrain.ReplaceContents(activeBlockValue, 93);
							inventory.RemoveNetSlotItems(inventory.ActiveSlotIndex, inventory.GetSlotCount(inventory.ActiveSlotIndex));
							if (inventory.GetSlotCount(inventory.ActiveSlotIndex) == 0)
							{
								inventory.AddNetSlotItems(inventory.ActiveSlotIndex, value2, 1);
							}
							base.SubsystemTerrain.DestroyCell(0, cellFace.X, cellFace.Y, cellFace.Z, 0, false, false, componentMiner);
							return true;
						}
						return false;
					}
					else
					{
						if (obj is BodyRaycastResult)
						{
							ComponentUdder componentUdder = ((BodyRaycastResult)obj).ComponentBody.Entity.FindComponent<ComponentUdder>();
							if (componentUdder != null && componentUdder.Milk(componentMiner))
							{
								int value3 = Terrain.ReplaceContents(activeBlockValue, 110);
								inventory.RemoveNetSlotItems(inventory.ActiveSlotIndex, inventory.GetSlotCount(inventory.ActiveSlotIndex));
								if (inventory.GetSlotCount(inventory.ActiveSlotIndex) == 0)
								{
									inventory.AddNetSlotItems(inventory.ActiveSlotIndex, value3, 1);
								}
								this.m_subsystemAudio.PlaySound("Audio/Milked", 1f, 0f, ray.Position, 2f, true);
							}
							return true;
						}
						return false;
					}
					break;
				}
				case 91:
				{
					TerrainRaycastResult? terrainRaycastResult = componentMiner.Raycast<TerrainRaycastResult>(ray, RaycastMode.Interaction, true, true, true);
					if (terrainRaycastResult != null && componentMiner.Place(terrainRaycastResult.Value, Terrain.MakeBlockValue(18)))
					{
						inventory.RemoveNetSlotItems(inventory.ActiveSlotIndex, 1);
						if (inventory.GetSlotCount(inventory.ActiveSlotIndex) == 0)
						{
							int value4 = Terrain.ReplaceContents(activeBlockValue, 90);
							inventory.AddNetSlotItems(inventory.ActiveSlotIndex, value4, 1);
						}
						return true;
					}
					return false;
				}
				case 92:
					return false;
				case 93:
				{
					TerrainRaycastResult? terrainRaycastResult2 = componentMiner.Raycast<TerrainRaycastResult>(ray, RaycastMode.Interaction, true, true, true);
					if (terrainRaycastResult2 != null)
					{
						if (componentMiner.Place(terrainRaycastResult2.Value, Terrain.MakeBlockValue(92)))
						{
							inventory.RemoveNetSlotItems(inventory.ActiveSlotIndex, 1);
							if (inventory.GetSlotCount(inventory.ActiveSlotIndex) == 0)
							{
								int value5 = Terrain.ReplaceContents(activeBlockValue, 90);
								inventory.AddNetSlotItems(inventory.ActiveSlotIndex, value5, 1);
							}
						}
						return true;
					}
					return false;
				}
				default:
					if (num != 110)
					{
						return false;
					}
					break;
				}
			}
			else if (num - 128 > 1)
			{
				if (num != 245)
				{
					if (num - 251 > 1)
					{
						return false;
					}
					return true;
				}
			}
			else
			{
				TerrainRaycastResult? terrainRaycastResult3 = componentMiner.Raycast<TerrainRaycastResult>(ray, RaycastMode.Digging, true, true, true);
				if (terrainRaycastResult3 != null)
				{
					CellFace cellFace2 = terrainRaycastResult3.Value.CellFace;
					int cellValue2 = base.SubsystemTerrain.Terrain.GetCellValue(cellFace2.X, cellFace2.Y, cellFace2.Z);
					int num3 = Terrain.ExtractContents(cellValue2);
					Block block2 = BlocksManager.Blocks[num3];
					if (block2 is IPaintableBlock)
					{
						Vector3 normal = CellFace.FaceToVector3(terrainRaycastResult3.Value.CellFace.Face);
						Vector3 position = terrainRaycastResult3.Value.HitPoint(0f);
						int? num4 = (num == 128) ? null : new int?(PaintBucketBlock.GetColor(Terrain.ExtractData(activeBlockValue)));
						Color color = (num4 != null) ? SubsystemPalette.GetColor(base.SubsystemTerrain, num4) : new Color(128, 128, 128, 128);
						int value6 = ((IPaintableBlock)block2).Paint(base.SubsystemTerrain, cellValue2, num4);
						base.SubsystemTerrain.ChangeCell(cellFace2.X, cellFace2.Y, cellFace2.Z, value6, true, null);
						componentMiner.DamageActiveTool(1);
						this.m_subsystemAudio.PlayRandomSound("Audio/Paint", 0.4f, this.m_random.Float(-0.1f, 0.1f), componentMiner.ComponentCreature.ComponentBody.Position, 2f, true);
						this.m_subsystemParticles.AddParticleSystem(new PaintParticleSystem(base.SubsystemTerrain, position, normal, color));
					}
					return true;
				}
				return false;
			}
			return true;
		}

		// Token: 0x06000BA5 RID: 2981 RVA: 0x00076565 File Offset: 0x00074765
		public override void Load(ValuesDictionary valuesDictionary)
		{
			base.Load(valuesDictionary);
			this.m_subsystemAudio = base.Project.FindSubsystem<SubsystemAudio>(true);
			this.m_subsystemParticles = base.Project.FindSubsystem<SubsystemParticles>(true);
		}

		// Token: 0x0400077A RID: 1914
		public SubsystemAudio m_subsystemAudio;

		// Token: 0x0400077B RID: 1915
		public SubsystemParticles m_subsystemParticles;

		// Token: 0x0400077C RID: 1916
		public Game.Random m_random = new Game.Random();
	}
}
