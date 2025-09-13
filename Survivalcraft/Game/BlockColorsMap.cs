using System;
using Engine;

namespace Game
{
	// Token: 0x02000277 RID: 631
	public class BlockColorsMap
	{
		// Token: 0x060016E9 RID: 5865 RVA: 0x000D4C94 File Offset: 0x000D2E94
		public BlockColorsMap(Color th11, Color th21, Color th12, Color th22)
		{
			for (int i = 0; i < 16; i++)
			{
				for (int j = 0; j < 16; j++)
				{
					float f = MathUtils.Saturate((float)i / 8f);
					float f2 = MathUtils.Saturate((float)(j - 4) / 10f);
					Color c = Color.Lerp(th11, th21, f);
					Color c2 = Color.Lerp(th12, th22, f);
					Color color = Color.Lerp(c, c2, f2);
					int num = i + j * 16;
					this.m_map[num] = color;
				}
			}
		}

		// Token: 0x060016EA RID: 5866 RVA: 0x000D4D28 File Offset: 0x000D2F28
		public Color Lookup(int temperature, int humidity)
		{
			int num = MathUtils.Clamp(temperature, 0, 15) + 16 * MathUtils.Clamp(humidity, 0, 15);
			return this.m_map[num];
		}

		// Token: 0x060016EB RID: 5867 RVA: 0x000D4D58 File Offset: 0x000D2F58
		public Color Lookup(Terrain terrain, int x, int y, int z)
		{
			int shaftValue = terrain.GetShaftValue(x, z);
			int temperature = terrain.GetSeasonalTemperature(shaftValue) + SubsystemWeather.GetTemperatureAdjustmentAtHeight(y);
			int seasonalHumidity = terrain.GetSeasonalHumidity(shaftValue);
			return this.Lookup(temperature, seasonalHumidity);
		}

		// Token: 0x060016EC RID: 5868 RVA: 0x000D4D8E File Offset: 0x000D2F8E
		public Color Lookup(DrawBlockEnvironmentData environmentData)
		{
			return this.Lookup(environmentData.Temperature, environmentData.Humidity);
		}

		// Token: 0x04000F35 RID: 3893
		public Color[] m_map = new Color[256];

		// Token: 0x04000F36 RID: 3894
		public static BlockColorsMap WaterColorsMap = new BlockColorsMap(new Color(0, 0, 120), new Color(0, 80, 100), new Color(0, 40, 85), new Color(0, 113, 97));

		// Token: 0x04000F37 RID: 3895
		public static BlockColorsMap GrassColorsMap = new BlockColorsMap(new Color(151, 184, 195), new Color(210, 201, 93), new Color(151, 184, 195), new Color(79, 225, 56));

		// Token: 0x04000F38 RID: 3896
		public static BlockColorsMap OakLeavesColorsMap = new BlockColorsMap(new Color(96, 161, 123), new Color(174, 164, 42), new Color(96, 161, 123), new Color(30, 191, 1));

		// Token: 0x04000F39 RID: 3897
		public static BlockColorsMap BirchLeavesColorsMap = new BlockColorsMap(new Color(76, 181, 96), new Color(174, 109, 42), new Color(66, 215, 116), new Color(77, 235, 96));

		// Token: 0x04000F3A RID: 3898
		public static BlockColorsMap MimosaLeavesColorsMap = new BlockColorsMap(new Color(146, 191, 176), new Color(160, 191, 176), new Color(146, 191, 166), new Color(150, 201, 141));

		// Token: 0x04000F3B RID: 3899
		public static BlockColorsMap PoplarLeavesColorsMap = new BlockColorsMap(new Color(76, 181, 96), new Color(174, 109, 42), new Color(56, 205, 106), new Color(67, 215, 86));

		// Token: 0x04000F3C RID: 3900
		public static BlockColorsMap SpruceLeavesColorsMap = new BlockColorsMap(new Color(96, 161, 155), new Color(129, 174, 42), new Color(96, 161, 155), new Color(1, 191, 53));

		// Token: 0x04000F3D RID: 3901
		public static BlockColorsMap TallSpruceLeavesColorsMap = new BlockColorsMap(new Color(90, 141, 165), new Color(119, 152, 51), new Color(86, 141, 165), new Color(1, 158, 65));

		// Token: 0x04000F3E RID: 3902
		public static BlockColorsMap IvyColorsMap = new BlockColorsMap(new Color(106, 161, 143), new Color(174, 164, 42), new Color(106, 161, 143), new Color(30, 191, 1));

		// Token: 0x04000F3F RID: 3903
		public static BlockColorsMap KelpColorsMap = new BlockColorsMap(new Color(80, 110, 90), new Color(110, 110, 50), new Color(80, 110, 90), new Color(110, 110, 50));

		// Token: 0x04000F40 RID: 3904
		public static BlockColorsMap SeagrassColorsMap = new BlockColorsMap(new Color(50, 120, 110), new Color(80, 120, 70), new Color(50, 120, 110), new Color(80, 120, 70));
	}
}
