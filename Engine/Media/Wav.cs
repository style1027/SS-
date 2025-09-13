using System;
using System.IO;
using System.Runtime.InteropServices;
using Engine.Serialization;

namespace Engine.Media
{
	// Token: 0x0200010C RID: 268
	public static class Wav
	{
		// Token: 0x06000A1C RID: 2588 RVA: 0x000334D8 File Offset: 0x000316D8
		public static bool IsWavStream(Stream stream)
		{
			BinaryReader binaryReader = new BinaryReader(stream);
			bool flag = stream.Length - stream.Position >= (long)Utilities.SizeOf<Wav.WavHeader>();
			if (flag)
			{
				int num = binaryReader.ReadInt32();
				int num2 = binaryReader.ReadInt32();
				int num3 = binaryReader.ReadInt32();
				stream.Position -= 12L;
				bool flag2 = num == Wav.MakeFourCC("RIFF") && num2 != 0 && num3 == Wav.MakeFourCC("WAVE");
				if (flag2)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06000A1D RID: 2589 RVA: 0x00033568 File Offset: 0x00031768
		public static Wav.WavInfo GetInfo(Stream stream)
		{
			Wav.FmtHeader fmtHeader;
			Wav.DataHeader dataHeader;
			long num;
			Wav.ReadHeaders(stream, out fmtHeader, out dataHeader, out num);
			return new Wav.WavInfo
			{
				ChannelsCount = (int)fmtHeader.ChannelsCount,
				SamplingFrequency = fmtHeader.SamplingFrequency,
				BytesCount = dataHeader.DataSize
			};
		}

		// Token: 0x06000A1E RID: 2590 RVA: 0x000335BC File Offset: 0x000317BC
		public static StreamingSource Stream(Stream stream)
		{
			return new Wav.WavStreamingSource(stream, false);
		}

		// Token: 0x06000A1F RID: 2591 RVA: 0x000335D8 File Offset: 0x000317D8
		public static SoundData Load(Stream stream)
		{
			Wav.FmtHeader fmtHeader;
			Wav.DataHeader dataHeader;
			long dataStart;
			Wav.ReadHeaders(stream, out fmtHeader, out dataHeader, out dataStart);
			stream.Position = dataStart;
			SoundData soundData = new SoundData((int)fmtHeader.ChannelsCount, fmtHeader.SamplingFrequency, dataHeader.DataSize);
			byte[] array = new byte[dataHeader.DataSize];
			bool flag = stream.Read(array, 0, array.Length) != array.Length;
			if (flag)
			{
				throw new InvalidOperationException("Truncated WAV data.");
			}
			Buffer.BlockCopy(array, 0, soundData.Data, 0, array.Length);
			return soundData;
		}

		// Token: 0x06000A20 RID: 2592 RVA: 0x00033664 File Offset: 0x00031864
		public static void Save(SoundData soundData, Stream stream)
		{
			bool flag = soundData == null;
			if (flag)
			{
				throw new ArgumentNullException("soundData");
			}
			bool flag2 = stream == null;
			if (flag2)
			{
				throw new ArgumentNullException("stream");
			}
			EngineBinaryWriter engineBinaryWriter = new EngineBinaryWriter(stream, false);
			engineBinaryWriter.WriteStruct<Wav.WavHeader>(new Wav.WavHeader
			{
				Riff = Wav.MakeFourCC("RIFF"),
				FileSize = Utilities.SizeOf<Wav.WavHeader>() + Utilities.SizeOf<Wav.FmtHeader>() + Utilities.SizeOf<Wav.DataHeader>() + soundData.Data.Length,
				Wave = Wav.MakeFourCC("WAVE")
			});
			engineBinaryWriter.WriteStruct<Wav.FmtHeader>(new Wav.FmtHeader
			{
				Fmt = Wav.MakeFourCC("fmt "),
				FormatSize = 16,
				Type = 1,
				ChannelsCount = (short)soundData.ChannelsCount,
				SamplingFrequency = soundData.SamplingFrequency,
				BytesPerSecond = soundData.ChannelsCount * 2 * soundData.SamplingFrequency,
				BytesPerSample = (short)(soundData.ChannelsCount * 2),
				BitsPerChannel = 16
			});
			engineBinaryWriter.WriteStruct<Wav.DataHeader>(new Wav.DataHeader
			{
				Data = Wav.MakeFourCC("data"),
				DataSize = soundData.Data.Length * 2
			});
			byte[] array = new byte[soundData.Data.Length * 2];
			Buffer.BlockCopy(soundData.Data, 0, array, 0, array.Length);
			stream.Write(array, 0, array.Length);
		}

		// Token: 0x06000A21 RID: 2593 RVA: 0x000337DC File Offset: 0x000319DC
		private static void ReadHeaders(Stream stream, out Wav.FmtHeader fmtHeader, out Wav.DataHeader dataHeader, out long dataStart)
		{
			bool flag3 = stream == null;
			if (flag3)
			{
				throw new ArgumentNullException("stream");
			}
			bool flag4 = !BitConverter.IsLittleEndian;
			if (flag4)
			{
				throw new InvalidOperationException("Unsupported system endianness.");
			}
			bool flag5 = !Wav.IsWavStream(stream);
			if (flag5)
			{
				throw new InvalidOperationException("Invalid WAV header.");
			}
			EngineBinaryReader engineBinaryReader = new EngineBinaryReader(stream, false);
			fmtHeader = default(Wav.FmtHeader);
			dataHeader = default(Wav.DataHeader);
			dataStart = 0L;
			stream.Position += 12L;
			bool flag = false;
			bool flag2 = false;
			while (!flag || !flag2)
			{
				int num = engineBinaryReader.ReadInt32();
				bool flag6 = num == Wav.MakeFourCC("fmt ");
				if (flag6)
				{
					stream.Position -= 4L;
					fmtHeader = engineBinaryReader.ReadStruct<Wav.FmtHeader>();
					flag = true;
				}
				else
				{
					bool flag7 = num == Wav.MakeFourCC("data");
					if (flag7)
					{
						stream.Position -= 4L;
						dataHeader = engineBinaryReader.ReadStruct<Wav.DataHeader>();
						dataStart = stream.Position;
						flag2 = true;
					}
					else
					{
						int num2 = engineBinaryReader.ReadInt32();
						stream.Position += (long)num2;
					}
				}
			}
			bool flag8 = fmtHeader.Type != 1 || fmtHeader.ChannelsCount < 1 || fmtHeader.ChannelsCount > 2 || fmtHeader.SamplingFrequency < 8000 || fmtHeader.SamplingFrequency > 48000 || fmtHeader.BitsPerChannel != 16;
			if (flag8)
			{
				throw new InvalidOperationException("Unsupported WAV format.");
			}
		}

		// Token: 0x06000A22 RID: 2594 RVA: 0x0003396C File Offset: 0x00031B6C
		private static int MakeFourCC(string text)
		{
			return (int)((int)text[3] << 24 | (int)text[2] << 16 | (int)text[1] << 8 | text[0]);
		}

		// Token: 0x020001AD RID: 429
		public class WavStreamingSource : StreamingSource
		{
			// Token: 0x170001D2 RID: 466
			// (get) Token: 0x06000DB6 RID: 3510 RVA: 0x00043ABF File Offset: 0x00041CBF
			public override int ChannelsCount
			{
				get
				{
					return this.m_channelsCount;
				}
			}

			// Token: 0x170001D3 RID: 467
			// (get) Token: 0x06000DB7 RID: 3511 RVA: 0x00043AC7 File Offset: 0x00041CC7
			public override int SamplingFrequency
			{
				get
				{
					return this.m_samplingFrequency;
				}
			}

			// Token: 0x170001D4 RID: 468
			// (get) Token: 0x06000DB8 RID: 3512 RVA: 0x00043ACF File Offset: 0x00041CCF
			public override long BytesCount
			{
				get
				{
					return this.m_bytesCount;
				}
			}

			// Token: 0x170001D5 RID: 469
			// (get) Token: 0x06000DB9 RID: 3513 RVA: 0x00043AD8 File Offset: 0x00041CD8
			// (set) Token: 0x06000DBA RID: 3514 RVA: 0x00043AF0 File Offset: 0x00041CF0
			public override long Position
			{
				get
				{
					return this.m_position;
				}
				set
				{
					bool canSeek = this.m_stream.CanSeek;
					if (!canSeek)
					{
						throw new NotSupportedException("Underlying stream cannot be seeked.");
					}
					long num = value * (long)this.ChannelsCount * 2L;
					bool flag = num < 0L || num > this.BytesCount;
					if (flag)
					{
						throw new ArgumentOutOfRangeException();
					}
					this.m_stream.Position = (long)Utilities.SizeOf<Wav.WavHeader>() + num;
					this.m_position = value;
				}
			}

			// Token: 0x06000DBB RID: 3515 RVA: 0x00043B60 File Offset: 0x00041D60
			public WavStreamingSource(Stream stream, bool leaveOpen = false)
			{
				this.m_stream = stream;
				this.m_leaveOpen = leaveOpen;
				Wav.FmtHeader fmtHeader;
				Wav.DataHeader dataHeader;
				long dataStart;
				Wav.ReadHeaders(stream, out fmtHeader, out dataHeader, out dataStart);
				this.m_channelsCount = (int)fmtHeader.ChannelsCount;
				this.m_samplingFrequency = fmtHeader.SamplingFrequency;
				this.m_bytesCount = (long)dataHeader.DataSize;
				stream.Position = dataStart;
			}

			// Token: 0x06000DBC RID: 3516 RVA: 0x00043BC0 File Offset: 0x00041DC0
			public override void Dispose()
			{
				bool flag = !this.m_leaveOpen;
				if (flag)
				{
					this.m_stream.Dispose();
				}
				this.m_stream = null;
			}

			// Token: 0x06000DBD RID: 3517 RVA: 0x00043BF0 File Offset: 0x00041DF0
			public override int Read(byte[] buffer, int offset, int count)
			{
				bool flag = count % (2 * this.ChannelsCount) != 0;
				if (flag)
				{
					throw new InvalidOperationException("Cannot read partial samples.");
				}
				count = (int)MathUtils.Min((long)count, this.m_bytesCount - this.m_position * 2L * (long)this.ChannelsCount);
				int num = this.m_stream.Read(buffer, offset, count);
				this.m_position += (long)(num / 2 / this.ChannelsCount);
				return num;
			}

			// Token: 0x06000DBE RID: 3518 RVA: 0x00043C6C File Offset: 0x00041E6C
			public override StreamingSource Duplicate()
			{
				MemoryStream memoryStream = new MemoryStream();
				this.m_stream.Position = 0L;
				this.m_stream.CopyTo(memoryStream);
				return new Wav.WavStreamingSource(memoryStream, false);
			}

			// Token: 0x0400074B RID: 1867
			private Stream m_stream;

			// Token: 0x0400074C RID: 1868
			private bool m_leaveOpen;

			// Token: 0x0400074D RID: 1869
			private int m_channelsCount;

			// Token: 0x0400074E RID: 1870
			private int m_samplingFrequency;

			// Token: 0x0400074F RID: 1871
			private long m_bytesCount;

			// Token: 0x04000750 RID: 1872
			private long m_position;
		}

		// Token: 0x020001AE RID: 430
		public struct WavInfo
		{
			// Token: 0x04000751 RID: 1873
			public int ChannelsCount;

			// Token: 0x04000752 RID: 1874
			public int SamplingFrequency;

			// Token: 0x04000753 RID: 1875
			public int BytesCount;
		}

		// Token: 0x020001AF RID: 431
		[StructLayout(LayoutKind.Sequential, Pack = 1)]
		private struct WavHeader
		{
			// Token: 0x04000754 RID: 1876
			public int Riff;

			// Token: 0x04000755 RID: 1877
			public int FileSize;

			// Token: 0x04000756 RID: 1878
			public int Wave;
		}

		// Token: 0x020001B0 RID: 432
		[StructLayout(LayoutKind.Sequential, Pack = 1)]
		private struct FmtHeader
		{
			// Token: 0x04000757 RID: 1879
			public int Fmt;

			// Token: 0x04000758 RID: 1880
			public int FormatSize;

			// Token: 0x04000759 RID: 1881
			public short Type;

			// Token: 0x0400075A RID: 1882
			public short ChannelsCount;

			// Token: 0x0400075B RID: 1883
			public int SamplingFrequency;

			// Token: 0x0400075C RID: 1884
			public int BytesPerSecond;

			// Token: 0x0400075D RID: 1885
			public short BytesPerSample;

			// Token: 0x0400075E RID: 1886
			public short BitsPerChannel;
		}

		// Token: 0x020001B1 RID: 433
		[StructLayout(LayoutKind.Sequential, Pack = 1)]
		private struct DataHeader
		{
			// Token: 0x0400075F RID: 1887
			public int Data;

			// Token: 0x04000760 RID: 1888
			public int DataSize;
		}
	}
}
