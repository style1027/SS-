using System;
using System.Collections.Generic;
using System.Linq;
using Engine;
using Engine.Audio;
using Game.NetWork;
using Game.NetWork.Packages;
using GameEntitySystem;
using TemplatesDatabase;

namespace Game
{
	// Token: 0x0200020D RID: 525
	public class SubsystemWeather : Subsystem, IDrawable, IUpdateable
	{
		// Token: 0x17000124 RID: 292
		// (get) Token: 0x06001055 RID: 4181 RVA: 0x000A2A28 File Offset: 0x000A0C28
		// (set) Token: 0x06001056 RID: 4182 RVA: 0x000A2A30 File Offset: 0x000A0C30
		public float PrecipitationIntensity { get; set; }

		// Token: 0x17000125 RID: 293
		// (get) Token: 0x06001057 RID: 4183 RVA: 0x000A2A39 File Offset: 0x000A0C39
		// (set) Token: 0x06001058 RID: 4184 RVA: 0x000A2A41 File Offset: 0x000A0C41
		public int FogSeed { get; set; }

		// Token: 0x17000126 RID: 294
		// (get) Token: 0x06001059 RID: 4185 RVA: 0x000A2A4A File Offset: 0x000A0C4A
		// (set) Token: 0x0600105A RID: 4186 RVA: 0x000A2A52 File Offset: 0x000A0C52
		public float FogProgress { get; set; }

		// Token: 0x17000127 RID: 295
		// (get) Token: 0x0600105B RID: 4187 RVA: 0x000A2A5B File Offset: 0x000A0C5B
		// (set) Token: 0x0600105C RID: 4188 RVA: 0x000A2A63 File Offset: 0x000A0C63
		public float FogIntensity { get; set; }

		// Token: 0x17000128 RID: 296
		// (get) Token: 0x0600105D RID: 4189 RVA: 0x000A2A6C File Offset: 0x000A0C6C
		// (set) Token: 0x0600105E RID: 4190 RVA: 0x000A2A74 File Offset: 0x000A0C74
		public SubsystemTerrain SubsystemTerrain { get; set; }

		// Token: 0x17000129 RID: 297
		// (get) Token: 0x0600105F RID: 4191 RVA: 0x000A2A7D File Offset: 0x000A0C7D
		// (set) Token: 0x06001060 RID: 4192 RVA: 0x000A2A85 File Offset: 0x000A0C85
		public SubsystemSky SubsystemSky { get; set; }

		// Token: 0x1700012A RID: 298
		// (get) Token: 0x06001061 RID: 4193 RVA: 0x000A2A8E File Offset: 0x000A0C8E
		// (set) Token: 0x06001062 RID: 4194 RVA: 0x000A2A96 File Offset: 0x000A0C96
		public SubsystemTime SubsystemTime { get; set; }

		// Token: 0x1700012B RID: 299
		// (get) Token: 0x06001063 RID: 4195 RVA: 0x000A2A9F File Offset: 0x000A0C9F
		// (set) Token: 0x06001064 RID: 4196 RVA: 0x000A2AA7 File Offset: 0x000A0CA7
		public RainSplashParticleSystem RainSplashParticleSystem { get; set; }

		// Token: 0x1700012C RID: 300
		// (get) Token: 0x06001065 RID: 4197 RVA: 0x000A2AB0 File Offset: 0x000A0CB0
		// (set) Token: 0x06001066 RID: 4198 RVA: 0x000A2AB8 File Offset: 0x000A0CB8
		public SnowSplashParticleSystem SnowSplashParticleSystem { get; set; }

		// Token: 0x1700012D RID: 301
		// (get) Token: 0x06001067 RID: 4199 RVA: 0x000A2AC1 File Offset: 0x000A0CC1
		public bool IsPrecipitationStarted
		{
			get
			{
				return this.m_subsystemGameInfo.TotalElapsedGameTime >= this.m_precipitationStartTime && this.m_subsystemGameInfo.TotalElapsedGameTime < this.m_precipitationEndTime - (double)this.m_precipitationRampTime;
			}
		}

