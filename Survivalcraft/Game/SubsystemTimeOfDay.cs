using System;
using Engine;
using GameEntitySystem;
using TemplatesDatabase;

namespace Game
{
	// Token: 0x02000205 RID: 517
	public class SubsystemTimeOfDay : Subsystem
	{
		// Token: 0x1700010C RID: 268
		// (get) Token: 0x0600100A RID: 4106 RVA: 0x000A07D3 File Offset: 0x0009E9D3
		// (set) Token: 0x0600100B RID: 4107 RVA: 0x000A07DB File Offset: 0x0009E9DB
		public float DawnStart { get; private set; }

		// Token: 0x1700010D RID: 269
		// (get) Token: 0x0600100C RID: 4108 RVA: 0x000A07E4 File Offset: 0x0009E9E4
		// (set) Token: 0x0600100D RID: 4109 RVA: 0x000A07EC File Offset: 0x0009E9EC
		public float DayStart { get; private set; }

		// Token: 0x1700010E RID: 270
		// (get) Token: 0x0600100E RID: 4110 RVA: 0x000A07F5 File Offset: 0x0009E9F5
		// (set) Token: 0x0600100F RID: 4111 RVA: 0x000A07FD File Offset: 0x0009E9FD
		public float DuskStart { get; private set; }

		// Token: 0x1700010F RID: 271
		// (get) Token: 0x06001010 RID: 4112 RVA: 0x000A0806 File Offset: 0x0009EA06
		// (set) Token: 0x06001011 RID: 4113 RVA: 0x000A080E File Offset: 0x0009EA0E
		public float NightStart { get; private set; }

		// Token: 0x17000110 RID: 272
		// (get) Token: 0x06001012 RID: 4114 RVA: 0x000A0817 File Offset: 0x0009EA17
		public float DayInterval
		{
			get
			{
				return IntervalUtils.Interval(this.DayStart, this.DuskStart);
			}
		}

		// Token: 0x17000111 RID: 273
		// (get) Token: 0x06001013 RID: 4115 RVA: 0x000A082A File Offset: 0x0009EA2A
		public float DuskInterval
		{
			get
			{
				return IntervalUtils.Interval(this.DuskStart, this.NightStart);
			}
		}

		// Token: 0x17000112 RID: 274
		// (get) Token: 0x06001014 RID: 4116 RVA: 0x000A083D File Offset: 0x0009EA3D
		public float NightInterval
		{
			get
			{
				return IntervalUtils.Interval(this.NightStart, this.DawnStart);
			}
		}

		// Token: 0x17000113 RID: 275
		// (get) Token: 0x06001015 RID: 4117 RVA: 0x000A0850 File Offset: 0x0009EA50
		public float DawnInterval
		{
			get
			{
				return IntervalUtils.Interval(this.DawnStart, this.DayStart);
			}
		}

		// Token: 0x17000114 RID: 276
		// (get) Token: 0x06001016 RID: 4118 RVA: 0x000A0863 File Offset: 0x0009EA63
		public float Midday
		{
			get
			{
				return IntervalUtils.Midpoint(this.DayStart, this.DuskStart, 0.5f);
			}
		}

		// Token: 0x17000115 RID: 277
		// (get) Token: 0x06001017 RID: 4119 RVA: 0x000A087B File Offset: 0x0009EA7B
		public float Middusk
		{
			get
			{
				return IntervalUtils.Midpoint(this.DuskStart, this.NightStart, 0.5f);
			}
		}

		// Token: 0x17000116 RID: 278
		// (get) Token: 0x06001018 RID: 4120 RVA: 0x000A0893 File Offset: 0x0009EA93
		public float Midnight
		{
			get
			{
				return IntervalUtils.Midpoint(this.NightStart, this.DawnStart, 0.5f);
			}
		}

		// Token: 0x17000117 RID: 279
		// (get) Token: 0x06001019 RID: 4121 RVA: 0x000A08AB File Offset: 0x0009EAAB
		public float Middawn
		{
			get
			{
				return IntervalUtils.Midpoint(this.DawnStart, this.DayStart, 0.5f);
			}
		}

		// Token: 0x17000118 RID: 280
		// (get) Token: 0x0600101A RID: 4122 RVA: 0x000A08C4 File Offset: 0x0009EAC4
		public float TimeOfDay
		{
			get
			{
				if (!this.TimeOfDayEnabled)
				{
					return this.SunsetOffset;
				}
				switch (this.m_subsystemGameInfo.WorldSettings.TimeOfDayMode)
				{
				case TimeOfDayMode.Changing:
					return this.CalculateTimeOfDay();
				case TimeOfDayMode.Day:
					return this.DayOffset;
				case TimeOfDayMode.Night:
					return this.NightOffset;
				case TimeOfDayMode.Sunrise:
					return this.SunriseOffset;
				case TimeOfDayMode.Sunset:
					return this.SunsetOffset;
				default:
					return this.SunsetOffset;
				}
			}
		}

