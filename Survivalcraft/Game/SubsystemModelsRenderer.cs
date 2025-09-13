using System;
using System.Collections.Generic;
using Engine;
using Engine.Graphics;
using Engine.Media;
using GameEntitySystem;
using TemplatesDatabase;

namespace Game
{
	// Token: 0x020001E5 RID: 485
	public class SubsystemModelsRenderer : Subsystem, IDrawable
	{
		// Token: 0x170000C1 RID: 193
		// (get) Token: 0x06000E51 RID: 3665 RVA: 0x0008D899 File Offset: 0x0008BA99
		public PrimitivesRenderer3D PrimitivesRenderer
		{
			get
			{
				return this.m_primitivesRenderer;
			}
		}

		// Token: 0x170000C2 RID: 194
		// (get) Token: 0x06000E52 RID: 3666 RVA: 0x0008D8A1 File Offset: 0x0008BAA1
		public int[] DrawOrders
		{
			get
			{
				return this.m_drawOrders;
			}
		}

		// Token: 0x06000E53 RID: 3667 RVA: 0x0008D8AC File Offset: 0x0008BAAC
		public void Draw(Camera camera, int drawOrder)
		{
			if (drawOrder == this.m_drawOrders[0])
			{
				this.ModelsDrawn = 0;
				List<SubsystemModelsRenderer.ModelData>[] modelsToDraw = this.m_modelsToDraw;
				for (int i = 0; i < modelsToDraw.Length; i++)
				{
					modelsToDraw[i].Clear();
				}
				this.m_modelsToPrepare.Clear();
				foreach (SubsystemModelsRenderer.ModelData value in this.m_componentModels.Values)
				{
					if (value.ComponentModel.Model != null)
					{
						value.ComponentModel.CalculateIsVisible(camera);
						if (value.ComponentModel.IsVisibleForCamera)
						{
							this.m_modelsToPrepare.Add(value);
						}
					}
				}
				this.m_modelsToPrepare.Sort();
				foreach (SubsystemModelsRenderer.ModelData item in this.m_modelsToPrepare)
				{
					this.PrepareModel(item, camera);
					this.m_modelsToDraw[(int)item.ComponentModel.RenderingMode].Add(item);
				}
			}
			if (!SubsystemModelsRenderer.DisableDrawingModels)
			{
				this.m_sunLightDirection = 1.25f * Vector3.TransformNormal(this.SunVector(this.m_subsystemSky), camera.ViewMatrix);
				if (drawOrder == this.m_drawOrders[1])
				{
					Display.DepthStencilState = DepthStencilState.Default;
					Display.RasterizerState = RasterizerState.CullCounterClockwiseScissor;
					Display.BlendState = BlendState.Opaque;
					this.DrawModels(camera, this.m_modelsToDraw[0], null);
					Display.RasterizerState = RasterizerState.CullNoneScissor;
					this.DrawModels(camera, this.m_modelsToDraw[1], new float?(0f));
					Display.RasterizerState = RasterizerState.CullCounterClockwiseScissor;
					this.m_primitivesRenderer.Flush(camera.ProjectionMatrix, true, 0);
					return;
				}
				if (drawOrder == this.m_drawOrders[2])
				{
					Display.DepthStencilState = DepthStencilState.Default;
					Display.RasterizerState = RasterizerState.CullNoneScissor;
					Display.BlendState = BlendState.AlphaBlend;
					this.DrawModels(camera, this.m_modelsToDraw[2], null);
					return;
				}
				if (drawOrder == this.m_drawOrders[3])
				{
					Display.DepthStencilState = DepthStencilState.Default;
					Display.RasterizerState = RasterizerState.CullNoneScissor;
					Display.BlendState = BlendState.AlphaBlend;
					this.DrawModels(camera, this.m_modelsToDraw[3], null);
					if (SubsystemModelsRenderer.ShaderOpaque != null && SubsystemModelsRenderer.ShaderAlphaTested != null)
					{
						this.m_primitivesRenderer.Flush(camera.ProjectionMatrix, true, int.MaxValue);
						return;
					}
					this.m_primitivesRenderer.Flush(camera.ProjectionMatrix, true, int.MaxValue);
					return;
				}
			}
			else
			{
				this.m_primitivesRenderer.Clear();
			}
		}

