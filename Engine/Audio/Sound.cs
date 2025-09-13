using System;

namespace Engine.Audio
{
	// Token: 0x02000154 RID: 340
	public sealed class Sound : BaseSound
	{
		// Token: 0x170001AF RID: 431
		// (get) Token: 0x06000CAD RID: 3245 RVA: 0x0003EBDE File Offset: 0x0003CDDE
		public SoundBuffer SoundBuffer
		{
			get
			{
				return this.m_soundBuffer;
			}
		}

		// Token: 0x06000CAE RID: 3246 RVA: 0x0003EBE8 File Offset: 0x0003CDE8
		public override void Dispose()
		{
			base.Dispose();
			bool flag = this.m_soundBuffer != null;
			if (flag)
			{
				SoundBuffer soundBuffer = this.m_soundBuffer;
				int useCount = soundBuffer.UseCount - 1;
				soundBuffer.UseCount = useCount;
				this.m_soundBuffer = null;
			}
		}

		// Token: 0x06000CAF RID: 3247 RVA: 0x0003EC2C File Offset: 0x0003CE2C
		internal void Initialize(SoundBuffer soundBuffer)
		{
			bool flag = soundBuffer == null;
			if (flag)
			{
				throw new ArgumentNullException("soundBuffer");
			}
			this.m_soundBuffer = soundBuffer;
			SoundBuffer soundBuffer2 = this.m_soundBuffer;
			int useCount = soundBuffer2.UseCount + 1;
			soundBuffer2.UseCount = useCount;
		}

		// Token: 0x06000CB0 RID: 3248 RVA: 0x0003EC70 File Offset: 0x0003CE70
		public Sound(SoundBuffer soundBuffer, float volume = 1f, float pitch = 1f, float pan = 0f, bool isLooped = false, bool disposeOnStop = false)
		{
			bool flag = soundBuffer == null;
			if (flag)
			{
				throw new ArgumentNullException("soundBuffer");
			}
			this.Initialize(soundBuffer);
			base.ChannelsCount = soundBuffer.ChannelsCount;
			base.SamplingFrequency = soundBuffer.SamplingFrequency;
			base.Volume = volume;
			base.Pitch = pitch;
			base.Pan = pan;
			base.IsLooped = isLooped;
			base.DisposeOnStop = disposeOnStop;
			Mixer.m_soundsToStopPoll.Add(this);
		}

		// Token: 0x06000CB1 RID: 3249 RVA: 0x0003ECF2 File Offset: 0x0003CEF2
		internal override void InternalPlay()
		{
		}

		// Token: 0x06000CB2 RID: 3250 RVA: 0x0003ECF5 File Offset: 0x0003CEF5
		internal override void InternalPause()
		{
		}

		// Token: 0x06000CB3 RID: 3251 RVA: 0x0003ECF8 File Offset: 0x0003CEF8
		internal override void InternalStop()
		{
		}

		// Token: 0x06000CB4 RID: 3252 RVA: 0x0003ECFB File Offset: 0x0003CEFB
		internal override void InternalDispose()
		{
			base.InternalDispose();
			Mixer.m_soundsToStopPoll.Remove(this);
		}

		// Token: 0x040005F3 RID: 1523
		private SoundBuffer m_soundBuffer;
	}
}
