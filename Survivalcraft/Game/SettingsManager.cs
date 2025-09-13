using System;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Xml.Linq;
using Engine;
using Engine.Audio;
using Engine.Serialization;
using XmlUtilities;

namespace Game
{
	// Token: 0x02000345 RID: 837
	public static class SettingsManager
	{
		// Token: 0x1700038F RID: 911
		// (get) Token: 0x06001B72 RID: 7026 RVA: 0x000FCA44 File Offset: 0x000FAC44
		// (set) Token: 0x06001B73 RID: 7027 RVA: 0x000FCA4B File Offset: 0x000FAC4B
		public static bool UsePrimaryMemoryBank { get; set; }

		// Token: 0x17000390 RID: 912
		// (get) Token: 0x06001B74 RID: 7028 RVA: 0x000FCA53 File Offset: 0x000FAC53
		// (set) Token: 0x06001B75 RID: 7029 RVA: 0x000FCA5A File Offset: 0x000FAC5A
		public static bool AllowInitialIntro { get; set; }

		// Token: 0x17000391 RID: 913
		// (get) Token: 0x06001B76 RID: 7030 RVA: 0x000FCA62 File Offset: 0x000FAC62
		// (set) Token: 0x06001B77 RID: 7031 RVA: 0x000FCA69 File Offset: 0x000FAC69
		public static int ServerPort { get; set; }

		// Token: 0x17000392 RID: 914
		// (get) Token: 0x06001B78 RID: 7032 RVA: 0x000FCA71 File Offset: 0x000FAC71
		// (set) Token: 0x06001B79 RID: 7033 RVA: 0x000FCA78 File Offset: 0x000FAC78
		public static int BroadcastPort { get; set; }

		// Token: 0x17000393 RID: 915
		// (get) Token: 0x06001B7A RID: 7034 RVA: 0x000FCA80 File Offset: 0x000FAC80
		// (set) Token: 0x06001B7B RID: 7035 RVA: 0x000FCA87 File Offset: 0x000FAC87
		public static bool DeleteWorldNeedToText { get; set; }

		// Token: 0x06001B7C RID: 7036 RVA: 0x000FCA90 File Offset: 0x000FAC90
		public static void SetOnlineAccessToken(string newToken)
		{
			if (SettingsManager.LastAccessTokenChangeTime == DateTime.MinValue || (DateTime.Now - SettingsManager.LastAccessTokenChangeTime).TotalMinutes >= 10.0)
			{
				SettingsManager.OnlineAccessToken = newToken;
				SettingsManager.LastAccessTokenChangeTime = DateTime.Now;
				SettingsManager.SaveSettings();
				return;
			}
			throw new InvalidOperationException("您需要等待10分钟后才能再次修改ID。");
		}

		// Token: 0x17000394 RID: 916
		// (get) Token: 0x06001B7D RID: 7037 RVA: 0x000FCAF0 File Offset: 0x000FACF0
		// (set) Token: 0x06001B7E RID: 7038 RVA: 0x000FCAF7 File Offset: 0x000FACF7
		public static float SoundsVolume
		{
			get
			{
				return SettingsManager.m_soundsVolume;
			}
			set
			{
				SettingsManager.m_soundsVolume = MathUtils.Saturate(value);
			}
		}

		// Token: 0x17000395 RID: 917
		// (get) Token: 0x06001B7F RID: 7039 RVA: 0x000FCB04 File Offset: 0x000FAD04
		// (set) Token: 0x06001B80 RID: 7040 RVA: 0x000FCB0B File Offset: 0x000FAD0B
		public static float MusicVolume
		{
			get
			{
				return SettingsManager.m_musicVolume;
			}
			set
			{
				SettingsManager.m_musicVolume = MathUtils.Saturate(value);
			}
		}

		// Token: 0x17000396 RID: 918
		// (get) Token: 0x06001B81 RID: 7041 RVA: 0x000FCB18 File Offset: 0x000FAD18
		// (set) Token: 0x06001B82 RID: 7042 RVA: 0x000FCB1F File Offset: 0x000FAD1F
		public static int VisibilityRange { get; set; }

		// Token: 0x17000397 RID: 919
		// (get) Token: 0x06001B83 RID: 7043 RVA: 0x000FCB27 File Offset: 0x000FAD27
		// (set) Token: 0x06001B84 RID: 7044 RVA: 0x000FCB2E File Offset: 0x000FAD2E
		public static bool UseVr { get; set; }

		// Token: 0x17000398 RID: 920
		// (get) Token: 0x06001B85 RID: 7045 RVA: 0x000FCB36 File Offset: 0x000FAD36
		// (set) Token: 0x06001B86 RID: 7046 RVA: 0x000FCB3D File Offset: 0x000FAD3D
		public static float UIScale { get; set; }

		// Token: 0x17000399 RID: 921
		// (get) Token: 0x06001B87 RID: 7047 RVA: 0x000FCB45 File Offset: 0x000FAD45
		// (set) Token: 0x06001B88 RID: 7048 RVA: 0x000FCB4C File Offset: 0x000FAD4C
		public static ResolutionMode ResolutionMode
		{
			get
			{
				return SettingsManager.m_resolutionMode;
			}
			set
			{
				if (value != SettingsManager.m_resolutionMode)
				{
					SettingsManager.m_resolutionMode = value;
					Action<string> settingChanged = SettingsManager.SettingChanged;
					if (settingChanged == null)
					{
						return;
					}
					settingChanged("ResolutionMode");
				}
			}
		}

		// Token: 0x1700039A RID: 922
		// (get) Token: 0x06001B89 RID: 7049 RVA: 0x000FCB70 File Offset: 0x000FAD70
		// (set) Token: 0x06001B8A RID: 7050 RVA: 0x000FCB77 File Offset: 0x000FAD77
		public static float ViewAngle { get; set; }

		// Token: 0x1700039B RID: 923
		// (get) Token: 0x06001B8B RID: 7051 RVA: 0x000FCB7F File Offset: 0x000FAD7F
		// (set) Token: 0x06001B8C RID: 7052 RVA: 0x000FCB86 File Offset: 0x000FAD86
		public static SkyRenderingMode SkyRenderingMode { get; set; }

