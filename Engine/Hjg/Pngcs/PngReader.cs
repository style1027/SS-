using System;
using System.Collections.Generic;
using System.IO;
using Hjg.Pngcs.Chunks;
using Hjg.Pngcs.Zlib;

namespace Hjg.Pngcs
{
	// Token: 0x0200002E RID: 46
	internal class PngReader
	{
		// Token: 0x17000072 RID: 114
		// (get) Token: 0x060001FD RID: 509 RVA: 0x0000CCCB File Offset: 0x0000AECB
		// (set) Token: 0x060001FE RID: 510 RVA: 0x0000CCD3 File Offset: 0x0000AED3
		public ImageInfo ImgInfo { get; private set; }

		// Token: 0x17000073 RID: 115
		// (get) Token: 0x060001FF RID: 511 RVA: 0x0000CCDC File Offset: 0x0000AEDC
		// (set) Token: 0x06000200 RID: 512 RVA: 0x0000CCE4 File Offset: 0x0000AEE4
		public ChunkLoadBehaviour ChunkLoadBehaviour { get; set; }

		// Token: 0x17000074 RID: 116
		// (get) Token: 0x06000201 RID: 513 RVA: 0x0000CCED File Offset: 0x0000AEED
		// (set) Token: 0x06000202 RID: 514 RVA: 0x0000CCF5 File Offset: 0x0000AEF5
		public bool ShouldCloseStream { get; set; }

		// Token: 0x17000075 RID: 117
		// (get) Token: 0x06000203 RID: 515 RVA: 0x0000CCFE File Offset: 0x0000AEFE
		// (set) Token: 0x06000204 RID: 516 RVA: 0x0000CD06 File Offset: 0x0000AF06
		public long MaxBytesMetadata { get; set; }

		// Token: 0x17000076 RID: 118
		// (get) Token: 0x06000205 RID: 517 RVA: 0x0000CD0F File Offset: 0x0000AF0F
		// (set) Token: 0x06000206 RID: 518 RVA: 0x0000CD17 File Offset: 0x0000AF17
		public long MaxTotalBytesRead { get; set; }

		// Token: 0x17000077 RID: 119
		// (get) Token: 0x06000207 RID: 519 RVA: 0x0000CD20 File Offset: 0x0000AF20
		// (set) Token: 0x06000208 RID: 520 RVA: 0x0000CD28 File Offset: 0x0000AF28
		public int SkipChunkMaxSize { get; set; }

		// Token: 0x17000078 RID: 120
		// (get) Token: 0x06000209 RID: 521 RVA: 0x0000CD31 File Offset: 0x0000AF31
		// (set) Token: 0x0600020A RID: 522 RVA: 0x0000CD39 File Offset: 0x0000AF39
		public string[] SkipChunkIds { get; set; }

		// Token: 0x17000079 RID: 121
		// (get) Token: 0x0600020B RID: 523 RVA: 0x0000CD42 File Offset: 0x0000AF42
		// (set) Token: 0x0600020C RID: 524 RVA: 0x0000CD4A File Offset: 0x0000AF4A
		public int CurrentChunkGroup { get; private set; }

		// Token: 0x0600020D RID: 525 RVA: 0x0000CD53 File Offset: 0x0000AF53
		public PngReader(Stream inputStream) : this(inputStream, "[NO FILENAME AVAILABLE]")
		{
		}

