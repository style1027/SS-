using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;

namespace NVorbis
{
	// Token: 0x02000015 RID: 21
	internal class VorbisStreamDecoder : IVorbisStreamStatus, IDisposable
	{
		// Token: 0x17000042 RID: 66
		// (get) Token: 0x060000DC RID: 220 RVA: 0x00006934 File Offset: 0x00004B34
		// (set) Token: 0x060000DD RID: 221 RVA: 0x0000694C File Offset: 0x00004B4C
		internal bool IsParameterChange
		{
			get
			{
				return this._isParameterChange;
			}
			set
			{
				if (value)
				{
					throw new InvalidOperationException("Only clearing is supported!");
				}
				this._isParameterChange = value;
			}
		}

		// Token: 0x17000043 RID: 67
		// (get) Token: 0x060000DE RID: 222 RVA: 0x00006972 File Offset: 0x00004B72
		internal bool CanSeek
		{
			get
			{
				return this._packetProvider.CanSeek;
			}
		}

		// Token: 0x17000044 RID: 68
		// (get) Token: 0x060000DF RID: 223 RVA: 0x00006980 File Offset: 0x00004B80
		// (set) Token: 0x060000E0 RID: 224 RVA: 0x00006998 File Offset: 0x00004B98
		internal long CurrentPosition
		{
			get
			{
				return this._reportedPosition;
			}
			private set
			{
				this._reportedPosition = value;
				this._currentPosition = value;
				this._preparedLength = 0;
				this._eosFound = false;
				this.ResetDecoder(false);
				this._prevBuffer = null;
			}
		}

		// Token: 0x17000045 RID: 69
		// (get) Token: 0x060000E1 RID: 225 RVA: 0x000069C6 File Offset: 0x00004BC6
		internal long ContainerBits
		{
			get
			{
				return this._packetProvider.ContainerBits;
			}
		}

		// Token: 0x17000046 RID: 70
		// (get) Token: 0x060000E2 RID: 226 RVA: 0x000069D4 File Offset: 0x00004BD4
		public int EffectiveBitRate
		{
			get
			{
				bool flag = this._samples == 0L;
				int result;
				if (flag)
				{
					result = 0;
				}
				else
				{
					double num = (double)(this._currentPosition - (long)this._preparedLength) / (double)this._sampleRate;
					result = (int)((double)this.AudioBits / num);
				}
				return result;
			}
		}

		// Token: 0x17000047 RID: 71
		// (get) Token: 0x060000E3 RID: 227 RVA: 0x00006A1C File Offset: 0x00004C1C
		public int InstantBitRate
		{
			get
			{
				int num = this._sampleCountHistory.Sum();
				bool flag = num > 0;
				int result;
				if (flag)
				{
					result = (int)((long)this._bitsPerPacketHistory.Sum() * (long)this._sampleRate / (long)num);
				}
				else
				{
					result = -1;
				}
				return result;
			}
		}

		// Token: 0x17000048 RID: 72
		// (get) Token: 0x060000E4 RID: 228 RVA: 0x00006A5F File Offset: 0x00004C5F
		public TimeSpan PageLatency
		{
			get
			{
				return TimeSpan.FromTicks(this._sw.ElapsedTicks / (long)this.PagesRead);
			}
		}

		// Token: 0x17000049 RID: 73
		// (get) Token: 0x060000E5 RID: 229 RVA: 0x00006A79 File Offset: 0x00004C79
		public TimeSpan PacketLatency
		{
			get
			{
				return TimeSpan.FromTicks(this._sw.ElapsedTicks / (long)this._packetCount);
			}
		}

		// Token: 0x1700004A RID: 74
		// (get) Token: 0x060000E6 RID: 230 RVA: 0x00006A93 File Offset: 0x00004C93
		public TimeSpan SecondLatency
		{
			get
			{
				return TimeSpan.FromTicks(this._sw.ElapsedTicks / this._samples * (long)this._sampleRate);
			}
		}

		// Token: 0x1700004B RID: 75
		// (get) Token: 0x060000E7 RID: 231 RVA: 0x00006AB4 File Offset: 0x00004CB4
		public long OverheadBits
		{
			get
			{
				return this._glueBits + this._metaBits + this._timeHdrBits + this._wasteHdrBits + this._wasteBits + this._packetProvider.ContainerBits;
			}
		}

		// Token: 0x1700004C RID: 76
		// (get) Token: 0x060000E8 RID: 232 RVA: 0x00006AE4 File Offset: 0x00004CE4
		public long AudioBits
		{
			get
			{
				return this._bookBits + this._floorHdrBits + this._resHdrBits + this._mapHdrBits + this._modeHdrBits + this._modeBits + this._floorBits + this._resBits;
			}
		}

