using System;
using System.Collections.Generic;
using System.Globalization;
using System.Reflection;
using System.Text;
using Engine;
using TemplatesDatabase;

namespace Game
{
	// Token: 0x02000326 RID: 806
	public class PlayerStats
	{
		// Token: 0x1700037E RID: 894
		// (get) Token: 0x06001ADC RID: 6876 RVA: 0x000F80C8 File Offset: 0x000F62C8
		public IEnumerable<FieldInfo> Stats
		{
			get
			{
				return new PlayerStats.<get_Stats>d__40(-2);
			}
		}

		// Token: 0x1700037F RID: 895
		// (get) Token: 0x06001ADD RID: 6877 RVA: 0x000F80DE File Offset: 0x000F62DE
		public ReadOnlyList<PlayerStats.DeathRecord> DeathRecords
		{
			get
			{
				return new ReadOnlyList<PlayerStats.DeathRecord>(this.m_deathRecords);
			}
		}

		// Token: 0x06001ADE RID: 6878 RVA: 0x000F80EB File Offset: 0x000F62EB
		public void AddDeathRecord(PlayerStats.DeathRecord deathRecord)
		{
			this.m_deathRecords.Add(deathRecord);
		}

		// Token: 0x06001ADF RID: 6879 RVA: 0x000F80FC File Offset: 0x000F62FC
		public void Load(ValuesDictionary valuesDictionary)
		{
			this.DeathRecordsString = string.Empty;
			this.m_deathRecords.Clear();
			foreach (FieldInfo stat in this.Stats)
			{
				if (valuesDictionary.ContainsKey(stat.Name))
				{
					object value = valuesDictionary.GetValue<object>(stat.Name);
					stat.SetValue(this, value);
				}
			}
			if (!string.IsNullOrEmpty(this.DeathRecordsString))
			{
				string[] array = this.DeathRecordsString.Split(new char[]
				{
					';'
				}, StringSplitOptions.RemoveEmptyEntries);
				foreach (string s in array)
				{
					PlayerStats.DeathRecord item = default(PlayerStats.DeathRecord);
					item.Load(s);
					this.m_deathRecords.Add(item);
				}
			}
		}

		// Token: 0x06001AE0 RID: 6880 RVA: 0x000F81DC File Offset: 0x000F63DC
		public void Save(ValuesDictionary valuesDictionary)
		{
			StringBuilder stringBuilder = new StringBuilder();
			foreach (PlayerStats.DeathRecord deathRecord in this.m_deathRecords)
			{
				stringBuilder.Append(deathRecord.Save());
				stringBuilder.Append(';');
			}
			this.DeathRecordsString = stringBuilder.ToString();
			foreach (FieldInfo stat in this.Stats)
			{
				object value = stat.GetValue(this);
				valuesDictionary.SetValue<object>(stat.Name, value);
			}
		}

		// Token: 0x04001288 RID: 4744
		public List<PlayerStats.DeathRecord> m_deathRecords = new List<PlayerStats.DeathRecord>();

		// Token: 0x04001289 RID: 4745
		[PlayerStats.StatAttribute]
		public double DistanceTravelled;

		// Token: 0x0400128A RID: 4746
		[PlayerStats.StatAttribute]
		public double DistanceWalked;

		// Token: 0x0400128B RID: 4747
		[PlayerStats.StatAttribute]
		public double DistanceFallen;

		// Token: 0x0400128C RID: 4748
		[PlayerStats.StatAttribute]
		public double DistanceClimbed;

		// Token: 0x0400128D RID: 4749
		[PlayerStats.StatAttribute]
		public double DistanceFlown;

		// Token: 0x0400128E RID: 4750
		[PlayerStats.StatAttribute]
		public double DistanceSwam;

		// Token: 0x0400128F RID: 4751
		[PlayerStats.StatAttribute]
		public double DistanceRidden;

		// Token: 0x04001290 RID: 4752
		[PlayerStats.StatAttribute]
		public double LowestAltitude = 2147483647.0;

		// Token: 0x04001291 RID: 4753
		[PlayerStats.StatAttribute]
		public double HighestAltitude = -2147483648.0;

		// Token: 0x04001292 RID: 4754
		[PlayerStats.StatAttribute]
		public double DeepestDive;

		// Token: 0x04001293 RID: 4755
		[PlayerStats.StatAttribute]
		public long Jumps;

		// Token: 0x04001294 RID: 4756
		[PlayerStats.StatAttribute]
		public long BlocksDug;

		// Token: 0x04001295 RID: 4757
		[PlayerStats.StatAttribute]
		public long BlocksPlaced;

		// Token: 0x04001296 RID: 4758
		[PlayerStats.StatAttribute]
		public long BlocksInteracted;

