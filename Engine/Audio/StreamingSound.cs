using System;
using System.Threading;
using System.Threading.Tasks;
using Engine.Media;

namespace Engine.Audio
{
	// Token: 0x02000157 RID: 343
	public sealed class StreamingSound : BaseSound
	{
		// Token: 0x170001B4 RID: 436
		// (get) Token: 0x06000CCB RID: 3275 RVA: 0x0003EFF6 File Offset: 0x0003D1F6
		// (set) Token: 0x06000CCC RID: 3276 RVA: 0x0003EFFE File Offset: 0x0003D1FE
		public StreamingSource StreamingSource { get; private set; }

		// Token: 0x06000CCD RID: 3277 RVA: 0x0003F008 File Offset: 0x0003D208
		private int ReadStreamingSource(byte[] buffer, int count)
		{
			int num = 0;
			bool flag = this.StreamingSource.BytesCount > 0L;
			if (flag)
			{
				while (count > 0)
				{
					int num2 = this.StreamingSource.Read(buffer, num, count);
					bool flag2 = num2 > 0;
					if (flag2)
					{
						num += num2;
						count -= num2;
					}
					else
					{
						bool flag3 = !this.m_isLooped;
						if (flag3)
						{
							break;
						}
						this.StreamingSource.Position = 0L;
					}
				}
			}
			return num;
		}

		// Token: 0x06000CCE RID: 3278 RVA: 0x0003F088 File Offset: 0x0003D288
		private void VerifyStreamingSource(StreamingSource streamingSource)
		{
			bool flag = streamingSource == null;
			if (flag)
			{
				throw new ArgumentNullException("streamingSource");
			}
			bool flag2 = streamingSource.ChannelsCount < 1 || streamingSource.ChannelsCount > 2;
			if (flag2)
			{
				throw new InvalidOperationException("Unsupported channels count.");
			}
			bool flag3 = streamingSource.SamplingFrequency < 8000 || streamingSource.SamplingFrequency > 48000;
			if (flag3)
			{
				throw new InvalidOperationException("Unsupported frequency.");
			}
		}

		// Token: 0x06000CCF RID: 3279 RVA: 0x0003F0FC File Offset: 0x0003D2FC
		public StreamingSound(StreamingSource streamingSource, float volume = 1f, float pitch = 1f, float pan = 0f, bool isLooped = false, bool disposeOnStop = false, float bufferDuration = 0.3f)
		{
			this.VerifyStreamingSource(streamingSource);
			this.StreamingSource = streamingSource;
			base.ChannelsCount = streamingSource.ChannelsCount;
			base.SamplingFrequency = streamingSource.SamplingFrequency;
			base.Volume = volume;
			base.Pitch = pitch;
			base.Pan = pan;
			base.IsLooped = isLooped;
			base.DisposeOnStop = disposeOnStop;
			this.m_bufferDuration = MathUtils.Clamp(bufferDuration, 0.01f, 10f);
		}

		// Token: 0x06000CD0 RID: 3280 RVA: 0x0003F189 File Offset: 0x0003D389
		internal override void InternalPlay()
		{
		}

		// Token: 0x06000CD1 RID: 3281 RVA: 0x0003F18C File Offset: 0x0003D38C
		internal override void InternalPause()
		{
		}

		// Token: 0x06000CD2 RID: 3282 RVA: 0x0003F18F File Offset: 0x0003D38F
		internal override void InternalStop()
		{
			this.StreamingSource.Position = 0L;
			this.m_noMoreData = false;
		}

		// Token: 0x06000CD3 RID: 3283 RVA: 0x0003F1A8 File Offset: 0x0003D3A8
		internal override void InternalDispose()
		{
			bool flag = this.m_stopTaskEvent != null && this.m_task != null;
			if (flag)
			{
				this.m_stopTaskEvent.Set();
				this.m_task.Wait();
				this.m_task = null;
				this.m_stopTaskEvent.Dispose();
				this.m_stopTaskEvent = null;
			}
			bool flag2 = this.StreamingSource != null;
			if (flag2)
			{
				this.StreamingSource.Dispose();
				this.StreamingSource = null;
			}
			base.InternalDispose();
		}

		// Token: 0x06000CD4 RID: 3284 RVA: 0x0003F22C File Offset: 0x0003D42C
		private void StreamingThreadFunction()
		{
		}

		// Token: 0x040005FE RID: 1534
		private Task m_task;

		// Token: 0x040005FF RID: 1535
		private ManualResetEvent m_stopTaskEvent = new ManualResetEvent(false);

		// Token: 0x04000600 RID: 1536
		private bool m_noMoreData;

		// Token: 0x04000601 RID: 1537
		private float m_bufferDuration;
	}
}
