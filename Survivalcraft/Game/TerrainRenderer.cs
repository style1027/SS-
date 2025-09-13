using System;
using System.Collections.Generic;
using Engine;
using Engine.Graphics;

namespace Game
{
	// Token: 0x0200036B RID: 875
	public class TerrainRenderer : IDisposable
	{
		// Token: 0x17000401 RID: 1025
		// (get) Token: 0x06001D71 RID: 7537 RVA: 0x0010E00C File Offset: 0x0010C20C
		public string ChunksGpuMemoryUsage
		{
			get
			{
				long num = 0L;
				TerrainChunk[] allocatedChunks = this.m_subsystemTerrain.Terrain.AllocatedChunks;
				foreach (TerrainChunk terrainChunk in allocatedChunks)
				{
					if (terrainChunk.Geometry != null)
					{
						foreach (TerrainChunkGeometry.Buffer buffer in terrainChunk.Buffers)
						{
							long num2 = num;
							VertexBuffer vertexBuffer = buffer.VertexBuffer;
							num = num2 + (long)((vertexBuffer != null) ? vertexBuffer.GetGpuMemoryUsage() : 0);
							long num3 = num;
							IndexBuffer indexBuffer = buffer.IndexBuffer;
							num = num3 + (long)((indexBuffer != null) ? indexBuffer.GetGpuMemoryUsage() : 0);
						}
					}
				}
				return string.Format("{0:0.0}MB", num / 1024L / 1024L);
			}
		}

		// Token: 0x06001D72 RID: 7538 RVA: 0x0010E0DC File Offset: 0x0010C2DC
		public TerrainRenderer(SubsystemTerrain subsystemTerrain)
		{
			this.m_subsystemTerrain = subsystemTerrain;
			this.m_subsystemSky = subsystemTerrain.Project.FindSubsystem<SubsystemSky>(true);
			this.m_subsystemAnimatedTextures = subsystemTerrain.SubsystemAnimatedTextures;
			if (TerrainRenderer.m_opaqueShader == null)
			{
				TerrainRenderer.m_opaqueShader = new Shader(ShaderCodeManager.GetFast("Shaders/Opaque.vsh"), ShaderCodeManager.GetFast("Shaders/Opaque.psh"), new ShaderMacro[]
				{
					new ShaderMacro("Opaque")
				});
			}
			if (TerrainRenderer.m_alphaTestedShader == null)
			{
				TerrainRenderer.m_alphaTestedShader = new Shader(ShaderCodeManager.GetFast("Shaders/AlphaTested.vsh"), ShaderCodeManager.GetFast("Shaders/AlphaTested.psh"), new ShaderMacro[]
				{
					new ShaderMacro("ALPHATESTED")
				});
			}
			if (TerrainRenderer.m_transparentShader == null)
			{
				TerrainRenderer.m_transparentShader = new Shader(ShaderCodeManager.GetFast("Shaders/Transparent.vsh"), ShaderCodeManager.GetFast("Shaders/Transparent.psh"), new ShaderMacro[]
				{
					new ShaderMacro("Transparent")
				});
			}
			Display.DeviceReset += this.Display_DeviceReset;
		}

		// Token: 0x06001D73 RID: 7539 RVA: 0x0010E230 File Offset: 0x0010C430
		public void PrepareForDrawing(Camera camera)
		{
			Vector2 xZ = camera.ViewPosition.XZ;
			float num = MathUtils.Sqr(this.m_subsystemSky.VisibilityRange);
			BoundingFrustum viewFrustum = camera.ViewFrustum;
			int gameWidgetIndex = camera.GameWidget.GameWidgetIndex;
			this.m_chunksToDraw.Clear();
			TerrainChunk[] allocatedChunks = this.m_subsystemTerrain.Terrain.AllocatedChunks;
			foreach (TerrainChunk terrainChunk in allocatedChunks)
			{
				if (!terrainChunk.HazeEnds.ContainsKey(gameWidgetIndex))
				{
					terrainChunk.HazeEnds.Add(gameWidgetIndex, 0f);
				}
				if (terrainChunk.NewGeometryData)
				{
					TerrainChunkGeometry geometry = terrainChunk.Geometry;
					lock (geometry)
					{
						if (terrainChunk.NewGeometryData)
						{
							terrainChunk.NewGeometryData = false;
							this.SetupTerrainChunkGeometryVertexIndexBuffers(terrainChunk);
						}
					}
				}
				terrainChunk.DrawDistanceSquared = Vector2.DistanceSquared(xZ, terrainChunk.Center);
				if (terrainChunk.DrawDistanceSquared <= num)
				{
					if (viewFrustum.Intersection(terrainChunk.BoundingBox))
					{
						this.m_chunksToDraw.Add(terrainChunk);
					}
					if (terrainChunk.State == TerrainChunkState.Valid)
					{
						float num2 = terrainChunk.HazeEnds[gameWidgetIndex];
						if (num2 != 3.4028235E+38f)
						{
							if (num2 == 0f)
							{
								this.StartChunkFadeIn(camera, terrainChunk);
							}
							else
							{
								this.RunChunkFadeIn(camera, terrainChunk);
							}
						}
					}
				}
				else
				{
					terrainChunk.HazeEnds[gameWidgetIndex] = 0f;
				}
			}
			TerrainRenderer.ChunksDrawn = 0;
			TerrainRenderer.ChunkDrawCalls = 0;
			TerrainRenderer.ChunkTrianglesDrawn = 0;
		}