		// Token: 0x06000E54 RID: 3668 RVA: 0x0008DB5C File Offset: 0x0008BD5C
		public override void Load(ValuesDictionary valuesDictionary)
		{
			this.m_subsystemTimeOfDay = base.Project.FindSubsystem<SubsystemTimeOfDay>(true);
			this.m_subsystemTerrain = base.Project.FindSubsystem<SubsystemTerrain>(true);
			this.m_subsystemSky = base.Project.FindSubsystem<SubsystemSky>(true);
			this.m_subsystemShadows = base.Project.FindSubsystem<SubsystemShadows>(true);
			ModsManager.HookAction("GetMaxInstancesCount", delegate(ModLoader modLoader)
			{
				this.MaxInstancesCount = Math.Max(modLoader.GetMaxInstancesCount(), this.MaxInstancesCount);
				return false;
			});
			this.m_shaderOpaque = new ModelShader(ShaderCodeManager.GetFast("Shaders/Model.vsh"), ShaderCodeManager.GetFast("Shaders/Model.psh"), false, this.MaxInstancesCount);
			this.m_shaderAlphaTested = new ModelShader(ShaderCodeManager.GetFast("Shaders/Model.vsh"), ShaderCodeManager.GetFast("Shaders/Model.psh"), true, this.MaxInstancesCount);
		}

		// Token: 0x06000E55 RID: 3669 RVA: 0x0008DC14 File Offset: 0x0008BE14
		public override void OnEntityAdded(Entity entity)
		{
			foreach (ComponentModel item in entity.FindComponents<ComponentModel>())
			{
				SubsystemModelsRenderer.ModelData value = new SubsystemModelsRenderer.ModelData
				{
					ComponentModel = item,
					ComponentBody = item.Entity.FindComponent<ComponentBody>(),
					Light = this.m_subsystemSky.SkyLightIntensity
				};
				this.m_componentModels.Add(item, value);
			}
		}

		// Token: 0x06000E56 RID: 3670 RVA: 0x0008DCA0 File Offset: 0x0008BEA0
		public override void OnEntityRemoved(Entity entity)
		{
			foreach (ComponentModel item in entity.FindComponents<ComponentModel>())
			{
				this.m_componentModels.Remove(item);
			}
		}

		// Token: 0x06000E57 RID: 3671 RVA: 0x0008DCFC File Offset: 0x0008BEFC
		public void PrepareModel(SubsystemModelsRenderer.ModelData modelData, Camera camera)
		{
			if (Time.FrameIndex > modelData.LastAnimateFrame)
			{
				modelData.ComponentModel.Animate();
				modelData.LastAnimateFrame = Time.FrameIndex;
			}
			if (Time.FrameStartTime >= modelData.NextLightTime)
			{
				float? num = this.CalculateModelLight(modelData);
				if (num != null)
				{
					modelData.Light = num.Value;
				}
				modelData.NextLightTime = Time.FrameStartTime + 0.1;
			}
			modelData.ComponentModel.CalculateAbsoluteBonesTransforms(camera);
		}

		// Token: 0x06000E58 RID: 3672 RVA: 0x0008DD78 File Offset: 0x0008BF78
		public void DrawModels(Camera camera, List<SubsystemModelsRenderer.ModelData> modelsData, float? alphaThreshold)
		{
			this.DrawInstancedModels(camera, modelsData, alphaThreshold);
			this.DrawModelsExtras(camera, modelsData);
		}

