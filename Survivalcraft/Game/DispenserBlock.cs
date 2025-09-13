using System;
using Engine;

namespace Game
{
	// Token: 0x02000060 RID: 96
	public class DispenserBlock : CubeBlock, IElectricElementBlock
	{
		// Token: 0x06000207 RID: 519 RVA: 0x0000EE20 File Offset: 0x0000D020
		public override int GetFaceTextureSlot(int face, int value)
		{
			int direction = DispenserBlock.GetDirection(Terrain.ExtractData(value));
			if (face != direction)
			{
				return 42;
			}
			return 59;
		}

		// Token: 0x06000208 RID: 520 RVA: 0x0000EE44 File Offset: 0x0000D044
		public override BlockPlacementData GetPlacementValue(SubsystemTerrain subsystemTerrain, ComponentMiner componentMiner, int value, TerrainRaycastResult raycastResult)
		{
			Vector3 forward = Matrix.CreateFromQuaternion(componentMiner.ComponentCreature.ComponentCreatureModel.EyeRotation).Forward;
			float num = Vector3.Dot(forward, Vector3.UnitZ);
			float num2 = Vector3.Dot(forward, Vector3.UnitX);
			float num3 = Vector3.Dot(forward, -Vector3.UnitZ);
			float num4 = Vector3.Dot(forward, -Vector3.UnitX);
			float num5 = Vector3.Dot(forward, Vector3.UnitY);
			float num6 = Vector3.Dot(forward, -Vector3.UnitY);
			float num7 = MathUtils.Min(MathUtils.Min(num, num2, num3), MathUtils.Min(num4, num5, num6));
			int direction = 0;
			if (num == num7)
			{
				direction = 0;
			}
			else if (num2 == num7)
			{
				direction = 1;
			}
			else if (num3 == num7)
			{
				direction = 2;
			}
			else if (num4 == num7)
			{
				direction = 3;
			}
			else if (num5 == num7)
			{
				direction = 4;
			}
			else if (num6 == num7)
			{
				direction = 5;
			}
			return new BlockPlacementData
			{
				Value = Terrain.MakeBlockValue(216, 0, DispenserBlock.SetDirection(0, direction)),
				CellFace = raycastResult.CellFace
			};
		}

		// Token: 0x06000209 RID: 521 RVA: 0x0000EF56 File Offset: 0x0000D156
		public static int GetDirection(int data)
		{
			return data & 7;
		}

		// Token: 0x0600020A RID: 522 RVA: 0x0000EF5B File Offset: 0x0000D15B
		public static int SetDirection(int data, int direction)
		{
			return (data & -8) | (direction & 7);
		}

		// Token: 0x0600020B RID: 523 RVA: 0x0000EF65 File Offset: 0x0000D165
		public static DispenserBlock.Mode GetMode(int data)
		{
			if ((data & 8) != 0)
			{
				return DispenserBlock.Mode.Shoot;
			}
			return DispenserBlock.Mode.Dispense;
		}

		// Token: 0x0600020C RID: 524 RVA: 0x0000EF6F File Offset: 0x0000D16F
		public static int SetMode(int data, DispenserBlock.Mode mode)
		{
			return (data & -9) | ((mode != DispenserBlock.Mode.Dispense) ? 8 : 0);
		}

		// Token: 0x0600020D RID: 525 RVA: 0x0000EF7D File Offset: 0x0000D17D
		public static bool GetAcceptsDrops(int data)
		{
			return (data & 16) != 0;
		}

		// Token: 0x0600020E RID: 526 RVA: 0x0000EF86 File Offset: 0x0000D186
		public static int SetAcceptsDrops(int data, bool acceptsDrops)
		{
			return (data & -17) | (acceptsDrops ? 16 : 0);
		}

		// Token: 0x0600020F RID: 527 RVA: 0x0000EF95 File Offset: 0x0000D195
		public ElectricElement CreateElectricElement(SubsystemElectricity subsystemElectricity, int value, int x, int y, int z)
		{
			return new DispenserElectricElement(subsystemElectricity, new Point3(x, y, z));
		}

		// Token: 0x06000210 RID: 528 RVA: 0x0000EFA7 File Offset: 0x0000D1A7
		public ElectricConnectorType? GetConnectorType(SubsystemTerrain terrain, int value, int face, int connectorFace, int x, int y, int z)
		{
			return new ElectricConnectorType?(ElectricConnectorType.Input);
		}

		// Token: 0x06000211 RID: 529 RVA: 0x0000EFAF File Offset: 0x0000D1AF
		public int GetConnectionMask(int value)
		{
			return int.MaxValue;
		}

		// Token: 0x0400011F RID: 287
		public const int Index = 216;

		// Token: 0x020004E8 RID: 1256
		public enum Mode
		{
			// Token: 0x04001C70 RID: 7280
			Dispense,
			// Token: 0x04001C71 RID: 7281
			Shoot
		}
	}
}