		// Token: 0x1700039C RID: 924
		// (get) Token: 0x06001B8D RID: 7053 RVA: 0x000FCB8E File Offset: 0x000FAD8E
		// (set) Token: 0x06001B8E RID: 7054 RVA: 0x000FCB95 File Offset: 0x000FAD95
		public static bool TerrainMipmapsEnabled { get; set; }

		// Token: 0x1700039D RID: 925
		// (get) Token: 0x06001B8F RID: 7055 RVA: 0x000FCB9D File Offset: 0x000FAD9D
		// (set) Token: 0x06001B90 RID: 7056 RVA: 0x000FCBA4 File Offset: 0x000FADA4
		public static bool ObjectsShadowsEnabled { get; set; }

		// Token: 0x1700039E RID: 926
		// (get) Token: 0x06001B91 RID: 7057 RVA: 0x000FCBAC File Offset: 0x000FADAC
		// (set) Token: 0x06001B92 RID: 7058 RVA: 0x000FCBB3 File Offset: 0x000FADB3
		public static float Brightness
		{
			get
			{
				return SettingsManager.m_brightness;
			}
			set
			{
				value = MathUtils.Clamp(value, 0f, 1f);
				if (value != SettingsManager.m_brightness)
				{
					SettingsManager.m_brightness = value;
					Action<string> settingChanged = SettingsManager.SettingChanged;
					if (settingChanged == null)
					{
						return;
					}
					settingChanged("Brightness");
				}
			}
		}

		// Token: 0x1700039F RID: 927
		// (get) Token: 0x06001B93 RID: 7059 RVA: 0x000FCBE9 File Offset: 0x000FADE9
		// (set) Token: 0x06001B94 RID: 7060 RVA: 0x000FCBF0 File Offset: 0x000FADF0
		public static int PresentationInterval { get; set; }

		// Token: 0x170003A0 RID: 928
		// (get) Token: 0x06001B95 RID: 7061 RVA: 0x000FCBF8 File Offset: 0x000FADF8
		// (set) Token: 0x06001B96 RID: 7062 RVA: 0x000FCBFF File Offset: 0x000FADFF
		public static bool ShowGuiInScreenshots { get; set; }

		// Token: 0x170003A1 RID: 929
		// (get) Token: 0x06001B97 RID: 7063 RVA: 0x000FCC07 File Offset: 0x000FAE07
		// (set) Token: 0x06001B98 RID: 7064 RVA: 0x000FCC0E File Offset: 0x000FAE0E
		public static bool ShowLogoInScreenshots { get; set; }

		// Token: 0x170003A2 RID: 930
		// (get) Token: 0x06001B99 RID: 7065 RVA: 0x000FCC16 File Offset: 0x000FAE16
		// (set) Token: 0x06001B9A RID: 7066 RVA: 0x000FCC1D File Offset: 0x000FAE1D
		public static ScreenshotSize ScreenshotSize { get; set; }

		// Token: 0x170003A3 RID: 931
		// (get) Token: 0x06001B9B RID: 7067 RVA: 0x000FCC25 File Offset: 0x000FAE25
		// (set) Token: 0x06001B9C RID: 7068 RVA: 0x000FCC2C File Offset: 0x000FAE2C
		public static WindowMode WindowMode
		{
			get
			{
				return SettingsManager.m_windowMode;
			}
			set
			{
				if (value != SettingsManager.m_windowMode)
				{
					if (value == WindowMode.Borderless)
					{
						SettingsManager.m_resizableWindowSize = Window.Size;
						Window.Position = Point2.Zero;
						Window.Size = Window.ScreenSize;
					}
					else if (value == WindowMode.Resizable)
					{
						Window.Position = SettingsManager.m_resizableWindowPosition;
						Window.Size = SettingsManager.m_resizableWindowSize;
					}
					Window.WindowMode = value;
					SettingsManager.m_windowMode = value;
				}
			}
		}

		// Token: 0x170003A4 RID: 932
		// (get) Token: 0x06001B9D RID: 7069 RVA: 0x000FCC88 File Offset: 0x000FAE88
		// (set) Token: 0x06001B9E RID: 7070 RVA: 0x000FCC8F File Offset: 0x000FAE8F
		public static GuiSize GuiSize { get; set; }

		// Token: 0x170003A5 RID: 933
		// (get) Token: 0x06001B9F RID: 7071 RVA: 0x000FCC97 File Offset: 0x000FAE97
		// (set) Token: 0x06001BA0 RID: 7072 RVA: 0x000FCC9E File Offset: 0x000FAE9E
		public static bool HideMoveLookPads { get; set; }

		// Token: 0x170003A6 RID: 934
		// (get) Token: 0x06001BA1 RID: 7073 RVA: 0x000FCCA6 File Offset: 0x000FAEA6
		// (set) Token: 0x06001BA2 RID: 7074 RVA: 0x000FCCAD File Offset: 0x000FAEAD
		public static string BlocksTextureFileName { get; set; }

		// Token: 0x170003A7 RID: 935
		// (get) Token: 0x06001BA3 RID: 7075 RVA: 0x000FCCB5 File Offset: 0x000FAEB5
		// (set) Token: 0x06001BA4 RID: 7076 RVA: 0x000FCCBC File Offset: 0x000FAEBC
		public static MoveControlMode MoveControlMode { get; set; }

		// Token: 0x170003A8 RID: 936
		// (get) Token: 0x06001BA5 RID: 7077 RVA: 0x000FCCC4 File Offset: 0x000FAEC4
		// (set) Token: 0x06001BA6 RID: 7078 RVA: 0x000FCCCB File Offset: 0x000FAECB
		public static LookControlMode LookControlMode { get; set; }

		// Token: 0x170003A9 RID: 937
		// (get) Token: 0x06001BA7 RID: 7079 RVA: 0x000FCCD3 File Offset: 0x000FAED3
		// (set) Token: 0x06001BA8 RID: 7080 RVA: 0x000FCCDA File Offset: 0x000FAEDA
		public static bool LeftHandedLayout { get; set; }

