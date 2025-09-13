using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Engine;
using Engine.Graphics;
using Engine.Media;
using Game.NetWork;
using Game.NetWork.Packages;
using TemplatesDatabase;

namespace Game
{
	// Token: 0x020001FA RID: 506
	public class SubsystemSignBlockBehavior : SubsystemBlockBehavior, IDrawable, IUpdateable
	{
		// Token: 0x170000DF RID: 223
		// (get) Token: 0x06000F52 RID: 3922 RVA: 0x0009933E File Offset: 0x0009753E
		public override int[] HandledBlocks
		{
			get
			{
				return new int[]
				{
					23,
					97,
					98,
					210,
					211
				};
			}
		}

		// Token: 0x170000E0 RID: 224
		// (get) Token: 0x06000F53 RID: 3923 RVA: 0x00099351 File Offset: 0x00097551
		public UpdateOrder UpdateOrder
		{
			get
			{
				return UpdateOrder.Default;
			}
		}

		// Token: 0x170000E1 RID: 225
		// (get) Token: 0x06000F54 RID: 3924 RVA: 0x00099354 File Offset: 0x00097554
		public int[] DrawOrders
		{
			get
			{
				return SubsystemSignBlockBehavior.m_drawOrders;
			}
		}

		// Token: 0x06000F55 RID: 3925 RVA: 0x0009935C File Offset: 0x0009755C
		public SignData GetSignData(Point3 point)
		{
			string[] arr = base.Project.FindSubsystem<SubsystemGameInfo>().WorldSettings.KeywordBlocking.Split(new char[]
			{
				';'
			}, StringSplitOptions.None);
			SubsystemSignBlockBehavior.TextData value;
			if (this.m_textsByPoint.TryGetValue(point, out value))
			{
				for (int i = 0; i < value.Lines.Length; i++)
				{
					foreach (string j in arr)
					{
						if (!string.IsNullOrEmpty(j))
						{
							value.Lines[i] = value.Lines[i].Replace(j, "*");
						}
					}
				}
				return new SignData
				{
					Lines = value.Lines.ToArray<string>(),
					Colors = value.Colors.ToArray<Color>(),
					Url = value.Url
				};
			}
			return null;
		}

		// Token: 0x06000F56 RID: 3926 RVA: 0x0009942C File Offset: 0x0009762C
		public void SetSignData(Point3 point, string[] lines, Color[] colors, string url)
		{
			SubsystemSignBlockBehavior.TextData textData = new SubsystemSignBlockBehavior.TextData();
			textData.Point = point;
			for (int i = 0; i < 4; i++)
			{
				textData.Lines[i] = lines[i];
				textData.Colors[i] = colors[i];
			}
			textData.Url = url;
			this.m_textsByPoint[point] = textData;
			this.m_lastUpdatePositions.Clear();
		}

		// Token: 0x06000F57 RID: 3927 RVA: 0x00099490 File Offset: 0x00097690
		public override void OnNeighborBlockChanged(int x, int y, int z, int neighborX, int neighborY, int neighborZ)
		{
			int cellValueFast = base.SubsystemTerrain.Terrain.GetCellValueFast(x, y, z);
			int num = Terrain.ExtractContents(cellValueFast);
			int data = Terrain.ExtractData(cellValueFast);
			Block block = BlocksManager.Blocks[num];
			if (block is AttachedSignBlock)
			{
				Point3 point = CellFace.FaceToPoint3(AttachedSignBlock.GetFace(data));
				int x2 = x - point.X;
				int y2 = y - point.Y;
				int z2 = z - point.Z;
				int cellValue = base.SubsystemTerrain.Terrain.GetCellValue(x2, y2, z2);
				int cellContents = Terrain.ExtractContents(cellValue);
				if (!BlocksManager.Blocks[cellContents].IsCollidable_(cellValue))
				{
					base.SubsystemTerrain.DestroyCell(0, x, y, z, 0, false, false, null);
					return;
				}
			}
			else if (block is PostedSignBlock)
			{
				int num2 = PostedSignBlock.GetHanging(data) ? base.SubsystemTerrain.Terrain.GetCellValue(x, y + 1, z) : base.SubsystemTerrain.Terrain.GetCellValue(x, y - 1, z);
				if (!BlocksManager.Blocks[Terrain.ExtractContents(num2)].IsCollidable_(num2))
				{
					base.SubsystemTerrain.DestroyCell(0, x, y, z, 0, false, false, null);
				}
			}
		}

