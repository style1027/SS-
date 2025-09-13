using System;
using Engine;
using TemplatesDatabase;

namespace Game
{
	// Token: 0x020001C5 RID: 453
	public class SubsystemDoorBlockBehavior : SubsystemBlockBehavior
	{
		// Token: 0x1700008B RID: 139
		// (get) Token: 0x06000CF7 RID: 3319 RVA: 0x00081283 File Offset: 0x0007F483
		public override int[] HandledBlocks
		{
			get
			{
				return new int[]
				{
					56,
					57,
					58
				};
			}
		}

		// Token: 0x06000CF8 RID: 3320 RVA: 0x00081298 File Offset: 0x0007F498
		public bool OpenCloseDoor(int x, int y, int z, bool open)
		{
			int cellValue = base.SubsystemTerrain.Terrain.GetCellValue(x, y, z);
			int num = Terrain.ExtractContents(cellValue);
			if (BlocksManager.Blocks[num] is DoorBlock)
			{
				int data = DoorBlock.SetOpen(Terrain.ExtractData(cellValue), open);
				int value = Terrain.ReplaceData(cellValue, data);
				base.SubsystemTerrain.ChangeCell(x, y, z, value, true, null);
				string name = open ? "Audio/Doors/DoorOpen" : "Audio/Doors/DoorClose";
				base.SubsystemTerrain.Project.FindSubsystem<SubsystemAudio>(true).PlaySound(name, 0.7f, SubsystemDoorBlockBehavior.m_random.Float(-0.1f, 0.1f), new Vector3((float)x, (float)y, (float)z), 4f, true);
				return true;
			}
			return false;
		}

		// Token: 0x06000CF9 RID: 3321 RVA: 0x0008134C File Offset: 0x0007F54C
		public bool IsDoorElectricallyConnected(int x, int y, int z)
		{
			int cellValue = base.SubsystemTerrain.Terrain.GetCellValue(x, y, z);
			int num = Terrain.ExtractContents(cellValue);
			int data = Terrain.ExtractData(cellValue);
			if (BlocksManager.Blocks[num] is DoorBlock)
			{
				int num2 = DoorBlock.IsBottomPart(base.SubsystemTerrain.Terrain, x, y, z) ? y : (y - 1);
				for (int i = num2; i <= num2 + 1; i++)
				{
					ElectricElement electricElement = this.m_subsystemElectricity.GetElectricElement(x, i, z, DoorBlock.GetHingeFace(data));
					if (electricElement != null && electricElement.Connections.Count > 0)
					{
						return true;
					}
				}
			}
			return false;
		}

		// Token: 0x06000CFA RID: 3322 RVA: 0x000813E4 File Offset: 0x0007F5E4
		public override bool OnInteract(TerrainRaycastResult raycastResult, ComponentMiner componentMiner)
		{
			CellFace cellFace = raycastResult.CellFace;
			int cellValue = base.SubsystemTerrain.Terrain.GetCellValue(cellFace.X, cellFace.Y, cellFace.Z);
			int num = Terrain.ExtractContents(cellValue);
			int data = Terrain.ExtractData(cellValue);
			if (num == 56 || !this.IsDoorElectricallyConnected(cellFace.X, cellFace.Y, cellFace.Z))
			{
				bool open = DoorBlock.GetOpen(data);
				return this.OpenCloseDoor(cellFace.X, cellFace.Y, cellFace.Z, !open);
			}
			return true;
		}

		// Token: 0x06000CFB RID: 3323 RVA: 0x00081470 File Offset: 0x0007F670
		public override void OnBlockAdded(int value, int oldValue, int x, int y, int z)
		{
			int cellContents = base.SubsystemTerrain.Terrain.GetCellContents(x, y - 1, z);
			int cellContents2 = base.SubsystemTerrain.Terrain.GetCellContents(x, y + 1, z);
			if (!BlocksManager.Blocks[cellContents].IsTransparent && cellContents2 == 0)
			{
				base.SubsystemTerrain.ChangeCell(x, y + 1, z, value, true, null);
			}
		}

		// Token: 0x06000CFC RID: 3324 RVA: 0x000814D4 File Offset: 0x0007F6D4
		public override void OnBlockRemoved(int value, int newValue, int x, int y, int z)
		{
			if (DoorBlock.IsTopPart(base.SubsystemTerrain.Terrain, x, y, z))
			{
				base.SubsystemTerrain.ChangeCell(x, y - 1, z, 0, true, null);
			}
			if (DoorBlock.IsBottomPart(base.SubsystemTerrain.Terrain, x, y, z))
			{
				base.SubsystemTerrain.ChangeCell(x, y + 1, z, 0, true, null);
			}
		}

		// Token: 0x06000CFD RID: 3325 RVA: 0x0008153C File Offset: 0x0007F73C
		public override void OnNeighborBlockChanged(int x, int y, int z, int neighborX, int neighborY, int neighborZ)
		{
			int cellValue = base.SubsystemTerrain.Terrain.GetCellValue(x, y, z);
			int num = Terrain.ExtractContents(cellValue);
			Block obj = BlocksManager.Blocks[num];
			int data = Terrain.ExtractData(cellValue);
			if (!(obj is DoorBlock))
			{
				return;
			}
			if (neighborX == x && neighborY == y && neighborZ == z)
			{
				if (DoorBlock.IsBottomPart(base.SubsystemTerrain.Terrain, x, y, z))
				{
					int value = Terrain.ReplaceData(base.SubsystemTerrain.Terrain.GetCellValue(x, y + 1, z), data);
					base.SubsystemTerrain.ChangeCell(x, y + 1, z, value, true, null);
				}
				if (DoorBlock.IsTopPart(base.SubsystemTerrain.Terrain, x, y, z))
				{
					int value2 = Terrain.ReplaceData(base.SubsystemTerrain.Terrain.GetCellValue(x, y - 1, z), data);
					base.SubsystemTerrain.ChangeCell(x, y - 1, z, value2, true, null);
				}
			}
			if (DoorBlock.IsBottomPart(base.SubsystemTerrain.Terrain, x, y, z))
			{
				int cellContents = base.SubsystemTerrain.Terrain.GetCellContents(x, y - 1, z);
				if (BlocksManager.Blocks[cellContents].IsTransparent)
				{
					base.SubsystemTerrain.DestroyCell(0, x, y, z, 0, false, false, null);
				}
			}
			if (!DoorBlock.IsBottomPart(base.SubsystemTerrain.Terrain, x, y, z) && !DoorBlock.IsTopPart(base.SubsystemTerrain.Terrain, x, y, z))
			{
				base.SubsystemTerrain.DestroyCell(0, x, y, z, 0, false, false, null);
			}
		}

		// Token: 0x06000CFE RID: 3326 RVA: 0x000816AB File Offset: 0x0007F8AB
		public override void Load(ValuesDictionary valuesDictionary)
		{
			base.Load(valuesDictionary);
			this.m_subsystemElectricity = base.Project.FindSubsystem<SubsystemElectricity>(true);
		}

		// Token: 0x040007BB RID: 1979
		public SubsystemElectricity m_subsystemElectricity;

		// Token: 0x040007BC RID: 1980
		public static Game.Random m_random = new Game.Random();
	}
}
