using System;
using System.IO;
using System.Linq;

namespace NVorbis
{
	// Token: 0x02000014 RID: 20
	internal abstract class VorbisResidue
	{
		// Token: 0x060000D6 RID: 214 RVA: 0x000067C8 File Offset: 0x000049C8
		internal static VorbisResidue Init(VorbisStreamDecoder vorbis, DataPacket packet)
		{
			int num = (int)packet.ReadBits(16);
			VorbisResidue vorbisResidue = null;
			switch (num)
			{
			case 0:
				vorbisResidue = new VorbisResidue.Residue0(vorbis);
				break;
			case 1:
				vorbisResidue = new VorbisResidue.Residue1(vorbis);
				break;
			case 2:
				vorbisResidue = new VorbisResidue.Residue2(vorbis);
				break;
			}
			bool flag = vorbisResidue == null;
			if (flag)
			{
				throw new InvalidDataException();
			}
			vorbisResidue.Init(packet);
			return vorbisResidue;
		}

		// Token: 0x060000D7 RID: 215 RVA: 0x00006838 File Offset: 0x00004A38
		private static int icount(int v)
		{
			int num = 0;
			while (v != 0)
			{
				num += (v & 1);
				v >>= 1;
			}
			return num;
		}

		// Token: 0x060000D8 RID: 216 RVA: 0x00006864 File Offset: 0x00004A64
		protected VorbisResidue(VorbisStreamDecoder vorbis)
		{
			this._vorbis = vorbis;
			this._residue = new float[this._vorbis._channels][];
			for (int i = 0; i < this._vorbis._channels; i++)
			{
				this._residue[i] = new float[this._vorbis.Block1Size];
			}
		}

		// Token: 0x060000D9 RID: 217 RVA: 0x000068CC File Offset: 0x00004ACC
		protected float[][] GetResidueBuffer(int channels)
		{
			float[][] array = this._residue;
			bool flag = channels < this._vorbis._channels;
			if (flag)
			{
				array = new float[channels][];
				Array.Copy(this._residue, array, channels);
			}
			for (int i = 0; i < channels; i++)
			{
				Array.Clear(array[i], 0, array[i].Length);
			}
			return array;
		}

		// Token: 0x060000DA RID: 218
		internal abstract float[][] Decode(DataPacket packet, bool[] doNotDecode, int channels, int blockSize);

		// Token: 0x060000DB RID: 219
		protected abstract void Init(DataPacket packet);

		// Token: 0x04000055 RID: 85
		private VorbisStreamDecoder _vorbis;

		// Token: 0x04000056 RID: 86
		private float[][] _residue;

		// Token: 0x02000164 RID: 356
		private class Residue0 : VorbisResidue
		{
			// Token: 0x06000CF4 RID: 3316 RVA: 0x0004072B File Offset: 0x0003E92B
			internal Residue0(VorbisStreamDecoder vorbis) : base(vorbis)
			{
			}