		// Token: 0x1700004D RID: 77
		// (get) Token: 0x060000E9 RID: 233 RVA: 0x00006B1D File Offset: 0x00004D1D
		public int PagesRead
		{
			get
			{
				return this._pagesSeen.IndexOf(this._lastPageSeen) + 1;
			}
		}

		// Token: 0x1700004E RID: 78
		// (get) Token: 0x060000EA RID: 234 RVA: 0x00006B32 File Offset: 0x00004D32
		public int TotalPages
		{
			get
			{
				return this._packetProvider.GetTotalPageCount();
			}
		}

		// Token: 0x1700004F RID: 79
		// (get) Token: 0x060000EB RID: 235 RVA: 0x00006B3F File Offset: 0x00004D3F
		public bool Clipped
		{
			get
			{
				return this._clipped;
			}
		}

		// Token: 0x060000EC RID: 236 RVA: 0x00006B48 File Offset: 0x00004D48
		internal VorbisStreamDecoder(IPacketProvider packetProvider)
		{
			this._packetProvider = packetProvider;
			this._packetProvider.ParameterChange += this.SetParametersChanging;
			this._pagesSeen = new List<int>();
			this._lastPageSeen = -1;
		}

		// Token: 0x060000ED RID: 237 RVA: 0x00006BA4 File Offset: 0x00004DA4
		internal bool TryInit()
		{
			bool flag = !this.ProcessStreamHeader(this._packetProvider.PeekNextPacket());
			bool result;
			if (flag)
			{
				result = false;
			}
			else
			{
				this._packetProvider.GetNextPacket().Done();
				DataPacket nextPacket = this._packetProvider.GetNextPacket();
				bool flag2 = !this.LoadComments(nextPacket);
				if (flag2)
				{
					throw new InvalidDataException("Comment header was not readable!");
				}
				nextPacket.Done();
				nextPacket = this._packetProvider.GetNextPacket();
				bool flag3 = !this.LoadBooks(nextPacket);
				if (flag3)
				{
					throw new InvalidDataException("Book header was not readable!");
				}
				nextPacket.Done();
				this.InitDecoder();
				result = true;
			}
			return result;
		}

		// Token: 0x060000EE RID: 238 RVA: 0x00006C48 File Offset: 0x00004E48
		private void SetParametersChanging(object sender, ParameterChangeEventArgs e)
		{
			this._parameterChangePacket = e.FirstPacket;
		}

		// Token: 0x060000EF RID: 239 RVA: 0x00006C58 File Offset: 0x00004E58
		public void Dispose()
		{
			bool flag = this._packetProvider != null;
			if (flag)
			{
				IPacketProvider packetProvider = this._packetProvider;
				this._packetProvider = null;
				packetProvider.ParameterChange -= this.SetParametersChanging;
				packetProvider.Dispose();
			}
		}

		// Token: 0x060000F0 RID: 240 RVA: 0x00006CA0 File Offset: 0x00004EA0
		private void ProcessParameterChange(DataPacket packet)
		{
			this._parameterChangePacket = null;
			bool flag = false;
			bool isFullReset = false;
			bool flag2 = this.ProcessStreamHeader(packet);
			if (flag2)
			{
				packet.Done();
				flag = true;
				isFullReset = true;
				packet = this._packetProvider.PeekNextPacket();
				bool flag3 = packet == null;
				if (flag3)
				{
					throw new InvalidDataException("Couldn't get next packet!");
				}
			}
			bool flag4 = this.LoadComments(packet);
			if (flag4)
			{
				bool flag5 = flag;
				if (flag5)
				{
					this._packetProvider.GetNextPacket().Done();
				}
				else
				{
					packet.Done();
				}
				flag = true;
				packet = this._packetProvider.PeekNextPacket();
				bool flag6 = packet == null;
				if (flag6)
				{
					throw new InvalidDataException("Couldn't get next packet!");
				}
			}
			bool flag7 = this.LoadBooks(packet);
			if (flag7)
			{
				bool flag8 = flag;
				if (flag8)
				{
					this._packetProvider.GetNextPacket().Done();
				}
				else
				{
					packet.Done();
				}
			}
			this.ResetDecoder(isFullReset);
		}

