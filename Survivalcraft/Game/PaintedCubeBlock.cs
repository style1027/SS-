using System;
using System.Collections.Generic;
using Engine;
using Engine.Graphics;

namespace Game
{
	// Token: 0x020000C9 RID: 201
	public abstract class PaintedCubeBlock : CubeBlock, IPaintableBlock
	{
		// Token: 0x06000429 RID: 1065 RVA: 0x00019630 File Offset: 0x00017830
		public PaintedCubeBlock(int coloredTextureSlot)
		{
			this.m_coloredTextureSlot = coloredTextureSlot;
		}

		// Token: 0x0600042A RID: 1066 RVA: 0x0001963F File Offset: 0x0001783F
		public override int GetFaceTextureSlot(int face, int value)
		{
			if (!PaintedCubeBlock.IsColored(Terrain.ExtractData(value)))
			{
				return this.DefaultTextureSlot;
			}
			return this.m_coloredTextureSlot;
		}

		// Token: 0x0600042B RID: 1067 RVA: 0x0001965C File Offset: 0x0001785C
		public override void GenerateTerrainVertices(BlockGeometryGenerator generator, TerrainGeometry geometry, int value, int x, int y, int z)
		{
			int data = Terrain.ExtractData(value);
			Color color = SubsystemPalette.GetColor(generator, PaintedCubeBlock.GetColor(data));
			generator.GenerateCubeVertices(this, value, x, y, z, color, geometry.OpaqueSubsetsByFace);
		}

		// Token: 0x0600042C RID: 1068 RVA: 0x00019694 File Offset: 0x00017894
		public override void DrawBlock(PrimitivesRenderer3D primitivesRenderer, int value, Color color, float size, ref Matrix matrix, DrawBlockEnvironmentData environmentData)
		{
			int data = Terrain.ExtractData(value);
			color *= SubsystemPalette.GetColor(environmentData, PaintedCubeBlock.GetColor(data));
			BlocksManager.DrawCubeBlock(primitivesRenderer, value, new Vector3(size), ref matrix, color, color, environmentData);
		}

		// Token: 0x0600042D RID: 1069 RVA: 0x000196D1 File Offset: 0x000178D1
		public override IEnumerable<int> GetCreativeValues()
		{
			PaintedCubeBlock.<GetCreativeValues>d__5 <GetCreativeValues>d__ = new PaintedCubeBlock.<GetCreativeValues>d__5(-2);
			<GetCreativeValues>d__.<>4__this = this;
			return <GetCreativeValues>d__;
		}

		// Token: 0x0600042E RID: 1070 RVA: 0x000196E4 File Offset: 0x000178E4
		public override void GetDropValues(SubsystemTerrain subsystemTerrain, int oldValue, int newValue, int toolLevel, List<BlockDropValue> dropValues, out bool showDebris)
		{
			int data = Terrain.ExtractData(oldValue);
			if (PaintedCubeBlock.GetColor(data) != null)
			{
				showDebris = true;
				if (toolLevel >= this.RequiredToolLevel)
				{
					dropValues.Add(new BlockDropValue
					{
						Value = Terrain.MakeBlockValue(this.DefaultDropContent, 0, data),
						Count = (int)this.DefaultDropCount
					});
					return;
				}
			}
			else
			{
				base.GetDropValues(subsystemTerrain, oldValue, newValue, toolLevel, dropValues, out showDebris);
			}
		}

		// Token: 0x0600042F RID: 1071 RVA: 0x00019758 File Offset: 0x00017958
		public override BlockDebrisParticleSystem CreateDebrisParticleSystem(SubsystemTerrain subsystemTerrain, Vector3 position, int value, float strength)
		{
			int data = Terrain.ExtractData(value);
			Color color = SubsystemPalette.GetColor(subsystemTerrain, PaintedCubeBlock.GetColor(data));
			return new BlockDebrisParticleSystem(subsystemTerrain, position, strength, this.DestructionDebrisScale, color, this.GetFaceTextureSlot(0, value));
		}

		// Token: 0x06000430 RID: 1072 RVA: 0x00019794 File Offset: 0x00017994
		public override string GetDisplayName(SubsystemTerrain subsystemTerrain, int value)
		{
			int data = Terrain.ExtractData(value);
			return SubsystemPalette.GetName(subsystemTerrain, PaintedCubeBlock.GetColor(data), LanguageControl.GetBlock(string.Format("{0}:{1}", base.GetType().Name, data.ToString()), "DisplayName"));
		}

		// Token: 0x06000431 RID: 1073 RVA: 0x000197DC File Offset: 0x000179DC
		public override string GetCategory(int value)
		{
			if (PaintedCubeBlock.GetColor(Terrain.ExtractData(value)) == null)
			{
				return base.GetCategory(value);
			}
			return "Painted";
		}

		// Token: 0x06000432 RID: 1074 RVA: 0x0001980B File Offset: 0x00017A0B
		public int? GetPaintColor(int value)
		{
			return PaintedCubeBlock.GetColor(Terrain.ExtractData(value));
		}

		// Token: 0x06000433 RID: 1075 RVA: 0x00019818 File Offset: 0x00017A18
		public int Paint(SubsystemTerrain terrain, int value, int? color)
		{
			int data = Terrain.ExtractData(value);
			return Terrain.ReplaceData(value, PaintedCubeBlock.SetColor(data, color));
		}

		// Token: 0x06000434 RID: 1076 RVA: 0x00019839 File Offset: 0x00017A39
		public static bool IsColored(int data)
		{
			return (data & 1) != 0;
		}

		// Token: 0x06000435 RID: 1077 RVA: 0x00019844 File Offset: 0x00017A44
		public static int? GetColor(int data)
		{
			if ((data & 1) != 0)
			{
				return new int?(data >> 1 & 15);
			}
			return null;
		}

		// Token: 0x06000436 RID: 1078 RVA: 0x0001986B File Offset: 0x00017A6B
		public static int SetColor(int data, int? color)
		{
			if (color != null)
			{
				return (data & -32) | 1 | color.Value << 1;
			}
			return data & -32;
		}

		// Token: 0x040001FA RID: 506
		public int m_coloredTextureSlot;
	}
}
