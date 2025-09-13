using System;
using System.Collections.Generic;
using Engine;
using Engine.Graphics;
using Game.NetWork;
using GameEntitySystem;
using TemplatesDatabase;

namespace Game
{
	// Token: 0x02000226 RID: 550
	public class ComponentDiggingCracks : Component, IDrawable
	{
		// Token: 0x170001A9 RID: 425
		// (get) Token: 0x06001225 RID: 4645 RVA: 0x000B05A9 File Offset: 0x000AE7A9
		public int[] DrawOrders
		{
			get
			{
				return ComponentDiggingCracks.m_drawOrders;
			}
		}

		// Token: 0x06001226 RID: 4646 RVA: 0x000B05B0 File Offset: 0x000AE7B0
		public void DisposeBuffers()
		{
			foreach (TerrainChunkGeometry.Buffer b in this.Buffers)
			{
				b.Dispose();
			}
			this.Buffers.Clear();
		}

		// Token: 0x06001227 RID: 4647 RVA: 0x000B0610 File Offset: 0x000AE810
		public void Draw(Camera camera, int drawOrder)
		{
			if (this.m_componentMiner.DigCellFace == null || this.m_componentMiner.DigProgress <= 0f || this.m_componentMiner.DigTime <= 0.2f)
			{
				return;
			}
			Point3 point = this.m_componentMiner.DigCellFace.Value.Point;
			if (CommonLib.WorkType == WorkType.Client)
			{
				if (this.m_players.MainPlayer == null)
				{
					return;
				}
				if (Vector3.DistanceSquared(this.m_players.MainPlayer.GameWidget.ActiveCamera.ViewPosition, new Vector3(point)) > (float)MathUtils.Sqr(SettingsManager.VisibilityRange))
				{
					return;
				}
			}
			int cellValue = this.m_subsystemTerrain.Terrain.GetCellValue(point.X, point.Y, point.Z);
			int num = Terrain.ExtractContents(cellValue);
			Block block = BlocksManager.Blocks[num];
			if (cellValue != this.m_value || point != this.m_point)
			{
				foreach (KeyValuePair<Texture2D, TerrainGeometry[]> item in this.DrawItem)
				{
					TerrainGeometrySubset[] subsets = item.Value[this.defaultSlice].Subsets;
					for (int p = 0; p < subsets.Length; p++)
					{
						subsets[p].Indices.Clear();
						subsets[p].Vertices.Clear();
					}
				}
				this.DisposeBuffers();
				block.GenerateTerrainVertices(this.m_subsystemTerrain.BlockGeometryGenerator, this.DrawItem[this.defaultTexture][this.defaultSlice], cellValue, point.X, point.Y, point.Z);
				this.m_point = point;
				this.m_value = cellValue;
				TerrainRenderer.CompileDrawSubsets(this.DrawItem, this.Buffers, new Func<TerrainVertex, TerrainVertex>(block.SetDiggingCrackingTextureTransform));
			}
			Vector3 viewPosition = camera.ViewPosition;
			Vector3 v = new Vector3(MathUtils.Floor(viewPosition.X), 0f, MathUtils.Floor(viewPosition.Z));
			Matrix value = Matrix.CreateTranslation(v - viewPosition) * camera.ViewMatrix.OrientationMatrix * camera.ProjectionMatrix;
			float x = this.m_subsystemSky.ViewFogRange.X;
			float y = this.m_subsystemSky.ViewFogRange.Y;
			try
			{
				Display.BlendState = BlendState.NonPremultiplied;
				Display.DepthStencilState = DepthStencilState.Default;
				Display.RasterizerState = RasterizerState.CullCounterClockwiseScissor;
				this.m_shader.GetParameter("u_origin", false).SetValue(v.XZ);
				this.m_shader.GetParameter("u_viewProjectionMatrix", false).SetValue(value);
				this.m_shader.GetParameter("u_viewPosition", false).SetValue(camera.ViewPosition);
				this.m_shader.GetParameter("u_samplerState", false).SetValue(SamplerState.PointWrap);
				this.m_shader.GetParameter("u_fogColor", false).SetValue(new Vector3(this.m_subsystemSky.ViewFogColor));
				this.m_shader.GetParameter("u_fogYMultiplier", false).SetValue(this.m_subsystemSky.VisibilityRangeYMultiplier);
				this.m_shader.GetParameter("u_fogBottomTopDensity", false).SetValue(new Vector3(this.m_subsystemSky.ViewFogBottom, this.m_subsystemSky.ViewFogTop, this.m_subsystemSky.ViewFogDensity));
				this.m_shader.GetParameter("u_hazeStartDensity", false).SetValue(new Vector2(this.m_subsystemSky.ViewHazeStart, this.m_subsystemSky.ViewHazeDensity));
				this.m_shader.GetParameter("u_alphaThreshold", false).SetValue(0.5f);
				for (int i = 0; i < this.Buffers.Count; i++)
				{
					this.m_shader.GetParameter("u_texture", false).SetValue(block.GetDiggingCrackingTexture(this.m_componentMiner, this.m_componentMiner.m_digProgress, cellValue, this.m_textures));
					Display.DrawIndexed(PrimitiveType.TriangleList, this.m_shader, this.Buffers[i].VertexBuffer, this.Buffers[i].IndexBuffer, 0, this.Buffers[i].IndexBuffer.IndicesCount);
				}
			}
			catch
			{
			}
		}

