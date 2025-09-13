using System;
using System.Collections.Generic;
using System.Globalization;
using Engine;
using Engine.Graphics;
using Game.NetWork;
using Game.NetWork.Packages;
using GameEntitySystem;
using TemplatesDatabase;

namespace Game
{
	// Token: 0x020001FB RID: 507
	public class SubsystemSky : Subsystem, IDrawable, IUpdateable
	{
		// Token: 0x170000E2 RID: 226
		// (get) Token: 0x06000F67 RID: 3943 RVA: 0x0009A5E7 File Offset: 0x000987E7
		public float ViewFogBottom
		{
			get
			{
				return this.m_viewFogBottom;
			}
		}

		// Token: 0x170000E3 RID: 227
		// (get) Token: 0x06000F68 RID: 3944 RVA: 0x0009A5EF File Offset: 0x000987EF
		public float ViewFogTop
		{
			get
			{
				return this.m_viewFogTop;
			}
		}

		// Token: 0x170000E4 RID: 228
		// (get) Token: 0x06000F69 RID: 3945 RVA: 0x0009A5F7 File Offset: 0x000987F7
		public float ViewHazeStart
		{
			get
			{
				return this.m_viewHazeStart;
			}
		}

		// Token: 0x170000E5 RID: 229
		// (get) Token: 0x06000F6A RID: 3946 RVA: 0x0009A5FF File Offset: 0x000987FF
		public float ViewHazeDensity
		{
			get
			{
				return this.m_viewHazeDensity;
			}
		}

		// Token: 0x170000E6 RID: 230
		// (get) Token: 0x06000F6B RID: 3947 RVA: 0x0009A607 File Offset: 0x00098807
		public float ViewFogDensity
		{
			get
			{
				return this.m_viewFogDensity;
			}
		}

		// Token: 0x170000E7 RID: 231
		// (get) Token: 0x06000F6C RID: 3948 RVA: 0x0009A60F File Offset: 0x0009880F
		// (set) Token: 0x06000F6D RID: 3949 RVA: 0x0009A617 File Offset: 0x00098817
		public float SkyLightIntensity { get; set; }

		// Token: 0x170000E8 RID: 232
		// (get) Token: 0x06000F6E RID: 3950 RVA: 0x0009A620 File Offset: 0x00098820
		// (set) Token: 0x06000F6F RID: 3951 RVA: 0x0009A628 File Offset: 0x00098828
		public int MoonPhase { get; set; }

		// Token: 0x170000E9 RID: 233
		// (get) Token: 0x06000F70 RID: 3952 RVA: 0x0009A631 File Offset: 0x00098831
		// (set) Token: 0x06000F71 RID: 3953 RVA: 0x0009A639 File Offset: 0x00098839
		public int SkyLightValue { get; set; }

		// Token: 0x170000EA RID: 234
		// (get) Token: 0x06000F72 RID: 3954 RVA: 0x0009A642 File Offset: 0x00098842
		// (set) Token: 0x06000F73 RID: 3955 RVA: 0x0009A64A File Offset: 0x0009884A
		public float VisibilityRange { get; set; }

		// Token: 0x170000EB RID: 235
		// (get) Token: 0x06000F74 RID: 3956 RVA: 0x0009A653 File Offset: 0x00098853
		// (set) Token: 0x06000F75 RID: 3957 RVA: 0x0009A65B File Offset: 0x0009885B
		public float VisibilityRangeYMultiplier { get; set; }

		// Token: 0x170000EC RID: 236
		// (get) Token: 0x06000F76 RID: 3958 RVA: 0x0009A664 File Offset: 0x00098864
		// (set) Token: 0x06000F77 RID: 3959 RVA: 0x0009A66C File Offset: 0x0009886C
		public float ViewUnderWaterDepth { get; set; }

		// Token: 0x170000ED RID: 237
		// (get) Token: 0x06000F78 RID: 3960 RVA: 0x0009A675 File Offset: 0x00098875
		// (set) Token: 0x06000F79 RID: 3961 RVA: 0x0009A67D File Offset: 0x0009887D
		public float ViewUnderMagmaDepth { get; set; }

		// Token: 0x170000EE RID: 238
		// (get) Token: 0x06000F7A RID: 3962 RVA: 0x0009A686 File Offset: 0x00098886
		public Color ViewFogColor
		{
			get
			{
				return this.m_viewFogColor;
			}
		}

		// Token: 0x170000EF RID: 239
		// (get) Token: 0x06000F7B RID: 3963 RVA: 0x0009A68E File Offset: 0x0009888E
		public Vector2 ViewFogRange
		{
			get
			{
				return this.m_viewFogRange;
			}
		}

		// Token: 0x170000F0 RID: 240
		// (get) Token: 0x06000F7C RID: 3964 RVA: 0x0009A696 File Offset: 0x00098896
		public UpdateOrder UpdateOrder
		{
			get
			{
				return UpdateOrder.Default;
			}
		}

		// Token: 0x170000F1 RID: 241
		// (get) Token: 0x06000F7D RID: 3965 RVA: 0x0009A699 File Offset: 0x00098899
		public int[] DrawOrders
		{
			get
			{
				return this.m_drawOrders;
			}
		}

		// Token: 0x06000F7E RID: 3966 RVA: 0x0009A6A1 File Offset: 0x000988A1
		public void MakeLightningStrike(Vector3 targetPosition)
		{
			if (CommonLib.WorkType != WorkType.Client)
			{
				this.NetMakeLightingStrike(targetPosition);
				CommonLib.Net.QueuePackage(new SubsystemSkyPackage(targetPosition));
			}
		}

		// Token: 0x06000F7F RID: 3967 RVA: 0x0009A6C4 File Offset: 0x000988C4
		public void NetMakeLightingStrike(Vector3 targetPosition)
		{
			if (this.m_lightningStrikePosition != null || this.m_subsystemTime.GameTime - this.m_lastLightningStrikeTime <= 1.0)
			{
				return;
			}
			this.m_lastLightningStrikeTime = this.m_subsystemTime.GameTime;
			this.m_lightningStrikePosition = new Vector3?(targetPosition);
			this.m_lightningStrikeBrightness = 1f;
			float num = float.MaxValue;
			foreach (Vector3 listenerPosition in this.m_subsystemAudio.ListenerPositions)
			{
				float num2 = Vector2.Distance(new Vector2(listenerPosition.X, listenerPosition.Z), new Vector2(targetPosition.X, targetPosition.Z));
				if (num2 < num)
				{
					num = num2;
				}
			}
			float delay = this.m_subsystemAudio.CalculateDelay(num);
			if (num < 40f)
			{
				this.m_subsystemAudio.PlayRandomSound("Audio/ThunderNear", 1f, this.m_random.Float(-0.2f, 0.2f), 0f, delay);
			}
			else if (num < 200f)
			{
				this.m_subsystemAudio.PlayRandomSound("Audio/ThunderFar", 0.8f, this.m_random.Float(-0.2f, 0.2f), 0f, delay);
			}
			if (this.m_subsystemGameInfo.WorldSettings.EnvironmentBehaviorMode != EnvironmentBehaviorMode.Living)
			{
				return;
			}
			DynamicArray<ComponentBody> dynamicArray = new DynamicArray<ComponentBody>();
			this.m_subsystemBodies.FindBodiesAroundPoint(new Vector2(targetPosition.X, targetPosition.Z), 4f, dynamicArray);
			for (int i = 0; i < dynamicArray.Count; i++)
			{
				ComponentBody componentBody = dynamicArray.Array[i];
				if (componentBody.Position.Y > targetPosition.Y - 1.5f && Vector2.Distance(new Vector2(componentBody.Position.X, componentBody.Position.Z), new Vector2(targetPosition.X, targetPosition.Z)) < 4f)
				{
					ComponentOnFire componentOnFire = componentBody.Entity.FindComponent<ComponentOnFire>();
					if (componentOnFire != null)
					{
						componentOnFire.SetOnFire(null, this.m_random.Float(12f, 15f));
					}
				}
				ComponentCreature componentCreature = componentBody.Entity.FindComponent<ComponentCreature>();
				if (componentCreature != null && componentCreature.PlayerStats != null)
				{
					componentCreature.PlayerStats.StruckByLightning += 1L;
				}
			}
			int x = Terrain.ToCell(targetPosition.X);
			int num3 = Terrain.ToCell(targetPosition.Y);
			int z = Terrain.ToCell(targetPosition.Z);
			float pressure = (float)((this.m_random.Float(0f, 1f) < 0.2f) ? 39 : 19);
			base.Project.FindSubsystem<SubsystemExplosions>(true).AddExplosion(x, num3 + 1, z, pressure, false, true, null);
		}

