using System;
using System.IO;
using Engine.Media;

namespace Engine.Audio
{
	// Token: 0x02000155 RID: 341
	public sealed class SoundBuffer : IDisposable
	{
		// Token: 0x170001B0 RID: 432
		// (get) Token: 0x06000CB5 RID: 3253 RVA: 0x0003ED11 File Offset: 0x0003CF11
		// (set) Token: 0x06000CB6 RID: 3254 RVA: 0x0003ED19 File Offset: 0x0003CF19
		public int ChannelsCount { get; private set; }

		// Token: 0x170001B1 RID: 433
		// (get) Token: 0x06000CB7 RID: 3255 RVA: 0x0003ED22 File Offset: 0x0003CF22
		// (set) Token: 0x06000CB8 RID: 3256 RVA: 0x0003ED2A File Offset: 0x0003CF2A
		public int SamplingFrequency { get; private set; }

		// Token: 0x170001B2 RID: 434
		// (get) Token: 0x06000CB9 RID: 3257 RVA: 0x0003ED33 File Offset: 0x0003CF33
		// (set) Token: 0x06000CBA RID: 3258 RVA: 0x0003ED3B File Offset: 0x0003CF3B
		public int SamplesCount { get; private set; }

		// Token: 0x170001B3 RID: 435
		// (get) Token: 0x06000CBB RID: 3259 RVA: 0x0003ED44 File Offset: 0x0003CF44
		// (set) Token: 0x06000CBC RID: 3260 RVA: 0x0003ED4C File Offset: 0x0003CF4C
		public int UseCount { get; internal set; }

		// Token: 0x06000CBD RID: 3261 RVA: 0x0003ED55 File Offset: 0x0003CF55
		public SoundBuffer(byte[] data, int startIndex, int itemsCount, int channelsCount, int samplingFrequency)
		{
			this.Initialize<byte>(data, startIndex, itemsCount, channelsCount, samplingFrequency);
			this.CreateBuffer<byte>(data, startIndex, itemsCount, channelsCount, samplingFrequency);
		}

		// Token: 0x06000CBE RID: 3262 RVA: 0x0003ED7B File Offset: 0x0003CF7B
		public SoundBuffer(short[] data, int startIndex, int itemsCount, int channelsCount, int samplingFrequency)
		{
			this.Initialize<short>(data, startIndex, itemsCount, channelsCount, samplingFrequency);
			this.CreateBuffer<short>(data, startIndex, itemsCount, channelsCount, samplingFrequency);
		}

		// Token: 0x06000CBF RID: 3263 RVA: 0x0003EDA4 File Offset: 0x0003CFA4
		public SoundBuffer(Stream stream, int bytesCount, int channelsCount, int samplingFrequency)
		{
			byte[] array = this.Initialize(stream, bytesCount, channelsCount, samplingFrequency);
			this.CreateBuffer<byte>(array, 0, array.Length, channelsCount, samplingFrequency);
		}

		// Token: 0x06000CC0 RID: 3264 RVA: 0x0003EDD4 File Offset: 0x0003CFD4
		private void InternalDispose()
		{
			bool flag = this.m_buffer != 0;
			if (flag)
			{
				this.m_buffer = 0;
			}
		}

		// Token: 0x06000CC1 RID: 3265 RVA: 0x0003EDF8 File Offset: 0x0003CFF8
		private void CreateBuffer<T>(T[] data, int startIndex, int itemsCount, int channelsCount, int samplingFrequency)
		{
		}

		// Token: 0x06000CC2 RID: 3266 RVA: 0x0003EDFC File Offset: 0x0003CFFC
		public void Dispose()
		{
			bool flag = this.UseCount != 0;
			if (flag)
			{
				throw new InvalidOperationException("Cannot dispose SoundBuffer which is in use.");
			}
			this.InternalDispose();
		}

		// Token: 0x06000CC3 RID: 3267 RVA: 0x0003EE2C File Offset: 0x0003D02C
		public static SoundBuffer Load(SoundData soundData)
		{
			return new SoundBuffer(soundData.Data, 0, soundData.Data.Length, soundData.ChannelsCount, soundData.SamplingFrequency);
		}

		// Token: 0x06000CC4 RID: 3268 RVA: 0x0003EE60 File Offset: 0x0003D060
		public static SoundBuffer Load(Stream stream, SoundFileFormat format)
		{
			return SoundBuffer.Load(SoundData.Load(stream, format));
		}

		// Token: 0x06000CC5 RID: 3269 RVA: 0x0003EE80 File Offset: 0x0003D080
		public static SoundBuffer Load(string fileName, SoundFileFormat format)
		{
			return SoundBuffer.Load(SoundData.Load(fileName, format));
		}

		// Token: 0x06000CC6 RID: 3270 RVA: 0x0003EEA0 File Offset: 0x0003D0A0
		public static SoundBuffer Load(Stream stream)
		{
			return SoundBuffer.Load(SoundData.Load(stream));
		}

		// Token: 0x06000CC7 RID: 3271 RVA: 0x0003EEC0 File Offset: 0x0003D0C0
		public static SoundBuffer Load(string fileName)
		{
			return SoundBuffer.Load(SoundData.Load(fileName));
		}

		// Token: 0x06000CC8 RID: 3272 RVA: 0x0003EEE0 File Offset: 0x0003D0E0
		private void InitializeProperties(int samplesCount, int channelsCount, int samplingFrequency)
		{
			bool flag = samplesCount <= 0;
			if (flag)
			{
				throw new InvalidOperationException("Buffer cannot have zero samples.");
			}
			bool flag2 = channelsCount < 1 || channelsCount > 2;
			if (flag2)
			{
				throw new ArgumentOutOfRangeException("channelsCount");
			}
			bool flag3 = samplingFrequency < 8000 || samplingFrequency > 48000;
			if (flag3)
			{
				throw new ArgumentOutOfRangeException("samplingFrequency");
			}
			this.ChannelsCount = channelsCount;
			this.SamplingFrequency = samplingFrequency;
			this.SamplesCount = samplesCount;
		}

		// Token: 0x06000CC9 RID: 3273 RVA: 0x0003EF5C File Offset: 0x0003D15C
		private void Initialize<T>(T[] data, int startIndex, int itemsCount, int channelsCount, int samplingFrequency)
		{
			int num = Utilities.SizeOf<T>();
			this.InitializeProperties(itemsCount * num / channelsCount / 2, channelsCount, samplingFrequency);
			bool flag = data == null;
			if (flag)
			{
				throw new ArgumentNullException("data");
			}
			bool flag2 = startIndex + itemsCount > data.Length;
			if (flag2)
			{
				throw new ArgumentOutOfRangeException("itemsCount");
			}
		}

		// Token: 0x06000CCA RID: 3274 RVA: 0x0003EFB0 File Offset: 0x0003D1B0
		private byte[] Initialize(Stream stream, int bytesCount, int channelsCount, int samplingFrequency)
		{
			byte[] array = new byte[bytesCount];
			bool flag = stream.Read(array, 0, bytesCount) != bytesCount;
			if (flag)
			{
				throw new InvalidOperationException("Not enough data in stream.");
			}
			this.Initialize<byte>(array, 0, bytesCount, channelsCount, samplingFrequency);
			return array;
		}

		// Token: 0x040005F4 RID: 1524
		internal int m_buffer;
	}
}
