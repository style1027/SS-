using System;
using Engine;
using Engine.Graphics;

namespace Game
{
	// Token: 0x02000033 RID: 51
	public class ChristmasTreeBlock : Block, IElectricElementBlock
	{
		// Token: 0x06000182 RID: 386 RVA: 0x0000CE2C File Offset: 0x0000B02C
		public override void Initialize()
		{
			Model model = ContentManager.Get<Model>("Models/ChristmasTree", null);
			Matrix boneAbsoluteTransform = BlockMesh.GetBoneAbsoluteTransform(model.FindMesh("StandTrunk", true).ParentBone);
			Matrix boneAbsoluteTransform2 = BlockMesh.GetBoneAbsoluteTransform(model.FindMesh("Leaves", true).ParentBone);
			Matrix boneAbsoluteTransform3 = BlockMesh.GetBoneAbsoluteTransform(model.FindMesh("Decorations", true).ParentBone);
			Color color = BlockColorsMap.SpruceLeavesColorsMap.Lookup(4, 15);
			this.m_leavesBlockMesh.AppendModelMeshPart(model.FindMesh("Leaves", true).MeshParts[0], boneAbsoluteTransform2 * Matrix.CreateTranslation(0.5f, 0f, 0.5f), false, false, true, false, Color.White);
			this.m_standTrunkBlockMesh.AppendModelMeshPart(model.FindMesh("StandTrunk", true).MeshParts[0], boneAbsoluteTransform * Matrix.CreateTranslation(0.5f, 0f, 0.5f), false, false, false, false, Color.White);
			this.m_decorationsBlockMesh.AppendModelMeshPart(model.FindMesh("Decorations", true).MeshParts[0], boneAbsoluteTransform3 * Matrix.CreateTranslation(0.5f, 0f, 0.5f), false, false, false, false, Color.White);
			this.m_litDecorationsBlockMesh.AppendModelMeshPart(model.FindMesh("Decorations", true).MeshParts[0], boneAbsoluteTransform3 * Matrix.CreateTranslation(0.5f, 0f, 0.5f), true, false, false, false, Color.White);
			this.m_standaloneBlockMesh.AppendModelMeshPart(model.FindMesh("StandTrunk", true).MeshParts[0], boneAbsoluteTransform * Matrix.CreateTranslation(0f, -1f, 0f), false, false, false, false, Color.White);
			this.m_standaloneBlockMesh.AppendModelMeshPart(model.FindMesh("Leaves", true).MeshParts[0], boneAbsoluteTransform2 * Matrix.CreateTranslation(0f, -1f, 0f), false, false, true, false, color);
			this.m_standaloneBlockMesh.AppendModelMeshPart(model.FindMesh("Decorations", true).MeshParts[0], boneAbsoluteTransform3 * Matrix.CreateTranslation(0f, -1f, 0f), false, false, false, false, Color.White);
			base.Initialize();
		}

		// Token: 0x06000183 RID: 387 RVA: 0x0000D09C File Offset: 0x0000B29C
		public override void GenerateTerrainVertices(BlockGeometryGenerator generator, TerrainGeometry geometry, int value, int x, int y, int z)
		{
			Color color = BlockColorsMap.SpruceLeavesColorsMap.Lookup(generator.Terrain, x, y, z);
			if (ChristmasTreeBlock.GetLightState(Terrain.ExtractData(value)))
			{
				generator.GenerateMeshVertices(this, x, y, z, this.m_standTrunkBlockMesh, Color.White, null, geometry.SubsetOpaque);
				generator.GenerateMeshVertices(this, x, y, z, this.m_litDecorationsBlockMesh, Color.White, null, geometry.SubsetOpaque);
				generator.GenerateMeshVertices(this, x, y, z, this.m_leavesBlockMesh, color, null, geometry.SubsetAlphaTest);
			}
			else
			{
				generator.GenerateMeshVertices(this, x, y, z, this.m_standTrunkBlockMesh, Color.White, null, geometry.SubsetOpaque);
				generator.GenerateMeshVertices(this, x, y, z, this.m_decorationsBlockMesh, Color.White, null, geometry.SubsetOpaque);
				generator.GenerateMeshVertices(this, x, y, z, this.m_leavesBlockMesh, color, null, geometry.SubsetAlphaTest);
			}
			generator.GenerateWireVertices(value, x, y, z, 4, 0.01f, Vector2.Zero, geometry.SubsetOpaque);
		}