		// Token: 0x06001D74 RID: 7540 RVA: 0x0010E3D0 File Offset: 0x0010C5D0
		public void DrawOpaque(Camera camera)
		{
			int gameWidgetIndex = camera.GameWidget.GameWidgetIndex;
			Vector3 viewPosition = camera.ViewPosition;
			Vector3 v = new Vector3(MathUtils.Floor(viewPosition.X), 0f, MathUtils.Floor(viewPosition.Z));
			Matrix value = Matrix.CreateTranslation(v - viewPosition) * camera.ViewMatrix.OrientationMatrix * camera.ProjectionMatrix;
			Display.BlendState = BlendState.Opaque;
			Display.DepthStencilState = DepthStencilState.Default;
			Display.RasterizerState = RasterizerState.CullCounterClockwiseScissor;
			TerrainRenderer.m_opaqueShader.GetParameter("u_origin", true).SetValue(v.XZ);
			TerrainRenderer.m_opaqueShader.GetParameter("u_viewProjectionMatrix", true).SetValue(value);
			TerrainRenderer.m_opaqueShader.GetParameter("u_viewPosition", true).SetValue(viewPosition);
			TerrainRenderer.m_opaqueShader.GetParameter("u_samplerState", true).SetValue(SettingsManager.TerrainMipmapsEnabled ? this.m_samplerStateMips : this.m_samplerState);
			TerrainRenderer.m_opaqueShader.GetParameter("u_fogYMultiplier", true).SetValue(this.m_subsystemSky.VisibilityRangeYMultiplier);
			TerrainRenderer.m_opaqueShader.GetParameter("u_fogColor", true).SetValue(new Vector3(this.m_subsystemSky.ViewFogColor));
			TerrainRenderer.m_opaqueShader.GetParameter("u_fogBottomTopDensity", false).SetValue(new Vector3(this.m_subsystemSky.ViewFogBottom, this.m_subsystemSky.ViewFogTop, this.m_subsystemSky.ViewFogDensity));
			ShaderParameter parameter = TerrainRenderer.m_opaqueShader.GetParameter("u_hazeStartDensity", false);
			ModsManager.HookAction("SetShaderParameter", delegate(ModLoader modLoader)
			{
				modLoader.SetShaderParameter(TerrainRenderer.m_opaqueShader, camera);
				return true;
			});
			Point2 point = Terrain.ToChunk(camera.ViewPosition.XZ);
			TerrainChunk chunk = this.m_subsystemTerrain.Terrain.GetChunkAtCoords(point.X, point.Y);
			for (int i = 0; i < this.m_chunksToDraw.Count; i++)
			{
				TerrainChunk terrainChunk = this.m_chunksToDraw[i];
				float num = MathUtils.Min(terrainChunk.HazeEnds[gameWidgetIndex], this.m_subsystemSky.ViewHazeStart + 1f / this.m_subsystemSky.ViewHazeDensity);
				float num2 = MathUtils.Min(this.m_subsystemSky.ViewHazeStart, num - 1f);
				parameter.SetValue(new Vector2(num2, 1f / (num - num2)));
				int num3 = 16;
				if (viewPosition.Z > terrainChunk.BoundingBox.Min.Z)
				{
					num3 |= 1;
				}
				if (viewPosition.X > terrainChunk.BoundingBox.Min.X)
				{
					num3 |= 2;
				}
				if (viewPosition.Z < terrainChunk.BoundingBox.Max.Z)
				{
					num3 |= 4;
				}
				if (viewPosition.X < terrainChunk.BoundingBox.Max.X)
				{
					num3 |= 8;
				}
				this.DrawTerrainChunkGeometrySubsets(TerrainRenderer.m_opaqueShader, terrainChunk, num3, true);
				TerrainRenderer.ChunksDrawn++;
			}
		}

