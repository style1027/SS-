using System;
using System.Collections.Generic;
using Engine;
using Engine.Graphics;

namespace Game
{
	// Token: 0x020000CE RID: 206
	public class PistonBlock : Block, IElectricElementBlock
	{
		// Token: 0x0600044A RID: 1098 RVA: 0x00019EDC File Offset: 0x000180DC
		public override void Initialize()
		{
			Model model = ContentManager.Get<Model>("Models/Pistons", null);
			for (PistonMode pistonMode = PistonMode.Pushing; pistonMode <= PistonMode.StrictPulling; pistonMode++)
			{
				for (int i = 0; i < 2; i++)
				{
					string name = (i == 0) ? "PistonRetracted" : "PistonExtended";
					Matrix boneAbsoluteTransform = BlockMesh.GetBoneAbsoluteTransform(model.FindMesh(name, true).ParentBone);
					for (int j = 0; j < 6; j++)
					{
						int num = PistonBlock.SetFace(PistonBlock.SetIsExtended(PistonBlock.SetMode(0, pistonMode), i != 0), j);
						Matrix k = (j < 4) ? (Matrix.CreateTranslation(0f, -0.5f, 0f) * Matrix.CreateRotationY((float)j * 3.1415927f / 2f + 3.1415927f) * Matrix.CreateTranslation(0.5f, 0.5f, 0.5f)) : ((j != 4) ? (Matrix.CreateTranslation(0f, -0.5f, 0f) * Matrix.CreateRotationX(-1.5707964f) * Matrix.CreateTranslation(0.5f, 0.5f, 0.5f)) : (Matrix.CreateTranslation(0f, -0.5f, 0f) * Matrix.CreateRotationX(1.5707964f) * Matrix.CreateTranslation(0.5f, 0.5f, 0.5f)));
						this.m_blockMeshesByData[num] = new BlockMesh();
						this.m_blockMeshesByData[num].AppendModelMeshPart(model.FindMesh(name, true).MeshParts[0], boneAbsoluteTransform * k, false, false, false, false, Color.White);
						if (i == 0)
						{
							if (pistonMode != PistonMode.Pulling)
							{
								if (pistonMode == PistonMode.StrictPulling)
								{
									this.m_blockMeshesByData[num].TransformTextureCoordinates(Matrix.CreateTranslation(0f, 0.125f, 0f), 1 << j);
								}
							}
							else
							{
								this.m_blockMeshesByData[num].TransformTextureCoordinates(Matrix.CreateTranslation(0f, 0.0625f, 0f), 1 << j);
							}
						}
					}
				}
				Matrix boneAbsoluteTransform2 = BlockMesh.GetBoneAbsoluteTransform(model.FindMesh("PistonRetracted", true).ParentBone);
				this.m_standaloneBlockMeshes[(int)pistonMode] = new BlockMesh();
				this.m_standaloneBlockMeshes[(int)pistonMode].AppendModelMeshPart(model.FindMesh("PistonRetracted", true).MeshParts[0], boneAbsoluteTransform2 * Matrix.CreateTranslation(0f, -0.5f, 0f), false, false, false, false, Color.White);
				if (pistonMode != PistonMode.Pulling)
				{
					if (pistonMode == PistonMode.StrictPulling)
					{
						this.m_standaloneBlockMeshes[(int)pistonMode].TransformTextureCoordinates(Matrix.CreateTranslation(0f, 0.125f, 0f), 4);
					}
				}
				else
				{
					this.m_standaloneBlockMeshes[(int)pistonMode].TransformTextureCoordinates(Matrix.CreateTranslation(0f, 0.0625f, 0f), 4);
				}
			}
		}

		// Token: 0x0600044B RID: 1099 RVA: 0x0001A1B0 File Offset: 0x000183B0
		public override bool IsFaceTransparent(SubsystemTerrain subsystemTerrain, int face, int value)
		{
			int data = Terrain.ExtractData(value);
			int face2 = PistonBlock.GetFace(data);
			return PistonBlock.GetIsExtended(data) && face != face2 && face != CellFace.OppositeFace(face2);
		}

