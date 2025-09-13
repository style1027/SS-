using System;

namespace Game.NetWork.Packages
{
	// Token: 0x02000486 RID: 1158
	public class SubsystemSeasonPackage : IPackage
	{
		// Token: 0x170006EA RID: 1770
		// (get) Token: 0x06002877 RID: 10359 RVA: 0x0014DF8F File Offset: 0x0014C18F
		public byte ID
		{
			get
			{
				return 38;
			}
		}

		// Token: 0x170006EB RID: 1771
		// (get) Token: 0x06002878 RID: 10360 RVA: 0x0014DF93 File Offset: 0x0014C193
		// (set) Token: 0x06002879 RID: 10361 RVA: 0x0014DF9B File Offset: 0x0014C19B
		public Client To { get; set; }

		// Token: 0x170006EC RID: 1772
		// (get) Token: 0x0600287A RID: 10362 RVA: 0x0014DFA4 File Offset: 0x0014C1A4
		// (set) Token: 0x0600287B RID: 10363 RVA: 0x0014DFAC File Offset: 0x0014C1AC
		public Client Except { get; set; }

		// Token: 0x170006ED RID: 1773
		// (get) Token: 0x0600287C RID: 10364 RVA: 0x0014DFB5 File Offset: 0x0014C1B5
		// (set) Token: 0x0600287D RID: 10365 RVA: 0x0014DFBD File Offset: 0x0014C1BD
		public Client From { get; set; }

		// Token: 0x170006EE RID: 1774
		// (get) Token: 0x0600287E RID: 10366 RVA: 0x0014DFC6 File Offset: 0x0014C1C6
		public ClientState MinNeedState
		{
			get
			{
				return ClientState.ProjectLoaded;
			}
		}

		// Token: 0x170006EF RID: 1775
		// (get) Token: 0x0600287F RID: 10367 RVA: 0x0014DFC9 File Offset: 0x0014C1C9
		// (set) Token: 0x06002880 RID: 10368 RVA: 0x0014DFD1 File Offset: 0x0014C1D1
		public Season SeasonNet { get; set; }

		// Token: 0x170006F0 RID: 1776
		// (get) Token: 0x06002881 RID: 10369 RVA: 0x0014DFDA File Offset: 0x0014C1DA
		// (set) Token: 0x06002882 RID: 10370 RVA: 0x0014DFE2 File Offset: 0x0014C1E2
		public float TimeOfSeasonNet { get; set; }

		// Token: 0x06002883 RID: 10371 RVA: 0x0014DFEB File Offset: 0x0014C1EB
		public SubsystemSeasonPackage()
		{
		}

		// Token: 0x06002884 RID: 10372 RVA: 0x0014DFF3 File Offset: 0x0014C1F3
		public SubsystemSeasonPackage(int seasonIndex, float timeofseason)
		{
			this.SeasonIndexNet = seasonIndex;
			this.TimeOfSeasonNet = timeofseason;
		}

		// Token: 0x06002885 RID: 10373 RVA: 0x0014E009 File Offset: 0x0014C209
		public void WriteData(PackageStreamWriter writer)
		{
			writer.Write(this.SeasonIndexNet);
			writer.Write(this.TimeOfSeasonNet);
		}

		// Token: 0x06002886 RID: 10374 RVA: 0x0014E023 File Offset: 0x0014C223
		public void ReadData(PackageStreamReader reader)
		{
			this.SeasonIndexNet = reader.ReadInt32();
			this.TimeOfSeasonNet = reader.ReadSingle();
		}

		// Token: 0x06002887 RID: 10375 RVA: 0x0014E040 File Offset: 0x0014C240
		public void Handle(ProjectNet projectNet, NetNode netNode, bool isServer)
		{
			SubsystemSeasons weather = projectNet.FindSubsystem<SubsystemSeasons>();
			weather.Season = (Season)this.SeasonIndexNet;
			weather.TimeOfSeason = this.TimeOfSeasonNet;
		}

		// Token: 0x04001ABF RID: 6847
		public int SeasonIndexNet;
	}
}
