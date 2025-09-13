using System;
using System.Collections.Generic;
using System.IO;
using Engine;

namespace Game
{
	// Token: 0x0200036D RID: 877
	public class TerrainSerializer14 : IDisposable
	{
		// Token: 0x06001D8D RID: 7565 RVA: 0x0010F8F8 File Offset: 0x0010DAF8
		public TerrainSerializer14(SubsystemTerrain subsystemTerrain, string directoryName)
		{
			this.m_subsystemTerrain = subsystemTerrain;
			string path = Storage.CombinePaths(new string[]
			{
				directoryName,
				"Chunks.dat"
			});
			if (!Storage.FileExists(path))
			{
				using (Stream stream = Storage.OpenFile(path, OpenFileMode.Create))
				{
					for (int i = 0; i < 65537; i++)
					{
						TerrainSerializer14.WriteTOCEntry(stream, 0, 0, 0);
					}
				}
			}
			this.m_stream = Storage.OpenFile(path, OpenFileMode.ReadWrite);
			for (;;)
			{
				int cx;
				int cz;
				int offset;
				TerrainSerializer14.ReadTOCEntry(this.m_stream, out cx, out cz, out offset);
				if (offset == 0)
				{
					break;
				}
				this.m_chunkOffsets[new Point2(cx, cz)] = offset;
			}
		}

		// Token: 0x06001D8E RID: 7566 RVA: 0x0010F9C4 File Offset: 0x0010DBC4
		public bool LoadChunk(TerrainChunk chunk)
		{
			return this.LoadChunkBlocks(chunk);
		}

		// Token: 0x06001D8F RID: 7567 RVA: 0x0010F9CD File Offset: 0x0010DBCD
		public void SaveChunk(TerrainChunk chunk)
		{
			if (chunk.State > TerrainChunkState.InvalidContents4 && chunk.ModificationCounter > 0)
			{
				this.SaveChunkBlocks(chunk);
				chunk.ModificationCounter = 0;
			}
		}

		// Token: 0x06001D90 RID: 7568 RVA: 0x0010F9EF File Offset: 0x0010DBEF
		public void Dispose()
		{
			Utilities.Dispose<Stream>(ref this.m_stream);
		}

		// Token: 0x06001D91 RID: 7569 RVA: 0x0010F9FC File Offset: 0x0010DBFC
		public static void ReadChunkHeader(Stream stream)
		{
			int num = TerrainSerializer14.ReadInt(stream);
			int num2 = TerrainSerializer14.ReadInt(stream);
			TerrainSerializer14.ReadInt(stream);
			TerrainSerializer14.ReadInt(stream);
			if (num != -559038737 || num2 != -1)
			{
				throw new InvalidOperationException("Invalid chunk header.");
			}
		}

		// Token: 0x06001D92 RID: 7570 RVA: 0x0010FA3C File Offset: 0x0010DC3C
		public static void WriteChunkHeader(Stream stream, int cx, int cz)
		{
			TerrainSerializer14.WriteInt(stream, -559038737);
			TerrainSerializer14.WriteInt(stream, -1);
			TerrainSerializer14.WriteInt(stream, cx);
			TerrainSerializer14.WriteInt(stream, cz);
		}

		// Token: 0x06001D93 RID: 7571 RVA: 0x0010FA5E File Offset: 0x0010DC5E
		public static void ReadTOCEntry(Stream stream, out int cx, out int cz, out int offset)
		{
			cx = TerrainSerializer14.ReadInt(stream);
			cz = TerrainSerializer14.ReadInt(stream);
			offset = TerrainSerializer14.ReadInt(stream);
		}

		// Token: 0x06001D94 RID: 7572 RVA: 0x0010FA78 File Offset: 0x0010DC78
		public static void WriteTOCEntry(Stream stream, int cx, int cz, int offset)
		{
			TerrainSerializer14.WriteInt(stream, cx);
			TerrainSerializer14.WriteInt(stream, cz);
			TerrainSerializer14.WriteInt(stream, offset);
		}

		// Token: 0x06001D95 RID: 7573 RVA: 0x0010FA90 File Offset: 0x0010DC90
		public bool LoadChunkBlocks(TerrainChunk chunk)
		{
			double realTime = Time.RealTime;
			bool result = false;
			Terrain terrain = this.m_subsystemTerrain.Terrain;
			int num = chunk.Origin.X >> 4;
			int num2 = chunk.Origin.Y >> 4;
			try
			{
				int value;
				if (this.m_chunkOffsets.TryGetValue(new Point2(num, num2), out value))
				{
					this.m_stream.Seek((long)value, SeekOrigin.Begin);
					TerrainSerializer14.ReadChunkHeader(this.m_stream);
					int num3 = 0;
					this.m_stream.Read(this.m_buffer, 0, 131072);
					for (int i = 0; i < 16; i++)
					{
						for (int j = 0; j < 16; j++)
						{
							int num4 = TerrainChunk.CalculateCellIndex(i, 0, j);
							for (int k = 0; k < 256; k++)
							{
								int num5 = (int)this.m_buffer[num3++];
								num5 |= (int)this.m_buffer[num3++] << 8;
								chunk.SetCellValueFast(num4++, num5);
							}
						}
					}
					num3 = 0;
					this.m_stream.Read(this.m_buffer, 0, 1024);
					for (int l = 0; l < 16; l++)
					{
						for (int m = 0; m < 16; m++)
						{
							int num6 = (int)this.m_buffer[num3++];
							num6 |= (int)this.m_buffer[num3++] << 8;
							num6 |= (int)this.m_buffer[num3++] << 16;
							num6 |= (int)this.m_buffer[num3++] << 24;
							terrain.SetShaftValue(l + chunk.Origin.X, m + chunk.Origin.Y, num6);
						}
					}
					result = true;
				}
			}
			catch (Exception e)
			{
				Log.Error(ExceptionManager.MakeFullErrorMessage(string.Format("Error loading data for chunk ({0},{1}).", num, num2), e));
			}
			double realTime2 = Time.RealTime;
			return result;
		}

