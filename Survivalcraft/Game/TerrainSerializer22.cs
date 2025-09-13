using System;
using System.Collections.Generic;
using System.IO;
using Engine;

namespace Game
{
	// Token: 0x0200036E RID: 878
	public class TerrainSerializer22 : IDisposable
	{
		// Token: 0x17000402 RID: 1026
		// (get) Token: 0x06001D99 RID: 7577 RVA: 0x0010FF9D File Offset: 0x0010E19D
		public IEnumerable<Point2> Chunks
		{
			get
			{
				return this.m_chunkOffsets.Keys;
			}
		}

		// Token: 0x06001D9A RID: 7578 RVA: 0x0010FFAC File Offset: 0x0010E1AC
		public TerrainSerializer22(Terrain terrain, string directoryName)
		{
			this.m_terrain = terrain;
			string path = Storage.CombinePaths(new string[]
			{
				directoryName,
				"Chunks32h.dat"
			});
			if (!Storage.FileExists(path))
			{
				using (Stream stream = Storage.OpenFile(path, OpenFileMode.Create))
				{
					for (int i = 0; i < 65537; i++)
					{
						TerrainSerializer22.WriteTOCEntry(stream, 0, 0, -1);
					}
				}
			}
			this.m_stream = Storage.OpenFile(path, OpenFileMode.ReadWrite);
			for (;;)
			{
				int cx;
				int cz;
				int index;
				TerrainSerializer22.ReadTOCEntry(this.m_stream, out cx, out cz, out index);
				if (index < 0)
				{
					break;
				}
				this.m_chunkOffsets[new Point2(cx, cz)] = 786444L + 263184L * (long)index;
			}
		}

		// Token: 0x06001D9B RID: 7579 RVA: 0x00110088 File Offset: 0x0010E288
		public bool LoadChunk(TerrainChunk chunk)
		{
			return this.LoadChunkBlocks(chunk);
		}

		// Token: 0x06001D9C RID: 7580 RVA: 0x00110091 File Offset: 0x0010E291
		public void SaveChunk(TerrainChunk chunk)
		{
			if (chunk.State > TerrainChunkState.InvalidContents4 && chunk.ModificationCounter > 0)
			{
				this.SaveChunkBlocks(chunk);
				chunk.ModificationCounter = 0;
			}
		}

		// Token: 0x06001D9D RID: 7581 RVA: 0x001100B3 File Offset: 0x0010E2B3
		public void Dispose()
		{
			Utilities.Dispose<Stream>(ref this.m_stream);
		}

		// Token: 0x06001D9E RID: 7582 RVA: 0x001100C0 File Offset: 0x0010E2C0
		public static void ReadChunkHeader(Stream stream)
		{
			int num = TerrainSerializer22.ReadInt(stream);
			int num2 = TerrainSerializer22.ReadInt(stream);
			TerrainSerializer22.ReadInt(stream);
			TerrainSerializer22.ReadInt(stream);
			if (num != -559038737 || num2 != -2)
			{
				throw new InvalidOperationException("Invalid chunk header.");
			}
		}

		// Token: 0x06001D9F RID: 7583 RVA: 0x00110101 File Offset: 0x0010E301
		public static void WriteChunkHeader(Stream stream, int cx, int cz)
		{
			TerrainSerializer22.WriteInt(stream, -559038737);
			TerrainSerializer22.WriteInt(stream, -2);
			TerrainSerializer22.WriteInt(stream, cx);
			TerrainSerializer22.WriteInt(stream, cz);
		}

		// Token: 0x06001DA0 RID: 7584 RVA: 0x00110124 File Offset: 0x0010E324
		public static void ReadTOCEntry(Stream stream, out int cx, out int cz, out int index)
		{
			cx = TerrainSerializer22.ReadInt(stream);
			cz = TerrainSerializer22.ReadInt(stream);
			index = TerrainSerializer22.ReadInt(stream);
		}

		// Token: 0x06001DA1 RID: 7585 RVA: 0x0011013E File Offset: 0x0010E33E
		public static void WriteTOCEntry(Stream stream, int cx, int cz, int index)
		{
			TerrainSerializer22.WriteInt(stream, cx);
			TerrainSerializer22.WriteInt(stream, cz);
			TerrainSerializer22.WriteInt(stream, index);
		}

		// Token: 0x06001DA2 RID: 7586 RVA: 0x00110158 File Offset: 0x0010E358
		private unsafe bool LoadChunkBlocks(TerrainChunk chunk)
		{
			bool result = false;
			int num = chunk.Origin.X >> 4;
			int num2 = chunk.Origin.Y >> 4;
			bool result2;
			try
			{
				long value;
				if (this.m_chunkOffsets.TryGetValue(new Point2(num, num2), out value))
				{
					double realTime = Time.RealTime;
					this.m_stream.Seek(value, SeekOrigin.Begin);
					TerrainSerializer22.ReadChunkHeader(this.m_stream);
					this.m_stream.Read(this.m_buffer, 0, 262144);
					try
					{
						fixed (byte* ptr5 = &this.m_buffer[0])
						{
							byte* ptr = ptr5;
							int* ptr2 = (int*)ptr;
							for (int i = 0; i < 16; i++)
							{
								for (int j = 0; j < 16; j++)
								{
									int num3 = TerrainChunk.CalculateCellIndex(i, 0, j);
									int num4 = 0;
									while (num4 < 256)
									{
										chunk.SetCellValueFast(num3, *ptr2);
										num4++;
										num3++;
										ptr2++;
									}
								}
							}
						}
					}
					finally
					{
						byte* ptr5 = null;
					}
					this.m_stream.Read(this.m_buffer, 0, 1024);
					try
					{
						fixed (byte* ptr6 = &this.m_buffer[0])
						{
							byte* ptr3 = ptr6;
							int* ptr4 = (int*)ptr3;
							for (int k = 0; k < 16; k++)
							{
								for (int l = 0; l < 16; l++)
								{
									chunk.SetShaftValueFast(k, l, *ptr4);
									ptr4++;
								}
							}
						}
					}
					finally
					{
						byte* ptr6 = null;
					}
					result = true;
					double realTime2 = Time.RealTime;
					result2 = result;
				}
				else
				{
					result2 = result;
				}
			}
			catch (Exception e)
			{
				Log.Error(ExceptionManager.MakeFullErrorMessage(string.Format("Error loading data for chunk ({0},{1}).", new object[]
				{
					num,
					num2
				}), e));
				result2 = result;
			}
			return result2;
		}