		// Token: 0x170003AA RID: 938
		// (get) Token: 0x06001BA9 RID: 7081 RVA: 0x000FCCE2 File Offset: 0x000FAEE2
		// (set) Token: 0x06001BAA RID: 7082 RVA: 0x000FCCE9 File Offset: 0x000FAEE9
		public static bool FlipVerticalAxis { get; set; }

		// Token: 0x170003AB RID: 939
		// (get) Token: 0x06001BAB RID: 7083 RVA: 0x000FCCF1 File Offset: 0x000FAEF1
		// (set) Token: 0x06001BAC RID: 7084 RVA: 0x000FCCF8 File Offset: 0x000FAEF8
		public static float MoveSensitivity { get; set; }

		// Token: 0x170003AC RID: 940
		// (get) Token: 0x06001BAD RID: 7085 RVA: 0x000FCD00 File Offset: 0x000FAF00
		// (set) Token: 0x06001BAE RID: 7086 RVA: 0x000FCD07 File Offset: 0x000FAF07
		public static float LookSensitivity { get; set; }

		// Token: 0x170003AD RID: 941
		// (get) Token: 0x06001BAF RID: 7087 RVA: 0x000FCD0F File Offset: 0x000FAF0F
		// (set) Token: 0x06001BB0 RID: 7088 RVA: 0x000FCD16 File Offset: 0x000FAF16
		public static float GamepadDeadZone { get; set; }

		// Token: 0x170003AE RID: 942
		// (get) Token: 0x06001BB1 RID: 7089 RVA: 0x000FCD1E File Offset: 0x000FAF1E
		// (set) Token: 0x06001BB2 RID: 7090 RVA: 0x000FCD25 File Offset: 0x000FAF25
		public static float GamepadCursorSpeed { get; set; }

		// Token: 0x170003AF RID: 943
		// (get) Token: 0x06001BB3 RID: 7091 RVA: 0x000FCD2D File Offset: 0x000FAF2D
		// (set) Token: 0x06001BB4 RID: 7092 RVA: 0x000FCD34 File Offset: 0x000FAF34
		public static float CreativeDigTime { get; set; }

		// Token: 0x170003B0 RID: 944
		// (get) Token: 0x06001BB5 RID: 7093 RVA: 0x000FCD3C File Offset: 0x000FAF3C
		// (set) Token: 0x06001BB6 RID: 7094 RVA: 0x000FCD43 File Offset: 0x000FAF43
		public static float CreativeReach { get; set; }

		// Token: 0x170003B1 RID: 945
		// (get) Token: 0x06001BB7 RID: 7095 RVA: 0x000FCD4B File Offset: 0x000FAF4B
		// (set) Token: 0x06001BB8 RID: 7096 RVA: 0x000FCD52 File Offset: 0x000FAF52
		public static float MinimumHoldDuration { get; set; }

		// Token: 0x170003B2 RID: 946
		// (get) Token: 0x06001BB9 RID: 7097 RVA: 0x000FCD5A File Offset: 0x000FAF5A
		// (set) Token: 0x06001BBA RID: 7098 RVA: 0x000FCD61 File Offset: 0x000FAF61
		public static float MinimumDragDistance { get; set; }

		// Token: 0x170003B3 RID: 947
		// (get) Token: 0x06001BBB RID: 7099 RVA: 0x000FCD69 File Offset: 0x000FAF69
		// (set) Token: 0x06001BBC RID: 7100 RVA: 0x000FCD70 File Offset: 0x000FAF70
		public static bool AutoJump { get; set; }

		// Token: 0x170003B4 RID: 948
		// (get) Token: 0x06001BBD RID: 7101 RVA: 0x000FCD78 File Offset: 0x000FAF78
		// (set) Token: 0x06001BBE RID: 7102 RVA: 0x000FCD7F File Offset: 0x000FAF7F
		public static bool HorizontalCreativeFlight { get; set; }

		// Token: 0x170003B5 RID: 949
		// (get) Token: 0x06001BBF RID: 7103 RVA: 0x000FCD87 File Offset: 0x000FAF87
		// (set) Token: 0x06001BC0 RID: 7104 RVA: 0x000FCD8E File Offset: 0x000FAF8E
		public static string DropboxAccessToken { get; set; }

		// Token: 0x170003B6 RID: 950
		// (get) Token: 0x06001BC1 RID: 7105 RVA: 0x000FCD96 File Offset: 0x000FAF96
		// (set) Token: 0x06001BC2 RID: 7106 RVA: 0x000FCD9D File Offset: 0x000FAF9D
		public static string MotdUpdateUrl { get; set; }

		// Token: 0x170003B7 RID: 951
		// (get) Token: 0x06001BC3 RID: 7107 RVA: 0x000FCDA5 File Offset: 0x000FAFA5
		// (set) Token: 0x06001BC4 RID: 7108 RVA: 0x000FCDAC File Offset: 0x000FAFAC
		public static string MotdUpdateCheckUrl { get; set; }

		// Token: 0x170003B8 RID: 952
		// (get) Token: 0x06001BC5 RID: 7109 RVA: 0x000FCDB4 File Offset: 0x000FAFB4
		// (set) Token: 0x06001BC6 RID: 7110 RVA: 0x000FCDBB File Offset: 0x000FAFBB
		public static string CommunityAccessUser { get; set; }

		// Token: 0x170003B9 RID: 953
		// (get) Token: 0x06001BC7 RID: 7111 RVA: 0x000FCDC3 File Offset: 0x000FAFC3
		// (set) Token: 0x06001BC8 RID: 7112 RVA: 0x000FCDCA File Offset: 0x000FAFCA
		public static string OnlineAccessToken { get; set; }

		// Token: 0x170003BA RID: 954
		// (get) Token: 0x06001BC9 RID: 7113 RVA: 0x000FCDD2 File Offset: 0x000FAFD2
		// (set) Token: 0x06001BCA RID: 7114 RVA: 0x000FCDD9 File Offset: 0x000FAFD9
		public static string CommunityAccessToken { get; set; }