		// Token: 0x06000F80 RID: 3968 RVA: 0x0009A9A0 File Offset: 0x00098BA0
		public float FogIntegral(float y)
		{
			return MathUtils.SmoothStep(this.ViewFogBottom, this.ViewFogTop, y) * (this.ViewFogTop - this.ViewFogBottom) + this.ViewFogBottom;
		}

		// Token: 0x06000F81 RID: 3969 RVA: 0x0009A9CC File Offset: 0x00098BCC
		public float CalculateFog(Vector3 viewPosition, Vector3 position)
		{
			Vector3 vector = viewPosition - position;
			vector.Y *= this.VisibilityRangeYMultiplier;
			float num = vector.Length();
			float num2 = (this.FogIntegral(viewPosition.Y) - this.FogIntegral(position.Y)) / (viewPosition.Y - position.Y);
			float num3 = MathUtils.Saturate(this.ViewHazeDensity * (num - this.ViewHazeStart));
			float num4 = num2 * this.ViewFogDensity * num;
			return MathUtils.Saturate(num3 + num4);
		}

		// Token: 0x06000F82 RID: 3970 RVA: 0x0009AA4C File Offset: 0x00098C4C
		public float CalculateFogNoHaze(Vector3 viewPosition, Vector3 position)
		{
			Vector3 vector = viewPosition - position;
			vector.Y *= this.VisibilityRangeYMultiplier;
			float num = vector.Length();
			return MathUtils.Saturate((this.FogIntegral(viewPosition.Y) - this.FogIntegral(position.Y)) / (viewPosition.Y - position.Y) * this.ViewFogDensity * num);
		}

		// Token: 0x06000F83 RID: 3971 RVA: 0x0009AAAF File Offset: 0x00098CAF
		public float CalculateHazeFactor()
		{
			return MathUtils.Saturate(this.m_subsystemWeather.PrecipitationIntensity + 30f * this.m_viewFogDensity);
		}

		// Token: 0x06000F84 RID: 3972 RVA: 0x0009AACE File Offset: 0x00098CCE
		public float CalculateSkyFog(Vector3 viewPosition)
		{
			return this.CalculateFogNoHaze(viewPosition, viewPosition + new Vector3(1000f, 150f, 0f));
		}

		// Token: 0x06000F85 RID: 3973 RVA: 0x0009AAF1 File Offset: 0x00098CF1
		public void Update(float dt)
		{
			this.MoonPhase = ((int)MathUtils.Floor(this.m_subsystemTimeOfDay.Day - 0.5 + 5.0) % 8 + 8) % 8;
			this.UpdateLightAndViewParameters();
		}

		// Token: 0x06000F86 RID: 3974 RVA: 0x0009AB2C File Offset: 0x00098D2C
		public void UpdateBrightness(float blockLight = 5f)
		{
			float x = MathUtils.Lerp(0f, 0.1f, blockLight);
			for (int i = 0; i < 16; i++)
			{
				LightingManager.LightIntensityByLightValue[i] = MathUtils.Saturate(MathUtils.Lerp(x, 1f, MathUtils.Pow((float)i / 15f, 1.25f)));
			}
			for (int j = 0; j < 6; j++)
			{
				float num = LightingManager.CalculateLighting(CellFace.FaceToVector3(j));
				for (int k = 0; k < 16; k++)
				{
					LightingManager.LightIntensityByLightValueAndFace[k + j * 16] = LightingManager.LightIntensityByLightValue[k] * num;
				}
			}
		}

