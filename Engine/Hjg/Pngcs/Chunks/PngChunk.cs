using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;

namespace Hjg.Pngcs.Chunks
{
	// Token: 0x02000044 RID: 68
	internal abstract class PngChunk
	{
		// Token: 0x1700008B RID: 139
		// (get) Token: 0x060002E7 RID: 743 RVA: 0x00011278 File Offset: 0x0000F478
		// (set) Token: 0x060002E8 RID: 744 RVA: 0x00011280 File Offset: 0x0000F480
		public bool Priority { get; set; }

		// Token: 0x1700008C RID: 140
		// (get) Token: 0x060002E9 RID: 745 RVA: 0x00011289 File Offset: 0x0000F489
		// (set) Token: 0x060002EA RID: 746 RVA: 0x00011291 File Offset: 0x0000F491
		public int ChunkGroup { get; set; }

		// Token: 0x1700008D RID: 141
		// (get) Token: 0x060002EB RID: 747 RVA: 0x0001129A File Offset: 0x0000F49A
		// (set) Token: 0x060002EC RID: 748 RVA: 0x000112A2 File Offset: 0x0000F4A2
		public int Length { get; set; }

		// Token: 0x1700008E RID: 142
		// (get) Token: 0x060002ED RID: 749 RVA: 0x000112AB File Offset: 0x0000F4AB
		// (set) Token: 0x060002EE RID: 750 RVA: 0x000112B3 File Offset: 0x0000F4B3
		public long Offset { get; set; }

		// Token: 0x060002EF RID: 751 RVA: 0x000112BC File Offset: 0x0000F4BC
		protected PngChunk(string id, ImageInfo imgInfo)
		{
			this.Id = id;
			this.ImgInfo = imgInfo;
			this.Crit = ChunkHelper.IsCritical(id);
			this.Pub = ChunkHelper.IsPublic(id);
			this.Safe = ChunkHelper.IsSafeToCopy(id);
			this.Priority = false;
			this.ChunkGroup = -1;
			this.Length = -1;
			this.Offset = 0L;
		}

		// Token: 0x060002F0 RID: 752 RVA: 0x00011324 File Offset: 0x0000F524
		private static Dictionary<string, Type> initFactory()
		{
			return new Dictionary<string, Type>
			{
				{
					"IDAT",
					typeof(PngChunkIDAT)
				},
				{
					"IHDR",
					typeof(PngChunkIHDR)
				},
				{
					"PLTE",
					typeof(PngChunkPLTE)
				},
				{
					"IEND",
					typeof(PngChunkIEND)
				},
				{
					"tEXt",
					typeof(PngChunkTEXT)
				},
				{
					"iTXt",
					typeof(PngChunkITXT)
				},
				{
					"zTXt",
					typeof(PngChunkZTXT)
				},
				{
					"bKGD",
					typeof(PngChunkBKGD)
				},
				{
					"gAMA",
					typeof(PngChunkGAMA)
				},
				{
					"pHYs",
					typeof(PngChunkPHYS)
				},
				{
					"iCCP",
					typeof(PngChunkICCP)
				},
				{
					"tIME",
					typeof(PngChunkTIME)
				},
				{
					"tRNS",
					typeof(PngChunkTRNS)
				},
				{
					"cHRM",
					typeof(PngChunkCHRM)
				},
				{
					"sBIT",
					typeof(PngChunkSBIT)
				},
				{
					"sRGB",
					typeof(PngChunkSRGB)
				},
				{
					"hIST",
					typeof(PngChunkHIST)
				},
				{
					"sPLT",
					typeof(PngChunkSPLT)
				},
				{
					"oFFs",
					typeof(PngChunkOFFS)
				},
				{
					"sTER",
					typeof(PngChunkSTER)
				}
			};
		}

		// Token: 0x060002F1 RID: 753 RVA: 0x000114F5 File Offset: 0x0000F6F5
		public static void FactoryRegister(string chunkId, Type type)
		{
			PngChunk.factoryMap.Add(chunkId, type);
		}

		// Token: 0x060002F2 RID: 754 RVA: 0x00011508 File Offset: 0x0000F708
		internal static bool isKnown(string id)
		{
			return PngChunk.factoryMap.ContainsKey(id);
		}

		// Token: 0x060002F3 RID: 755 RVA: 0x00011528 File Offset: 0x0000F728
		internal bool mustGoBeforePLTE()
		{
			return this.GetOrderingConstraint() == PngChunk.ChunkOrderingConstraint.BEFORE_PLTE_AND_IDAT;
		}

		// Token: 0x060002F4 RID: 756 RVA: 0x00011544 File Offset: 0x0000F744
		internal bool mustGoBeforeIDAT()
		{
			PngChunk.ChunkOrderingConstraint orderingConstraint = this.GetOrderingConstraint();
			bool flag = orderingConstraint != PngChunk.ChunkOrderingConstraint.BEFORE_IDAT && orderingConstraint != PngChunk.ChunkOrderingConstraint.BEFORE_PLTE_AND_IDAT;
			return !flag || orderingConstraint == PngChunk.ChunkOrderingConstraint.AFTER_PLTE_BEFORE_IDAT;
		}

