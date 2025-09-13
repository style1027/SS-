using System;
using System.IO;
using NVorbis;

namespace Engine.Media
{
	// Token: 0x02000106 RID: 262
	public static class Ogg
	{
		// Token: 0x060009E8 RID: 2536 RVA: 0x000320D0 File Offset: 0x000302D0
		public static bool IsOggStream(Stream stream)
		{
			long position = stream.Position;
			int num = stream.ReadByte();
			int num2 = stream.ReadByte();
			int num3 = stream.ReadByte();
			int num4 = stream.ReadByte();
			stream.Position = position;
			bool flag = num == 79 && num2 == 103 && num3 == 103;
			return flag && num4 == 83;
		}

		// Token: 0x060009E9 RID: 2537 RVA: 0x00032134 File Offset: 0x00030334
		public static StreamingSource Stream(Stream stream, bool leaveOpen = false)
		{
			bool flag = stream == null;
			if (flag)
			{
				throw new ArgumentNullException("stream");
			}
			return new Ogg.OggStreamingSource(stream, leaveOpen);
		}

		// Token: 0x060009EA RID: 2538 RVA: 0x00032164 File Offset: 0x00030364
		public static SoundData Load(Stream stream)
		{
			SoundData result;
			using (StreamingSource streamingSource = Ogg.Stream(stream, true))
			{
				bool flag = streamingSource.BytesCount > 2147483647L;
				if (flag)
				{
					throw new InvalidOperationException("Sound data too long.");
				}
				byte[] array = new byte[(int)streamingSource.BytesCount];
				streamingSource.Read(array, 0, array.Length);
				SoundData soundData = new SoundData(streamingSource.ChannelsCount, streamingSource.SamplingFrequency, array.Length);
				Buffer.BlockCopy(array, 0, soundData.Data, 0, array.Length);
				result = soundData;
			}
			return result;
		}

		// Token: 0x020001AA RID: 426
		public class OggStreamingSource : StreamingSource
		{
			// Token: 0x170001CE RID: 462
			// (get) Token: 0x06000DAD RID: 3501 RVA: 0x0004386B File Offset: 0x00041A6B
			public override int ChannelsCount
			{
				get
				{
					return this.m_reader.Channels;
				}
			}

			// Token: 0x170001CF RID: 463
			// (get) Token: 0x06000DAE RID: 3502 RVA: 0x00043878 File Offset: 0x00041A78
			public override int SamplingFrequency
			{
				get
				{
					return this.m_reader.SampleRate;
				}
			}

			// Token: 0x170001D0 RID: 464
			// (get) Token: 0x06000DAF RID: 3503 RVA: 0x00043888 File Offset: 0x00041A88
			// (set) Token: 0x06000DB0 RID: 3504 RVA: 0x000438A5 File Offset: 0x00041AA5
			public override long Position
			{
				get
				{
					return this.m_reader.DecodedPosition;
				}
				set
				{
					this.m_reader.DecodedPosition = value;
				}
			}

			// Token: 0x170001D1 RID: 465
			// (get) Token: 0x06000DB1 RID: 3505 RVA: 0x000438B5 File Offset: 0x00041AB5
			public override long BytesCount
			{
				get
				{
					return this.m_reader.TotalSamples * 2L;
				}
			}

			// Token: 0x06000DB2 RID: 3506 RVA: 0x000438C8 File Offset: 0x00041AC8
			public OggStreamingSource(Stream stream, bool leaveOpen = false)
			{
				MemoryStream memoryStream = new MemoryStream();
				stream.Position = 0L;
				stream.CopyTo(memoryStream);
				memoryStream.Position = 0L;
				this.m_stream = memoryStream;
				this.m_reader = new VorbisReader(this.m_stream, leaveOpen);
			}

			// Token: 0x06000DB3 RID: 3507 RVA: 0x00043926 File Offset: 0x00041B26
			public override void Dispose()
			{
				this.m_reader.Dispose();
			}

			// Token: 0x06000DB4 RID: 3508 RVA: 0x00043938 File Offset: 0x00041B38
			public override int Read(byte[] buffer, int offset, int count)
			{
				bool flag = buffer == null;
				if (flag)
				{
					throw new ArgumentNullException("buffer");
				}
				bool flag2 = offset < 0 || count < 0 || offset + count > buffer.Length;
				if (flag2)
				{
					throw new InvalidOperationException("Invalid range.");
				}
				int num = 0;
				while (count >= 2)
				{
					int count2 = MathUtils.Min(count / 2, this.m_samples.Length);
					int num2 = this.m_reader.ReadSamples(this.m_samples, 0, count2);
					bool flag3 = num2 == 0;
					if (flag3)
					{
						break;
					}
					num += num2;
					bool isLittleEndian = BitConverter.IsLittleEndian;
					if (isLittleEndian)
					{
						for (int i = 0; i < num2; i++)
						{
							short num3 = (short)(this.m_samples[i] * 32767f);
							buffer[offset++] = (byte)num3;
							buffer[offset++] = (byte)(num3 >> 8);
						}
					}
					else
					{
						for (int j = 0; j < num2; j++)
						{
							short num4 = (short)(this.m_samples[j] * 32767f);
							buffer[offset++] = (byte)(num4 >> 8);
							buffer[offset++] = (byte)num4;
						}
					}
					count -= num2 * 2;
				}
				return num * 2;
			}

			// Token: 0x06000DB5 RID: 3509 RVA: 0x00043A7C File Offset: 0x00041C7C
			public override StreamingSource Duplicate()
			{
				MemoryStream memoryStream = new MemoryStream();
				this.m_stream.Position = 0L;
				this.m_stream.CopyTo(memoryStream);
				memoryStream.Position = 0L;
				return new Ogg.OggStreamingSource(memoryStream, false);
			}

			// Token: 0x0400073F RID: 1855
			private VorbisReader m_reader;

			// Token: 0x04000740 RID: 1856
			private Stream m_stream;

			// Token: 0x04000741 RID: 1857
			private float[] m_samples = new float[1024];
		}
	}
}
