using System;
using System.Linq;
using Engine;
using GameEntitySystem;
using TemplatesDatabase;

namespace Game
{
	// Token: 0x020001EA RID: 490
	public class SubsystemPalette : Subsystem
	{
		// Token: 0x06000E92 RID: 3730 RVA: 0x00090F17 File Offset: 0x0008F117
		static SubsystemPalette()
		{
			SubsystemPalette.m_defaultFabricColors = SubsystemPalette.CreateFabricColors(WorldPalette.DefaultColors);
		}

		// Token: 0x06000E93 RID: 3731 RVA: 0x00090F34 File Offset: 0x0008F134
		public Color GetColor(int index)
		{
			return this.m_colors[index];
		}

		// Token: 0x06000E94 RID: 3732 RVA: 0x00090F42 File Offset: 0x0008F142
		public string GetName(int index)
		{
			return this.m_names[index];
		}

		// Token: 0x06000E95 RID: 3733 RVA: 0x00090F4C File Offset: 0x0008F14C
		public Color GetFabricColor(int index)
		{
			return this.m_fabricColors[index];
		}

		// Token: 0x06000E96 RID: 3734 RVA: 0x00090F5A File Offset: 0x0008F15A
		public static Color GetColor(BlockGeometryGenerator generator, int? index)
		{
			if (index == null)
			{
				return Color.White;
			}
			if (generator.SubsystemPalette != null)
			{
				return generator.SubsystemPalette.GetColor(index.Value);
			}
			return WorldPalette.DefaultColors[index.Value];
		}

		// Token: 0x06000E97 RID: 3735 RVA: 0x00090F97 File Offset: 0x0008F197
		public static Color GetColor(DrawBlockEnvironmentData environmentData, int? index)
		{
			return SubsystemPalette.GetColor(environmentData.SubsystemTerrain, index);
		}

		// Token: 0x06000E98 RID: 3736 RVA: 0x00090FA5 File Offset: 0x0008F1A5
		public static Color GetColor(SubsystemTerrain subsystemTerrain, int? index)
		{
			if (index == null)
			{
				return Color.White;
			}
			if (subsystemTerrain != null && subsystemTerrain.SubsystemPalette != null)
			{
				return subsystemTerrain.SubsystemPalette.GetColor(index.Value);
			}
			return WorldPalette.DefaultColors[index.Value];
		}

		// Token: 0x06000E99 RID: 3737 RVA: 0x00090FE5 File Offset: 0x0008F1E5
		public static Color GetFabricColor(BlockGeometryGenerator generator, int? index)
		{
			if (index == null)
			{
				return Color.White;
			}
			if (generator.SubsystemPalette != null)
			{
				return generator.SubsystemPalette.GetFabricColor(index.Value);
			}
			return SubsystemPalette.m_defaultFabricColors[index.Value];
		}

		// Token: 0x06000E9A RID: 3738 RVA: 0x00091022 File Offset: 0x0008F222
		public static Color GetFabricColor(DrawBlockEnvironmentData environmentData, int? index)
		{
			return SubsystemPalette.GetFabricColor(environmentData.SubsystemTerrain, index);
		}

		// Token: 0x06000E9B RID: 3739 RVA: 0x00091030 File Offset: 0x0008F230
		public static Color GetFabricColor(SubsystemTerrain subsystemTerrain, int? index)
		{
			if (index == null)
			{
				return Color.White;
			}
			if (subsystemTerrain != null && subsystemTerrain.SubsystemPalette != null)
			{
				return subsystemTerrain.SubsystemPalette.GetFabricColor(index.Value);
			}
			return SubsystemPalette.m_defaultFabricColors[index.Value];
		}

		// Token: 0x06000E9C RID: 3740 RVA: 0x00091070 File Offset: 0x0008F270
		public static string GetName(SubsystemTerrain subsystemTerrain, int? index, string suffix)
		{
			if (index == null)
			{
				return suffix ?? string.Empty;
			}
			string text = LanguageControl.GetWorldPalette(index.Value);
			if (!string.IsNullOrEmpty(suffix))
			{
				return text + " " + suffix;
			}
			return text;
		}

		// Token: 0x06000E9D RID: 3741 RVA: 0x000910B4 File Offset: 0x0008F2B4
		public override void Load(ValuesDictionary valuesDictionary)
		{
			SubsystemGameInfo subsystemGameInfo = base.Project.FindSubsystem<SubsystemGameInfo>(true);
			this.m_colors = subsystemGameInfo.WorldSettings.Palette.Colors.ToArray<Color>();
			this.m_names = subsystemGameInfo.WorldSettings.Palette.Names.ToArray<string>();
			this.m_fabricColors = SubsystemPalette.CreateFabricColors(this.m_colors);
		}

		// Token: 0x06000E9E RID: 3742 RVA: 0x00091118 File Offset: 0x0008F318
		public static Color[] CreateFabricColors(Color[] colors)
		{
			Color[] array = new Color[16];
			for (int i = 0; i < 16; i++)
			{
				Vector3 rgb = new Vector3(colors[i]);
				Vector3 hsv = Color.RgbToHsv(rgb);
				hsv.Y *= 0.85f;
				rgb = Color.HsvToRgb(hsv);
				array[i] = new Color(rgb);
			}
			return array;
		}

		// Token: 0x04000896 RID: 2198
		public static readonly Color[] m_defaultFabricColors = new Color[16];

		// Token: 0x04000897 RID: 2199
		public string[] m_names;

		// Token: 0x04000898 RID: 2200
		public Color[] m_colors;

		// Token: 0x04000899 RID: 2201
		public Color[] m_fabricColors;
	}
}
