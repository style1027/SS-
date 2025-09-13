using System;
using Engine;
using Engine.Graphics;
using GameEntitySystem;
using TemplatesDatabase;

namespace Game
{
	// Token: 0x0200022C RID: 556
	public class ComponentFirstPersonModel : Component, IDrawable, IUpdateable
	{
		// Token: 0x170001B5 RID: 437
		// (get) Token: 0x06001267 RID: 4711 RVA: 0x000B29D4 File Offset: 0x000B0BD4
		// (set) Token: 0x06001268 RID: 4712 RVA: 0x000B29DC File Offset: 0x000B0BDC
		public Vector3 ItemOffsetOrder { get; set; }

		// Token: 0x170001B6 RID: 438
		// (get) Token: 0x06001269 RID: 4713 RVA: 0x000B29E5 File Offset: 0x000B0BE5
		// (set) Token: 0x0600126A RID: 4714 RVA: 0x000B29ED File Offset: 0x000B0BED
		public Vector3 ItemRotationOrder { get; set; }

		// Token: 0x170001B7 RID: 439
		// (get) Token: 0x0600126B RID: 4715 RVA: 0x000B29F6 File Offset: 0x000B0BF6
		public int[] DrawOrders
		{
			get
			{
				return ComponentFirstPersonModel.m_drawOrders;
			}
		}

		// Token: 0x170001B8 RID: 440
		// (get) Token: 0x0600126C RID: 4716 RVA: 0x000B29FD File Offset: 0x000B0BFD
		public UpdateOrder UpdateOrder
		{
			get
			{
				return UpdateOrder.FirstPersonModels;
			}
		}