		// Token: 0x170003BB RID: 955
		// (get) Token: 0x06001BCB RID: 7115 RVA: 0x000FCDE1 File Offset: 0x000FAFE1
		// (set) Token: 0x06001BCC RID: 7116 RVA: 0x000FCDE8 File Offset: 0x000FAFE8
		public static bool MotdUseBackupUrl { get; set; }

		// Token: 0x170003BC RID: 956
		// (get) Token: 0x06001BCD RID: 7117 RVA: 0x000FCDF0 File Offset: 0x000FAFF0
		// (set) Token: 0x06001BCE RID: 7118 RVA: 0x000FCDF7 File Offset: 0x000FAFF7
		public static double MotdUpdatePeriodHours { get; set; }

		// Token: 0x170003BD RID: 957
		// (get) Token: 0x06001BCF RID: 7119 RVA: 0x000FCDFF File Offset: 0x000FAFFF
		// (set) Token: 0x06001BD0 RID: 7120 RVA: 0x000FCE06 File Offset: 0x000FB006
		public static DateTime MotdLastUpdateTime { get; set; }

		// Token: 0x170003BE RID: 958
		// (get) Token: 0x06001BD1 RID: 7121 RVA: 0x000FCE0E File Offset: 0x000FB00E
		// (set) Token: 0x06001BD2 RID: 7122 RVA: 0x000FCE15 File Offset: 0x000FB015
		public static string MotdLastDownloadedData { get; set; }

		// Token: 0x170003BF RID: 959
		// (get) Token: 0x06001BD3 RID: 7123 RVA: 0x000FCE1D File Offset: 0x000FB01D
		// (set) Token: 0x06001BD4 RID: 7124 RVA: 0x000FCE24 File Offset: 0x000FB024
		public static string UserId { get; set; }

		// Token: 0x170003C0 RID: 960
		// (get) Token: 0x06001BD5 RID: 7125 RVA: 0x000FCE2C File Offset: 0x000FB02C
		// (set) Token: 0x06001BD6 RID: 7126 RVA: 0x000FCE33 File Offset: 0x000FB033
		public static string LastLaunchedVersion { get; set; }

		// Token: 0x170003C1 RID: 961
		// (get) Token: 0x06001BD7 RID: 7127 RVA: 0x000FCE3B File Offset: 0x000FB03B
		// (set) Token: 0x06001BD8 RID: 7128 RVA: 0x000FCE42 File Offset: 0x000FB042
		public static CommunityContentMode CommunityContentMode { get; set; }

		// Token: 0x170003C2 RID: 962
		// (get) Token: 0x06001BD9 RID: 7129 RVA: 0x000FCE4A File Offset: 0x000FB04A
		// (set) Token: 0x06001BDA RID: 7130 RVA: 0x000FCE51 File Offset: 0x000FB051
		public static bool MultithreadedTerrainUpdate { get; set; }

		// Token: 0x170003C3 RID: 963
		// (get) Token: 0x06001BDB RID: 7131 RVA: 0x000FCE59 File Offset: 0x000FB059
		// (set) Token: 0x06001BDC RID: 7132 RVA: 0x000FCE60 File Offset: 0x000FB060
		public static bool UseReducedZRange { get; set; }

		// Token: 0x170003C4 RID: 964
		// (get) Token: 0x06001BDD RID: 7133 RVA: 0x000FCE68 File Offset: 0x000FB068
		// (set) Token: 0x06001BDE RID: 7134 RVA: 0x000FCE6F File Offset: 0x000FB06F
		public static bool EnableMod { get; set; }

		// Token: 0x170003C5 RID: 965
		// (get) Token: 0x06001BDF RID: 7135 RVA: 0x000FCE77 File Offset: 0x000FB077
		// (set) Token: 0x06001BE0 RID: 7136 RVA: 0x000FCE7E File Offset: 0x000FB07E
		public static bool AllowLanConnection { get; set; }

		// Token: 0x170003C6 RID: 966
		// (get) Token: 0x06001BE1 RID: 7137 RVA: 0x000FCE86 File Offset: 0x000FB086
		// (set) Token: 0x06001BE2 RID: 7138 RVA: 0x000FCE8D File Offset: 0x000FB08D
		public static bool IsRoomCreated { get; set; }

		// Token: 0x170003C7 RID: 967
		// (get) Token: 0x06001BE3 RID: 7139 RVA: 0x000FCE95 File Offset: 0x000FB095
		// (set) Token: 0x06001BE4 RID: 7140 RVA: 0x000FCE9C File Offset: 0x000FB09C
		public static int IsolatedStorageMigrationCounter { get; set; }

		// Token: 0x170003C8 RID: 968
		// (get) Token: 0x06001BE5 RID: 7141 RVA: 0x000FCEA4 File Offset: 0x000FB0A4
		// (set) Token: 0x06001BE6 RID: 7142 RVA: 0x000FCEAB File Offset: 0x000FB0AB
		public static bool DisplayFpsCounter { get; set; }

		// Token: 0x170003C9 RID: 969
		// (get) Token: 0x06001BE7 RID: 7143 RVA: 0x000FCEB3 File Offset: 0x000FB0B3
		// (set) Token: 0x06001BE8 RID: 7144 RVA: 0x000FCEBA File Offset: 0x000FB0BA
		public static bool DisplayFpsRibbon { get; set; }

		// Token: 0x170003CA RID: 970
		// (get) Token: 0x06001BE9 RID: 7145 RVA: 0x000FCEC2 File Offset: 0x000FB0C2
		// (set) Token: 0x06001BEA RID: 7146 RVA: 0x000FCEC9 File Offset: 0x000FB0C9
		public static bool DisplayLogOnScreen { get; set; }

		// Token: 0x170003CB RID: 971
		// (get) Token: 0x06001BEB RID: 7147 RVA: 0x000FCED1 File Offset: 0x000FB0D1
		// (set) Token: 0x06001BEC RID: 7148 RVA: 0x000FCED8 File Offset: 0x000FB0D8
		public static bool DisplayLogInConsole { get; set; }

