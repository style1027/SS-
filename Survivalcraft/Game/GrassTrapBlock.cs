using System;
using Engine;
using Engine.Graphics;

namespace Game
{
	// Token: 0x0200007E RID: 126
	public class GrassTrapBlock : Block
	{
		// Token: 0x06000302 RID: 770 RVA: 0x00014568 File Offset: 0x00012768
		public override void Initialize()
		{
			Model model = ContentManager.Get<Model>("Models/GrassTrap", null);
			Matrix boneAbsoluteTransform = BlockMesh.GetBoneAbsoluteTransform(model.FindMesh("GrassTrap", true).ParentBone);
			Color color = BlockColorsMap.GrassColorsMap.Lookup(8, 15);
			this.m_blockMesh.AppendModelMeshPart(model.FindMesh("GrassTrap", true).MeshParts[0], boneAbsoluteTransform * Matrix.CreateTranslation(0.5f, 0.75f, 0.5f), false, false, false, false, Color.White);
			this.m_standaloneBlockMesh.AppendModelMeshPart(model.FindMesh("GrassTrap", true).MeshParts[0], boneAbsoluteTransform, false, false, false, false, color);
			this.m_collisionBoxes[0] = new BoundingBox(new Vector3(0f, 0.75f, 0f), new Vector3(1f, 0.95f, 1f));
			base.Initialize();
		}

		// Token: 0x06000303 RID: 771 RVA: 0x00014658 File Offset: 0x00012858
		public override void GenerateTerrainVertices(BlockGeometryGenerator generator, TerrainGeometry geometry, int value, int x, int y, int z)
		{
			generator.GenerateShadedMeshVertices(this, x, y, z, this.m_blockMesh, BlockColorsMap.GrassColorsMap.Lookup(generator.Terrain, x, y, z), null, null, geometry.SubsetAlphaTest);
		}

		// Token: 0x06000304 RID: 772 RVA: 0x0001469E File Offset: 0x0001289E
		public override void DrawBlock(PrimitivesRenderer3D primitivesRenderer, int value, Color color, float size, ref Matrix matrix, DrawBlockEnvironmentData environmentData)
		{
			BlocksManager.DrawMeshBlock(primitivesRenderer, this.m_standaloneBlockMesh, color, size, ref matrix, environmentData);
		}

		// Token: 0x06000305 RID: 773 RVA: 0x000146B4 File Offset: 0x000128B4
		public override BlockDebrisParticleSystem CreateDebrisParticleSystem(SubsystemTerrain subsystemTerrain, Vector3 position, int value, float strength)
		{
			Color color = BlockColorsMap.GrassColorsMap.Lookup(subsystemTerrain.Terrain, Terrain.ToCell(position.X), Terrain.ToCell(position.Y), Terrain.ToCell(position.Z));
			return new BlockDebrisParticleSystem(subsystemTerrain, position, strength, this.DestructionDebrisScale, color, this.GetFaceTextureSlot(4, value));
		}

		// Token: 0x06000306 RID: 774 RVA: 0x0001470B File Offset: 0x0001290B
		public override BoundingBox[] GetCustomCollisionBoxes(SubsystemTerrain terrain, int value)
		{
			return this.m_collisionBoxes;
		}

		// Token: 0x04000171 RID: 369
		public const int Index = 87;

		// Token: 0x04000172 RID: 370
		public BlockMesh m_blockMesh = new BlockMesh();

		// Token: 0x04000173 RID: 371
		public BlockMesh m_standaloneBlockMesh = new BlockMesh();

		// Token: 0x04000174 RID: 372
		public BoundingBox[] m_collisionBoxes = new BoundingBox[1];
	}
}
