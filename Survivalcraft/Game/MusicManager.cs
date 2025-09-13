using System;
using Engine;
using Engine.Audio;
using Engine.Media;

namespace Game
{
	// Token: 0x0200030D RID: 781
	public static class MusicManager
	{
		// Token: 0x17000359 RID: 857
		// (get) Token: 0x06001A38 RID: 6712 RVA: 0x000F2CC8 File Offset: 0x000F0EC8
		// (set) Token: 0x06001A39 RID: 6713 RVA: 0x000F2CCF File Offset: 0x000F0ECF
		public static MusicManager.Mix CurrentMix
		{
			get
			{
				return MusicManager.m_currentMix;
			}
			set
			{
				if (value != MusicManager.m_currentMix)
				{
					MusicManager.m_currentMix = value;
					MusicManager.m_nextSongTime = 0.0;
				}
			}
		}

		// Token: 0x1700035A RID: 858
		// (get) Token: 0x06001A3A RID: 6714 RVA: 0x000F2CED File Offset: 0x000F0EED
		public static bool IsPlaying
		{
			get
			{
				return MusicManager.m_sound != null && MusicManager.m_sound.State > SoundState.Stopped;
			}
		}

		// Token: 0x1700035B RID: 859
		// (get) Token: 0x06001A3B RID: 6715 RVA: 0x000F2D05 File Offset: 0x000F0F05
		public static float Volume
		{
			get
			{
				return SettingsManager.MusicVolume * 0.6f;
			}
		}

		// Token: 0x06001A3C RID: 6716 RVA: 0x000F2D14 File Offset: 0x000F0F14
		public static void Update()
		{
			if (MusicManager.m_fadeSound != null)
			{
				MusicManager.m_fadeSound.Volume = MathUtils.Min(MusicManager.m_fadeSound.Volume - 0.33f * MusicManager.Volume * Time.FrameDuration, MusicManager.Volume);
				if (MusicManager.m_fadeSound.Volume <= 0f)
				{
					MusicManager.m_fadeSound.Dispose();
					MusicManager.m_fadeSound = null;
				}
			}
			if (MusicManager.m_sound != null && Time.FrameStartTime >= MusicManager.m_fadeStartTime)
			{
				MusicManager.m_sound.Volume = MathUtils.Min(MusicManager.m_sound.Volume + 0.33f * MusicManager.Volume * Time.FrameDuration, MusicManager.Volume);
			}
			if (MusicManager.m_currentMix == MusicManager.Mix.None || MusicManager.Volume == 0f)
			{
				MusicManager.StopMusic();
				return;
			}
			if (MusicManager.m_currentMix == MusicManager.Mix.Menu && (Time.FrameStartTime >= MusicManager.m_nextSongTime || !MusicManager.IsPlaying))
			{
				float startPercentage = MusicManager.IsPlaying ? MusicManager.m_random.Float(0f, 0.75f) : 0f;
				switch (MusicManager.m_random.Int(0, 5))
				{
				case 0:
					MusicManager.PlayMusic("Music/NativeAmericanFluteSpirit", startPercentage);
					break;
				case 1:
					MusicManager.PlayMusic("Music/AloneForever", startPercentage);
					break;
				case 2:
					MusicManager.PlayMusic("Music/NativeAmerican", startPercentage);
					break;
				case 3:
					MusicManager.PlayMusic("Music/NativeAmericanHeart", startPercentage);
					break;
				case 4:
					MusicManager.PlayMusic("Music/NativeAmericanPeaceFlute", startPercentage);
					break;
				case 5:
					MusicManager.PlayMusic("Music/NativeIndianChant", startPercentage);
					break;
				}
				MusicManager.m_nextSongTime = Time.FrameStartTime + (double)MusicManager.m_random.Float(40f, 60f);
			}
		}

		// Token: 0x06001A3D RID: 6717 RVA: 0x000F2EB4 File Offset: 0x000F10B4
		public static void PlayMusic(string name, float startPercentage)
		{
			if (string.IsNullOrEmpty(name))
			{
				MusicManager.StopMusic();
				return;
			}
			try
			{
				MusicManager.StopMusic();
				MusicManager.m_fadeStartTime = Time.FrameStartTime + 2.0;
				float volume = (MusicManager.m_fadeSound != null) ? 0f : MusicManager.Volume;
				StreamingSource streamingSource = ContentManager.Get<StreamingSource>(name, null).Duplicate();
				streamingSource.Position = (long)(MathUtils.Saturate(startPercentage) * (float)(streamingSource.BytesCount / (long)streamingSource.ChannelsCount / 2L)) / 16L * 16L;
				MusicManager.m_sound = new StreamingSound(streamingSource, volume, 1f, 0f, false, false, 1f);
				MusicManager.m_sound.Play();
			}
			catch (Exception e)
			{
				Log.Warning("Error playing music \"{0}\".{1}", new object[]
				{
					name,
					e.Message
				});
			}
		}

		// Token: 0x06001A3E RID: 6718 RVA: 0x000F2F8C File Offset: 0x000F118C
		public static void StopMusic()
		{
			if (MusicManager.m_sound != null)
			{
				if (MusicManager.m_fadeSound != null)
				{
					MusicManager.m_fadeSound.Dispose();
				}
				MusicManager.m_fadeSound = MusicManager.m_sound;
				MusicManager.m_sound = null;
			}
		}

		// Token: 0x040011D7 RID: 4567
		public const float m_fadeSpeed = 0.33f;

		// Token: 0x040011D8 RID: 4568
		public const float m_fadeWait = 2f;

		// Token: 0x040011D9 RID: 4569
		public static StreamingSound m_fadeSound;

		// Token: 0x040011DA RID: 4570
		public static StreamingSound m_sound;

		// Token: 0x040011DB RID: 4571
		public static double m_fadeStartTime;

		// Token: 0x040011DC RID: 4572
		public static MusicManager.Mix m_currentMix;

		// Token: 0x040011DD RID: 4573
		public static double m_nextSongTime;

		// Token: 0x040011DE RID: 4574
		public static Game.Random m_random = new Game.Random();

		// Token: 0x020006A1 RID: 1697
		public enum Mix
		{
			// Token: 0x04002249 RID: 8777
			None,
			// Token: 0x0400224A RID: 8778
			Menu
		}
	}
}