		// Token: 0x0600126D RID: 4717 RVA: 0x000B2A04 File Offset: 0x000B0C04
		public void Draw(Camera camera, int drawOrder)
		{
			if (this.m_componentPlayer.ComponentHealth.Health > 0f && camera.GameWidget.IsEntityFirstPersonTarget(base.Entity))
			{
				Viewport viewport = Display.Viewport;
				Viewport viewport2 = viewport;
				viewport2.MaxDepth *= 0.1f;
				Display.Viewport = viewport2;
				try
				{
					Matrix identity = Matrix.Identity;
					if (this.m_swapAnimationTime > 0f)
					{
						float num = MathUtils.Pow(MathUtils.Sin(this.m_swapAnimationTime * 3.1415927f), 3f);
						identity *= Matrix.CreateTranslation(0f, -0.8f * num, 0.2f * num);
					}
					if (this.m_pokeAnimationTime > 0f)
					{
						float num2 = MathUtils.Sin(MathUtils.Sqrt(this.m_pokeAnimationTime) * 3.1415927f);
						if (this.m_value != 0)
						{
							identity *= Matrix.CreateRotationX((0f - MathUtils.DegToRad(90f)) * num2);
							identity *= Matrix.CreateTranslation(-0.5f * num2, 0.1f * num2, 0f * num2);
						}
						else
						{
							identity *= Matrix.CreateRotationX((0f - MathUtils.DegToRad(45f)) * num2);
							identity *= Matrix.CreateTranslation(-0.1f * num2, 0.2f * num2, -0.05f * num2);
						}
					}
					if (this.m_componentRider.Mount != null)
					{
						ComponentCreatureModel componentCreatureModel = this.m_componentRider.Mount.Entity.FindComponent<ComponentCreatureModel>();
						if (componentCreatureModel != null)
						{
							float num3 = componentCreatureModel.MovementAnimationPhase * 3.1415927f * 2f + 0.5f;
							Vector3 position = default(Vector3);
							position.Y = 0.02f * MathUtils.Sin(num3);
							position.Z = 0.02f * MathUtils.Sin(num3);
							identity *= Matrix.CreateRotationX(0.05f * MathUtils.Sin(num3 * 1f)) * Matrix.CreateTranslation(position);
						}
					}
					else
					{
						float num4 = this.m_componentPlayer.ComponentCreatureModel.MovementAnimationPhase * 3.1415927f * 2f;
						Vector3 position2 = default(Vector3);
						position2.X = 0.03f * MathUtils.Sin(num4 * 1f);
						position2.Y = 0.02f * MathUtils.Sin(num4 * 2f);
						position2.Z = 0.02f * MathUtils.Sin(num4 * 1f);
						identity *= Matrix.CreateRotationZ(1f * position2.X) * Matrix.CreateTranslation(position2);
					}
					Vector3 eyePosition = this.m_componentPlayer.ComponentCreatureModel.EyePosition;
					int x = Terrain.ToCell(eyePosition.X);
					int num5 = Terrain.ToCell(eyePosition.Y);
					int z = Terrain.ToCell(eyePosition.Z);
					Matrix i = Matrix.CreateFromQuaternion(this.m_componentPlayer.ComponentCreatureModel.EyeRotation);
					i.Translation = this.m_componentPlayer.ComponentCreatureModel.EyePosition;
					if (this.m_value != 0)
					{
						if (num5 >= 0 && num5 <= 255)
						{
							TerrainChunk chunkAtCell = this.m_subsystemTerrain.Terrain.GetChunkAtCell(x, z);
							if (chunkAtCell != null && chunkAtCell.State >= TerrainChunkState.InvalidVertices1)
							{
								this.m_itemLight = this.m_subsystemTerrain.Terrain.GetCellLightFast(x, num5, z);
							}
						}
						int num6 = Terrain.ExtractContents(this.m_value);
						Block block = BlocksManager.Blocks[num6];
						Vector3 vector = block.GetFirstPersonRotation(this.m_value) * 0.017453292f + this.m_itemRotation;
						Vector3 position3 = block.GetFirstPersonOffset(this.m_value) + this.m_itemOffset;
						position3 += this.m_itemOffset;
						Matrix matrix = Matrix.CreateFromYawPitchRoll(vector.Y, vector.X, vector.Z) * identity * Matrix.CreateTranslation(position3) * Matrix.CreateFromYawPitchRoll(this.m_lagAngles.X, this.m_lagAngles.Y, 0f) * i;
						this.m_drawBlockEnvironmentData.DrawBlockMode = DrawBlockMode.FirstPerson;
						this.m_drawBlockEnvironmentData.SubsystemTerrain = this.m_subsystemTerrain;
						this.m_drawBlockEnvironmentData.InWorldMatrix = matrix;
						this.m_drawBlockEnvironmentData.Light = this.m_itemLight;
						this.m_drawBlockEnvironmentData.Humidity = this.m_subsystemTerrain.Terrain.GetSeasonalHumidity(x, z);
						this.m_drawBlockEnvironmentData.Temperature = this.m_subsystemTerrain.Terrain.GetSeasonalTemperature(x, z) + SubsystemWeather.GetTemperatureAdjustmentAtHeight(num5);
						block.DrawBlock(this.m_primitivesRenderer, this.m_value, Color.White, block.GetFirstPersonScale(this.m_value), ref matrix, this.m_drawBlockEnvironmentData);
						this.m_primitivesRenderer.Flush(camera.ViewProjectionMatrix, true, int.MaxValue);
					}
					else
					{
						if (Time.FrameStartTime >= this.m_nextHandLightTime)
						{
							float? num7 = LightingManager.CalculateSmoothLight(this.m_subsystemTerrain, eyePosition);
							if (num7 != null)
							{
								this.m_nextHandLightTime = Time.FrameStartTime + 0.1;
								this.m_handLight = num7.Value;
							}
						}
						Vector3 position4 = new Vector3(0.25f, -0.3f, -0.05f);
						Matrix matrix2 = Matrix.CreateScale(0.01f) * Matrix.CreateRotationX(0.8f) * Matrix.CreateRotationY(0.4f) * identity * Matrix.CreateTranslation(position4) * Matrix.CreateFromYawPitchRoll(this.m_lagAngles.X, this.m_lagAngles.Y, 0f) * i * camera.ViewMatrix;
						Display.DepthStencilState = DepthStencilState.Default;
						Display.RasterizerState = RasterizerState.CullCounterClockwiseScissor;
						ComponentFirstPersonModel.LitShader.Texture = this.m_componentPlayer.ComponentCreatureModel.TextureOverride;
						ComponentFirstPersonModel.LitShader.SamplerState = SamplerState.PointClamp;
						ComponentFirstPersonModel.LitShader.MaterialColor = Vector4.One;
						ComponentFirstPersonModel.LitShader.AmbientLightColor = new Vector3(this.m_handLight * LightingManager.LightAmbient);
						ComponentFirstPersonModel.LitShader.DiffuseLightColor1 = new Vector3(this.m_handLight);
						ComponentFirstPersonModel.LitShader.DiffuseLightColor2 = new Vector3(this.m_handLight);
						ComponentFirstPersonModel.LitShader.LightDirection1 = Vector3.TransformNormal(LightingManager.DirectionToLight1, camera.ViewMatrix);
						ComponentFirstPersonModel.LitShader.LightDirection2 = Vector3.TransformNormal(LightingManager.DirectionToLight2, camera.ViewMatrix);
						ComponentFirstPersonModel.LitShader.Transforms.World[0] = matrix2;
						ComponentFirstPersonModel.LitShader.Transforms.View = Matrix.Identity;
						ComponentFirstPersonModel.LitShader.Transforms.Projection = camera.ProjectionMatrix;
						foreach (ModelMesh mesh in this.m_handModel.Meshes)
						{
							foreach (ModelMeshPart meshPart in mesh.MeshParts)
							{
								Display.DrawIndexed(PrimitiveType.TriangleList, ComponentFirstPersonModel.LitShader, meshPart.VertexBuffer, meshPart.IndexBuffer, meshPart.StartIndex, meshPart.IndicesCount);
							}
						}
					}
				}
				finally
				{
					Display.Viewport = viewport;
				}
			}
		}