		// Token: 0x060000F1 RID: 241 RVA: 0x00006D88 File Offset: 0x00004F88
		private bool ProcessStreamHeader(DataPacket packet)
		{
			bool flag = !packet.ReadBytes(7).SequenceEqual(new byte[]
			{
				1,
				118,
				111,
				114,
				98,
				105,
				115
			});
			bool result;
			if (flag)
			{
				this._glueBits += (long)(packet.Length * 8);
				result = false;
			}
			else
			{
				bool flag2 = !this._pagesSeen.Contains(this._lastPageSeen = packet.PageSequenceNumber);
				if (flag2)
				{
					this._pagesSeen.Add(this._lastPageSeen);
				}
				this._glueBits += 56L;
				long bitsRead = packet.BitsRead;
				bool flag3 = packet.ReadInt32() != 0;
				if (flag3)
				{
					throw new InvalidDataException("Only Vorbis stream version 0 is supported.");
				}
				this._channels = (int)packet.ReadByte();
				this._sampleRate = packet.ReadInt32();
				this._upperBitrate = packet.ReadInt32();
				this._nominalBitrate = packet.ReadInt32();
				this._lowerBitrate = packet.ReadInt32();
				this.Block0Size = 1 << (int)packet.ReadBits(4);
				this.Block1Size = 1 << (int)packet.ReadBits(4);
				bool flag4 = this._nominalBitrate == 0 && this._upperBitrate > 0 && this._lowerBitrate > 0;
				if (flag4)
				{
					this._nominalBitrate = (this._upperBitrate + this._lowerBitrate) / 2;
				}
				this._metaBits += packet.BitsRead - bitsRead + 8L;
				this._wasteHdrBits += (long)(8 * packet.Length) - packet.BitsRead;
				result = true;
			}
			return result;
		}

		// Token: 0x060000F2 RID: 242 RVA: 0x00006F18 File Offset: 0x00005118
		private bool LoadComments(DataPacket packet)
		{
			bool flag = !packet.ReadBytes(7).SequenceEqual(new byte[]
			{
				3,
				118,
				111,
				114,
				98,
				105,
				115
			});
			bool result;
			if (flag)
			{
				result = false;
			}
			else
			{
				bool flag2 = !this._pagesSeen.Contains(this._lastPageSeen = packet.PageSequenceNumber);
				if (flag2)
				{
					this._pagesSeen.Add(this._lastPageSeen);
				}
				this._glueBits += 56L;
				byte[] array = packet.ReadBytes(packet.ReadInt32());
				this._vendor = Encoding.UTF8.GetString(array, 0, array.Length);
				this._comments = new string[packet.ReadInt32()];
				for (int i = 0; i < this._comments.Length; i++)
				{
					byte[] array2 = packet.ReadBytes(packet.ReadInt32());
					this._comments[i] = Encoding.UTF8.GetString(array2, 0, array2.Length);
				}
				this._metaBits += packet.BitsRead - 56L;
				this._wasteHdrBits += (long)(8 * packet.Length) - packet.BitsRead;
				result = true;
			}
			return result;
		}

		// Token: 0x060000F3 RID: 243 RVA: 0x0000704C File Offset: 0x0000524C
		private bool LoadBooks(DataPacket packet)
		{
			bool flag = !packet.ReadBytes(7).SequenceEqual(new byte[]
			{
				5,
				118,
				111,
				114,
				98,
				105,
				115
			});
			bool result;
			if (flag)
			{
				result = false;
			}
			else
			{
				bool flag2 = !this._pagesSeen.Contains(this._lastPageSeen = packet.PageSequenceNumber);
				if (flag2)
				{
					this._pagesSeen.Add(this._lastPageSeen);
				}
				long bitsRead = packet.BitsRead;
				this._glueBits += packet.BitsRead;
				this.Books = new VorbisCodebook[(int)(packet.ReadByte() + 1)];
				for (int i = 0; i < this.Books.Length; i++)
				{
					this.Books[i] = VorbisCodebook.Init(this, packet, i);
				}
				this._bookBits += packet.BitsRead - bitsRead;
				bitsRead = packet.BitsRead;
				this.Times = new VorbisTime[(int)packet.ReadBits(6) + 1];
				for (int j = 0; j < this.Times.Length; j++)
				{
					this.Times[j] = VorbisTime.Init(this, packet);
				}
				this._timeHdrBits += packet.BitsRead - bitsRead;
				bitsRead = packet.BitsRead;
				this.Floors = new VorbisFloor[(int)packet.ReadBits(6) + 1];
				for (int k = 0; k < this.Floors.Length; k++)
				{
					this.Floors[k] = VorbisFloor.Init(this, packet);
				}
				this._floorHdrBits += packet.BitsRead - bitsRead;
				bitsRead = packet.BitsRead;
				this.Residues = new VorbisResidue[(int)packet.ReadBits(6) + 1];
				for (int l = 0; l < this.Residues.Length; l++)
				{
					this.Residues[l] = VorbisResidue.Init(this, packet);
				}
				this._resHdrBits += packet.BitsRead - bitsRead;
				bitsRead = packet.BitsRead;
				this.Maps = new VorbisMapping[(int)packet.ReadBits(6) + 1];
				for (int m = 0; m < this.Maps.Length; m++)
				{
					this.Maps[m] = VorbisMapping.Init(this, packet);
				}
				this._mapHdrBits += packet.BitsRead - bitsRead;
				bitsRead = packet.BitsRead;
				this.Modes = new VorbisMode[(int)packet.ReadBits(6) + 1];
				for (int n = 0; n < this.Modes.Length; n++)
				{
					this.Modes[n] = VorbisMode.Init(this, packet);
				}
				this._modeHdrBits += packet.BitsRead - bitsRead;
				bool flag3 = !packet.ReadBit();
				if (flag3)
				{
					throw new InvalidDataException();
				}
				this._glueBits += 1L;
				this._wasteHdrBits += (long)(8 * packet.Length) - packet.BitsRead;
				this._modeFieldBits = Utils.ilog(this.Modes.Length - 1);
				result = true;
			}
			return result;
		}