		// Token: 0x06000E59 RID: 3673 RVA: 0x0008DD8C File Offset: 0x0008BF8C
		public void DrawInstancedModels(Camera camera, List<SubsystemModelsRenderer.ModelData> modelsData, float? alphaThreshold)
		{
			ModelShader modelShader = null;
			if (SubsystemModelsRenderer.ShaderOpaque != null && SubsystemModelsRenderer.ShaderAlphaTested != null)
			{
				modelShader = ((alphaThreshold != null) ? SubsystemModelsRenderer.ShaderAlphaTested : SubsystemModelsRenderer.ShaderOpaque);
			}
			else
			{
				modelShader = ((alphaThreshold != null) ? this.m_shaderAlphaTested : this.m_shaderOpaque);
			}
			modelShader.LightDirection1 = -Vector3.TransformNormal(LightingManager.DirectionToLight1, camera.ViewMatrix);
			modelShader.LightDirection2 = -Vector3.TransformNormal(LightingManager.DirectionToLight2, camera.ViewMatrix);
			modelShader.FogColor = new Vector3(this.m_subsystemSky.ViewFogColor);
			modelShader.FogBottomTopDensity = new Vector3(this.m_subsystemSky.ViewFogBottom - camera.ViewPosition.Y, this.m_subsystemSky.ViewFogTop - camera.ViewPosition.Y, this.m_subsystemSky.ViewFogDensity);
			modelShader.HazeStartDensity = new Vector2(this.m_subsystemSky.ViewHazeStart, this.m_subsystemSky.ViewHazeDensity);
			modelShader.FogYMultiplier = this.m_subsystemSky.VisibilityRangeYMultiplier;
			modelShader.WorldUp = Vector3.TransformNormal(Vector3.UnitY, camera.ViewMatrix);
			modelShader.Transforms.View = Matrix.Identity;
			modelShader.Transforms.Projection = camera.ProjectionMatrix;
			modelShader.SamplerState = SamplerState.PointClamp;
			if (alphaThreshold != null)
			{
				modelShader.AlphaThreshold = alphaThreshold.Value;
			}
			ModsManager.HookAction("ModelShaderParameter", delegate(ModLoader modLoader)
			{
				modLoader.ModelShaderParameter(modelShader, camera, modelsData, alphaThreshold);
				return true;
			});
			ModsManager.HookAction("SetShaderParameter", delegate(ModLoader modLoader)
			{
				modLoader.SetShaderParameter(modelShader, camera);
				return true;
			});
			foreach (SubsystemModelsRenderer.ModelData modelsDatum in modelsData)
			{
				ComponentModel componentModel = modelsDatum.ComponentModel;
				Vector3 v = (componentModel.DiffuseColor != null) ? componentModel.DiffuseColor.Value : Vector3.One;
				float num = (componentModel.Opacity != null) ? componentModel.Opacity.Value : 1f;
				modelShader.InstancesCount = componentModel.AbsoluteBoneTransformsForCamera.Length;
				modelShader.MaterialColor = new Vector4(v * num, num);
				modelShader.EmissionColor = ((componentModel.EmissionColor != null) ? componentModel.EmissionColor.Value : Vector4.Zero);
				modelShader.AmbientLightColor = new Vector3(LightingManager.LightAmbient * modelsDatum.Light);
				modelShader.DiffuseLightColor1 = new Vector3(modelsDatum.Light);
				modelShader.DiffuseLightColor2 = new Vector3(modelsDatum.Light);
				modelShader.Texture = componentModel.TextureOverride;
				Array.Copy(componentModel.AbsoluteBoneTransformsForCamera, modelShader.Transforms.World, componentModel.AbsoluteBoneTransformsForCamera.Length);
				InstancedModelData instancedModelData = InstancedModelsManager.GetInstancedModelData(componentModel.Model, componentModel.MeshDrawOrders);
				Display.DrawIndexed(PrimitiveType.TriangleList, modelShader, instancedModelData.VertexBuffer, instancedModelData.IndexBuffer, 0, instancedModelData.IndexBuffer.IndicesCount);
				this.ModelsDrawn++;
				ModsManager.HookAction("OnModelRendererDrawExtra", delegate(ModLoader modLoader)
				{
					modLoader.OnModelRendererDrawExtra(this, componentModel, camera, alphaThreshold);
					return false;
				});
			}
			foreach (SubsystemModelsRenderer.DrawText obj in this.signDatas)
			{
				if (Vector3.DistanceSquared(obj.Position, camera.ViewPosition) < 100f)
				{
					Vector3 position = Vector3.Transform(obj.Position + 1.02f * Vector3.UnitY * 1f, camera.ViewMatrix);
					if (position.Z < 0f)
					{
						Color color = Color.Lerp(Color.White, Color.Transparent, MathUtils.Saturate((position.Length() - 4f) / 3f));
						if (color.A > 8)
						{
							Vector3 right = Vector3.TransformNormal(0.005f * Vector3.Normalize(Vector3.Cross(camera.ViewDirection, Vector3.UnitY)), camera.ViewMatrix);
							Vector3 down = Vector3.TransformNormal(-0.005f * Vector3.UnitY, camera.ViewMatrix);
							BitmapFont font = LabelWidget.BitmapFont;
							this.PrimitivesRenderer.FontBatch(font, 1, DepthStencilState.DepthRead, RasterizerState.CullNoneScissor, BlendState.AlphaBlend, SamplerState.LinearClamp).QueueText(obj.Text, position, right, down, color, TextAnchor.HorizontalCenter | TextAnchor.Bottom);
						}
					}
				}
			}
		}

