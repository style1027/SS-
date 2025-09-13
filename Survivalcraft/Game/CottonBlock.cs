using System;
using System.Collections.Generic;
using Engine;
using Engine.Graphics;

namespace Game
{
	// Token: 0x02000049 RID: 73
	public class CottonBlock : CrossBlock
	{
		// Token: 0x060001A9 RID: 425 RVA: 0x0000D73A File Offset: 0x0000B93A
		public override IEnumerable<int> GetCreativeValues()
		{
			return new CottonBlock.<GetCreativeValues>d__1(-2);
		}

		// Token: 0x060001AA RID: 426 RVA: 0x0000D743 File Offset: 0x0000B943
		public override string GetDisplayName(SubsystemTerrain subsystemTerrain, int value)
		{
			if (!CottonBlock.GetIsWild(Terrain.ExtractData(value)))
			{
				return LanguageControl.Get("BaseCottonBlock", 1);
			}
			return LanguageControl.Get("BaseCottonBlock", 2);
		}

		// Token: 0x060001AB RID: 427 RVA: 0x0000D76C File Offset: 0x0000B96C
		public override void GetDropValues(SubsystemTerrain subsystemTerrain, int oldValue, int newValue, int toolLevel, List<BlockDropValue> dropValues, out bool showDebris)
		{
			int data = Terrain.ExtractData(oldValue);
			if (CottonBlock.GetSize(data) == 2)
			{
				BlockDropValue item = new BlockDropValue
				{
					Value = Terrain.MakeBlockValue(173, 0, 6),
					Count = this.Random.Int(1, 2)
				};
				dropValues.Add(item);
				if (!CottonBlock.GetIsWild(data))
				{
					int num = this.Random.Int(1, 2);
					for (int i = 0; i < num; i++)
					{
						item = new BlockDropValue
						{
							Value = Terrain.MakeBlockValue(205, 0, 0),
							Count = 1
						};
						dropValues.Add(item);
					}
					if (this.Random.Bool(0.5f))
					{
						item = new BlockDropValue
						{
							Value = Terrain.MakeBlockValue(248),
							Count = 1
						};
						dropValues.Add(item);
					}
				}
			}
			showDebris = true;
		}

		// Token: 0x060001AC RID: 428 RVA: 0x0000D85C File Offset: 0x0000BA5C
		public override int GetFaceTextureSlot(int face, int value)
		{
			int size = CottonBlock.GetSize(Terrain.ExtractData(value));
			if (size == 0)
			{
				return 11;
			}
			if (size != 1)
			{
				return 30;
			}
			return 29;
		}

		// Token: 0x060001AD RID: 429 RVA: 0x0000D888 File Offset: 0x0000BA88
		public override void DrawBlock(PrimitivesRenderer3D primitivesRenderer, int value, Color color, float size, ref Matrix matrix, DrawBlockEnvironmentData environmentData)
		{
			if (CottonBlock.GetIsWild(Terrain.ExtractData(value)))
			{
				color *= BlockColorsMap.GrassColorsMap.Lookup(environmentData.Temperature, environmentData.Humidity);
				BlocksManager.DrawFlatOrImageExtrusionBlock(primitivesRenderer, value, size, ref matrix, null, color, false, environmentData);
				return;
			}
			BlocksManager.DrawFlatOrImageExtrusionBlock(primitivesRenderer, value, size, ref matrix, null, color, false, environmentData);
		}

		// Token: 0x060001AE RID: 430 RVA: 0x0000D8E4 File Offset: 0x0000BAE4
		public override void GenerateTerrainVertices(BlockGeometryGenerator generator, TerrainGeometry geometry, int value, int x, int y, int z)
		{
			if (CottonBlock.GetIsWild(Terrain.ExtractData(value)))
			{
				Color color = BlockColorsMap.GrassColorsMap.Lookup(generator.Terrain, x, y, z);
				generator.GenerateCrossfaceVertices(this, value, x, y, z, color, this.GetFaceTextureSlot(0, value), geometry.SubsetAlphaTest);
				return;
			}
			generator.GenerateCrossfaceVertices(this, value, x, y, z, Color.White, this.GetFaceTextureSlot(0, value), geometry.SubsetAlphaTest);
		}

		// Token: 0x060001AF RID: 431 RVA: 0x0000D954 File Offset: 0x0000BB54
		public override int GetShadowStrength(int value)
		{
			int size = CottonBlock.GetSize(Terrain.ExtractData(value));
			return 2 + size * 2;
		}

		// Token: 0x060001B0 RID: 432 RVA: 0x0000D974 File Offset: 0x0000BB74
		public override BlockDebrisParticleSystem CreateDebrisParticleSystem(SubsystemTerrain subsystemTerrain, Vector3 position, int value, float strength)
		{
			if (CottonBlock.GetIsWild(Terrain.ExtractData(value)))
			{
				Color color = BlockColorsMap.GrassColorsMap.Lookup(subsystemTerrain.Terrain, Terrain.ToCell(position.X), Terrain.ToCell(position.Y), Terrain.ToCell(position.Z));
				return new BlockDebrisParticleSystem(subsystemTerrain, position, strength, this.DestructionDebrisScale, color, this.GetFaceTextureSlot(4, value));
			}
			return new BlockDebrisParticleSystem(subsystemTerrain, position, strength, this.DestructionDebrisScale, Color.White, this.GetFaceTextureSlot(4, value));
		}

		// Token: 0x060001B1 RID: 433 RVA: 0x0000D9F5 File Offset: 0x0000BBF5
		public static int GetSize(int data)
		{
			return data & 3;
		}

		// Token: 0x060001B2 RID: 434 RVA: 0x0000D9FA File Offset: 0x0000BBFA
		public static int SetSize(int data, int size)
		{
			size = MathUtils.Clamp(size, 0, 2);
			return (data & -4) | (size & 3);
		}

		// Token: 0x060001B3 RID: 435 RVA: 0x0000DA0E File Offset: 0x0000BC0E
		public static bool GetIsWild(int data)
		{
			return (data & 8) != 0;
		}

		// Token: 0x060001B4 RID: 436 RVA: 0x0000DA16 File Offset: 0x0000BC16
		public static int SetIsWild(int data, bool isWild)
		{
			if (!isWild)
			{
				return data & -9;
			}
			return data | 8;
		}

		// Token: 0x040000F0 RID: 240
		public const int Index = 204;
	}
}