		// Token: 0x0600020E RID: 526 RVA: 0x0000CD64 File Offset: 0x0000AF64
		public PngReader(Stream inputStream, string filename)
		{
			this.filename = ((filename == null) ? "" : filename);
			this.inputStream = inputStream;
			this.chunksList = new ChunksList(null);
			this.metadata = new PngMetadata(this.chunksList);
			this.offset = 0L;
			this.CurrentChunkGroup = -1;
			this.ShouldCloseStream = true;
			this.MaxBytesMetadata = 5242880L;
			this.MaxTotalBytesRead = 209715200L;
			this.SkipChunkMaxSize = 2097152;
			this.SkipChunkIds = new string[]
			{
				"fdAT"
			};
			this.ChunkLoadBehaviour = ChunkLoadBehaviour.LOAD_CHUNK_ALWAYS;
			byte[] array = new byte[8];
			PngHelperInternal.ReadBytes(inputStream, array, 0, array.Length);
			this.offset += (long)array.Length;
			bool flag = !PngCsUtils.arraysEqual(array, PngHelperInternal.PNG_ID_SIGNATURE);
			if (flag)
			{
				throw new PngjInputException("Bad PNG signature");
			}
			this.CurrentChunkGroup = 0;
			int num = PngHelperInternal.ReadInt4(inputStream);
			this.offset += 4L;
			bool flag2 = num != 13;
			if (flag2)
			{
				throw new Exception("IDHR chunk len != 13 ?? " + num.ToString());
			}
			byte[] array2 = new byte[4];
			PngHelperInternal.ReadBytes(inputStream, array2, 0, 4);
			bool flag3 = !PngCsUtils.arraysEqual4(array2, ChunkHelper.b_IHDR);
			if (flag3)
			{
				throw new PngjInputException("IHDR not found as first chunk??? [" + ChunkHelper.ToString(array2) + "]");
			}
			this.offset += 4L;
			PngChunkIHDR pngChunkIHDR = (PngChunkIHDR)this.ReadChunk(array2, num, false);
			bool alpha = (pngChunkIHDR.Colormodel & 4) != 0;
			bool palette = (pngChunkIHDR.Colormodel & 1) != 0;
			bool grayscale = pngChunkIHDR.Colormodel == 0 || pngChunkIHDR.Colormodel == 4;
			this.ImgInfo = new ImageInfo(pngChunkIHDR.Cols, pngChunkIHDR.Rows, pngChunkIHDR.Bitspc, alpha, grayscale, palette);
			this.rowb = new byte[this.ImgInfo.BytesPerRow + 1];
			this.rowbprev = new byte[this.rowb.Length];
			this.rowbfilter = new byte[this.rowb.Length];
			this.interlaced = (pngChunkIHDR.Interlaced == 1);
			this.deinterlacer = (this.interlaced ? new PngDeinterlacer(this.ImgInfo) : null);
			bool flag4 = pngChunkIHDR.Filmeth != 0 || pngChunkIHDR.Compmeth != 0 || (pngChunkIHDR.Interlaced & 65534) != 0;
			if (flag4)
			{
				throw new PngjInputException("compmethod or filtermethod or interlaced unrecognized");
			}
			bool flag5 = pngChunkIHDR.Colormodel < 0 || pngChunkIHDR.Colormodel > 6 || pngChunkIHDR.Colormodel == 1 || pngChunkIHDR.Colormodel == 5;
			if (flag5)
			{
				throw new PngjInputException("Invalid colormodel " + pngChunkIHDR.Colormodel.ToString());
			}
			bool flag6 = pngChunkIHDR.Bitspc != 1 && pngChunkIHDR.Bitspc != 2 && pngChunkIHDR.Bitspc != 4 && pngChunkIHDR.Bitspc != 8 && pngChunkIHDR.Bitspc != 16;
			if (flag6)
			{
				throw new PngjInputException("Invalid bit depth " + pngChunkIHDR.Bitspc.ToString());
			}
		}

		// Token: 0x0600020F RID: 527 RVA: 0x0000D098 File Offset: 0x0000B298
		private bool FirstChunksNotYetRead()
		{
			return this.CurrentChunkGroup < 1;
		}

		// Token: 0x06000210 RID: 528 RVA: 0x0000D0B4 File Offset: 0x0000B2B4
		private void ReadLastAndClose()
		{
			bool flag = this.CurrentChunkGroup < 5;
			if (flag)
			{
				try
				{
					this.idatIstream.Dispose();
				}
				catch (Exception)
				{
				}
				this.ReadLastChunks();
			}
			this.Close();
		}

		// Token: 0x06000211 RID: 529 RVA: 0x0000D104 File Offset: 0x0000B304
		private void Close()
		{
			bool flag = this.CurrentChunkGroup < 6;
			if (flag)
			{
				try
				{
					this.idatIstream.Dispose();
				}
				catch (Exception)
				{
				}
				this.CurrentChunkGroup = 6;
			}
			bool shouldCloseStream = this.ShouldCloseStream;
			if (shouldCloseStream)
			{
				this.inputStream.Dispose();
			}
		}

		// Token: 0x06000212 RID: 530 RVA: 0x0000D168 File Offset: 0x0000B368
		private void UnfilterRow(int nbytes)
		{
			int num = (int)this.rowbfilter[0];
			switch (num)
			{
			case 0:
				this.UnfilterRowNone(nbytes);
				break;
			case 1:
				this.UnfilterRowSub(nbytes);
				break;
			case 2:
				this.UnfilterRowUp(nbytes);
				break;
			case 3:
				this.UnfilterRowAverage(nbytes);
				break;
			case 4:
				this.UnfilterRowPaeth(nbytes);
				break;
			default:
				throw new PngjInputException("Filter type " + num.ToString() + " not implemented");
			}
			bool flag = this.crctest != null;
			if (flag)
			{
				this.crctest.Update(this.rowb, 1, nbytes);
			}
		}