		// Token: 0x1700012E RID: 302
		// (get) Token: 0x06001068 RID: 4200 RVA: 0x000A2AF3 File Offset: 0x000A0CF3
		public bool IsFogStarted
		{
			get
			{
				return this.m_subsystemGameInfo.TotalElapsedGameTime >= this.m_fogStartTime && this.m_subsystemGameInfo.TotalElapsedGameTime < this.m_fogEndTime - (double)this.m_fogRampTime;
			}
		}

		// Token: 0x1700012F RID: 303
		// (get) Token: 0x06001069 RID: 4201 RVA: 0x000A2B25 File Offset: 0x000A0D25
		public int[] DrawOrders
		{
			get
			{
				return SubsystemWeather.m_drawOrders;
			}
		}

		// Token: 0x17000130 RID: 304
		// (get) Token: 0x0600106A RID: 4202 RVA: 0x000A2B2C File Offset: 0x000A0D2C
		public UpdateOrder UpdateOrder
		{
			get
			{
				return UpdateOrder.Default;
			}
		}

		// Token: 0x0600106B RID: 4203 RVA: 0x000A2B30 File Offset: 0x000A0D30
		public PrecipitationShaftInfo GetPrecipitationShaftInfo(int x, int z)
		{
			int shaftValue = this.SubsystemTerrain.Terrain.GetShaftValue(x, z);
			int seasonalTemperature = this.SubsystemTerrain.Terrain.GetSeasonalTemperature(shaftValue);
			int num = Terrain.ExtractTopHeight(shaftValue);
			if (SubsystemWeather.IsPlaceFrozen(seasonalTemperature, num))
			{
				return new PrecipitationShaftInfo
				{
					Intensity = this.PrecipitationIntensity,
					Type = PrecipitationType.Snow,
					YLimit = num + 1
				};
			}
			int seasonalHumidity = this.SubsystemTerrain.Terrain.GetSeasonalHumidity(shaftValue);
			if (seasonalTemperature <= 8 || seasonalHumidity >= 8)
			{
				return new PrecipitationShaftInfo
				{
					Intensity = this.PrecipitationIntensity,
					Type = PrecipitationType.Rain,
					YLimit = num + 1
				};
			}
			return new PrecipitationShaftInfo
			{
				Intensity = 0f,
				Type = PrecipitationType.Rain,
				YLimit = num + 1
			};
		}

		// Token: 0x0600106C RID: 4204 RVA: 0x000A2C08 File Offset: 0x000A0E08
		public void ManualLightingStrike(Vector3 position, Vector3 direction)
		{
			int num = Terrain.ToCell(position.X + direction.X * 32f);
			int num2 = Terrain.ToCell(position.Z + direction.Z * 32f);
			Vector3? vector = null;
			for (int i = 0; i < 300; i++)
			{
				int num3 = this.m_random.Int(-8, 8);
				int num4 = this.m_random.Int(-8, 8);
				int num5 = num + num3;
				int num6 = num2 + num4;
				int num7 = this.SubsystemTerrain.Terrain.CalculateTopmostCellHeight(num5, num6);
				if (vector == null || (float)num7 > vector.Value.Y)
				{
					vector = new Vector3?(new Vector3((float)num5, (float)num7, (float)num6));
				}
			}
			if (vector != null)
			{
				this.SubsystemSky.MakeLightningStrike(vector.Value);
			}
		}

		// Token: 0x0600106D RID: 4205 RVA: 0x000A2CEB File Offset: 0x000A0EEB
		public void ManualPrecipitationStart()
		{
			this.m_precipitationStartTime = this.m_subsystemGameInfo.TotalElapsedGameTime;
			this.m_precipitationEndTime = double.PositiveInfinity;
			this.m_precipitationRampTime = 1f;
		}

		// Token: 0x0600106E RID: 4206 RVA: 0x000A2D18 File Offset: 0x000A0F18
		public void ManualPrecipitationEnd()
		{
			this.m_precipitationRampTime = 1f;
			this.m_precipitationEndTime = this.m_subsystemGameInfo.TotalElapsedGameTime + (double)this.m_precipitationRampTime;
		}

		// Token: 0x0600106F RID: 4207 RVA: 0x000A2D3E File Offset: 0x000A0F3E
		public void ManualFogStart()
		{
			if (CommonLib.WorkType == WorkType.Client)
			{
				return;
			}
			this.m_fogStartTime = this.m_subsystemGameInfo.TotalElapsedGameTime;
			this.m_fogEndTime = double.PositiveInfinity;
			this.m_fogRampTime = 3f;
		}

