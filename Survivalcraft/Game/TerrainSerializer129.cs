using System;
using System.Collections.Generic;
using System.IO;
using Engine;

namespace Game
{
	// Token: 0x0200036C RID: 876
	public class TerrainSerializer129 : IDisposable
	{
		// Token: 0x06001D81 RID: 7553 RVA: 0x0010F268 File Offset: 0x0010D468
		public TerrainSerializer129(Terrain terrain, string directoryName)
		{
			this.m_terrain = terrain;
			string path = Storage.CombinePaths(new string[]
			{
				directoryName,
				"Chunks32.dat"
			});
			if (!Storage.FileExists(path))
			{
				using (Stream stream = Storage.OpenFile(path, OpenFileMode.Create))
				{
					for (int i = 0; i < 65537; i++)
					{
						TerrainSerializer129.WriteTOCEntry(stream, 0, 0, -1);
					}
				}
			}
			this.m_stream = Storage.OpenFile(path, OpenFileMode.ReadWrite);
			for (;;)
			{
				int cx;
				int cz;
				int index;
				TerrainSerializer129.ReadTOCEntry(this.m_stream, out cx, out cz, out index);
				if (index < 0)
				{
					break;
				}
				this.m_chunkOffsets[new Point2(cx, cz)] = 786444L + 132112L * (long)index;
			}
		}

		// Token: 0x06001D82 RID: 7554 RVA: 0x0010F344 File Offset: 0x0010D544
		public bool LoadChunk(TerrainChunk chunk)
		{
			return this.LoadChunkBlocks(chunk);
		}

		// Token: 0x06001D83 RID: 7555 RVA: 0x0010F34D File Offset: 0x0010D54D
		public void SaveChunk(TerrainChunk chunk)
		{
			if (chunk.State > TerrainChunkState.InvalidContents4 && chunk.ModificationCounter > 0)
			{
				this.SaveChunkBlocks(chunk);
				chunk.ModificationCounter = 0;
			}
		}

		// Token: 0x06001D84 RID: 7556 RVA: 0x0010F36F File Offset: 0x0010D56F
		public void Dispose()
		{
			Utilities.Dispose<Stream>(ref this.m_stream);
		}

		// Token: 0x06001D85 RID: 7557 RVA: 0x0010F37C File Offset: 0x0010D57C
		public static void ReadChunkHeader(Stream stream)
		{
			int num = TerrainSerializer129.ReadInt(stream);
			int num2 = TerrainSerializer129.ReadInt(stream);
			TerrainSerializer129.ReadInt(stream);
			TerrainSerializer129.ReadInt(stream);
			if (num != -559038737 || num2 != -2)
			{
				throw new InvalidOperationException("Invalid chunk header.");
			}
		}

		// Token: 0x06001D86 RID: 7558 RVA: 0x0010F3BD File Offset: 0x0010D5BD
		public static void WriteChunkHeader(Stream stream, int cx, int cz)
		{
			TerrainSerializer129.WriteInt(stream, -559038737);
			TerrainSerializer129.WriteInt(stream, -2);
			TerrainSerializer129.WriteInt(stream, cx);
			TerrainSerializer129.WriteInt(stream, cz);
		}

		// Token: 0x06001D87 RID: 7559 RVA: 0x0010F3E0 File Offset: 0x0010D5E0
		public static void ReadTOCEntry(Stream stream, out int cx, out int cz, out int index)
		{
			cx = TerrainSerializer129.ReadInt(stream);
			cz = TerrainSerializer129.ReadInt(stream);
			index = TerrainSerializer129.ReadInt(stream);
		}

		// Token: 0x06001D88 RID: 7560 RVA: 0x0010F3FA File Offset: 0x0010D5FA
		public static void WriteTOCEntry(Stream stream, int cx, int cz, int index)
		{
			TerrainSerializer129.WriteInt(stream, cx);
			TerrainSerializer129.WriteInt(stream, cz);
			TerrainSerializer129.WriteInt(stream, index);
		}

