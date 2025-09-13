using System;

namespace Engine.Audio
{
	// Token: 0x02000153 RID: 339
	public abstract class BaseSound : IDisposable
	{
		// Token: 0x170001A7 RID: 423
		// (get) Token: 0x06000C91 RID: 3217 RVA: 0x0003E80D File Offset: 0x0003CA0D
		// (set) Token: 0x06000C92 RID: 3218 RVA: 0x0003E815 File Offset: 0x0003CA15
		public SoundState State { get; internal set; }

		// Token: 0x170001A8 RID: 424
		// (get) Token: 0x06000C93 RID: 3219 RVA: 0x0003E81E File Offset: 0x0003CA1E
		// (set) Token: 0x06000C94 RID: 3220 RVA: 0x0003E826 File Offset: 0x0003CA26
		public int ChannelsCount { get; internal set; }

		// Token: 0x170001A9 RID: 425
		// (get) Token: 0x06000C95 RID: 3221 RVA: 0x0003E82F File Offset: 0x0003CA2F
		// (set) Token: 0x06000C96 RID: 3222 RVA: 0x0003E837 File Offset: 0x0003CA37
		public int SamplingFrequency { get; internal set; }

		// Token: 0x170001AA RID: 426
		// (get) Token: 0x06000C97 RID: 3223 RVA: 0x0003E840 File Offset: 0x0003CA40
		// (set) Token: 0x06000C98 RID: 3224 RVA: 0x0003E858 File Offset: 0x0003CA58
		public float Volume
		{
			get
			{
				return this.m_volume;
			}
			set
			{
				value = MathUtils.Saturate(value);
				bool flag = value != this.m_volume;
				if (flag)
				{
					this.InternalSetVolume(value);
					this.m_volume = value;
				}
			}
		}

		// Token: 0x170001AB RID: 427
		// (get) Token: 0x06000C99 RID: 3225 RVA: 0x0003E890 File Offset: 0x0003CA90
		// (set) Token: 0x06000C9A RID: 3226 RVA: 0x0003E8A8 File Offset: 0x0003CAA8
		public float Pitch
		{
			get
			{
				return this.m_pitch;
			}
			set
			{
				value = MathUtils.Clamp(value, 0.5f, 2f);
				bool flag = value != this.m_pitch;
				if (flag)
				{
					this.InternalSetPitch(value);
					this.m_pitch = value;
				}
			}
		}

		// Token: 0x170001AC RID: 428
		// (get) Token: 0x06000C9B RID: 3227 RVA: 0x0003E8EC File Offset: 0x0003CAEC
		// (set) Token: 0x06000C9C RID: 3228 RVA: 0x0003E904 File Offset: 0x0003CB04
		public float Pan
		{
			get
			{
				return this.m_pan;
			}
			set
			{
				bool flag = this.ChannelsCount == 1;
				if (flag)
				{
					value = MathUtils.Clamp(value, -1f, 1f);
					bool flag2 = value != this.m_pan;
					if (flag2)
					{
						this.InternalSetPan(value);
						this.m_pan = value;
					}
				}
			}
		}

		// Token: 0x170001AD RID: 429
		// (get) Token: 0x06000C9D RID: 3229 RVA: 0x0003E954 File Offset: 0x0003CB54
		// (set) Token: 0x06000C9E RID: 3230 RVA: 0x0003E96C File Offset: 0x0003CB6C
		public bool IsLooped
		{
			get
			{
				return this.m_isLooped;
			}
			set
			{
				object stateSync = this.m_stateSync;
				lock (stateSync)
				{
					bool flag2 = this.State == SoundState.Stopped;
					if (flag2)
					{
						this.m_isLooped = value;
					}
				}
			}
		}