		// Token: 0x06000F58 RID: 3928 RVA: 0x000995AC File Offset: 0x000977AC
		public override bool OnInteract(TerrainRaycastResult raycastResult, ComponentMiner componentMiner)
		{
			Point3 point = new Point3(raycastResult.CellFace.X, raycastResult.CellFace.Y, raycastResult.CellFace.Z);
			if (this.m_subsystemGameInfo.WorldSettings.GameMode == GameMode.Adventure)
			{
				SignData signData = this.GetSignData(point);
				if (signData != null && !string.IsNullOrEmpty(signData.Url))
				{
					WebBrowserManager.LaunchBrowser(signData.Url);
				}
			}
			else if (componentMiner.ComponentPlayer != null)
			{
				if (CommonLib.WorkType == WorkType.Client && componentMiner.ComponentPlayer == CommonLib.MainPlayer)
				{
					IPackage package = new BlockEditPackage(new Point3(raycastResult.CellFace.X, raycastResult.CellFace.Y, raycastResult.CellFace.Z), BlockEditPackage.EventType.EditSign);
					CommonLib.Net.QueuePackage(package);
					AudioManager.PlaySound("Audio/UI/ButtonClick", 1f, 0f, 0f);
					return true;
				}
				if (componentMiner.ComponentPlayer.PlayerData.IsMainPlayer)
				{
					DialogsManager.ShowDialog(componentMiner.ComponentPlayer.GuiWidget, new EditSignDialog(this, point));
					AudioManager.PlaySound("Audio/UI/ButtonClick", 1f, 0f, 0f);
				}
			}
			return true;
		}

		// Token: 0x06000F59 RID: 3929 RVA: 0x000996D8 File Offset: 0x000978D8
		public override void OnBlockRemoved(int value, int newValue, int x, int y, int z)
		{
			Point3 key = new Point3(x, y, z);
			this.m_textsByPoint.Remove(key);
			this.m_lastUpdatePositions.Clear();
		}

		// Token: 0x06000F5A RID: 3930 RVA: 0x00099709 File Offset: 0x00097909
		public void Update(float dt)
		{
			this.UpdateRenderTarget();
		}

		// Token: 0x06000F5B RID: 3931 RVA: 0x00099711 File Offset: 0x00097911
		public void Draw(Camera camera, int drawOrder)
		{
			this.DrawSigns(camera);
		}

		// Token: 0x06000F5C RID: 3932 RVA: 0x0009971C File Offset: 0x0009791C
		public override void Load(ValuesDictionary valuesDictionary)
		{
			base.Load(valuesDictionary);
			this.m_subsystemViews = base.Project.FindSubsystem<SubsystemGameWidgets>(true);
			this.m_subsystemTerrain = base.Project.FindSubsystem<SubsystemTerrain>(true);
			this.m_subsystemGameInfo = base.Project.FindSubsystem<SubsystemGameInfo>(true);
			this.CreateRenderTarget();
			foreach (object obj in valuesDictionary.GetValue<ValuesDictionary>("Texts").Values)
			{
				ValuesDictionary value11 = (ValuesDictionary)obj;
				Point3 value12 = value11.GetValue<Point3>("Point");
				string value13 = value11.GetValue<string>("Line1", string.Empty);
				string value14 = value11.GetValue<string>("Line2", string.Empty);
				string value15 = value11.GetValue<string>("Line3", string.Empty);
				string value16 = value11.GetValue<string>("Line4", string.Empty);
				Color value17 = value11.GetValue<Color>("Color1", Color.Black);
				Color value18 = value11.GetValue<Color>("Color2", Color.Black);
				Color value19 = value11.GetValue<Color>("Color3", Color.Black);
				Color value20 = value11.GetValue<Color>("Color4", Color.Black);
				string value21 = value11.GetValue<string>("Url", string.Empty);
				this.SetSignData(value12, new string[]
				{
					value13,
					value14,
					value15,
					value16
				}, new Color[]
				{
					value17,
					value18,
					value19,
					value20
				}, value21);
			}
			Display.DeviceReset += this.Display_DeviceReset;
		}

