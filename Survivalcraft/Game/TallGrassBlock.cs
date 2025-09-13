using System;
using System.Collections.Generic;
using Engine;
using Engine.Graphics;

namespace Game
{
	// Token: 0x02000118 RID: 280
	public class TallGrassBlock : CrossBlock
	{
		// Token: 0x060005A7 RID: 1447 RVA: 0x00021208 File Offset: 0x0001F408
		public override void GetDropValues(SubsystemTerrain subsystemTerrain, int oldValue, int newValue, int toolLevel, List<BlockDropValue> dropValues, out bool showDebris)
		{
			int data = Terrain.ExtractData(oldValue);
			if (!TallGrassBlock.GetIsSmall(data))
			{
				dropValues.Add(new BlockDropValue
				{
					Value = Terrain.MakeBlockValue(19, 0, data),
					Count = 1
				});
			}
			showDebris = true;
		}

		// Token: 0x060005A8 RID: 1448 RVA: 0x00021250 File Offset: 0x0001F450
		public override int GetFaceTextureSlot(int face, int value)
		{
			if (!TallGrassBlock.GetIsSmall(Terrain.ExtractData(value)))
			{
				return 85;
			}
			return 84;
		}

		// Token: 0x060005A9 RID: 1449 RVA: 0x00021264 File Offset: 0x0001F464
		public override void DrawBlock(PrimitivesRenderer3D primitivesRenderer, int value, Color color, float size, ref Matrix matrix, DrawBlockEnvironmentData environmentData)
		{
			BlocksManager.DrawFlatOrImageExtrusionBlock(primitivesRenderer, value, size, ref matrix, null, color * BlockColorsMap.GrassColorsMap.Lookup(environmentData.Temperature, environmentData.Humidity), false, environmentData);
		}

		// Token: 0x060005AA RID: 1450 RVA: 0x000212A0 File Offset: 0x0001F4A0
		public override void GenerateTerrainVertices(BlockGeometryGenerator generator, TerrainGeometry geometry, int value, int x, int y, int z)
		{
			generator.GenerateCrossfaceVertices(this, value, x, y, z, BlockColorsMap.GrassColorsMap.Lookup(generator.Terrain, x, y, z), this.GetFaceTextureSlot(0, value), geometry.SubsetAlphaTest);
		}

		// Token: 0x060005AB RID: 1451 RVA: 0x000212DF File Offset: 0x0001F4DF
		public override int GetShadowStrength(int value)
		{
			if (!TallGrassBlock.GetIsSmall(Terrain.ExtractData(value)))
			{
				return this.DefaultShadowStrength;
			}
			return this.DefaultShadowStrength / 2;
		}

		// Token: 0x060005AC RID: 1452 RVA: 0x00021300 File Offset: 0x0001F500
		public override BlockDebrisParticleSystem CreateDebrisParticleSystem(SubsystemTerrain subsystemTerrain, Vector3 position, int value, float strength)
		{
			Color color = BlockColorsMap.GrassColorsMap.Lookup(subsystemTerrain.Terrain, Terrain.ToCell(position.X), Terrain.ToCell(position.Y), Terrain.ToCell(position.Z));
			return new BlockDebrisParticleSystem(subsystemTerrain, position, strength, this.DestructionDebrisScale, color, this.GetFaceTextureSlot(4, value));
		}

		// Token: 0x060005AD RID: 1453 RVA: 0x00021357 File Offset: 0x0001F557
		public static bool GetIsSmall(int data)
		{
			return (data & 8) != 0;
		}

		// Token: 0x060005AE RID: 1454 RVA: 0x0002135F File Offset: 0x0001F55F
		public static int SetIsSmall(int data, bool isSmall)
		{
			if (!isSmall)
			{
				return data & -9;
			}
			return data | 8;
		}

		// Token: 0x04000296 RID: 662
		public const int Index = 19;
	}
}