		// Token: 0x060000F4 RID: 244 RVA: 0x0000736C File Offset: 0x0000556C
		private void InitDecoder()
		{
			this._currentPosition = 0L;
			this._resyncQueue = new Stack<DataPacket>();
			this._bitsPerPacketHistory = new Queue<int>();
			this._sampleCountHistory = new Queue<int>();
			this.ResetDecoder(true);
		}

		// Token: 0x060000F5 RID: 245 RVA: 0x000073A0 File Offset: 0x000055A0
		private void ResetDecoder(bool isFullReset)
		{
			bool flag = this._preparedLength > 0;
			if (flag)
			{
				this.SaveBuffer();
			}
			if (isFullReset)
			{
				this._noExecuteChannel = new bool[this._channels];
				this._floorData = new VorbisFloor.PacketData[this._channels];
				this._residue = new float[this._channels][];
				for (int i = 0; i < this._channels; i++)
				{
					this._residue[i] = new float[this.Block1Size];
				}
				this._outputBuffer = new RingBuffer(this.Block1Size * 2 * this._channels);
				this._outputBuffer.Channels = this._channels;
			}
			else
			{
				this._outputBuffer.Clear();
			}
			this._preparedLength = 0;
		}

		// Token: 0x060000F6 RID: 246 RVA: 0x00007470 File Offset: 0x00005670
		private void SaveBuffer()
		{
			float[] array = new float[this._preparedLength * this._channels];
			this.ReadSamples(array, 0, array.Length);
			this._prevBuffer = array;
		}

		// Token: 0x060000F7 RID: 247 RVA: 0x000074A4 File Offset: 0x000056A4
		private bool UnpackPacket(DataPacket packet)
		{
			bool flag = packet.ReadBit();
			bool result;
			if (flag)
			{
				result = false;
			}
			else
			{
				int num = this._modeFieldBits;
				this._mode = this.Modes[(int)((uint)packet.ReadBits(this._modeFieldBits))];
				bool blockFlag = this._mode.BlockFlag;
				if (blockFlag)
				{
					this._prevFlag = packet.ReadBit();
					this._nextFlag = packet.ReadBit();
					num += 2;
				}
				else
				{
					this._prevFlag = (this._nextFlag = false);
				}
				bool isShort = packet.IsShort;
				if (isShort)
				{
					result = false;
				}
				else
				{
					long bitsRead = packet.BitsRead;
					int num2 = this._mode.BlockSize / 2;
					for (int i = 0; i < this._channels; i++)
					{
						this._floorData[i] = this._mode.Mapping.ChannelSubmap[i].Floor.UnpackPacket(packet, this._mode.BlockSize, i);
						this._noExecuteChannel[i] = !this._floorData[i].ExecuteChannel;
						Array.Clear(this._residue[i], 0, num2);
					}
					VorbisMapping.CouplingStep[] couplingSteps = this._mode.Mapping.CouplingSteps;
					foreach (VorbisMapping.CouplingStep couplingStep in couplingSteps)
					{
						bool flag2 = this._floorData[couplingStep.Angle].ExecuteChannel || this._floorData[couplingStep.Magnitude].ExecuteChannel;
						if (flag2)
						{
							this._floorData[couplingStep.Angle].ForceEnergy = true;
							this._floorData[couplingStep.Magnitude].ForceEnergy = true;
						}
					}
					long num3 = packet.BitsRead - bitsRead;
					bitsRead = packet.BitsRead;
					VorbisMapping.Submap[] submaps = this._mode.Mapping.Submaps;
					foreach (VorbisMapping.Submap submap in submaps)
					{
						for (int j = 0; j < this._channels; j++)
						{
							bool flag3 = this._mode.Mapping.ChannelSubmap[j] != submap;
							if (flag3)
							{
								this._floorData[j].ForceNoEnergy = true;
							}
						}
						float[][] array = submap.Residue.Decode(packet, this._noExecuteChannel, this._channels, this._mode.BlockSize);
						for (int k = 0; k < this._channels; k++)
						{
							float[] array2 = this._residue[k];
							float[] array3 = array[k];
							for (int l = 0; l < num2; l++)
							{
								array2[l] += array3[l];
							}
						}
					}
					this._glueBits += 1L;
					this._modeBits += (long)num;
					this._floorBits += num3;
					this._resBits += packet.BitsRead - bitsRead;
					this._wasteBits += (long)(8 * packet.Length) - packet.BitsRead;
					this._packetCount++;
					result = true;
				}
			}
			return result;
		}