			// Token: 0x06000CF5 RID: 3317 RVA: 0x00040738 File Offset: 0x0003E938
			protected override void Init(DataPacket packet)
			{
				this._begin = (int)packet.ReadBits(24);
				this._end = (int)packet.ReadBits(24);
				this._partitionSize = (int)packet.ReadBits(24) + 1;
				this._classifications = (int)packet.ReadBits(6) + 1;
				this._classBook = this._vorbis.Books[(int)((uint)packet.ReadBits(8))];
				this._cascade = new int[this._classifications];
				int num = 0;
				for (int i = 0; i < this._classifications; i++)
				{
					int num2 = (int)packet.ReadBits(3);
					bool flag = packet.ReadBit();
					if (flag)
					{
						this._cascade[i] = (int)((uint)packet.ReadBits(5) << 3 | (uint)num2);
					}
					else
					{
						this._cascade[i] = num2;
					}
					num += VorbisResidue.icount(this._cascade[i]);
				}
				int[] array = new int[num];
				for (int j = 0; j < num; j++)
				{
					array[j] = (int)packet.ReadBits(8);
					bool flag2 = this._vorbis.Books[array[j]].MapType == 0;
					if (flag2)
					{
						throw new InvalidDataException();
					}
				}
				int entries = this._classBook.Entries;
				int num3 = this._classBook.Dimensions;
				int num4 = 1;
				while (num3 > 0)
				{
					num4 *= this._classifications;
					bool flag3 = num4 > entries;
					if (flag3)
					{
						throw new InvalidDataException();
					}
					num3--;
				}
				num3 = this._classBook.Dimensions;
				this._books = new VorbisCodebook[this._classifications][];
				num = 0;
				int num5 = 0;
				for (int k = 0; k < this._classifications; k++)
				{
					int num6 = Utils.ilog(this._cascade[k]);
					this._books[k] = new VorbisCodebook[num6];
					bool flag4 = num6 <= 0;
					if (!flag4)
					{
						num5 = Math.Max(num5, num6);
						for (int l = 0; l < num6; l++)
						{
							bool flag5 = (this._cascade[k] & 1 << l) > 0;
							if (flag5)
							{
								this._books[k][l] = this._vorbis.Books[array[num++]];
							}
						}
					}
				}
				this._maxStages = num5;
				this._decodeMap = new int[num4][];
				for (int m = 0; m < num4; m++)
				{
					int num7 = m;
					int num8 = num4 / this._classifications;
					this._decodeMap[m] = new int[this._classBook.Dimensions];
					for (int n = 0; n < this._classBook.Dimensions; n++)
					{
						int num9 = num7 / num8;
						num7 -= num9 * num8;
						num8 /= this._classifications;
						this._decodeMap[m][n] = num9;
					}
				}
				this._entryCache = new int[this._partitionSize];
				this._partWordCache = new int[this._vorbis._channels][][];
				int num10 = ((this._end - this._begin) / this._partitionSize + this._classBook.Dimensions - 1) / this._classBook.Dimensions;
				for (int num11 = 0; num11 < this._vorbis._channels; num11++)
				{
					this._partWordCache[num11] = new int[num10][];
				}
			}

			// Token: 0x06000CF6 RID: 3318 RVA: 0x00040ABC File Offset: 0x0003ECBC
			internal override float[][] Decode(DataPacket packet, bool[] doNotDecode, int channels, int blockSize)
			{
				float[][] residueBuffer = base.GetResidueBuffer(doNotDecode.Length);
				int num = ((this._end < blockSize / 2) ? this._end : (blockSize / 2)) - this._begin;
				bool flag = num > 0 && doNotDecode.Contains(false);
				if (flag)
				{
					int num2 = num / this._partitionSize;
					int length = (num2 + this._classBook.Dimensions - 1) / this._classBook.Dimensions;
					for (int i = 0; i < channels; i++)
					{
						Array.Clear(this._partWordCache[i], 0, length);
					}
					for (int j = 0; j < this._maxStages; j++)
					{
						int k = 0;
						int num3 = 0;
						while (k < num2)
						{
							bool flag2 = j == 0;
							if (flag2)
							{
								for (int l = 0; l < channels; l++)
								{
									int num4 = this._classBook.DecodeScalar(packet);
									bool flag3 = num4 >= 0 && num4 < this._decodeMap.Length;
									if (!flag3)
									{
										k = num2;
										j = this._maxStages;
										break;
									}
									this._partWordCache[l][num3] = this._decodeMap[num4];
								}
							}
							int num5 = 0;
							while (k < num2)
							{
								bool flag4 = num5 >= this._classBook.Dimensions;
								if (flag4)
								{
									break;
								}
								int offset = this._begin + k * this._partitionSize;
								for (int m = 0; m < channels; m++)
								{
									int num6 = this._partWordCache[m][num3][num5];
									bool flag5 = (this._cascade[num6] & 1 << j) != 0;
									if (flag5)
									{
										VorbisCodebook vorbisCodebook = this._books[num6][j];
										bool flag6 = vorbisCodebook != null && this.WriteVectors(vorbisCodebook, packet, residueBuffer, m, offset, this._partitionSize);
										if (flag6)
										{
											k = num2;
											j = this._maxStages;
											break;
										}
									}
								}
								num5++;
								k++;
							}
							num3++;
						}
					}
				}
				return residueBuffer;
			}

