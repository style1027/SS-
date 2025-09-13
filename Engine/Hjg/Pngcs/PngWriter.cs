using System;
using System.Collections.Generic;
using System.IO;
using Hjg.Pngcs.Chunks;
using Hjg.Pngcs.Zlib;

namespace Hjg.Pngcs
{
	// Token: 0x0200002F RID: 47
	internal class PngWriter
	{
		// Token: 0x1700007A RID: 122
		// (get) Token: 0x06000235 RID: 565 RVA: 0x0000E6B4 File Offset: 0x0000C8B4
		// (set) Token: 0x06000236 RID: 566 RVA: 0x0000E6BC File Offset: 0x0000C8BC
		public EDeflateCompressStrategy CompressionStrategy { get; set; }

		// Token: 0x1700007B RID: 123
		// (get) Token: 0x06000237 RID: 567 RVA: 0x0000E6C5 File Offset: 0x0000C8C5
		// (set) Token: 0x06000238 RID: 568 RVA: 0x0000E6CD File Offset: 0x0000C8CD
		public int CompLevel { get; set; }

		// Token: 0x1700007C RID: 124
		// (get) Token: 0x06000239 RID: 569 RVA: 0x0000E6D6 File Offset: 0x0000C8D6
		// (set) Token: 0x0600023A RID: 570 RVA: 0x0000E6DE File Offset: 0x0000C8DE
		public bool ShouldCloseStream { get; set; }

		// Token: 0x1700007D RID: 125
		// (get) Token: 0x0600023B RID: 571 RVA: 0x0000E6E7 File Offset: 0x0000C8E7
		// (set) Token: 0x0600023C RID: 572 RVA: 0x0000E6EF File Offset: 0x0000C8EF
		public int IdatMaxSize { get; set; }

		// Token: 0x1700007E RID: 126
		// (get) Token: 0x0600023D RID: 573 RVA: 0x0000E6F8 File Offset: 0x0000C8F8
		// (set) Token: 0x0600023E RID: 574 RVA: 0x0000E700 File Offset: 0x0000C900
		public int CurrentChunkGroup { get; private set; }

		// Token: 0x0600023F RID: 575 RVA: 0x0000E709 File Offset: 0x0000C909
		public PngWriter(Stream outputStream, ImageInfo imgInfo) : this(outputStream, imgInfo, "[NO FILENAME AVAILABLE]")
		{
		}

		// Token: 0x06000240 RID: 576 RVA: 0x0000E71C File Offset: 0x0000C91C
		public PngWriter(Stream outputStream, ImageInfo imgInfo, string filename)
		{
			this.filename = ((filename == null) ? "" : filename);
			this.outputStream = outputStream;
			this.ImgInfo = imgInfo;
			this.CompLevel = 6;
			this.ShouldCloseStream = true;
			this.IdatMaxSize = 0;
			this.CompressionStrategy = EDeflateCompressStrategy.Filtered;
			this.rowb = new byte[imgInfo.BytesPerRow + 1];
			this.rowbprev = new byte[this.rowb.Length];
			this.rowbfilter = new byte[this.rowb.Length];
			this.chunksList = new ChunksListForWrite(this.ImgInfo);
			this.metadata = new PngMetadata(this.chunksList);
			this.filterStrat = new FilterWriteStrategy(this.ImgInfo, FilterType.FILTER_DEFAULT);
			this.unpackedMode = false;
			this.needsPack = (this.unpackedMode && imgInfo.Packed);
		}

		// Token: 0x06000241 RID: 577 RVA: 0x0000E814 File Offset: 0x0000CA14
		private void init()
		{
			this.datStream = new PngIDatChunkOutputStream(this.outputStream, this.IdatMaxSize);
			this.datStreamDeflated = ZlibStreamFactory.createZlibOutputStream(this.datStream, this.CompLevel, this.CompressionStrategy, true);
			this.WriteSignatureAndIHDR();
			this.WriteFirstChunks();
		}

		// Token: 0x06000242 RID: 578 RVA: 0x0000E868 File Offset: 0x0000CA68
		private void reportResultsForFilter(int rown, FilterType type, bool tentative)
		{
			for (int i = 0; i < this.histox.Length; i++)
			{
				this.histox[i] = 0;
			}
			int num = 0;
			for (int j = 1; j <= this.ImgInfo.BytesPerRow; j++)
			{
				int num2 = (int)this.rowbfilter[j];
				num = ((num2 >= 0) ? (num + num2) : (num - num2));
				this.histox[num2 & 255]++;
			}
			this.filterStrat.fillResultsForFilter(rown, type, (double)num, this.histox, tentative);
		}

