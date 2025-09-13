using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using NVorbis.Ogg;

namespace NVorbis
{
	// Token: 0x02000013 RID: 19
	internal class VorbisReader : IDisposable
	{
		// Token: 0x17000030 RID: 48
		// (get) Token: 0x060000B6 RID: 182 RVA: 0x000061A4 File Offset: 0x000043A4
		private VorbisStreamDecoder ActiveDecoder
		{
			get
			{
				bool flag = this._decoders == null;
				if (flag)
				{
					throw new ObjectDisposedException("VorbisReader");
				}
				return this._decoders[this._streamIdx];
			}
		}

		// Token: 0x17000031 RID: 49
		// (get) Token: 0x060000B7 RID: 183 RVA: 0x000061E0 File Offset: 0x000043E0
		public int Channels
		{
			get
			{
				return this.ActiveDecoder._channels;
			}
		}

		// Token: 0x17000032 RID: 50
		// (get) Token: 0x060000B8 RID: 184 RVA: 0x000061ED File Offset: 0x000043ED
		public int SampleRate
		{
			get
			{
				return this.ActiveDecoder._sampleRate;
			}
		}

		// Token: 0x17000033 RID: 51
		// (get) Token: 0x060000B9 RID: 185 RVA: 0x000061FA File Offset: 0x000043FA
		public int UpperBitrate
		{
			get
			{
				return this.ActiveDecoder._upperBitrate;
			}
		}

		// Token: 0x17000034 RID: 52
		// (get) Token: 0x060000BA RID: 186 RVA: 0x00006207 File Offset: 0x00004407
		public int NominalBitrate
		{
			get
			{
				return this.ActiveDecoder._nominalBitrate;
			}
		}

		// Token: 0x17000035 RID: 53
		// (get) Token: 0x060000BB RID: 187 RVA: 0x00006214 File Offset: 0x00004414
		public int LowerBitrate
		{
			get
			{
				return this.ActiveDecoder._lowerBitrate;
			}
		}

		// Token: 0x17000036 RID: 54
		// (get) Token: 0x060000BC RID: 188 RVA: 0x00006221 File Offset: 0x00004421
		public string Vendor
		{
			get
			{
				return this.ActiveDecoder._vendor;
			}
		}

		// Token: 0x17000037 RID: 55
		// (get) Token: 0x060000BD RID: 189 RVA: 0x0000622E File Offset: 0x0000442E
		public string[] Comments
		{
			get
			{
				return this.ActiveDecoder._comments;
			}
		}

		// Token: 0x17000038 RID: 56
		// (get) Token: 0x060000BE RID: 190 RVA: 0x0000623B File Offset: 0x0000443B
		public bool IsParameterChange
		{
			get
			{
				return this.ActiveDecoder.IsParameterChange;
			}
		}

		// Token: 0x17000039 RID: 57
		// (get) Token: 0x060000BF RID: 191 RVA: 0x00006248 File Offset: 0x00004448
		public long ContainerOverheadBits
		{
			get
			{
				return this.ActiveDecoder.ContainerBits;
			}
		}

		// Token: 0x1700003A RID: 58
		// (get) Token: 0x060000C0 RID: 192 RVA: 0x00006255 File Offset: 0x00004455
		// (set) Token: 0x060000C1 RID: 193 RVA: 0x0000625D File Offset: 0x0000445D
		public bool ClipSamples { get; set; }

		// Token: 0x1700003B RID: 59
		// (get) Token: 0x060000C2 RID: 194 RVA: 0x00006266 File Offset: 0x00004466
		public IVorbisStreamStatus[] Stats
		{
			get
			{
				return (from d in this._decoders
				select d).Cast<IVorbisStreamStatus>().ToArray<IVorbisStreamStatus>();
			}
		}

		// Token: 0x1700003C RID: 60
		// (get) Token: 0x060000C3 RID: 195 RVA: 0x0000629C File Offset: 0x0000449C
		public int StreamIndex
		{
			get
			{
				return this._streamIdx;
			}
		}

		// Token: 0x1700003D RID: 61
		// (get) Token: 0x060000C4 RID: 196 RVA: 0x000062A4 File Offset: 0x000044A4
		public int StreamCount
		{
			get
			{
				return this._decoders.Count;
			}
		}