		// Token: 0x06000F5D RID: 3933 RVA: 0x000998D0 File Offset: 0x00097AD0
		public override void Save(ValuesDictionary valuesDictionary)
		{
			int num = 0;
			ValuesDictionary valuesDictionary2 = new ValuesDictionary();
			valuesDictionary.SetValue<ValuesDictionary>("Texts", valuesDictionary2);
			foreach (SubsystemSignBlockBehavior.TextData value in this.m_textsByPoint.Values)
			{
				ValuesDictionary valuesDictionary3 = new ValuesDictionary();
				valuesDictionary3.SetValue<Point3>("Point", value.Point);
				if (!string.IsNullOrEmpty(value.Lines[0]))
				{
					valuesDictionary3.SetValue<string>("Line1", value.Lines[0]);
				}
				if (!string.IsNullOrEmpty(value.Lines[1]))
				{
					valuesDictionary3.SetValue<string>("Line2", value.Lines[1]);
				}
				if (!string.IsNullOrEmpty(value.Lines[2]))
				{
					valuesDictionary3.SetValue<string>("Line3", value.Lines[2]);
				}
				if (!string.IsNullOrEmpty(value.Lines[3]))
				{
					valuesDictionary3.SetValue<string>("Line4", value.Lines[3]);
				}
				if (value.Colors[0] != Color.Black)
				{
					valuesDictionary3.SetValue<Color>("Color1", value.Colors[0]);
				}
				if (value.Colors[1] != Color.Black)
				{
					valuesDictionary3.SetValue<Color>("Color2", value.Colors[1]);
				}
				if (value.Colors[2] != Color.Black)
				{
					valuesDictionary3.SetValue<Color>("Color3", value.Colors[2]);
				}
				if (value.Colors[3] != Color.Black)
				{
					valuesDictionary3.SetValue<Color>("Color4", value.Colors[3]);
				}
				if (!string.IsNullOrEmpty(value.Url))
				{
					valuesDictionary3.SetValue<string>("Url", value.Url);
				}
				valuesDictionary2.SetValue<ValuesDictionary>(num++.ToString(CultureInfo.InvariantCulture), valuesDictionary3);
			}
		}

		// Token: 0x06000F5E RID: 3934 RVA: 0x00099AE8 File Offset: 0x00097CE8
		public override void Dispose()
		{
			Utilities.Dispose<RenderTarget2D>(ref this.m_renderTarget);
			Display.DeviceReset -= this.Display_DeviceReset;
		}

		// Token: 0x06000F5F RID: 3935 RVA: 0x00099B06 File Offset: 0x00097D06
		public void Display_DeviceReset()
		{
			this.InvalidateRenderTarget();
		}

		// Token: 0x06000F60 RID: 3936 RVA: 0x00099B0E File Offset: 0x00097D0E
		public void CreateRenderTarget()
		{
			this.m_renderTarget = new RenderTarget2D((int)this.m_font.GlyphHeight * 16, (int)this.m_font.GlyphHeight * 4 * 32, 1, ColorFormat.Rgba8888, DepthFormat.None);
		}

		// Token: 0x06000F61 RID: 3937 RVA: 0x00099B40 File Offset: 0x00097D40
		public void InvalidateRenderTarget()
		{
			this.m_lastUpdatePositions.Clear();
			for (int i = 0; i < this.m_textureLocations.Length; i++)
			{
				this.m_textureLocations[i] = null;
			}
			foreach (SubsystemSignBlockBehavior.TextData value in this.m_textsByPoint.Values)
			{
				value.TextureLocation = null;
			}
		}

