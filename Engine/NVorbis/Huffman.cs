using System;
using System.Collections.Generic;

namespace NVorbis
{
	// Token: 0x02000004 RID: 4
	internal static class Huffman
	{
		// Token: 0x06000045 RID: 69 RVA: 0x00002B68 File Offset: 0x00000D68
		internal static List<HuffmanListNode> BuildPrefixedLinkedList(int[] values, int[] lengthList, int[] codeList, out int tableBits, out HuffmanListNode firstOverflowNode)
		{
			HuffmanListNode[] array = new HuffmanListNode[lengthList.Length];
			int num = 0;
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = new HuffmanListNode
				{
					Value = values[i],
					Length = ((lengthList[i] <= 0) ? 99999 : lengthList[i]),
					Bits = codeList[i],
					Mask = (1 << lengthList[i]) - 1
				};
				bool flag = lengthList[i] > 0 && num < lengthList[i];
				if (flag)
				{
					num = lengthList[i];
				}
			}
			Array.Sort<HuffmanListNode>(array, new Comparison<HuffmanListNode>(Huffman.SortCallback));
			tableBits = ((num > 10) ? 10 : num);
			List<HuffmanListNode> list = new List<HuffmanListNode>(1 << tableBits);
			firstOverflowNode = null;
			int j = 0;
			while (j < array.Length && array[j].Length < 99999)
			{
				bool flag2 = firstOverflowNode == null;
				if (flag2)
				{
					int length = array[j].Length;
					bool flag3 = length > tableBits;
					if (flag3)
					{
						firstOverflowNode = array[j];
					}
					else
					{
						int num2 = 1 << tableBits - length;
						HuffmanListNode huffmanListNode = array[j];
						for (int k = 0; k < num2; k++)
						{
							int num3 = k << length | huffmanListNode.Bits;
							while (list.Count <= num3)
							{
								list.Add(null);
							}
							list[num3] = huffmanListNode;
						}
					}
				}
				else
				{
					array[j - 1].Next = array[j];
				}
				IL_163:
				j++;
				continue;
				goto IL_163;
			}
			while (list.Count < 1 << tableBits)
			{
				list.Add(null);
			}
			return list;
		}

		// Token: 0x06000046 RID: 70 RVA: 0x00002D2C File Offset: 0x00000F2C
		private static int SortCallback(HuffmanListNode i1, HuffmanListNode i2)
		{
			int num = i1.Length - i2.Length;
			bool flag = num == 0;
			int result;
			if (flag)
			{
				result = i1.Bits - i2.Bits;
			}
			else
			{
				result = num;
			}
			return result;
		}

		// Token: 0x04000014 RID: 20
		private const int MAX_TABLE_BITS = 10;
	}
}