		// Token: 0x06000213 RID: 531 RVA: 0x0000D210 File Offset: 0x0000B410
		private void UnfilterRowAverage(int nbytes)
		{
			int num = 1 - this.ImgInfo.BytesPixel;
			int num2 = 1;
			while (num2 <= nbytes)
			{
				int num3 = (int)((num > 0) ? this.rowb[num] : 0);
				this.rowb[num2] = (byte)((int)this.rowbfilter[num2] + (num3 + (int)(this.rowbprev[num2] & byte.MaxValue)) / 2);
				num2++;
				num++;
			}
		}

		// Token: 0x06000214 RID: 532 RVA: 0x0000D27C File Offset: 0x0000B47C
		private void UnfilterRowNone(int nbytes)
		{
			for (int i = 1; i <= nbytes; i++)
			{
				this.rowb[i] = this.rowbfilter[i];
			}
		}

		// Token: 0x06000215 RID: 533 RVA: 0x0000D2B0 File Offset: 0x0000B4B0
		private void UnfilterRowPaeth(int nbytes)
		{
			int num = 1 - this.ImgInfo.BytesPixel;
			int num2 = 1;
			while (num2 <= nbytes)
			{
				int a = (int)((num > 0) ? this.rowb[num] : 0);
				int c = (int)((num > 0) ? this.rowbprev[num] : 0);
				this.rowb[num2] = (byte)((int)this.rowbfilter[num2] + PngHelperInternal.FilterPaethPredictor(a, (int)this.rowbprev[num2], c));
				num2++;
				num++;
			}
		}

		// Token: 0x06000216 RID: 534 RVA: 0x0000D328 File Offset: 0x0000B528
		private void UnfilterRowSub(int nbytes)
		{
			int i;
			for (i = 1; i <= this.ImgInfo.BytesPixel; i++)
			{
				this.rowb[i] = this.rowbfilter[i];
			}
			int num = 1;
			i = this.ImgInfo.BytesPixel + 1;
			while (i <= nbytes)
			{
				this.rowb[i] = this.rowbfilter[i] + this.rowb[num];
				i++;
				num++;
			}
		}

		// Token: 0x06000217 RID: 535 RVA: 0x0000D3A8 File Offset: 0x0000B5A8
		private void UnfilterRowUp(int nbytes)
		{
			for (int i = 1; i <= nbytes; i++)
			{
				this.rowb[i] = this.rowbfilter[i] + this.rowbprev[i];
			}
		}

		// Token: 0x06000218 RID: 536 RVA: 0x0000D3E8 File Offset: 0x0000B5E8
		private void ReadFirstChunks()
		{
			bool flag2 = !this.FirstChunksNotYetRead();
			if (!flag2)
			{
				int num = 0;
				bool flag = false;
				byte[] array = new byte[4];
				this.CurrentChunkGroup = 1;
				while (!flag)
				{
					num = PngHelperInternal.ReadInt4(this.inputStream);
					this.offset += 4L;
					bool flag3 = num < 0;
					if (flag3)
					{
						break;
					}
					PngHelperInternal.ReadBytes(this.inputStream, array, 0, 4);
					this.offset += 4L;
					bool flag4 = PngCsUtils.arraysEqual4(array, ChunkHelper.b_IDAT);
					if (flag4)
					{
						flag = true;
						this.CurrentChunkGroup = 4;
						this.chunksList.AppendReadChunk(new PngChunkIDAT(this.ImgInfo, num, this.offset - 8L), this.CurrentChunkGroup);
						break;
					}
					bool flag5 = PngCsUtils.arraysEqual4(array, ChunkHelper.b_IEND);
					if (flag5)
					{
						throw new PngjInputException("END chunk found before image data (IDAT) at offset=" + this.offset.ToString());
					}
					string text = ChunkHelper.ToString(array);
					bool flag6 = text.Equals("PLTE");
					if (flag6)
					{
						this.CurrentChunkGroup = 2;
					}
					this.ReadChunk(array, num, false);
					bool flag7 = text.Equals("PLTE");
					if (flag7)
					{
						this.CurrentChunkGroup = 3;
					}
				}
				int num2 = flag ? num : -1;
				bool flag8 = num2 < 0;
				if (flag8)
				{
					throw new PngjInputException("first idat chunk not found!");
				}
				this.iIdatCstream = new PngIDatChunkInputStream(this.inputStream, num2, this.offset);
				this.idatIstream = ZlibStreamFactory.createZlibInputStream(this.iIdatCstream, true);
				bool flag9 = !this.crcEnabled;
				if (flag9)
				{
					this.iIdatCstream.DisableCrcCheck();
				}
			}
		}

