using System;
using System.Xml;
using Engine;
using TemplatesDatabase;

namespace Game
{
	// Token: 0x020003B0 RID: 944
	public class WorldSettings
	{
		// Token: 0x06001F06 RID: 7942 RVA: 0x00119FDC File Offset: 0x001181DC
		public void ResetOptionsForNonCreativeMode()
		{
			if (this.TerrainGenerationMode == TerrainGenerationMode.FlatContinent)
			{
				this.TerrainGenerationMode = TerrainGenerationMode.Continent;
			}
			if (this.TerrainGenerationMode == TerrainGenerationMode.FlatIsland)
			{
				this.TerrainGenerationMode = TerrainGenerationMode.Island;
			}
			this.EnvironmentBehaviorMode = EnvironmentBehaviorMode.Living;
			this.TimeOfDayMode = TimeOfDayMode.Changing;
			this.AreWeatherEffectsEnabled = true;
			this.IsAdventureRespawnAllowed = true;
			this.AreAdventureSurvivalMechanicsEnabled = true;
			this.TerrainLevel = 64;
			this.ShoreRoughness = 0.5f;
			this.TerrainBlockIndex = 8;
		}

		// Token: 0x06001F07 RID: 7943 RVA: 0x0011A048 File Offset: 0x00118248
		public void ResetOptionsForNonCreativeMode(WorldSettings originalWorldSettings)
		{
			if (this.TerrainGenerationMode == TerrainGenerationMode.FlatContinent)
			{
				this.TerrainGenerationMode = TerrainGenerationMode.Continent;
			}
			if (this.TerrainGenerationMode == TerrainGenerationMode.FlatIsland)
			{
				this.TerrainGenerationMode = TerrainGenerationMode.Island;
			}
			this.EnvironmentBehaviorMode = EnvironmentBehaviorMode.Living;
			this.TimeOfDayMode = TimeOfDayMode.Changing;
			this.AreWeatherEffectsEnabled = true;
			this.IsAdventureRespawnAllowed = true;
			this.AreAdventureSurvivalMechanicsEnabled = true;
			this.TerrainLevel = 64;
			this.ShoreRoughness = 0.5f;
			this.TerrainBlockIndex = 8;
			if (originalWorldSettings != null)
			{
				this.AreSeasonsChanging = originalWorldSettings.AreSeasonsChanging;
				this.YearDays = originalWorldSettings.YearDays;
				this.TimeOfYear = originalWorldSettings.TimeOfYear;
			}
		}