		// Token: 0x06001D75 RID: 7541 RVA: 0x0010E704 File Offset: 0x0010C904
		public void DrawAlphaTested(Camera camera)
		{
			int gameWidgetIndex = camera.GameWidget.GameWidgetIndex;
			Vector3 viewPosition = camera.ViewPosition;
			Vector3 v = new Vector3(MathUtils.Floor(viewPosition.X), 0f, MathUtils.Floor(viewPosition.Z));
			Matrix value = Matrix.CreateTranslation(v - viewPosition) * camera.ViewMatrix.OrientationMatrix * camera.ProjectionMatrix;
			Display.BlendState = BlendState.Opaque;
			Display.DepthStencilState = DepthStencilState.Default;
			Display.RasterizerState = RasterizerState.CullCounterClockwiseScissor;
			TerrainRenderer.m_alphaTestedShader.GetParameter("u_origin", true).SetValue(v.XZ);
			TerrainRenderer.m_alphaTestedShader.GetParameter("u_viewProjectionMatrix", true).SetValue(value);
			TerrainRenderer.m_alphaTestedShader.GetParameter("u_viewPosition", true).SetValue(viewPosition);
			TerrainRenderer.m_alphaTestedShader.GetParameter("u_samplerState", true).SetValue(SettingsManager.TerrainMipmapsEnabled ? this.m_samplerStateMips : this.m_samplerState);
			TerrainRenderer.m_alphaTestedShader.GetParameter("u_fogYMultiplier", true).SetValue(this.m_subsystemSky.VisibilityRangeYMultiplier);
			TerrainRenderer.m_alphaTestedShader.GetParameter("u_fogColor", true).SetValue(new Vector3(this.m_subsystemSky.ViewFogColor));
			TerrainRenderer.m_alphaTestedShader.GetParameter("u_fogBottomTopDensity", false).SetValue(new Vector3(this.m_subsystemSky.ViewFogBottom, this.m_subsystemSky.ViewFogTop, this.m_subsystemSky.ViewFogDensity));
			TerrainRenderer.m_alphaTestedShader.GetParameter("u_alphaThreshold", false).SetValue(0.5f);
			ShaderParameter parameter = TerrainRenderer.m_alphaTestedShader.GetParameter("u_hazeStartDensity", false);
			ModsManager.HookAction("SetShaderParameter", delegate(ModLoader modLoader)
			{
				modLoader.SetShaderParameter(TerrainRenderer.m_alphaTestedShader, camera);
				return true;
			});
			for (int i = 0; i < this.m_chunksToDraw.Count; i++)
			{
				TerrainChunk terrainChunk = this.m_chunksToDraw[i];
				float num = MathUtils.Min(terrainChunk.HazeEnds[gameWidgetIndex], this.m_subsystemSky.ViewHazeStart + 1f / this.m_subsystemSky.ViewHazeDensity);
				float num2 = MathUtils.Min(this.m_subsystemSky.ViewHazeStart, num - 1f);
				parameter.SetValue(new Vector2(num2, 1f / (num - num2)));
				int subsetsMask = 32;
				this.DrawTerrainChunkGeometrySubsets(TerrainRenderer.m_alphaTestedShader, terrainChunk, subsetsMask, true);
			}
		}