		// Token: 0x06000F87 RID: 3975 RVA: 0x0009ABC0 File Offset: 0x00098DC0
		public void Draw(Camera camera, int drawOrder)
		{
			if (drawOrder == this.m_drawOrders[0])
			{
				this.ViewUnderWaterDepth = 0f;
				this.ViewUnderMagmaDepth = 0f;
				Vector3 viewPosition = camera.ViewPosition;
				int x = Terrain.ToCell(viewPosition.X);
				int y = Terrain.ToCell(viewPosition.Y);
				int z = Terrain.ToCell(viewPosition.Z);
				FluidBlock surfaceFluidBlock;
				float? surfaceHeight = this.m_subsystemFluidBlockBehavior.GetSurfaceHeight(x, y, z, out surfaceFluidBlock);
				if (surfaceHeight != null)
				{
					if (surfaceFluidBlock is WaterBlock)
					{
						this.ViewUnderWaterDepth = surfaceHeight.Value + 0.1f - viewPosition.Y;
					}
					else if (surfaceFluidBlock is MagmaBlock)
					{
						this.ViewUnderMagmaDepth = surfaceHeight.Value + 1f - viewPosition.Y;
					}
				}
				if (this.ViewUnderWaterDepth > 0f)
				{
					int seasonalHumidity = this.m_subsystemTerrain.Terrain.GetSeasonalHumidity(x, z);
					int temperature = this.m_subsystemTerrain.Terrain.GetSeasonalTemperature(x, z) + SubsystemWeather.GetTemperatureAdjustmentAtHeight(y);
					Color c = BlockColorsMap.WaterColorsMap.Lookup(temperature, seasonalHumidity);
					float num = MathUtils.Lerp(1f, 0.5f, (float)seasonalHumidity / 15f);
					float num2 = MathUtils.Lerp(1f, 0.2f, MathUtils.Saturate(0.075f * (this.ViewUnderWaterDepth - 2f)));
					float num3 = MathUtils.Lerp(0.33f, 1f, this.SkyLightIntensity);
					this.m_viewHazeStart = 10f;
					this.m_viewHazeDensity = MathUtils.Lerp(0.25f, 0.1f, num * num2 * num3);
					this.m_viewFogDensity = 0f;
					this.m_viewFogBottom = 0f;
					this.m_viewFogTop = 1f;
					this.m_viewFogColor = Color.MultiplyColorOnly(c, 0.66f * num2 * num3);
					this.VisibilityRangeYMultiplier = 1f;
					this.m_viewIsSkyVisible = false;
				}
				else if (this.ViewUnderMagmaDepth > 0f)
				{
					this.m_viewHazeStart = 0f;
					this.m_viewHazeDensity = 10f;
					this.m_viewFogDensity = 0f;
					this.m_viewFogBottom = 0f;
					this.m_viewFogTop = 1f;
					this.m_viewFogColor = new Color(255, 80, 0);
					this.VisibilityRangeYMultiplier = 1f;
					this.m_viewIsSkyVisible = false;
				}
				else
				{
					this.m_fogSeedRandom.Seed(this.m_subsystemWeather.FogSeed);
					float num4 = this.m_fogSeedRandom.Bool(0.66f) ? this.m_fogSeedRandom.Float(62f, 82f) : this.m_fogSeedRandom.Float(62f, 180f);
					float x2 = MathUtils.Clamp(num4 + this.m_fogSeedRandom.Float(-20f, 20f), 62f, 180f);
					float num5 = this.m_fogSeedRandom.Bool(0.66f) ? this.m_fogSeedRandom.Float(12f, 22f) : this.m_fogSeedRandom.Float(12f, 80f);
					this.m_viewFogBottom = MathUtils.Lerp(num4, x2, this.m_subsystemWeather.FogProgress);
					this.m_viewFogTop = this.m_viewFogBottom + num5;
					this.m_viewFogDensity = MathUtils.Pow(this.m_subsystemWeather.FogIntensity, 2f) * this.m_fogSeedRandom.Float(0.04f, 0.1f);
					float num6 = 256f;
					float num7 = 128f;
					int seasonalTemperature = this.m_subsystemTerrain.Terrain.GetSeasonalTemperature(Terrain.ToCell(viewPosition.X), Terrain.ToCell(viewPosition.Z));
					float f = this.CalculateHazeFactor();
					float num8 = MathUtils.Lerp(0.5f, 0f, f);
					float num9 = MathUtils.Lerp(1f, 0.8f, f);
					this.m_viewHazeStart = this.VisibilityRange * num8;
					this.m_viewHazeDensity = 1f / ((num9 - num8) * this.VisibilityRange);
					Color color = this.CalculateSkyColor(new Vector3(1f, 0f, 0f), this.m_subsystemTimeOfDay.TimeOfDay, this.m_subsystemWeather.PrecipitationIntensity, seasonalTemperature);
					Color color2 = this.CalculateSkyColor(new Vector3(0f, 0f, 1f), this.m_subsystemTimeOfDay.TimeOfDay, this.m_subsystemWeather.PrecipitationIntensity, seasonalTemperature);
					Color color3 = this.CalculateSkyColor(new Vector3(-1f, 0f, 0f), this.m_subsystemTimeOfDay.TimeOfDay, this.m_subsystemWeather.PrecipitationIntensity, seasonalTemperature);
					Color color4 = this.CalculateSkyColor(new Vector3(0f, 0f, -1f), this.m_subsystemTimeOfDay.TimeOfDay, this.m_subsystemWeather.PrecipitationIntensity, seasonalTemperature);
					Color c2 = 0.25f * color + 0.25f * color2 + 0.25f * color3 + 0.25f * color4;
					Color c3 = this.CalculateSkyColor(new Vector3(camera.ViewDirection.X, 0f, camera.ViewDirection.Z), this.m_subsystemTimeOfDay.TimeOfDay, this.m_subsystemWeather.PrecipitationIntensity, seasonalTemperature);
					this.m_viewFogColor = Color.Lerp(c3, c2, this.CalculateSkyFog(camera.ViewPosition));
					this.VisibilityRangeYMultiplier = MathUtils.Lerp(this.VisibilityRange / num6, this.VisibilityRange / num7, MathUtils.Pow(this.m_subsystemWeather.PrecipitationIntensity, 4f));
					this.m_viewIsSkyVisible = true;
				}
				if (!this.FogEnabled)
				{
					this.m_viewFogRange = new Vector2(100000f, 100000f);
					this.m_viewHazeDensity = 0f;
					this.m_viewFogDensity = 0f;
				}
				if (!this.DrawSkyEnabled || !this.m_viewIsSkyVisible || SettingsManager.SkyRenderingMode == SkyRenderingMode.Disabled)
				{
					FlatBatch2D flatBatch2D = this.m_primitivesRenderer2d.FlatBatch(-1, DepthStencilState.None, RasterizerState.CullNoneScissor, BlendState.Opaque);
					int count = flatBatch2D.TriangleVertices.Count;
					ModsManager.HookAction("ViewFogColor", delegate(ModLoader modLoader)
					{
						modLoader.ViewFogColor(this.ViewUnderWaterDepth, this.ViewUnderMagmaDepth, ref this.m_viewFogColor);
						return false;
					});
					flatBatch2D.QueueQuad(Vector2.Zero, camera.ViewportSize, 0f, this.m_viewFogColor);
					flatBatch2D.TransformTriangles(camera.ViewportMatrix, count, -1);
					this.m_primitivesRenderer2d.Flush(true, int.MaxValue);
					return;
				}
			}
			else if (drawOrder == this.m_drawOrders[1])
			{
				if (this.DrawSkyEnabled && this.m_viewIsSkyVisible && SettingsManager.SkyRenderingMode != SkyRenderingMode.Disabled)
				{
					this.DrawSkydome(camera);
					if (SubsystemSky.DrawGalaxyEnabled)
					{
						this.DrawStars(camera);
						this.DrawSunAndMoon(camera);
					}
					this.DrawClouds(camera);
					ModsManager.HookAction("SkyDrawExtra", delegate(ModLoader loader)
					{
						loader.SkyDrawExtra(this, camera);
						return false;
					});
					if (SubsystemSky.Shader != null && SubsystemSky.ShaderAlphaTest != null)
					{
						if (this.m_primitiveRender.Shader == null && this.m_primitiveRender.ShaderAlphaTest == null)
						{
							this.m_primitiveRender.Shader = SubsystemSky.Shader;
							this.m_primitiveRender.ShaderAlphaTest = SubsystemSky.ShaderAlphaTest;
							this.m_primitiveRender.Camera = camera;
						}
						this.m_primitiveRender.Flush(this.m_primitivesRenderer3d, camera.ViewProjectionMatrix, true, int.MaxValue);
						return;
					}
					this.m_primitivesRenderer3d.Flush(camera.ViewProjectionMatrix, true, int.MaxValue);
					return;
				}
			}
			else
			{
				this.DrawLightning(camera);
				this.m_primitivesRenderer3d.Flush(camera.ViewProjectionMatrix, true, int.MaxValue);
			}
		}

		// Token: 0x06000F88 RID: 3976 RVA: 0x0009B398 File Offset: 0x00099598
		public override void Load(ValuesDictionary valuesDictionary)
		{
			this.m_subsystemSeasons = base.Project.FindSubsystem<SubsystemSeasons>(true);
			this.m_subsystemTimeOfDay = base.Project.FindSubsystem<SubsystemTimeOfDay>(true);
			this.m_subsystemTime = base.Project.FindSubsystem<SubsystemTime>(true);
			this.m_subsystemGameInfo = base.Project.FindSubsystem<SubsystemGameInfo>(true);
			this.m_subsystemTerrain = base.Project.FindSubsystem<SubsystemTerrain>(true);
			this.m_subsystemWeather = base.Project.FindSubsystem<SubsystemWeather>(true);
			this.m_subsystemAudio = base.Project.FindSubsystem<SubsystemAudio>(true);
			this.m_subsystemBodies = base.Project.FindSubsystem<SubsystemBodies>(true);
			this.m_subsystemFluidBlockBehavior = base.Project.FindSubsystem<SubsystemFluidBlockBehavior>(true);
			this.m_sunTexture = ContentManager.Get<Texture2D>("Textures/Sun", null);
			this.m_glowTexture = ContentManager.Get<Texture2D>("Textures/SkyGlow", null);
			this.m_cloudsTexture = ContentManager.Get<Texture2D>("Textures/Clouds", null);
			this.m_primitiveRender = new SkyPrimitiveRender();
			for (int i = 0; i < 8; i++)
			{
				this.m_moonTextures[i] = ContentManager.Get<Texture2D>("Textures/Moon" + (i + 1).ToString(CultureInfo.InvariantCulture), null);
			}
			this.UpdateMoonPhase();
			this.UpdateLightAndViewParameters();
			Display.DeviceReset += this.Display_DeviceReset;
		}

		// Token: 0x06000F89 RID: 3977 RVA: 0x0009B4D6 File Offset: 0x000996D6
		public void UpdateMoonPhase()
		{
			this.MoonPhase = ((int)MathUtils.Floor(this.m_subsystemTimeOfDay.Day - 0.5 + 5.0) % 8 + 8) % 8;
		}

		// Token: 0x06000F8A RID: 3978 RVA: 0x0009B50C File Offset: 0x0009970C
		public override void Dispose()
		{
			Display.DeviceReset -= this.Display_DeviceReset;
			Utilities.Dispose<VertexBuffer>(ref this.m_starsVertexBuffer);
			Utilities.Dispose<IndexBuffer>(ref this.m_starsIndexBuffer);
			foreach (SubsystemSky.SkyDome value in this.m_skyDomes.Values)
			{
				value.Dispose();
			}
			this.m_skyDomes.Clear();
		}