		// Token: 0x06001070 RID: 4208 RVA: 0x000A2D74 File Offset: 0x000A0F74
		public void ManualFogEnd()
		{
			if (CommonLib.WorkType == WorkType.Client)
			{
				return;
			}
			this.m_fogRampTime = 3f;
			this.m_fogEndTime = this.m_subsystemGameInfo.TotalElapsedGameTime + (double)this.m_fogRampTime;
		}

		// Token: 0x06001071 RID: 4209 RVA: 0x000A2DA3 File Offset: 0x000A0FA3
		public static int GetTemperatureAdjustmentAtHeight(int y)
		{
			return (int)MathUtils.Round((y > 64) ? (-0.0008f * (float)MathUtils.Sqr(y - 64)) : (0.1f * (float)(64 - y)));
		}

		// Token: 0x06001072 RID: 4210 RVA: 0x000A2DCD File Offset: 0x000A0FCD
		public static bool IsPlaceFrozen(int temperature, int y)
		{
			return temperature + SubsystemWeather.GetTemperatureAdjustmentAtHeight(y) <= 0;
		}

		// Token: 0x06001073 RID: 4211 RVA: 0x000A2DDD File Offset: 0x000A0FDD
		public static bool ShaftHasSnowOnIce(int x, int z)
		{
			return MathUtils.Hash((uint)((x & 65535) | z << 16)) > 429496729U;
		}

		// Token: 0x06001074 RID: 4212 RVA: 0x000A2DF8 File Offset: 0x000A0FF8
		public void Draw(Camera camera, int drawOrder)
		{
			int num = (SettingsManager.VisibilityRange > 128) ? 9 : ((SettingsManager.VisibilityRange <= 64) ? 7 : 8);
			int num2 = num * num;
			Dictionary<Point2, PrecipitationShaftParticleSystem> activeShafts = this.GetActiveShafts(camera.GameWidget);
			byte b = (byte)(255f * MathUtils.Lerp(0.15f, 1f, this.SubsystemSky.SkyLightIntensity));
			this.RainColor = new Color(b, b, b);
			byte b2 = (byte)(255f * MathUtils.Lerp(0.15f, 1f, this.SubsystemSky.SkyLightIntensity));
			this.SnowColor = new Color(b2, b2, b2);
			Vector2 vector = new Vector2(camera.ViewPosition.X, camera.ViewPosition.Z);
			Point2 point = Terrain.ToCell(vector);
			Vector2? value;
			this.m_lastShaftsUpdatePositions.TryGetValue(camera.GameWidget, out value);
			ModsManager.HookAction("SetRainAndSnowColor", (ModLoader modloader) => modloader.SetRainAndSnowColor(ref this.RainColor, ref this.SnowColor));
			if (value != null && Vector2.DistanceSquared(value.Value, vector) <= 1f)
			{
				return;
			}
			this.m_lastShaftsUpdatePositions[camera.GameWidget] = new Vector2?(vector);
			this.m_toRemove.Clear();
			foreach (PrecipitationShaftParticleSystem value2 in activeShafts.Values)
			{
				if (MathUtils.Sqr((float)value2.Point.X + 0.5f - vector.X) + MathUtils.Sqr((float)value2.Point.Y + 0.5f - vector.Y) > (float)num2 + 1f)
				{
					this.m_toRemove.Add(value2);
				}
			}
			foreach (PrecipitationShaftParticleSystem item in this.m_toRemove)
			{
				if (this.m_subsystemParticles.ContainsParticleSystem(item))
				{
					this.m_subsystemParticles.RemoveParticleSystem(item);
				}
				activeShafts.Remove(item.Point);
			}
			for (int i = point.X - num; i <= point.X + num; i++)
			{
				for (int j = point.Y - num; j <= point.Y + num; j++)
				{
					if (MathUtils.Sqr((float)i + 0.5f - vector.X) + MathUtils.Sqr((float)j + 0.5f - vector.Y) <= (float)num2)
					{
						Point2 point2 = new Point2(i, j);
						if (!activeShafts.ContainsKey(point2))
						{
							PrecipitationShaftParticleSystem precipitationShaftParticleSystem = new PrecipitationShaftParticleSystem(camera.GameWidget, this, this.m_random, point2, this.GetPrecipitationShaftInfo(point2.X, point2.Y).Type);
							this.m_subsystemParticles.AddParticleSystem(precipitationShaftParticleSystem);
							activeShafts.Add(point2, precipitationShaftParticleSystem);
						}
					}
				}
			}
		}

