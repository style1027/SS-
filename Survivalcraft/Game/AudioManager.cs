using System;
using System.Collections.Generic;
using Engine;
using Engine.Audio;

namespace Game
{
	// Token: 0x0200026F RID: 623
	public static class AudioManager
	{
		// Token: 0x170002C8 RID: 712
		// (get) Token: 0x0600166A RID: 5738 RVA: 0x000D3A9D File Offset: 0x000D1C9D
		public static float MinAudibleVolume
		{
			get
			{
				return 0.05f * SettingsManager.SoundsVolume;
			}
		}

		// Token: 0x0600166B RID: 5739 RVA: 0x000D3AAA File Offset: 0x000D1CAA
		public static void PlaySound(string name, float volume, float pitch, float pan)
		{
		}

		// Token: 0x0600166C RID: 5740 RVA: 0x000D3AAC File Offset: 0x000D1CAC
		public static void Initialize()
		{
			AudioManager.BufferCaches.Clear();
		}

		// Token: 0x0600166D RID: 5741 RVA: 0x000D3AB8 File Offset: 0x000D1CB8
		public static float ToEnginePitch(float pitch)
		{
			return MathUtils.Pow(2f, pitch);
		}

		// Token: 0x04000EC2 RID: 3778
		public static Dictionary<string, SoundBuffer> BufferCaches = new Dictionary<string, SoundBuffer>();
	}
}
