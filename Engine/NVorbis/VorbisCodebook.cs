using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace NVorbis
{
	// Token: 0x0200000F RID: 15
	internal class VorbisCodebook
	{
		// Token: 0x1700002F RID: 47
		internal float this[int entry, int dim]
		{
			get
			{
				return this.LookupTable[entry * this.Dimensions + dim];
			}
		}

		// Token: 0x060000A1 RID: 161 RVA: 0x00005678 File Offset: 0x00003878
		internal static VorbisCodebook Init(VorbisStreamDecoder vorbis, DataPacket packet, int number)
		{
			VorbisCodebook vorbisCodebook = new VorbisCodebook();
			vorbisCodebook.BookNum = number;
			vorbisCodebook.Init(packet);
			return vorbisCodebook;
		}

		// Token: 0x060000A2 RID: 162 RVA: 0x000056A0 File Offset: 0x000038A0
		private VorbisCodebook()
		{
		}

		// Token: 0x060000A3 RID: 163 RVA: 0x000056AC File Offset: 0x000038AC
		internal void Init(DataPacket packet)
		{
			bool flag = packet.ReadBits(24) != 5653314UL;
			if (flag)
			{
				throw new InvalidDataException();
			}
			this.Dimensions = (int)packet.ReadBits(16);
			this.Entries = (int)packet.ReadBits(24);
			this.Lengths = new int[this.Entries];
			this.InitTree(packet);
			this.InitLookupTable(packet);
		}

		// Token: 0x060000A4 RID: 164 RVA: 0x00005718 File Offset: 0x00003918
		private void InitTree(DataPacket packet)
		{
			int num = 0;
			bool flag2 = packet.ReadBit();
			bool flag;
			if (flag2)
			{
				int num2 = (int)packet.ReadBits(5) + 1;
				int num3 = 0;
				while (num3 < this.Entries)
				{
					int num4 = (int)packet.ReadBits(Utils.ilog(this.Entries - num3));
					while (--num4 >= 0)
					{
						this.Lengths[num3++] = num2;
					}
					num2++;
				}
				num = 0;
				flag = false;
			}
			else
			{
				flag = packet.ReadBit();
				for (int i = 0; i < this.Entries; i++)
				{
					bool flag3 = !flag || packet.ReadBit();
					if (flag3)
					{
						this.Lengths[i] = (int)packet.ReadBits(5) + 1;
						num++;
					}
					else
					{
						this.Lengths[i] = -1;
					}
				}
			}
			this.MaxBits = this.Lengths.Max();
			int[] array = null;
			bool flag4 = flag && num >= this.Entries >> 2;
			if (flag4)
			{
				array = new int[this.Entries];
				Array.Copy(this.Lengths, array, this.Entries);
				flag = false;
			}
			int num5 = flag ? num : 0;
			int num6 = num5;
			int[] array2 = null;
			int[] array3 = null;
			bool flag5 = !flag;
			if (flag5)
			{
				array3 = new int[this.Entries];
			}
			else
			{
				bool flag6 = num6 != 0;
				if (flag6)
				{
					array = new int[num6];
					array3 = new int[num6];
					array2 = new int[num6];
				}
			}
			bool flag7 = !this.ComputeCodewords(flag, num6, array3, array, this.Lengths, this.Entries, array2);
			if (flag7)
			{
				throw new InvalidDataException();
			}
			this.PrefixList = Huffman.BuildPrefixedLinkedList(array2 ?? Enumerable.Range(0, array3.Length).ToArray<int>(), array ?? this.Lengths, array3, out this.PrefixBitLength, out this.PrefixOverflowTree);
		}

		// Token: 0x060000A5 RID: 165 RVA: 0x0000590C File Offset: 0x00003B0C
		private bool ComputeCodewords(bool sparse, int sortedEntries, int[] codewords, int[] codewordLengths, int[] len, int n, int[] values)
		{
			int num = 0;
			uint[] array = new uint[32];
			int i = 0;
			while (i < n && len[i] <= 0)
			{
				i++;
			}
			bool flag = i == n;
			bool result;
			if (flag)
			{
				result = true;
			}
			else
			{
				this.AddEntry(sparse, codewords, codewordLengths, 0U, i, num++, len[i], values);
				for (int j = 1; j <= len[i]; j++)
				{
					array[j] = 1U << 32 - j;
				}
				for (int k = i + 1; k < n; k++)
				{
					int num2 = len[k];
					bool flag2 = num2 <= 0;
					if (!flag2)
					{
						while (num2 > 0 && array[num2] == 0U)
						{
							num2--;
						}
						bool flag3 = num2 == 0;
						if (flag3)
						{
							return false;
						}
						uint num3 = array[num2];
						array[num2] = 0U;
						this.AddEntry(sparse, codewords, codewordLengths, Utils.BitReverse(num3), k, num++, len[k], values);
						bool flag4 = num2 != len[k];
						if (flag4)
						{
							for (int num4 = len[k]; num4 > num2; num4--)
							{
								array[num4] = num3 + (1U << 32 - num4);
							}
						}
					}
				}
				result = true;
			}
			return result;
		}

		// Token: 0x060000A6 RID: 166 RVA: 0x00005A80 File Offset: 0x00003C80
		private void AddEntry(bool sparse, int[] codewords, int[] codewordLengths, uint huffCode, int symbol, int count, int len, int[] values)
		{
			if (sparse)
			{
				codewords[count] = (int)huffCode;
				codewordLengths[count] = len;
				values[count] = symbol;
			}
			else
			{
				codewords[symbol] = (int)huffCode;
			}
		}

		// Token: 0x060000A7 RID: 167 RVA: 0x00005AB4 File Offset: 0x00003CB4
		private void InitLookupTable(DataPacket packet)
		{
			this.MapType = (int)packet.ReadBits(4);
			bool flag2 = this.MapType == 0;
			if (!flag2)
			{
				float num = Utils.ConvertFromVorbisFloat32(packet.ReadUInt32());
				float num2 = Utils.ConvertFromVorbisFloat32(packet.ReadUInt32());
				int count = (int)packet.ReadBits(4) + 1;
				bool flag = packet.ReadBit();
				int num3 = this.Entries * this.Dimensions;
				float[] array = new float[num3];
				bool flag3 = this.MapType == 1;
				if (flag3)
				{
					num3 = this.lookup1_values();
				}
				uint[] array2 = new uint[num3];
				for (int i = 0; i < num3; i++)
				{
					array2[i] = (uint)packet.ReadBits(count);
				}
				bool flag4 = this.MapType == 1;
				if (flag4)
				{
					for (int j = 0; j < this.Entries; j++)
					{
						double num4 = 0.0;
						int num5 = 1;
						for (int k = 0; k < this.Dimensions; k++)
						{
							int num6 = j / num5 % num3;
							double num7 = (double)((float)array2[num6] * num2 + num) + num4;
							array[j * this.Dimensions + k] = (float)num7;
							bool flag5 = flag;
							if (flag5)
							{
								num4 = num7;
							}
							num5 *= num3;
						}
					}
				}
				else
				{
					for (int l = 0; l < this.Entries; l++)
					{
						double num8 = 0.0;
						int num9 = l * this.Dimensions;
						for (int m = 0; m < this.Dimensions; m++)
						{
							double num10 = (double)((float)array2[num9] * num2 + num) + num8;
							array[l * this.Dimensions + m] = (float)num10;
							bool flag6 = flag;
							if (flag6)
							{
								num8 = num10;
							}
							num9++;
						}
					}
				}
				this.LookupTable = array;
			}
		}

		// Token: 0x060000A8 RID: 168 RVA: 0x00005CAC File Offset: 0x00003EAC
		private int lookup1_values()
		{
			int num = (int)Math.Floor(Math.Exp(Math.Log((double)this.Entries) / (double)this.Dimensions));
			bool flag = Math.Floor(Math.Pow((double)(num + 1), (double)this.Dimensions)) <= (double)this.Entries;
			if (flag)
			{
				num++;
			}
			return num;
		}

		// Token: 0x060000A9 RID: 169 RVA: 0x00005D0C File Offset: 0x00003F0C
		internal int DecodeScalar(DataPacket packet)
		{
			int bitsRead;
			int index = (int)packet.TryPeekBits(this.PrefixBitLength, out bitsRead);
			bool flag = bitsRead == 0;
			int result;
			if (flag)
			{
				result = -1;
			}
			else
			{
				HuffmanListNode huffmanListNode = this.PrefixList[index];
				bool flag2 = huffmanListNode != null;
				if (flag2)
				{
					packet.SkipBits(huffmanListNode.Length);
					result = huffmanListNode.Value;
				}
				else
				{
					index = (int)packet.TryPeekBits(this.MaxBits, out bitsRead);
					huffmanListNode = this.PrefixOverflowTree;
					for (;;)
					{
						bool flag3 = huffmanListNode.Bits == (index & huffmanListNode.Mask);
						if (flag3)
						{
							break;
						}
						if ((huffmanListNode = huffmanListNode.Next) == null)
						{
							goto Block_4;
						}
					}
					packet.SkipBits(huffmanListNode.Length);
					return huffmanListNode.Value;
					Block_4:
					result = -1;
				}
			}
			return result;
		}

		// Token: 0x04000038 RID: 56
		internal int BookNum;

		// Token: 0x04000039 RID: 57
		internal int Dimensions;

		// Token: 0x0400003A RID: 58
		internal int Entries;

		// Token: 0x0400003B RID: 59
		private int[] Lengths;

		// Token: 0x0400003C RID: 60
		private float[] LookupTable;

		// Token: 0x0400003D RID: 61
		internal int MapType;

		// Token: 0x0400003E RID: 62
		private HuffmanListNode PrefixOverflowTree;

		// Token: 0x0400003F RID: 63
		private List<HuffmanListNode> PrefixList;

		// Token: 0x04000040 RID: 64
		private int PrefixBitLength;

		// Token: 0x04000041 RID: 65
		private int MaxBits;
	}
}