		// Token: 0x06000184 RID: 388 RVA: 0x0000D1CF File Offset: 0x0000B3CF
		public override void DrawBlock(PrimitivesRenderer3D primitivesRenderer, int value, Color color, float size, ref Matrix matrix, DrawBlockEnvironmentData environmentData)
		{
			BlocksManager.DrawMeshBlock(primitivesRenderer, this.m_standaloneBlockMesh, color, size, ref matrix, environmentData);
		}

		// Token: 0x06000185 RID: 389 RVA: 0x0000D1E4 File Offset: 0x0000B3E4
		public override BlockDebrisParticleSystem CreateDebrisParticleSystem(SubsystemTerrain subsystemTerrain, Vector3 position, int value, float strength)
		{
			Color color = BlockColorsMap.SpruceLeavesColorsMap.Lookup(subsystemTerrain.Terrain, Terrain.ToCell(position.X), Terrain.ToCell(position.Y), Terrain.ToCell(position.Z));
			return new BlockDebrisParticleSystem(subsystemTerrain, position, strength, this.DestructionDebrisScale, color, this.DefaultTextureSlot);
		}

		// Token: 0x06000186 RID: 390 RVA: 0x0000D239 File Offset: 0x0000B439
		public override int GetEmittedLightAmount(int value)
		{
			if (!ChristmasTreeBlock.GetLightState(Terrain.ExtractData(value)))
			{
				return 0;
			}
			return this.DefaultEmittedLightAmount;
		}

		// Token: 0x06000187 RID: 391 RVA: 0x0000D250 File Offset: 0x0000B450
		public override int GetShadowStrength(int value)
		{
			if (!ChristmasTreeBlock.GetLightState(Terrain.ExtractData(value)))
			{
				return this.DefaultShadowStrength;
			}
			return -99;
		}

		// Token: 0x06000188 RID: 392 RVA: 0x0000D268 File Offset: 0x0000B468
		public static bool GetLightState(int data)
		{
			return (data & 1) != 0;
		}

		// Token: 0x06000189 RID: 393 RVA: 0x0000D270 File Offset: 0x0000B470
		public static int SetLightState(int data, bool state)
		{
			if (!state)
			{
				return data & -2;
			}
			return data | 1;
		}

		// Token: 0x0600018A RID: 394 RVA: 0x0000D27D File Offset: 0x0000B47D
		public ElectricElement CreateElectricElement(SubsystemElectricity subsystemElectricity, int value, int x, int y, int z)
		{
			return new ChristmasTreeElectricElement(subsystemElectricity, new CellFace(x, y, z, 4), value);
		}

		// Token: 0x0600018B RID: 395 RVA: 0x0000D294 File Offset: 0x0000B494
		public ElectricConnectorType? GetConnectorType(SubsystemTerrain terrain, int value, int face, int connectorFace, int x, int y, int z)
		{
			if (face == 4 && SubsystemElectricity.GetConnectorDirection(4, 0, connectorFace) != null)
			{
				return new ElectricConnectorType?(ElectricConnectorType.Input);
			}
			return null;
		}

		// Token: 0x0600018C RID: 396 RVA: 0x0000D2C8 File Offset: 0x0000B4C8
		public int GetConnectionMask(int value)
		{
			return int.MaxValue;
		}

		// Token: 0x040000CF RID: 207
		public const int Index = 63;

		// Token: 0x040000D0 RID: 208
		public BlockMesh m_standaloneBlockMesh = new BlockMesh();

		// Token: 0x040000D1 RID: 209
		public BlockMesh m_leavesBlockMesh = new BlockMesh();

		// Token: 0x040000D2 RID: 210
		public BlockMesh m_standTrunkBlockMesh = new BlockMesh();

		// Token: 0x040000D3 RID: 211
		public BlockMesh m_decorationsBlockMesh = new BlockMesh();

		// Token: 0x040000D4 RID: 212
		public BlockMesh m_litDecorationsBlockMesh = new BlockMesh();
	}
}
