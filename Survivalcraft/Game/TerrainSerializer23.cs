using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using Engine;

namespace Game
{
	// Token: 0x02000181 RID: 385
	public class TerrainSerializer23 : IDisposable
	{
		// Token: 0x06000995 RID: 2453 RVA: 0x00062074 File Offset: 0x00060274
		public TerrainSerializer23(string directoryName, string suffix = "")
		{
			this.m_storage = new TerrainSerializer23.RegionFileStorage(this);
			this.m_storage.Open(directoryName, suffix);
		}

		// Token: 0x06000996 RID: 2454 RVA: 0x000620CB File Offset: 0x000602CB
		public TerrainSerializer23()
		{
		}

		// Token: 0x06000997 RID: 2455 RVA: 0x000620FE File Offset: 0x000602FE
		public bool LoadChunk(TerrainChunk chunk)
		{
			return this.LoadChunkData(chunk);
		}

		// Token: 0x06000998 RID: 2456 RVA: 0x00062107 File Offset: 0x00060307
		public void SaveChunk(TerrainChunk chunk)
		{
			if (chunk.State > TerrainChunkState.InvalidContents4 && chunk.ModificationCounter > 0)
			{
				this.SaveChunkData(chunk);
				chunk.ModificationCounter = 0;
			}
		}

		// Token: 0x06000999 RID: 2457 RVA: 0x0006212C File Offset: 0x0006032C
		public bool LoadChunkData(TerrainChunk chunk)
		{
			object @lock = this.m_lock;
			bool result;
			lock (@lock)
			{
				double realTime = Time.RealTime;
				try
				{
					int num = this.m_storage.Load(chunk.Coords, this.m_storageBuffer);
					if (num < 0)
					{
						return false;
					}
					this.DecompressChunkData(chunk, this.m_storageBuffer, num);
				}
				catch (Exception e)
				{
					Log.Error(ExceptionManager.MakeFullErrorMessage(string.Format("Error loading chunk ({0},{1}).", new object[]
					{
						chunk.Coords.X,
						chunk.Coords.Y
					}), e));
				}
				double realTime2 = Time.RealTime;
				result = true;
			}
			return result;
		}

		// Token: 0x0600099A RID: 2458 RVA: 0x000621F8 File Offset: 0x000603F8
		public void SaveChunkData(TerrainChunk chunk)
		{
			object @lock = this.m_lock;
			lock (@lock)
			{
				double realTime = Time.RealTime;
				try
				{
					int size = this.CompressChunkData(chunk, this.m_storageBuffer);
					this.m_storage.Save(chunk.Coords, this.m_storageBuffer, size);
				}
				catch (Exception e)
				{
					Log.Error(ExceptionManager.MakeFullErrorMessage(string.Format("Error saving chunk ({0},{1}).", new object[]
					{
						chunk.Coords.X,
						chunk.Coords.Y
					}), e));
				}
				double realTime2 = Time.RealTime;
			}
		}

		// Token: 0x0600099B RID: 2459 RVA: 0x000622B8 File Offset: 0x000604B8
		public virtual void Dispose()
		{
			Utilities.Dispose<TerrainSerializer23.IStorage>(ref this.m_storage);
		}