		// Token: 0x06000219 RID: 537 RVA: 0x0000D5A0 File Offset: 0x0000B7A0
		private void ReadLastChunks()
		{
			this.CurrentChunkGroup = 5;
			bool flag4 = !this.iIdatCstream.IsEnded();
			if (flag4)
			{
				this.iIdatCstream.ForceChunkEnd();
			}
			int num = this.iIdatCstream.GetLenLastChunk();
			byte[] idLastChunk = this.iIdatCstream.GetIdLastChunk();
			bool flag = false;
			bool flag2 = true;
			while (!flag)
			{
				bool flag3 = false;
				bool flag5 = !flag2;
				if (flag5)
				{
					num = PngHelperInternal.ReadInt4(this.inputStream);
					this.offset += 4L;
					bool flag6 = num < 0;
					if (flag6)
					{
						throw new PngjInputException("bad len " + num.ToString());
					}
					PngHelperInternal.ReadBytes(this.inputStream, idLastChunk, 0, 4);
					this.offset += 4L;
				}
				flag2 = false;
				bool flag7 = PngCsUtils.arraysEqual4(idLastChunk, ChunkHelper.b_IDAT);
				if (flag7)
				{
					flag3 = true;
				}
				else
				{
					bool flag8 = PngCsUtils.arraysEqual4(idLastChunk, ChunkHelper.b_IEND);
					if (flag8)
					{
						this.CurrentChunkGroup = 6;
						flag = true;
					}
				}
				this.ReadChunk(idLastChunk, num, flag3);
			}
			bool flag9 = !flag;
			if (flag9)
			{
				throw new PngjInputException("end chunk not found - offset=" + this.offset.ToString());
			}
		}

		// Token: 0x0600021A RID: 538 RVA: 0x0000D6E0 File Offset: 0x0000B8E0
		private PngChunk ReadChunk(byte[] chunkid, int clen, bool skipforced)
		{
			bool flag3 = clen < 0;
			if (flag3)
			{
				throw new PngjInputException("invalid chunk lenght: " + clen.ToString());
			}
			bool flag4 = this.skipChunkIdsSet == null && this.CurrentChunkGroup > 0;
			if (flag4)
			{
				this.skipChunkIdsSet = new Dictionary<string, int>();
				bool flag5 = this.SkipChunkIds != null;
				if (flag5)
				{
					string[] skipChunkIds = this.SkipChunkIds;
					foreach (string key in skipChunkIds)
					{
						this.skipChunkIdsSet.Add(key, 1);
					}
				}
			}
			string text = ChunkHelper.ToString(chunkid);
			bool flag = ChunkHelper.IsCritical(text);
			bool flag2 = skipforced;
			bool flag6 = this.MaxTotalBytesRead > 0L && (long)clen + this.offset > this.MaxTotalBytesRead;
			if (flag6)
			{
				throw new PngjInputException(string.Concat(new string[]
				{
					"Maximum total bytes to read exceeeded: ",
					this.MaxTotalBytesRead.ToString(),
					" offset:",
					this.offset.ToString(),
					" clen=",
					clen.ToString()
				}));
			}
			bool flag7 = this.CurrentChunkGroup > 0 && !ChunkHelper.IsCritical(text);
			if (flag7)
			{
				flag2 = (flag2 || (this.SkipChunkMaxSize > 0 && clen >= this.SkipChunkMaxSize) || this.skipChunkIdsSet.ContainsKey(text) || (this.MaxBytesMetadata > 0L && (long)clen > this.MaxBytesMetadata - (long)this.bytesChunksLoaded) || !ChunkHelper.ShouldLoad(text, this.ChunkLoadBehaviour));
			}
			bool flag8 = flag2;
			PngChunk pngChunk;
			if (flag8)
			{
				PngHelperInternal.SkipBytes(this.inputStream, clen);
				PngHelperInternal.ReadInt4(this.inputStream);
				pngChunk = new PngChunkSkipped(text, this.ImgInfo, clen);
			}
			else
			{
				ChunkRaw chunkRaw = new ChunkRaw(clen, chunkid, true);
				chunkRaw.ReadChunkData(this.inputStream, this.crcEnabled || flag);
				pngChunk = PngChunk.Factory(chunkRaw, this.ImgInfo);
				bool flag9 = !pngChunk.Crit;
				if (flag9)
				{
					this.bytesChunksLoaded += chunkRaw.Length;
				}
			}
			pngChunk.Offset = this.offset - 8L;
			this.chunksList.AppendReadChunk(pngChunk, this.CurrentChunkGroup);
			this.offset += (long)clen + 4L;
			return pngChunk;
		}

		// Token: 0x0600021B RID: 539 RVA: 0x0000D93C File Offset: 0x0000BB3C
		internal void logWarn(string warn)
		{
		}

		// Token: 0x0600021C RID: 540 RVA: 0x0000D940 File Offset: 0x0000BB40
		public ChunksList GetChunksList()
		{
			bool flag = this.FirstChunksNotYetRead();
			if (flag)
			{
				this.ReadFirstChunks();
			}
			return this.chunksList;
		}