		// Token: 0x17000119 RID: 281
		// (get) Token: 0x0600101B RID: 4123 RVA: 0x000A0936 File Offset: 0x0009EB36
		public double Day
		{
			get
			{
				return this.CalculateDay(this.m_subsystemGameInfo.TotalElapsedGameTime);
			}
		}

		// Token: 0x1700011A RID: 282
		// (get) Token: 0x0600101C RID: 4124 RVA: 0x000A0949 File Offset: 0x0009EB49
		// (set) Token: 0x0600101D RID: 4125 RVA: 0x000A0951 File Offset: 0x0009EB51
		public double TimeOfDayOffset { get; set; }

		// Token: 0x0600101E RID: 4126 RVA: 0x000A095C File Offset: 0x0009EB5C
		public static string GetTimeOfDayText(float timeOfDay)
		{
			if (timeOfDay >= 0f && timeOfDay < 0.25f)
			{
				return LanguageControl.Get(ComponentGui.fName, 18);
			}
			if (timeOfDay >= 0.25f && timeOfDay < 0.5f)
			{
				return LanguageControl.Get(ComponentGui.fName, 15);
			}
			if (timeOfDay >= 0.5f && timeOfDay < 0.75f)
			{
				return LanguageControl.Get(ComponentGui.fName, 16);
			}
			return LanguageControl.Get(ComponentGui.fName, 17);
		}

		// Token: 0x0600101F RID: 4127 RVA: 0x000A09CC File Offset: 0x0009EBCC
		public double CalculateDay(double totalElapsedGameTime)
		{
			return (totalElapsedGameTime + (this.TimeOfDayOffset + this.OffsetFix) * (double)this.DayDuration) / (double)this.DayDuration;
		}

		// Token: 0x06001020 RID: 4128 RVA: 0x000A09F0 File Offset: 0x0009EBF0
		public float CalculateTimeOfDay(double totalElapsedGameTime)
		{
			double num = this.CalculateDay(totalElapsedGameTime);
			return (float)(num - MathUtils.Floor(num));
		}

		// Token: 0x06001021 RID: 4129 RVA: 0x000A0A0E File Offset: 0x0009EC0E
		public float CalculateTimeOfDay()
		{
			return (float)MathUtils.Remainder(this.m_subsystemGameInfo.TotalElapsedGameTime + (this.TimeOfDayOffset + this.OffsetFix) * (double)this.DayDuration, (double)this.DayDuration) / this.DayDuration;
		}

		// Token: 0x06001022 RID: 4130 RVA: 0x000A0A48 File Offset: 0x0009EC48
		public override void Load(ValuesDictionary valuesDictionary)
		{
			this.m_subsystemGameInfo = base.Project.FindSubsystem<SubsystemGameInfo>(true);
			this.TimeOfDayOffset = valuesDictionary.GetValue<double>("TimeOfDayOffset");
			this.DayDuration *= this.m_subsystemGameInfo.WorldSettings.DaySpeed;
			this.m_subsystemSeasons = base.Project.FindSubsystem<SubsystemSeasons>(true);
			this.UpdateStarts();
		}

		// Token: 0x06001023 RID: 4131 RVA: 0x000A0AAD File Offset: 0x0009ECAD
		public override void Save(ValuesDictionary valuesDictionary)
		{
			valuesDictionary.SetValue<double>("TimeOfDayOffset", this.TimeOfDayOffset);
		}

		// Token: 0x06001024 RID: 4132 RVA: 0x000A0AC0 File Offset: 0x0009ECC0
		public virtual void UpdateStarts()
		{
			float num = IntervalUtils.Midpoint(SubsystemSeasons.SummerStart, SubsystemSeasons.AutumnStart, 0.5f);
			float num2 = MathUtils.Remainder(this.m_subsystemGameInfo.WorldSettings.TimeOfYear - num, 1f);
			float num3 = MathUtils.Lerp(0.2f, 0.4f, 0.5f + 0.5f * MathUtils.Cos(6.2831855f * num2));
			float num4 = 0.4f;
			float num5 = (1f - (num3 + num4)) / 2f;
			this.DayStart = 0.3f;
			this.DawnStart = IntervalUtils.Add(this.DayStart, 0f - num5);
			this.DuskStart = IntervalUtils.Add(this.DayStart, num3);
			this.NightStart = IntervalUtils.Add(this.DuskStart, num5);
		}

		// Token: 0x040009A0 RID: 2464
		public SubsystemGameInfo m_subsystemGameInfo;

		// Token: 0x040009A1 RID: 2465
		public bool TimeOfDayEnabled = true;

		// Token: 0x040009A2 RID: 2466
		private float DayDuration = 1200f;

		// Token: 0x040009A3 RID: 2467
		private double OffsetFix = 0.30000001192092896;

		// Token: 0x040009A4 RID: 2468
		public float SunriseOffset = 0.25f;

		// Token: 0x040009A5 RID: 2469
		public float DayOffset = 0.5f;

		// Token: 0x040009A6 RID: 2470
		public float SunsetOffset = 0.75f;

		// Token: 0x040009A7 RID: 2471
		public float NightOffset = 1f;

		// Token: 0x040009AD RID: 2477
		public SubsystemSeasons m_subsystemSeasons;
	}
}