		// Token: 0x0600099C RID: 2460 RVA: 0x000622C8 File Offset: 0x000604C8
		private int CompressChunkData(TerrainChunk chunk, byte[] buffer)
		{
			int num = 0;
			for (int i = 0; i < 16; i++)
			{
				for (int j = 0; j < 16; j++)
				{
					int shaftValueFast = chunk.GetShaftValueFast(i, j);
					this.m_compressBuffer[num++] = (byte)(Terrain.ExtractTemperature(shaftValueFast) << 4 | Terrain.ExtractHumidity(shaftValueFast));
				}
			}
			int num2 = 0;
			int num3 = -1;
			for (int k = 0; k < 256; k++)
			{
				for (int l = 0; l < 16; l++)
				{
					for (int m = 0; m < 16; m++)
					{
						int num4 = Terrain.ReplaceLight(chunk.GetCellValueFast(m, k, l), 0);
						if (num2 == 0)
						{
							num3 = num4;
							num2 = 1;
						}
						else if (num4 != num3)
						{
							num = TerrainSerializer23.WriteRleValueToBuffer(this.m_compressBuffer, num, num3, num2);
							num3 = num4;
							num2 = 1;
						}
						else
						{
							num2++;
							if (num2 == 271)
							{
								num = TerrainSerializer23.WriteRleValueToBuffer(this.m_compressBuffer, num, num3, num2);
								num2 = 0;
							}
						}
					}
				}
			}
			if (num2 > 0)
			{
				num = TerrainSerializer23.WriteRleValueToBuffer(this.m_compressBuffer, num, num3, num2);
			}
			int result;
			using (MemoryStream memoryStream = new MemoryStream(buffer))
			{
				using (DeflateStream deflateStream = new DeflateStream(memoryStream, CompressionLevel.Fastest, true))
				{
					deflateStream.Write(this.m_compressBuffer, 0, num);
				}
				result = (int)memoryStream.Position;
			}
			return result;
		}

		// Token: 0x0600099D RID: 2461 RVA: 0x0006242C File Offset: 0x0006062C
		private void DecompressChunkData(TerrainChunk chunk, byte[] buffer, int size)
		{
			using (DeflateStream deflateStream = new DeflateStream(new MemoryStream(buffer, 0, size), CompressionMode.Decompress))
			{
				size = deflateStream.Read(this.m_compressBuffer, 0, this.m_compressBuffer.Length);
				if (size == this.m_compressBuffer.Length)
				{
					throw new InvalidOperationException("Deflate buffer overflow.");
				}
			}
			int num = 0;
			for (int i = 0; i < 16; i++)
			{
				for (int j = 0; j < 16; j++)
				{
					byte b = this.m_compressBuffer[num++];
					int value = Terrain.ReplaceTemperature(Terrain.ReplaceHumidity(0, (int)(b & 15)), b >> 4);
					chunk.SetShaftValueFast(i, j, value);
				}
			}
			int num2 = 0;
			int num3 = 0;
			int num4 = 0;
			while (num < size)
			{
				int value2;
				int count;
				num = TerrainSerializer23.ReadRleValueFromBuffer(this.m_compressBuffer, num, out value2, out count);
				for (int k = 0; k < count; k++)
				{
					chunk.SetCellValueFast(num2, num3, num4, value2);
					num2++;
					if (num2 >= 16)
					{
						num2 = 0;
						num4++;
						if (num4 >= 16)
						{
							num4 = 0;
							num3++;
						}
					}
				}
			}
			if (num2 != 0 || num3 != 256 || num4 != 0)
			{
				throw new InvalidOperationException("Corrupt chunk data.");
			}
		}

		// Token: 0x0600099E RID: 2462 RVA: 0x00062558 File Offset: 0x00060758
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private static int ReadIntFromBuffer(byte[] buffer, int i)
		{
			return (int)buffer[i] + ((int)buffer[i + 1] << 8) + ((int)buffer[i + 2] << 16) + ((int)buffer[i + 3] << 24);
		}

		// Token: 0x0600099F RID: 2463 RVA: 0x00062578 File Offset: 0x00060778
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private static int ReadRleValueFromBuffer(byte[] buffer, int i, out int value, out int count)
		{
			int value2 = TerrainSerializer23.ReadIntFromBuffer(buffer, i);
			int num = Terrain.ExtractLight(value2);
			value = Terrain.ReplaceLight(value2, 0);
			if (num < 15)
			{
				count = num + 1;
				return i + 4;
			}
			count = (int)(buffer[i + 4] + 16);
			return i + 5;
		}

		// Token: 0x060009A0 RID: 2464 RVA: 0x000625B8 File Offset: 0x000607B8
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private static void WriteIntToBuffer(byte[] buffer, int i, int data)
		{
			buffer[i] = (byte)data;
			buffer[i + 1] = (byte)(data >> 8);
			buffer[i + 2] = (byte)(data >> 16);
			buffer[i + 3] = (byte)(data >> 24);
		}