		// Token: 0x060000F8 RID: 248 RVA: 0x000077F0 File Offset: 0x000059F0
		private void DecodePacket()
		{
			VorbisMapping.CouplingStep[] couplingSteps = this._mode.Mapping.CouplingSteps;
			int num = this._mode.BlockSize / 2;
			for (int num2 = couplingSteps.Length - 1; num2 >= 0; num2--)
			{
				bool flag = this._floorData[couplingSteps[num2].Angle].ExecuteChannel || this._floorData[couplingSteps[num2].Magnitude].ExecuteChannel;
				if (flag)
				{
					float[] array = this._residue[couplingSteps[num2].Magnitude];
					float[] array2 = this._residue[couplingSteps[num2].Angle];
					for (int i = 0; i < num; i++)
					{
						bool flag2 = array[i] > 0f;
						float num3;
						float num4;
						if (flag2)
						{
							bool flag3 = array2[i] > 0f;
							if (flag3)
							{
								num3 = array[i];
								num4 = array[i] - array2[i];
							}
							else
							{
								num4 = array[i];
								num3 = array[i] + array2[i];
							}
						}
						else
						{
							bool flag4 = array2[i] > 0f;
							if (flag4)
							{
								num3 = array[i];
								num4 = array[i] + array2[i];
							}
							else
							{
								num4 = array[i];
								num3 = array[i] - array2[i];
							}
						}
						array[i] = num3;
						array2[i] = num4;
					}
				}
			}
			for (int j = 0; j < this._channels; j++)
			{
				VorbisFloor.PacketData packetData = this._floorData[j];
				float[] array3 = this._residue[j];
				bool executeChannel = packetData.ExecuteChannel;
				if (executeChannel)
				{
					this._mode.Mapping.ChannelSubmap[j].Floor.Apply(packetData, array3);
					Mdct.Reverse(array3, this._mode.BlockSize);
				}
				else
				{
					Array.Clear(array3, num, num);
				}
			}
		}

		// Token: 0x060000F9 RID: 249 RVA: 0x000079E0 File Offset: 0x00005BE0
		private int OverlapSamples()
		{
			float[] window = this._mode.GetWindow(this._prevFlag, this._nextFlag);
			int blockSize = this._mode.BlockSize;
			int num = blockSize;
			int num2 = num >> 1;
			int num3 = 0;
			int num4 = -num2;
			int num5 = num2;
			bool blockFlag = this._mode.BlockFlag;
			if (blockFlag)
			{
				bool flag = !this._prevFlag;
				if (flag)
				{
					num3 = this.Block1Size / 4 - this.Block0Size / 4;
					num2 = num3 + this.Block0Size / 2;
					num4 = this.Block0Size / -2 - num3;
				}
				bool flag2 = !this._nextFlag;
				if (flag2)
				{
					num -= blockSize / 4 - this.Block0Size / 4;
					num5 = blockSize / 4 + this.Block0Size / 4;
				}
			}
			int index = this._outputBuffer.Length / this._channels + num4;
			for (int i = 0; i < this._channels; i++)
			{
				this._outputBuffer.Write(i, index, num3, num2, num, this._residue[i], window);
			}
			int num6 = this._outputBuffer.Length / this._channels - num5;
			int result = num6 - this._preparedLength;
			this._preparedLength = num6;
			return result;
		}

