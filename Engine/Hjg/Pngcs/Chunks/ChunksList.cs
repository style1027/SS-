using System;
using System.Collections.Generic;
using System.Text;

namespace Hjg.Pngcs.Chunks
{
	// Token: 0x02000042 RID: 66
	internal class ChunksList
	{
		// Token: 0x060002CF RID: 719 RVA: 0x00010BBA File Offset: 0x0000EDBA
		internal ChunksList(ImageInfo imfinfo)
		{
			this.chunks = new List<PngChunk>();
			this.imageInfo = imfinfo;
		}

		// Token: 0x060002D0 RID: 720 RVA: 0x00010BD8 File Offset: 0x0000EDD8
		public Dictionary<string, int> GetChunksKeys()
		{
			Dictionary<string, int> dictionary = new Dictionary<string, int>();
			foreach (PngChunk chunk in this.chunks)
			{
				dictionary[chunk.Id] = ((!dictionary.ContainsKey(chunk.Id)) ? 1 : (dictionary[chunk.Id] + 1));
			}
			return dictionary;
		}

		// Token: 0x060002D1 RID: 721 RVA: 0x00010C60 File Offset: 0x0000EE60
		public List<PngChunk> GetChunks()
		{
			return new List<PngChunk>(this.chunks);
		}

		// Token: 0x060002D2 RID: 722 RVA: 0x00010C80 File Offset: 0x0000EE80
		internal static List<PngChunk> GetXById(List<PngChunk> list, string id, string innerid)
		{
			bool flag = innerid == null;
			List<PngChunk> result;
			if (flag)
			{
				result = ChunkHelper.FilterList(list, new ChunkPredicateId(id));
			}
			else
			{
				result = ChunkHelper.FilterList(list, new ChunkPredicateId2(id, innerid));
			}
			return result;
		}

		// Token: 0x060002D3 RID: 723 RVA: 0x00010CB7 File Offset: 0x0000EEB7
		public void AppendReadChunk(PngChunk chunk, int chunkGroup)
		{
			chunk.ChunkGroup = chunkGroup;
			this.chunks.Add(chunk);
		}

		// Token: 0x060002D4 RID: 724 RVA: 0x00010CD0 File Offset: 0x0000EED0
		public List<PngChunk> GetById(string id)
		{
			return this.GetById(id, null);
		}

		// Token: 0x060002D5 RID: 725 RVA: 0x00010CEC File Offset: 0x0000EEEC
		public List<PngChunk> GetById(string id, string innerid)
		{
			return ChunksList.GetXById(this.chunks, id, innerid);
		}

		// Token: 0x060002D6 RID: 726 RVA: 0x00010D0C File Offset: 0x0000EF0C
		public PngChunk GetById1(string id)
		{
			return this.GetById1(id, false);
		}

		// Token: 0x060002D7 RID: 727 RVA: 0x00010D28 File Offset: 0x0000EF28
		public PngChunk GetById1(string id, bool failIfMultiple)
		{
			return this.GetById1(id, null, failIfMultiple);
		}

		// Token: 0x060002D8 RID: 728 RVA: 0x00010D44 File Offset: 0x0000EF44
		public PngChunk GetById1(string id, string innerid, bool failIfMultiple)
		{
			List<PngChunk> byId = this.GetById(id, innerid);
			bool flag = byId.Count == 0;
			PngChunk result;
			if (flag)
			{
				result = null;
			}
			else
			{
				bool flag2 = byId.Count > 1 && (failIfMultiple || !byId[0].AllowsMultiple());
				if (flag2)
				{
					throw new PngjException("unexpected multiple chunks id=" + id);
				}
				result = byId[byId.Count - 1];
			}
			return result;
		}

		// Token: 0x060002D9 RID: 729 RVA: 0x00010DB8 File Offset: 0x0000EFB8
		public List<PngChunk> GetEquivalent(PngChunk chunk)
		{
			return ChunkHelper.FilterList(this.chunks, new ChunkPredicateEquiv(chunk));
		}

		// Token: 0x060002DA RID: 730 RVA: 0x00010DDC File Offset: 0x0000EFDC
		public override string ToString()
		{
			return "ChunkList: read: " + this.chunks.Count.ToString();
		}

		// Token: 0x060002DB RID: 731 RVA: 0x00010E0C File Offset: 0x0000F00C
		public string ToStringFull()
		{
			StringBuilder stringBuilder = new StringBuilder(this.ToString());
			stringBuilder.Append("\n Read:\n");
			foreach (PngChunk chunk in this.chunks)
			{
				stringBuilder.Append(chunk).Append(" G=" + chunk.ChunkGroup.ToString() + "\n");
			}
			return stringBuilder.ToString();
		}

		// Token: 0x04000190 RID: 400
		internal const int CHUNK_GROUP_0_IDHR = 0;

		// Token: 0x04000191 RID: 401
		internal const int CHUNK_GROUP_1_AFTERIDHR = 1;

		// Token: 0x04000192 RID: 402
		internal const int CHUNK_GROUP_2_PLTE = 2;

		// Token: 0x04000193 RID: 403
		internal const int CHUNK_GROUP_3_AFTERPLTE = 3;

		// Token: 0x04000194 RID: 404
		internal const int CHUNK_GROUP_4_IDAT = 4;

		// Token: 0x04000195 RID: 405
		internal const int CHUNK_GROUP_5_AFTERIDAT = 5;

		// Token: 0x04000196 RID: 406
		internal const int CHUNK_GROUP_6_END = 6;

		// Token: 0x04000197 RID: 407
		protected List<PngChunk> chunks;

		// Token: 0x04000198 RID: 408
		internal readonly ImageInfo imageInfo;
	}
}