		// Token: 0x06000E5A RID: 3674 RVA: 0x0008E398 File Offset: 0x0008C598
		public SubsystemModelsRenderer.DrawText AddDrawText(Vector3 position, string text, Color color, double displaySeconds = 0.0, int MaxHeight = 24)
		{
			SubsystemModelsRenderer.DrawText x = new SubsystemModelsRenderer.DrawText
			{
				Position = position,
				Text = text,
				Color = color,
				MaxHeight = MaxHeight
			};
			this.signDatas.Add(x);
			if (displaySeconds > 0.0)
			{
				Time.QueueTimeDelayedExecution(Time.FrameStartTime + displaySeconds, delegate
				{
					this.signDatas.Remove(x);
				});
			}
			return x;
		}

		// Token: 0x06000E5B RID: 3675 RVA: 0x0008E417 File Offset: 0x0008C617
		public void RemoveDrawText(SubsystemModelsRenderer.DrawText drawText)
		{
			this.signDatas.Remove(drawText);
		}

		// Token: 0x06000E5C RID: 3676 RVA: 0x0008E428 File Offset: 0x0008C628
		public void DrawModelsExtras(Camera camera, List<SubsystemModelsRenderer.ModelData> modelsData)
		{
			foreach (SubsystemModelsRenderer.ModelData modelData in modelsData)
			{
				if (modelData.ComponentBody != null && modelData.ComponentModel.CastsShadow)
				{
					Vector3 shadowPosition = modelData.ComponentBody.Position + new Vector3(0f, 0.1f, 0f);
					BoundingBox boundingBox = modelData.ComponentBody.BoundingBox;
					float shadowDiameter = 2.25f * (boundingBox.Max.X - boundingBox.Min.X);
					this.m_subsystemShadows.QueueShadow(camera, shadowPosition, shadowDiameter, modelData.ComponentModel.Opacity.GetValueOrDefault(1f));
				}
				modelData.ComponentModel.DrawExtras(camera);
			}
		}

		// Token: 0x06000E5D RID: 3677 RVA: 0x0008E514 File Offset: 0x0008C714
		public float? CalculateModelLight(SubsystemModelsRenderer.ModelData modelData)
		{
			Vector3 p;
			if (modelData.ComponentBody != null)
			{
				p = modelData.ComponentBody.Position;
				p.Y += 0.95f * (modelData.ComponentBody.BoundingBox.Max.Y - modelData.ComponentBody.BoundingBox.Min.Y);
			}
			else
			{
				Matrix? boneTransform = modelData.ComponentModel.GetBoneTransform(modelData.ComponentModel.Model.RootBone.Index);
				p = ((boneTransform == null) ? Vector3.Zero : (boneTransform.Value.Translation + new Vector3(0f, 0.9f, 0f)));
			}
			return LightingManager.CalculateSmoothLight(this.m_subsystemTerrain, p);
		}