		// Token: 0x06000F8B RID: 3979 RVA: 0x0009B598 File Offset: 0x00099798
		public void Display_DeviceReset()
		{
			Utilities.Dispose<VertexBuffer>(ref this.m_starsVertexBuffer);
			Utilities.Dispose<IndexBuffer>(ref this.m_starsIndexBuffer);
			foreach (SubsystemSky.SkyDome value in this.m_skyDomes.Values)
			{
				value.Dispose();
			}
			this.m_skyDomes.Clear();
		}

		// Token: 0x06000F8C RID: 3980 RVA: 0x0009B610 File Offset: 0x00099810
		public void DrawSkydome(Camera camera)
		{
			SubsystemSky.SkyDome value;
			if (!this.m_skyDomes.TryGetValue(camera.GameWidget, out value))
			{
				value = new SubsystemSky.SkyDome();
				this.m_skyDomes.Add(camera.GameWidget, value);
			}
			if (value.VertexBuffer == null || value.IndexBuffer == null)
			{
				Utilities.Dispose<VertexBuffer>(ref value.VertexBuffer);
				Utilities.Dispose<IndexBuffer>(ref value.IndexBuffer);
				value.VertexBuffer = new VertexBuffer(this.m_skyVertexDeclaration, value.Vertices.Length);
				value.IndexBuffer = new IndexBuffer(IndexFormat.SixteenBits, value.Indices.Length);
				this.FillSkyIndexBuffer(value);
				value.LastUpdateTimeOfDay = null;
			}
			int x = Terrain.ToCell(camera.ViewPosition.X);
			int z = Terrain.ToCell(camera.ViewPosition.Z);
			float PrecipitationIntensity = this.m_subsystemWeather.PrecipitationIntensity;
			float timeOfDay = this.m_subsystemTimeOfDay.TimeOfDay;
			int seasonalTemperature = this.m_subsystemTerrain.Terrain.GetSeasonalTemperature(x, z);
			bool flag = true;
			if (value.LastUpdateTimeOfDay != null && MathUtils.Abs(timeOfDay - value.LastUpdateTimeOfDay.Value) <= 0.0005f && value.LastUpdatePrecipitationIntensity != null && MathUtils.Abs(PrecipitationIntensity - value.LastUpdatePrecipitationIntensity.Value) <= 0.02f && ((PrecipitationIntensity != 0f && PrecipitationIntensity != 1f) || value.LastUpdatePrecipitationIntensity.Value == PrecipitationIntensity) && this.m_lightningStrikeBrightness == value.LastUpdateLightningStrikeBrightness && value.LastUpdateTemperature != null && !(seasonalTemperature != value.LastUpdateTemperature) && value.LastUpdateTemperature != null && MathUtils.Abs(this.m_viewFogDensity - value.LastUpdateFogDensity.Value) <= 0.002f)
			{
				flag = false;
			}
			if (flag)
			{
				value.LastUpdateTimeOfDay = new float?(timeOfDay);
				value.LastUpdatePrecipitationIntensity = new float?(PrecipitationIntensity);
				value.LastUpdateLightningStrikeBrightness = this.m_lightningStrikeBrightness;
				value.LastUpdateTemperature = new int?(seasonalTemperature);
				value.LastUpdateFogDensity = new float?(this.m_viewFogDensity);
				this.FillSkyVertexBuffer(value, timeOfDay, PrecipitationIntensity, seasonalTemperature);
			}
			Display.DepthStencilState = DepthStencilState.DepthRead;
			Display.RasterizerState = RasterizerState.CullNoneScissor;
			float num = this.CalculateSkyFog(camera.ViewPosition);
			Display.BlendState = BlendState.Opaque;
			SubsystemSky.m_shaderFlat.Transforms.World[0] = Matrix.CreateTranslation(camera.ViewPosition) * camera.ViewProjectionMatrix;
			SubsystemSky.m_shaderFlat.Color = new Vector4(1f - num);
			SubsystemSky.m_shaderFlat.AdditiveColor = num * new Vector4(this.ViewFogColor);
			Display.DrawIndexed(PrimitiveType.TriangleList, SubsystemSky.m_shaderFlat, value.VertexBuffer, value.IndexBuffer, 0, value.IndexBuffer.IndicesCount);
		}

		// Token: 0x06000F8D RID: 3981 RVA: 0x0009B8E0 File Offset: 0x00099AE0
		public void DrawStars(Camera camera)
		{
			float PrecipitationIntensity = this.m_subsystemWeather.PrecipitationIntensity;
			float timeOfDay = this.m_subsystemTimeOfDay.TimeOfDay;
			if (this.m_starsVertexBuffer == null || this.m_starsIndexBuffer == null)
			{
				Utilities.Dispose<VertexBuffer>(ref this.m_starsVertexBuffer);
				Utilities.Dispose<IndexBuffer>(ref this.m_starsIndexBuffer);
				this.m_starsVertexBuffer = new VertexBuffer(this.m_starsVertexDeclaration, 1000);
				this.m_starsIndexBuffer = new IndexBuffer(IndexFormat.SixteenBits, 1500);
				this.FillStarsBuffers();
			}
			Display.DepthStencilState = DepthStencilState.DepthRead;
			Display.RasterizerState = RasterizerState.CullNoneScissor;
			float num = MathUtils.Sqr((1f - this.CalculateLightIntensity(timeOfDay)) * (1f - PrecipitationIntensity));
			num *= 1f - this.CalculateSkyFog(camera.ViewPosition);
			if (num > 0.01f)
			{
				Display.BlendState = BlendState.Additive;
				SubsystemSky.m_shaderTextured.Transforms.World[0] = Matrix.CreateRotationZ(-2f * timeOfDay * 3.1415927f) * Matrix.CreateRotationX(this.CalculateSeasonAngle()) * Matrix.CreateTranslation(camera.ViewPosition) * camera.ViewProjectionMatrix;
				SubsystemSky.m_shaderTextured.Color = new Vector4(1f, 1f, 1f, num);
				SubsystemSky.m_shaderTextured.Texture = ContentManager.Get<Texture2D>("Textures/Star", null);
				SubsystemSky.m_shaderTextured.SamplerState = SamplerState.LinearClamp;
				Display.DrawIndexed(PrimitiveType.TriangleList, SubsystemSky.m_shaderTextured, this.m_starsVertexBuffer, this.m_starsIndexBuffer, 0, this.m_starsIndexBuffer.IndicesCount);
			}
		}