		// Token: 0x0600044C RID: 1100 RVA: 0x0001A1E8 File Offset: 0x000183E8
		public override void GenerateTerrainVertices(BlockGeometryGenerator generator, TerrainGeometry geometry, int value, int x, int y, int z)
		{
			int num = Terrain.ExtractData(value) & 63;
			if (num < this.m_blockMeshesByData.Length && this.m_blockMeshesByData[num] != null)
			{
				generator.GenerateShadedMeshVertices(this, x, y, z, this.m_blockMeshesByData[num], Color.White, null, null, geometry.SubsetOpaque);
			}
		}

		// Token: 0x0600044D RID: 1101 RVA: 0x0001A240 File Offset: 0x00018440
		public override void DrawBlock(PrimitivesRenderer3D primitivesRenderer, int value, Color color, float size, ref Matrix matrix, DrawBlockEnvironmentData environmentData)
		{
			int mode = (int)PistonBlock.GetMode(Terrain.ExtractData(value));
			if (mode < this.m_standaloneBlockMeshes.Length && this.m_standaloneBlockMeshes[mode] != null)
			{
				BlocksManager.DrawMeshBlock(primitivesRenderer, this.m_standaloneBlockMeshes[mode], color, 1f * size, ref matrix, environmentData);
			}
		}

		// Token: 0x0600044E RID: 1102 RVA: 0x0001A289 File Offset: 0x00018489
		public ElectricElement CreateElectricElement(SubsystemElectricity subsystemElectricity, int value, int x, int y, int z)
		{
			return new PistonElectricElement(subsystemElectricity, new Point3(x, y, z));
		}

		// Token: 0x0600044F RID: 1103 RVA: 0x0001A29B File Offset: 0x0001849B
		public ElectricConnectorType? GetConnectorType(SubsystemTerrain terrain, int value, int face, int connectorFace, int x, int y, int z)
		{
			return new ElectricConnectorType?(ElectricConnectorType.Input);
		}

		// Token: 0x06000450 RID: 1104 RVA: 0x0001A2A3 File Offset: 0x000184A3
		public int GetConnectionMask(int value)
		{
			return int.MaxValue;
		}

		// Token: 0x06000451 RID: 1105 RVA: 0x0001A2AA File Offset: 0x000184AA
		public override IEnumerable<int> GetCreativeValues()
		{
			return new PistonBlock.<GetCreativeValues>d__10(-2);
		}

		// Token: 0x06000452 RID: 1106 RVA: 0x0001A2B4 File Offset: 0x000184B4
		public override string GetDisplayName(SubsystemTerrain subsystemTerrain, int value)
		{
			PistonMode mode = PistonBlock.GetMode(Terrain.ExtractData(value));
			if (mode == PistonMode.Pulling)
			{
				return "粘性活塞";
			}
			if (mode != PistonMode.StrictPulling)
			{
				return "活塞";
			}
			return "严格粘性活塞";
		}

		// Token: 0x06000453 RID: 1107 RVA: 0x0001A2E8 File Offset: 0x000184E8
		public override BlockPlacementData GetPlacementValue(SubsystemTerrain subsystemTerrain, ComponentMiner componentMiner, int value, TerrainRaycastResult raycastResult)
		{
			Vector3 forward = Matrix.CreateFromQuaternion(componentMiner.ComponentCreature.ComponentCreatureModel.EyeRotation).Forward;
			float num = float.PositiveInfinity;
			int face = 0;
			for (int i = 0; i < 6; i++)
			{
				float num2 = Vector3.Dot(CellFace.FaceToVector3(i), forward);
				if (num2 < num)
				{
					num = num2;
					face = i;
				}
			}
			int data = Terrain.ExtractData(value);
			return new BlockPlacementData
			{
				Value = Terrain.MakeBlockValue(this.BlockIndex, 0, PistonBlock.SetFace(data, face)),
				CellFace = raycastResult.CellFace
			};
		}