		// Token: 0x06001F08 RID: 7944 RVA: 0x0011A0DC File Offset: 0x001182DC
		public void Load(ValuesDictionary valuesDictionary)
		{
			this.Name = valuesDictionary.GetValue<string>("WorldName");
			this.OriginalSerializationVersion = valuesDictionary.GetValue<string>("OriginalSerializationVersion", string.Empty);
			this.Seed = valuesDictionary.GetValue<string>("WorldSeedString", string.Empty);
			this.GameMode = valuesDictionary.GetValue<GameMode>("GameMode", GameMode.Challenging);
			this.EnvironmentBehaviorMode = valuesDictionary.GetValue<EnvironmentBehaviorMode>("EnvironmentBehaviorMode", EnvironmentBehaviorMode.Living);
			this.TimeOfDayMode = valuesDictionary.GetValue<TimeOfDayMode>("TimeOfDayMode", TimeOfDayMode.Changing);
			this.AreSeasonsChanging = valuesDictionary.GetValue<bool>("AreSeasonsChanging", true);
			this.YearDays = valuesDictionary.GetValue<float>("YearDays", 24f);
			this.TimeOfYear = valuesDictionary.GetValue<float>("TimeOfYear", SubsystemSeasons.MidSummer);
			this.StartingPositionMode = valuesDictionary.GetValue<StartingPositionMode>("StartingPositionMode", StartingPositionMode.Easy);
			this.AreWeatherEffectsEnabled = valuesDictionary.GetValue<bool>("AreWeatherEffectsEnabled", true);
			this.IsAdventureRespawnAllowed = valuesDictionary.GetValue<bool>("IsAdventureRespawnAllowed", true);
			this.AreAdventureSurvivalMechanicsEnabled = valuesDictionary.GetValue<bool>("AreAdventureSurvivalMechanicsEnabled", true);
			this.AreSupernaturalCreaturesEnabled = valuesDictionary.GetValue<bool>("AreSupernaturalCreaturesEnabled", true);
			this.IsFriendlyFireEnabled = valuesDictionary.GetValue<bool>("IsFriendlyFireEnabled", true);
			this.TerrainGenerationMode = valuesDictionary.GetValue<TerrainGenerationMode>("TerrainGenerationMode", TerrainGenerationMode.Continent);
			this.IslandSize = valuesDictionary.GetValue<Vector2>("IslandSize", new Vector2(200f, 200f));
			this.TerrainLevel = valuesDictionary.GetValue<int>("TerrainLevel", 64);
			this.Password = valuesDictionary.GetValue<string>("Password", string.Empty);
			this.ShoreRoughness = valuesDictionary.GetValue<float>("ShoreRoughness", 0f);
			this.KeywordBlocking = valuesDictionary.GetValue<string>("KeywordBlocking", string.Empty);
			this.KeywordBlocking = XmlConvert.DecodeName(this.KeywordBlocking);
			this.DaySpeed = valuesDictionary.GetValue<float>("DaySpeed", 1f);
			this.RecoverFator = valuesDictionary.GetValue<float>("RecoverFator", 1f);
			this.TerrainBlockIndex = valuesDictionary.GetValue<int>("TerrainBlockIndex", 8);
			this.TerrainOceanBlockIndex = valuesDictionary.GetValue<int>("TerrainOceanBlockIndex", 18);
			this.TemperatureOffset = valuesDictionary.GetValue<float>("TemperatureOffset", 0f);
			this.HumidityOffset = valuesDictionary.GetValue<float>("HumidityOffset", 0f);
			this.SeaLevelOffset = valuesDictionary.GetValue<int>("SeaLevelOffset", 0);
			this.BiomeSize = valuesDictionary.GetValue<float>("BiomeSize", 1f);
			this.RunServer = valuesDictionary.GetValue<bool>("RunServer", false);
			this.IsNeedCommunityLogin = valuesDictionary.GetValue<bool>("IsNeedCommunityLogin", true);
			this.MaxOnlinePlayerCount = valuesDictionary.GetValue<ushort>("MaxOnlinePlayerCount", this.MaxOnlinePlayerCount);
			this.BlocksTextureName = valuesDictionary.GetValue<string>("BlockTextureName", string.Empty);
			this.DisableBlocks = valuesDictionary.GetValue<string>("DisableBlocks", this.DisableBlocks);
			this.Palette = new WorldPalette(valuesDictionary.GetValue<ValuesDictionary>("Palette", new ValuesDictionary()));
			this.RandomSpawnPosition = valuesDictionary.GetValue<bool>("RandomSpawnPosition", this.RandomSpawnPosition);
		}

		// Token: 0x06001F09 RID: 7945 RVA: 0x0011A3E0 File Offset: 0x001185E0
		public bool IsBlockDiable(int v)
		{
			string[] arr = this.DisableBlocks.Split(new char[]
			{
				';'
			});
			foreach (string item in arr)
			{
				if (!string.IsNullOrEmpty(item))
				{
					string craftId;
					int? Data;
					CraftingRecipesManager.DecodeIngredient(item, out craftId, out Data);
					Block[] blocks = BlocksManager.FindBlocksByCraftingId(craftId);
					foreach (Block b in blocks)
					{
						int vv = Terrain.MakeBlockValue(b.BlockIndex, 0, (Data != null) ? Data.Value : 0);
						if (v == vv)
						{
							return true;
						}
					}
				}
			}
			return false;
		}