		// Token: 0x06000F8E RID: 3982 RVA: 0x0009BA6C File Offset: 0x00099C6C
		public void DrawSunAndMoon(Camera camera)
		{
			float PrecipitationIntensity = this.m_subsystemWeather.PrecipitationIntensity;
			float timeOfDay = this.m_subsystemTimeOfDay.TimeOfDay;
			float f = MathUtils.Max(this.CalculateDawnGlowIntensity(timeOfDay), this.CalculateDuskGlowIntensity(timeOfDay));
			float num = 6.2831855f * (timeOfDay - this.m_subsystemTimeOfDay.Midday);
			float angle = num + 3.1415927f;
			float num2 = MathUtils.Lerp(90f, 160f, f);
			float num3 = MathUtils.Lerp(60f, 80f, f);
			Color color = Color.Lerp(new Color(255, 255, 255), new Color(255, 255, 160), f);
			Color white = Color.White;
			white *= 1f - this.SkyLightIntensity;
			color *= MathUtils.Lerp(1f, 0f, PrecipitationIntensity);
			white *= MathUtils.Lerp(1f, 0f, PrecipitationIntensity);
			Color color2 = color * 0.6f * MathUtils.Lerp(1f, 0f, PrecipitationIntensity);
			Color color3 = color * 0.2f * MathUtils.Lerp(1f, 0f, PrecipitationIntensity);
			TexturedBatch3D batch = this.m_primitivesRenderer3d.TexturedBatch(this.m_glowTexture, false, 0, DepthStencilState.DepthRead, null, BlendState.Additive, null);
			TexturedBatch3D batch2 = this.m_primitivesRenderer3d.TexturedBatch(this.m_sunTexture, false, 1, DepthStencilState.DepthRead, null, BlendState.AlphaBlend, null);
			TexturedBatch3D batch3 = this.m_primitivesRenderer3d.TexturedBatch(this.m_moonTextures[this.MoonPhase], false, 1, DepthStencilState.DepthRead, null, BlendState.AlphaBlend, null);
			this.QueueCelestialBody(batch, camera.ViewPosition, color2, 900f, 3.5f * num2, num);
			this.QueueCelestialBody(batch, camera.ViewPosition, color3, 900f, 3.5f * num3, angle);
			this.QueueCelestialBody(batch2, camera.ViewPosition, color, 900f, num2, num);
			this.QueueCelestialBody(batch3, camera.ViewPosition, white, 900f, num3, angle);
		}

		// Token: 0x06000F8F RID: 3983 RVA: 0x0009BC84 File Offset: 0x00099E84
		public void DrawLightning(Camera camera)
		{
			if (this.m_lightningStrikePosition == null)
			{
				return;
			}
			FlatBatch3D flatBatch3D = this.m_primitivesRenderer3d.FlatBatch(0, DepthStencilState.DepthRead, null, BlendState.Additive);
			Color color0 = (1f - this.CalculateSkyFog(camera.ViewPosition)) * Color.White;
			Vector3 value = this.m_lightningStrikePosition.Value;
			Vector3 unitY = Vector3.UnitY;
			Vector3 v = Vector3.Normalize(Vector3.Cross(camera.ViewDirection, unitY));
			Viewport viewport = Display.Viewport;
			float num = Vector4.Transform(new Vector4(value, 1f), camera.ViewProjectionMatrix).W * 2f / ((float)viewport.Width * camera.ProjectionMatrix.M11);
			for (int i = 0; i < (int)(this.m_lightningStrikeBrightness * 30f); i++)
			{
				float s = this.m_random.NormalFloat(0f, 1f * num);
				float s2 = this.m_random.NormalFloat(0f, 1f * num);
				Vector3 v2 = s * v + s2 * unitY;
				float num4;
				for (float num2 = 260f; num2 > value.Y; num2 -= num4)
				{
					uint num3 = MathUtils.Hash((uint)(this.m_lightningStrikePosition.Value.X + 100f * this.m_lightningStrikePosition.Value.Z + 200f * num2));
					num4 = MathUtils.Lerp(4f, 10f, (float)(num3 & 255U) / 255f);
					float s3 = (float)(((num3 & 1U) == 0U) ? 1 : -1);
					float s4 = MathUtils.Lerp(0.05f, 0.2f, (float)(num3 >> 8 & 255U) / 255f);
					float num5 = num2;
					float num6 = num5 - num4 * MathUtils.Lerp(0.45f, 0.55f, (float)(num3 >> 16 & 255U) / 255f);
					float num7 = num5 - num4 * MathUtils.Lerp(0.45f, 0.55f, (float)(num3 >> 24 & 255U) / 255f);
					float num8 = num5 - num4;
					Vector3 p = new Vector3(value.X, num5, value.Z) + v2;
					Vector3 vector = new Vector3(value.X, num6, value.Z) + v2 - num4 * v * s3 * s4;
					Vector3 vector2 = new Vector3(value.X, num7, value.Z) + v2 + num4 * v * s3 * s4;
					Vector3 p2 = new Vector3(value.X, num8, value.Z) + v2;
					Color color = color0 * 0.2f * MathUtils.Saturate((260f - num5) * 0.2f);
					Color color2 = color0 * 0.2f * MathUtils.Saturate((260f - num6) * 0.2f);
					Color color3 = color0 * 0.2f * MathUtils.Saturate((260f - num7) * 0.2f);
					Color color4 = color0 * 0.2f * MathUtils.Saturate((260f - num8) * 0.2f);
					flatBatch3D.QueueLine(p, vector, color, color2);
					flatBatch3D.QueueLine(vector, vector2, color2, color3);
					flatBatch3D.QueueLine(vector2, p2, color3, color4);
				}
			}
			float num9 = MathUtils.Lerp(0.3f, 0.75f, 0.5f * (float)MathUtils.Sin(MathUtils.Remainder(1.0 * this.m_subsystemTime.GameTime, 6.2831854820251465)) + 0.5f);
			this.m_lightningStrikeBrightness -= this.m_subsystemTime.GameTimeDelta / num9;
			if (this.m_lightningStrikeBrightness <= 0f)
			{
				this.m_lightningStrikePosition = null;
				this.m_lightningStrikeBrightness = 0f;
			}
		}

		// Token: 0x06000F90 RID: 3984 RVA: 0x0009C0A0 File Offset: 0x0009A2A0
		public void DrawClouds(Camera camera)
		{
			if (SettingsManager.SkyRenderingMode == SkyRenderingMode.NoClouds)
			{
				return;
			}
			float f = this.CalculateHazeFactor();
			float PrecipitationIntensity = this.m_subsystemWeather.PrecipitationIntensity;
			float num = MathUtils.Lerp(0.03f, 1f, MathUtils.Sqr(this.SkyLightIntensity)) * MathUtils.Lerp(1f, 0.2f, f);
			float f2 = this.CalculateSkyFog(camera.ViewPosition);
			this.m_cloudsLayerColors[0] = Color.Lerp(Color.White * (num * 0.75f), this.ViewFogColor, f2);
			this.m_cloudsLayerColors[1] = Color.Lerp(Color.White * (num * 0.66f), this.ViewFogColor, f2);
			this.m_cloudsLayerColors[2] = this.ViewFogColor;
			this.m_cloudsLayerColors[3] = Color.Transparent;
			double gameTime = this.m_subsystemTime.GameTime;
			Vector3 viewPosition = camera.ViewPosition;
			Vector2 v = new Vector2((float)MathUtils.Remainder(0.0020000000949949026 * gameTime - (double)(viewPosition.X / 1900f * 1.75f), 1.0) + viewPosition.X / 1900f * 1.75f, (float)MathUtils.Remainder(0.0020000000949949026 * gameTime - (double)(viewPosition.Z / 1900f * 1.75f), 1.0) + viewPosition.Z / 1900f * 1.75f);
			TexturedBatch3D texturedBatch3D = this.m_primitivesRenderer3d.TexturedBatch(this.m_cloudsTexture, false, 2, DepthStencilState.DepthRead, null, BlendState.AlphaBlend, SamplerState.LinearWrap);
			DynamicArray<VertexPositionColorTexture> triangleVertices = texturedBatch3D.TriangleVertices;
			DynamicArray<int> triangleIndices = texturedBatch3D.TriangleIndices;
			int count = triangleVertices.Count;
			int count2 = triangleVertices.Count;
			int count3 = triangleIndices.Count;
			triangleVertices.Count += 49;
			triangleIndices.Count += 216;
			for (int i = 0; i < 7; i++)
			{
				for (int j = 0; j < 7; j++)
				{
					int num2 = j - 3;
					int num3 = i - 3;
					int num4 = MathUtils.Max(MathUtils.Abs(num2), MathUtils.Abs(num3));
					float num5 = this.m_cloudsLayerRadii[num4];
					float num6 = (num4 > 0) ? (num5 / MathUtils.Sqrt((float)(num2 * num2 + num3 * num3))) : 0f;
					float num7 = (float)num2 * num6;
					float num8 = (float)num3 * num6;
					float y = MathUtils.Lerp(600f, 60f, num5 * num5);
					Vector3 position = new Vector3(viewPosition.X + num7 * 1900f, y, viewPosition.Z + num8 * 1900f);
					Vector2 texCoord = new Vector2(position.X, position.Z) / 1900f * 1.75f - v;
					Color color = this.m_cloudsLayerColors[num4];
					texturedBatch3D.TriangleVertices.Array[count2++] = new VertexPositionColorTexture(position, color, texCoord);
					if (j > 0 && i > 0)
					{
						ushort num9 = (ushort)(count + j + i * 7);
						ushort num10 = (ushort)(count + (j - 1) + i * 7);
						ushort num11 = (ushort)(count + (j - 1) + (i - 1) * 7);
						ushort num12 = (ushort)(count + j + (i - 1) * 7);
						if ((num2 <= 0 && num3 <= 0) || (num2 > 0 && num3 > 0))
						{
							texturedBatch3D.TriangleIndices.Array[count3++] = (int)num9;
							texturedBatch3D.TriangleIndices.Array[count3++] = (int)num10;
							texturedBatch3D.TriangleIndices.Array[count3++] = (int)num11;
							texturedBatch3D.TriangleIndices.Array[count3++] = (int)num11;
							texturedBatch3D.TriangleIndices.Array[count3++] = (int)num12;
							texturedBatch3D.TriangleIndices.Array[count3++] = (int)num9;
						}
						else
						{
							texturedBatch3D.TriangleIndices.Array[count3++] = (int)num9;
							texturedBatch3D.TriangleIndices.Array[count3++] = (int)num10;
							texturedBatch3D.TriangleIndices.Array[count3++] = (int)num12;
							texturedBatch3D.TriangleIndices.Array[count3++] = (int)num10;
							texturedBatch3D.TriangleIndices.Array[count3++] = (int)num11;
							texturedBatch3D.TriangleIndices.Array[count3++] = (int)num12;
						}
					}
				}
			}
			bool drawCloudsWireframe = this.DrawCloudsWireframe;
		}