		// Token: 0x06000243 RID: 579 RVA: 0x0000E904 File Offset: 0x0000CB04
		private void WriteEndChunk()
		{
			new PngChunkIEND(this.ImgInfo).CreateRawChunk().WriteChunk(this.outputStream);
		}

		// Token: 0x06000244 RID: 580 RVA: 0x0000E924 File Offset: 0x0000CB24
		private void WriteFirstChunks()
		{
			this.CurrentChunkGroup = 1;
			this.chunksList.writeChunks(this.outputStream, this.CurrentChunkGroup);
			this.CurrentChunkGroup = 2;
			int num = this.chunksList.writeChunks(this.outputStream, this.CurrentChunkGroup);
			bool flag = num > 0 && this.ImgInfo.Greyscale;
			if (flag)
			{
				throw new PngjOutputException("cannot write palette for this format");
			}
			bool flag2 = num == 0 && this.ImgInfo.Indexed;
			if (flag2)
			{
				throw new PngjOutputException("missing palette");
			}
			this.CurrentChunkGroup = 3;
			this.chunksList.writeChunks(this.outputStream, this.CurrentChunkGroup);
			this.CurrentChunkGroup = 4;
		}

		// Token: 0x06000245 RID: 581 RVA: 0x0000E9E0 File Offset: 0x0000CBE0
		private void WriteLastChunks()
		{
			this.CurrentChunkGroup = 5;
			this.chunksList.writeChunks(this.outputStream, this.CurrentChunkGroup);
			List<PngChunk> queuedChunks = this.chunksList.GetQueuedChunks();
			bool flag = queuedChunks.Count > 0;
			if (flag)
			{
				throw new PngjOutputException(queuedChunks.Count.ToString() + " chunks were not written! Eg: " + queuedChunks[0].ToString());
			}
			this.CurrentChunkGroup = 6;
		}

		// Token: 0x06000246 RID: 582 RVA: 0x0000EA5C File Offset: 0x0000CC5C
		private void WriteSignatureAndIHDR()
		{
			this.CurrentChunkGroup = 0;
			PngHelperInternal.WriteBytes(this.outputStream, PngHelperInternal.PNG_ID_SIGNATURE);
			PngChunkIHDR obj = new PngChunkIHDR(this.ImgInfo)
			{
				Cols = this.ImgInfo.Cols,
				Rows = this.ImgInfo.Rows,
				Bitspc = this.ImgInfo.BitDepth
			};
			int num = 0;
			bool alpha = this.ImgInfo.Alpha;
			if (alpha)
			{
				num += 4;
			}
			bool indexed = this.ImgInfo.Indexed;
			if (indexed)
			{
				num++;
			}
			bool flag = !this.ImgInfo.Greyscale;
			if (flag)
			{
				num += 2;
			}
			obj.Colormodel = num;
			obj.Compmeth = 0;
			obj.Filmeth = 0;
			obj.Interlaced = 0;
			obj.CreateRawChunk().WriteChunk(this.outputStream);
		}

		// Token: 0x06000247 RID: 583 RVA: 0x0000EB40 File Offset: 0x0000CD40
		protected void encodeRowFromByte(byte[] row)
		{
			bool flag = row.Length == this.ImgInfo.SamplesPerRowPacked && !this.needsPack;
			if (flag)
			{
				int num = 1;
				bool flag2 = this.ImgInfo.BitDepth <= 8;
				if (flag2)
				{
					foreach (byte b in row)
					{
						this.rowb[num++] = b;
					}
				}
				else
				{
					foreach (byte b2 in row)
					{
						this.rowb[num] = b2;
						num += 2;
					}
				}
			}
			else
			{
				bool flag3 = row.Length >= this.ImgInfo.SamplesPerRow && this.needsPack;
				if (flag3)
				{
					ImageLine.packInplaceByte(this.ImgInfo, row, row, false);
				}
				bool flag4 = this.ImgInfo.BitDepth <= 8;
				if (flag4)
				{
					int i = 0;
					int num2 = 1;
					while (i < this.ImgInfo.SamplesPerRowPacked)
					{
						this.rowb[num2++] = row[i];
						i++;
					}
				}
				else
				{
					int j = 0;
					int num3 = 1;
					while (j < this.ImgInfo.SamplesPerRowPacked)
					{
						this.rowb[num3++] = row[j];
						this.rowb[num3++] = 0;
						j++;
					}
				}
			}
		}