		// Token: 0x06001F0A RID: 7946 RVA: 0x0011A47C File Offset: 0x0011867C
		public void Save(ValuesDictionary valuesDictionary, bool liveModifiableParametersOnly)
		{
			valuesDictionary.SetValue<string>("WorldName", this.Name);
			valuesDictionary.SetValue<string>("OriginalSerializationVersion", this.OriginalSerializationVersion);
			valuesDictionary.SetValue<GameMode>("GameMode", this.GameMode);
			valuesDictionary.SetValue<EnvironmentBehaviorMode>("EnvironmentBehaviorMode", this.EnvironmentBehaviorMode);
			valuesDictionary.SetValue<TimeOfDayMode>("TimeOfDayMode", this.TimeOfDayMode);
			valuesDictionary.SetValue<bool>("AreSeasonsChanging", this.AreSeasonsChanging);
			valuesDictionary.SetValue<float>("YearDays", this.YearDays);
			valuesDictionary.SetValue<float>("TimeOfYear", this.TimeOfYear);
			valuesDictionary.SetValue<float>("RecoverFator", this.RecoverFator);
			valuesDictionary.SetValue<float>("DaySpeed", this.DaySpeed);
			valuesDictionary.SetValue<bool>("AreWeatherEffectsEnabled", this.AreWeatherEffectsEnabled);
			valuesDictionary.SetValue<bool>("IsAdventureRespawnAllowed", this.IsAdventureRespawnAllowed);
			valuesDictionary.SetValue<bool>("AreAdventureSurvivalMechanicsEnabled", this.AreAdventureSurvivalMechanicsEnabled);
			valuesDictionary.SetValue<bool>("AreSupernaturalCreaturesEnabled", this.AreSupernaturalCreaturesEnabled);
			valuesDictionary.SetValue<bool>("IsFriendlyFireEnabled", this.IsFriendlyFireEnabled);
			valuesDictionary.SetValue<string>("Password", this.Password);
			valuesDictionary.SetValue<bool>("RunServer", this.RunServer);
			valuesDictionary.SetValue<string>("KeywordBlocking", XmlConvert.EncodeName(this.KeywordBlocking));
			valuesDictionary.SetValue<bool>("IsNeedCommunityLogin", this.IsNeedCommunityLogin);
			if (!liveModifiableParametersOnly)
			{
				valuesDictionary.SetValue<string>("WorldSeedString", this.Seed);
				valuesDictionary.SetValue<TerrainGenerationMode>("TerrainGenerationMode", this.TerrainGenerationMode);
				valuesDictionary.SetValue<Vector2>("IslandSize", this.IslandSize);
				valuesDictionary.SetValue<int>("TerrainLevel", this.TerrainLevel);
				valuesDictionary.SetValue<float>("ShoreRoughness", this.ShoreRoughness);
				valuesDictionary.SetValue<int>("TerrainBlockIndex", this.TerrainBlockIndex);
				valuesDictionary.SetValue<int>("TerrainOceanBlockIndex", this.TerrainOceanBlockIndex);
				valuesDictionary.SetValue<float>("TemperatureOffset", this.TemperatureOffset);
				valuesDictionary.SetValue<float>("HumidityOffset", this.HumidityOffset);
				valuesDictionary.SetValue<int>("SeaLevelOffset", this.SeaLevelOffset);
				valuesDictionary.SetValue<float>("BiomeSize", this.BiomeSize);
				valuesDictionary.SetValue<StartingPositionMode>("StartingPositionMode", this.StartingPositionMode);
			}
			valuesDictionary.SetValue<string>("BlockTextureName", this.BlocksTextureName);
			valuesDictionary.SetValue<ValuesDictionary>("Palette", this.Palette.Save());
			valuesDictionary.SetValue<ushort>("MaxOnlinePlayerCount", this.MaxOnlinePlayerCount);
			valuesDictionary.SetValue<string>("DisableBlocks", this.DisableBlocks);
			valuesDictionary.SetValue<bool>("RandomSpawnPosition", this.RandomSpawnPosition);
		}