		// Token: 0x06000F91 RID: 3985 RVA: 0x0009C538 File Offset: 0x0009A738
		public void QueueCelestialBody(TexturedBatch3D batch, Vector3 viewPosition, Color color, float distance, float radius, float angle)
		{
			color *= 1f - this.CalculateSkyFog(viewPosition);
			if (color.A > 0)
			{
				Matrix i = Matrix.Identity;
				i *= Matrix.CreateTranslation(0f, distance, 0f);
				i *= Matrix.CreateRotationZ(0f - angle);
				i *= Matrix.CreateRotationX(this.CalculateSeasonAngle());
				i *= Matrix.CreateTranslation(viewPosition);
				Vector3 v = new Vector3(0f - radius, 0f, 0f - radius);
				Vector3 v2 = new Vector3(radius, 0f, 0f - radius);
				Vector3 v3 = new Vector3(radius, 0f, radius);
				Vector3 v4 = new Vector3(0f - radius, 0f, radius);
				Vector3.Transform(ref v, ref i, out v);
				Vector3.Transform(ref v2, ref i, out v2);
				Vector3.Transform(ref v3, ref i, out v3);
				Vector3.Transform(ref v4, ref i, out v4);
				batch.QueueQuad(v, v2, v3, v4, new Vector2(1f, 0f), new Vector2(1f, 1f), new Vector2(0f, 1f), new Vector2(0f, 0f), color);
			}
		}

		// Token: 0x06000F92 RID: 3986 RVA: 0x0009C684 File Offset: 0x0009A884
		public float CalculateSeasonAngle()
		{
			return -0.4f - 0.7f * (0.5f - 0.5f * MathUtils.Cos((this.m_subsystemGameInfo.WorldSettings.TimeOfYear - SubsystemSeasons.MidSummer) * 2f * 3.1415927f));
		}

		// Token: 0x06000F93 RID: 3987 RVA: 0x0009C6D0 File Offset: 0x0009A8D0
		public void UpdateLightAndViewParameters()
		{
			this.VisibilityRange = (float)SettingsManager.VisibilityRange;
			this.SkyLightIntensity = this.CalculateLightIntensity(this.m_subsystemTimeOfDay.TimeOfDay);
			if (this.MoonPhase == 4)
			{
				this.SkyLightValue = SubsystemSky.m_lightValuesMoonless[(int)MathUtils.Round(MathUtils.Lerp(0f, 5f, this.SkyLightIntensity))];
				return;
			}
			this.SkyLightValue = SubsystemSky.m_lightValuesNormal[(int)MathUtils.Round(MathUtils.Lerp(0f, 5f, this.SkyLightIntensity))];
		}

		// Token: 0x06000F94 RID: 3988 RVA: 0x0009C758 File Offset: 0x0009A958
		public float CalculateLightIntensity(float timeOfDay)
		{
			if (IntervalUtils.IsBetween(timeOfDay, this.m_subsystemTimeOfDay.NightStart, this.m_subsystemTimeOfDay.DawnStart))
			{
				return 0f;
			}
			if (IntervalUtils.IsBetween(timeOfDay, this.m_subsystemTimeOfDay.DawnStart, this.m_subsystemTimeOfDay.DayStart))
			{
				return IntervalUtils.Interval(this.m_subsystemTimeOfDay.DawnStart, timeOfDay) / this.m_subsystemTimeOfDay.DawnInterval;
			}
			if (IntervalUtils.IsBetween(timeOfDay, this.m_subsystemTimeOfDay.DayStart, this.m_subsystemTimeOfDay.DuskStart))
			{
				return 1f;
			}
			return 1f - IntervalUtils.Interval(this.m_subsystemTimeOfDay.DuskStart, timeOfDay) / this.m_subsystemTimeOfDay.DuskInterval;
		}

		// Token: 0x06000F95 RID: 3989 RVA: 0x0009C80C File Offset: 0x0009AA0C
		public Color CalculateSkyColor(Vector3 direction, float timeOfDay, float precipitationIntensity, int temperature)
		{
			float f0 = this.CalculateHazeFactor();
			direction = Vector3.Normalize(direction);
			Vector2 vector = Vector2.Normalize(new Vector2(direction.X, direction.Z));
			float s = this.CalculateLightIntensity(timeOfDay);
			float f = MathUtils.Saturate((float)temperature / 15f);
			Vector3 v = new Vector3(0.65f, 0.68f, 0.7f) * s;
			Vector3 v2 = Vector3.Lerp(new Vector3(0.28f, 0.38f, 0.52f), new Vector3(0.15f, 0.3f, 0.56f), f);
			Vector3 v3 = Vector3.Lerp(new Vector3(0.7f, 0.79f, 0.88f), new Vector3(0.64f, 0.77f, 0.91f), f);
			Vector3 v4 = Vector3.Lerp(v2, v, f0) * s;
			Vector3 v5 = Vector3.Lerp(v3, v, f0) * s;
			Vector3 v6 = new Vector3(1f, 0.3f, -0.2f);
			Vector3 v7 = new Vector3(1f, 0.3f, -0.2f);
			if (this.m_lightningStrikePosition != null)
			{
				v4 = Vector3.Max(new Vector3(this.m_lightningStrikeBrightness), v4);
			}
			float num = MathUtils.Lerp(this.CalculateDawnGlowIntensity(timeOfDay), 0f, f0);
			float num2 = MathUtils.Lerp(this.CalculateDuskGlowIntensity(timeOfDay), 0f, f0);
			float f2 = MathUtils.Saturate((direction.Y - 0.1f) / 0.4f);
			float s2 = num * MathUtils.Sqr(MathUtils.Saturate(0f - vector.X));
			float s3 = num2 * MathUtils.Sqr(MathUtils.Saturate(vector.X));
			Color color = new Color(Vector3.Lerp(v5 + v6 * s2 + v7 * s3, v4, f2));
			ModsManager.HookAction("ChangeSkyColor", delegate(ModLoader loader)
			{
				color = loader.ChangeSkyColor(color, direction, timeOfDay, precipitationIntensity, temperature);
				return true;
			});
			return color;
		}