		// Token: 0x060009A1 RID: 2465 RVA: 0x000625DC File Offset: 0x000607DC
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private static int WriteRleValueToBuffer(byte[] buffer, int i, int value, int count)
		{
			if (count < 16)
			{
				int data = Terrain.ReplaceLight(value, count - 1);
				TerrainSerializer23.WriteIntToBuffer(buffer, i, data);
				return i + 4;
			}
			if (count <= 271)
			{
				int data2 = Terrain.ReplaceLight(value, 15);
				TerrainSerializer23.WriteIntToBuffer(buffer, i, data2);
				buffer[i + 4] = (byte)(count - 16);
				return i + 5;
			}
			throw new InvalidOperationException("Count too large.");
		}

		// Token: 0x040005BC RID: 1468
		private const int WorstCaseChunkDataSize = 262400;

		// Token: 0x040005BD RID: 1469
		private object m_lock = new object();

		// Token: 0x040005BE RID: 1470
		public TerrainSerializer23.IStorage m_storage;

		// Token: 0x040005BF RID: 1471
		private byte[] m_storageBuffer = new byte[262400];

		// Token: 0x040005C0 RID: 1472
		private byte[] m_compressBuffer = new byte[262400];

		// Token: 0x0200056C RID: 1388
		public interface IStorage : IDisposable
		{
			// Token: 0x06002CA1 RID: 11425
			void Open(string directoryName, string suffix);

			// Token: 0x06002CA2 RID: 11426
			int Load(Point2 coords, byte[] buffer);

			// Token: 0x06002CA3 RID: 11427
			void Save(Point2 coords, byte[] buffer, int size);

			// Token: 0x06002CA4 RID: 11428
			bool Exists(Point2 coords);
		}

		// Token: 0x0200056D RID: 1389
		public class RegionFileStorage : TerrainSerializer23.IStorage, IDisposable
		{
			// Token: 0x06002CA5 RID: 11429 RVA: 0x0015CC63 File Offset: 0x0015AE63
			public void Dispose()
			{
				while (this.OpenedStreams.Count > 0)
				{
					this.OpenedStreams.Dequeue().Dispose();
				}
			}

			// Token: 0x06002CA6 RID: 11430 RVA: 0x0015CC85 File Offset: 0x0015AE85
			public RegionFileStorage(TerrainSerializer23 terrainSerializer23)
			{
				this.terrainSerializer = terrainSerializer23;
			}

			// Token: 0x06002CA7 RID: 11431 RVA: 0x0015CCB8 File Offset: 0x0015AEB8
			public void Open(string directoryName, string suffix)
			{
				this.RegionsDirectoryName = Storage.CombinePaths(new string[]
				{
					directoryName,
					"Regions" + suffix
				});
				Storage.CreateDirectory(this.RegionsDirectoryName);
				this.TmpFilePath = Storage.CombinePaths(new string[]
				{
					this.RegionsDirectoryName,
					"tmp"
				});
				Storage.DeleteFile(this.TmpFilePath);
				foreach (string item in Storage.ListFileNames(this.RegionsDirectoryName))
				{
					if (Storage.GetExtension(item) == ".new")
					{
						string text = Storage.CombinePaths(new string[]
						{
							this.RegionsDirectoryName,
							item
						});
						string text2 = Storage.ChangeExtension(text, "");
						if (!Storage.FileExists(text2))
						{
							Storage.MoveFile(text, text2);
						}
						else
						{
							Storage.DeleteFile(text);
						}
					}
				}
			}

