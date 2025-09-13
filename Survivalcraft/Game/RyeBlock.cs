using System;
using System.Collections.Generic;
using Engine;
using Engine.Graphics;

namespace Game
{
	// Token: 0x020000EA RID: 234
	public class RyeBlock : CrossBlock
	{
		// Token: 0x060004D0 RID: 1232 RVA: 0x0001C64F File Offset: 0x0001A84F
		public override IEnumerable<int> GetCreativeValues()
		{
			return new RyeBlock.<GetCreativeValues>d__1(-2);
		}

		// Token: 0x060004D1 RID: 1233 RVA: 0x0001C658 File Offset: 0x0001A858
		public override void DrawBlock(PrimitivesRenderer3D primitivesRenderer, int value, Color color, float size, ref Matrix matrix, DrawBlockEnvironmentData environmentData)
		{
			if (RyeBlock.GetIsWild(Terrain.ExtractData(value)))
			{
				color *= BlockColorsMap.GrassColorsMap.Lookup(environmentData.Temperature, environmentData.Humidity);
				BlocksManager.DrawFlatOrImageExtrusionBlock(primitivesRenderer, value, size, ref matrix, null, color, false, environmentData);
				return;
			}
			BlocksManager.DrawFlatOrImageExtrusionBlock(primitivesRenderer, value, size, ref matrix, null, color, false, environmentData);
		}

		// Token: 0x060004D2 RID: 1234 RVA: 0x0001C6B4 File Offset: 0x0001A8B4
		public override void GenerateTerrainVertices(BlockGeometryGenerator generator, TerrainGeometry geometry, int value, int x, int y, int z)
		{
			if (RyeBlock.GetIsWild(Terrain.ExtractData(value)))
			{
				Color color = BlockColorsMap.GrassColorsMap.Lookup(generator.Terrain, x, y, z);
				generator.GenerateCrossfaceVertices(this, value, x, y, z, color, this.GetFaceTextureSlot(0, value), geometry.SubsetAlphaTest);
				return;
			}
			generator.GenerateCrossfaceVertices(this, value, x, y, z, Color.White, this.GetFaceTextureSlot(0, value), geometry.SubsetAlphaTest);
		}

		// Token: 0x060004D3 RID: 1235 RVA: 0x0001C724 File Offset: 0x0001A924
		public override int GetShadowStrength(int value)
		{
			return RyeBlock.GetSize(Terrain.ExtractData(value)) + 1;
		}

		// Token: 0x060004D4 RID: 1236 RVA: 0x0001C734 File Offset: 0x0001A934
		public override BlockDebrisParticleSystem CreateDebrisParticleSystem(SubsystemTerrain subsystemTerrain, Vector3 position, int value, float strength)
		{
			if (RyeBlock.GetIsWild(Terrain.ExtractData(value)))
			{
				Color color = BlockColorsMap.GrassColorsMap.Lookup(subsystemTerrain.Terrain, Terrain.ToCell(position.X), Terrain.ToCell(position.Y), Terrain.ToCell(position.Z));
				return new BlockDebrisParticleSystem(subsystemTerrain, position, strength, this.DestructionDebrisScale, color, this.GetFaceTextureSlot(4, value));
			}
			return new BlockDebrisParticleSystem(subsystemTerrain, position, strength, this.DestructionDebrisScale, Color.White, this.GetFaceTextureSlot(4, value));
		}

		// Token: 0x060004D5 RID: 1237 RVA: 0x0001C7B8 File Offset: 0x0001A9B8
		public override int GetFaceTextureSlot(int face, int value)
		{
			int data = Terrain.ExtractData(value);
			int size = RyeBlock.GetSize(data);
			if (!RyeBlock.GetIsWild(data))
			{
				return 88 + size;
			}
			if (size > 2)
			{
				return 87;
			}
			return 86;
		}

		// Token: 0x060004D6 RID: 1238 RVA: 0x0001C7EC File Offset: 0x0001A9EC
		public override void GetDropValues(SubsystemTerrain subsystemTerrain, int oldValue, int newValue, int toolLevel, List<BlockDropValue> dropValues, out bool showDebris)
		{
			int num = 0;
			int data = 0;
			int data2 = Terrain.ExtractData(oldValue);
			int size = RyeBlock.GetSize(data2);
			bool isWild = RyeBlock.GetIsWild(data2);
			if (isWild)
			{
				num = ((size > 2 && this.Random.Float(0f, 1f) < 0.33f) ? 1 : 0);
				data = 4;
			}
			else
			{
				switch (size)
				{
				case 5:
					num = 1;
					data = 4;
					break;
				case 6:
					num = this.Random.Int(1, 2);
					data = 4;
					break;
				case 7:
					num = this.Random.Int(1, 3);
					data = 5;
					break;
				}
			}
			showDebris = true;
			for (int i = 0; i < num; i++)
			{
				BlockDropValue item = new BlockDropValue
				{
					Value = Terrain.MakeBlockValue(173, 0, data),
					Count = 1
				};
				dropValues.Add(item);
			}
			if (size == 7 && !isWild && this.Random.Bool(0.5f))
			{
				BlockDropValue item = new BlockDropValue
				{
					Value = 248,
					Count = 1
				};
				dropValues.Add(item);
			}
		}

		// Token: 0x060004D7 RID: 1239 RVA: 0x0001C905 File Offset: 0x0001AB05
		public static int GetSize(int data)
		{
			return data & 7;
		}

		// Token: 0x060004D8 RID: 1240 RVA: 0x0001C90A File Offset: 0x0001AB0A
		public static int SetSize(int data, int size)
		{
			size = MathUtils.Clamp(size, 0, 7);
			return (data & -8) | (size & 7);
		}

		// Token: 0x060004D9 RID: 1241 RVA: 0x0001C91E File Offset: 0x0001AB1E
		public static bool GetIsWild(int data)
		{
			return (data & 8) != 0;
		}

		// Token: 0x060004DA RID: 1242 RVA: 0x0001C926 File Offset: 0x0001AB26
		public static int SetIsWild(int data, bool isWild)
		{
			if (!isWild)
			{
				return data & -9;
			}
			return data | 8;
		}

		// Token: 0x0400023F RID: 575
		public const int Index = 174;
	}
}