		// Token: 0x06001D89 RID: 7561 RVA: 0x0010F414 File Offset: 0x0010D614
		public unsafe bool LoadChunkBlocks(TerrainChunk chunk)
		{
			bool result = false;
			int num = chunk.Origin.X >> 4;
			int num2 = chunk.Origin.Y >> 4;
			bool result2;
			try
			{
				long value;
				if (!this.m_chunkOffsets.TryGetValue(new Point2(num, num2), out value))
				{
					result2 = result;
				}
				else
				{
					double realTime = Time.RealTime;
					this.m_stream.Seek(value, SeekOrigin.Begin);
					TerrainSerializer129.ReadChunkHeader(this.m_stream);
					this.m_stream.Read(this.m_buffer, 0, 131072);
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
									while (num4 < 128)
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
									this.m_terrain.SetShaftValue(k + chunk.Origin.X, l + chunk.Origin.Y, *ptr4);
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
			}
			catch (Exception e)
			{
				Log.Error(ExceptionManager.MakeFullErrorMessage(string.Format("Error loading data for chunk ({0},{1}).", num, num2), e));
				result2 = result;
			}
			return result2;
		}

		// Token: 0x06001D8A RID: 7562 RVA: 0x0010F618 File Offset: 0x0010D818
		public unsafe void SaveChunkBlocks(TerrainChunk chunk)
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
				TerrainSerializer129.WriteChunkHeader(this.m_stream, num, num2);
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
								while (num4 < 128)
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
				this.m_stream.Write(this.m_buffer, 0, 131072);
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
								*ptr4 = this.m_terrain.GetShaftValue(k + chunk.Origin.X, l + chunk.Origin.Y);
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
					TerrainSerializer129.WriteInt(this.m_stream, num);
					TerrainSerializer129.WriteInt(this.m_stream, num2);
					TerrainSerializer129.WriteInt(this.m_stream, this.m_chunkOffsets.Count);
					this.m_chunkOffsets[new Point2(num, num2)] = value;
				}
				this.m_stream.Flush();
			}
			catch (Exception e)
			{
				Log.Error(ExceptionManager.MakeFullErrorMessage(string.Format("Error writing data for chunk ({0},{1}).", num, num2), e));
			}
			double realTime2 = Time.RealTime;
		}

		// Token: 0x06001D8B RID: 7563 RVA: 0x0010F8A8 File Offset: 0x0010DAA8
		public static int ReadInt(Stream stream)
		{
			return stream.ReadByte() + (stream.ReadByte() << 8) + (stream.ReadByte() << 16) + (stream.ReadByte() << 24);
		}

		// Token: 0x06001D8C RID: 7564 RVA: 0x0010F8CD File Offset: 0x0010DACD
		public static void WriteInt(Stream stream, int value)
		{
			stream.WriteByte((byte)value);
			stream.WriteByte((byte)(value >> 8));
			stream.WriteByte((byte)(value >> 16));
			stream.WriteByte((byte)(value >> 24));
		}

		// Token: 0x040014D7 RID: 5335
		public const int MaxChunks = 65536;

		// Token: 0x040014D8 RID: 5336
		public const int TocEntryBytesCount = 12;

		// Token: 0x040014D9 RID: 5337
		public const int TocBytesCount = 786444;

		// Token: 0x040014DA RID: 5338
		public const int ChunkSizeX = 16;

		// Token: 0x040014DB RID: 5339
		public const int ChunkSizeY = 128;

		// Token: 0x040014DC RID: 5340
		public const int ChunkSizeZ = 16;

		// Token: 0x040014DD RID: 5341
		public const int ChunkBitsX = 4;

		// Token: 0x040014DE RID: 5342
		public const int ChunkBitsZ = 4;

		// Token: 0x040014DF RID: 5343
		public const int ChunkBytesCount = 132112;

		// Token: 0x040014E0 RID: 5344
		public const string ChunksFileName = "Chunks32.dat";

		// Token: 0x040014E1 RID: 5345
		public Terrain m_terrain;

		// Token: 0x040014E2 RID: 5346
		public byte[] m_buffer = new byte[131072];

		// Token: 0x040014E3 RID: 5347
		public Dictionary<Point2, long> m_chunkOffsets = new Dictionary<Point2, long>();

		// Token: 0x040014E4 RID: 5348
		public Stream m_stream;
	}
}