		// Token: 0x0600021D RID: 541 RVA: 0x0000D96C File Offset: 0x0000BB6C
		public PngMetadata GetMetadata()
		{
			bool flag = this.FirstChunksNotYetRead();
			if (flag)
			{
				this.ReadFirstChunks();
			}
			return this.metadata;
		}

		// Token: 0x0600021E RID: 542 RVA: 0x0000D998 File Offset: 0x0000BB98
		public ImageLine ReadRow(int nrow)
		{
			bool flag = this.imgLine != null && this.imgLine.SampleType == ImageLine.ESampleType.BYTE;
			ImageLine result;
			if (flag)
			{
				result = this.ReadRowByte(nrow);
			}
			else
			{
				result = this.ReadRowInt(nrow);
			}
			return result;
		}

		// Token: 0x0600021F RID: 543 RVA: 0x0000D9DC File Offset: 0x0000BBDC
		public ImageLine ReadRowInt(int nrow)
		{
			bool flag = this.imgLine == null;
			if (flag)
			{
				this.imgLine = new ImageLine(this.ImgInfo, ImageLine.ESampleType.INT, this.unpackedMode);
			}
			bool flag2 = this.imgLine.Rown == nrow;
			ImageLine result;
			if (flag2)
			{
				result = this.imgLine;
			}
			else
			{
				this.ReadRowInt(this.imgLine.Scanline, nrow);
				this.imgLine.FilterUsed = (FilterType)this.rowbfilter[0];
				this.imgLine.Rown = nrow;
				result = this.imgLine;
			}
			return result;
		}

		// Token: 0x06000220 RID: 544 RVA: 0x0000DA6C File Offset: 0x0000BC6C
		public ImageLine ReadRowByte(int nrow)
		{
			bool flag = this.imgLine == null;
			if (flag)
			{
				this.imgLine = new ImageLine(this.ImgInfo, ImageLine.ESampleType.BYTE, this.unpackedMode);
			}
			bool flag2 = this.imgLine.Rown == nrow;
			ImageLine result;
			if (flag2)
			{
				result = this.imgLine;
			}
			else
			{
				this.ReadRowByte(this.imgLine.ScanlineB, nrow);
				this.imgLine.FilterUsed = (FilterType)this.rowbfilter[0];
				this.imgLine.Rown = nrow;
				result = this.imgLine;
			}
			return result;
		}

		// Token: 0x06000221 RID: 545 RVA: 0x0000DAFC File Offset: 0x0000BCFC
		public int[] ReadRow(int[] buffer, int nrow)
		{
			return this.ReadRowInt(buffer, nrow);
		}

		// Token: 0x06000222 RID: 546 RVA: 0x0000DB18 File Offset: 0x0000BD18
		public int[] ReadRowInt(int[] buffer, int nrow)
		{
			bool flag = buffer == null;
			if (flag)
			{
				buffer = new int[this.unpackedMode ? this.ImgInfo.SamplesPerRow : this.ImgInfo.SamplesPerRowPacked];
			}
			bool flag2 = !this.interlaced;
			if (flag2)
			{
				bool flag3 = nrow <= this.rowNum;
				if (flag3)
				{
					throw new PngjInputException("rows must be read in increasing order: " + nrow.ToString());
				}
				int bytesRead = 0;
				while (this.rowNum < nrow)
				{
					bytesRead = this.ReadRowRaw(this.rowNum + 1);
				}
				this.decodeLastReadRowToInt(buffer, bytesRead);
			}
			else
			{
				bool flag4 = this.deinterlacer.getImageInt() == null;
				if (flag4)
				{
					this.deinterlacer.setImageInt(this.ReadRowsInt().Scanlines);
				}
				Array.Copy(this.deinterlacer.getImageInt()[nrow], 0, buffer, 0, this.unpackedMode ? this.ImgInfo.SamplesPerRow : this.ImgInfo.SamplesPerRowPacked);
			}
			return buffer;
		}

		// Token: 0x06000223 RID: 547 RVA: 0x0000DC2C File Offset: 0x0000BE2C
		public byte[] ReadRowByte(byte[] buffer, int nrow)
		{
			bool flag = buffer == null;
			if (flag)
			{
				buffer = new byte[this.unpackedMode ? this.ImgInfo.SamplesPerRow : this.ImgInfo.SamplesPerRowPacked];
			}
			bool flag2 = !this.interlaced;
			if (flag2)
			{
				bool flag3 = nrow <= this.rowNum;
				if (flag3)
				{
					throw new PngjInputException("rows must be read in increasing order: " + nrow.ToString());
				}
				int bytesRead = 0;
				while (this.rowNum < nrow)
				{
					bytesRead = this.ReadRowRaw(this.rowNum + 1);
				}
				this.decodeLastReadRowToByte(buffer, bytesRead);
			}
			else
			{
				bool flag4 = this.deinterlacer.getImageByte() == null;
				if (flag4)
				{
					this.deinterlacer.setImageByte(this.ReadRowsByte().ScanlinesB);
				}
				Array.Copy(this.deinterlacer.getImageByte()[nrow], 0, buffer, 0, this.unpackedMode ? this.ImgInfo.SamplesPerRow : this.ImgInfo.SamplesPerRowPacked);
			}
			return buffer;
		}