		// Token: 0x06001D76 RID: 7542 RVA: 0x0010E990 File Offset: 0x0010CB90
		public void DrawTransparent(Camera camera)
		{
			int gameWidgetIndex = camera.GameWidget.GameWidgetIndex;
			Vector3 viewPosition = camera.ViewPosition;
			Vector3 v = new Vector3(MathUtils.Floor(viewPosition.X), 0f, MathUtils.Floor(viewPosition.Z));
			Matrix value = Matrix.CreateTranslation(v - viewPosition) * camera.ViewMatrix.OrientationMatrix * camera.ProjectionMatrix;
			Display.BlendState = BlendState.AlphaBlend;
			Display.DepthStencilState = DepthStencilState.Default;
			Display.RasterizerState = ((this.m_subsystemSky.ViewUnderWaterDepth > 0f) ? RasterizerState.CullClockwiseScissor : RasterizerState.CullCounterClockwiseScissor);
			TerrainRenderer.m_transparentShader.GetParameter("u_origin", true).SetValue(v.XZ);
			TerrainRenderer.m_transparentShader.GetParameter("u_viewProjectionMatrix", true).SetValue(value);
			TerrainRenderer.m_transparentShader.GetParameter("u_viewPosition", true).SetValue(viewPosition);
			TerrainRenderer.m_transparentShader.GetParameter("u_samplerState", true).SetValue(SettingsManager.TerrainMipmapsEnabled ? this.m_samplerStateMips : this.m_samplerState);
			TerrainRenderer.m_transparentShader.GetParameter("u_fogYMultiplier", true).SetValue(this.m_subsystemSky.VisibilityRangeYMultiplier);
			TerrainRenderer.m_transparentShader.GetParameter("u_fogColor", true).SetValue(new Vector3(this.m_subsystemSky.ViewFogColor));
			TerrainRenderer.m_transparentShader.GetParameter("u_fogBottomTopDensity", false).SetValue(new Vector3(this.m_subsystemSky.ViewFogBottom, this.m_subsystemSky.ViewFogTop, this.m_subsystemSky.ViewFogDensity));
			ShaderParameter parameter = TerrainRenderer.m_transparentShader.GetParameter("u_hazeStartDensity", false);
			ModsManager.HookAction("SetShaderParameter", delegate(ModLoader modLoader)
			{
				modLoader.SetShaderParameter(TerrainRenderer.m_transparentShader, camera);
				return true;
			});
			for (int i = 0; i < this.m_chunksToDraw.Count; i++)
			{
				TerrainChunk terrainChunk = this.m_chunksToDraw[i];
				float num = MathUtils.Min(terrainChunk.HazeEnds[gameWidgetIndex], this.m_subsystemSky.ViewHazeStart + 1f / this.m_subsystemSky.ViewHazeDensity);
				float num2 = MathUtils.Min(this.m_subsystemSky.ViewHazeStart, num - 1f);
				parameter.SetValue(new Vector2(num2, 1f / (num - num2)));
				int subsetsMask = 64;
				this.DrawTerrainChunkGeometrySubsets(TerrainRenderer.m_transparentShader, terrainChunk, subsetsMask, true);
			}
		}

		// Token: 0x06001D77 RID: 7543 RVA: 0x0010EC19 File Offset: 0x0010CE19
		public void Dispose()
		{
			Display.DeviceReset -= this.Display_DeviceReset;
		}

		// Token: 0x06001D78 RID: 7544 RVA: 0x0010EC2C File Offset: 0x0010CE2C
		public void Display_DeviceReset()
		{
			this.m_subsystemTerrain.TerrainUpdater.DowngradeAllChunksState(TerrainChunkState.InvalidVertices1, false);
			TerrainChunk[] allocatedChunks = this.m_subsystemTerrain.Terrain.AllocatedChunks;
			foreach (TerrainChunk terrainChunk in allocatedChunks)
			{
				this.DisposeTerrainChunkGeometryVertexIndexBuffers(terrainChunk);
			}
		}

		// Token: 0x06001D79 RID: 7545 RVA: 0x0010EC78 File Offset: 0x0010CE78
		public void DisposeTerrainChunkGeometryVertexIndexBuffers(TerrainChunk chunk)
		{
			foreach (TerrainChunkGeometry.Buffer buffer in chunk.Buffers)
			{
				buffer.Dispose();
			}
			chunk.Buffers.Clear();
			chunk.InvalidateSliceContentsHashes();
		}

		// Token: 0x06001D7A RID: 7546 RVA: 0x0010ECDC File Offset: 0x0010CEDC
		public void SetupTerrainChunkGeometryVertexIndexBuffers(TerrainChunk chunk)
		{
			this.DisposeTerrainChunkGeometryVertexIndexBuffers(chunk);
			TerrainRenderer.CompileDrawSubsets(chunk.Draws, chunk.Buffers, null);
			chunk.CopySliceContentsHashes();
		}

