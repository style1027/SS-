using System;
using System.Collections.Generic;
using Engine;
using Engine.Graphics;

namespace Game
{
	// Token: 0x02000068 RID: 104
	public class FallenLeavesBlock : CubeBlock
	{
		// Token: 0x0600024F RID: 591 RVA: 0x0000FE88 File Offset: 0x0000E088
		public override void GenerateTerrainVertices(BlockGeometryGenerator generator, TerrainGeometry geometry, int value, int x, int y, int z)
		{
			Color sideColor = new Color(180, 170, 160);
			Color color = FallenLeavesBlock.GetColor(x, y, z);
			Color color2 = FallenLeavesBlock.GetColor(x, y, z + 1);
			Color color3 = FallenLeavesBlock.GetColor(x + 1, y, z);
			Color color4 = FallenLeavesBlock.GetColor(x + 1, y, z + 1);
			generator.GenerateCubeVertices(this, value, x, y, z, 0.0625f, 0.0625f, 0.0625f, 0.0625f, sideColor, color, color3, color4, color2, -1, geometry.AlphaTestSubsetsByFace);
		}

		// Token: 0x06000250 RID: 592 RVA: 0x0000FF13 File Offset: 0x0000E113
		public override void DrawBlock(PrimitivesRenderer3D primitivesRenderer, int value, Color color, float size, ref Matrix matrix, DrawBlockEnvironmentData environmentData)
		{
			BlocksManager.DrawCubeBlock(primitivesRenderer, value, new Vector3(size), 0.0625f, ref matrix, color, color, environmentData);
		}

		// Token: 0x06000251 RID: 593 RVA: 0x0000FF30 File Offset: 0x0000E130
		public override BlockDebrisParticleSystem CreateDebrisParticleSystem(SubsystemTerrain subsystemTerrain, Vector3 position, int value, float strength)
		{
			Color color = FallenLeavesBlock.GetColor(Terrain.ToCell(position.X), Terrain.ToCell(position.Y), Terrain.ToCell(position.Z));
			return new BlockDebrisParticleSystem(subsystemTerrain, position, strength, this.DestructionDebrisScale, color, this.GetFaceTextureSlot(4, value));
		}

		// Token: 0x06000252 RID: 594 RVA: 0x0000FF7C File Offset: 0x0000E17C
		public override void GetDropValues(SubsystemTerrain subsystemTerrain, int oldValue, int newValue, int toolLevel, List<BlockDropValue> dropValues, out bool showDebris)
		{
			showDebris = true;
		}

		// Token: 0x06000253 RID: 595 RVA: 0x0000FF82 File Offset: 0x0000E182
		public override BoundingBox[] GetCustomCollisionBoxes(SubsystemTerrain terrain, int value)
		{
			return this.m_collisionBoxes;
		}

		// Token: 0x06000254 RID: 596 RVA: 0x0000FF8C File Offset: 0x0000E18C
		private static Color GetColor(int x, int y, int z)
		{
			uint num = (uint)MathUtils.Hash(x + y * 59 + z * 2411);
			return Color.Lerp(new Color(128, 110, 110), new Color(255, 255, 220), num / 4.2949673E+09f);
		}

		// Token: 0x04000130 RID: 304
		public const int Index = 261;

		// Token: 0x04000131 RID: 305
		private const float m_height = 0.0625f;

		// Token: 0x04000132 RID: 306
		private BoundingBox[] m_collisionBoxes = new BoundingBox[]
		{
			new BoundingBox(new Vector3(0f, 0f, 0f), new Vector3(1f, 0.0625f, 1f))
		};
	}
}