		// Token: 0x06000224 RID: 548 RVA: 0x0000DD40 File Offset: 0x0000BF40
		[Obsolete("GetRow is deprecated,  use ReadRow/ReadRowInt/ReadRowByte instead.")]
		public ImageLine GetRow(int nrow)
		{
			return this.ReadRow(nrow);
		}

		// Token: 0x06000225 RID: 549 RVA: 0x0000DD5C File Offset: 0x0000BF5C
		private void decodeLastReadRowToInt(int[] buffer, int bytesRead)
		{
			bool flag = this.ImgInfo.BitDepth <= 8;
			if (flag)
			{
				int i = 0;
				int num = 1;
				while (i < bytesRead)
				{
					buffer[i] = (int)this.rowb[num++];
					i++;
				}
			}
			else
			{
				int num2 = 0;
				int num3 = 1;
				while (num3 < bytesRead)
				{
					buffer[num2] = ((int)this.rowb[num3++] << 8) + (int)this.rowb[num3++];
					num2++;
				}
			}
			bool flag2 = this.ImgInfo.Packed && this.unpackedMode;
			if (flag2)
			{
				ImageLine.unpackInplaceInt(this.ImgInfo, buffer, buffer, false);
			}
		}

		// Token: 0x06000226 RID: 550 RVA: 0x0000DE14 File Offset: 0x0000C014
		private void decodeLastReadRowToByte(byte[] buffer, int bytesRead)
		{
			bool flag = this.ImgInfo.BitDepth <= 8;
			if (flag)
			{
				Array.Copy(this.rowb, 1, buffer, 0, bytesRead);
			}
			else
			{
				int num = 0;
				for (int i = 1; i < bytesRead; i += 2)
				{
					buffer[num] = this.rowb[i];
					num++;
				}
			}
			bool flag2 = this.ImgInfo.Packed && this.unpackedMode;
			if (flag2)
			{
				ImageLine.unpackInplaceByte(this.ImgInfo, buffer, buffer, false);
			}
		}

		// Token: 0x06000227 RID: 551 RVA: 0x0000DEA0 File Offset: 0x0000C0A0
		public ImageLines ReadRowsInt(int rowOffset, int nRows, int rowStep)
		{
			bool flag = nRows < 0;
			if (flag)
			{
				nRows = (this.ImgInfo.Rows - rowOffset) / rowStep;
			}
			bool flag2 = rowStep < 1 || rowOffset < 0 || nRows * rowStep + rowOffset > this.ImgInfo.Rows;
			if (flag2)
			{
				throw new PngjInputException("bad args");
			}
			ImageLines imageLines = new ImageLines(this.ImgInfo, ImageLine.ESampleType.INT, this.unpackedMode, rowOffset, nRows, rowStep);
			bool flag3 = !this.interlaced;
			if (flag3)
			{
				for (int i = 0; i < this.ImgInfo.Rows; i++)
				{
					int bytesRead = this.ReadRowRaw(i);
					int num = imageLines.ImageRowToMatrixRowStrict(i);
					bool flag4 = num >= 0;
					if (flag4)
					{
						this.decodeLastReadRowToInt(imageLines.Scanlines[num], bytesRead);
					}
				}
			}
			else
			{
				int[] array = new int[this.unpackedMode ? this.ImgInfo.SamplesPerRow : this.ImgInfo.SamplesPerRowPacked];
				for (int j = 1; j <= 7; j++)
				{
					this.deinterlacer.setPass(j);
					for (int k = 0; k < this.deinterlacer.getRows(); k++)
					{
						int bytesRead2 = this.ReadRowRaw(k);
						int currRowReal = this.deinterlacer.getCurrRowReal();
						int num2 = imageLines.ImageRowToMatrixRowStrict(currRowReal);
						bool flag5 = num2 >= 0;
						if (flag5)
						{
							this.decodeLastReadRowToInt(array, bytesRead2);
							this.deinterlacer.deinterlaceInt(array, imageLines.Scanlines[num2], !this.unpackedMode);
						}
					}
				}
			}
			this.End();
			return imageLines;
		}

		// Token: 0x06000228 RID: 552 RVA: 0x0000E05C File Offset: 0x0000C25C
		public ImageLines ReadRowsInt()
		{
			return this.ReadRowsInt(0, this.ImgInfo.Rows, 1);
		}