		// Token: 0x06000F62 RID: 3938 RVA: 0x00099BC4 File Offset: 0x00097DC4
		public void RenderText(FontBatch2D fontBatch, FlatBatch2D flatBatch, SubsystemSignBlockBehavior.TextData textData)
		{
			if (textData.TextureLocation == null)
			{
				return;
			}
			List<string> list = new List<string>();
			List<Color> list2 = new List<Color>();
			for (int i = 0; i < textData.Lines.Length; i++)
			{
				if (!string.IsNullOrEmpty(textData.Lines[i]))
				{
					list.Add(textData.Lines[i].Replace("\\", "").ToUpper());
					list2.Add(textData.Colors[i]);
				}
			}
			if (list.Count > 0)
			{
				float num = (float)list.Max((string l) => l.Length) * this.m_font.GlyphHeight;
				float num2 = (float)list.Count * this.m_font.GlyphHeight;
				float num3 = 4f;
				float num4;
				float num5;
				if (num / num2 < num3)
				{
					num4 = num2 * num3;
					num5 = num2;
				}
				else
				{
					num4 = num;
					num5 = num / num3;
				}
				bool flag = !string.IsNullOrEmpty(textData.Url);
				for (int j = 0; j < list.Count; j++)
				{
					Vector2 position = new Vector2(num4 / 2f, (float)j * this.m_font.GlyphHeight + (float)textData.TextureLocation.Value * (4f * this.m_font.GlyphHeight) + (num5 - num2) / 2f);
					fontBatch.QueueText(list[j], position, 0f, flag ? new Color(0, 0, 64) : list2[j], TextAnchor.HorizontalCenter, new Vector2(1f / this.m_font.Scale), Vector2.Zero, 0f);
				}
				textData.UsedTextureWidth = num4;
				textData.UsedTextureHeight = num5;
			}
		}

