using System;
using System.Collections.Generic;
using Engine;

namespace Game
{
	// Token: 0x02000050 RID: 80
	public abstract class DeciduousLeavesBlock : LeavesBlock24
	{
		// Token: 0x060001D0 RID: 464 RVA: 0x0000E11C File Offset: 0x0000C31C
		protected DeciduousLeavesBlock(float summerStart, float autumnStart, float winterStart, float springStart, BlockColorsMap blockColorsMap, Color autumnColor1, Color autumnColor2, float autumnTransitionLightening)
		{
			this.SummerStart = summerStart;
			this.AutumnStart = autumnStart;
			this.WinterStart = winterStart;
			this.SpringStart = springStart;
			this.SummerInterval = IntervalUtils.Interval(summerStart, autumnStart);
			this.AutumnInterval = IntervalUtils.Interval(autumnStart, winterStart);
			this.WinterInterval = IntervalUtils.Interval(winterStart, springStart);
			this.SpringInterval = IntervalUtils.Interval(springStart, summerStart);
			this.SummerIntervalInv = 1f / this.SummerInterval;
			this.AutumnIntervalInv = 1f / this.AutumnInterval;
			this.WinterIntervalInv = 1f / this.WinterInterval;
			this.SpringIntervalInv = 1f / this.SpringInterval;
			this.BlockColorsMap = blockColorsMap;
			this.AutumnColor1 = autumnColor1;
			this.AutumnColor2 = autumnColor2;
			this.AutumnTransitionLightening = autumnTransitionLightening;
			this.AutumnSpeedupFactor = 1.33f;
			this.SpringColor = new Color(160, 255, 90);
		}

		// Token: 0x060001D1 RID: 465 RVA: 0x0000E218 File Offset: 0x0000C418
		public override Color GetLeavesBlockColor(int value, Terrain terrain, int x, int y, int z)
		{
			int data = Terrain.ExtractData(value);
			switch (DeciduousLeavesBlock.GetSeason(data))
			{
			case Season.Autumn:
			{
				Color c = this.BlockColorsMap.Lookup(terrain, x, y, z);
				float num = MathUtils.Hash((uint)(x + 59 * y + 2497 * z)) / 4.2949673E+09f;
				Color c2 = Color.LerpNotSaturated(this.AutumnColor1, this.AutumnColor2, num);
				float f2 = MathUtils.Min(DeciduousLeavesBlock.GetTimeOfSeason(data) * this.AutumnSpeedupFactor, 1f);
				num = MathUtils.Lerp(1f, this.AutumnTransitionLightening, DeciduousLeavesBlock.Hat(f2));
				return Color.MultiplyColorOnly(Color.LerpNotSaturated(c, c2, f2), num);
			}
			case Season.Winter:
				return Color.White;
			case Season.Spring:
			{
				Color springColor = this.SpringColor;
				Color c3 = this.BlockColorsMap.Lookup(terrain, x, y, z);
				float timeOfSeason = DeciduousLeavesBlock.GetTimeOfSeason(data);
				return Color.LerpNotSaturated(springColor, c3, timeOfSeason);
			}
			default:
				return this.BlockColorsMap.Lookup(terrain, x, y, z);
			}
		}

		// Token: 0x060001D2 RID: 466 RVA: 0x0000E31C File Offset: 0x0000C51C
		public override Color GetLeavesItemColor(int value, DrawBlockEnvironmentData environmentData)
		{
			int data = Terrain.ExtractData(value);
			switch (DeciduousLeavesBlock.GetSeason(data))
			{
			case Season.Autumn:
			{
				Color c = this.BlockColorsMap.Lookup(environmentData);
				Color c2 = Color.Lerp(this.AutumnColor1, this.AutumnColor2, 0.5f);
				float f = MathUtils.Min(DeciduousLeavesBlock.GetTimeOfSeason(data) * this.AutumnSpeedupFactor, 1f);
				float s = MathUtils.Lerp(1f, this.AutumnTransitionLightening, DeciduousLeavesBlock.Hat(f));
				return Color.MultiplyColorOnly(Color.LerpNotSaturated(c, c2, f), s);
			}
			case Season.Winter:
				return Color.White;
			case Season.Spring:
			{
				Color springColor = this.SpringColor;
				Color c3 = this.BlockColorsMap.Lookup(environmentData);
				float timeOfSeason = DeciduousLeavesBlock.GetTimeOfSeason(data);
				return Color.LerpNotSaturated(springColor, c3, timeOfSeason);
			}
			default:
				return this.BlockColorsMap.Lookup(environmentData);
			}
		}