		// Token: 0x06000229 RID: 553 RVA: 0x0000E084 File Offset: 0x0000C284
		public ImageLines ReadRowsByte(int rowOffset, int nRows, int rowStep)
		{
			bool flag = nRows < 0;
			if (flag)
			{
				nRows = (this.ImgInfo.Rows - rowOffset) / rowStep;
			}
			bool flag2 = rowStep < 1 || rowOffset < 0 || nRows * rowStep + rowOffset > this.ImgInfo.Rows;
			if (flag2)
			{
				throw new PngjInputException("bad args");
			}
			ImageLines imageLines = new ImageLines(this.ImgInfo, ImageLine.ESampleType.BYTE, this.unpackedMode, rowOffset, nRows, rowStep);
			bool flag3 = !this.interlaced;
			if (flag3)
			{
				for (int i = 0; i < this.ImgInfo.Rows; i++)
				{
					int bytesRead = this.ReadRowRaw(i);
					int num = imageLines.ImageRowToMatrixRowStrict(i);
					bool flag4 = num >= 0;
					if (flag4)
					{
						this.decodeLastReadRowToByte(imageLines.ScanlinesB[num], bytesRead);
					}
				}
			}
			else
			{
				byte[] array = new byte[this.unpackedMode ? this.ImgInfo.SamplesPerRow : this.ImgInfo.SamplesPerRowPacked];
				for (int j = 1; j <= 7; j++)
				{
					this.deinterlacer.setPass(j);
					for (int k = 0; k < this.deinterlacer.getRows(); k++)
					{
						int bytesRead2 = this.ReadRowRaw(k);
						int currRowReal = this.deinterlacer.getCurrRowReal();
						int num2 = imageLines.ImageRowToMatrixRowStrict(currRowReal);
						bool flag5 = num2 >= 0;
						if (flag5)
						{
							this.decodeLastReadRowToByte(array, bytesRead2);
							this.deinterlacer.deinterlaceByte(array, imageLines.ScanlinesB[num2], !this.unpackedMode);
						}
					}
				}
			}
			this.End();
			return imageLines;
		}

		// Token: 0x0600022A RID: 554 RVA: 0x0000E240 File Offset: 0x0000C440
		public ImageLines ReadRowsByte()
		{
			return this.ReadRowsByte(0, this.ImgInfo.Rows, 1);
		}

		// Token: 0x0600022B RID: 555 RVA: 0x0000E268 File Offset: 0x0000C468
		private int ReadRowRaw(int nrow)
		{
			bool flag = nrow == 0 && this.FirstChunksNotYetRead();
			if (flag)
			{
				this.ReadFirstChunks();
			}
			bool flag2 = nrow == 0 && this.interlaced;
			if (flag2)
			{
				Array.Clear(this.rowb, 0, this.rowb.Length);
			}
			int num = this.ImgInfo.BytesPerRow;
			bool flag3 = this.interlaced;
			if (flag3)
			{
				bool flag4 = nrow < 0 || nrow > this.deinterlacer.getRows() || (nrow != 0 && nrow != this.deinterlacer.getCurrRowSubimg() + 1);
				if (flag4)
				{
					throw new PngjInputException("invalid row in interlaced mode: " + nrow.ToString());
				}
				this.deinterlacer.setRow(nrow);
				num = (this.ImgInfo.BitspPixel * this.deinterlacer.getPixelsToRead() + 7) / 8;
				bool flag5 = num < 1;
				if (flag5)
				{
					throw new PngjExceptionInternal("wtf??");
				}
			}
			else
			{
				bool flag6 = nrow < 0 || nrow >= this.ImgInfo.Rows || nrow != this.rowNum + 1;
				if (flag6)
				{
					throw new PngjInputException("invalid row: " + nrow.ToString());
				}
			}
			this.rowNum = nrow;
			byte[] array = this.rowb;
			this.rowb = this.rowbprev;
			this.rowbprev = array;
			PngHelperInternal.ReadBytes(this.idatIstream, this.rowbfilter, 0, num + 1);
			this.offset = this.iIdatCstream.GetOffset();
			bool flag7 = this.offset < 0L;
			if (flag7)
			{
				throw new PngjExceptionInternal("bad offset ??" + this.offset.ToString());
			}
			bool flag8 = this.MaxTotalBytesRead > 0L && this.offset >= this.MaxTotalBytesRead;
			if (flag8)
			{
				throw new PngjInputException("Reading IDAT: Maximum total bytes to read exceeeded: " + this.MaxTotalBytesRead.ToString() + " offset:" + this.offset.ToString());
			}
			this.rowb[0] = 0;
			this.UnfilterRow(num);
			this.rowb[0] = this.rowbfilter[0];
			bool flag9 = (this.rowNum == this.ImgInfo.Rows - 1 && !this.interlaced) || (this.interlaced && this.deinterlacer.isAtLastRow());
			if (flag9)
			{
				this.ReadLastAndClose();
			}
			return num;
		}