			// Token: 0x06002CA8 RID: 11432 RVA: 0x0015CDAC File Offset: 0x0015AFAC
			public int Load(Point2 coords, byte[] buffer)
			{
				object @lock = this.m_lock;
				int result;
				lock (@lock)
				{
					Point2 region = new Point2(coords.X >> 4, coords.Y >> 4);
					Point2 chunk = new Point2(coords.X & 15, coords.Y & 15);
					Stream regionStream = this.GetRegionStream(region, false);
					if (regionStream != null)
					{
						using (BinaryReader reader = new BinaryReader(regionStream, Encoding.UTF8, true))
						{
							TerrainSerializer23.RegionFileStorage.DirectoryEntry directoryEntry = TerrainSerializer23.RegionFileStorage.ReadDirectoryEntry(reader, chunk);
							if (directoryEntry.Offset > 0)
							{
								TerrainSerializer23.RegionFileStorage.ReadData(reader, directoryEntry.Offset, buffer, directoryEntry.Size);
								return directoryEntry.Size;
							}
						}
					}
					result = -1;
				}
				return result;
			}

			// Token: 0x06002CA9 RID: 11433 RVA: 0x0015CE88 File Offset: 0x0015B088
			public void Save(Point2 coords, byte[] buffer, int size)
			{
				Point2 region = new Point2(coords.X >> 4, coords.Y >> 4);
				Point2 point = new Point2(coords.X & 15, coords.Y & 15);
				Stream regionStream = this.GetRegionStream(region, true);
				string text = null;
				using (BinaryReader reader = new BinaryReader(regionStream, Encoding.UTF8, true))
				{
					using (BinaryWriter writer = new BinaryWriter(regionStream, Encoding.UTF8, true))
					{
						int num = point.X + 16 * point.Y;
						TerrainSerializer23.RegionFileStorage.DirectoryEntry[] array = TerrainSerializer23.RegionFileStorage.ReadDirectoryEntries(reader);
						TerrainSerializer23.RegionFileStorage.DirectoryEntry directoryEntry = array[num];
						if (directoryEntry.Offset > 0)
						{
							int num2 = TerrainSerializer23.RegionFileStorage.FindNextEntryIndex(array, num);
							TerrainSerializer23.RegionFileStorage.DirectoryEntry entry;
							if (num2 >= 0)
							{
								int num3 = array[num2].Offset - directoryEntry.Offset - 4;
								if (size <= num3)
								{
									TerrainSerializer23.RegionFileStorage.WriteData(writer, directoryEntry.Offset, buffer, size);
									Point2 chunk = point;
									entry = new TerrainSerializer23.RegionFileStorage.DirectoryEntry
									{
										Offset = directoryEntry.Offset,
										Size = size
									};
									TerrainSerializer23.RegionFileStorage.WriteDirectoryEntry(writer, chunk, entry);
									regionStream.Flush();
									goto IL_3BE;
								}
								text = this.GetRegionPath(region);
								using (Stream stream = Storage.OpenFile(this.TmpFilePath, OpenFileMode.Create))
								{
									using (BinaryWriter binaryWriter = new BinaryWriter(stream))
									{
										TerrainSerializer23.RegionFileStorage.DirectoryEntry[] array2 = new TerrainSerializer23.RegionFileStorage.DirectoryEntry[array.Length];
										int num4 = 2052;
										for (int i = 0; i < array.Length; i++)
										{
											if (i == num)
											{
												array2[i].Offset = num4;
												array2[i].Size = size;
												num4 += TerrainSerializer23.RegionFileStorage.CalculateIdealEntrySpace(array2[i].Size);
											}
											else if (array[i].Offset > 0)
											{
												array2[i].Offset = num4;
												array2[i].Size = array[i].Size;
												num4 += TerrainSerializer23.RegionFileStorage.CalculateIdealEntrySpace(array2[i].Size);
											}
										}
										TerrainSerializer23.RegionFileStorage.ResizeStream(stream, num4);
										binaryWriter.Write(TerrainSerializer23.RegionFileStorage.RegionMagic);
										TerrainSerializer23.RegionFileStorage.WriteDirectoryEntries(binaryWriter, array2);
										byte[] buffer2 = new byte[array.Max((TerrainSerializer23.RegionFileStorage.DirectoryEntry e) => e.Size)];
										for (int j = 0; j < array.Length; j++)
										{
											if (j == num)
											{
												TerrainSerializer23.RegionFileStorage.WriteData(binaryWriter, array2[j].Offset, buffer, size);
											}
											else if (array[j].Offset > 0)
											{
												TerrainSerializer23.RegionFileStorage.ReadData(reader, array[j].Offset, buffer2, array[j].Size);
												TerrainSerializer23.RegionFileStorage.WriteData(binaryWriter, array2[j].Offset, buffer2, array2[j].Size);
											}
										}
										goto IL_3BE;
									}
								}
							}
							if ((long)(directoryEntry.Offset + 4 + size) > regionStream.Length)
							{
								TerrainSerializer23.RegionFileStorage.ResizeStream(regionStream, directoryEntry.Offset + TerrainSerializer23.RegionFileStorage.CalculateIdealEntrySpace(size));
							}
							TerrainSerializer23.RegionFileStorage.WriteData(writer, directoryEntry.Offset, buffer, size);
							Point2 chunk2 = point;
							entry = new TerrainSerializer23.RegionFileStorage.DirectoryEntry
							{
								Offset = directoryEntry.Offset,
								Size = size
							};
							TerrainSerializer23.RegionFileStorage.WriteDirectoryEntry(writer, chunk2, entry);
							regionStream.Flush();
						}
						else
						{
							int num5 = (int)regionStream.Length;
							TerrainSerializer23.RegionFileStorage.ResizeStream(regionStream, num5 + TerrainSerializer23.RegionFileStorage.CalculateIdealEntrySpace(size));
							TerrainSerializer23.RegionFileStorage.WriteData(writer, num5, buffer, size);
							Point2 chunk3 = point;
							TerrainSerializer23.RegionFileStorage.DirectoryEntry entry = new TerrainSerializer23.RegionFileStorage.DirectoryEntry
							{
								Offset = num5,
								Size = size
							};
							TerrainSerializer23.RegionFileStorage.WriteDirectoryEntry(writer, chunk3, entry);
							regionStream.Flush();
						}
					}
				}
				IL_3BE:
				if (text != null)
				{
					regionStream.Dispose();
					string text2 = text + ".new";
					Storage.MoveFile(this.TmpFilePath, text2);
					Storage.MoveFile(text2, text);
				}
			}