		// Token: 0x06001DA3 RID: 7587 RVA: 0x0011034C File Offset: 0x0010E54C
		private unsafe void SaveChunkBlocks(TerrainChunk chunk)
		{
			double realTime = Time.RealTime;
			int num = chunk.Origin.X >> 4;
			int num2 = chunk.Origin.Y >> 4;
			try
			{
				bool flag = false;
				long value;
				if (this.m_chunkOffsets.TryGetValue(new Point2(num, num2), out value))
				{
					this.m_stream.Seek(value, SeekOrigin.Begin);
				}
				else
				{
					flag = true;
					value = this.m_stream.Length;
					this.m_stream.Seek(value, SeekOrigin.Begin);
				}
				TerrainSerializer22.WriteChunkHeader(this.m_stream, num, num2);
				try
				{
					fixed (byte* ptr5 = &this.m_buffer[0])
					{
						byte* ptr = ptr5;
						int* ptr2 = (int*)ptr;
						for (int i = 0; i < 16; i++)
						{
							for (int j = 0; j < 16; j++)
							{
								int num3 = TerrainChunk.CalculateCellIndex(i, 0, j);
								int num4 = 0;
								while (num4 < 256)
								{
									*ptr2 = chunk.GetCellValueFast(num3);
									num4++;
									num3++;
									ptr2++;
								}
							}
						}
					}
				}
				finally
				{
					byte* ptr5 = null;
				}
				this.m_stream.Write(this.m_buffer, 0, 262144);
				try
				{
					fixed (byte* ptr6 = &this.m_buffer[0])
					{
						byte* ptr3 = ptr6;
						int* ptr4 = (int*)ptr3;
						for (int k = 0; k < 16; k++)
						{
							for (int l = 0; l < 16; l++)
							{
								*ptr4 = chunk.GetShaftValueFast(k, l);
								ptr4++;
							}
						}
					}
				}
				finally
				{
					byte* ptr6 = null;
				}
				this.m_stream.Write(this.m_buffer, 0, 1024);
				if (flag)
				{
					this.m_stream.Flush();
					int num5 = this.m_chunkOffsets.Count % 65536 * 3 * 4;
					this.m_stream.Seek((long)num5, SeekOrigin.Begin);
					TerrainSerializer22.WriteInt(this.m_stream, num);
					TerrainSerializer22.WriteInt(this.m_stream, num2);
					TerrainSerializer22.WriteInt(this.m_stream, this.m_chunkOffsets.Count);
					this.m_chunkOffsets[new Point2(num, num2)] = value;
				}
				this.m_stream.Flush();
			}
			catch (Exception e)
			{
				Log.Error(ExceptionManager.MakeFullErrorMessage(string.Format("Error writing data for chunk ({0},{1}).", new object[]
				{
					num,
					num2
				}), e));
			}
			double realTime2 = Time.RealTime;
		}

		// Token: 0x06001DA4 RID: 7588 RVA: 0x001105CC File Offset: 0x0010E7CC
		public static int ReadInt(Stream stream)
		{
			return stream.ReadByte() + (stream.ReadByte() << 8) + (stream.ReadByte() << 16) + (stream.ReadByte() << 24);
		}

		// Token: 0x06001DA5 RID: 7589 RVA: 0x001105F1 File Offset: 0x0010E7F1
		public static void WriteInt(Stream stream, int value)
		{
			stream.WriteByte((byte)value);
			stream.WriteByte((byte)(value >> 8));
			stream.WriteByte((byte)(value >> 16));
			stream.WriteByte((byte)(value >> 24));
		}

		// Token: 0x040014EB RID: 5355
		public const int MaxChunks = 65536;

		// Token: 0x040014EC RID: 5356
		public const int TocEntryBytesCount = 12;

		// Token: 0x040014ED RID: 5357
		public const int TocBytesCount = 786444;

		// Token: 0x040014EE RID: 5358
		public const int ChunkSizeX = 16;

		// Token: 0x040014EF RID: 5359
		public const int ChunkSizeY = 256;

		// Token: 0x040014F0 RID: 5360
		public const int ChunkSizeZ = 16;

		// Token: 0x040014F1 RID: 5361
		public const int ChunkBitsX = 4;

		// Token: 0x040014F2 RID: 5362
		public const int ChunkBitsZ = 4;

		// Token: 0x040014F3 RID: 5363
		public const int ChunkBytesCount = 263184;

		// Token: 0x040014F4 RID: 5364
		public const string ChunksFileName = "Chunks32h.dat";

		// Token: 0x040014F5 RID: 5365
		public Terrain m_terrain;

		// Token: 0x040014F6 RID: 5366
		public byte[] m_buffer = new byte[262144];

		// Token: 0x040014F7 RID: 5367
		public Dictionary<Point2, long> m_chunkOffsets = new Dictionary<Point2, long>();

		// Token: 0x040014F8 RID: 5368
		public Stream m_stream;
	}
}