		// Token: 0x06001D7B RID: 7547 RVA: 0x0010ED00 File Offset: 0x0010CF00
		public static void CompileDrawSubsets(Dictionary<Texture2D, TerrainGeometry[]> list, DynamicArray<TerrainChunkGeometry.Buffer> buffers, Func<TerrainVertex, TerrainVertex> vertexTransform = null)
		{
			foreach (KeyValuePair<Texture2D, TerrainGeometry[]> item in list)
			{
				TerrainGeometry[] geometry = item.Value;
				int i;
				for (int num = 0; num < 112; num = i)
				{
					int num2 = 0;
					int num3 = 0;
					for (i = num; i < 112; i++)
					{
						int num4 = i / 16;
						int num5 = i % 16;
						TerrainGeometrySubset terrainGeometrySubset = geometry[num5].Subsets[num4];
						if (vertexTransform != null)
						{
							DynamicArray<TerrainVertex> tmpList = new DynamicArray<TerrainVertex>();
							for (int p = 0; p < terrainGeometrySubset.Vertices.Count; p++)
							{
								TerrainVertex vertex = vertexTransform(terrainGeometrySubset.Vertices[p]);
								tmpList.Add(vertex);
							}
							terrainGeometrySubset.Vertices = tmpList;
						}
						if (num2 + terrainGeometrySubset.Vertices.Count > 65535 && i > num)
						{
							break;
						}
						num2 += terrainGeometrySubset.Vertices.Count;
						num3 += terrainGeometrySubset.Indices.Count;
					}
					if (num2 > 0 && num3 > 0)
					{
						TerrainChunkGeometry.Buffer buffer = new TerrainChunkGeometry.Buffer();
						buffer.Texture = item.Key;
						buffers.Add(buffer);
						buffer.VertexBuffer = new VertexBuffer(TerrainVertex.VertexDeclaration, num2);
						buffer.IndexBuffer = new IndexBuffer(IndexFormat.ThirtyTwoBits, num3);
						int num6 = 0;
						int num7 = 0;
						for (int j = num; j < i; j++)
						{
							int num8 = j / 16;
							int num9 = j % 16;
							TerrainGeometrySubset terrainGeometrySubset2 = geometry[num9].Subsets[num8];
							if (num9 == 0 || j == num)
							{
								buffer.SubsetIndexBufferStarts[num8] = num7;
							}
							if (terrainGeometrySubset2.Indices.Count > 0)
							{
								TerrainRenderer.m_tmpIndices.Count = terrainGeometrySubset2.Indices.Count;
								TerrainRenderer.ShiftIndices(terrainGeometrySubset2.Indices.Array, TerrainRenderer.m_tmpIndices.Array, num6, terrainGeometrySubset2.Indices.Count);
								buffer.IndexBuffer.SetData<int>(TerrainRenderer.m_tmpIndices.Array, 0, TerrainRenderer.m_tmpIndices.Count, num7);
								num7 += TerrainRenderer.m_tmpIndices.Count;
							}
							if (terrainGeometrySubset2.Vertices.Count > 0)
							{
								buffer.VertexBuffer.SetData<TerrainVertex>(terrainGeometrySubset2.Vertices.Array, 0, terrainGeometrySubset2.Vertices.Count, num6);
								num6 += terrainGeometrySubset2.Vertices.Count;
							}
							if (num9 == 15 || j == i - 1)
							{
								buffer.SubsetIndexBufferEnds[num8] = num7;
							}
						}
					}
				}
			}
		}

		// Token: 0x06001D7C RID: 7548 RVA: 0x0010EFB4 File Offset: 0x0010D1B4
		public void DrawTerrainChunkGeometrySubsets(Shader shader, TerrainChunk chunk, int subsetsMask, bool ApplyTexture = true)
		{
			foreach (TerrainChunkGeometry.Buffer buffer in chunk.Buffers)
			{
				int num = int.MaxValue;
				int num2 = 0;
				for (int i = 0; i < 8; i++)
				{
					if (i < 7 && (subsetsMask & 1 << i) != 0)
					{
						if (buffer.SubsetIndexBufferEnds[i] > 0)
						{
							if (num == 2147483647)
							{
								num = buffer.SubsetIndexBufferStarts[i];
							}
							num2 = buffer.SubsetIndexBufferEnds[i];
						}
					}
					else
					{
						if (num2 > num)
						{
							if (ApplyTexture)
							{
								shader.GetParameter("u_texture", true).SetValue(buffer.Texture);
							}
							Display.DrawIndexed(PrimitiveType.TriangleList, shader, buffer.VertexBuffer, buffer.IndexBuffer, num, num2 - num);
							TerrainRenderer.ChunkTrianglesDrawn += (num2 - num) / 3;
							TerrainRenderer.ChunkDrawCalls++;
						}
						num = int.MaxValue;
					}
				}
			}
		}

