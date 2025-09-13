using System;
using Engine;
using TemplatesDatabase;

namespace Game
{
	// Token: 0x020001CE RID: 462
	public class SubsystemFenceGateBlockBehavior : SubsystemBlockBehavior
	{
		// Token: 0x17000099 RID: 153
		// (get) Token: 0x06000D6E RID: 3438 RVA: 0x000861F6 File Offset: 0x000843F6
		public override int[] HandledBlocks
		{
			get
			{
				return new int[0];
			}
		}

		// Token: 0x06000D6F RID: 3439 RVA: 0x00086200 File Offset: 0x00084400
		public bool OpenCloseGate(int x, int y, int z, bool open)
		{
			int cellValue = base.SubsystemTerrain.Terrain.GetCellValue(x, y, z);
			int num = Terrain.ExtractContents(cellValue);
			if (BlocksManager.Blocks[num] is FenceGateBlock)
			{
				int data = FenceGateBlock.SetOpen(Terrain.ExtractData(cellValue), open);
				int value = Terrain.ReplaceData(cellValue, data);
				base.SubsystemTerrain.ChangeCell(x, y, z, value, true, null);
				string name = open ? "Audio/Doors/DoorOpen" : "Audio/Doors/DoorClose";
				base.SubsystemTerrain.Project.FindSubsystem<SubsystemAudio>(true).PlaySound(name, 0.7f, SubsystemFenceGateBlockBehavior.m_random.Float(-0.1f, 0.1f), new Vector3((float)x, (float)y, (float)z), 4f, true);
				return true;
			}
			return false;
		}

		// Token: 0x06000D70 RID: 3440 RVA: 0x000862B4 File Offset: 0x000844B4
		public bool IsGateElectricallyConnected(int x, int y, int z)
		{
			int cellValue = base.SubsystemTerrain.Terrain.GetCellValue(x, y, z);
			int num = Terrain.ExtractContents(cellValue);
			int data = Terrain.ExtractData(cellValue);
			if (BlocksManager.Blocks[num] is FenceGateBlock)
			{
				ElectricElement electricElement = this.m_subsystemElectricity.GetElectricElement(x, y, z, FenceGateBlock.GetHingeFace(data));
				if (electricElement != null && electricElement.Connections.Count > 0)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06000D71 RID: 3441 RVA: 0x0008631C File Offset: 0x0008451C
		public override bool OnInteract(TerrainRaycastResult raycastResult, ComponentMiner componentMiner)
		{
			CellFace cellFace = raycastResult.CellFace;
			int cellValue = base.SubsystemTerrain.Terrain.GetCellValue(cellFace.X, cellFace.Y, cellFace.Z);
			int num = Terrain.ExtractContents(cellValue);
			int data = Terrain.ExtractData(cellValue);
			if (num == 166 || !this.IsGateElectricallyConnected(cellFace.X, cellFace.Y, cellFace.Z))
			{
				bool open = FenceGateBlock.GetOpen(data);
				return this.OpenCloseGate(cellFace.X, cellFace.Y, cellFace.Z, !open);
			}
			return true;
		}

		// Token: 0x06000D72 RID: 3442 RVA: 0x000863AA File Offset: 0x000845AA
		public override void Load(ValuesDictionary valuesDictionary)
		{
			base.Load(valuesDictionary);
			this.m_subsystemElectricity = base.Project.FindSubsystem<SubsystemElectricity>(true);
		}

		// Token: 0x040007FC RID: 2044
		public SubsystemElectricity m_subsystemElectricity;

		// Token: 0x040007FD RID: 2045
		public static Game.Random m_random = new Game.Random();
	}
}
