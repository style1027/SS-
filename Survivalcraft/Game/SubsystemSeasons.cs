using System;
using Engine;
using Engine.Graphics;
using Engine.Media;
using Game.NetWork;
using Game.NetWork.Packages;
using GameEntitySystem;
using TemplatesDatabase;

namespace Game
{
	// Token: 0x02000177 RID: 375
	public class SubsystemSeasons : Subsystem, IUpdateable
	{
		// Token: 0x17000041 RID: 65
		// (get) Token: 0x0600082F RID: 2095 RVA: 0x00031993 File Offset: 0x0002FB93
		// (set) Token: 0x06000830 RID: 2096 RVA: 0x0003199B File Offset: 0x0002FB9B
		public Season Season { get; set; }

		// Token: 0x17000042 RID: 66
		// (get) Token: 0x06000831 RID: 2097 RVA: 0x000319A4 File Offset: 0x0002FBA4
		// (set) Token: 0x06000832 RID: 2098 RVA: 0x000319AC File Offset: 0x0002FBAC
		public float TimeOfSeason { get; set; }

		// Token: 0x17000043 RID: 67
		// (get) Token: 0x06000833 RID: 2099 RVA: 0x000319B5 File Offset: 0x0002FBB5
		public UpdateOrder UpdateOrder
		{
			get
			{
				return UpdateOrder.Default;
			}
		}

		// Token: 0x06000834 RID: 2100 RVA: 0x000319B8 File Offset: 0x0002FBB8
		public static string GetTimeOfYearName(float timeOfYear)
		{
			Season season;
			float timeOfSeason;
			SubsystemSeasons.TimeOfYearToSeason(timeOfYear, out season, out timeOfSeason);
			int num;
			if (timeOfSeason < 0.25f)
			{
				num = 0;
			}
			else if (timeOfSeason >= 0.75f)
			{
				num = 2;
			}
			else
			{
				num = 1;
			}
			return LanguageControl.Get("SubsystemSeasons", (int)(season * Season.Spring + num));
		}

		// Token: 0x06000835 RID: 2101 RVA: 0x000319F8 File Offset: 0x0002FBF8
		public static Color GetTimeOfYearColor(float timeOfYear)
		{
			if (SubsystemSeasons.m_seasonsGradient == null)
			{
				SubsystemSeasons.m_seasonsGradient = (Image)ContentManager.Get<Texture2D>("Textures/Gui/SeasonsSlider", null).Tag;
			}
			int x = (int)MathUtils.Clamp(MathUtils.Round(timeOfYear * (float)SubsystemSeasons.m_seasonsGradient.Width), 0f, (float)(SubsystemSeasons.m_seasonsGradient.Width - 1));
			return SubsystemSeasons.m_seasonsGradient.GetPixel(x, 0);
		}

		// Token: 0x06000836 RID: 2102 RVA: 0x00031A5D File Offset: 0x0002FC5D
		public override void Load(ValuesDictionary valuesDictionary)
		{
			this.m_subsystemGameInfo = base.Project.FindSubsystem<SubsystemGameInfo>(true);
		}

		// Token: 0x06000837 RID: 2103 RVA: 0x00031A74 File Offset: 0x0002FC74
		public void Update(float dt)
		{
			if (CommonLib.WorkType == WorkType.Client)
			{
				return;
			}
			Season season;
			float timeOfSeason;
			SubsystemSeasons.TimeOfYearToSeason(this.m_subsystemGameInfo.WorldSettings.TimeOfYear, out season, out timeOfSeason);
			this.Season = season;
			this.TimeOfSeason = timeOfSeason;
			this.seasonIndex = (int)this.Season;
			if (Time.PeriodicEvent(10.0, 0.0) && CommonLib.WorkType == WorkType.Server)
			{
				CommonLib.Net.QueuePackage(new SubsystemSeasonPackage(this.seasonIndex, this.TimeOfSeason));
			}
		}

		// Token: 0x06000838 RID: 2104 RVA: 0x00031AFC File Offset: 0x0002FCFC
		private static void TimeOfYearToSeason(float timeOfYear, out Season season, out float timeOfSeason)
		{
			if (IntervalUtils.IsBetween(timeOfYear, SubsystemSeasons.SummerStart, SubsystemSeasons.AutumnStart))
			{
				season = Season.Summer;
				timeOfSeason = IntervalUtils.Interval(SubsystemSeasons.SummerStart, timeOfYear) / IntervalUtils.Interval(SubsystemSeasons.SummerStart, SubsystemSeasons.AutumnStart);
				return;
			}
			if (IntervalUtils.IsBetween(timeOfYear, SubsystemSeasons.AutumnStart, SubsystemSeasons.WinterStart))
			{
				season = Season.Autumn;
				timeOfSeason = IntervalUtils.Interval(SubsystemSeasons.AutumnStart, timeOfYear) / IntervalUtils.Interval(SubsystemSeasons.AutumnStart, SubsystemSeasons.WinterStart);
				return;
			}
			if (IntervalUtils.IsBetween(timeOfYear, SubsystemSeasons.WinterStart, SubsystemSeasons.SpringStart))
			{
				season = Season.Winter;
				timeOfSeason = IntervalUtils.Interval(SubsystemSeasons.WinterStart, timeOfYear) / IntervalUtils.Interval(SubsystemSeasons.WinterStart, SubsystemSeasons.SpringStart);
				return;
			}
			season = Season.Spring;
			timeOfSeason = IntervalUtils.Interval(SubsystemSeasons.SpringStart, timeOfYear) / IntervalUtils.Interval(SubsystemSeasons.SpringStart, SubsystemSeasons.SummerStart);
		}

		// Token: 0x040003E6 RID: 998
		public SubsystemGameInfo m_subsystemGameInfo;

		// Token: 0x040003E7 RID: 999
		private static Image m_seasonsGradient;

		// Token: 0x040003E8 RID: 1000
		public static readonly float SummerStart = 0f;

		// Token: 0x040003E9 RID: 1001
		public static readonly float AutumnStart = 0.25f;

		// Token: 0x040003EA RID: 1002
		public static readonly float WinterStart = 0.5f;

		// Token: 0x040003EB RID: 1003
		public static readonly float SpringStart = 0.75f;

		// Token: 0x040003EC RID: 1004
		public static readonly float MidSummer = IntervalUtils.Midpoint(SubsystemSeasons.SummerStart, SubsystemSeasons.AutumnStart, 0.5f);

		// Token: 0x040003ED RID: 1005
		public static readonly float MidAutumn = IntervalUtils.Midpoint(SubsystemSeasons.AutumnStart, SubsystemSeasons.WinterStart, 0.5f);

		// Token: 0x040003EE RID: 1006
		public static readonly float MidWinter = IntervalUtils.Midpoint(SubsystemSeasons.WinterStart, SubsystemSeasons.SpringStart, 0.5f);

		// Token: 0x040003EF RID: 1007
		public static readonly float MidSpring = IntervalUtils.Midpoint(SubsystemSeasons.SpringStart, SubsystemSeasons.SummerStart, 0.5f);

		// Token: 0x040003F1 RID: 1009
		public int seasonIndex;

		// Token: 0x040003F3 RID: 1011
		public const string fName = "SubsystemSeasons";
	}
}