		// Token: 0x170003CC RID: 972
		// (get) Token: 0x06001BED RID: 7149 RVA: 0x000FCEE0 File Offset: 0x000FB0E0
		// (set) Token: 0x06001BEE RID: 7150 RVA: 0x000FCEE7 File Offset: 0x000FB0E7
		public static int NewYearCelebrationLastYear { get; set; }

		// Token: 0x170003CD RID: 973
		// (get) Token: 0x06001BEF RID: 7151 RVA: 0x000FCEEF File Offset: 0x000FB0EF
		// (set) Token: 0x06001BF0 RID: 7152 RVA: 0x000FCEF6 File Offset: 0x000FB0F6
		public static ScreenLayout ScreenLayout1 { get; set; }

		// Token: 0x170003CE RID: 974
		// (get) Token: 0x06001BF1 RID: 7153 RVA: 0x000FCEFE File Offset: 0x000FB0FE
		// (set) Token: 0x06001BF2 RID: 7154 RVA: 0x000FCF05 File Offset: 0x000FB105
		public static ScreenLayout ScreenLayout2 { get; set; }

		// Token: 0x170003CF RID: 975
		// (get) Token: 0x06001BF3 RID: 7155 RVA: 0x000FCF0D File Offset: 0x000FB10D
		// (set) Token: 0x06001BF4 RID: 7156 RVA: 0x000FCF14 File Offset: 0x000FB114
		public static ScreenLayout ScreenLayout3 { get; set; }

		// Token: 0x170003D0 RID: 976
		// (get) Token: 0x06001BF5 RID: 7157 RVA: 0x000FCF1C File Offset: 0x000FB11C
		// (set) Token: 0x06001BF6 RID: 7158 RVA: 0x000FCF23 File Offset: 0x000FB123
		public static ScreenLayout ScreenLayout4 { get; set; }

		// Token: 0x170003D1 RID: 977
		// (get) Token: 0x06001BF7 RID: 7159 RVA: 0x000FCF2B File Offset: 0x000FB12B
		// (set) Token: 0x06001BF8 RID: 7160 RVA: 0x000FCF32 File Offset: 0x000FB132
		public static bool UpsideDownLayout { get; set; }

		// Token: 0x170003D2 RID: 978
		// (get) Token: 0x06001BF9 RID: 7161 RVA: 0x000FCF3A File Offset: 0x000FB13A
		// (set) Token: 0x06001BFA RID: 7162 RVA: 0x000FCF44 File Offset: 0x000FB144
		public static bool FullScreenMode
		{
			get
			{
				return Window.WindowMode == WindowMode.Fullscreen;
			}
			set
			{
				Window.WindowMode = (value ? WindowMode.Fullscreen : WindowMode.Resizable);
			}
		}

		// Token: 0x170003D3 RID: 979
		// (get) Token: 0x06001BFB RID: 7163 RVA: 0x000FCF52 File Offset: 0x000FB152
		// (set) Token: 0x06001BFC RID: 7164 RVA: 0x000FCF59 File Offset: 0x000FB159
		public static bool DisplayLog { get; set; }

		// Token: 0x170003D4 RID: 980
		// (get) Token: 0x06001BFD RID: 7165 RVA: 0x000FCF61 File Offset: 0x000FB161
		// (set) Token: 0x06001BFE RID: 7166 RVA: 0x000FCF68 File Offset: 0x000FB168
		public static string BulletinTime { get; set; }

		// Token: 0x170003D5 RID: 981
		// (get) Token: 0x06001BFF RID: 7167 RVA: 0x000FCF70 File Offset: 0x000FB170
		// (set) Token: 0x06001C00 RID: 7168 RVA: 0x000FCF77 File Offset: 0x000FB177
		public static string ScpboxUserInfo { get; set; }

		// Token: 0x170003D6 RID: 982
		// (get) Token: 0x06001C01 RID: 7169 RVA: 0x000FCF7F File Offset: 0x000FB17F
		// (set) Token: 0x06001C02 RID: 7170 RVA: 0x000FCF86 File Offset: 0x000FB186
		public static string CommunityNickName { get; set; }

		// Token: 0x170003D7 RID: 983
		// (get) Token: 0x06001C03 RID: 7171 RVA: 0x000FCF8E File Offset: 0x000FB18E
		// (set) Token: 0x06001C04 RID: 7172 RVA: 0x000FCF95 File Offset: 0x000FB195
		public static int Creature_TotalLimit { get; set; }

		// Token: 0x170003D8 RID: 984
		// (get) Token: 0x06001C05 RID: 7173 RVA: 0x000FCF9D File Offset: 0x000FB19D
		// (set) Token: 0x06001C06 RID: 7174 RVA: 0x000FCFA4 File Offset: 0x000FB1A4
		public static int Creature_AreaLimit { get; set; }

		// Token: 0x170003D9 RID: 985
		// (get) Token: 0x06001C07 RID: 7175 RVA: 0x000FCFAC File Offset: 0x000FB1AC
		// (set) Token: 0x06001C08 RID: 7176 RVA: 0x000FCFB3 File Offset: 0x000FB1B3
		public static int Creature_MaxPlayerAreaLimit { get; set; }

		// Token: 0x170003DA RID: 986
		// (get) Token: 0x06001C09 RID: 7177 RVA: 0x000FCFBB File Offset: 0x000FB1BB
		// (set) Token: 0x06001C0A RID: 7178 RVA: 0x000FCFC2 File Offset: 0x000FB1C2
		public static int Creature_MaxPointLimit { get; set; }

		// Token: 0x170003DB RID: 987
		// (get) Token: 0x06001C0B RID: 7179 RVA: 0x000FCFCA File Offset: 0x000FB1CA
		// (set) Token: 0x06001C0C RID: 7180 RVA: 0x000FCFD1 File Offset: 0x000FB1D1
		public static int Creature_AreaRadius { get; set; }

		// Token: 0x170003DC RID: 988
		// (get) Token: 0x06001C0D RID: 7181 RVA: 0x000FCFD9 File Offset: 0x000FB1D9
		// (set) Token: 0x06001C0E RID: 7182 RVA: 0x000FCFE0 File Offset: 0x000FB1E0
		public static int Creature_TotalLimitConstant { get; set; }

