using System;
using System.Collections.Generic;

namespace Engine.Audio
{
	// Token: 0x02000152 RID: 338
	public static class Mixer
	{
		// Token: 0x170001A3 RID: 419
		// (get) Token: 0x06000C82 RID: 3202 RVA: 0x0003E6E9 File Offset: 0x0003C8E9
		// (set) Token: 0x06000C83 RID: 3203 RVA: 0x0003E6F0 File Offset: 0x0003C8F0
		public static bool IsAudioInitilized { get; private set; }

		// Token: 0x170001A4 RID: 420
		// (get) Token: 0x06000C84 RID: 3204 RVA: 0x0003E6F8 File Offset: 0x0003C8F8
		// (set) Token: 0x06000C85 RID: 3205 RVA: 0x0003E710 File Offset: 0x0003C910
		public static bool UseAudioCrack
		{
			get
			{
				return Mixer.m_useAudioCrack;
			}
			set
			{
				bool tmp = Mixer.m_useAudioCrack;
				Mixer.m_useAudioCrack = value;
				bool flag = tmp != value;
				if (flag)
				{
					Mixer.Initialize();
				}
			}
		}

		// Token: 0x170001A5 RID: 421
		// (get) Token: 0x06000C86 RID: 3206 RVA: 0x0003E73B File Offset: 0x0003C93B
		// (set) Token: 0x06000C87 RID: 3207 RVA: 0x0003E742 File Offset: 0x0003C942
		public static bool EnableAudioTrackCaching { get; set; } = true;

		// Token: 0x170001A6 RID: 422
		// (get) Token: 0x06000C88 RID: 3208 RVA: 0x0003E74C File Offset: 0x0003C94C
		// (set) Token: 0x06000C89 RID: 3209 RVA: 0x0003E764 File Offset: 0x0003C964
		public static float MasterVolume
		{
			get
			{
				return Mixer.m_masterVolume;
			}
			set
			{
				value = MathUtils.Saturate(value);
				bool flag = value != Mixer.m_masterVolume;
				if (flag)
				{
					Mixer.m_masterVolume = value;
					Mixer.InternalSetMasterVolume(value);
				}
			}
		}

		// Token: 0x06000C8A RID: 3210 RVA: 0x0003E798 File Offset: 0x0003C998
		internal static void Initialize()
		{
			Mixer.IsAudioInitilized = false;
			try
			{
			}
			catch
			{
				Mixer.IsAudioInitilized = false;
				Log.Error("OpenAL Audio is unsupported in this device");
			}
		}

		// Token: 0x06000C8B RID: 3211 RVA: 0x0003E7D8 File Offset: 0x0003C9D8
		internal static void Dispose()
		{
		}

		// Token: 0x06000C8C RID: 3212 RVA: 0x0003E7DB File Offset: 0x0003C9DB
		internal static void BeforeFrame()
		{
		}

		// Token: 0x06000C8D RID: 3213 RVA: 0x0003E7DE File Offset: 0x0003C9DE
		internal static void AfterFrame()
		{
		}

		// Token: 0x06000C8E RID: 3214 RVA: 0x0003E7E1 File Offset: 0x0003C9E1
		internal static void InternalSetMasterVolume(float volume)
		{
		}

		// Token: 0x06000C8F RID: 3215 RVA: 0x0003E7E4 File Offset: 0x0003C9E4
		internal static void CheckALError()
		{
		}

		// Token: 0x040005E3 RID: 1507
		private static float m_masterVolume = 1f;

		// Token: 0x040005E4 RID: 1508
		private static List<BaseSound> m_soundsToStop = new List<BaseSound>();

		// Token: 0x040005E5 RID: 1509
		internal static HashSet<BaseSound> m_soundsToStopPoll = new HashSet<BaseSound>();

		// Token: 0x040005E7 RID: 1511
		private static bool m_useAudioCrack;
	}
}