		// Token: 0x060002F5 RID: 757 RVA: 0x00011578 File Offset: 0x0000F778
		internal bool mustGoAfterPLTE()
		{
			return this.GetOrderingConstraint() == PngChunk.ChunkOrderingConstraint.AFTER_PLTE_BEFORE_IDAT;
		}

		// Token: 0x060002F6 RID: 758 RVA: 0x00011594 File Offset: 0x0000F794
		internal static PngChunk Factory(ChunkRaw chunk, ImageInfo info)
		{
			PngChunk pngChunk = PngChunk.FactoryFromId(ChunkHelper.ToString(chunk.IdBytes), info);
			pngChunk.Length = chunk.Length;
			pngChunk.ParseFromRaw(chunk);
			return pngChunk;
		}

		// Token: 0x060002F7 RID: 759 RVA: 0x000115D0 File Offset: 0x0000F7D0
		internal static PngChunk FactoryFromId(string cid, ImageInfo info)
		{
			PngChunk pngChunk = null;
			bool flag = PngChunk.factoryMap == null;
			if (flag)
			{
				PngChunk.initFactory();
			}
			bool flag2 = PngChunk.isKnown(cid);
			if (flag2)
			{
				pngChunk = (PngChunk)PngChunk.factoryMap[cid].GetTypeInfo().DeclaredConstructors.First<ConstructorInfo>().Invoke(new object[]
				{
					info
				});
			}
			bool flag3 = pngChunk == null;
			if (flag3)
			{
				pngChunk = new PngChunkUNKNOWN(cid, info);
			}
			return pngChunk;
		}

		// Token: 0x060002F8 RID: 760 RVA: 0x00011648 File Offset: 0x0000F848
		public ChunkRaw createEmptyChunk(int len, bool alloc)
		{
			return new ChunkRaw(len, ChunkHelper.ToBytes(this.Id), alloc);
		}

		// Token: 0x060002F9 RID: 761 RVA: 0x0001166C File Offset: 0x0000F86C
		public static T CloneChunk<T>(T chunk, ImageInfo info) where T : PngChunk
		{
			PngChunk pngChunk = PngChunk.FactoryFromId(chunk.Id, info);
			bool flag = pngChunk.GetType() != chunk.GetType();
			if (flag)
			{
				string str = "bad class cloning chunk: ";
				Type type = pngChunk.GetType();
				string str2 = (type != null) ? type.ToString() : null;
				string str3 = " ";
				Type type2 = chunk.GetType();
				throw new PngjException(str + str2 + str3 + ((type2 != null) ? type2.ToString() : null));
			}
			pngChunk.CloneDataFromRead(chunk);
			return (T)((object)pngChunk);
		}

		// Token: 0x060002FA RID: 762 RVA: 0x000116FC File Offset: 0x0000F8FC
		internal void write(Stream os)
		{
			ChunkRaw chunkRaw = this.CreateRawChunk();
			if (chunkRaw == null)
			{
				throw new PngjException("null chunk ! creation failed for " + ((this != null) ? this.ToString() : null));
			}
			chunkRaw.WriteChunk(os);
		}

		// Token: 0x060002FB RID: 763 RVA: 0x0001172C File Offset: 0x0000F92C
		public override string ToString()
		{
			return string.Concat(new string[]
			{
				"chunk id= ",
				this.Id,
				" (len=",
				this.Length.ToString(),
				" off=",
				this.Offset.ToString(),
				") c=",
				base.GetType().Name
			});
		}

		// Token: 0x060002FC RID: 764
		public abstract ChunkRaw CreateRawChunk();

		// Token: 0x060002FD RID: 765
		public abstract void ParseFromRaw(ChunkRaw c);

		// Token: 0x060002FE RID: 766
		public abstract void CloneDataFromRead(PngChunk other);

		// Token: 0x060002FF RID: 767
		public abstract bool AllowsMultiple();

		// Token: 0x06000300 RID: 768
		public abstract PngChunk.ChunkOrderingConstraint GetOrderingConstraint();

		// Token: 0x0400019B RID: 411
		public readonly string Id;

		// Token: 0x0400019C RID: 412
		public readonly bool Crit;

		// Token: 0x0400019D RID: 413
		public readonly bool Pub;

		// Token: 0x0400019E RID: 414
		public readonly bool Safe;

		// Token: 0x0400019F RID: 415
		protected readonly ImageInfo ImgInfo;

		// Token: 0x040001A0 RID: 416
		private static Dictionary<string, Type> factoryMap = PngChunk.initFactory();

		// Token: 0x0200016C RID: 364
		public enum ChunkOrderingConstraint
		{
			// Token: 0x04000676 RID: 1654
			NONE,
			// Token: 0x04000677 RID: 1655
			BEFORE_PLTE_AND_IDAT,
			// Token: 0x04000678 RID: 1656
			AFTER_PLTE_BEFORE_IDAT,
			// Token: 0x04000679 RID: 1657
			BEFORE_IDAT,
			// Token: 0x0400067A RID: 1658
			NA
		}
	}
}