		// Token: 0x170003DD RID: 989
		// (get) Token: 0x06001C0F RID: 7183 RVA: 0x000FCFE8 File Offset: 0x000FB1E8
		// (set) Token: 0x06001C10 RID: 7184 RVA: 0x000FCFEF File Offset: 0x000FB1EF
		public static int Creature_AreaLimitConstant { get; set; }

		// Token: 0x170003DE RID: 990
		// (get) Token: 0x06001C11 RID: 7185 RVA: 0x000FCFF7 File Offset: 0x000FB1F7
		// (set) Token: 0x06001C12 RID: 7186 RVA: 0x000FCFFE File Offset: 0x000FB1FE
		public static int Creature_AreaRadiusConstant { get; set; }

		// Token: 0x170003DF RID: 991
		// (get) Token: 0x06001C13 RID: 7187 RVA: 0x000FD006 File Offset: 0x000FB206
		// (set) Token: 0x06001C14 RID: 7188 RVA: 0x000FD00D File Offset: 0x000FB20D
		public static float Creature_SpawnIntervalTime { get; set; }

		// Token: 0x170003E0 RID: 992
		// (get) Token: 0x06001C15 RID: 7189 RVA: 0x000FD015 File Offset: 0x000FB215
		// (set) Token: 0x06001C16 RID: 7190 RVA: 0x000FD01C File Offset: 0x000FB21C
		public static float Creature_ConstantSpawnIntervalTime { get; set; }

		// Token: 0x170003E1 RID: 993
		// (get) Token: 0x06001C17 RID: 7191 RVA: 0x000FD024 File Offset: 0x000FB224
		// (set) Token: 0x06001C18 RID: 7192 RVA: 0x000FD02B File Offset: 0x000FB22B
		public static int Server_ChunkCountSendPer { get; set; }

		// Token: 0x170003E2 RID: 994
		// (get) Token: 0x06001C19 RID: 7193 RVA: 0x000FD033 File Offset: 0x000FB233
		// (set) Token: 0x06001C1A RID: 7194 RVA: 0x000FD03A File Offset: 0x000FB23A
		public static bool AutoGarbageCollect { get; set; }

		// Token: 0x170003E3 RID: 995
		// (get) Token: 0x06001C1B RID: 7195 RVA: 0x000FD042 File Offset: 0x000FB242
		// (set) Token: 0x06001C1C RID: 7196 RVA: 0x000FD049 File Offset: 0x000FB249
		public static bool GlobalSignBlockAlert { get; set; }

		// Token: 0x170003E4 RID: 996
		// (get) Token: 0x06001C1D RID: 7197 RVA: 0x000FD051 File Offset: 0x000FB251
		// (set) Token: 0x06001C1E RID: 7198 RVA: 0x000FD058 File Offset: 0x000FB258
		public static bool UseAudioCrack
		{
			get
			{
				return Mixer.UseAudioCrack;
			}
			set
			{
				Mixer.UseAudioCrack = value;
			}
		}

		// Token: 0x170003E5 RID: 997
		// (get) Token: 0x06001C1F RID: 7199 RVA: 0x000FD060 File Offset: 0x000FB260
		// (set) Token: 0x06001C20 RID: 7200 RVA: 0x000FD067 File Offset: 0x000FB267
		public static string LiteNetLibLogLevel { get; set; }

		// Token: 0x1400001B RID: 27
		// (add) Token: 0x06001C21 RID: 7201 RVA: 0x000FD070 File Offset: 0x000FB270
		// (remove) Token: 0x06001C22 RID: 7202 RVA: 0x000FD0A4 File Offset: 0x000FB2A4
		public static event Action<string> SettingChanged;

		// Token: 0x170003E6 RID: 998
		// (get) Token: 0x06001C23 RID: 7203 RVA: 0x000FD0D7 File Offset: 0x000FB2D7
		// (set) Token: 0x06001C24 RID: 7204 RVA: 0x000FD0DE File Offset: 0x000FB2DE
		public static string WillEnterServer { get; set; }

		// Token: 0x170003E7 RID: 999
		// (get) Token: 0x06001C25 RID: 7205 RVA: 0x000FD0E6 File Offset: 0x000FB2E6
		// (set) Token: 0x06001C26 RID: 7206 RVA: 0x000FD0ED File Offset: 0x000FB2ED
		public static string WillEnterServerPwd { get; set; }

		// Token: 0x170003E8 RID: 1000
		// (get) Token: 0x06001C27 RID: 7207 RVA: 0x000FD0F5 File Offset: 0x000FB2F5
		// (set) Token: 0x06001C28 RID: 7208 RVA: 0x000FD0FC File Offset: 0x000FB2FC
		public static bool StartModServer { get; set; }

		// Token: 0x170003E9 RID: 1001
		// (get) Token: 0x06001C29 RID: 7209 RVA: 0x000FD104 File Offset: 0x000FB304
		// (set) Token: 0x06001C2A RID: 7210 RVA: 0x000FD10B File Offset: 0x000FB30B
		public static string ModServerAddress { get; set; }

		// Token: 0x170003EA RID: 1002
		// (get) Token: 0x06001C2B RID: 7211 RVA: 0x000FD113 File Offset: 0x000FB313
		// (set) Token: 0x06001C2C RID: 7212 RVA: 0x000FD11A File Offset: 0x000FB31A
		public static int RejectedUpdateCount { get; set; }