		// Token: 0x170001AE RID: 430
		// (get) Token: 0x06000C9F RID: 3231 RVA: 0x0003E9C4 File Offset: 0x0003CBC4
		// (set) Token: 0x06000CA0 RID: 3232 RVA: 0x0003E9DC File Offset: 0x0003CBDC
		public bool DisposeOnStop
		{
			get
			{
				return this.m_disposeOnStop;
			}
			set
			{
				object stateSync = this.m_stateSync;
				lock (stateSync)
				{
					bool flag2 = this.State == SoundState.Stopped;
					if (flag2)
					{
						this.m_disposeOnStop = value;
					}
				}
			}
		}

		// Token: 0x06000CA1 RID: 3233 RVA: 0x0003EA34 File Offset: 0x0003CC34
		public void Play()
		{
			object stateSync = this.m_stateSync;
			lock (stateSync)
			{
				bool flag2 = this.State == SoundState.Stopped || this.State == SoundState.Paused;
				if (flag2)
				{
					this.State = SoundState.Playing;
					this.InternalPlay();
				}
			}
		}

		// Token: 0x06000CA2 RID: 3234 RVA: 0x0003EA9C File Offset: 0x0003CC9C
		public void Pause()
		{
			object stateSync = this.m_stateSync;
			lock (stateSync)
			{
				bool flag2 = this.State == SoundState.Playing;
				if (flag2)
				{
					this.State = SoundState.Paused;
					this.InternalPause();
				}
			}
		}

		// Token: 0x06000CA3 RID: 3235 RVA: 0x0003EAFC File Offset: 0x0003CCFC
		public void Stop()
		{
			bool disposeOnStop = this.m_disposeOnStop;
			if (disposeOnStop)
			{
				this.Dispose();
			}
			object stateSync = this.m_stateSync;
			lock (stateSync)
			{
				bool flag2 = this.State == SoundState.Playing || this.State == SoundState.Paused;
				if (flag2)
				{
					this.State = SoundState.Stopped;
					this.InternalStop();
				}
			}
		}

		// Token: 0x06000CA4 RID: 3236 RVA: 0x0003EB78 File Offset: 0x0003CD78
		public virtual void Dispose()
		{
			bool flag = this.State != SoundState.Disposed;
			if (flag)
			{
				this.State = SoundState.Disposed;
				this.InternalDispose();
			}
		}

		// Token: 0x06000CA5 RID: 3237 RVA: 0x0003EBA7 File Offset: 0x0003CDA7
		internal BaseSound()
		{
		}

		// Token: 0x06000CA6 RID: 3238 RVA: 0x0003EBD2 File Offset: 0x0003CDD2
		private void InternalSetVolume(float volume)
		{
		}

		// Token: 0x06000CA7 RID: 3239 RVA: 0x0003EBD5 File Offset: 0x0003CDD5
		private void InternalSetPitch(float pitch)
		{
		}

		// Token: 0x06000CA8 RID: 3240 RVA: 0x0003EBD8 File Offset: 0x0003CDD8
		private void InternalSetPan(float pan)
		{
		}

		// Token: 0x06000CA9 RID: 3241
		internal abstract void InternalPlay();

		// Token: 0x06000CAA RID: 3242
		internal abstract void InternalPause();

		// Token: 0x06000CAB RID: 3243
		internal abstract void InternalStop();

		// Token: 0x06000CAC RID: 3244 RVA: 0x0003EBDB File Offset: 0x0003CDDB
		internal virtual void InternalDispose()
		{
		}

		// Token: 0x040005E9 RID: 1513
		private float m_volume = 1f;

		// Token: 0x040005EA RID: 1514
		private float m_pitch = 1f;

		// Token: 0x040005EB RID: 1515
		private float m_pan;

		// Token: 0x040005EC RID: 1516
		internal object m_stateSync = new object();

		// Token: 0x040005ED RID: 1517
		internal bool m_isLooped;

		// Token: 0x040005EE RID: 1518
		internal bool m_disposeOnStop;

		// Token: 0x040005EF RID: 1519
		internal int m_source;
	}
}