		// Token: 0x060000FA RID: 250 RVA: 0x00007B28 File Offset: 0x00005D28
		private void UpdatePosition(int samplesDecoded, DataPacket packet)
		{
			this._samples += (long)samplesDecoded;
			bool isResync = packet.IsResync;
			if (isResync)
			{
				this._currentPosition = -packet.PageGranulePosition;
				this._resyncQueue.Push(packet);
			}
			else
			{
				bool flag = samplesDecoded <= 0;
				if (!flag)
				{
					this._currentPosition += (long)samplesDecoded;
					packet.GranulePosition = this._currentPosition;
					bool flag2 = this._currentPosition < 0L;
					if (flag2)
					{
						bool flag3 = packet.PageGranulePosition > -this._currentPosition;
						if (flag3)
						{
							long num = this._currentPosition - (long)samplesDecoded;
							while (this._resyncQueue.Count > 0)
							{
								DataPacket dataPacket = this._resyncQueue.Pop();
								long num2 = dataPacket.GranulePosition + num;
								dataPacket.GranulePosition = num;
								num = num2;
							}
						}
						else
						{
							packet.GranulePosition = (long)(-(long)samplesDecoded);
							this._resyncQueue.Push(packet);
						}
					}
					else
					{
						bool flag4 = packet.IsEndOfStream && this._currentPosition > packet.PageGranulePosition;
						if (flag4)
						{
							int num3 = (int)(this._currentPosition - packet.PageGranulePosition);
							bool flag5 = num3 >= 0;
							if (flag5)
							{
								this._preparedLength -= num3;
								this._currentPosition -= (long)num3;
							}
							else
							{
								this._preparedLength = 0;
							}
							packet.GranulePosition = packet.PageGranulePosition;
							this._eosFound = true;
						}
					}
				}
			}
		}

		// Token: 0x060000FB RID: 251 RVA: 0x00007CAC File Offset: 0x00005EAC
		private void DecodeNextPacket()
		{
			this._sw.Start();
			DataPacket dataPacket = null;
			try
			{
				IPacketProvider packetProvider = this._packetProvider;
				bool flag = packetProvider != null;
				if (flag)
				{
					dataPacket = packetProvider.GetNextPacket();
				}
				bool flag2 = dataPacket == null;
				if (flag2)
				{
					this._eosFound = true;
				}
				else
				{
					bool flag3 = !this._pagesSeen.Contains(this._lastPageSeen = dataPacket.PageSequenceNumber);
					if (flag3)
					{
						this._pagesSeen.Add(this._lastPageSeen);
					}
					bool isResync = dataPacket.IsResync;
					if (isResync)
					{
						this.ResetDecoder(false);
					}
					bool flag4 = dataPacket == this._parameterChangePacket;
					if (flag4)
					{
						this._isParameterChange = true;
						this.ProcessParameterChange(dataPacket);
					}
					else
					{
						bool flag5 = !this.UnpackPacket(dataPacket);
						if (flag5)
						{
							dataPacket.Done();
							this._wasteBits += (long)(8 * dataPacket.Length);
						}
						else
						{
							dataPacket.Done();
							this.DecodePacket();
							int num = this.OverlapSamples();
							bool flag6 = dataPacket.GranuleCount == null;
							if (flag6)
							{
								dataPacket.GranuleCount = new int?(num);
							}
							this.UpdatePosition(num, dataPacket);
							int num2 = Utils.Sum(this._sampleCountHistory) + num;
							this._bitsPerPacketHistory.Enqueue((int)dataPacket.BitsRead);
							this._sampleCountHistory.Enqueue(num);
							while (num2 > this._sampleRate)
							{
								this._bitsPerPacketHistory.Dequeue();
								num2 -= this._sampleCountHistory.Dequeue();
							}
						}
					}
				}
			}
			catch
			{
				if (dataPacket != null)
				{
					dataPacket.Done();
				}
				throw;
			}
			finally
			{
				this._sw.Stop();
			}
		}

