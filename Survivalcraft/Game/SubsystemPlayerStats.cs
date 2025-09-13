using System;
using System.Collections.Generic;
using System.Globalization;
using GameEntitySystem;
using TemplatesDatabase;

namespace Game
{
	// Token: 0x020001F1 RID: 497
	public class SubsystemPlayerStats : Subsystem
	{
		// Token: 0x06000F0F RID: 3855 RVA: 0x00096608 File Offset: 0x00094808
		public PlayerStats GetPlayerStats(int playerIndex)
		{
			PlayerStats value;
			if (!this.m_playerStats.TryGetValue(playerIndex, out value))
			{
				value = new PlayerStats();
				this.m_playerStats.Add(playerIndex, value);
			}
			return value;
		}

		// Token: 0x06000F10 RID: 3856 RVA: 0x0009663C File Offset: 0x0009483C
		public override void Load(ValuesDictionary valuesDictionary)
		{
			foreach (KeyValuePair<string, object> item in valuesDictionary.GetValue<ValuesDictionary>("Stats"))
			{
				PlayerStats playerStats = new PlayerStats();
				playerStats.Load((ValuesDictionary)item.Value);
				this.m_playerStats.Add(int.Parse(item.Key, CultureInfo.InvariantCulture), playerStats);
			}
		}

		// Token: 0x06000F11 RID: 3857 RVA: 0x000966BC File Offset: 0x000948BC
		public override void Save(ValuesDictionary valuesDictionary)
		{
			ValuesDictionary valuesDictionary2 = new ValuesDictionary();
			valuesDictionary.SetValue<ValuesDictionary>("Stats", valuesDictionary2);
			foreach (KeyValuePair<int, PlayerStats> playerStat in this.m_playerStats)
			{
				ValuesDictionary valuesDictionary3 = new ValuesDictionary();
				valuesDictionary2.SetValue<ValuesDictionary>(playerStat.Key.ToString(CultureInfo.InvariantCulture), valuesDictionary3);
				playerStat.Value.Save(valuesDictionary3);
			}
		}

		// Token: 0x040008DE RID: 2270
		public Dictionary<int, PlayerStats> m_playerStats = new Dictionary<int, PlayerStats>();
	}
}
