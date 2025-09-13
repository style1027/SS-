using System;
using Engine;
using Engine.Graphics;

namespace Game
{
	// Token: 0x020000F4 RID: 244
	public class SeaUrchinBlock : BottomSuckerBlock
	{
		// Token: 0x060004EF RID: 1263 RVA: 0x0001CCF4 File Offset: 0x0001AEF4
		public override void Initialize()
		{
			Model model = ContentManager.Get<Model>("Models/SeaUrchin", null);
			Matrix boneAbsoluteTransform = BlockMesh.GetBoneAbsoluteTransform(model.FindMesh("Urchin", true).ParentBone);
			Matrix boneAbsoluteTransform2 = BlockMesh.GetBoneAbsoluteTransform(model.FindMesh("Bottom", true).ParentBone);
			for (int i = 0; i < 6; i++)
			{
				for (int j = 0; j < 4; j++)
				{
					Vector2 zero = Vector2.Zero;
					if (i < 4)
					{
						zero.Y = (float)i * 3.1415927f / 2f;
					}
					else
					{
						zero.X = ((i == 4) ? -1.5707964f : 1.5707964f);
					}
					Matrix k = Matrix.CreateRotationX(1.5707964f) * Matrix.CreateRotationZ(0.3f + 2f * (float)j) * Matrix.CreateTranslation(SeaUrchinBlock.m_offsets[j].X, SeaUrchinBlock.m_offsets[j].Y, -0.49f) * Matrix.CreateRotationX(zero.X) * Matrix.CreateRotationY(zero.Y) * Matrix.CreateTranslation(0.5f, 0.5f, 0.5f);
					int num = 4 * i + j;
					this.m_blockMeshes[num] = new BlockMesh();
					this.m_blockMeshes[num].AppendModelMeshPart(model.FindMesh("Urchin", true).MeshParts[0], boneAbsoluteTransform * k, false, false, false, false, Color.White);
					this.m_collisionBoxes[num] = new BoundingBox[]
					{
						this.m_blockMeshes[num].CalculateBoundingBox()
					};
				}
			}
			this.m_standaloneBlockMesh = new BlockMesh();
			this.m_standaloneBlockMesh.AppendModelMeshPart(model.FindMesh("Urchin", true).MeshParts[0], boneAbsoluteTransform * Matrix.CreateTranslation(0f, -0.1f, 0f), false, false, false, false, Color.White);
			this.m_standaloneBlockMesh.AppendModelMeshPart(model.FindMesh("Bottom", true).MeshParts[0], boneAbsoluteTransform2 * Matrix.CreateTranslation(0f, -0.1f, 0f), false, false, false, false, Color.White);
			base.Initialize();
		}

		// Token: 0x060004F0 RID: 1264 RVA: 0x0001CF44 File Offset: 0x0001B144
		public override BoundingBox[] GetCustomCollisionBoxes(SubsystemTerrain terrain, int value)
		{
			int data = Terrain.ExtractData(value);
			int face = BottomSuckerBlock.GetFace(data);
			int subvariant = BottomSuckerBlock.GetSubvariant(data);
			return this.m_collisionBoxes[4 * face + subvariant];
		}

		// Token: 0x060004F1 RID: 1265 RVA: 0x0001CF74 File Offset: 0x0001B174
		public override void GenerateTerrainVertices(BlockGeometryGenerator generator, TerrainGeometry geometry, int value, int x, int y, int z)
		{
			int data = Terrain.ExtractData(value);
			int face = BottomSuckerBlock.GetFace(data);
			int subvariant = BottomSuckerBlock.GetSubvariant(data);
			Color color = SeaUrchinBlock.m_colors[subvariant];
			generator.GenerateMeshVertices(this, x, y, z, this.m_blockMeshes[4 * face + subvariant], color, null, geometry.SubsetOpaque);
			base.GenerateTerrainVertices(generator, geometry, value, x, y, z);
		}

		// Token: 0x060004F2 RID: 1266 RVA: 0x0001CFDB File Offset: 0x0001B1DB
		public override void DrawBlock(PrimitivesRenderer3D primitivesRenderer, int value, Color color, float size, ref Matrix matrix, DrawBlockEnvironmentData environmentData)
		{
			BlocksManager.DrawMeshBlock(primitivesRenderer, this.m_standaloneBlockMesh, color * new Color(40, 40, 40), 3f * size, ref matrix, environmentData);
		}

		// Token: 0x060004F3 RID: 1267 RVA: 0x0001D006 File Offset: 0x0001B206
		public override BlockDebrisParticleSystem CreateDebrisParticleSystem(SubsystemTerrain subsystemTerrain, Vector3 position, int value, float strength)
		{
			return new BlockDebrisParticleSystem(subsystemTerrain, position, 0.75f * strength, this.DestructionDebrisScale, new Color(64, 64, 64), this.DefaultTextureSlot);
		}

		// Token: 0x0400024A RID: 586
		public new const int Index = 226;

		// Token: 0x0400024B RID: 587
		public BlockMesh[] m_blockMeshes = new BlockMesh[24];

		// Token: 0x0400024C RID: 588
		public BlockMesh m_standaloneBlockMesh;

		// Token: 0x0400024D RID: 589
		public BoundingBox[][] m_collisionBoxes = new BoundingBox[24][];

		// Token: 0x0400024E RID: 590
		public static Color[] m_colors = new Color[]
		{
			new Color(20, 20, 20),
			new Color(50, 20, 20),
			new Color(80, 30, 30),
			new Color(20, 20, 40)
		};

		// Token: 0x0400024F RID: 591
		public static Vector2[] m_offsets = new Vector2[]
		{
			0.15f * new Vector2(-0.8f, -1f),
			0.15f * new Vector2(1f, -0.75f),
			0.15f * new Vector2(-0.65f, 1f),
			0.15f * new Vector2(0.9f, 0.7f)
		};
	}
}