		// Token: 0x0600126E RID: 4718 RVA: 0x000B31B0 File Offset: 0x000B13B0
		public void Update(float dt)
		{
			Vector3 vector = this.m_componentPlayer.ComponentCreatureModel.EyeRotation.ToYawPitchRoll();
			this.m_lagAngles *= MathUtils.Pow(0.2f, dt);
			if (this.m_lastYpr != null)
			{
				Vector3 vector2 = vector - this.m_lastYpr.Value;
				this.m_lagAngles.X = MathUtils.Clamp(this.m_lagAngles.X - 0.08f * MathUtils.NormalizeAngle(vector2.X), -0.1f, 0.1f);
				this.m_lagAngles.Y = MathUtils.Clamp(this.m_lagAngles.Y - 0.08f * MathUtils.NormalizeAngle(vector2.Y), -0.1f, 0.1f);
			}
			this.m_lastYpr = new Vector3?(vector);
			int activeBlockValue = this.m_componentMiner.ActiveBlockValue;
			if (this.m_swapAnimationTime == 0f && activeBlockValue != this.m_value)
			{
				if (BlocksManager.Blocks[Terrain.ExtractContents(activeBlockValue)].IsSwapAnimationNeeded(this.m_value, activeBlockValue))
				{
					this.m_swapAnimationTime = 0.0001f;
				}
				else
				{
					this.m_value = activeBlockValue;
				}
			}
			if (this.m_swapAnimationTime > 0f)
			{
				float swapAnimationTime = this.m_swapAnimationTime;
				this.m_swapAnimationTime += 2f * dt;
				if (swapAnimationTime < 0.5f && this.m_swapAnimationTime >= 0.5f)
				{
					this.m_value = activeBlockValue;
				}
				if (this.m_swapAnimationTime > 1f)
				{
					this.m_swapAnimationTime = 0f;
				}
			}
			this.m_pokeAnimationTime = this.m_componentMiner.PokingPhase;
			this.m_itemOffset = Vector3.Lerp(this.m_itemOffset, this.ItemOffsetOrder, MathUtils.Saturate(10f * dt));
			this.m_itemRotation = Vector3.Lerp(this.m_itemRotation, this.ItemRotationOrder, MathUtils.Saturate(10f * dt));
			this.ItemOffsetOrder = Vector3.Zero;
			this.ItemRotationOrder = Vector3.Zero;
		}

		// Token: 0x0600126F RID: 4719 RVA: 0x000B33AC File Offset: 0x000B15AC
		public override void Load(ValuesDictionary valuesDictionary, IdToEntityMap idToEntityMap)
		{
			this.m_subsystemTerrain = base.Project.FindSubsystem<SubsystemTerrain>(true);
			this.m_componentPlayer = base.Entity.FindComponent<ComponentPlayer>(true);
			this.m_componentRider = base.Entity.FindComponent<ComponentRider>(true);
			this.m_componentMiner = base.Entity.FindComponent<ComponentMiner>(true);
			this.m_handModel = ContentManager.Get<Model>(valuesDictionary.GetValue<string>("HandModelName"), null);
		}

		// Token: 0x04000B6A RID: 2922
		public SubsystemTerrain m_subsystemTerrain;

		// Token: 0x04000B6B RID: 2923
		public ComponentMiner m_componentMiner;

		// Token: 0x04000B6C RID: 2924
		public ComponentPlayer m_componentPlayer;

		// Token: 0x04000B6D RID: 2925
		public ComponentRider m_componentRider;

		// Token: 0x04000B6E RID: 2926
		public int m_value;

		// Token: 0x04000B6F RID: 2927
		public Model m_handModel;

		// Token: 0x04000B70 RID: 2928
		public Vector3? m_lastYpr;

		// Token: 0x04000B71 RID: 2929
		public Vector2 m_lagAngles;

		// Token: 0x04000B72 RID: 2930
		public float m_swapAnimationTime;

		// Token: 0x04000B73 RID: 2931
		public float m_pokeAnimationTime;

		// Token: 0x04000B74 RID: 2932
		public Vector3 m_itemOffset;

		// Token: 0x04000B75 RID: 2933
		public Vector3 m_itemRotation;

		// Token: 0x04000B76 RID: 2934
		public double m_nextHandLightTime;

		// Token: 0x04000B77 RID: 2935
		public float m_handLight;

		// Token: 0x04000B78 RID: 2936
		public int m_itemLight;

		// Token: 0x04000B79 RID: 2937
		public DrawBlockEnvironmentData m_drawBlockEnvironmentData = new DrawBlockEnvironmentData();

		// Token: 0x04000B7A RID: 2938
		public PrimitivesRenderer3D m_primitivesRenderer = new PrimitivesRenderer3D();

		// Token: 0x04000B7B RID: 2939
		public static LitShader LitShader = new LitShader(ShaderCodeManager.GetFast("Shaders/Lit.vsh"), ShaderCodeManager.GetFast("Shaders/Lit.psh"), 2, false, false, true, false, false, 1);

		// Token: 0x04000B7C RID: 2940
		public static int[] m_drawOrders = new int[]
		{
			1
		};
	}
}
