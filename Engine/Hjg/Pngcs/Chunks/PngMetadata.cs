using System;
using System.Collections.Generic;

namespace Hjg.Pngcs.Chunks
{
	// Token: 0x0200005E RID: 94
	internal class PngMetadata
	{
		// Token: 0x060003DA RID: 986 RVA: 0x00014504 File Offset: 0x00012704
		internal PngMetadata(ChunksList chunks)
		{
			this.chunkList = chunks;
			bool flag = chunks is ChunksListForWrite;
			if (flag)
			{
				this.ReadOnly = false;
			}
			else
			{
				this.ReadOnly = true;
			}
		}

		// Token: 0x060003DB RID: 987 RVA: 0x00014544 File Offset: 0x00012744
		public void QueueChunk(PngChunk chunk, bool lazyOverwrite)
		{
			ChunksListForWrite chunkListW = this.getChunkListW();
			bool readOnly = this.ReadOnly;
			if (readOnly)
			{
				throw new PngjException("cannot set chunk : readonly metadata");
			}
			if (lazyOverwrite)
			{
				ChunkHelper.TrimList(chunkListW.GetQueuedChunks(), new ChunkPredicateEquiv(chunk));
			}
			chunkListW.Queue(chunk);
		}

		// Token: 0x060003DC RID: 988 RVA: 0x00014590 File Offset: 0x00012790
		public void QueueChunk(PngChunk chunk)
		{
			this.QueueChunk(chunk, true);
		}

		// Token: 0x060003DD RID: 989 RVA: 0x0001459C File Offset: 0x0001279C
		private ChunksListForWrite getChunkListW()
		{
			return (ChunksListForWrite)this.chunkList;
		}

		// Token: 0x060003DE RID: 990 RVA: 0x000145BC File Offset: 0x000127BC
		public double[] GetDpi()
		{
			PngChunk byId = this.chunkList.GetById1("pHYs", true);
			bool flag = byId == null;
			double[] result;
			if (flag)
			{
				result = new double[]
				{
					-1.0,
					-1.0
				};
			}
			else
			{
				result = ((PngChunkPHYS)byId).GetAsDpi2();
			}
			return result;
		}

		// Token: 0x060003DF RID: 991 RVA: 0x00014618 File Offset: 0x00012818
		public void SetDpi(double dpix, double dpiy)
		{
			PngChunkPHYS pngChunkPHYS = new PngChunkPHYS(this.chunkList.imageInfo);
			pngChunkPHYS.SetAsDpi2(dpix, dpiy);
			this.QueueChunk(pngChunkPHYS);
		}

		// Token: 0x060003E0 RID: 992 RVA: 0x00014648 File Offset: 0x00012848
		public void SetDpi(double dpi)
		{
			this.SetDpi(dpi, dpi);
		}

		// Token: 0x060003E1 RID: 993 RVA: 0x00014654 File Offset: 0x00012854
		public PngChunkTIME SetTimeNow(int nsecs)
		{
			PngChunkTIME pngChunkTIME = new PngChunkTIME(this.chunkList.imageInfo);
			pngChunkTIME.SetNow(nsecs);
			this.QueueChunk(pngChunkTIME);
			return pngChunkTIME;
		}

		// Token: 0x060003E2 RID: 994 RVA: 0x00014688 File Offset: 0x00012888
		public PngChunkTIME SetTimeNow()
		{
			return this.SetTimeNow(0);
		}

		// Token: 0x060003E3 RID: 995 RVA: 0x000146A4 File Offset: 0x000128A4
		public PngChunkTIME SetTimeYMDHMS(int year, int mon, int day, int hour, int min, int sec)
		{
			PngChunkTIME pngChunkTIME = new PngChunkTIME(this.chunkList.imageInfo);
			pngChunkTIME.SetYMDHMS(year, mon, day, hour, min, sec);
			this.QueueChunk(pngChunkTIME, true);
			return pngChunkTIME;
		}

		// Token: 0x060003E4 RID: 996 RVA: 0x000146E4 File Offset: 0x000128E4
		public PngChunkTIME GetTime()
		{
			return (PngChunkTIME)this.chunkList.GetById1("tIME");
		}