		// Token: 0x06000E5E RID: 3678 RVA: 0x0008E5E0 File Offset: 0x0008C7E0
		public Vector3 SunVector(SubsystemSky subsystemSky)
		{
			float timeOfDay = subsystemSky.m_subsystemTimeOfDay.TimeOfDay;
			float num = 2f * timeOfDay * 3.1415927f;
			float x = num + 3.1415927f;
			float f = MathUtils.Max(subsystemSky.CalculateDawnGlowIntensity(timeOfDay), subsystemSky.CalculateDuskGlowIntensity(timeOfDay));
			float s = MathUtils.Lerp(90f, 160f, f);
			Vector3 vector = new Vector3
			{
				X = 0f - MathUtils.Sin(x),
				Y = 0f - MathUtils.Cos(x),
				Z = 0f
			};
			Vector3 unitZ = Vector3.UnitZ;
			Vector3 v = Vector3.Cross(unitZ, vector);
			Vector3 v2 = vector * 900f - s * unitZ - num * v;
			return Vector3.Normalize(v2);
		}

		// Token: 0x06000E5F RID: 3679 RVA: 0x0008E6B8 File Offset: 0x0008C8B8
		public void ShadowDraw(SubsystemShadows subsystemShadows, Camera camera, Vector3 shadowPosition, float shadowDiameter, float alpha)
		{
			if (!SettingsManager.ObjectsShadowsEnabled)
			{
				return;
			}
			float num = Vector3.DistanceSquared(camera.ViewPosition, shadowPosition);
			if (num > 1024f)
			{
				return;
			}
			float num2 = MathUtils.Sqrt(num);
			float num3 = MathUtils.Saturate(4f * (1f - num2 / 32f));
			float num4 = shadowDiameter / 2f;
			int num5 = Terrain.ToCell(shadowPosition.X - num4);
			int num6 = Terrain.ToCell(shadowPosition.Z - num4);
			int num7 = Terrain.ToCell(shadowPosition.X + num4);
			int num8 = Terrain.ToCell(shadowPosition.Z + num4);
			for (int i = num5; i <= num7; i++)
			{
				for (int j = num6; j <= num8; j++)
				{
					int num9 = MathUtils.Min(Terrain.ToCell(shadowPosition.Y), 255);
					int num10 = MathUtils.Max(num9 - 2, 0);
					for (int num11 = num9; num11 >= num10; num11--)
					{
						int cellValueFast = subsystemShadows.m_subsystemTerrain.Terrain.GetCellValueFast(i, num11, j);
						int num12 = Terrain.ExtractContents(cellValueFast);
						Block block = BlocksManager.Blocks[num12];
						if (block.ObjectShadowStrength > 0f)
						{
							foreach (BoundingBox boundingBox in block.GetCustomCollisionBoxes(subsystemShadows.m_subsystemTerrain, cellValueFast))
							{
								float num13 = boundingBox.Max.Y + (float)num11;
								if (shadowPosition.Y - num13 > -0.5f)
								{
									float num14 = camera.ViewPosition.Y - num13;
									if (num14 > 0f)
									{
										float num15 = MathUtils.Max(num14 * 0.01f, 0.005f);
										float num16 = MathUtils.Saturate(1f - (shadowPosition.Y - num13) / 2f);
										Vector3 p = new Vector3(boundingBox.Min.X + (float)i, num13 + num15, boundingBox.Min.Z + (float)j);
										Vector3 p2 = new Vector3(boundingBox.Max.X + (float)i, num13 + num15, boundingBox.Min.Z + (float)j);
										Vector3 p3 = new Vector3(boundingBox.Max.X + (float)i, num13 + num15, boundingBox.Max.Z + (float)j);
										Vector3 p4 = new Vector3(boundingBox.Min.X + (float)i, num13 + num15, boundingBox.Max.Z + (float)j);
										subsystemShadows.DrawShadowOverQuad(p, p2, p3, p4, shadowPosition, shadowDiameter, 0.45f * block.ObjectShadowStrength * alpha * num3 * num16);
									}
								}
							}
							break;
						}
						if (num12 == 18)
						{
							break;
						}
					}
				}
			}
		}