		// Token: 0x06000248 RID: 584 RVA: 0x0000ECB8 File Offset: 0x0000CEB8
		protected void encodeRowFromInt(int[] row)
		{
			bool flag = row.Length == this.ImgInfo.SamplesPerRowPacked && !this.needsPack;
			if (flag)
			{
				int num = 1;
				bool flag2 = this.ImgInfo.BitDepth <= 8;
				if (flag2)
				{
					foreach (int num2 in row)
					{
						this.rowb[num++] = (byte)num2;
					}
				}
				else
				{
					foreach (int num3 in row)
					{
						this.rowb[num++] = (byte)(num3 >> 8);
						this.rowb[num++] = (byte)num3;
					}
				}
			}
			else
			{
				bool flag3 = row.Length >= this.ImgInfo.SamplesPerRow && this.needsPack;
				if (flag3)
				{
					ImageLine.packInplaceInt(this.ImgInfo, row, row, false);
				}
				bool flag4 = this.ImgInfo.BitDepth <= 8;
				if (flag4)
				{
					int i = 0;
					int num4 = 1;
					while (i < this.ImgInfo.SamplesPerRowPacked)
					{
						this.rowb[num4++] = (byte)row[i];
						i++;
					}
				}
				else
				{
					int j = 0;
					int num5 = 1;
					while (j < this.ImgInfo.SamplesPerRowPacked)
					{
						this.rowb[num5++] = (byte)(row[j] >> 8);
						this.rowb[num5++] = (byte)row[j];
						j++;
					}
				}
			}
		}

		// Token: 0x06000249 RID: 585 RVA: 0x0000EE4C File Offset: 0x0000D04C
		private void FilterRow(int rown)
		{
			bool flag = this.filterStrat.shouldTestAll(rown);
			if (flag)
			{
				this.FilterRowNone();
				this.reportResultsForFilter(rown, FilterType.FILTER_NONE, true);
				this.FilterRowSub();
				this.reportResultsForFilter(rown, FilterType.FILTER_SUB, true);
				this.FilterRowUp();
				this.reportResultsForFilter(rown, FilterType.FILTER_UP, true);
				this.FilterRowAverage();
				this.reportResultsForFilter(rown, FilterType.FILTER_AVERAGE, true);
				this.FilterRowPaeth();
				this.reportResultsForFilter(rown, FilterType.FILTER_PAETH, true);
			}
			FilterType filterType = this.filterStrat.gimmeFilterType(rown, true);
			this.rowbfilter[0] = (byte)filterType;
			switch (filterType)
			{
			case FilterType.FILTER_NONE:
				this.FilterRowNone();
				break;
			case FilterType.FILTER_SUB:
				this.FilterRowSub();
				break;
			case FilterType.FILTER_UP:
				this.FilterRowUp();
				break;
			case FilterType.FILTER_AVERAGE:
				this.FilterRowAverage();
				break;
			case FilterType.FILTER_PAETH:
				this.FilterRowPaeth();
				break;
			default:
				throw new PngjOutputException("Filter type " + filterType.ToString() + " not implemented");
			}
			this.reportResultsForFilter(rown, filterType, false);
		}

		// Token: 0x0600024A RID: 586 RVA: 0x0000EF54 File Offset: 0x0000D154
		private void prepareEncodeRow(int rown)
		{
			bool flag = this.datStream == null;
			if (flag)
			{
				this.init();
			}
			this.rowNum++;
			bool flag2 = rown >= 0 && this.rowNum != rown;
			if (flag2)
			{
				throw new PngjOutputException("rows must be written in order: expected:" + this.rowNum.ToString() + " passed:" + rown.ToString());
			}
			byte[] array = this.rowb;
			this.rowb = this.rowbprev;
			this.rowbprev = array;
		}