		// Token: 0x06000F63 RID: 3939 RVA: 0x00099D8C File Offset: 0x00097F8C
		public void UpdateRenderTarget()
		{
			bool flag = false;
			foreach (GameWidget gameWidget in this.m_subsystemViews.GameWidgets)
			{
				bool flag2 = false;
				foreach (Vector3 lastUpdatePosition in this.m_lastUpdatePositions)
				{
					if (Vector3.DistanceSquared(gameWidget.ActiveCamera.ViewPosition, lastUpdatePosition) < 4f)
					{
						flag2 = true;
						break;
					}
				}
				if (!flag2)
				{
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				return;
			}
			this.m_lastUpdatePositions.Clear();
			this.m_lastUpdatePositions.AddRange(from v in this.m_subsystemViews.GameWidgets
			select v.ActiveCamera.ViewPosition);
			this.m_nearTexts.Clear();
			foreach (SubsystemSignBlockBehavior.TextData value in this.m_textsByPoint.Values)
			{
				Point3 point = value.Point;
				float num = this.m_subsystemViews.CalculateSquaredDistanceFromNearestView(new Vector3(point));
				if (num <= 400f)
				{
					value.Distance = num;
					this.m_nearTexts.Add(value);
				}
			}
			this.m_nearTexts.Sort((SubsystemSignBlockBehavior.TextData d1, SubsystemSignBlockBehavior.TextData d2) => Comparer<float>.Default.Compare(d1.Distance, d2.Distance));
			if (this.m_nearTexts.Count > 32)
			{
				this.m_nearTexts.RemoveRange(32, this.m_nearTexts.Count - 32);
			}
			foreach (SubsystemSignBlockBehavior.TextData nearText in this.m_nearTexts)
			{
				nearText.ToBeRenderedFrame = Time.FrameIndex;
			}
			bool flag3 = false;
			for (int i = 0; i < MathUtils.Min(this.m_nearTexts.Count, 32); i++)
			{
				SubsystemSignBlockBehavior.TextData textData = this.m_nearTexts[i];
				if (textData.TextureLocation == null)
				{
					int num2 = this.m_textureLocations.FirstIndex((SubsystemSignBlockBehavior.TextData d) => d == null);
					if (num2 < 0)
					{
						num2 = this.m_textureLocations.FirstIndex((SubsystemSignBlockBehavior.TextData d) => d.ToBeRenderedFrame != Time.FrameIndex);
					}
					if (num2 >= 0)
					{
						SubsystemSignBlockBehavior.TextData textData2 = this.m_textureLocations[num2];
						if (textData2 != null)
						{
							textData2.TextureLocation = null;
							this.m_textureLocations[num2] = null;
						}
						this.m_textureLocations[num2] = textData;
						textData.TextureLocation = new int?(num2);
						flag3 = true;
					}
				}
			}
			if (!flag3)
			{
				return;
			}
			RenderTarget2D renderTarget = Display.RenderTarget;
			Display.RenderTarget = this.m_renderTarget;
			try
			{
				Display.Clear(new Vector4?(new Vector4(Color.Transparent)), null, null);
				FlatBatch2D flatBatch = this.m_primitivesRenderer2D.FlatBatch(0, DepthStencilState.None, null, BlendState.Opaque);
				FontBatch2D fontBatch = this.m_primitivesRenderer2D.FontBatch(this.m_font, 1, DepthStencilState.None, null, BlendState.Opaque, SamplerState.PointClamp);
				for (int j = 0; j < this.m_textureLocations.Length; j++)
				{
					SubsystemSignBlockBehavior.TextData textData3 = this.m_textureLocations[j];
					if (textData3 != null)
					{
						this.RenderText(fontBatch, flatBatch, textData3);
					}
				}
				this.m_primitivesRenderer2D.Flush(true, int.MaxValue);
			}
			finally
			{
				Display.RenderTarget = renderTarget;
			}
		}

		// Token: 0x06000F64 RID: 3940 RVA: 0x0009A180 File Offset: 0x00098380
		public void DrawSigns(Camera camera)
		{
			if (this.m_nearTexts.Count <= 0)
			{
				return;
			}
			TexturedBatch3D texturedBatch3D = this.m_primitivesRenderer3D.TexturedBatch(this.m_renderTarget, false, 0, DepthStencilState.DepthRead, RasterizerState.CullCounterClockwiseScissor, null, SamplerState.PointClamp);
			foreach (SubsystemSignBlockBehavior.TextData nearText in this.m_nearTexts)
			{
				if (nearText.TextureLocation != null)
				{
					int cellValue = this.m_subsystemTerrain.Terrain.GetCellValue(nearText.Point.X, nearText.Point.Y, nearText.Point.Z);
					int num = Terrain.ExtractContents(cellValue);
					SignBlock signBlock = BlocksManager.Blocks[num] as SignBlock;
					if (signBlock != null)
					{
						int data = Terrain.ExtractData(cellValue);
						BlockMesh signSurfaceBlockMesh = signBlock.GetSignSurfaceBlockMesh(data);
						if (signSurfaceBlockMesh != null)
						{
							TerrainChunk chunkAtCell = this.m_subsystemTerrain.Terrain.GetChunkAtCell(nearText.Point.X, nearText.Point.Z);
							if (chunkAtCell != null && chunkAtCell.State >= TerrainChunkState.InvalidVertices1)
							{
								nearText.Light = Terrain.ExtractLight(cellValue);
							}
							float num2 = LightingManager.LightIntensityByLightValue[nearText.Light];
							Color color = new Color(num2, num2, num2);
							float x = 0f;
							float x2 = nearText.UsedTextureWidth / (this.m_font.GlyphHeight * 16f);
							float x3 = (float)nearText.TextureLocation.Value / 32f;
							float x4 = ((float)nearText.TextureLocation.Value + nearText.UsedTextureHeight / (this.m_font.GlyphHeight * 4f)) / 32f;
							Vector3 signSurfaceNormal = signBlock.GetSignSurfaceNormal(data);
							Vector3 vector = new Vector3((float)nearText.Point.X, (float)nearText.Point.Y, (float)nearText.Point.Z);
							float num3 = Vector3.Dot(camera.ViewPosition - (vector + new Vector3(0.5f)), signSurfaceNormal);
							Vector3 vector2 = MathUtils.Max(0.01f * num3, 0.005f) * signSurfaceNormal;
							for (int i = 0; i < signSurfaceBlockMesh.Indices.Count / 3; i++)
							{
								BlockMeshVertex blockMeshVertex = signSurfaceBlockMesh.Vertices.Array[(int)signSurfaceBlockMesh.Indices.Array[i * 3]];
								BlockMeshVertex blockMeshVertex2 = signSurfaceBlockMesh.Vertices.Array[(int)signSurfaceBlockMesh.Indices.Array[i * 3 + 1]];
								BlockMeshVertex blockMeshVertex3 = signSurfaceBlockMesh.Vertices.Array[(int)signSurfaceBlockMesh.Indices.Array[i * 3 + 2]];
								Vector3 p = blockMeshVertex.Position + vector + vector2;
								Vector3 p2 = blockMeshVertex2.Position + vector + vector2;
								Vector3 p3 = blockMeshVertex3.Position + vector + vector2;
								Vector2 textureCoordinates = blockMeshVertex.TextureCoordinates;
								Vector2 textureCoordinates2 = blockMeshVertex2.TextureCoordinates;
								Vector2 textureCoordinates3 = blockMeshVertex3.TextureCoordinates;
								textureCoordinates.X = MathUtils.Lerp(x, x2, textureCoordinates.X);
								textureCoordinates2.X = MathUtils.Lerp(x, x2, textureCoordinates2.X);
								textureCoordinates3.X = MathUtils.Lerp(x, x2, textureCoordinates3.X);
								textureCoordinates.Y = MathUtils.Lerp(x3, x4, textureCoordinates.Y);
								textureCoordinates2.Y = MathUtils.Lerp(x3, x4, textureCoordinates2.Y);
								textureCoordinates3.Y = MathUtils.Lerp(x3, x4, textureCoordinates3.Y);
								texturedBatch3D.QueueTriangle(p, p2, p3, textureCoordinates, textureCoordinates2, textureCoordinates3, color);
							}
						}
					}
				}
			}
			this.m_primitivesRenderer3D.Flush(camera.ViewProjectionMatrix, true, int.MaxValue);
		}

		// Token: 0x0400090B RID: 2315
		public const float m_maxVisibilityDistanceSqr = 400f;

		// Token: 0x0400090C RID: 2316
		public const float m_minUpdateDistance = 2f;

		// Token: 0x0400090D RID: 2317
		public const int m_textWidth = 128;

		// Token: 0x0400090E RID: 2318
		public const int m_textHeight = 32;

		// Token: 0x0400090F RID: 2319
		public const int m_maxTexts = 32;

		// Token: 0x04000910 RID: 2320
		public SubsystemGameWidgets m_subsystemViews;

		// Token: 0x04000911 RID: 2321
		public SubsystemTerrain m_subsystemTerrain;

		// Token: 0x04000912 RID: 2322
		public SubsystemGameInfo m_subsystemGameInfo;

		// Token: 0x04000913 RID: 2323
		public Dictionary<Point3, SubsystemSignBlockBehavior.TextData> m_textsByPoint = new Dictionary<Point3, SubsystemSignBlockBehavior.TextData>();

		// Token: 0x04000914 RID: 2324
		public List<RenderTarget2D> m_texturesByPoint = new List<RenderTarget2D>();

		// Token: 0x04000915 RID: 2325
		public SubsystemSignBlockBehavior.TextData[] m_textureLocations = new SubsystemSignBlockBehavior.TextData[32];

		// Token: 0x04000916 RID: 2326
		public List<SubsystemSignBlockBehavior.TextData> m_nearTexts = new List<SubsystemSignBlockBehavior.TextData>();

		// Token: 0x04000917 RID: 2327
		public BitmapFont m_font = LabelWidget.BitmapFont;

		// Token: 0x04000918 RID: 2328
		public RenderTarget2D m_renderTarget;

		// Token: 0x04000919 RID: 2329
		public List<Vector3> m_lastUpdatePositions = new List<Vector3>();

		// Token: 0x0400091A RID: 2330
		public PrimitivesRenderer2D m_primitivesRenderer2D = new PrimitivesRenderer2D();

		// Token: 0x0400091B RID: 2331
		public PrimitivesRenderer3D m_primitivesRenderer3D = new PrimitivesRenderer3D();

		// Token: 0x0400091C RID: 2332
		public bool ShowSignsTexture;

		// Token: 0x0400091D RID: 2333
		public bool CopySignsText;

		// Token: 0x0400091E RID: 2334
		public static int[] m_drawOrders = new int[]
		{
			50
		};

		// Token: 0x020005F2 RID: 1522
		public class TextData
		{
			// Token: 0x0400200B RID: 8203
			public Point3 Point;

			// Token: 0x0400200C RID: 8204
			public string[] Lines = new string[]
			{
				string.Empty,
				string.Empty,
				string.Empty,
				string.Empty
			};

			// Token: 0x0400200D RID: 8205
			public Color[] Colors = new Color[]
			{
				Color.Black,
				Color.Black,
				Color.Black,
				Color.Black
			};

			// Token: 0x0400200E RID: 8206
			public string Url = string.Empty;

			// Token: 0x0400200F RID: 8207
			public int? TextureLocation;

			// Token: 0x04002010 RID: 8208
			public float UsedTextureWidth;

			// Token: 0x04002011 RID: 8209
			public float UsedTextureHeight;

			// Token: 0x04002012 RID: 8210
			public float Distance;

			// Token: 0x04002013 RID: 8211
			public int ToBeRenderedFrame;

			// Token: 0x04002014 RID: 8212
			public int Light;
		}
	}
}