			// Token: 0x06002CAA RID: 11434 RVA: 0x0015D2E4 File Offset: 0x0015B4E4
			private string GetRegionPath(Point2 region)
			{
				return string.Format("{0}/Region {1},{2}.dat", new object[]
				{
					this.RegionsDirectoryName,
					region.X,
					region.Y
				});
			}

			// Token: 0x06002CAB RID: 11435 RVA: 0x0015D31C File Offset: 0x0015B51C
			private Stream GetRegionStream(Point2 region, bool createNew)
			{
				Stream value;
				if (!this.StreamsByRegion.TryGetValue(region, out value) || value == null || !value.CanRead)
				{
					string regionPath = this.GetRegionPath(region);
					if (Storage.FileExists(regionPath))
					{
						value = Storage.OpenFile(regionPath, OpenFileMode.ReadWrite);
						using (BinaryReader binaryReader = new BinaryReader(value, Encoding.UTF8, true))
						{
							if (binaryReader.ReadUInt32() != TerrainSerializer23.RegionFileStorage.RegionMagic)
							{
								throw new InvalidOperationException(string.Format("Invalid region file {0} magic.", region));
							}
						}
						this.OpenedStreams.Enqueue(value);
					}
					else
					{
						if (createNew)
						{
							value = Storage.OpenFile(regionPath, OpenFileMode.Create);
							this.OpenedStreams.Enqueue(value);
							using (BinaryWriter binaryWriter = new BinaryWriter(value, Encoding.UTF8, true))
							{
								binaryWriter.Write(TerrainSerializer23.RegionFileStorage.RegionMagic);
								TerrainSerializer23.RegionFileStorage.WriteDirectoryEntries(binaryWriter, new TerrainSerializer23.RegionFileStorage.DirectoryEntry[256]);
								goto IL_CD;
							}
						}
						value = null;
					}
					IL_CD:
					this.StreamsByRegion[region] = value;
					while (this.OpenedStreams.Count > 100)
					{
						this.OpenedStreams.Dequeue().Dispose();
					}
				}
				return value;
			}

