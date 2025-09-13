using System;
using System.Collections.Generic;
using System.IO;
using Hjg.Pngcs.Zlib;

namespace Hjg.Pngcs.Chunks
{
	// Token: 0x0200003B RID: 59
	internal class ChunkHelper
	{
		// Token: 0x060002AA RID: 682 RVA: 0x00010338 File Offset: 0x0000E538
		public static byte[] ToBytes(string x)
		{
			return PngHelperInternal.charsetLatin1.GetBytes(x);
		}

		// Token: 0x060002AB RID: 683 RVA: 0x00010358 File Offset: 0x0000E558
		public static string ToString(byte[] x)
		{
			return PngHelperInternal.charsetLatin1.GetString(x, 0, x.Length);
		}

		// Token: 0x060002AC RID: 684 RVA: 0x0001037C File Offset: 0x0000E57C
		public static string ToString(byte[] x, int offset, int len)
		{
			return PngHelperInternal.charsetLatin1.GetString(x, offset, len);
		}

		// Token: 0x060002AD RID: 685 RVA: 0x0001039C File Offset: 0x0000E59C
		public static byte[] ToBytesUTF8(string x)
		{
			return PngHelperInternal.charsetUtf8.GetBytes(x);
		}

		// Token: 0x060002AE RID: 686 RVA: 0x000103BC File Offset: 0x0000E5BC
		public static string ToStringUTF8(byte[] x)
		{
			return PngHelperInternal.charsetUtf8.GetString(x, 0, x.Length);
		}

		// Token: 0x060002AF RID: 687 RVA: 0x000103E0 File Offset: 0x0000E5E0
		public static string ToStringUTF8(byte[] x, int offset, int len)
		{
			return PngHelperInternal.charsetUtf8.GetString(x, offset, len);
		}

		// Token: 0x060002B0 RID: 688 RVA: 0x000103FF File Offset: 0x0000E5FF
		public static void WriteBytesToStream(Stream stream, byte[] bytes)
		{
			stream.Write(bytes, 0, bytes.Length);
		}

		// Token: 0x060002B1 RID: 689 RVA: 0x00010410 File Offset: 0x0000E610
		public static bool IsCritical(string id)
		{
			return char.IsUpper(id[0]);
		}

		// Token: 0x060002B2 RID: 690 RVA: 0x00010430 File Offset: 0x0000E630
		public static bool IsPublic(string id)
		{
			return char.IsUpper(id[1]);
		}

		// Token: 0x060002B3 RID: 691 RVA: 0x00010450 File Offset: 0x0000E650
		public static bool IsSafeToCopy(string id)
		{
			return !char.IsUpper(id[3]);
		}

		// Token: 0x060002B4 RID: 692 RVA: 0x00010474 File Offset: 0x0000E674
		public static bool IsUnknown(PngChunk chunk)
		{
			return chunk is PngChunkUNKNOWN;
		}

		// Token: 0x060002B5 RID: 693 RVA: 0x00010490 File Offset: 0x0000E690
		public static int PosNullByte(byte[] bytes)
		{
			for (int i = 0; i < bytes.Length; i++)
			{
				bool flag = bytes[i] == 0;
				if (flag)
				{
					return i;
				}
			}
			return -1;
		}

		// Token: 0x060002B6 RID: 694 RVA: 0x000104C8 File Offset: 0x0000E6C8
		public static bool ShouldLoad(string id, ChunkLoadBehaviour behav)
		{
			bool flag2 = ChunkHelper.IsCritical(id);
			bool result;
			if (flag2)
			{
				result = true;
			}
			else
			{
				bool flag = PngChunk.isKnown(id);
				switch (behav)
				{
				case ChunkLoadBehaviour.LOAD_CHUNK_NEVER:
					result = false;
					break;
				case ChunkLoadBehaviour.LOAD_CHUNK_KNOWN:
					result = flag;
					break;
				case ChunkLoadBehaviour.LOAD_CHUNK_IF_SAFE:
				{
					bool flag3 = !flag;
					result = (!flag3 || ChunkHelper.IsSafeToCopy(id));
					break;
				}
				case ChunkLoadBehaviour.LOAD_CHUNK_ALWAYS:
					result = true;
					break;
				default:
					result = false;
					break;
				}
			}
			return result;
		}

		// Token: 0x060002B7 RID: 695 RVA: 0x00010534 File Offset: 0x0000E734
		internal static byte[] compressBytes(byte[] ori, bool compress)
		{
			return ChunkHelper.compressBytes(ori, 0, ori.Length, compress);
		}

		// Token: 0x060002B8 RID: 696 RVA: 0x00010554 File Offset: 0x0000E754
		internal static byte[] compressBytes(byte[] ori, int offset, int len, bool compress)
		{
			byte[] result;
			try
			{
				MemoryStream memoryStream = new MemoryStream(ori, offset, len);
				Stream stream = memoryStream;
				bool flag = !compress;
				if (flag)
				{
					stream = ZlibStreamFactory.createZlibInputStream(memoryStream);
				}
				MemoryStream memoryStream2 = new MemoryStream();
				Stream stream2 = memoryStream2;
				if (compress)
				{
					stream2 = ZlibStreamFactory.createZlibOutputStream(memoryStream2);
				}
				ChunkHelper.shovelInToOut(stream, stream2);
				stream.Dispose();
				stream2.Dispose();
				result = memoryStream2.ToArray();
			}
			catch (Exception cause)
			{
				throw new PngjException(cause);
			}
			return result;
		}