		// Token: 0x1700003E RID: 62
		// (get) Token: 0x060000C5 RID: 197 RVA: 0x000062B4 File Offset: 0x000044B4
		// (set) Token: 0x060000C6 RID: 198 RVA: 0x000062DF File Offset: 0x000044DF
		public TimeSpan DecodedTime
		{
			get
			{
				return TimeSpan.FromSeconds((double)this.ActiveDecoder.CurrentPosition / (double)this.SampleRate);
			}
			set
			{
				this.ActiveDecoder.SeekTo((long)(value.TotalSeconds * (double)this.SampleRate));
			}
		}

		// Token: 0x1700003F RID: 63
		// (get) Token: 0x060000C7 RID: 199 RVA: 0x00006300 File Offset: 0x00004500
		// (set) Token: 0x060000C8 RID: 200 RVA: 0x0000631D File Offset: 0x0000451D
		public long DecodedPosition
		{
			get
			{
				return this.ActiveDecoder.CurrentPosition;
			}
			set
			{
				this.ActiveDecoder.SeekTo(value);
			}
		}

		// Token: 0x17000040 RID: 64
		// (get) Token: 0x060000C9 RID: 201 RVA: 0x00006330 File Offset: 0x00004530
		public TimeSpan TotalTime
		{
			get
			{
				VorbisStreamDecoder activeDecoder = this.ActiveDecoder;
				bool canSeek = activeDecoder.CanSeek;
				TimeSpan result;
				if (canSeek)
				{
					result = TimeSpan.FromSeconds((double)activeDecoder.GetLastGranulePos() / (double)activeDecoder._sampleRate);
				}
				else
				{
					result = TimeSpan.MaxValue;
				}
				return result;
			}
		}

		// Token: 0x17000041 RID: 65
		// (get) Token: 0x060000CA RID: 202 RVA: 0x00006370 File Offset: 0x00004570
		public long TotalSamples
		{
			get
			{
				VorbisStreamDecoder activeDecoder = this.ActiveDecoder;
				bool canSeek = activeDecoder.CanSeek;
				long result;
				if (canSeek)
				{
					result = activeDecoder.GetLastGranulePos();
				}
				else
				{
					result = long.MaxValue;
				}
				return result;
			}
		}

		// Token: 0x060000CB RID: 203 RVA: 0x000063A6 File Offset: 0x000045A6
		private VorbisReader()
		{
			this.ClipSamples = true;
			this._decoders = new List<VorbisStreamDecoder>();
			this._serials = new List<int>();
		}

		// Token: 0x060000CC RID: 204 RVA: 0x000063D0 File Offset: 0x000045D0
		public VorbisReader(Stream stream, bool closeStreamOnDispose) : this()
		{
			BufferedReadStream bufferedReadStream = new BufferedReadStream(stream)
			{
				CloseBaseStream = closeStreamOnDispose
			};
			ContainerReader containerReader = new ContainerReader(bufferedReadStream, closeStreamOnDispose);
			bool flag = !this.LoadContainer(containerReader);
			if (flag)
			{
				bufferedReadStream.Dispose();
				throw new InvalidDataException("Could not determine container type!");
			}
			this._containerReader = containerReader;
			bool flag2 = this._decoders.Count == 0;
			if (flag2)
			{
				throw new InvalidDataException("No Vorbis data found!");
			}
		}

		// Token: 0x060000CD RID: 205 RVA: 0x00006444 File Offset: 0x00004644
		public VorbisReader(IContainerReader containerReader) : this()
		{
			bool flag = !this.LoadContainer(containerReader);
			if (flag)
			{
				throw new InvalidDataException("Container did not initialize!");
			}
			this._containerReader = containerReader;
			bool flag2 = this._decoders.Count == 0;
			if (flag2)
			{
				throw new InvalidDataException("No Vorbis data found!");
			}
		}

		// Token: 0x060000CE RID: 206 RVA: 0x00006498 File Offset: 0x00004698
		public VorbisReader(IPacketProvider packetProvider) : this()
		{
			NewStreamEventArgs newStreamEventArgs = new NewStreamEventArgs(packetProvider);
			this.NewStream(this, newStreamEventArgs);
			bool ignoreStream = newStreamEventArgs.IgnoreStream;
			if (ignoreStream)
			{
				throw new InvalidDataException("No Vorbis data found!");
			}
		}