			// Token: 0x06002CAC RID: 11436 RVA: 0x0015D444 File Offset: 0x0015B644
			private static void ReadData(BinaryReader reader, int offset, byte[] buffer, int size)
			{
				reader.BaseStream.Position = (long)offset;
				if (reader.ReadUInt32() != TerrainSerializer23.RegionFileStorage.RegionChunkMagic)
				{
					throw new InvalidOperationException("Invalid region file chunk magic.");
				}
				if (reader.BaseStream.Read(buffer, 0, size) != size)
				{
					throw new InvalidOperationException("Region file is truncated.");
				}
			}

			// Token: 0x06002CAD RID: 11437 RVA: 0x0015D494 File Offset: 0x0015B694
			private static TerrainSerializer23.RegionFileStorage.DirectoryEntry ReadDirectoryEntry(BinaryReader reader)
			{
				TerrainSerializer23.RegionFileStorage.DirectoryEntry result = default(TerrainSerializer23.RegionFileStorage.DirectoryEntry);
				result.Offset = reader.ReadInt32();
				result.Size = reader.ReadInt32();
				if (result.Size < 0 || result.Size > 1048576)
				{
					throw new InvalidOperationException("Region file entry size out of bounds, likely corrupt region file.");
				}
				return result;
			}

			// Token: 0x06002CAE RID: 11438 RVA: 0x0015D4E8 File Offset: 0x0015B6E8
			private static TerrainSerializer23.RegionFileStorage.DirectoryEntry ReadDirectoryEntry(BinaryReader reader, Point2 chunk)
			{
				int num = chunk.X + 16 * chunk.Y;
				reader.BaseStream.Position = (long)(4 + num * 8);
				return TerrainSerializer23.RegionFileStorage.ReadDirectoryEntry(reader);
			}

			// Token: 0x06002CAF RID: 11439 RVA: 0x0015D520 File Offset: 0x0015B720
			private static TerrainSerializer23.RegionFileStorage.DirectoryEntry[] ReadDirectoryEntries(BinaryReader reader)
			{
				reader.BaseStream.Position = 4L;
				TerrainSerializer23.RegionFileStorage.DirectoryEntry[] array = new TerrainSerializer23.RegionFileStorage.DirectoryEntry[256];
				for (int i = 0; i < 256; i++)
				{
					array[i] = TerrainSerializer23.RegionFileStorage.ReadDirectoryEntry(reader);
				}
				return array;
			}

			// Token: 0x06002CB0 RID: 11440 RVA: 0x0015D563 File Offset: 0x0015B763
			private static void WriteData(BinaryWriter writer, int offset, byte[] buffer, int size)
			{
				writer.BaseStream.Position = (long)offset;
				writer.Write(TerrainSerializer23.RegionFileStorage.RegionChunkMagic);
				writer.BaseStream.Write(buffer, 0, size);
			}

			// Token: 0x06002CB1 RID: 11441 RVA: 0x0015D58B File Offset: 0x0015B78B
			private static void WriteDirectoryEntry(BinaryWriter writer, TerrainSerializer23.RegionFileStorage.DirectoryEntry entry)
			{
				writer.Write(entry.Offset);
				writer.Write(entry.Size);
			}

			// Token: 0x06002CB2 RID: 11442 RVA: 0x0015D5A8 File Offset: 0x0015B7A8
			private static void WriteDirectoryEntry(BinaryWriter writer, Point2 chunk, TerrainSerializer23.RegionFileStorage.DirectoryEntry entry)
			{
				int num = chunk.X + 16 * chunk.Y;
				writer.BaseStream.Position = (long)(4 + num * 8);
				TerrainSerializer23.RegionFileStorage.WriteDirectoryEntry(writer, entry);
			}

			// Token: 0x06002CB3 RID: 11443 RVA: 0x0015D5E0 File Offset: 0x0015B7E0
			private static void WriteDirectoryEntries(BinaryWriter writer, TerrainSerializer23.RegionFileStorage.DirectoryEntry[] entries)
			{
				writer.BaseStream.Position = 4L;
				for (int i = 0; i < 256; i++)
				{
					TerrainSerializer23.RegionFileStorage.WriteDirectoryEntry(writer, entries[i]);
				}
			}