		// Token: 0x060001D3 RID: 467 RVA: 0x0000E3F4 File Offset: 0x0000C5F4
		public override bool ShouldGenerateFace(SubsystemTerrain subsystemTerrain, int face, int value, int neighborValue, int x, int y, int z)
		{
			if (!base.ShouldGenerateFace(subsystemTerrain, face, value, neighborValue, x, y, z))
			{
				return false;
			}
			if (Terrain.ExtractContents(value) != Terrain.ExtractContents(neighborValue))
			{
				return true;
			}
			int data = Terrain.ExtractData(value);
			int data2 = Terrain.ExtractData(neighborValue);
			bool num = DeciduousLeavesBlock.GetSeason(data) == Season.Winter;
			bool flag = DeciduousLeavesBlock.GetSeason(data2) == Season.Winter;
			return num != flag;
		}

		// Token: 0x060001D4 RID: 468 RVA: 0x0000E454 File Offset: 0x0000C654
		public override BlockPlacementData GetDigValue(SubsystemTerrain subsystemTerrain, ComponentMiner componentMiner, int value, int toolValue, TerrainRaycastResult raycastResult)
		{
			int data = Terrain.ExtractData(value);
			if (DeciduousLeavesBlock.GetSeason(data) == Season.Autumn && DeciduousLeavesBlock.GetTimeOfSeason(data) > 0.5f)
			{
				subsystemTerrain.Project.FindSubsystem<SubsystemParticles>(true).AddParticleSystem(new LeavesParticleSystem(subsystemTerrain, raycastResult.CellFace.Point, 8, false, true, value));
				return new BlockPlacementData
				{
					Value = Terrain.ReplaceData(value, DeciduousLeavesBlock.SetSeason(DeciduousLeavesBlock.SetIsShaken(data, true), Season.Winter)),
					CellFace = raycastResult.CellFace
				};
			}
			return base.GetDigValue(subsystemTerrain, componentMiner, value, toolValue, raycastResult);
		}

		// Token: 0x060001D5 RID: 469 RVA: 0x0000E4E4 File Offset: 0x0000C6E4
		public override void GetDropValues(SubsystemTerrain subsystemTerrain, int oldValue, int newValue, int toolLevel, List<BlockDropValue> dropValues, out bool showDebris)
		{
			if (Terrain.ExtractContents(newValue) == Terrain.ExtractContents(oldValue))
			{
				showDebris = false;
				return;
			}
			if (this.m_random.Bool(0.25f))
			{
				dropValues.Add(new BlockDropValue
				{
					Value = 23,
					Count = 1
				});
				showDebris = true;
				return;
			}
			Season season = DeciduousLeavesBlock.GetSeason(Terrain.ExtractData(oldValue));
			int blockContents = Terrain.ExtractContents(oldValue);
			int timeOfSeason = (Terrain.ExtractData(oldValue) & 7) << 14;
			int dropVaule = (int)((int)season << 17 | (Season)blockContents | (Season)timeOfSeason);
			dropValues.Add(new BlockDropValue
			{
				Value = dropVaule,
				Count = 1
			});
			showDebris = true;
		}