		// Token: 0x06001075 RID: 4213 RVA: 0x000A3104 File Offset: 0x000A1304
		public void UpdateFogNet(float dt)
		{
			this.FogSeed = MathUtils.Hash((int)MathUtils.Remainder(this.m_fogStartTime, 1000000.0));
			if (!this.m_subsystemGameInfo.WorldSettings.AreWeatherEffectsEnabled)
			{
				this.FogIntensity = 0f;
				return;
			}
			if (this.IsFogStarted)
			{
				this.FogIntensity = MathUtils.Saturate(this.FogIntensity + dt / this.m_fogRampTime);
				this.FogProgress += dt / (float)(this.m_fogEndTime - this.m_fogStartTime);
				return;
			}
			this.FogIntensity = MathUtils.Saturate(this.FogIntensity - dt / this.m_fogRampTime);
		}

		// Token: 0x06001076 RID: 4214 RVA: 0x000A31AC File Offset: 0x000A13AC
		public void UpdateFog(float dt)
		{
			if (this.m_subsystemGameInfo.TotalElapsedGameTime > this.m_fogEndTime)
			{
				float num = (this.m_subsystemSeasons.Season == Season.Autumn || this.m_subsystemSeasons.Season == Season.Winter) ? 1.75f : 1f;
				if (this.m_fogEndTime == 0.0 && this.m_subsystemGameInfo.WorldSettings.StartingPositionMode == StartingPositionMode.Hard)
				{
					this.m_fogStartTime = this.m_subsystemGameInfo.TotalElapsedGameTime + (double)(60f * this.m_random.Float(1f, 10f) / num);
				}
				else
				{
					this.m_fogStartTime = this.m_subsystemGameInfo.TotalElapsedGameTime + (double)(60f * this.m_random.Float(10f, 40f) / num);
				}
				this.m_fogEndTime = this.m_fogStartTime + (double)(60f * this.m_random.Float(4f, 8f) * num);
				this.m_fogRampTime = this.m_random.Float(20f, 40f);
				this.FogProgress = 0f;
				CommonLib.Net.QueuePackage(new SubsystemWeatherPackage(this.m_fogStartTime, this.m_fogRampTime, this.m_fogEndTime));
			}
			this.FogSeed = MathUtils.Hash((int)MathUtils.Remainder(this.m_fogStartTime, 1000000.0));
			if (!this.m_subsystemGameInfo.WorldSettings.AreWeatherEffectsEnabled)
			{
				this.FogIntensity = 0f;
				return;
			}
			if (this.IsFogStarted)
			{
				this.FogIntensity = MathUtils.Saturate(this.FogIntensity + dt / this.m_fogRampTime);
				this.FogProgress += dt / (float)(this.m_fogEndTime - this.m_fogStartTime);
				return;
			}
			this.FogIntensity = MathUtils.Saturate(this.FogIntensity - dt / this.m_fogRampTime);
		}