		// Token: 0x0400159C RID: 5532
		public string Name = string.Empty;

		// Token: 0x0400159D RID: 5533
		public string OriginalSerializationVersion = string.Empty;

		// Token: 0x0400159E RID: 5534
		public string Seed = string.Empty;

		// Token: 0x0400159F RID: 5535
		public GameMode GameMode = GameMode.Survival;

		// Token: 0x040015A0 RID: 5536
		public EnvironmentBehaviorMode EnvironmentBehaviorMode;

		// Token: 0x040015A1 RID: 5537
		public TimeOfDayMode TimeOfDayMode;

		// Token: 0x040015A2 RID: 5538
		public bool AreSeasonsChanging = true;

		// Token: 0x040015A3 RID: 5539
		public float YearDays = 24f;

		// Token: 0x040015A4 RID: 5540
		public float TimeOfYear = SubsystemSeasons.MidSummer;

		// Token: 0x040015A5 RID: 5541
		public ushort MaxOnlinePlayerCount = 20;

		// Token: 0x040015A6 RID: 5542
		public StartingPositionMode StartingPositionMode;

		// Token: 0x040015A7 RID: 5543
		public bool AreWeatherEffectsEnabled = true;

		// Token: 0x040015A8 RID: 5544
		public bool IsAdventureRespawnAllowed = true;

		// Token: 0x040015A9 RID: 5545
		public bool AreAdventureSurvivalMechanicsEnabled = true;

		// Token: 0x040015AA RID: 5546
		public bool AreSupernaturalCreaturesEnabled = true;

		// Token: 0x040015AB RID: 5547
		public bool IsFriendlyFireEnabled = true;

		// Token: 0x040015AC RID: 5548
		public bool IsNeedCommunityLogin;

		// Token: 0x040015AD RID: 5549
		public TerrainGenerationMode TerrainGenerationMode;

		// Token: 0x040015AE RID: 5550
		public Vector2 IslandSize = new Vector2(400f, 400f);

		// Token: 0x040015AF RID: 5551
		public float BiomeSize = 1f;

		// Token: 0x040015B0 RID: 5552
		public int TerrainLevel = 64;

		// Token: 0x040015B1 RID: 5553
		public float ShoreRoughness = 0.5f;

		// Token: 0x040015B2 RID: 5554
		public int TerrainBlockIndex = 8;

		// Token: 0x040015B3 RID: 5555
		public int TerrainOceanBlockIndex = 18;

		// Token: 0x040015B4 RID: 5556
		public float TemperatureOffset;

		// Token: 0x040015B5 RID: 5557
		public float HumidityOffset;

		// Token: 0x040015B6 RID: 5558
		public int SeaLevelOffset;

		// Token: 0x040015B7 RID: 5559
		public string Password = string.Empty;

		// Token: 0x040015B8 RID: 5560
		public string BlocksTextureName = string.Empty;

		// Token: 0x040015B9 RID: 5561
		public bool RunServer;

		// Token: 0x040015BA RID: 5562
		public WorldPalette Palette = new WorldPalette();

		// Token: 0x040015BB RID: 5563
		public float DaySpeed = 1f;

		// Token: 0x040015BC RID: 5564
		public float RecoverFator = 1f;

		// Token: 0x040015BD RID: 5565
		public string DisableBlocks = string.Empty;

		// Token: 0x040015BE RID: 5566
		public string KeywordBlocking = string.Empty;

		// Token: 0x040015BF RID: 5567
		public bool RandomSpawnPosition;
	}
}