		// Token: 0x06001C2D RID: 7213 RVA: 0x000FD124 File Offset: 0x000FB324
		public static void Initialize()
		{
			SettingsManager.LiteNetLibLogLevel = "Error";
			SettingsManager.Server_ChunkCountSendPer = 100;
			SettingsManager.Creature_TotalLimit = 24;
			SettingsManager.Creature_AreaLimit = 3;
			SettingsManager.Creature_MaxPlayerAreaLimit = 48;
			SettingsManager.Creature_MaxPointLimit = 3;
			SettingsManager.Creature_AreaRadius = 16;
			SettingsManager.Creature_TotalLimitConstant = 18;
			SettingsManager.Creature_AreaLimitConstant = 4;
			SettingsManager.Creature_AreaRadiusConstant = 2;
			SettingsManager.Creature_SpawnIntervalTime = 60f;
			SettingsManager.Creature_ConstantSpawnIntervalTime = 1f;
			SettingsManager.CommunityAccessToken = Guid.NewGuid().ToString();
			SettingsManager.ServerPort = 28887;
			SettingsManager.BroadcastPort = 28888;
			SettingsManager.DisplayLog = false;
			SettingsManager.DisplayLogOnScreen = false;
			SettingsManager.DisplayLogInConsole = true;
			SettingsManager.EnableMod = true;
			SettingsManager.AllowLanConnection = true;
			SettingsManager.IsRoomCreated = false;
			SettingsManager.AutoGarbageCollect = true;
			SettingsManager.GlobalSignBlockAlert = true;
			SettingsManager.VisibilityRange = 128;
			SettingsManager.m_resolutionMode = ResolutionMode.High;
			SettingsManager.ViewAngle = 1f;
			SettingsManager.TerrainMipmapsEnabled = true;
			SettingsManager.SkyRenderingMode = SkyRenderingMode.Full;
			SettingsManager.ObjectsShadowsEnabled = true;
			SettingsManager.m_soundsVolume = 0.5f;
			SettingsManager.m_musicVolume = 0.5f;
			SettingsManager.m_brightness = 0.5f;
			SettingsManager.PresentationInterval = 1;
			SettingsManager.ShowGuiInScreenshots = false;
			SettingsManager.ShowLogoInScreenshots = true;
			SettingsManager.ScreenshotSize = ScreenshotSize.ScreenSize;
			SettingsManager.MoveControlMode = MoveControlMode.Pad;
			SettingsManager.HideMoveLookPads = false;
			SettingsManager.AllowInitialIntro = true;
			SettingsManager.DeleteWorldNeedToText = false;
			SettingsManager.BlocksTextureFileName = string.Empty;
			SettingsManager.LookControlMode = LookControlMode.EntireScreen;
			SettingsManager.FlipVerticalAxis = false;
			SettingsManager.UIScale = 0.8f;
			if (GetMachineID.GetMachineGuid() != null)
			{
				SettingsManager.OnlineAccessToken = ModsManager.GetMd5(GetMachineID.GetMachineGuid());
			}
			else
			{
				SettingsManager.OnlineAccessToken = Guid.NewGuid().ToString();
			}
			SettingsManager.MoveSensitivity = 0.5f;
			SettingsManager.LookSensitivity = 0.5f;
			SettingsManager.GamepadDeadZone = 0.16f;
			SettingsManager.GamepadCursorSpeed = 1f;
			SettingsManager.CreativeDigTime = 0.2f;
			SettingsManager.CreativeReach = 7.5f;
			SettingsManager.MinimumHoldDuration = 0.5f;
			SettingsManager.MinimumDragDistance = 10f;
			SettingsManager.AutoJump = true;
			SettingsManager.HorizontalCreativeFlight = false;
			SettingsManager.DropboxAccessToken = string.Empty;
			SettingsManager.CommunityAccessUser = string.Empty;
			SettingsManager.MotdUpdateUrl = SchubExternalContentProvider.GetPath("/com/motd?v={0}&l={1}");
			SettingsManager.MotdUpdateCheckUrl = SchubExternalContentProvider.GetPath("/com/motd?v={0}&cmd=version_check&platform={1}&apiv={2}&l={3}");
			SettingsManager.MotdUpdatePeriodHours = 12.0;
			SettingsManager.MotdLastUpdateTime = DateTime.MinValue;
			SettingsManager.MotdLastDownloadedData = string.Empty;
			SettingsManager.UserId = string.Empty;
			SettingsManager.LastLaunchedVersion = string.Empty;
			SettingsManager.CommunityContentMode = CommunityContentMode.Normal;
			SettingsManager.MultithreadedTerrainUpdate = true;
			SettingsManager.NewYearCelebrationLastYear = 2015;
			SettingsManager.ScreenLayout1 = ScreenLayout.Single;
			SettingsManager.ScreenLayout2 = (((float)Window.ScreenSize.X / (float)Window.ScreenSize.Y > 1.3333334f) ? ScreenLayout.DoubleVertical : ScreenLayout.DoubleHorizontal);
			SettingsManager.ScreenLayout3 = (((float)Window.ScreenSize.X / (float)Window.ScreenSize.Y > 1.3333334f) ? ScreenLayout.TripleVertical : ScreenLayout.TripleHorizontal);
			SettingsManager.ScreenLayout4 = ScreenLayout.Quadruple;
			SettingsManager.BulletinTime = string.Empty;
			SettingsManager.ScpboxUserInfo = string.Empty;
			SettingsManager.CommunityNickName = string.Empty;
			SettingsManager.HorizontalCreativeFlight = true;
			SettingsManager.WillEnterServer = string.Empty;
			SettingsManager.WillEnterServerPwd = string.Empty;
			SettingsManager.StartModServer = true;
			SettingsManager.ModServerAddress = "";
			SettingsManager.RejectedUpdateCount = 0;
			SettingsManager.LoadSettings();
			VersionsManager.CompareVersions(SettingsManager.LastLaunchedVersion, "1.29");
			if (VersionsManager.CompareVersions(SettingsManager.LastLaunchedVersion, "2.1") < 0)
			{
				SettingsManager.MinimumDragDistance = 10f;
			}
			if (VersionsManager.CompareVersions(SettingsManager.LastLaunchedVersion, "2.2") < 0)
			{
				if (Utilities.GetTotalAvailableMemory() < 524288000)
				{
					SettingsManager.VisibilityRange = MathUtils.Min(64, SettingsManager.VisibilityRange);
				}
				else if (Utilities.GetTotalAvailableMemory() < 1048576000)
				{
					SettingsManager.VisibilityRange = MathUtils.Min(112, SettingsManager.VisibilityRange);
				}
			}
			if (VersionsManager.CompareVersions(SettingsManager.LastLaunchedVersion, "2.4") < 0)
			{
				SettingsManager.TerrainMipmapsEnabled = true;
			}
			Window.Deactivated += delegate()
			{
				SettingsManager.SaveSettings();
			};
		}