		// Token: 0x06001D7D RID: 7549 RVA: 0x0010F0B8 File Offset: 0x0010D2B8
		public void StartChunkFadeIn(Camera camera, TerrainChunk chunk)
		{
			Vector3 viewPosition = camera.ViewPosition;
			Vector2 v = new Vector2((float)chunk.Origin.X, (float)chunk.Origin.Y);
			Vector2 v2 = new Vector2((float)(chunk.Origin.X + 16), (float)chunk.Origin.Y);
			Vector2 v3 = new Vector2((float)chunk.Origin.X, (float)(chunk.Origin.Y + 16));
			Vector2 v4 = new Vector2((float)(chunk.Origin.X + 16), (float)(chunk.Origin.Y + 16));
			float x = Vector2.Distance(viewPosition.XZ, v);
			float x2 = Vector2.Distance(viewPosition.XZ, v2);
			float x3 = Vector2.Distance(viewPosition.XZ, v3);
			float x4 = Vector2.Distance(viewPosition.XZ, v4);
			chunk.HazeEnds[camera.GameWidget.GameWidgetIndex] = MathUtils.Max(MathUtils.Min(x, x2, x3, x4), 0.001f);
		}

		// Token: 0x06001D7E RID: 7550 RVA: 0x0010F1C0 File Offset: 0x0010D3C0
		public void RunChunkFadeIn(Camera camera, TerrainChunk chunk)
		{
			Dictionary<int, float> hazeEnds = chunk.HazeEnds;
			int gameWidgetIndex = camera.GameWidget.GameWidgetIndex;
			hazeEnds[gameWidgetIndex] += 32f * Time.FrameDuration;
			if (chunk.HazeEnds[camera.GameWidget.GameWidgetIndex] >= this.m_subsystemSky.VisibilityRange)
			{
				chunk.HazeEnds[camera.GameWidget.GameWidgetIndex] = float.MaxValue;
			}
		}

		// Token: 0x06001D7F RID: 7551 RVA: 0x0010F238 File Offset: 0x0010D438
		public static void ShiftIndices(int[] source, int[] destination, int shift, int count)
		{
			for (int i = 0; i < count; i++)
			{
				destination[i] = source[i] + shift;
			}
		}

		// Token: 0x040014C9 RID: 5321
		public SubsystemTerrain m_subsystemTerrain;

		// Token: 0x040014CA RID: 5322
		public SubsystemSky m_subsystemSky;

		// Token: 0x040014CB RID: 5323
		public SubsystemAnimatedTextures m_subsystemAnimatedTextures;

		// Token: 0x040014CC RID: 5324
		public static Shader m_opaqueShader;

		// Token: 0x040014CD RID: 5325
		public static Shader m_alphaTestedShader;

		// Token: 0x040014CE RID: 5326
		public static Shader m_transparentShader;

		// Token: 0x040014CF RID: 5327
		public SamplerState m_samplerState = new SamplerState
		{
			AddressModeU = TextureAddressMode.Clamp,
			AddressModeV = TextureAddressMode.Clamp,
			FilterMode = TextureFilterMode.Point,
			MaxLod = 0f
		};

		// Token: 0x040014D0 RID: 5328
		public SamplerState m_samplerStateMips = new SamplerState
		{
			AddressModeU = TextureAddressMode.Clamp,
			AddressModeV = TextureAddressMode.Clamp,
			FilterMode = TextureFilterMode.PointMipLinear,
			MaxLod = 4f
		};

		// Token: 0x040014D1 RID: 5329
		public DynamicArray<TerrainChunk> m_chunksToDraw = new DynamicArray<TerrainChunk>();

		// Token: 0x040014D2 RID: 5330
		public static DynamicArray<int> m_tmpIndices = new DynamicArray<int>();

		// Token: 0x040014D3 RID: 5331
		public static bool DrawChunksMap;

		// Token: 0x040014D4 RID: 5332
		public static int ChunksDrawn;

		// Token: 0x040014D5 RID: 5333
		public static int ChunkDrawCalls;

		// Token: 0x040014D6 RID: 5334
		public static int ChunkTrianglesDrawn;
	}
}
