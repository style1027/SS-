using System;
using System.Collections.Generic;
using System.IO;

namespace Hjg.Pngcs.Chunks
{
	// Token: 0x02000043 RID: 67
	internal class ChunksListForWrite : ChunksList
	{
		// Token: 0x060002DC RID: 732 RVA: 0x00010EAC File Offset: 0x0000F0AC
		internal ChunksListForWrite(ImageInfo info) : base(info)
		{
			this.queuedChunks = new List<PngChunk>();
			this.alreadyWrittenKeys = new Dictionary<string, int>();
		}

		// Token: 0x060002DD RID: 733 RVA: 0x00010ED0 File Offset: 0x0000F0D0
		public List<PngChunk> GetQueuedById(string id)
		{
			return this.GetQueuedById(id, null);
		}

		// Token: 0x060002DE RID: 734 RVA: 0x00010EEC File Offset: 0x0000F0EC
		public List<PngChunk> GetQueuedById(string id, string innerid)
		{
			return ChunksList.GetXById(this.queuedChunks, id, innerid);
		}

		// Token: 0x060002DF RID: 735 RVA: 0x00010F0C File Offset: 0x0000F10C
		public PngChunk GetQueuedById1(string id, string innerid, bool failIfMultiple)
		{
			List<PngChunk> queuedById = this.GetQueuedById(id, innerid);
			bool flag = queuedById.Count == 0;
			PngChunk result;
			if (flag)
			{
				result = null;
			}
			else
			{
				bool flag2 = queuedById.Count > 1 && (failIfMultiple || !queuedById[0].AllowsMultiple());
				if (flag2)
				{
					throw new PngjException("unexpected multiple chunks id=" + id);
				}
				result = queuedById[queuedById.Count - 1];
			}
			return result;
		}

		// Token: 0x060002E0 RID: 736 RVA: 0x00010F80 File Offset: 0x0000F180
		public PngChunk GetQueuedById1(string id, bool failIfMultiple)
		{
			return this.GetQueuedById1(id, null, failIfMultiple);
		}

		// Token: 0x060002E1 RID: 737 RVA: 0x00010F9C File Offset: 0x0000F19C
		public PngChunk GetQueuedById1(string id)
		{
			return this.GetQueuedById1(id, false);
		}

		// Token: 0x060002E2 RID: 738 RVA: 0x00010FB8 File Offset: 0x0000F1B8
		public bool RemoveChunk(PngChunk c)
		{
			return this.queuedChunks.Remove(c);
		}

		// Token: 0x060002E3 RID: 739 RVA: 0x00010FD8 File Offset: 0x0000F1D8
		public bool Queue(PngChunk chunk)
		{
			this.queuedChunks.Add(chunk);
			return true;
		}

		// Token: 0x060002E4 RID: 740 RVA: 0x00010FF8 File Offset: 0x0000F1F8
		private static bool shouldWrite(PngChunk c, int currentGroup)
		{
			bool flag = currentGroup == 2;
			bool result;
			if (flag)
			{
				result = c.Id.Equals("PLTE");
			}
			else
			{
				bool flag2 = currentGroup % 2 == 0;
				if (flag2)
				{
					throw new PngjOutputException("bad chunk group?");
				}
				bool flag3 = c.mustGoBeforePLTE();
				int num2;
				int num;
				if (flag3)
				{
					num = (num2 = 1);
				}
				else
				{
					bool flag4 = c.mustGoBeforeIDAT();
					if (flag4)
					{
						num = 3;
						num2 = ((!c.mustGoAfterPLTE()) ? 1 : 3);
					}
					else
					{
						num = 5;
						num2 = 1;
					}
				}
				int num3 = num;
				bool priority = c.Priority;
				if (priority)
				{
					num3 = num2;
				}
				bool flag5 = ChunkHelper.IsUnknown(c) && c.ChunkGroup > 0;
				if (flag5)
				{
					num3 = c.ChunkGroup;
				}
				bool flag6 = currentGroup == num3;
				if (flag6)
				{
					result = true;
				}
				else
				{
					bool flag7 = currentGroup > num3 && currentGroup <= num;
					result = flag7;
				}
			}
			return result;
		}

		// Token: 0x060002E5 RID: 741 RVA: 0x000110E0 File Offset: 0x0000F2E0
		internal int writeChunks(Stream os, int currentGroup)
		{
			List<int> list = new List<int>();
			for (int i = 0; i < this.queuedChunks.Count; i++)
			{
				PngChunk pngChunk = this.queuedChunks[i];
				bool flag = ChunksListForWrite.shouldWrite(pngChunk, currentGroup);
				if (flag)
				{
					bool flag2 = ChunkHelper.IsCritical(pngChunk.Id) && !pngChunk.Id.Equals("PLTE");
					if (flag2)
					{
						throw new PngjOutputException("bad chunk queued: " + ((pngChunk != null) ? pngChunk.ToString() : null));
					}
					bool flag3 = this.alreadyWrittenKeys.ContainsKey(pngChunk.Id) && !pngChunk.AllowsMultiple();
					if (flag3)
					{
						throw new PngjOutputException("duplicated chunk does not allow multiple: " + ((pngChunk != null) ? pngChunk.ToString() : null));
					}
					pngChunk.write(os);
					this.chunks.Add(pngChunk);
					this.alreadyWrittenKeys[pngChunk.Id] = ((!this.alreadyWrittenKeys.ContainsKey(pngChunk.Id)) ? 1 : (this.alreadyWrittenKeys[pngChunk.Id] + 1));
					list.Add(i);
					pngChunk.ChunkGroup = currentGroup;
				}
			}
			for (int num = list.Count - 1; num >= 0; num--)
			{
				this.queuedChunks.RemoveAt(list[num]);
			}
			return list.Count;
		}

		// Token: 0x060002E6 RID: 742 RVA: 0x00011260 File Offset: 0x0000F460
		internal List<PngChunk> GetQueuedChunks()
		{
			return this.queuedChunks;
		}

		// Token: 0x04000199 RID: 409
		private List<PngChunk> queuedChunks;

		// Token: 0x0400019A RID: 410
		private Dictionary<string, int> alreadyWrittenKeys;
	}
}
