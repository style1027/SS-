using System;
using Engine;
using Engine.Graphics;

namespace Game
{
	// Token: 0x020000CF RID: 207
	public class PistonHeadBlock : Block
	{
		// Token: 0x06000464 RID: 1124 RVA: 0x0001A48C File Offset: 0x0001868C
		public override void Initialize()
		{
			Model model = ContentManager.Get<Model>("Models/Pistons", null);
			for (int i = 0; i < 2; i++)
			{
				string name = (i == 0) ? "PistonHead" : "PistonShaft";
				Matrix boneAbsoluteTransform = BlockMesh.GetBoneAbsoluteTransform(model.FindMesh(name, true).ParentBone);
				for (PistonMode pistonMode = PistonMode.Pushing; pistonMode <= PistonMode.StrictPulling; pistonMode++)
				{
					for (int j = 0; j < 6; j++)
					{
						int num = PistonHeadBlock.SetFace(PistonHeadBlock.SetMode(PistonHeadBlock.SetIsShaft(0, i != 0), pistonMode), j);
						Matrix k = (j < 4) ? (Matrix.CreateTranslation(0f, -0.5f, 0f) * Matrix.CreateRotationY((float)j * 3.1415927f / 2f + 3.1415927f) * Matrix.CreateTranslation(0.5f, 0.5f, 0.5f)) : ((j != 4) ? (Matrix.CreateTranslation(0f, -0.5f, 0f) * Matrix.CreateRotationX(-1.5707964f) * Matrix.CreateTranslation(0.5f, 0.5f, 0.5f)) : (Matrix.CreateTranslation(0f, -0.5f, 0f) * Matrix.CreateRotationX(1.5707964f) * Matrix.CreateTranslation(0.5f, 0.5f, 0.5f)));
						this.m_blockMeshesByData[num] = new BlockMesh();
						this.m_blockMeshesByData[num].AppendModelMeshPart(model.FindMesh(name, true).MeshParts[0], boneAbsoluteTransform * k, false, false, false, false, Color.White);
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
		}

		// Token: 0x06000465 RID: 1125 RVA: 0x0001A6A0 File Offset: 0x000188A0
		public override bool IsFaceTransparent(SubsystemTerrain subsystemTerrain, int face, int value)
		{
			int data = Terrain.ExtractData(value);
			return face != PistonHeadBlock.GetFace(data);
		}

		// Token: 0x06000466 RID: 1126 RVA: 0x0001A6C0 File Offset: 0x000188C0
		public override int GetShadowStrength(int value)
		{
			if (!PistonHeadBlock.GetIsShaft(Terrain.ExtractData(value)))
			{
				return base.GetShadowStrength(value);
			}
			return 0;
		}

		// Token: 0x06000467 RID: 1127 RVA: 0x0001A6D8 File Offset: 0x000188D8
		public override void GenerateTerrainVertices(BlockGeometryGenerator generator, TerrainGeometry geometry, int value, int x, int y, int z)
		{
			int num = Terrain.ExtractData(value);
			if (num < this.m_blockMeshesByData.Length && this.m_blockMeshesByData[num] != null)
			{
				generator.GenerateShadedMeshVertices(this, x, y, z, this.m_blockMeshesByData[num], Color.White, null, null, geometry.SubsetOpaque);
			}
		}

		// Token: 0x06000468 RID: 1128 RVA: 0x0001A72B File Offset: 0x0001892B
		public override void DrawBlock(PrimitivesRenderer3D primitivesRenderer, int value, Color color, float size, ref Matrix matrix, DrawBlockEnvironmentData environmentData)
		{
		}

		// Token: 0x06000469 RID: 1129 RVA: 0x0001A72D File Offset: 0x0001892D
		public static PistonMode GetMode(int data)
		{
			return (PistonMode)(data & 3);
		}

		// Token: 0x0600046A RID: 1130 RVA: 0x0001A732 File Offset: 0x00018932
		public static int SetMode(int data, PistonMode mode)
		{
			return (data & -4) | (int)(mode & (PistonMode)3);
		}

		// Token: 0x0600046B RID: 1131 RVA: 0x0001A73C File Offset: 0x0001893C
		public static bool GetIsShaft(int data)
		{
			return (data & 4) != 0;
		}

		// Token: 0x0600046C RID: 1132 RVA: 0x0001A744 File Offset: 0x00018944
		public static int SetIsShaft(int data, bool isShaft)
		{
			return (data & -5) | (isShaft ? 4 : 0);
		}

		// Token: 0x0600046D RID: 1133 RVA: 0x0001A752 File Offset: 0x00018952
		public static int GetFace(int data)
		{
			return data >> 3 & 7;
		}

		// Token: 0x0600046E RID: 1134 RVA: 0x0001A759 File Offset: 0x00018959
		public static int SetFace(int data, int face)
		{
			return (data & -57) | (face & 7) << 3;
		}

		// Token: 0x04000208 RID: 520
		public const int Index = 238;

		// Token: 0x04000209 RID: 521
		public BlockMesh[] m_blockMeshesByData = new BlockMesh[48];
	}
}
