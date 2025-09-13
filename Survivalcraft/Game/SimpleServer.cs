using System;

namespace Game
{
	// Token: 0x02000162 RID: 354
	public class SimpleServer
	{
		// Token: 0x17000020 RID: 32
		// (get) Token: 0x0600075A RID: 1882 RVA: 0x0002D1A5 File Offset: 0x0002B3A5
		// (set) Token: 0x0600075B RID: 1883 RVA: 0x0002D1AD File Offset: 0x0002B3AD
		public string Name { get; set; }

		// Token: 0x17000021 RID: 33
		// (get) Token: 0x0600075C RID: 1884 RVA: 0x0002D1B6 File Offset: 0x0002B3B6
		// (set) Token: 0x0600075D RID: 1885 RVA: 0x0002D1BE File Offset: 0x0002B3BE
		public string Address { get; set; }

		// Token: 0x17000022 RID: 34
		// (get) Token: 0x0600075E RID: 1886 RVA: 0x0002D1C7 File Offset: 0x0002B3C7
		// (set) Token: 0x0600075F RID: 1887 RVA: 0x0002D1CF File Offset: 0x0002B3CF
		public ServerState State { get; set; }

		// Token: 0x17000023 RID: 35
		// (get) Token: 0x06000760 RID: 1888 RVA: 0x0002D1D8 File Offset: 0x0002B3D8
		// (set) Token: 0x06000761 RID: 1889 RVA: 0x0002D1E0 File Offset: 0x0002B3E0
		public string Version { get; set; } = "";

		// Token: 0x17000024 RID: 36
		// (get) Token: 0x06000762 RID: 1890 RVA: 0x0002D1E9 File Offset: 0x0002B3E9
		// (set) Token: 0x06000763 RID: 1891 RVA: 0x0002D1F1 File Offset: 0x0002B3F1
		public ushort PlayerCount { get; set; }

		// Token: 0x17000025 RID: 37
		// (get) Token: 0x06000764 RID: 1892 RVA: 0x0002D1FA File Offset: 0x0002B3FA
		// (set) Token: 0x06000765 RID: 1893 RVA: 0x0002D202 File Offset: 0x0002B402
		public ushort MaxPlayerCount { get; set; }

		// Token: 0x17000026 RID: 38
		// (get) Token: 0x06000766 RID: 1894 RVA: 0x0002D20B File Offset: 0x0002B40B
		// (set) Token: 0x06000767 RID: 1895 RVA: 0x0002D213 File Offset: 0x0002B413
		public GameMode GameMode { get; set; } = GameMode.Survival;

		// Token: 0x17000027 RID: 39
		// (get) Token: 0x06000768 RID: 1896 RVA: 0x0002D21C File Offset: 0x0002B41C
		// (set) Token: 0x06000769 RID: 1897 RVA: 0x0002D224 File Offset: 0x0002B424
		public float TimeOfDay { get; set; } = 0.5f;

		// Token: 0x17000028 RID: 40
		// (get) Token: 0x0600076A RID: 1898 RVA: 0x0002D22D File Offset: 0x0002B42D
		// (set) Token: 0x0600076B RID: 1899 RVA: 0x0002D235 File Offset: 0x0002B435
		public Season Season { get; set; }

		// Token: 0x17000029 RID: 41
		// (get) Token: 0x0600076C RID: 1900 RVA: 0x0002D23E File Offset: 0x0002B43E
		// (set) Token: 0x0600076D RID: 1901 RVA: 0x0002D246 File Offset: 0x0002B446
		public float TimeOfSeason { get; set; } = 0.5f;

		// Token: 0x1700002A RID: 42
		// (get) Token: 0x0600076E RID: 1902 RVA: 0x0002D24F File Offset: 0x0002B44F
		// (set) Token: 0x0600076F RID: 1903 RVA: 0x0002D257 File Offset: 0x0002B457
		public bool IsNeedLoginCommunity { get; set; }

		// Token: 0x1700002B RID: 43
		// (get) Token: 0x06000770 RID: 1904 RVA: 0x0002D260 File Offset: 0x0002B460
		// (set) Token: 0x06000771 RID: 1905 RVA: 0x0002D268 File Offset: 0x0002B468
		public bool HasPassword { get; set; }

		// Token: 0x1700002C RID: 44
		// (get) Token: 0x06000772 RID: 1906 RVA: 0x0002D271 File Offset: 0x0002B471
		// (set) Token: 0x06000773 RID: 1907 RVA: 0x0002D279 File Offset: 0x0002B479
		public long Ping { get; set; }

		// Token: 0x1700002D RID: 45
		// (get) Token: 0x06000774 RID: 1908 RVA: 0x0002D282 File Offset: 0x0002B482
		// (set) Token: 0x06000775 RID: 1909 RVA: 0x0002D28A File Offset: 0x0002B48A
		public bool IsFavorite { get; set; }

		// Token: 0x1700002E RID: 46
		// (get) Token: 0x06000776 RID: 1910 RVA: 0x0002D293 File Offset: 0x0002B493
		// (set) Token: 0x06000777 RID: 1911 RVA: 0x0002D29B File Offset: 0x0002B49B
		public bool IsLocalDiscovered { get; set; }

		// Token: 0x1700002F RID: 47
		// (get) Token: 0x06000778 RID: 1912 RVA: 0x0002D2A4 File Offset: 0x0002B4A4
		// (set) Token: 0x06000779 RID: 1913 RVA: 0x0002D2AC File Offset: 0x0002B4AC
		public bool IsCloudServer { get; set; }

		// Token: 0x0600077A RID: 1914 RVA: 0x0002D2B5 File Offset: 0x0002B4B5
		public override string ToString()
		{
			return this.Name;
		}

		// Token: 0x0600077B RID: 1915 RVA: 0x0002D2BD File Offset: 0x0002B4BD
		public static SimpleServer Create(string name, string address, bool isFavorite = false)
		{
			return new SimpleServer
			{
				Name = name,
				Address = address,
				State = ServerState.Unknown,
				IsFavorite = isFavorite
			};
		}

		// Token: 0x0600077C RID: 1916 RVA: 0x0002D2E0 File Offset: 0x0002B4E0
		public void ResetState()
		{
			this.State = ServerState.Unknown;
			this.Ping = 0L;
			this.PlayerCount = 0;
			this.MaxPlayerCount = 0;
			this.Version = "";
			this.HasPassword = false;
			this.IsNeedLoginCommunity = false;
		}

		// Token: 0x0600077D RID: 1917 RVA: 0x0002D318 File Offset: 0x0002B518
		public bool HasSameAddress(string address)
		{
			return this.Address.Equals(address, StringComparison.OrdinalIgnoreCase);
		}

		// Token: 0x0600077E RID: 1918 RVA: 0x0002D327 File Offset: 0x0002B527
		public bool HasSameAddress(SimpleServer other)
		{
			return other != null && this.HasSameAddress(other.Address);
		}
	}
}