		// Token: 0x06001077 RID: 4215 RVA: 0x000A3388 File Offset: 0x000A1588
		public void Update(float dt)
		{
			if (this.m_subsystemGameInfo.TotalElapsedGameTime > this.m_precipitationEndTime && CommonLib.WorkType != WorkType.Client)
			{
				if (this.m_precipitationEndTime == 0.0)
				{
					if (this.m_subsystemGameInfo.WorldSettings.StartingPositionMode == StartingPositionMode.Hard)
					{
						this.m_precipitationStartTime = this.m_subsystemGameInfo.TotalElapsedGameTime + (double)(60f * this.m_random.Float(2f, 3f));
						this.m_lightningIntensity = this.m_random.Float(0.5f, 1f);
					}
					else
					{
						this.m_precipitationStartTime = this.m_subsystemGameInfo.TotalElapsedGameTime + (double)(60f * this.m_random.Float(3f, 6f));
						this.m_lightningIntensity = this.m_random.Float(0.33f, 0.66f);
					}
				}
				else
				{
					this.m_precipitationStartTime = this.m_subsystemGameInfo.TotalElapsedGameTime + (double)(60f * this.m_random.Float(5f, 45f));
					this.m_lightningIntensity = ((this.m_random.Float(0f, 1f) < 0.5f) ? this.m_random.Float(0.33f, 1f) : 0f);
				}
				this.m_precipitationEndTime = this.m_precipitationStartTime + (double)(60f * this.m_random.Float(3f, 6f));
				CommonLib.Net.QueuePackage(new SubsystemWeatherPackage(this.m_precipitationStartTime, this.m_precipitationEndTime, this.m_lightningIntensity));
			}
			float num = (float)MathUtils.Max(0.0, MathUtils.Min(this.m_subsystemGameInfo.TotalElapsedGameTime - this.m_precipitationStartTime, this.m_precipitationEndTime - this.m_subsystemGameInfo.TotalElapsedGameTime));
			this.PrecipitationIntensity = (this.m_subsystemGameInfo.WorldSettings.AreWeatherEffectsEnabled ? MathUtils.Saturate(num * 0.04f) : 0f);
			if (this.PrecipitationIntensity == 1f && this.SubsystemTime.PeriodicGameTimeEvent(1.0, 0.0))
			{
				TerrainChunk[] allocatedChunks = this.SubsystemTerrain.Terrain.AllocatedChunks;
				for (int i = 0; i < allocatedChunks.Length; i++)
				{
					TerrainChunk terrainChunk = allocatedChunks[this.m_random.Int(0, allocatedChunks.Length - 1)];
					if (terrainChunk.State >= TerrainChunkState.InvalidVertices1 && this.m_random.Bool(this.m_lightningIntensity * 0.0002f))
					{
						int num2 = terrainChunk.Origin.X + this.m_random.Int(0, 15);
						int num3 = terrainChunk.Origin.Y + this.m_random.Int(0, 15);
						Vector3? vector = null;
						for (int j = num2 - 8; j < num2 + 8; j++)
						{
							for (int k = num3 - 8; k < num3 + 8; k++)
							{
								int topHeight = this.SubsystemTerrain.Terrain.GetTopHeight(j, k);
								if (vector == null || (float)topHeight > vector.Value.Y)
								{
									vector = new Vector3?(new Vector3((float)j, (float)topHeight, (float)k));
								}
							}
						}
						if (vector != null)
						{
							this.SubsystemSky.MakeLightningStrike(vector.Value);
							return;
						}
					}
				}
			}
			if (Time.PeriodicEvent(0.5, 0.0))
			{
				float num4 = 0f;
				if (this.PrecipitationIntensity > 0f)
				{
					float num5 = 0f;
					foreach (Vector3 listenerPosition in this.m_subsystemAudio.ListenerPositions)
					{
						int num6 = Terrain.ToCell(listenerPosition.X) - 5;
						int num7 = Terrain.ToCell(listenerPosition.Z) - 5;
						int num8 = Terrain.ToCell(listenerPosition.X) + 5;
						int num9 = Terrain.ToCell(listenerPosition.Z) + 5;
						Vector3 vector2 = default(Vector3);
						for (int l = num6; l <= num8; l++)
						{
							for (int m = num7; m <= num9; m++)
							{
								PrecipitationShaftInfo precipitationShaftInfo = this.GetPrecipitationShaftInfo(l, m);
								if (precipitationShaftInfo.Type == PrecipitationType.Rain && precipitationShaftInfo.Intensity > 0f)
								{
									vector2.X = (float)l + 0.5f;
									vector2.Y = MathUtils.Max((float)precipitationShaftInfo.YLimit, listenerPosition.Y);
									vector2.Z = (float)m + 0.5f;
									float num10 = vector2.X - listenerPosition.X;
									float num11 = 8f * (vector2.Y - listenerPosition.Y);
									float num12 = vector2.Z - listenerPosition.Z;
									float distance = MathUtils.Sqrt(num10 * num10 + num11 * num11 + num12 * num12);
									num5 += this.m_subsystemAudio.CalculateVolume(distance, 1.5f, 2f) * precipitationShaftInfo.Intensity;
								}
							}
						}
					}
					num4 = MathUtils.Max(num4, num5);
				}
				this.m_targetRainSoundVolume = MathUtils.Saturate(1.5f * num4 / this.m_rainVolumeFactor);
			}
			this.m_rainSound.Volume = MathUtils.Saturate(MathUtils.Lerp(this.m_rainSound.Volume, SettingsManager.SoundsVolume * this.m_targetRainSoundVolume, 5f * dt));
			if (this.m_rainSound.Volume > AudioManager.MinAudibleVolume)
			{
				this.m_rainSound.Play();
			}
			else
			{
				this.m_rainSound.Pause();
			}
			if (CommonLib.WorkType == WorkType.Client)
			{
				this.UpdateFogNet(dt);
				return;
			}
			this.UpdateFog(dt);
		}