		// Token: 0x0600024B RID: 587 RVA: 0x0000EFDF File Offset: 0x0000D1DF
		private void filterAndSend(int rown)
		{
			this.FilterRow(rown);
			this.datStreamDeflated.Write(this.rowbfilter, 0, this.ImgInfo.BytesPerRow + 1);
		}

		// Token: 0x0600024C RID: 588 RVA: 0x0000F00C File Offset: 0x0000D20C
		private void FilterRowAverage()
		{
			int bytesPerRow = this.ImgInfo.BytesPerRow;
			int num = 1 - this.ImgInfo.BytesPixel;
			int num2 = 1;
			while (num2 <= bytesPerRow)
			{
				this.rowbfilter[num2] = this.rowb[num2] - (this.rowbprev[num2] + ((num > 0) ? this.rowb[num] : 0)) / 2;
				num2++;
				num++;
			}
		}

		// Token: 0x0600024D RID: 589 RVA: 0x0000F07C File Offset: 0x0000D27C
		private void FilterRowNone()
		{
			for (int i = 1; i <= this.ImgInfo.BytesPerRow; i++)
			{
				this.rowbfilter[i] = this.rowb[i];
			}
		}

		// Token: 0x0600024E RID: 590 RVA: 0x0000F0BC File Offset: 0x0000D2BC
		private void FilterRowPaeth()
		{
			int bytesPerRow = this.ImgInfo.BytesPerRow;
			int num = 1 - this.ImgInfo.BytesPixel;
			int num2 = 1;
			while (num2 <= bytesPerRow)
			{
				this.rowbfilter[num2] = (byte)((int)this.rowb[num2] - PngHelperInternal.FilterPaethPredictor((int)((num > 0) ? this.rowb[num] : 0), (int)this.rowbprev[num2], (int)((num > 0) ? this.rowbprev[num] : 0)));
				num2++;
				num++;
			}
		}

		// Token: 0x0600024F RID: 591 RVA: 0x0000F13C File Offset: 0x0000D33C
		private void FilterRowSub()
		{
			int i;
			for (i = 1; i <= this.ImgInfo.BytesPixel; i++)
			{
				this.rowbfilter[i] = this.rowb[i];
			}
			int num = 1;
			i = this.ImgInfo.BytesPixel + 1;
			while (i <= this.ImgInfo.BytesPerRow)
			{
				this.rowbfilter[i] = this.rowb[i] - this.rowb[num];
				i++;
				num++;
			}
		}

		// Token: 0x06000250 RID: 592 RVA: 0x0000F1C4 File Offset: 0x0000D3C4
		private void FilterRowUp()
		{
			for (int i = 1; i <= this.ImgInfo.BytesPerRow; i++)
			{
				this.rowbfilter[i] = this.rowb[i] - this.rowbprev[i];
			}
		}

		// Token: 0x06000251 RID: 593 RVA: 0x0000F20C File Offset: 0x0000D40C
		private long SumRowbfilter()
		{
			long num = 0L;
			for (int i = 1; i <= this.ImgInfo.BytesPerRow; i++)
			{
				num = ((this.rowbfilter[i] >= 0) ? (num + (long)((ulong)this.rowbfilter[i])) : (num - (long)((ulong)this.rowbfilter[i])));
			}
			return num;
		}