			// Token: 0x06000CF7 RID: 3319 RVA: 0x00040CF0 File Offset: 0x0003EEF0
			protected virtual bool WriteVectors(VorbisCodebook codebook, DataPacket packet, float[][] residue, int channel, int offset, int partitionSize)
			{
				float[] array = residue[channel];
				int num = partitionSize / codebook.Dimensions;
				for (int i = 0; i < num; i++)
				{
					bool flag = (this._entryCache[i] = codebook.DecodeScalar(packet)) == -1;
					if (flag)
					{
						return true;
					}
				}
				for (int j = 0; j < codebook.Dimensions; j++)
				{
					int num2 = 0;
					while (num2 < num)
					{
						array[offset] += codebook[this._entryCache[num2], j];
						num2++;
						offset++;
					}
				}
				return false;
			}

			// Token: 0x04000658 RID: 1624
			private int _begin;

			// Token: 0x04000659 RID: 1625
			private int _end;

			// Token: 0x0400065A RID: 1626
			private int _partitionSize;

			// Token: 0x0400065B RID: 1627
			private int _classifications;

			// Token: 0x0400065C RID: 1628
			private int _maxStages;

			// Token: 0x0400065D RID: 1629
			private VorbisCodebook[][] _books;

			// Token: 0x0400065E RID: 1630
			private VorbisCodebook _classBook;

			// Token: 0x0400065F RID: 1631
			private int[] _cascade;

			// Token: 0x04000660 RID: 1632
			private int[] _entryCache;

			// Token: 0x04000661 RID: 1633
			private int[][] _decodeMap;

			// Token: 0x04000662 RID: 1634
			private int[][][] _partWordCache;
		}

		// Token: 0x02000165 RID: 357
		private class Residue1 : VorbisResidue.Residue0
		{
			// Token: 0x06000CF8 RID: 3320 RVA: 0x00040DA1 File Offset: 0x0003EFA1
			internal Residue1(VorbisStreamDecoder vorbis) : base(vorbis)
			{
			}

			// Token: 0x06000CF9 RID: 3321 RVA: 0x00040DAC File Offset: 0x0003EFAC
			protected override bool WriteVectors(VorbisCodebook codebook, DataPacket packet, float[][] residue, int channel, int offset, int partitionSize)
			{
				float[] array = residue[channel];
				int num = 0;
				while (num < partitionSize)
				{
					int num2 = codebook.DecodeScalar(packet);
					bool flag = num2 == -1;
					if (flag)
					{
						return true;
					}
					for (int i = 0; i < codebook.Dimensions; i++)
					{
						array[offset + num] += codebook[num2, i];
						num++;
					}
				}
				return false;
			}
		}

		// Token: 0x02000166 RID: 358
		private class Residue2 : VorbisResidue.Residue0
		{
			// Token: 0x06000CFA RID: 3322 RVA: 0x00040E25 File Offset: 0x0003F025
			internal Residue2(VorbisStreamDecoder vorbis) : base(vorbis)
			{
			}

			// Token: 0x06000CFB RID: 3323 RVA: 0x00040E30 File Offset: 0x0003F030
			internal override float[][] Decode(DataPacket packet, bool[] doNotDecode, int channels, int blockSize)
			{
				this._channels = channels;
				return base.Decode(packet, doNotDecode, 1, blockSize * channels);
			}

			// Token: 0x06000CFC RID: 3324 RVA: 0x00040E58 File Offset: 0x0003F058
			protected override bool WriteVectors(VorbisCodebook codebook, DataPacket packet, float[][] residue, int channel, int offset, int partitionSize)
			{
				int num = 0;
				offset /= this._channels;
				int num2 = 0;
				while (num2 < partitionSize)
				{
					int num3 = codebook.DecodeScalar(packet);
					bool flag = num3 == -1;
					if (flag)
					{
						return true;
					}
					int num4 = 0;
					while (num4 < codebook.Dimensions)
					{
						residue[num][offset] += codebook[num3, num4];
						bool flag2 = ++num == this._channels;
						if (flag2)
						{
							num = 0;
							offset++;
						}
						num4++;
						num2++;
					}
				}
				return false;
			}

			// Token: 0x04000663 RID: 1635
			private int _channels;
		}
	}
}