		// Token: 0x060001D6 RID: 470 RVA: 0x0000E58C File Offset: 0x0000C78C
		public override string GetDisplayName(SubsystemTerrain subsystemTerrain, int value)
		{
			string displayName = base.GetDisplayName(subsystemTerrain, value);
			string seasonPrefix;
			switch (DeciduousLeavesBlock.GetSeason(Terrain.ExtractData(value)))
			{
			case Season.Summer:
				seasonPrefix = LanguageControl.Get("DeciduousLeavesBlock", 0);
				break;
			case Season.Autumn:
				seasonPrefix = LanguageControl.Get("DeciduousLeavesBlock", 1);
				break;
			case Season.Winter:
				seasonPrefix = LanguageControl.Get("DeciduousLeavesBlock", 2);
				break;
			default:
				seasonPrefix = LanguageControl.Get("DeciduousLeavesBlock", 3);
				break;
			}
			return seasonPrefix + displayName;
		}

		// Token: 0x060001D7 RID: 471 RVA: 0x0000E5FF File Offset: 0x0000C7FF
		public override IEnumerable<int> GetCreativeValues()
		{
			DeciduousLeavesBlock.<GetCreativeValues>d__27 <GetCreativeValues>d__ = new DeciduousLeavesBlock.<GetCreativeValues>d__27(-2);
			<GetCreativeValues>d__.<>4__this = this;
			return <GetCreativeValues>d__;
		}

		// Token: 0x060001D8 RID: 472 RVA: 0x0000E610 File Offset: 0x0000C810
		public override int GetShadowStrength(int value)
		{
			Season season = DeciduousLeavesBlock.GetSeason(Terrain.ExtractData(value));
			int shadowStrength;
			if (season != Season.Winter)
			{
				if (season != Season.Spring)
				{
					shadowStrength = base.GetShadowStrength(value);
				}
				else
				{
					shadowStrength = base.GetShadowStrength(value) / 2;
				}
			}
			else
			{
				shadowStrength = base.GetShadowStrength(value) / 3;
			}
			return shadowStrength;
		}

		// Token: 0x060001D9 RID: 473 RVA: 0x0000E654 File Offset: 0x0000C854
		public virtual float GetLeafDropProbability(int value)
		{
			int data = Terrain.ExtractData(value);
			Season season = DeciduousLeavesBlock.GetSeason(data);
			float probability;
			if (season != Season.Summer)
			{
				if (season != Season.Autumn)
				{
					probability = 0f;
				}
				else
				{
					probability = MathUtils.Lerp(0.04f, 0.16f, DeciduousLeavesBlock.GetTimeOfSeason(data));
				}
			}
			else
			{
				probability = 0.015f;
			}
			return probability;
		}

		// Token: 0x060001DA RID: 474 RVA: 0x0000E6A0 File Offset: 0x0000C8A0
		public virtual int SetTimeOfYear(int data, float timeOfYear)
		{
			float num = IntervalUtils.Interval(this.SummerStart, timeOfYear);
			int num2;
			if (num < this.SummerInterval)
			{
				num2 = DeciduousLeavesBlock.SetSeason(DeciduousLeavesBlock.SetTimeOfSeason(data, num * this.SummerIntervalInv), Season.Summer);
			}
			else
			{
				float num3 = IntervalUtils.Interval(this.AutumnStart, timeOfYear);
				if (num3 < this.AutumnInterval)
				{
					num2 = DeciduousLeavesBlock.SetSeason(DeciduousLeavesBlock.SetTimeOfSeason(data, num3 * this.AutumnIntervalInv), Season.Autumn);
				}
				else
				{
					float num4 = IntervalUtils.Interval(this.WinterStart, timeOfYear);
					if (num4 < this.WinterInterval)
					{
						num2 = DeciduousLeavesBlock.SetSeason(DeciduousLeavesBlock.SetTimeOfSeason(data, num4 * this.WinterIntervalInv), Season.Winter);
					}
					else
					{
						float num5 = IntervalUtils.Interval(this.SpringStart, timeOfYear);
						num2 = DeciduousLeavesBlock.SetSeason(DeciduousLeavesBlock.SetTimeOfSeason(data, num5 * this.SpringIntervalInv), Season.Spring);
					}
				}
			}
			if (DeciduousLeavesBlock.GetIsShaken(data))
			{
				if (DeciduousLeavesBlock.GetSeason(num2) == Season.Autumn)
				{
					return data;
				}
				if (DeciduousLeavesBlock.GetSeason(num2) != Season.Winter)
				{
					num2 = DeciduousLeavesBlock.SetIsShaken(num2, false);
				}
			}
			return num2;
		}

