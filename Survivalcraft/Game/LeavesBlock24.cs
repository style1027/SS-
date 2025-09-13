using System;
using System.Collections.Generic;
using Engine;
using Engine.Graphics;

namespace Game
{
	// Token: 0x020000A6 RID: 166
	public abstract class LeavesBlock24 : AlphaTestCubeBlock
	{
		// Token: 0x06000380 RID: 896
		public abstract Color GetLeavesBlockColor(int value, Terrain terrain, int x, int y, int z);

		// Token: 0x06000381 RID: 897
		public abstract Color GetLeavesItemColor(int value, DrawBlockEnvironmentData environmentData);

		// Token: 0x06000382 RID: 898 RVA: 0x00016B48 File Offset: 0x00014D48
		public override void GenerateTerrainVertices(BlockGeometryGenerator generator, TerrainGeometry geometry, int value, int x, int y, int z)
		{
			Color leavesBlockColor = this.GetLeavesBlockColor(value, generator.Terrain, x, y, z);
			generator.GenerateCubeVertices(this, value, x, y, z, leavesBlockColor, geometry.AlphaTestSubsetsByFace);
		}

		// Token: 0x06000383 RID: 899 RVA: 0x00016B7E File Offset: 0x00014D7E
		public override void DrawBlock(PrimitivesRenderer3D primitivesRenderer, int value, Color color, float size, ref Matrix matrix, DrawBlockEnvironmentData environmentData)
		{
			color *= this.GetLeavesItemColor(value, environmentData);
			BlocksManager.DrawCubeBlock(primitivesRenderer, value, new Vector3(size), ref matrix, color, color, environmentData);
		}

		// Token: 0x06000384 RID: 900 RVA: 0x00016BA8 File Offset: 0x00014DA8
		public override BlockDebrisParticleSystem CreateDebrisParticleSystem(SubsystemTerrain subsystemTerrain, Vector3 position, int value, float strength)
		{
			Color leavesBlockColor = this.GetLeavesBlockColor(value, subsystemTerrain.Terrain, Terrain.ToCell(position.X), Terrain.ToCell(position.Y), Terrain.ToCell(position.Z));
			return new BlockDebrisParticleSystem(subsystemTerrain, position, strength, this.DestructionDebrisScale, leavesBlockColor, this.GetFaceTextureSlot(4, value));
		}

		// Token: 0x06000385 RID: 901 RVA: 0x00016BFC File Offset: 0x00014DFC
		public override void GetDropValues(SubsystemTerrain subsystemTerrain, int oldValue, int newValue, int toolLevel, List<BlockDropValue> dropValues, out bool showDebris)
		{
			if (this.m_random.Bool(0.15f))
			{
				dropValues.Add(new BlockDropValue
				{
					Value = 23,
					Count = 1
				});
				showDebris = true;
				return;
			}
			base.GetDropValues(subsystemTerrain, oldValue, newValue, toolLevel, dropValues, out showDebris);
		}

		// Token: 0x040001B4 RID: 436
		public Game.Random m_random = new Game.Random();
	}
}
