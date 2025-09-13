using System;
using System.IO;

namespace Engine.Media
{
	// Token: 0x02000109 RID: 265
	public class SoundData
	{
		// Token: 0x1700011C RID: 284
		// (get) Token: 0x060009FE RID: 2558 RVA: 0x0003307F File Offset: 0x0003127F
		// (set) Token: 0x060009FF RID: 2559 RVA: 0x00033087 File Offset: 0x00031287
		public int ChannelsCount { get; private set; }

		// Token: 0x1700011D RID: 285
		// (get) Token: 0x06000A00 RID: 2560 RVA: 0x00033090 File Offset: 0x00031290
		// (set) Token: 0x06000A01 RID: 2561 RVA: 0x00033098 File Offset: 0x00031298
		public int SamplingFrequency { get; private set; }

		// Token: 0x1700011E RID: 286
		// (get) Token: 0x06000A02 RID: 2562 RVA: 0x000330A1 File Offset: 0x000312A1
		// (set) Token: 0x06000A03 RID: 2563 RVA: 0x000330A9 File Offset: 0x000312A9
		public short[] Data { get; private set; }

		// Token: 0x06000A04 RID: 2564 RVA: 0x000330B4 File Offset: 0x000312B4
		public SoundData(int channelsCount, int samplingFrequency, int bytesCount)
		{
			bool flag = channelsCount < 1 || channelsCount > 2;
			if (flag)
			{
				throw new ArgumentOutOfRangeException("channelsCount");
			}
			bool flag2 = samplingFrequency < 8000 || samplingFrequency > 48000;
			if (flag2)
			{
				throw new ArgumentOutOfRangeException("samplingFrequency");
			}
			bool flag3 = bytesCount < 0 || bytesCount % (2 * channelsCount) != 0;
			if (flag3)
			{
				throw new ArgumentOutOfRangeException("bytesCount");
			}
			this.ChannelsCount = channelsCount;
			this.SamplingFrequency = samplingFrequency;
			this.Data = new short[bytesCount / 2];
		}

		// Token: 0x06000A05 RID: 2565 RVA: 0x00033148 File Offset: 0x00031348
		public static SoundFileFormat DetermineFileFormat(string extension)
		{
			bool flag = extension.Equals(".wav", StringComparison.OrdinalIgnoreCase);
			SoundFileFormat result;
			if (flag)
			{
				result = SoundFileFormat.Wav;
			}
			else
			{
				bool flag2 = extension.Equals(".ogg", StringComparison.OrdinalIgnoreCase);
				if (!flag2)
				{
					throw new InvalidOperationException("Unsupported sound file format.");
				}
				result = SoundFileFormat.Ogg;
			}
			return result;
		}

		// Token: 0x06000A06 RID: 2566 RVA: 0x0003318C File Offset: 0x0003138C
		public static SoundFileFormat DetermineFileFormat(Stream stream)
		{
			bool flag = Wav.IsWavStream(stream);
			SoundFileFormat result;
			if (flag)
			{
				result = SoundFileFormat.Wav;
			}
			else
			{
				bool flag2 = Ogg.IsOggStream(stream);
				if (!flag2)
				{
					throw new InvalidOperationException("Unsupported sound file format.");
				}
				result = SoundFileFormat.Ogg;
			}
			return result;
		}

		// Token: 0x06000A07 RID: 2567 RVA: 0x000331C4 File Offset: 0x000313C4
		public static StreamingSource Stream(Stream stream, SoundFileFormat format)
		{
			StreamingSource result;
			if (format != SoundFileFormat.Wav)
			{
				if (format != SoundFileFormat.Ogg)
				{
					throw new InvalidOperationException("Unsupported sound file format.");
				}
				result = Ogg.Stream(stream, false);
			}
			else
			{
				result = Wav.Stream(stream);
			}
			return result;
		}