		// Token: 0x0600022C RID: 556 RVA: 0x0000E4D8 File Offset: 0x0000C6D8
		public void ReadSkippingAllRows()
		{
			bool flag = this.FirstChunksNotYetRead();
			if (flag)
			{
				this.ReadFirstChunks();
			}
			this.iIdatCstream.DisableCrcCheck();
			try
			{
				int num;
				do
				{
					num = this.iIdatCstream.Read(this.rowbfilter, 0, this.rowbfilter.Length);
				}
				while (num >= 0);
			}
			catch (IOException cause)
			{
				throw new PngjInputException("error in raw read of IDAT", cause);
			}
			this.offset = this.iIdatCstream.GetOffset();
			bool flag2 = this.offset < 0L;
			if (flag2)
			{
				throw new PngjExceptionInternal("bad offset ??" + this.offset.ToString());
			}
			bool flag3 = this.MaxTotalBytesRead > 0L && this.offset >= this.MaxTotalBytesRead;
			if (flag3)
			{
				throw new PngjInputException("Reading IDAT: Maximum total bytes to read exceeeded: " + this.MaxTotalBytesRead.ToString() + " offset:" + this.offset.ToString());
			}
			this.ReadLastAndClose();
		}

		// Token: 0x0600022D RID: 557 RVA: 0x0000E5E8 File Offset: 0x0000C7E8
		public override string ToString()
		{
			return "filename=" + this.filename + " " + this.ImgInfo.ToString();
		}

		// Token: 0x0600022E RID: 558 RVA: 0x0000E61C File Offset: 0x0000C81C
		public void End()
		{
			bool flag = this.CurrentChunkGroup < 6;
			if (flag)
			{
				this.Close();
			}
		}

		// Token: 0x0600022F RID: 559 RVA: 0x0000E640 File Offset: 0x0000C840
		public bool IsInterlaced()
		{
			return this.interlaced;
		}

		// Token: 0x06000230 RID: 560 RVA: 0x0000E658 File Offset: 0x0000C858
		public void SetUnpackedMode(bool unPackedMode)
		{
			this.unpackedMode = unPackedMode;
		}

		// Token: 0x06000231 RID: 561 RVA: 0x0000E664 File Offset: 0x0000C864
		public bool IsUnpackedMode()
		{
			return this.unpackedMode;
		}

		// Token: 0x06000232 RID: 562 RVA: 0x0000E67C File Offset: 0x0000C87C
		public void SetCrcCheckDisabled()
		{
			this.crcEnabled = false;
		}

		// Token: 0x06000233 RID: 563 RVA: 0x0000E688 File Offset: 0x0000C888
		internal long GetCrctestVal()
		{
			return (long)((ulong)this.crctest.GetValue());
		}

		// Token: 0x06000234 RID: 564 RVA: 0x0000E6A6 File Offset: 0x0000C8A6
		internal void InitCrctest()
		{
			this.crctest = new Adler32();
		}

		// Token: 0x04000110 RID: 272
		protected readonly string filename;

		// Token: 0x04000111 RID: 273
		private Dictionary<string, int> skipChunkIdsSet;

		// Token: 0x04000112 RID: 274
		private readonly PngMetadata metadata;

		// Token: 0x04000113 RID: 275
		private readonly ChunksList chunksList;

		// Token: 0x04000114 RID: 276
		protected ImageLine imgLine;

		// Token: 0x04000115 RID: 277
		protected byte[] rowb;

		// Token: 0x04000116 RID: 278
		protected byte[] rowbprev;

		// Token: 0x04000117 RID: 279
		protected byte[] rowbfilter;

		// Token: 0x04000118 RID: 280
		public readonly bool interlaced;

		// Token: 0x04000119 RID: 281
		private readonly PngDeinterlacer deinterlacer;

		// Token: 0x0400011A RID: 282
		private bool crcEnabled = true;

		// Token: 0x0400011B RID: 283
		private bool unpackedMode;

		// Token: 0x0400011C RID: 284
		protected int rowNum = -1;

		// Token: 0x0400011D RID: 285
		private long offset;

		// Token: 0x0400011E RID: 286
		private int bytesChunksLoaded;

		// Token: 0x0400011F RID: 287
		private readonly Stream inputStream;

		// Token: 0x04000120 RID: 288
		internal AZlibInputStream idatIstream;

		// Token: 0x04000121 RID: 289
		internal PngIDatChunkInputStream iIdatCstream;

		// Token: 0x04000122 RID: 290
		protected Adler32 crctest;
	}
}