		// Token: 0x060003E5 RID: 997 RVA: 0x0001470C File Offset: 0x0001290C
		public string GetTimeAsString()
		{
			PngChunkTIME time = this.GetTime();
			bool flag = time != null;
			string result;
			if (flag)
			{
				result = time.GetAsString();
			}
			else
			{
				result = "";
			}
			return result;
		}

		// Token: 0x060003E6 RID: 998 RVA: 0x0001473C File Offset: 0x0001293C
		public PngChunkTextVar SetText(string key, string val, bool useLatin1, bool compress)
		{
			bool flag = compress && !useLatin1;
			if (flag)
			{
				throw new PngjException("cannot compress non latin text");
			}
			PngChunkTextVar pngChunkTextVar;
			if (useLatin1)
			{
				pngChunkTextVar = ((!compress) ? new PngChunkTEXT(this.chunkList.imageInfo) : new PngChunkZTXT(this.chunkList.imageInfo));
			}
			else
			{
				pngChunkTextVar = new PngChunkITXT(this.chunkList.imageInfo);
				((PngChunkITXT)pngChunkTextVar).SetLangtag(key);
			}
			pngChunkTextVar.SetKeyVal(key, val);
			this.QueueChunk(pngChunkTextVar, true);
			return pngChunkTextVar;
		}

		// Token: 0x060003E7 RID: 999 RVA: 0x000147CC File Offset: 0x000129CC
		public PngChunkTextVar SetText(string key, string val)
		{
			return this.SetText(key, val, false, false);
		}

		// Token: 0x060003E8 RID: 1000 RVA: 0x000147E8 File Offset: 0x000129E8
		public List<PngChunkTextVar> GetTxtsForKey(string key)
		{
			List<PngChunkTextVar> list = new List<PngChunkTextVar>();
			foreach (PngChunk item in this.chunkList.GetById("tEXt", key))
			{
				list.Add((PngChunkTextVar)item);
			}
			foreach (PngChunk item2 in this.chunkList.GetById("zTXt", key))
			{
				list.Add((PngChunkTextVar)item2);
			}
			foreach (PngChunk item3 in this.chunkList.GetById("iTXt", key))
			{
				list.Add((PngChunkTextVar)item3);
			}
			return list;
		}

		// Token: 0x060003E9 RID: 1001 RVA: 0x00014914 File Offset: 0x00012B14
		public string GetTxtForKey(string key)
		{
			string text = "";
			List<PngChunkTextVar> txtsForKey = this.GetTxtsForKey(key);
			bool flag = txtsForKey.Count == 0;
			string result;
			if (flag)
			{
				result = text;
			}
			else
			{
				foreach (PngChunkTextVar item in txtsForKey)
				{
					text = text + item.GetVal() + "\n";
				}
				result = text.Trim();
			}
			return result;
		}

		// Token: 0x060003EA RID: 1002 RVA: 0x000149A0 File Offset: 0x00012BA0
		public PngChunkPLTE GetPLTE()
		{
			return (PngChunkPLTE)this.chunkList.GetById1("PLTE");
		}

		// Token: 0x060003EB RID: 1003 RVA: 0x000149C8 File Offset: 0x00012BC8
		public PngChunkPLTE CreatePLTEChunk()
		{
			PngChunkPLTE pngChunkPLTE = new PngChunkPLTE(this.chunkList.imageInfo);
			this.QueueChunk(pngChunkPLTE);
			return pngChunkPLTE;
		}

		// Token: 0x060003EC RID: 1004 RVA: 0x000149F4 File Offset: 0x00012BF4
		public PngChunkTRNS GetTRNS()
		{
			return (PngChunkTRNS)this.chunkList.GetById1("tRNS");
		}

		// Token: 0x060003ED RID: 1005 RVA: 0x00014A1C File Offset: 0x00012C1C
		public PngChunkTRNS CreateTRNSChunk()
		{
			PngChunkTRNS pngChunkTRNS = new PngChunkTRNS(this.chunkList.imageInfo);
			this.QueueChunk(pngChunkTRNS);
			return pngChunkTRNS;
		}

		// Token: 0x04000202 RID: 514
		private readonly ChunksList chunkList;

		// Token: 0x04000203 RID: 515
		private readonly bool ReadOnly;
	}
}
