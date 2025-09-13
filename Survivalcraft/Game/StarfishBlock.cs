using System;
using Engine;
using Engine.Graphics;

namespace Game
{
	// Token: 0x02000108 RID: 264
	public class StarfishBlock : BottomSuckerBlock
	{
		// Token: 0x0600057A RID: 1402 RVA: 0x00020398 File Offset: 0x0001E598
		public override void Initialize()
		{
			int num = 63;
			Model model = ContentManager.Get<Model>("Models/Starfish", null);
			Matrix boneAbsoluteTransform = BlockMesh.GetBoneAbsoluteTransform(model.FindMesh("Starfish", true).ParentBone);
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
					Matrix k = Matrix.CreateRotationX(1.5707964f) * Matrix.CreateRotationZ(0.3f + 2f * (float)j) * Matrix.CreateTranslation(StarfishBlock.m_offsets[j].X, StarfishBlock.m_offsets[j].Y, -0.49f) * Matrix.CreateRotationX(zero.X) * Matrix.CreateRotationY(zero.Y) * Matrix.CreateTranslation(0.5f, 0.5f, 0.5f);
					int num2 = 4 * i + j;
					this.m_blockMeshes[num2] = new BlockMesh();
					this.m_blockMeshes[num2].AppendModelMeshPart(model.FindMesh("Starfish", true).MeshParts[0], boneAbsoluteTransform * k, false, false, false, false, Color.White);
					this.m_blockMeshes[num2].TransformTextureCoordinates(Matrix.CreateTranslation((float)(num % 16) / 16f, (float)(num / 16) / 16f, 0f), -1);
					this.m_collisionBoxes[num2] = new BoundingBox[]
					{
						this.m_blockMeshes[num2].CalculateBoundingBox()
					};
				}
			}
			this.m_standaloneBlockMesh = new BlockMesh();
			this.m_standaloneBlockMesh.AppendModelMeshPart(model.FindMesh("Starfish", true).MeshParts[0], boneAbsoluteTransform * Matrix.CreateTranslation(0f, -0.1f, 0f), false, false, false, false, Color.White);
			this.m_standaloneBlockMesh.AppendModelMeshPart(model.FindMesh("Bottom", true).MeshParts[0], boneAbsoluteTransform2 * Matrix.CreateTranslation(0f, -0.1f, 0f), false, false, false, false, Color.White);
			this.m_standaloneBlockMesh.TransformTextureCoordinates(Matrix.CreateTranslation((float)(num % 16) / 16f, (float)(num / 16) / 16f, 0f), -1);
			base.Initialize();
		}

		// Token: 0x0600057B RID: 1403 RVA: 0x00020650 File Offset: 0x0001E850
		public override BoundingBox[] GetCustomCollisionBoxes(SubsystemTerrain terrain, int value)
		{
			int data = Terrain.ExtractData(value);
			int face = BottomSuckerBlock.GetFace(data);
			int subvariant = BottomSuckerBlock.GetSubvariant(data);
			return this.m_collisionBoxes[4 * face + subvariant];
		}

		// Token: 0x0600057C RID: 1404 RVA: 0x00020680 File Offset: 0x0001E880
		public override void GenerateTerrainVertices(BlockGeometryGenerator generator, TerrainGeometry geometry, int value, int x, int y, int z)
		{
			int data = Terrain.ExtractData(value);
			int face = BottomSuckerBlock.GetFace(data);
			int subvariant = BottomSuckerBlock.GetSubvariant(data);
			Color color = StarfishBlock.m_colors[subvariant];
			generator.GenerateMeshVertices(this, x, y, z, this.m_blockMeshes[4 * face + subvariant], color, null, geometry.SubsetOpaque);
			base.GenerateTerrainVertices(generator, geometry, value, x, y, z);
		}

		// Token: 0x0600057D RID: 1405 RVA: 0x000206E7 File Offset: 0x0001E8E7
		public override void DrawBlock(PrimitivesRenderer3D primitivesRenderer, int value, Color color, float size, ref Matrix matrix, DrawBlockEnvironmentData environmentData)
		{
			BlocksManager.DrawMeshBlock(primitivesRenderer, this.m_standaloneBlockMesh, color * StarfishBlock.m_colors[0], 3f * size, ref matrix, environmentData);
		}

		// Token: 0x0600057E RID: 1406 RVA: 0x00020712 File Offset: 0x0001E912
		public override BlockDebrisParticleSystem CreateDebrisParticleSystem(SubsystemTerrain subsystemTerrain, Vector3 position, int value, float strength)
		{
			return new BlockDebrisParticleSystem(subsystemTerrain, position, 0.75f * strength, this.DestructionDebrisScale, new Color(64, 64, 64), this.DefaultTextureSlot);
		}

		// Token: 0x0400027B RID: 635
		public new const int Index = 229;

		// Token: 0x0400027C RID: 636
		public BlockMesh[] m_blockMeshes = new BlockMesh[24];

		// Token: 0x0400027D RID: 637
		public BlockMesh m_standaloneBlockMesh;

		// Token: 0x0400027E RID: 638
		public BoundingBox[][] m_collisionBoxes = new BoundingBox[24][];

		// Token: 0x0400027F RID: 639
		public static Color[] m_colors = new Color[]
		{
			new Color(100, 40, 20),
			new Color(90, 30, 20),
			new Color(100, 30, 30),
			new Color(80, 20, 10)
		};

		// Token: 0x04000280 RID: 640
		public static Vector2[] m_offsets = new Vector2[]
		{
			0.15f * new Vector2(-0.8f, -1f),
			0.15f * new Vector2(1f, -0.75f),
			0.15f * new Vector2(-0.65f, 1f),
			0.15f * new Vector2(0.9f, 0.7f)
		};
	}
}