		// Token: 0x06000A08 RID: 2568 RVA: 0x00033200 File Offset: 0x00031400
		public static StreamingSource Stream(string fileName, SoundFileFormat format)
		{
			StreamingSource result;
			using (Stream stream = Storage.OpenFile(fileName, OpenFileMode.Read))
			{
				result = SoundData.Stream(stream, format);
			}
			return result;
		}

		// Token: 0x06000A09 RID: 2569 RVA: 0x00033240 File Offset: 0x00031440
		public static StreamingSource Stream(Stream stream)
		{
			PeekStream peekStream = new PeekStream(stream, 64);
			SoundFileFormat format = SoundData.DetermineFileFormat(peekStream.GetInitialBytesStream());
			return SoundData.Stream(peekStream, format);
		}

		// Token: 0x06000A0A RID: 2570 RVA: 0x00033270 File Offset: 0x00031470
		public static StreamingSource Stream(string fileName)
		{
			StreamingSource result;
			using (Stream stream = Storage.OpenFile(fileName, OpenFileMode.Read))
			{
				result = SoundData.Stream(stream);
			}
			return result;
		}

		// Token: 0x06000A0B RID: 2571 RVA: 0x000332AC File Offset: 0x000314AC
		public static SoundData Load(Stream stream, SoundFileFormat format)
		{
			SoundData result;
			if (format != SoundFileFormat.Wav)
			{
				if (format != SoundFileFormat.Ogg)
				{
					throw new InvalidOperationException("Unsupported sound file format.");
				}
				result = Ogg.Load(stream);
			}
			else
			{
				result = Wav.Load(stream);
			}
			return result;
		}

		// Token: 0x06000A0C RID: 2572 RVA: 0x000332E8 File Offset: 0x000314E8
		public static SoundData Load(string fileName, SoundFileFormat format)
		{
			SoundData result;
			using (Stream stream = Storage.OpenFile(fileName, OpenFileMode.Read))
			{
				result = SoundData.Load(stream, format);
			}
			return result;
		}

		// Token: 0x06000A0D RID: 2573 RVA: 0x00033328 File Offset: 0x00031528
		public static SoundData Load(Stream stream)
		{
			PeekStream peekStream = new PeekStream(stream, 64);
			SoundFileFormat format = SoundData.DetermineFileFormat(peekStream.GetInitialBytesStream());
			return SoundData.Load(peekStream, format);
		}

		// Token: 0x06000A0E RID: 2574 RVA: 0x00033358 File Offset: 0x00031558
		public static SoundData Load(string fileName)
		{
			SoundData result;
			using (Stream stream = Storage.OpenFile(fileName, OpenFileMode.Read))
			{
				result = SoundData.Load(stream);
			}
			return result;
		}

		// Token: 0x06000A0F RID: 2575 RVA: 0x00033394 File Offset: 0x00031594
		public static void Save(SoundData soundData, Stream stream, SoundFileFormat format)
		{
			bool flag = format == SoundFileFormat.Wav;
			if (flag)
			{
				Wav.Save(soundData, stream);
				return;
			}
			throw new InvalidOperationException("Unsupported sound file format.");
		}

		// Token: 0x06000A10 RID: 2576 RVA: 0x000333C0 File Offset: 0x000315C0
		public static void Save(SoundData soundData, string fileName, SoundFileFormat format)
		{
			using (Stream stream = Storage.OpenFile(fileName, OpenFileMode.Create))
			{
				SoundData.Save(soundData, stream, format);
			}
		}

		// Token: 0x06000A11 RID: 2577 RVA: 0x00033400 File Offset: 0x00031600
		public static void StereoToMono(SoundData soundData)
		{
			bool flag = soundData.ChannelsCount != 2;
			if (flag)
			{
				throw new InvalidOperationException("SoundData is not stereo.");
			}
			short[] array = new short[soundData.Data.Length / 2];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = (soundData.Data[2 * i] + soundData.Data[2 * i + 1]) / 2;
			}
			soundData.ChannelsCount = 1;
			soundData.Data = array;
		}
	}
}