		// Token: 0x04000868 RID: 2152
		public SubsystemTerrain m_subsystemTerrain;

		// Token: 0x04000869 RID: 2153
		public SubsystemSky m_subsystemSky;

		// Token: 0x0400086A RID: 2154
		public SubsystemShadows m_subsystemShadows;

		// Token: 0x0400086B RID: 2155
		public SubsystemTimeOfDay m_subsystemTimeOfDay;

		// Token: 0x0400086C RID: 2156
		public PrimitivesRenderer3D m_primitivesRenderer = new PrimitivesRenderer3D();

		// Token: 0x0400086D RID: 2157
		public static ModelShader ShaderOpaque;

		// Token: 0x0400086E RID: 2158
		public static ModelShader ShaderAlphaTested;

		// Token: 0x0400086F RID: 2159
		private ModelShader m_shaderOpaque;

		// Token: 0x04000870 RID: 2160
		private ModelShader m_shaderAlphaTested;

		// Token: 0x04000871 RID: 2161
		private Vector3 m_sunLightDirection;

		// Token: 0x04000872 RID: 2162
		public int MaxInstancesCount;

		// Token: 0x04000873 RID: 2163
		public Dictionary<ComponentModel, SubsystemModelsRenderer.ModelData> m_componentModels = new Dictionary<ComponentModel, SubsystemModelsRenderer.ModelData>();

		// Token: 0x04000874 RID: 2164
		public List<SubsystemModelsRenderer.ModelData> m_modelsToPrepare = new List<SubsystemModelsRenderer.ModelData>();

		// Token: 0x04000875 RID: 2165
		public List<SubsystemModelsRenderer.ModelData>[] m_modelsToDraw = new List<SubsystemModelsRenderer.ModelData>[]
		{
			new List<SubsystemModelsRenderer.ModelData>(),
			new List<SubsystemModelsRenderer.ModelData>(),
			new List<SubsystemModelsRenderer.ModelData>(),
			new List<SubsystemModelsRenderer.ModelData>()
		};

		// Token: 0x04000876 RID: 2166
		public static bool DisableDrawingModels;

		// Token: 0x04000877 RID: 2167
		public int ModelsDrawn;

		// Token: 0x04000878 RID: 2168
		public int[] m_drawOrders = new int[]
		{
			-10000,
			1,
			99,
			201
		};

		// Token: 0x04000879 RID: 2169
		public List<SubsystemModelsRenderer.DrawText> signDatas = new List<SubsystemModelsRenderer.DrawText>();

		// Token: 0x020005DD RID: 1501
		public class ModelData : IComparable<SubsystemModelsRenderer.ModelData>
		{
			// Token: 0x06002DEF RID: 11759 RVA: 0x0016077C File Offset: 0x0015E97C
			public int CompareTo(SubsystemModelsRenderer.ModelData other)
			{
				int num = (this.ComponentModel != null) ? this.ComponentModel.PrepareOrder : 0;
				int num2 = (other.ComponentModel != null) ? other.ComponentModel.PrepareOrder : 0;
				return num - num2;
			}

			// Token: 0x04001FBA RID: 8122
			public ComponentModel ComponentModel;

			// Token: 0x04001FBB RID: 8123
			public ComponentBody ComponentBody;

			// Token: 0x04001FBC RID: 8124
			public float Light;

			// Token: 0x04001FBD RID: 8125
			public double NextLightTime;

			// Token: 0x04001FBE RID: 8126
			public int LastAnimateFrame;
		}

		// Token: 0x020005DE RID: 1502
		public class DrawText
		{
			// Token: 0x04001FBF RID: 8127
			public Vector3 Position;

			// Token: 0x04001FC0 RID: 8128
			public string Text;

			// Token: 0x04001FC1 RID: 8129
			public Color Color;

			// Token: 0x04001FC2 RID: 8130
			public int MaxHeight;
		}
	}
}