		// Token: 0x06001228 RID: 4648 RVA: 0x000B0AA0 File Offset: 0x000AECA0
		public override void Load(ValuesDictionary valuesDictionary, IdToEntityMap idToEntityMap)
		{
			this.m_players = base.Project.FindSubsystem<SubsystemPlayers>();
			this.m_sky = base.Project.FindSubsystem<SubsystemSky>();
			this.defaultTexture = base.Project.FindSubsystem<SubsystemAnimatedTextures>().AnimatedBlocksTexture;
			this.DrawItem = new Dictionary<Texture2D, TerrainGeometry[]>();
			TerrainGeometry[] list = new TerrainGeometry[16];
			for (int i = 0; i < 16; i++)
			{
				TerrainGeometry t = new TerrainGeometry(this.DrawItem, i);
				list[i] = t;
			}
			this.DrawItem.Add(this.defaultTexture, list);
			this.m_subsystemTerrain = base.Project.FindSubsystem<SubsystemTerrain>(true);
			this.m_subsystemSky = base.Project.FindSubsystem<SubsystemSky>(true);
			this.m_componentMiner = base.Entity.FindComponent<ComponentMiner>(true);
			this.m_shader = ContentManager.Get<Shader>("Shaders/AlphaTested", null);
			this.m_textures = new Texture2D[8];
			for (int j = 0; j < 8; j++)
			{
				this.m_textures[j] = ContentManager.Get<Texture2D>(string.Format("Textures/Cracks{0}", j + 1), null);
			}
		}

		// Token: 0x04000B1A RID: 2842
		public SubsystemTerrain m_subsystemTerrain;

		// Token: 0x04000B1B RID: 2843
		public SubsystemSky m_subsystemSky;

		// Token: 0x04000B1C RID: 2844
		public ComponentMiner m_componentMiner;

		// Token: 0x04000B1D RID: 2845
		public Texture2D[] m_textures;

		// Token: 0x04000B1E RID: 2846
		private Texture2D defaultTexture;

		// Token: 0x04000B1F RID: 2847
		private int defaultSlice;

		// Token: 0x04000B20 RID: 2848
		public Shader m_shader;

		// Token: 0x04000B21 RID: 2849
		public Dictionary<Texture2D, TerrainGeometry[]> DrawItem;

		// Token: 0x04000B22 RID: 2850
		public TerrainGeometry m_geometry;

		// Token: 0x04000B23 RID: 2851
		public Point3 m_point;

		// Token: 0x04000B24 RID: 2852
		public int m_value;

		// Token: 0x04000B25 RID: 2853
		public static int[] m_drawOrders = new int[]
		{
			200
		};

		// Token: 0x04000B26 RID: 2854
		private SubsystemPlayers m_players;

		// Token: 0x04000B27 RID: 2855
		private SubsystemSky m_sky;

		// Token: 0x04000B28 RID: 2856
		public DynamicArray<TerrainChunkGeometry.Buffer> Buffers = new DynamicArray<TerrainChunkGeometry.Buffer>();

		// Token: 0x0200060C RID: 1548
		public class Geometry : TerrainGeometry
		{
			// Token: 0x06002E65 RID: 11877 RVA: 0x00161A30 File Offset: 0x0015FC30
			public Geometry()
			{
				TerrainGeometrySubset terrainGeometrySubset = new TerrainGeometrySubset();
				this.SubsetOpaque = terrainGeometrySubset;
				this.SubsetAlphaTest = terrainGeometrySubset;
				this.SubsetTransparent = terrainGeometrySubset;
				this.OpaqueSubsetsByFace = new TerrainGeometrySubset[]
				{
					terrainGeometrySubset,
					terrainGeometrySubset,
					terrainGeometrySubset,
					terrainGeometrySubset,
					terrainGeometrySubset,
					terrainGeometrySubset
				};
				this.AlphaTestSubsetsByFace = new TerrainGeometrySubset[]
				{
					terrainGeometrySubset,
					terrainGeometrySubset,
					terrainGeometrySubset,
					terrainGeometrySubset,
					terrainGeometrySubset,
					terrainGeometrySubset
				};
				this.TransparentSubsetsByFace = new TerrainGeometrySubset[]
				{
					terrainGeometrySubset,
					terrainGeometrySubset,
					terrainGeometrySubset,
					terrainGeometrySubset,
					terrainGeometrySubset,
					terrainGeometrySubset
				};
			}
		}

		// Token: 0x0200060D RID: 1549
		private struct CracksVertex
		{
			// Token: 0x0400206C RID: 8300
			public float X;

			// Token: 0x0400206D RID: 8301
			public float Y;

			// Token: 0x0400206E RID: 8302
			public float Z;

			// Token: 0x0400206F RID: 8303
			public float Tx;

			// Token: 0x04002070 RID: 8304
			public float Ty;

			// Token: 0x04002071 RID: 8305
			public Color Color;

			// Token: 0x04002072 RID: 8306
			public static readonly VertexDeclaration VertexDeclaration = new VertexDeclaration(new VertexElement[]
			{
				new VertexElement(0, VertexElementFormat.Vector3, VertexElementSemantic.Position),
				new VertexElement(12, VertexElementFormat.Vector2, VertexElementSemantic.TextureCoordinate),
				new VertexElement(20, VertexElementFormat.NormalizedByte4, VertexElementSemantic.Color)
			});
		}
	}
}