		// Token: 0x06000F96 RID: 3990 RVA: 0x0009CA54 File Offset: 0x0009AC54
		public void FillSkyVertexBuffer(SubsystemSky.SkyDome skyDome, float timeOfDay, float precipitationIntensity, int temperature)
		{
			for (int i = 0; i < 8; i++)
			{
				float x = 1.5707964f * MathUtils.Sqr((float)i / 7f);
				for (int j = 0; j < 16; j++)
				{
					int num = j + i * 16;
					float x2 = 6.2831855f * (float)j / 16f;
					float num2 = 1800f * MathUtils.Cos(x);
					skyDome.Vertices[num].Position.X = num2 * MathUtils.Sin(x2);
					skyDome.Vertices[num].Position.Z = num2 * MathUtils.Cos(x2);
					skyDome.Vertices[num].Position.Y = 1800f * MathUtils.Sin(x) - ((i == 0) ? 450f : 0f);
					skyDome.Vertices[num].Color = this.CalculateSkyColor(skyDome.Vertices[num].Position, timeOfDay, precipitationIntensity, temperature);
				}
			}
			skyDome.VertexBuffer.SetData<SubsystemSky.SkyVertex>(skyDome.Vertices, 0, skyDome.Vertices.Length, 0);
		}

		// Token: 0x06000F97 RID: 3991 RVA: 0x0009CB78 File Offset: 0x0009AD78
		public void FillSkyIndexBuffer(SubsystemSky.SkyDome skyDome)
		{
			int num = 0;
			for (int i = 0; i < 7; i++)
			{
				for (int j = 0; j < 16; j++)
				{
					int num2 = j;
					int num3 = (j + 1) % 16;
					int num4 = i;
					int num5 = i + 1;
					skyDome.Indices[num++] = (ushort)(num2 + num4 * 16);
					skyDome.Indices[num++] = (ushort)(num3 + num4 * 16);
					skyDome.Indices[num++] = (ushort)(num3 + num5 * 16);
					skyDome.Indices[num++] = (ushort)(num3 + num5 * 16);
					skyDome.Indices[num++] = (ushort)(num2 + num5 * 16);
					skyDome.Indices[num++] = (ushort)(num2 + num4 * 16);
				}
			}
			for (int k = 2; k < 16; k++)
			{
				skyDome.Indices[num++] = 0;
				skyDome.Indices[num++] = (ushort)(k - 1);
				skyDome.Indices[num++] = (ushort)k;
			}
			skyDome.IndexBuffer.SetData<ushort>(skyDome.Indices, 0, skyDome.Indices.Length, 0);
		}

		// Token: 0x06000F98 RID: 3992 RVA: 0x0009CC94 File Offset: 0x0009AE94
		public void FillStarsBuffers()
		{
			Game.Random random = new Game.Random(10);
			SubsystemSky.StarVertex[] array = new SubsystemSky.StarVertex[1000];
			for (int i = 0; i < 250; i++)
			{
				Vector3 v;
				do
				{
					v = new Vector3(random.Float(-1f, 1f), random.Float(-1f, 1f), random.Float(-1f, 1f));
				}
				while (v.LengthSquared() > 1f);
				v = Vector3.Normalize(v);
				float num = 9f * random.NormalFloat(1f, 0.1f);
				float w = MathUtils.Saturate(random.NormalFloat(0.6f, 0.4f));
				Color color = new Color(new Vector4(random.Float(0.6f, 1f), 0.7f, random.Float(0.8f, 1f), w));
				Vector3 vector = 900f * v;
				Vector3 vector2 = Vector3.Normalize(Vector3.Cross((v.X > v.Y) ? Vector3.UnitY : Vector3.UnitX, v));
				Vector3 vector3 = Vector3.Normalize(Vector3.Cross(vector2, v));
				Vector3 position = vector + num * (-vector2 - vector3);
				Vector3 position2 = vector + num * (vector2 - vector3);
				Vector3 position3 = vector + num * (vector2 + vector3);
				Vector3 position4 = vector + num * (-vector2 + vector3);
				array[i * 4] = new SubsystemSky.StarVertex
				{
					Position = position,
					TextureCoordinate = new Vector2(0f, 0f),
					Color = color
				};
				array[i * 4 + 1] = new SubsystemSky.StarVertex
				{
					Position = position2,
					TextureCoordinate = new Vector2(1f, 0f),
					Color = color
				};
				array[i * 4 + 2] = new SubsystemSky.StarVertex
				{
					Position = position3,
					TextureCoordinate = new Vector2(1f, 1f),
					Color = color
				};
				array[i * 4 + 3] = new SubsystemSky.StarVertex
				{
					Position = position4,
					TextureCoordinate = new Vector2(0f, 1f),
					Color = color
				};
			}
			this.m_starsVertexBuffer.SetData<SubsystemSky.StarVertex>(array, 0, array.Length, 0);
			ushort[] array2 = new ushort[1500];
			for (int j = 0; j < 250; j++)
			{
				array2[j * 6] = (ushort)(j * 4);
				array2[j * 6 + 1] = (ushort)(j * 4 + 1);
				array2[j * 6 + 2] = (ushort)(j * 4 + 2);
				array2[j * 6 + 3] = (ushort)(j * 4 + 2);
				array2[j * 6 + 4] = (ushort)(j * 4 + 3);
				array2[j * 6 + 5] = (ushort)(j * 4);
			}
			this.m_starsIndexBuffer.SetData<ushort>(array2, 0, array2.Length, 0);
		}

		// Token: 0x06000F99 RID: 3993 RVA: 0x0009CFB8 File Offset: 0x0009B1B8
		public float CalculateDawnGlowIntensity(float timeOfDay)
		{
			float num = MathUtils.Lerp(0.1f, 0.75f, MathUtils.LinearStep(-0.05f, 0.15f, this.CalculateWinterDistance()));
			float middawn = this.m_subsystemTimeOfDay.Middawn;
			float num2 = 1f * this.m_subsystemTimeOfDay.DawnInterval;
			return num * MathUtils.Max(1f - IntervalUtils.Distance(timeOfDay, middawn) / num2 * 2f, 0f);
		}

		// Token: 0x06000F9A RID: 3994 RVA: 0x0009D02C File Offset: 0x0009B22C
		public float CalculateWinterDistance()
		{
			float t = IntervalUtils.Midpoint(SubsystemSeasons.WinterStart, SubsystemSeasons.SpringStart, 0.5f);
			float num = IntervalUtils.Interval(SubsystemSeasons.WinterStart, SubsystemSeasons.SpringStart);
			return IntervalUtils.Distance(this.m_subsystemGameInfo.WorldSettings.TimeOfYear, t) - 0.5f * num;
		}

		// Token: 0x06000F9B RID: 3995 RVA: 0x0009D07C File Offset: 0x0009B27C
		public float CalculateDuskGlowIntensity(float timeOfDay)
		{
			float num = MathUtils.Lerp(0.2f, 1f, MathUtils.LinearStep(-0.05f, 0.15f, this.CalculateWinterDistance()));
			float middusk = this.m_subsystemTimeOfDay.Middusk;
			float num2 = 1f * this.m_subsystemTimeOfDay.DuskInterval;
			return num * MathUtils.Max(1f - IntervalUtils.Distance(timeOfDay, middusk) / num2 * 2f, 0f);
		}

		// Token: 0x0400091F RID: 2335
		public SubsystemSeasons m_subsystemSeasons;

		// Token: 0x04000920 RID: 2336
		public SubsystemParticles m_subsystemParticles;

		// Token: 0x04000921 RID: 2337
		public Game.Random m_fogSeedRandom = new Game.Random();

		// Token: 0x04000922 RID: 2338
		public float m_viewFogBottom;

		// Token: 0x04000923 RID: 2339
		public float m_viewFogTop;