		// Token: 0x06001078 RID: 4216 RVA: 0x000A3970 File Offset: 0x000A1B70
		public override void Load(ValuesDictionary valuesDictionary)
		{
			this.m_subsystemGameInfo = base.Project.FindSubsystem<SubsystemGameInfo>(true);
			this.SubsystemTerrain = base.Project.FindSubsystem<SubsystemTerrain>(true);
			this.m_subsystemBlocksScanner = base.Project.FindSubsystem<SubsystemBlocksScanner>(true);
			this.SubsystemSky = base.Project.FindSubsystem<SubsystemSky>(true);
			this.m_subsystemParticles = base.Project.FindSubsystem<SubsystemParticles>(true);
			this.SubsystemTime = base.Project.FindSubsystem<SubsystemTime>(true);
			this.m_subsystemAudio = base.Project.FindSubsystem<SubsystemAudio>(true);
			this.m_precipitationStartTime = valuesDictionary.GetValue<double>("WeatherStartTime");
			this.m_precipitationEndTime = valuesDictionary.GetValue<double>("WeatherEndTime");
			this.m_lightningIntensity = valuesDictionary.GetValue<float>("LightningIntensity");
			this.m_subsystemSeasons = base.Project.FindSubsystem<SubsystemSeasons>(true);
			this.m_precipitationRampTime = valuesDictionary.GetValue<float>("WeatherRampTime", 25f);
			this.m_fogStartTime = valuesDictionary.GetValue<double>("FogStartTime");
			this.m_fogEndTime = valuesDictionary.GetValue<double>("FogEndTime");
			this.m_fogRampTime = valuesDictionary.GetValue<float>("FogRampTime", 25f);
			this.FogIntensity = valuesDictionary.GetValue<float>("FogIntensity", 0f);
			this.FogProgress = valuesDictionary.GetValue<float>("FogProgress", 0f);
			this.m_rainSound = this.m_subsystemAudio.CreateSound("Audio/Rain");
			this.m_rainSound.IsLooped = true;
			this.m_rainSound.Volume = 0f;
			this.RainSplashParticleSystem = new RainSplashParticleSystem();
			this.m_subsystemParticles.AddParticleSystem(this.RainSplashParticleSystem);
			this.SnowSplashParticleSystem = new SnowSplashParticleSystem();
			this.m_subsystemParticles.AddParticleSystem(this.SnowSplashParticleSystem);
			this.PrecipitationIntensity = valuesDictionary.GetValue<float>("PrecipitationIntensity", 0f);
			this.m_rainVolumeFactor = 0f;
			for (int i = -7; i <= 7; i++)
			{
				for (int j = -7; j <= 7; j++)
				{
					float distance = MathUtils.Sqrt((float)(i * i + j * j));
					this.m_rainVolumeFactor += this.m_subsystemAudio.CalculateVolume(distance, 1f, 2f);
				}
			}
			this.m_subsystemBlocksScanner.ScanningChunkCompleted += delegate(TerrainChunk chunk)
			{
				if (this.m_subsystemGameInfo.WorldSettings.EnvironmentBehaviorMode == EnvironmentBehaviorMode.Living)
				{
					this.FreezeThawAndDepositSnow(chunk, 0.66f, 0.66f, false);
				}
			};
			this.SubsystemTerrain.TerrainUpdater.ChunkInitialized += delegate(TerrainChunk chunk)
			{
				if (this.m_subsystemGameInfo.WorldSettings.EnvironmentBehaviorMode == EnvironmentBehaviorMode.Living)
				{
					this.FreezeThawAndDepositSnow(chunk, 1f, 1f, this.m_subsystemGameInfo.WorldSettings.AreWeatherEffectsEnabled);
					this.FreezeThawAndDepositSnow(chunk, 0.66f, 0.66f, this.m_subsystemGameInfo.WorldSettings.AreWeatherEffectsEnabled);
				}
			};
		}