		// Token: 0x06000252 RID: 594 RVA: 0x0000F268 File Offset: 0x0000D468
		private void CopyChunks(PngReader reader, int copy_mask, bool onlyAfterIdat)
		{
			bool flag = this.CurrentChunkGroup >= 4;
			bool flag4 = onlyAfterIdat && reader.CurrentChunkGroup < 6;
			if (flag4)
			{
				throw new PngjException("tried to copy last chunks but reader has not ended");
			}
			foreach (PngChunk chunk in reader.GetChunksList().GetChunks())
			{
				bool flag5 = chunk.ChunkGroup >= 4 || !flag;
				if (flag5)
				{
					bool flag2 = false;
					bool crit = chunk.Crit;
					if (crit)
					{
						bool flag6 = chunk.Id.Equals("PLTE");
						if (flag6)
						{
							bool flag7 = this.ImgInfo.Indexed && ChunkHelper.maskMatch(copy_mask, ChunkCopyBehaviour.COPY_PALETTE);
							if (flag7)
							{
								flag2 = true;
							}
							bool flag8 = !this.ImgInfo.Greyscale && ChunkHelper.maskMatch(copy_mask, ChunkCopyBehaviour.COPY_ALL);
							if (flag8)
							{
								flag2 = true;
							}
						}
					}
					else
					{
						bool flag3 = chunk is PngChunkTextVar;
						bool safe = chunk.Safe;
						bool flag9 = ChunkHelper.maskMatch(copy_mask, ChunkCopyBehaviour.COPY_ALL);
						if (flag9)
						{
							flag2 = true;
						}
						bool flag10 = safe && ChunkHelper.maskMatch(copy_mask, ChunkCopyBehaviour.COPY_ALL_SAFE);
						if (flag10)
						{
							flag2 = true;
						}
						bool flag11 = chunk.Id.Equals("tRNS") && ChunkHelper.maskMatch(copy_mask, ChunkCopyBehaviour.COPY_TRANSPARENCY);
						if (flag11)
						{
							flag2 = true;
						}
						bool flag12 = chunk.Id.Equals("pHYs") && ChunkHelper.maskMatch(copy_mask, ChunkCopyBehaviour.COPY_PHYS);
						if (flag12)
						{
							flag2 = true;
						}
						bool flag13 = flag3 && ChunkHelper.maskMatch(copy_mask, ChunkCopyBehaviour.COPY_TEXTUAL);
						if (flag13)
						{
							flag2 = true;
						}
						bool flag14 = ChunkHelper.maskMatch(copy_mask, ChunkCopyBehaviour.COPY_ALMOSTALL) && (!ChunkHelper.IsUnknown(chunk) && !flag3) && !chunk.Id.Equals("hIST") && !chunk.Id.Equals("tIME");
						if (flag14)
						{
							flag2 = true;
						}
						bool flag15 = chunk is PngChunkSkipped;
						if (flag15)
						{
							flag2 = false;
						}
					}
					bool flag16 = flag2;
					if (flag16)
					{
						this.chunksList.Queue(PngChunk.CloneChunk<PngChunk>(chunk, this.ImgInfo));
					}
				}
			}
		}

		// Token: 0x06000253 RID: 595 RVA: 0x0000F4D0 File Offset: 0x0000D6D0
		public void CopyChunksFirst(PngReader reader, int copy_mask)
		{
			this.CopyChunks(reader, copy_mask, false);
		}

		// Token: 0x06000254 RID: 596 RVA: 0x0000F4DD File Offset: 0x0000D6DD
		public void CopyChunksLast(PngReader reader, int copy_mask)
		{
			this.CopyChunks(reader, copy_mask, true);
		}

		// Token: 0x06000255 RID: 597 RVA: 0x0000F4EC File Offset: 0x0000D6EC
		public double ComputeCompressionRatio()
		{
			bool flag = this.CurrentChunkGroup < 6;
			if (flag)
			{
				throw new PngjException("must be called after End()");
			}
			double num = (double)this.datStream.GetCountFlushed();
			double num2 = (double)((this.ImgInfo.BytesPerRow + 1) * this.ImgInfo.Rows);
			return num / num2;
		}

		// Token: 0x06000256 RID: 598 RVA: 0x0000F544 File Offset: 0x0000D744
		public void End()
		{
			bool flag = this.rowNum != this.ImgInfo.Rows - 1;
			if (flag)
			{
				throw new PngjOutputException("all rows have not been written");
			}
			try
			{
				this.datStreamDeflated.Dispose();
				this.datStream.Close();
				this.WriteLastChunks();
				this.WriteEndChunk();
				bool shouldCloseStream = this.ShouldCloseStream;
				if (shouldCloseStream)
				{
					this.outputStream.Dispose();
				}
			}
			catch (IOException cause)
			{
				throw new PngjOutputException(cause);
			}
		}

		// Token: 0x06000257 RID: 599 RVA: 0x0000F5D8 File Offset: 0x0000D7D8
		public string GetFilename()
		{
			return this.filename;
		}

		// Token: 0x06000258 RID: 600 RVA: 0x0000F5F0 File Offset: 0x0000D7F0
		public void WriteRow(ImageLine imgline, int rownumber)
		{
			this.SetUseUnPackedMode(imgline.SamplesUnpacked);
			bool flag = imgline.SampleType == ImageLine.ESampleType.INT;
			if (flag)
			{
				this.WriteRowInt(imgline.Scanline, rownumber);
			}
			else
			{
				this.WriteRowByte(imgline.ScanlineB, rownumber);
			}
		}

