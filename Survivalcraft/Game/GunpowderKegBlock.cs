using System;
using Engine;
using Engine.Graphics;

namespace Game
{
	// Token: 0x02000082 RID: 130
	public abstract class GunpowderKegBlock : Block, IElectricElementBlock
	{
		// Token: 0x1700000E RID: 14
		// (get) Token: 0x06000317 RID: 791 RVA: 0x00014E23 File Offset: 0x00013023
		// (set) Token: 0x06000318 RID: 792 RVA: 0x00014E2B File Offset: 0x0001302B
		public Vector3 FuseOffset { get; set; }

		// Token: 0x06000319 RID: 793 RVA: 0x00014E34 File Offset: 0x00013034
		public GunpowderKegBlock(string modelName, bool isIncendiary)
		{
			this.m_modelName = modelName;
			this.m_isIncendiary = isIncendiary;
		}

		// Token: 0x0600031A RID: 794 RVA: 0x00014E60 File Offset: 0x00013060
		public override void Initialize()
		{
			Model model = ContentManager.Get<Model>(this.m_modelName, null);
			Matrix boneAbsoluteTransform = BlockMesh.GetBoneAbsoluteTransform(model.FindMesh("Keg", true).ParentBone);
			this.FuseOffset = BlockMesh.GetBoneAbsoluteTransform(model.FindMesh("Fuse", true).ParentBone).Translation + new Vector3(0.5f, 0f, 0.5f);
			BlockMesh blockMesh = new BlockMesh();
			blockMesh.AppendModelMeshPart(model.FindMesh("Keg", true).MeshParts[0], boneAbsoluteTransform * Matrix.CreateTranslation(0.5f, 0f, 0.5f), false, false, false, false, Color.White);
			this.m_blockMesh.AppendBlockMesh(blockMesh);
			if (this.m_isIncendiary)
			{
				this.m_blockMesh.TransformTextureCoordinates(Matrix.CreateTranslation(-0.25f, 0f, 0f), -1);
			}
			this.m_collisionBoxes = new BoundingBox[]
			{
				blockMesh.CalculateBoundingBox()
			};
			this.m_standaloneBlockMesh.AppendModelMeshPart(model.FindMesh("Keg", true).MeshParts[0], boneAbsoluteTransform * Matrix.CreateTranslation(0f, -0.5f, 0f), false, false, false, false, Color.White);
			if (this.m_isIncendiary)
			{
				this.m_standaloneBlockMesh.TransformTextureCoordinates(Matrix.CreateTranslation(-0.25f, 0f, 0f), -1);
			}
			base.Initialize();
		}

		// Token: 0x0600031B RID: 795 RVA: 0x00014FDC File Offset: 0x000131DC
		public override void GenerateTerrainVertices(BlockGeometryGenerator generator, TerrainGeometry geometry, int value, int x, int y, int z)
		{
			generator.GenerateMeshVertices(this, x, y, z, this.m_blockMesh, Color.White, null, geometry.SubsetOpaque);
			generator.GenerateWireVertices(value, x, y, z, 4, 0.25f, Vector2.Zero, geometry.SubsetOpaque);
		}

		// Token: 0x0600031C RID: 796 RVA: 0x0001502E File Offset: 0x0001322E
		public override void DrawBlock(PrimitivesRenderer3D primitivesRenderer, int value, Color color, float size, ref Matrix matrix, DrawBlockEnvironmentData environmentData)
		{
			BlocksManager.DrawMeshBlock(primitivesRenderer, this.m_standaloneBlockMesh, color, size, ref matrix, environmentData);
		}

		// Token: 0x0600031D RID: 797 RVA: 0x00015043 File Offset: 0x00013243
		public override BoundingBox[] GetCustomCollisionBoxes(SubsystemTerrain terrain, int value)
		{
			return this.m_collisionBoxes;
		}

		// Token: 0x0600031E RID: 798 RVA: 0x0001504B File Offset: 0x0001324B
		public ElectricElement CreateElectricElement(SubsystemElectricity subsystemElectricity, int value, int x, int y, int z)
		{
			return new GunpowderKegElectricElement(subsystemElectricity, new CellFace(x, y, z, 4));
		}

		// Token: 0x0600031F RID: 799 RVA: 0x00015060 File Offset: 0x00013260
		public ElectricConnectorType? GetConnectorType(SubsystemTerrain terrain, int value, int face, int connectorFace, int x, int y, int z)
		{
			if (face == 4)
			{
				return new ElectricConnectorType?(ElectricConnectorType.Input);
			}
			return null;
		}

		// Token: 0x06000320 RID: 800 RVA: 0x00015081 File Offset: 0x00013281
		public int GetConnectionMask(int value)
		{
			return int.MaxValue;
		}

		// Token: 0x0400017B RID: 379
		public BlockMesh m_standaloneBlockMesh = new BlockMesh();

		// Token: 0x0400017C RID: 380
		public BlockMesh m_blockMesh = new BlockMesh();

		// Token: 0x0400017D RID: 381
		public BoundingBox[] m_collisionBoxes;

		// Token: 0x0400017E RID: 382
		public string m_modelName;

		// Token: 0x0400017F RID: 383
		public bool m_isIncendiary;
	}
}