		// Token: 0x060001DB RID: 475 RVA: 0x0000E77D File Offset: 0x0000C97D
		public static Season GetSeason(int data)
		{
			return (Season)(data >> 3 & 3);
		}

		// Token: 0x060001DC RID: 476 RVA: 0x0000E784 File Offset: 0x0000C984
		public static int SetSeason(int data, Season season)
		{
			return (data & -25) | (int)((int)(season & Season.Spring) << 3);
		}

		// Token: 0x060001DD RID: 477 RVA: 0x0000E790 File Offset: 0x0000C990
		public static float GetTimeOfSeason(int data)
		{
			return (float)(data & 7) / 7f;
		}

		// Token: 0x060001DE RID: 478 RVA: 0x0000E79C File Offset: 0x0000C99C
		public static int SetTimeOfSeason(int data, float timeOfSeason)
		{
			int num = (int)(MathUtils.Clamp(timeOfSeason, 0f, 0.999f) * 8f);
			return (data & -8) | (num & 7);
		}

		// Token: 0x060001DF RID: 479 RVA: 0x0000E7C9 File Offset: 0x0000C9C9
		public static bool GetIsShaken(int data)
		{
			return (data & 32) != 0;
		}

		// Token: 0x060001E0 RID: 480 RVA: 0x0000E7D2 File Offset: 0x0000C9D2
		public static int SetIsShaken(int data, bool isManuallyCleared)
		{
			return (data & -33) | (isManuallyCleared ? 32 : 0);
		}

		// Token: 0x060001E1 RID: 481 RVA: 0x0000E7E1 File Offset: 0x0000C9E1
		public static float Hat(float f)
		{
			return 1f - 2f * MathUtils.Abs(f - 0.5f);
		}

		// Token: 0x040000F8 RID: 248
		public Game.Random m_random1 = new Game.Random();

		// Token: 0x040000F9 RID: 249
		public readonly float SummerStart;

		// Token: 0x040000FA RID: 250
		public readonly float AutumnStart;

		// Token: 0x040000FB RID: 251
		public readonly float WinterStart;

		// Token: 0x040000FC RID: 252
		public readonly float SpringStart;

		// Token: 0x040000FD RID: 253
		public readonly float SummerInterval;

		// Token: 0x040000FE RID: 254
		public readonly float AutumnInterval;

		// Token: 0x040000FF RID: 255
		public readonly float WinterInterval;

		// Token: 0x04000100 RID: 256
		public readonly float SpringInterval;

		// Token: 0x04000101 RID: 257
		public readonly float SummerIntervalInv;

		// Token: 0x04000102 RID: 258
		public readonly float AutumnIntervalInv;

		// Token: 0x04000103 RID: 259
		public readonly float WinterIntervalInv;

		// Token: 0x04000104 RID: 260
		public readonly float SpringIntervalInv;

		// Token: 0x04000105 RID: 261
		public readonly BlockColorsMap BlockColorsMap;

		// Token: 0x04000106 RID: 262
		public readonly Color AutumnColor1;

		// Token: 0x04000107 RID: 263
		public readonly Color AutumnColor2;

		// Token: 0x04000108 RID: 264
		public readonly float AutumnTransitionLightening;

		// Token: 0x04000109 RID: 265
		public readonly float AutumnSpeedupFactor;

		// Token: 0x0400010A RID: 266
		public readonly Color SpringColor;

		// Token: 0x0400010B RID: 267
		public new const string fName = "DeciduousLeavesBlock";
	}
}