		// Token: 0x06001C2E RID: 7214 RVA: 0x000FD4F0 File Offset: 0x000FB6F0
		public static void LoadSettings()
		{
			try
			{
				if (Storage.FileExists("app:/Settings.xml"))
				{
					using (Stream stream = Storage.OpenFile("app:/Settings.xml", OpenFileMode.Read))
					{
						XElement xElement = XmlUtils.LoadXmlFromStream(stream, null, true);
						ModsManager.LoadSettings(xElement);
						XElement lastChangeTimeElement = xElement.Element("LastAccessTokenChangeTime");
						DateTime lastChangeTime;
						if (lastChangeTimeElement != null && DateTime.TryParse(lastChangeTimeElement.Value, out lastChangeTime))
						{
							SettingsManager.LastAccessTokenChangeTime = lastChangeTime;
						}
						foreach (XElement item in xElement.Elements())
						{
							string name = "<unknown>";
							try
							{
								if (item.Name.LocalName == "Setting")
								{
									name = XmlUtils.GetAttributeValue<string>(item, "Name");
									string attributeValue = XmlUtils.GetAttributeValue<string>(item, "Value");
									PropertyInfo propertyInfo = (from pi in typeof(SettingsManager).GetRuntimeProperties()
									where pi.Name == name && pi.GetMethod.IsStatic && pi.GetMethod.IsPublic && pi.SetMethod.IsPublic
									select pi).FirstOrDefault<PropertyInfo>();
									if (propertyInfo != null)
									{
										object value = HumanReadableConverter.ConvertFromString(propertyInfo.PropertyType, attributeValue);
										propertyInfo.SetValue(null, value, null);
									}
								}
								else if (item.Name.LocalName == "DisableMods")
								{
									foreach (XElement xElement2 in item.Elements())
									{
										ModInfo modInfo = new ModInfo();
										modInfo.PackageName = xElement2.Attribute("PackageName").Value;
										modInfo.Version = xElement2.Attribute("Version").Value;
										ModsManager.DisabledMods.Add(modInfo);
									}
								}
							}
							catch (Exception ex)
							{
								Log.Warning(string.Format("Setting \"{0}\" could not be loaded. Reason: {1}", new object[]
								{
									name,
									ex.Message
								}));
							}
						}
					}
					Log.Information("Loaded settings.");
				}
				else
				{
					SettingsManager.SaveSettings();
				}
			}
			catch (Exception e)
			{
				ExceptionManager.ReportExceptionToUser("Loading settings failed.", e);
			}
		}

		// Token: 0x06001C2F RID: 7215 RVA: 0x000FD790 File Offset: 0x000FB990
		public static void SaveSettings()
		{
			try
			{
				XElement xElement = new XElement("Settings");
				XmlUtils.AddElement(xElement, "LastAccessTokenChangeTime").Value = SettingsManager.LastAccessTokenChangeTime.ToString();
				foreach (PropertyInfo item in from pi in typeof(SettingsManager).GetRuntimeProperties()
				where pi.GetMethod.IsStatic && pi.GetMethod.IsPublic && pi.SetMethod.IsPublic
				select pi)
				{
					try
					{
						string value = HumanReadableConverter.ConvertToString(item.GetValue(null, null));
						XElement node = XmlUtils.AddElement(xElement, "Setting");
						XmlUtils.SetAttributeValue(node, "Name", item.Name);
						XmlUtils.SetAttributeValue(node, "Value", value);
					}
					catch (Exception ex)
					{
						Log.Warning(string.Format("Setting \"{0}\" could not be saved. Reason: {1}", new object[]
						{
							item.Name,
							ex.Message
						}));
					}
				}
				XElement xElement2 = new XElement("DisableMods");
				XElement xElement3 = new XElement("ModSettings");
				foreach (ModEntity modEntity in ModsManager.ModListAll)
				{
					if (ModsManager.DisabledMods.Contains(modEntity.modInfo))
					{
						XElement element = new XElement("Mod");
						element.SetAttributeValue("PackageName", modEntity.modInfo.PackageName);
						element.SetAttributeValue("Version", modEntity.modInfo.Version);
						xElement2.Add(element);
					}
				}
				xElement.Add(xElement2);
				ModsManager.SaveSettings(xElement);
				ModsManager.SaveModSettings(xElement3);
				using (Stream stream = Storage.OpenFile("app:/Settings.xml", OpenFileMode.Create))
				{
					XmlUtils.SaveXmlToStream(xElement, stream, null, true);
				}
				using (Stream stream2 = Storage.OpenFile("app:/ModSettings.xml", OpenFileMode.Create))
				{
					XmlUtils.SaveXmlToStream(xElement3, stream2, null, true);
				}
				Log.Information("Saved settings");
			}
			catch (Exception e)
			{
				ExceptionManager.ReportExceptionToUser("Saving settings failed.", e);
			}
		}

		// Token: 0x04001342 RID: 4930
		public static float m_soundsVolume;

		// Token: 0x04001343 RID: 4931
		public static float m_musicVolume;

		// Token: 0x04001344 RID: 4932
		public static float m_brightness;

		// Token: 0x04001345 RID: 4933
		public static ResolutionMode m_resolutionMode;

		// Token: 0x04001346 RID: 4934
		public static WindowMode m_windowMode;

		// Token: 0x04001347 RID: 4935
		public static Point2 m_resizableWindowPosition;

		// Token: 0x04001348 RID: 4936
		public static Point2 m_resizableWindowSize;

		// Token: 0x0400134E RID: 4942
		private static DateTime LastAccessTokenChangeTime = DateTime.MinValue;

		// Token: 0x0400134F RID: 4943
		private const string LastAccessTokenChangeTimeKey = "LastAccessTokenChangeTime";
	}
}