		// Token: 0x06000454 RID: 1108 RVA: 0x0001A380 File Offset: 0x00018580
		public override void GetDropValues(SubsystemTerrain subsystemTerrain, int oldValue, int newValue, int toolLevel, List<BlockDropValue> dropValues, out bool showDebris)
		{
			int data = Terrain.ExtractData(oldValue);
			dropValues.Add(new BlockDropValue
			{
				Value = Terrain.MakeBlockValue(237, 0, PistonBlock.SetFace(PistonBlock.SetIsExtended(data, false), 0)),
				Count = 1
			});
			showDebris = true;
		}

		// Token: 0x06000455 RID: 1109 RVA: 0x0001A3CF File Offset: 0x000185CF
		public static bool GetIsExtended(int data)
		{
			return (data & 1) != 0;
		}

		// Token: 0x06000456 RID: 1110 RVA: 0x0001A3D7 File Offset: 0x000185D7
		public static int SetIsExtended(int data, bool isExtended)
		{
			return (data & -2) | ((isExtended > false) ? 1 : 0);
		}

		// Token: 0x06000457 RID: 1111 RVA: 0x0001A3E2 File Offset: 0x000185E2
		public static PistonMode GetMode(int data)
		{
			return (PistonMode)(data >> 1 & 3);
		}

		// Token: 0x06000458 RID: 1112 RVA: 0x0001A3E9 File Offset: 0x000185E9
		public static int SetMode(int data, PistonMode mode)
		{
			return (data & -7) | (int)((int)(mode & (PistonMode)3) << 1);
		}

		// Token: 0x06000459 RID: 1113 RVA: 0x0001A3F5 File Offset: 0x000185F5
		public static int GetFace(int data)
		{
			return data >> 3 & 7;
		}

		// Token: 0x0600045A RID: 1114 RVA: 0x0001A3FC File Offset: 0x000185FC
		public static int SetFace(int data, int face)
		{
			return (data & -57) | (face & 7) << 3;
		}

		// Token: 0x0600045B RID: 1115 RVA: 0x0001A408 File Offset: 0x00018608
		public static int GetMaxExtension(int data)
		{
			return data >> 6 & 7;
		}

		// Token: 0x0600045C RID: 1116 RVA: 0x0001A40F File Offset: 0x0001860F
		public static int SetMaxExtension(int data, int maxExtension)
		{
			return (data & -449) | (maxExtension & 7) << 6;
		}

		// Token: 0x0600045D RID: 1117 RVA: 0x0001A41E File Offset: 0x0001861E
		public static int GetPullCount(int data)
		{
			return data >> 9 & 7;
		}

		// Token: 0x0600045E RID: 1118 RVA: 0x0001A426 File Offset: 0x00018626
		public static int SetPullCount(int data, int pullCount)
		{
			return (data & -3585) | (pullCount & 7) << 9;
		}

		// Token: 0x0600045F RID: 1119 RVA: 0x0001A436 File Offset: 0x00018636
		public static int GetSpeed(int data)
		{
			return data >> 12 & 7;
		}

		// Token: 0x06000460 RID: 1120 RVA: 0x0001A43E File Offset: 0x0001863E
		public static int SetSpeed(int data, int speed)
		{
			return (data & -12289) | (speed & 3) << 12;
		}

		// Token: 0x06000461 RID: 1121 RVA: 0x0001A44E File Offset: 0x0001864E
		public static bool GetWaitingForTerrain(int data)
		{
			return data >> 14 != 0;
		}

		// Token: 0x06000462 RID: 1122 RVA: 0x0001A457 File Offset: 0x00018657
		public static int SetWaitingForTerrain(int data, bool value)
		{
			return (data & -16385) | ((((value > false) ? 1 : 0) << 14) ? 1 : 0);
		}

		// Token: 0x04000205 RID: 517
		public const int Index = 237;

		// Token: 0x04000206 RID: 518
		public BlockMesh[] m_standaloneBlockMeshes = new BlockMesh[4];

		// Token: 0x04000207 RID: 519
		public BlockMesh[] m_blockMeshesByData = new BlockMesh[48];
	}
}