		// Token: 0x06001079 RID: 4217 RVA: 0x000A3BC4 File Offset: 0x000A1DC4
		public override void Save(ValuesDictionary valuesDictionary)
		{
			valuesDictionary.SetValue<double>("WeatherStartTime", this.m_precipitationStartTime);
			valuesDictionary.SetValue<double>("WeatherEndTime", this.m_precipitationEndTime);
			valuesDictionary.SetValue<float>("LightningIntensity", this.m_lightningIntensity);
			valuesDictionary.SetValue<float>("WeatherIntensity", this.PrecipitationIntensity);
			valuesDictionary.SetValue<float>("WeatherRampTime", this.m_precipitationRampTime);
			valuesDictionary.SetValue<double>("FogStartTime", this.m_fogStartTime);
			valuesDictionary.SetValue<double>("FogEndTime", this.m_fogEndTime);
			valuesDictionary.SetValue<float>("FogRampTime", this.m_fogRampTime);
			valuesDictionary.SetValue<float>("FogIntensity", this.FogIntensity);
			valuesDictionary.SetValue<float>("FogProgress", this.FogProgress);
		}

		// Token: 0x0600107A RID: 4218 RVA: 0x000A3C7C File Offset: 0x000A1E7C
		public Dictionary<Point2, PrecipitationShaftParticleSystem> GetActiveShafts(GameWidget gameWidget)
		{
			Dictionary<Point2, PrecipitationShaftParticleSystem> value;
			if (!this.m_activeShafts.TryGetValue(gameWidget, out value))
			{
				value = new Dictionary<Point2, PrecipitationShaftParticleSystem>();
				this.m_activeShafts.Add(gameWidget, value);
			}
			return value;
		}

		// Token: 0x0600107B RID: 4219 RVA: 0x000A3CB0 File Offset: 0x000A1EB0
		public void FreezeThawAndDepositSnow(TerrainChunk chunk, float freezeProbability, float thawProbability, bool forceDepositSnow)
		{
			if (this.m_shuffledOrder == null)
			{
				this.m_shuffledOrder = Enumerable.Range(0, 256).ToArray<int>();
			}
			this.m_shuffledOrder.RandomShuffle((int i) => this.m_random.Int(i));
			Terrain terrain = this.SubsystemTerrain.Terrain;
			for (int j = 0; j < this.m_shuffledOrder.Length; j++)
			{
				int num = this.m_shuffledOrder[j] & 15;
				int num2 = this.m_shuffledOrder[j] >> 4;
				int num3 = chunk.GetTopHeightFast(num, num2);
				int cellValueFast = chunk.GetCellValueFast(num, num3, num2);
				int num4 = Terrain.ExtractContents(cellValueFast);
				int num5 = chunk.Origin.X + num;
				int num6 = num3;
				int num7 = chunk.Origin.Y + num2;
				PrecipitationShaftInfo precipitationShaftInfo = this.GetPrecipitationShaftInfo(num5, num7);
				if (precipitationShaftInfo.Type == PrecipitationType.Snow)
				{
					if (this.m_random.Bool(freezeProbability))
					{
						if (num4 == 18 && this.SubsystemTerrain.TerrainContentsGenerator.CalculateOceanShoreDistance((float)num5, (float)num7) > -35f)
						{
							int cellContents = terrain.GetCellContents(num5 + 1, num6, num7);
							int cellContents2 = terrain.GetCellContents(num5 - 1, num6, num7);
							int cellContents3 = terrain.GetCellContents(num5, num6, num7 - 1);
							int cellContents4 = terrain.GetCellContents(num5, num6, num7 + 1);
							bool num8 = BlocksManager.FluidBlocks[cellContents] == null && cellContents != 0;
							bool flag = BlocksManager.FluidBlocks[cellContents2] == null && cellContents2 != 0;
							bool flag2 = BlocksManager.FluidBlocks[cellContents3] == null && cellContents3 != 0;
							bool flag3 = BlocksManager.FluidBlocks[cellContents4] == null && cellContents4 != 0;
							if (num8 || flag || flag2 || flag3)
							{
								this.SubsystemTerrain.ChangeCell(num5, num6, num7, Terrain.MakeBlockValue(62), true, null);
							}
						}
						else if ((forceDepositSnow || precipitationShaftInfo.Intensity > 0.5f) && num6 + 1 < 255)
						{
							if (SubsystemSnowBlockBehavior.CanSupportSnow(cellValueFast))
							{
								if (num4 != 62 || SubsystemWeather.ShaftHasSnowOnIce(num5, num7))
								{
									this.SubsystemTerrain.ChangeCell(num5, num6 + 1, num7, Terrain.MakeBlockValue(61), true, null);
								}
							}
							else if (SubsystemSnowBlockBehavior.CanBeReplacedBySnow(cellValueFast))
							{
								this.SubsystemTerrain.ChangeCell(num5, num6, num7, Terrain.MakeBlockValue(61), true, null);
							}
						}
					}
				}
				else if (this.m_random.Bool(thawProbability))
				{
					while (num6 > 0)
					{
						if (num4 != 61)
						{
							if (num4 != 62)
							{
								break;
							}
							this.SubsystemTerrain.DestroyCell(0, num5, num6, num7, 0, false, true, null);
						}
						else
						{
							this.SubsystemTerrain.DestroyCell(0, num5, num6, num7, 0, true, true, null);
						}
						num3--;
						num6--;
						cellValueFast = chunk.GetCellValueFast(num, num3, num2);
						num4 = Terrain.ExtractContents(cellValueFast);
					}
				}
			}
		}