		// Token: 0x06000259 RID: 601 RVA: 0x0000F63A File Offset: 0x0000D83A
		public void WriteRow(int[] newrow)
		{
			this.WriteRow(newrow, -1);
		}

		// Token: 0x0600025A RID: 602 RVA: 0x0000F646 File Offset: 0x0000D846
		public void WriteRow(int[] newrow, int rown)
		{
			this.WriteRowInt(newrow, rown);
		}

		// Token: 0x0600025B RID: 603 RVA: 0x0000F652 File Offset: 0x0000D852
		public void WriteRowInt(int[] newrow, int rown)
		{
			this.prepareEncodeRow(rown);
			this.encodeRowFromInt(newrow);
			this.filterAndSend(rown);
		}

		// Token: 0x0600025C RID: 604 RVA: 0x0000F66D File Offset: 0x0000D86D
		public void WriteRowByte(byte[] newrow, int rown)
		{
			this.prepareEncodeRow(rown);
			this.encodeRowFromByte(newrow);
			this.filterAndSend(rown);
		}

		// Token: 0x0600025D RID: 605 RVA: 0x0000F688 File Offset: 0x0000D888
		public void WriteRowsInt(int[][] image)
		{
			for (int i = 0; i < this.ImgInfo.Rows; i++)
			{
				this.WriteRowInt(image[i], i);
			}
		}

		// Token: 0x0600025E RID: 606 RVA: 0x0000F6C0 File Offset: 0x0000D8C0
		public void WriteRowsByte(byte[][] image)
		{
			for (int i = 0; i < this.ImgInfo.Rows; i++)
			{
				this.WriteRowByte(image[i], i);
			}
		}

		// Token: 0x0600025F RID: 607 RVA: 0x0000F6F8 File Offset: 0x0000D8F8
		public PngMetadata GetMetadata()
		{
			return this.metadata;
		}

		// Token: 0x06000260 RID: 608 RVA: 0x0000F710 File Offset: 0x0000D910
		public ChunksListForWrite GetChunksList()
		{
			return this.chunksList;
		}

		// Token: 0x06000261 RID: 609 RVA: 0x0000F728 File Offset: 0x0000D928
		public void SetFilterType(FilterType filterType)
		{
			this.filterStrat = new FilterWriteStrategy(this.ImgInfo, filterType);
		}

		// Token: 0x06000262 RID: 610 RVA: 0x0000F740 File Offset: 0x0000D940
		public bool IsUnpackedMode()
		{
			return this.unpackedMode;
		}

		// Token: 0x06000263 RID: 611 RVA: 0x0000F758 File Offset: 0x0000D958
		public void SetUseUnPackedMode(bool useUnpackedMode)
		{
			this.unpackedMode = useUnpackedMode;
			this.needsPack = (this.unpackedMode && this.ImgInfo.Packed);
		}

		// Token: 0x0400012B RID: 299
		public readonly ImageInfo ImgInfo;

		// Token: 0x0400012C RID: 300
		protected readonly string filename;

		// Token: 0x0400012D RID: 301
		private FilterWriteStrategy filterStrat;

		// Token: 0x0400012E RID: 302
		private readonly PngMetadata metadata;

		// Token: 0x0400012F RID: 303
		private readonly ChunksListForWrite chunksList;

		// Token: 0x04000130 RID: 304
		protected byte[] rowb;

		// Token: 0x04000131 RID: 305
		protected byte[] rowbprev;

		// Token: 0x04000132 RID: 306
		protected byte[] rowbfilter;

		// Token: 0x04000133 RID: 307
		private int rowNum = -1;

		// Token: 0x04000134 RID: 308
		private readonly Stream outputStream;

		// Token: 0x04000135 RID: 309
		private PngIDatChunkOutputStream datStream;

		// Token: 0x04000136 RID: 310
		private AZlibOutputStream datStreamDeflated;

		// Token: 0x04000137 RID: 311
		private int[] histox = new int[256];

		// Token: 0x04000138 RID: 312
		private bool unpackedMode;

		// Token: 0x04000139 RID: 313
		private bool needsPack;
	}
}