		// Token: 0x06001D96 RID: 7574 RVA: 0x0010FC9C File Offset: 0x0010DE9C
		public void SaveChunkBlocks(TerrainChunk chunk)
		{
			double realTime = Time.RealTime;
			Terrain terrain = this.m_subsystemTerrain.Terrain;
			int num = chunk.Origin.X >> 4;
			int num2 = chunk.Origin.Y >> 4;
			try
			{
				bool flag = false;
				int value;
				if (this.m_chunkOffsets.TryGetValue(new Point2(num, num2), out value))
				{
					this.m_stream.Seek((long)value, SeekOrigin.Begin);
				}
				else
				{
					flag = true;
					value = (int)this.m_stream.Length;
					this.m_stream.Seek((long)value, SeekOrigin.Begin);
				}
				TerrainSerializer14.WriteChunkHeader(this.m_stream, num, num2);
				int num3 = 0;
				for (int i = 0; i < 16; i++)
				{
					for (int j = 0; j < 16; j++)
					{
						int num4 = TerrainChunk.CalculateCellIndex(i, 0, j);
						for (int k = 0; k < 256; k++)
						{
							int cellValueFast = chunk.GetCellValueFast(num4++);
							this.m_buffer[num3++] = (byte)cellValueFast;
							this.m_buffer[num3++] = (byte)(cellValueFast >> 8);
						}
					}
				}
				this.m_stream.Write(this.m_buffer, 0, 131072);
				num3 = 0;
				for (int l = 0; l < 16; l++)
				{
					for (int m = 0; m < 16; m++)
					{
						int shaftValue = terrain.GetShaftValue(l + chunk.Origin.X, m + chunk.Origin.Y);
						this.m_buffer[num3++] = (byte)shaftValue;
						this.m_buffer[num3++] = (byte)(shaftValue >> 8);
						this.m_buffer[num3++] = (byte)(shaftValue >> 16);
						this.m_buffer[num3++] = (byte)(shaftValue >> 24);
					}
				}
				this.m_stream.Write(this.m_buffer, 0, 1024);
				if (flag)
				{
					this.m_stream.Flush();
					int num5 = this.m_chunkOffsets.Count % 65536 * 3 * 4;
					this.m_stream.Seek((long)num5, SeekOrigin.Begin);
					TerrainSerializer14.WriteInt(this.m_stream, num);
					TerrainSerializer14.WriteInt(this.m_stream, num2);
					TerrainSerializer14.WriteInt(this.m_stream, value);
					this.m_chunkOffsets[new Point2(num, num2)] = value;
				}
			}
			catch (Exception e)
			{
				Log.Error(ExceptionManager.MakeFullErrorMessage(string.Format("Error writing data for chunk ({0},{1}).", num, num2), e));
			}
			double realTime2 = Time.RealTime;
		}

		// Token: 0x06001D97 RID: 7575 RVA: 0x0010FF28 File Offset: 0x0010E128
		public static int ReadInt(Stream stream)
		{
			return stream.ReadByte() + (stream.ReadByte() << 8) + (stream.ReadByte() << 16) + (stream.ReadByte() << 24);
		}

		// Token: 0x06001D98 RID: 7576 RVA: 0x0010FF50 File Offset: 0x0010E150
		public static void WriteInt(Stream stream, int value)
		{
			stream.WriteByte((byte)(value & 255));
			stream.WriteByte((byte)(value >> 8 & 255));
			stream.WriteByte((byte)(value >> 16 & 255));
			stream.WriteByte((byte)(value >> 24 & 255));
		}

		// Token: 0x040014E5 RID: 5349
		public const int MaxChunks = 65536;

		// Token: 0x040014E6 RID: 5350
		public const string ChunksFileName = "Chunks.dat";

		// Token: 0x040014E7 RID: 5351
		public SubsystemTerrain m_subsystemTerrain;

		// Token: 0x040014E8 RID: 5352
		public byte[] m_buffer = new byte[131072];

		// Token: 0x040014E9 RID: 5353
		public Dictionary<Point2, int> m_chunkOffsets = new Dictionary<Point2, int>();

		// Token: 0x040014EA RID: 5354
		public Stream m_stream;
	}
}