		// Token: 0x04000924 RID: 2340
		public float m_viewHazeStart;

		// Token: 0x04000925 RID: 2341
		public float m_viewHazeDensity;

		// Token: 0x04000926 RID: 2342
		public float m_viewFogDensity;

		// Token: 0x04000927 RID: 2343
		public SubsystemTimeOfDay m_subsystemTimeOfDay;

		// Token: 0x04000928 RID: 2344
		public SubsystemTime m_subsystemTime;

		// Token: 0x04000929 RID: 2345
		public SubsystemGameInfo m_subsystemGameInfo;

		// Token: 0x0400092A RID: 2346
		public SubsystemTerrain m_subsystemTerrain;

		// Token: 0x0400092B RID: 2347
		public SubsystemWeather m_subsystemWeather;

		// Token: 0x0400092C RID: 2348
		public SubsystemAudio m_subsystemAudio;

		// Token: 0x0400092D RID: 2349
		public SubsystemBodies m_subsystemBodies;

		// Token: 0x0400092E RID: 2350
		public SubsystemFluidBlockBehavior m_subsystemFluidBlockBehavior;

		// Token: 0x0400092F RID: 2351
		public PrimitivesRenderer2D m_primitivesRenderer2d = new PrimitivesRenderer2D();

		// Token: 0x04000930 RID: 2352
		public PrimitivesRenderer3D m_primitivesRenderer3d = new PrimitivesRenderer3D();

		// Token: 0x04000931 RID: 2353
		public Game.Random m_random = new Game.Random();

		// Token: 0x04000932 RID: 2354
		public Color m_viewFogColor;

		// Token: 0x04000933 RID: 2355
		public Vector2 m_viewFogRange;

		// Token: 0x04000934 RID: 2356
		public bool m_viewIsSkyVisible;

		// Token: 0x04000935 RID: 2357
		public Texture2D m_sunTexture;

		// Token: 0x04000936 RID: 2358
		public Texture2D m_glowTexture;

		// Token: 0x04000937 RID: 2359
		public Texture2D m_cloudsTexture;

		// Token: 0x04000938 RID: 2360
		public Texture2D[] m_moonTextures = new Texture2D[8];

		// Token: 0x04000939 RID: 2361
		public static UnlitShader m_shaderFlat = new UnlitShader(true, false, true, false);

		// Token: 0x0400093A RID: 2362
		public static UnlitShader m_shaderTextured = new UnlitShader(true, true, false, false);

		// Token: 0x0400093B RID: 2363
		public VertexDeclaration m_skyVertexDeclaration = new VertexDeclaration(new VertexElement[]
		{
			new VertexElement(0, VertexElementFormat.Vector3, VertexElementSemantic.Position),
			new VertexElement(12, VertexElementFormat.NormalizedByte4, VertexElementSemantic.Color)
		});

		// Token: 0x0400093C RID: 2364
		public Dictionary<GameWidget, SubsystemSky.SkyDome> m_skyDomes = new Dictionary<GameWidget, SubsystemSky.SkyDome>();

		// Token: 0x0400093D RID: 2365
		public VertexBuffer m_starsVertexBuffer;

		// Token: 0x0400093E RID: 2366
		public IndexBuffer m_starsIndexBuffer;

		// Token: 0x0400093F RID: 2367
		public VertexDeclaration m_starsVertexDeclaration = new VertexDeclaration(new VertexElement[]
		{
			new VertexElement(0, VertexElementFormat.Vector3, VertexElementSemantic.Position),
			new VertexElement(12, VertexElementFormat.Vector2, VertexElementSemantic.TextureCoordinate),
			new VertexElement(20, VertexElementFormat.NormalizedByte4, VertexElementSemantic.Color)
		});

		// Token: 0x04000940 RID: 2368
		public const int m_starsCount = 250;

		// Token: 0x04000941 RID: 2369
		public Vector3? m_lightningStrikePosition;

		// Token: 0x04000942 RID: 2370
		public float m_lightningStrikeBrightness;

		// Token: 0x04000943 RID: 2371
		public double m_lastLightningStrikeTime;

		// Token: 0x04000944 RID: 2372
		public const float DawnStart = 0.2f;

		// Token: 0x04000945 RID: 2373
		public const float DayStart = 0.3f;

		// Token: 0x04000946 RID: 2374
		public const float DuskStart = 0.7f;

		// Token: 0x04000947 RID: 2375
		public const float NightStart = 0.8f;

		// Token: 0x04000948 RID: 2376
		public bool DrawSkyEnabled = true;

		// Token: 0x04000949 RID: 2377
		public bool DrawCloudsWireframe;

		// Token: 0x0400094A RID: 2378
		public bool FogEnabled = true;

		// Token: 0x0400094B RID: 2379
		public int[] m_drawOrders = new int[]
		{
			-100,
			5,
			105
		};

		// Token: 0x0400094C RID: 2380
		public float[] m_cloudsLayerRadii = new float[]
		{
			0f,
			0.8f,
			0.95f,
			1f
		};

		// Token: 0x0400094D RID: 2381
		public Color[] m_cloudsLayerColors = new Color[5];

		// Token: 0x0400094E RID: 2382
		public static int[] m_lightValuesMoonless = new int[]
		{
			0,
			3,
			6,
			9,
			12,
			15
		};

		// Token: 0x0400094F RID: 2383
		public static int[] m_lightValuesNormal = new int[]
		{
			3,
			5,
			8,
			10,
			13,
			15
		};

		// Token: 0x04000957 RID: 2391
		public SkyPrimitiveRender m_primitiveRender;

		// Token: 0x04000958 RID: 2392
		public static SkyShader Shader;

		// Token: 0x04000959 RID: 2393
		public static SkyShader ShaderAlphaTest;

		// Token: 0x0400095A RID: 2394
		public static bool DrawGalaxyEnabled = true;

		// Token: 0x020005F4 RID: 1524
		public struct SkyVertex
		{
			// Token: 0x0400201B RID: 8219
			public Vector3 Position;

			// Token: 0x0400201C RID: 8220
			public Color Color;
		}

		// Token: 0x020005F5 RID: 1525
		public class SkyDome : IDisposable
		{
			// Token: 0x06002E37 RID: 11831 RVA: 0x0016161F File Offset: 0x0015F81F
			public void Dispose()
			{
				Utilities.Dispose<VertexBuffer>(ref this.VertexBuffer);
				Utilities.Dispose<IndexBuffer>(ref this.IndexBuffer);
			}

			// Token: 0x0400201D RID: 8221
			public const int VerticesCountX = 16;

			// Token: 0x0400201E RID: 8222
			public const int VerticesCountY = 8;

			// Token: 0x0400201F RID: 8223
			public float? LastUpdateTimeOfDay;

			// Token: 0x04002020 RID: 8224
			public float? LastUpdatePrecipitationIntensity;

			// Token: 0x04002021 RID: 8225
			public int? LastUpdateTemperature;

			// Token: 0x04002022 RID: 8226
			public float LastUpdateLightningStrikeBrightness;

			// Token: 0x04002023 RID: 8227
			public float? LastUpdateFogDensity;

			// Token: 0x04002024 RID: 8228
			public SubsystemSky.SkyVertex[] Vertices = new SubsystemSky.SkyVertex[128];

			// Token: 0x04002025 RID: 8229
			public ushort[] Indices = new ushort[714];

			// Token: 0x04002026 RID: 8230
			public VertexBuffer VertexBuffer;

			// Token: 0x04002027 RID: 8231
			public IndexBuffer IndexBuffer;
		}

		// Token: 0x020005F6 RID: 1526
		public struct StarVertex
		{
			// Token: 0x04002028 RID: 8232
			public Vector3 Position;

			// Token: 0x04002029 RID: 8233
			public Vector2 TextureCoordinate;

			// Token: 0x0400202A RID: 8234
			public Color Color;
		}
	}
}