		// Token: 0x060002B9 RID: 697 RVA: 0x000105D8 File Offset: 0x0000E7D8
		private static void shovelInToOut(Stream inx, Stream outx)
		{
			byte[] buffer = new byte[1024];
			int count;
			while ((count = inx.Read(buffer, 0, 1024)) > 0)
			{
				outx.Write(buffer, 0, count);
			}
		}

		// Token: 0x060002BA RID: 698 RVA: 0x00010618 File Offset: 0x0000E818
		internal static bool maskMatch(int v, int mask)
		{
			return (v & mask) != 0;
		}

		// Token: 0x060002BB RID: 699 RVA: 0x00010630 File Offset: 0x0000E830
		public static List<PngChunk> FilterList(List<PngChunk> list, ChunkPredicate predicateKeep)
		{
			List<PngChunk> list2 = new List<PngChunk>();
			foreach (PngChunk item in list)
			{
				bool flag = predicateKeep.Matches(item);
				if (flag)
				{
					list2.Add(item);
				}
			}
			return list2;
		}

		// Token: 0x060002BC RID: 700 RVA: 0x000106A0 File Offset: 0x0000E8A0
		public static int TrimList(List<PngChunk> list, ChunkPredicate predicateRemove)
		{
			int num = 0;
			for (int num2 = list.Count - 1; num2 >= 0; num2--)
			{
				bool flag = predicateRemove.Matches(list[num2]);
				if (flag)
				{
					list.RemoveAt(num2);
					num++;
				}
			}
			return num;
		}

		// Token: 0x060002BD RID: 701 RVA: 0x000106F4 File Offset: 0x0000E8F4
		public static bool Equivalent(PngChunk c1, PngChunk c2)
		{
			bool flag = c1 == c2;
			bool result;
			if (flag)
			{
				result = true;
			}
			else
			{
				bool flag2 = c1 == null || c2 == null || !c1.Id.Equals(c2.Id);
				if (flag2)
				{
					result = false;
				}
				else
				{
					bool flag3 = c1.GetType() != c2.GetType();
					if (flag3)
					{
						result = false;
					}
					else
					{
						bool flag4 = !c2.AllowsMultiple();
						if (flag4)
						{
							result = true;
						}
						else
						{
							bool flag5 = c1 is PngChunkTextVar;
							if (flag5)
							{
								result = ((PngChunkTextVar)c1).GetKey().Equals(((PngChunkTextVar)c2).GetKey());
							}
							else
							{
								bool flag6 = c1 is PngChunkSPLT;
								result = (flag6 && ((PngChunkSPLT)c1).PalName.Equals(((PngChunkSPLT)c2).PalName));
							}
						}
					}
				}
			}
			return result;
		}

		// Token: 0x060002BE RID: 702 RVA: 0x000107CC File Offset: 0x0000E9CC
		public static bool IsText(PngChunk c)
		{
			return c is PngChunkTextVar;
		}

		// Token: 0x0400016D RID: 365
		internal const string IHDR = "IHDR";

		// Token: 0x0400016E RID: 366
		internal const string PLTE = "PLTE";

		// Token: 0x0400016F RID: 367
		internal const string IDAT = "IDAT";

		// Token: 0x04000170 RID: 368
		internal const string IEND = "IEND";

		// Token: 0x04000171 RID: 369
		internal const string cHRM = "cHRM";

		// Token: 0x04000172 RID: 370
		internal const string gAMA = "gAMA";

		// Token: 0x04000173 RID: 371
		internal const string iCCP = "iCCP";

		// Token: 0x04000174 RID: 372
		internal const string sBIT = "sBIT";

		// Token: 0x04000175 RID: 373
		internal const string sRGB = "sRGB";

		// Token: 0x04000176 RID: 374
		internal const string bKGD = "bKGD";

		// Token: 0x04000177 RID: 375
		internal const string hIST = "hIST";

		// Token: 0x04000178 RID: 376
		internal const string tRNS = "tRNS";

		// Token: 0x04000179 RID: 377
		internal const string pHYs = "pHYs";

		// Token: 0x0400017A RID: 378
		internal const string sPLT = "sPLT";

		// Token: 0x0400017B RID: 379
		internal const string tIME = "tIME";

		// Token: 0x0400017C RID: 380
		internal const string iTXt = "iTXt";

		// Token: 0x0400017D RID: 381
		internal const string tEXt = "tEXt";

		// Token: 0x0400017E RID: 382
		internal const string zTXt = "zTXt";

		// Token: 0x0400017F RID: 383
		internal static readonly byte[] b_IHDR = ChunkHelper.ToBytes("IHDR");

		// Token: 0x04000180 RID: 384
		internal static readonly byte[] b_PLTE = ChunkHelper.ToBytes("PLTE");

		// Token: 0x04000181 RID: 385
		internal static readonly byte[] b_IDAT = ChunkHelper.ToBytes("IDAT");

		// Token: 0x04000182 RID: 386
		internal static readonly byte[] b_IEND = ChunkHelper.ToBytes("IEND");
	}
}