		// Token: 0x060000FC RID: 252 RVA: 0x00007EA4 File Offset: 0x000060A4
		internal int GetPacketLength(DataPacket curPacket, DataPacket lastPacket)
		{
			bool flag = lastPacket == null || curPacket.IsResync;
			int result;
			if (flag)
			{
				result = 0;
			}
			else
			{
				bool flag2 = curPacket.ReadBit();
				if (flag2)
				{
					result = 0;
				}
				else
				{
					bool flag3 = lastPacket.ReadBit();
					if (flag3)
					{
						result = 0;
					}
					else
					{
						int num = (int)curPacket.ReadBits(this._modeFieldBits);
						bool flag4 = num < 0 || num >= this.Modes.Length;
						if (flag4)
						{
							result = 0;
						}
						else
						{
							VorbisMode vorbisMode = this.Modes[num];
							num = (int)lastPacket.ReadBits(this._modeFieldBits);
							bool flag5 = num < 0 || num >= this.Modes.Length;
							if (flag5)
							{
								result = 0;
							}
							else
							{
								VorbisMode vorbisMode2 = this.Modes[num];
								result = vorbisMode.BlockSize / 4 + vorbisMode2.BlockSize / 4;
							}
						}
					}
				}
			}
			return result;
		}

		// Token: 0x060000FD RID: 253 RVA: 0x00007F7C File Offset: 0x0000617C
		internal int ReadSamples(float[] buffer, int offset, int count)
		{
			int num = 0;
			object seekLock = this._seekLock;
			lock (seekLock)
			{
				bool flag2 = this._prevBuffer != null;
				if (flag2)
				{
					int num2 = Math.Min(count, this._prevBuffer.Length);
					Buffer.BlockCopy(this._prevBuffer, 0, buffer, offset, num2 * 4);
					bool flag3 = num2 < this._prevBuffer.Length;
					if (flag3)
					{
						float[] array = new float[this._prevBuffer.Length - num2];
						Buffer.BlockCopy(this._prevBuffer, num2 * 4, array, 0, (this._prevBuffer.Length - num2) * 4);
						this._prevBuffer = array;
					}
					else
					{
						this._prevBuffer = null;
					}
					count -= num2;
					offset += num2;
					num = num2;
				}
				else
				{
					bool isParameterChange = this._isParameterChange;
					if (isParameterChange)
					{
						throw new InvalidOperationException("Currently pending a parameter change.  Read new parameters before requesting further samples!");
					}
				}
				int size = count + this.Block1Size * this._channels;
				this._outputBuffer.EnsureSize(size);
				while (this._preparedLength * this._channels < count && !this._eosFound && !this._isParameterChange)
				{
					this.DecodeNextPacket();
					bool flag4 = this._prevBuffer != null;
					if (flag4)
					{
						return this.ReadSamples(buffer, offset, this._prevBuffer.Length);
					}
				}
				bool flag5 = this._preparedLength * this._channels < count;
				if (flag5)
				{
					count = this._preparedLength * this._channels;
				}
				this._outputBuffer.CopyTo(buffer, offset, count);
				this._preparedLength -= count / this._channels;
				this._reportedPosition = this._currentPosition - (long)this._preparedLength;
			}
			return num + count;
		}

		// Token: 0x060000FE RID: 254 RVA: 0x00008164 File Offset: 0x00006364
		internal void SeekTo(long granulePos)
		{
			bool flag = !this._packetProvider.CanSeek;
			if (flag)
			{
				throw new NotSupportedException();
			}
			bool flag2 = granulePos < 0L;
			if (flag2)
			{
				throw new ArgumentOutOfRangeException("granulePos");
			}
			bool flag3 = granulePos > 0L;
			DataPacket dataPacket;
			if (flag3)
			{
				dataPacket = this._packetProvider.FindPacket(granulePos, new Func<DataPacket, DataPacket, int>(this.GetPacketLength));
				bool flag4 = dataPacket == null;
				if (flag4)
				{
					throw new ArgumentOutOfRangeException("granulePos");
				}
			}
			else
			{
				dataPacket = this._packetProvider.GetPacket(4);
			}
			object seekLock = this._seekLock;
			lock (seekLock)
			{
				this._packetProvider.SeekToPacket(dataPacket, 1);
				DataPacket dataPacket2 = this._packetProvider.PeekNextPacket();
				this.CurrentPosition = dataPacket2.GranulePosition;
				int num = (int)((granulePos - this.CurrentPosition) * (long)this._channels);
				bool flag6 = num > 0;
				if (flag6)
				{
					float[] buffer = new float[num];
					while (num > 0)
					{
						int num2 = this.ReadSamples(buffer, 0, num);
						bool flag7 = num2 == 0;
						if (flag7)
						{
							break;
						}
						num -= num2;
					}
				}
			}
		}

		// Token: 0x060000FF RID: 255 RVA: 0x000082A4 File Offset: 0x000064A4
		internal long GetLastGranulePos()
		{
			return this._packetProvider.GetGranuleCount();
		}