			// Token: 0x06002CB4 RID: 11444 RVA: 0x0015D617 File Offset: 0x0015B817
			private static void ResizeStream(Stream stream, int size)
			{
				if (size > 268435456)
				{
					throw new InvalidOperationException("Region file too large.");
				}
				stream.SetLength((long)size);
			}

			// Token: 0x06002CB5 RID: 11445 RVA: 0x0015D634 File Offset: 0x0015B834
			private static int FindNextEntryIndex(TerrainSerializer23.RegionFileStorage.DirectoryEntry[] entries, int index)
			{
				int result = -1;
				int num = int.MaxValue;
				for (int i = 0; i < entries.Length; i++)
				{
					int num2 = entries[i].Offset - entries[index].Offset;
					if (num2 > 0 && num2 < num)
					{
						num = num2;
						result = i;
					}
				}
				return result;
			}

			// Token: 0x06002CB6 RID: 11446 RVA: 0x0015D67E File Offset: 0x0015B87E
			private static int CalculateIdealEntrySpace(int size)
			{
				return size + 1024 + 4;
			}

			// Token: 0x06002CB7 RID: 11447 RVA: 0x0015D689 File Offset: 0x0015B889
			private static uint MakeFourCC(string s)
			{
				return (uint)((uint)s[3] << 24 | (uint)s[2] << 16 | (uint)s[1] << 8 | s[0]);
			}

			// Token: 0x06002CB8 RID: 11448 RVA: 0x0015D6B4 File Offset: 0x0015B8B4
			public bool Exists(Point2 coords)
			{
				object @lock = this.m_lock;
				bool result;
				lock (@lock)
				{
					bool exists = false;
					Point2 region = new Point2(coords.X >> 4, coords.Y >> 4);
					Point2 chunk = new Point2(coords.X & 15, coords.Y & 15);
					Stream regionStream = this.GetRegionStream(region, false);
					if (regionStream != null)
					{
						using (BinaryReader reader = new BinaryReader(regionStream, Encoding.UTF8, true))
						{
							TerrainSerializer23.RegionFileStorage.DirectoryEntry directoryEntry = TerrainSerializer23.RegionFileStorage.ReadDirectoryEntry(reader, chunk);
							if (directoryEntry.Offset > 0)
							{
								exists = true;
							}
						}
					}
					result = exists;
				}
				return result;
			}

			// Token: 0x04001E45 RID: 7749
			private const int MaxOpenedStreams = 100;

			// Token: 0x04001E46 RID: 7750
			private const int ExtraSpaceBytes = 1024;

			// Token: 0x04001E47 RID: 7751
			private const int RegionDataOffset = 2052;

			// Token: 0x04001E48 RID: 7752
			private static uint RegionMagic = TerrainSerializer23.RegionFileStorage.MakeFourCC("RGN1");

			// Token: 0x04001E49 RID: 7753
			private static uint RegionChunkMagic = TerrainSerializer23.RegionFileStorage.MakeFourCC("CHK1");

			// Token: 0x04001E4A RID: 7754
			private string RegionsDirectoryName;

			// Token: 0x04001E4B RID: 7755
			private string TmpFilePath;

			// Token: 0x04001E4C RID: 7756
			private Dictionary<Point2, Stream> StreamsByRegion = new Dictionary<Point2, Stream>();

			// Token: 0x04001E4D RID: 7757
			private Queue<Stream> OpenedStreams = new Queue<Stream>();

			// Token: 0x04001E4E RID: 7758
			private TerrainSerializer23 terrainSerializer;

			// Token: 0x04001E4F RID: 7759
			private object m_lock = new object();

			// Token: 0x020007C8 RID: 1992
			private struct DirectoryEntry
			{
				// Token: 0x040025FB RID: 9723
				public int Offset;

				// Token: 0x040025FC RID: 9724
				public int Size;
			}
		}
	}
}