		// Token: 0x040009BC RID: 2492
		public SubsystemGameInfo m_subsystemGameInfo;

		// Token: 0x040009BD RID: 2493
		public SubsystemBlocksScanner m_subsystemBlocksScanner;

		// Token: 0x040009BE RID: 2494
		public SubsystemParticles m_subsystemParticles;

		// Token: 0x040009BF RID: 2495
		public SubsystemAudio m_subsystemAudio;

		// Token: 0x040009C0 RID: 2496
		public Game.Random m_random = new Game.Random();

		// Token: 0x040009C1 RID: 2497
		public Dictionary<GameWidget, Dictionary<Point2, PrecipitationShaftParticleSystem>> m_activeShafts = new Dictionary<GameWidget, Dictionary<Point2, PrecipitationShaftParticleSystem>>();

		// Token: 0x040009C2 RID: 2498
		public List<PrecipitationShaftParticleSystem> m_toRemove = new List<PrecipitationShaftParticleSystem>();

		// Token: 0x040009C3 RID: 2499
		public Dictionary<GameWidget, Vector2?> m_lastShaftsUpdatePositions = new Dictionary<GameWidget, Vector2?>();

		// Token: 0x040009C4 RID: 2500
		public float m_targetRainSoundVolume;

		// Token: 0x040009C5 RID: 2501
		public double m_precipitationStartTime;

		// Token: 0x040009C6 RID: 2502
		public double m_precipitationEndTime;

		// Token: 0x040009C7 RID: 2503
		public SubsystemSeasons m_subsystemSeasons;

		// Token: 0x040009C8 RID: 2504
		public float m_lightningIntensity;

		// Token: 0x040009C9 RID: 2505
		public const int m_rainSoundRadius = 7;

		// Token: 0x040009CA RID: 2506
		public float m_rainVolumeFactor;

		// Token: 0x040009CB RID: 2507
		public Sound m_rainSound;

		// Token: 0x040009CC RID: 2508
		public float m_precipitationRampTime;

		// Token: 0x040009CD RID: 2509
		public double m_fogStartTime;

		// Token: 0x040009CE RID: 2510
		public double m_fogEndTime;

		// Token: 0x040009CF RID: 2511
		public float m_fogRampTime;

		// Token: 0x040009D0 RID: 2512
		public int[] m_shuffledOrder;

		// Token: 0x040009D5 RID: 2517
		public static int[] m_drawOrders = new int[]
		{
			50
		};

		// Token: 0x040009DB RID: 2523
		public Color RainColor;

		// Token: 0x040009DC RID: 2524
		public Color SnowColor;
	}
}