		// Token: 0x060000CF RID: 207 RVA: 0x000064D4 File Offset: 0x000046D4
		private bool LoadContainer(IContainerReader containerReader)
		{
			containerReader.NewStream += this.NewStream;
			bool flag = !containerReader.Init();
			bool result;
			if (flag)
			{
				containerReader.NewStream -= this.NewStream;
				result = false;
			}
			else
			{
				result = true;
			}
			return result;
		}

		// Token: 0x060000D0 RID: 208 RVA: 0x00006520 File Offset: 0x00004720
		private void NewStream(object sender, NewStreamEventArgs ea)
		{
			IPacketProvider packetProvider = ea.PacketProvider;
			VorbisStreamDecoder vorbisStreamDecoder = new VorbisStreamDecoder(packetProvider);
			bool flag = vorbisStreamDecoder.TryInit();
			if (flag)
			{
				this._decoders.Add(vorbisStreamDecoder);
				this._serials.Add(packetProvider.StreamSerial);
			}
			else
			{
				ea.IgnoreStream = true;
			}
		}

		// Token: 0x060000D1 RID: 209 RVA: 0x00006574 File Offset: 0x00004774
		public void Dispose()
		{
			bool flag = this._decoders != null;
			if (flag)
			{
				foreach (VorbisStreamDecoder decoder in this._decoders)
				{
					decoder.Dispose();
				}
				this._decoders.Clear();
				this._decoders = null;
			}
			bool flag2 = this._containerReader != null;
			if (flag2)
			{
				this._containerReader.NewStream -= this.NewStream;
				this._containerReader.Dispose();
				this._containerReader = null;
			}
		}

		// Token: 0x060000D2 RID: 210 RVA: 0x00006628 File Offset: 0x00004828
		public int ReadSamples(float[] buffer, int offset, int count)
		{
			bool flag = offset < 0;
			if (flag)
			{
				throw new ArgumentOutOfRangeException("offset");
			}
			bool flag2 = count < 0 || offset + count > buffer.Length;
			if (flag2)
			{
				throw new ArgumentOutOfRangeException("count");
			}
			count = this.ActiveDecoder.ReadSamples(buffer, offset, count);
			bool clipSamples = this.ClipSamples;
			if (clipSamples)
			{
				VorbisStreamDecoder vorbisStreamDecoder = this._decoders[this._streamIdx];
				int num = 0;
				while (num < count)
				{
					buffer[offset] = Utils.ClipValue(buffer[offset], ref vorbisStreamDecoder._clipped);
					num++;
					offset++;
				}
			}
			return count;
		}

		// Token: 0x060000D3 RID: 211 RVA: 0x000066CC File Offset: 0x000048CC
		public void ClearParameterChange()
		{
			this.ActiveDecoder.IsParameterChange = false;
		}

		// Token: 0x060000D4 RID: 212 RVA: 0x000066DC File Offset: 0x000048DC
		public bool FindNextStream()
		{
			bool flag = this._containerReader == null;
			return !flag && this._containerReader.FindNextStream();
		}

		// Token: 0x060000D5 RID: 213 RVA: 0x0000670C File Offset: 0x0000490C
		public bool SwitchStreams(int index)
		{
			bool flag = index < 0 || index >= this.StreamCount;
			if (flag)
			{
				throw new ArgumentOutOfRangeException("index");
			}
			bool flag2 = this._decoders == null;
			if (flag2)
			{
				throw new ObjectDisposedException("VorbisReader");
			}
			bool flag3 = this._streamIdx == index;
			bool result;
			if (flag3)
			{
				result = false;
			}
			else
			{
				VorbisStreamDecoder vorbisStreamDecoder = this._decoders[this._streamIdx];
				this._streamIdx = index;
				VorbisStreamDecoder vorbisStreamDecoder2 = this._decoders[this._streamIdx];
				bool flag4 = vorbisStreamDecoder._channels == vorbisStreamDecoder2._channels;
				result = (!flag4 || vorbisStreamDecoder._sampleRate != vorbisStreamDecoder2._sampleRate);
			}
			return result;
		}

		// Token: 0x04000050 RID: 80
		private int _streamIdx;

		// Token: 0x04000051 RID: 81
		private IContainerReader _containerReader;

		// Token: 0x04000052 RID: 82
		private List<VorbisStreamDecoder> _decoders;

		// Token: 0x04000053 RID: 83
		private List<int> _serials;
	}
}