		// Token: 0x04001297 RID: 4759
		[PlayerStats.StatAttribute]
		public long PlayerKills;

		// Token: 0x04001298 RID: 4760
		[PlayerStats.StatAttribute]
		public long LandCreatureKills;

		// Token: 0x04001299 RID: 4761
		[PlayerStats.StatAttribute]
		public long WaterCreatureKills;

		// Token: 0x0400129A RID: 4762
		[PlayerStats.StatAttribute]
		public long AirCreatureKills;

		// Token: 0x0400129B RID: 4763
		[PlayerStats.StatAttribute]
		public long MeleeAttacks;

		// Token: 0x0400129C RID: 4764
		[PlayerStats.StatAttribute]
		public long MeleeHits;

		// Token: 0x0400129D RID: 4765
		[PlayerStats.StatAttribute]
		public long RangedAttacks;

		// Token: 0x0400129E RID: 4766
		[PlayerStats.StatAttribute]
		public long RangedHits;

		// Token: 0x0400129F RID: 4767
		[PlayerStats.StatAttribute]
		public long HitsReceived;

		// Token: 0x040012A0 RID: 4768
		[PlayerStats.StatAttribute]
		public long StruckByLightning;

		// Token: 0x040012A1 RID: 4769
		[PlayerStats.StatAttribute]
		public double TotalHealthLost;

		// Token: 0x040012A2 RID: 4770
		[PlayerStats.StatAttribute]
		public long FoodItemsEaten;

		// Token: 0x040012A3 RID: 4771
		[PlayerStats.StatAttribute]
		public long TimesWasSick;

		// Token: 0x040012A4 RID: 4772
		[PlayerStats.StatAttribute]
		public long TimesHadFlu;

		// Token: 0x040012A5 RID: 4773
		[PlayerStats.StatAttribute]
		public long TimesPuked;

		// Token: 0x040012A6 RID: 4774
		[PlayerStats.StatAttribute]
		public long TimesWentToSleep;

		// Token: 0x040012A7 RID: 4775
		[PlayerStats.StatAttribute]
		public double TimeSlept;

		// Token: 0x040012A8 RID: 4776
		[PlayerStats.StatAttribute]
		public long ItemsCrafted;

		// Token: 0x040012A9 RID: 4777
		[PlayerStats.StatAttribute]
		public long FurnitureItemsMade;

		// Token: 0x040012AA RID: 4778
		[PlayerStats.StatAttribute]
		public GameMode EasiestModeUsed;

		// Token: 0x040012AB RID: 4779
		[PlayerStats.StatAttribute]
		public float HighestLevel;

		// Token: 0x040012AC RID: 4780
		[PlayerStats.StatAttribute]
		public string DeathRecordsString;

		// Token: 0x020006B4 RID: 1716
		public class StatAttribute : Attribute
		{
		}

		// Token: 0x020006B5 RID: 1717
		public struct DeathRecord
		{
			// Token: 0x0600301A RID: 12314 RVA: 0x001660FC File Offset: 0x001642FC
			public void Load(string s)
			{
				string[] array = s.Split(new char[]
				{
					','
				}, StringSplitOptions.RemoveEmptyEntries);
				if (array.Length != 5)
				{
					throw new InvalidOperationException("Invalid death record.");
				}
				this.Day = double.Parse(array[0], CultureInfo.InvariantCulture);
				this.Location.X = float.Parse(array[1], CultureInfo.InvariantCulture);
				this.Location.Y = float.Parse(array[2], CultureInfo.InvariantCulture);
				this.Location.Z = float.Parse(array[3], CultureInfo.InvariantCulture);
				this.Cause = array[4];
			}

			// Token: 0x0600301B RID: 12315 RVA: 0x00166194 File Offset: 0x00164394
			public string Save()
			{
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.Append(this.Day.ToString("R", CultureInfo.InvariantCulture));
				stringBuilder.Append(',');
				stringBuilder.Append(this.Location.X.ToString("R", CultureInfo.InvariantCulture));
				stringBuilder.Append(',');
				stringBuilder.Append(this.Location.Y.ToString("R", CultureInfo.InvariantCulture));
				stringBuilder.Append(',');
				stringBuilder.Append(this.Location.Z.ToString("R", CultureInfo.InvariantCulture));
				stringBuilder.Append(',');
				stringBuilder.Append(this.Cause);
				return stringBuilder.ToString();
			}

			// Token: 0x04002275 RID: 8821
			public double Day;

			// Token: 0x04002276 RID: 8822
			public Vector3 Location;

			// Token: 0x04002277 RID: 8823
			public string Cause;
		}
	}
}