		// Token: 0x06000100 RID: 256 RVA: 0x000082C4 File Offset: 0x000064C4
		public void ResetStats()
		{
			this._clipped = false;
			this._packetCount = 0;
			this._floorBits = 0L;
			this._glueBits = 0L;
			this._modeBits = 0L;
			this._resBits = 0L;
			this._wasteBits = 0L;
			this._samples = 0L;
			this._sw.Reset();
		}

		// Token: 0x04000057 RID: 87
		internal int _upperBitrate;

		// Token: 0x04000058 RID: 88
		internal int _nominalBitrate;

		// Token: 0x04000059 RID: 89
		internal int _lowerBitrate;

		// Token: 0x0400005A RID: 90
		internal string _vendor;

		// Token: 0x0400005B RID: 91
		internal string[] _comments;

		// Token: 0x0400005C RID: 92
		internal int _channels;

		// Token: 0x0400005D RID: 93
		internal int _sampleRate;

		// Token: 0x0400005E RID: 94
		internal int Block0Size;

		// Token: 0x0400005F RID: 95
		internal int Block1Size;

		// Token: 0x04000060 RID: 96
		internal VorbisCodebook[] Books;

		// Token: 0x04000061 RID: 97
		internal VorbisTime[] Times;

		// Token: 0x04000062 RID: 98
		internal VorbisFloor[] Floors;

		// Token: 0x04000063 RID: 99
		internal VorbisResidue[] Residues;

		// Token: 0x04000064 RID: 100
		internal VorbisMapping[] Maps;

		// Token: 0x04000065 RID: 101
		internal VorbisMode[] Modes;

		// Token: 0x04000066 RID: 102
		private int _modeFieldBits;

		// Token: 0x04000067 RID: 103
		internal long _glueBits;

		// Token: 0x04000068 RID: 104
		internal long _metaBits;

		// Token: 0x04000069 RID: 105
		internal long _bookBits;

		// Token: 0x0400006A RID: 106
		internal long _timeHdrBits;

		// Token: 0x0400006B RID: 107
		internal long _floorHdrBits;

		// Token: 0x0400006C RID: 108
		internal long _resHdrBits;

		// Token: 0x0400006D RID: 109
		internal long _mapHdrBits;

		// Token: 0x0400006E RID: 110
		internal long _modeHdrBits;

		// Token: 0x0400006F RID: 111
		internal long _wasteHdrBits;

		// Token: 0x04000070 RID: 112
		internal long _modeBits;

		// Token: 0x04000071 RID: 113
		internal long _floorBits;

		// Token: 0x04000072 RID: 114
		internal long _resBits;

		// Token: 0x04000073 RID: 115
		internal long _wasteBits;

		// Token: 0x04000074 RID: 116
		internal long _samples;

		// Token: 0x04000075 RID: 117
		internal int _packetCount;

		// Token: 0x04000076 RID: 118
		internal Stopwatch _sw = new Stopwatch();

		// Token: 0x04000077 RID: 119
		private IPacketProvider _packetProvider;

		// Token: 0x04000078 RID: 120
		private DataPacket _parameterChangePacket;

		// Token: 0x04000079 RID: 121
		private List<int> _pagesSeen;

		// Token: 0x0400007A RID: 122
		private int _lastPageSeen;

		// Token: 0x0400007B RID: 123
		private bool _eosFound;

		// Token: 0x0400007C RID: 124
		private object _seekLock = new object();

		// Token: 0x0400007D RID: 125
		private float[] _prevBuffer;

		// Token: 0x0400007E RID: 126
		private RingBuffer _outputBuffer;

		// Token: 0x0400007F RID: 127
		private Queue<int> _bitsPerPacketHistory;

		// Token: 0x04000080 RID: 128
		private Queue<int> _sampleCountHistory;

		// Token: 0x04000081 RID: 129
		private int _preparedLength;

		// Token: 0x04000082 RID: 130
		internal bool _clipped;

		// Token: 0x04000083 RID: 131
		private Stack<DataPacket> _resyncQueue;

		// Token: 0x04000084 RID: 132
		private long _currentPosition;

		// Token: 0x04000085 RID: 133
		private long _reportedPosition;

		// Token: 0x04000086 RID: 134
		private VorbisMode _mode;

		// Token: 0x04000087 RID: 135
		private bool _prevFlag;

		// Token: 0x04000088 RID: 136
		private bool _nextFlag;

		// Token: 0x04000089 RID: 137
		private bool[] _noExecuteChannel;

		// Token: 0x0400008A RID: 138
		private VorbisFloor.PacketData[] _floorData;

		// Token: 0x0400008B RID: 139
		private float[][] _residue;

		// Token: 0x0400008C RID: 140
		private bool _isParameterChange;
	}
}
