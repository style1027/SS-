using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Text;

namespace Game
{
	// Token: 0x020003B5 RID: 949
	public class ZipArchive : IDisposable
	{
		// Token: 0x06001F43 RID: 8003 RVA: 0x0011CBE0 File Offset: 0x0011ADE0
		static ZipArchive()
		{
			for (int i = 0; i < ZipArchive.CrcTable.Length; i++)
			{
				uint num = (uint)i;
				for (int j = 0; j < 8; j++)
				{
					num = (((num & 1U) == 0U) ? (num >> 1) : (3988292384U ^ num >> 1));
				}
				ZipArchive.CrcTable[i] = num;
			}
		}

		// Token: 0x06001F45 RID: 8005 RVA: 0x0011CC56 File Offset: 0x0011AE56
		public static ZipArchive Create(Stream stream, bool keepStreamOpen = false)
		{
			return new ZipArchive
			{
				Comment = string.Empty,
				ZipFileStream = stream,
				ReadOnly = false,
				KeepStreamOpen = keepStreamOpen
			};
		}

		// Token: 0x06001F46 RID: 8006 RVA: 0x0011CC80 File Offset: 0x0011AE80
		public static ZipArchive Open(Stream stream, bool keepStreamOpen = false)
		{
			ZipArchive zipArchive = new ZipArchive();
			zipArchive.ZipFileStream = stream;
			zipArchive.ReadOnly = true;
			zipArchive.KeepStreamOpen = keepStreamOpen;
			if (zipArchive.ReadFileInfo())
			{
				return zipArchive;
			}
			throw new InvalidDataException();
		}

		// Token: 0x06001F47 RID: 8007 RVA: 0x0011CCB8 File Offset: 0x0011AEB8
		public void AddStream(string filenameInZip, Stream source)
		{
			if (this.ReadOnly)
			{
				throw new InvalidOperationException("Writing is not allowed");
			}
			ZipArchiveEntry zipArchiveEntry = new ZipArchiveEntry();
			zipArchiveEntry.Method = ZipArchive.Compression.Deflate;
			zipArchiveEntry.FilenameInZip = this.NormalizedFilename(filenameInZip);
			zipArchiveEntry.Comment = string.Empty;
			zipArchiveEntry.Crc32 = 0U;
			zipArchiveEntry.HeaderOffset = (uint)this.ZipFileStream.Position;
			zipArchiveEntry.ModifyTime = DateTime.Now;
			this.WriteLocalHeader(zipArchiveEntry);
			zipArchiveEntry.FileOffset = (uint)this.ZipFileStream.Position;
			this.Store(zipArchiveEntry, source);
			this.UpdateCrcAndSizes(zipArchiveEntry);
			this.Files.Add(zipArchiveEntry);
		}

		// Token: 0x06001F48 RID: 8008 RVA: 0x0011CD58 File Offset: 0x0011AF58
		public void Close()
		{
			if (!this.ReadOnly)
			{
				uint offset = (uint)this.ZipFileStream.Position;
				uint num = 0U;
				if (this.CentralDirImage != null)
				{
					this.ZipFileStream.Write(this.CentralDirImage, 0, this.CentralDirImage.Length);
				}
				for (int i = 0; i < this.Files.Count; i++)
				{
					long position = this.ZipFileStream.Position;
					this.WriteCentralDirRecord(this.Files[i]);
					num += (uint)((int)(this.ZipFileStream.Position - position));
				}
				if (this.CentralDirImage != null)
				{
					this.WriteEndRecord(num + (uint)this.CentralDirImage.Length, offset);
				}
				else
				{
					this.WriteEndRecord(num, offset);
				}
			}
			if (this.ZipFileStream != null && !this.KeepStreamOpen)
			{
				this.ZipFileStream.Flush();
				this.ZipFileStream.Dispose();
			}
			this.ZipFileStream = null;
		}

		// Token: 0x06001F49 RID: 8009 RVA: 0x0011CE38 File Offset: 0x0011B038
		private static bool IsUTF8Bytes(byte[] data, int start, int count)
		{
			int charByteCounter = 1;
			int end = start + count;
			for (int i = start; i < end; i++)
			{
				byte curByte = data[i];
				if (charByteCounter == 1)
				{
					if (curByte >= 128)
					{
						while (((curByte = (byte)(curByte << 1)) & 128) != 0)
						{
							charByteCounter++;
						}
						if (charByteCounter == 1 || charByteCounter > 6)
						{
							return false;
						}
					}
				}
				else
				{
					if ((curByte & 192) != 128)
					{
						return false;
					}
					charByteCounter--;
				}
			}
			if (charByteCounter > 1)
			{
				throw new Exception("非预期的byte格式");
			}
			return true;
		}

		// Token: 0x06001F4A RID: 8010 RVA: 0x0011CEAC File Offset: 0x0011B0AC
		public List<ZipArchiveEntry> ReadCentralDir()
		{
			if (this.CentralDirImage == null)
			{
				throw new InvalidOperationException("Central directory currently does not exist");
			}
			List<ZipArchiveEntry> list = new List<ZipArchiveEntry>();
			int i = 0;
			while (i < this.CentralDirImage.Length && BitConverter.ToUInt32(this.CentralDirImage, i) == 33639248U)
			{
				ushort method = BitConverter.ToUInt16(this.CentralDirImage, i + 10);
				uint dt = BitConverter.ToUInt32(this.CentralDirImage, i + 12);
				uint crc = BitConverter.ToUInt32(this.CentralDirImage, i + 16);
				uint compressedSize = BitConverter.ToUInt32(this.CentralDirImage, i + 20);
				uint fileSize = BitConverter.ToUInt32(this.CentralDirImage, i + 24);
				ushort num = BitConverter.ToUInt16(this.CentralDirImage, i + 28);
				ushort num2 = BitConverter.ToUInt16(this.CentralDirImage, i + 30);
				ushort num3 = BitConverter.ToUInt16(this.CentralDirImage, i + 32);
				uint headerOffset = BitConverter.ToUInt32(this.CentralDirImage, i + 42);
				uint headerSize = (uint)(46 + num + num2 + num3);
				Encoding uTF = Encoding.UTF8;
				ZipArchiveEntry zipArchiveEntry = new ZipArchiveEntry();
				zipArchiveEntry.Method = (ZipArchive.Compression)method;
				zipArchiveEntry.FilenameInZip = this.NormalizedFilename(uTF.GetString(this.CentralDirImage, i + 46, (int)num));
				zipArchiveEntry.IsFilenameUtf8 = ZipArchive.IsUTF8Bytes(this.CentralDirImage, i + 46, (int)num);
				zipArchiveEntry.FileOffset = this.GetFileOffset(headerOffset);
				zipArchiveEntry.FileSize = fileSize;
				zipArchiveEntry.CompressedSize = compressedSize;
				zipArchiveEntry.HeaderOffset = headerOffset;
				zipArchiveEntry.HeaderSize = headerSize;
				zipArchiveEntry.Crc32 = crc;
				zipArchiveEntry.ModifyTime = this.DosTimeToDateTime(dt);
				if (num3 > 0)
				{
					zipArchiveEntry.Comment = uTF.GetString(this.CentralDirImage, i + 46 + (int)num + (int)num2, (int)num3);
				}
				list.Add(zipArchiveEntry);
				i += (int)(46 + num + num2 + num3);
			}
			return list;
		}

		// Token: 0x06001F4B RID: 8011 RVA: 0x0011D078 File Offset: 0x0011B278
		public void ExtractFile(ZipArchiveEntry zfe, Stream stream)
		{
			if (!stream.CanWrite)
			{
				throw new InvalidOperationException("Stream cannot be written");
			}
			byte[] array = new byte[4];
			this.ZipFileStream.Seek((long)((ulong)zfe.HeaderOffset), SeekOrigin.Begin);
			this.ZipFileStream.Read(array, 0, 4);
			if (BitConverter.ToUInt32(array, 0) != 67324752U)
			{
				throw new InvalidOperationException("Unsupported zip archive.");
			}
			Stream stream2;
			if (zfe.Method == ZipArchive.Compression.Store)
			{
				stream2 = this.ZipFileStream;
			}
			else
			{
				if (zfe.Method != ZipArchive.Compression.Deflate)
				{
					throw new InvalidOperationException("Unsupported zip archive.");
				}
				stream2 = new DeflateStream(this.ZipFileStream, CompressionMode.Decompress, true);
			}
			byte[] array2 = new byte[16384];
			this.ZipFileStream.Seek((long)((ulong)zfe.FileOffset), SeekOrigin.Begin);
			int num2;
			for (uint num = zfe.FileSize; num != 0U; num -= (uint)num2)
			{
				num2 = stream2.Read(array2, 0, (int)Math.Min((long)((ulong)num), (long)array2.Length));
				stream.Write(array2, 0, num2);
			}
			stream.Flush();
			if (zfe.Method == ZipArchive.Compression.Deflate)
			{
				stream2.Dispose();
			}
		}

		// Token: 0x06001F4C RID: 8012 RVA: 0x0011D174 File Offset: 0x0011B374
		public uint GetFileOffset(uint _headerOffset)
		{
			byte[] array = new byte[2];
			this.ZipFileStream.Seek((long)((ulong)(_headerOffset + 26U)), SeekOrigin.Begin);
			this.ZipFileStream.Read(array, 0, 2);
			ushort num = BitConverter.ToUInt16(array, 0);
			this.ZipFileStream.Read(array, 0, 2);
			ushort num2 = BitConverter.ToUInt16(array, 0);
			return (uint)((long)(30 + num + num2) + (long)((ulong)_headerOffset));
		}

		// Token: 0x06001F4D RID: 8013 RVA: 0x0011D1D4 File Offset: 0x0011B3D4
		public void WriteLocalHeader(ZipArchiveEntry _zfe)
		{
			long position = this.ZipFileStream.Position;
			byte[] bytes = Encoding.UTF8.GetBytes(_zfe.FilenameInZip);
			this.ZipFileStream.Write(new byte[]
			{
				80,
				75,
				3,
				4,
				20,
				0
			}, 0, 6);
			this.ZipFileStream.Write(BitConverter.GetBytes(_zfe.EncodeUTF8 ? 2048 : 0), 0, 2);
			this.ZipFileStream.Write(BitConverter.GetBytes((ushort)_zfe.Method), 0, 2);
			this.ZipFileStream.Write(BitConverter.GetBytes(this.DateTimeToDosTime(_zfe.ModifyTime)), 0, 4);
			this.ZipFileStream.Write(new byte[12], 0, 12);
			this.ZipFileStream.Write(BitConverter.GetBytes((ushort)bytes.Length), 0, 2);
			this.ZipFileStream.Write(BitConverter.GetBytes(0), 0, 2);
			this.ZipFileStream.Write(bytes, 0, bytes.Length);
			_zfe.HeaderSize = (uint)(this.ZipFileStream.Position - position);
		}

		// Token: 0x06001F4E RID: 8014 RVA: 0x0011D2D8 File Offset: 0x0011B4D8
		public void WriteCentralDirRecord(ZipArchiveEntry _zfe)
		{
			Encoding uTF = Encoding.UTF8;
			byte[] bytes = uTF.GetBytes(_zfe.FilenameInZip);
			byte[] bytes2 = uTF.GetBytes(_zfe.Comment);
			this.ZipFileStream.Write(new byte[]
			{
				80,
				75,
				1,
				2,
				23,
				11,
				20,
				0
			}, 0, 8);
			this.ZipFileStream.Write(BitConverter.GetBytes(_zfe.EncodeUTF8 ? 2048 : 0), 0, 2);
			this.ZipFileStream.Write(BitConverter.GetBytes((ushort)_zfe.Method), 0, 2);
			this.ZipFileStream.Write(BitConverter.GetBytes(this.DateTimeToDosTime(_zfe.ModifyTime)), 0, 4);
			this.ZipFileStream.Write(BitConverter.GetBytes(_zfe.Crc32), 0, 4);
			this.ZipFileStream.Write(BitConverter.GetBytes(_zfe.CompressedSize), 0, 4);
			this.ZipFileStream.Write(BitConverter.GetBytes(_zfe.FileSize), 0, 4);
			this.ZipFileStream.Write(BitConverter.GetBytes((ushort)bytes.Length), 0, 2);
			this.ZipFileStream.Write(BitConverter.GetBytes(0), 0, 2);
			this.ZipFileStream.Write(BitConverter.GetBytes((ushort)bytes2.Length), 0, 2);
			this.ZipFileStream.Write(BitConverter.GetBytes(0), 0, 2);
			this.ZipFileStream.Write(BitConverter.GetBytes(0), 0, 2);
			this.ZipFileStream.Write(BitConverter.GetBytes(0), 0, 2);
			this.ZipFileStream.Write(BitConverter.GetBytes(33024), 0, 2);
			this.ZipFileStream.Write(BitConverter.GetBytes(_zfe.HeaderOffset), 0, 4);
			this.ZipFileStream.Write(bytes, 0, bytes.Length);
			this.ZipFileStream.Write(bytes2, 0, bytes2.Length);
		}

		// Token: 0x06001F4F RID: 8015 RVA: 0x0011D48C File Offset: 0x0011B68C
		public void WriteEndRecord(uint _size, uint _offset)
		{
			byte[] bytes = Encoding.UTF8.GetBytes(this.Comment);
			this.ZipFileStream.Write(new byte[]
			{
				80,
				75,
				5,
				6,
				0,
				0,
				0,
				0
			}, 0, 8);
			this.ZipFileStream.Write(BitConverter.GetBytes((int)((ushort)this.Files.Count + this.ExistingFiles)), 0, 2);
			this.ZipFileStream.Write(BitConverter.GetBytes((int)((ushort)this.Files.Count + this.ExistingFiles)), 0, 2);
			this.ZipFileStream.Write(BitConverter.GetBytes(_size), 0, 4);
			this.ZipFileStream.Write(BitConverter.GetBytes(_offset), 0, 4);
			this.ZipFileStream.Write(BitConverter.GetBytes((ushort)bytes.Length), 0, 2);
			this.ZipFileStream.Write(bytes, 0, bytes.Length);
		}

		// Token: 0x06001F50 RID: 8016 RVA: 0x0011D560 File Offset: 0x0011B760
		public void Store(ZipArchiveEntry _zfe, Stream _source)
		{
			byte[] array = new byte[16384];
			uint num = 0U;
			long position = this.ZipFileStream.Position;
			long position2 = _source.Position;
			Stream stream = (_zfe.Method != ZipArchive.Compression.Store) ? new DeflateStream(this.ZipFileStream, CompressionMode.Compress, true) : this.ZipFileStream;
			_zfe.Crc32 = uint.MaxValue;
			int num2;
			do
			{
				num2 = _source.Read(array, 0, array.Length);
				num += (uint)num2;
				if (num2 > 0)
				{
					stream.Write(array, 0, num2);
					uint num3 = 0U;
					while ((ulong)num3 < (ulong)((long)num2))
					{
						_zfe.Crc32 = (ZipArchive.CrcTable[(int)((_zfe.Crc32 ^ (uint)array[(int)num3]) & 255U)] ^ _zfe.Crc32 >> 8);
						num3 += 1U;
					}
				}
			}
			while (num2 == array.Length);
			stream.Flush();
			if (_zfe.Method == ZipArchive.Compression.Deflate)
			{
				stream.Dispose();
			}
			_zfe.Crc32 ^= uint.MaxValue;
			_zfe.FileSize = num;
			_zfe.CompressedSize = (uint)(this.ZipFileStream.Position - position);
			if (_zfe.Method == ZipArchive.Compression.Deflate && !this.ForceDeflating && _source.CanSeek && _zfe.CompressedSize > _zfe.FileSize)
			{
				_zfe.Method = ZipArchive.Compression.Store;
				this.ZipFileStream.Position = position;
				this.ZipFileStream.SetLength(position);
				_source.Position = position2;
				this.Store(_zfe, _source);
			}
		}

		// Token: 0x06001F51 RID: 8017 RVA: 0x0011D6AC File Offset: 0x0011B8AC
		public uint DateTimeToDosTime(DateTime _dt)
		{
			return (uint)(_dt.Second / 2 | _dt.Minute << 5 | _dt.Hour << 11 | _dt.Day << 16 | _dt.Month << 21 | _dt.Year - 1980 << 25);
		}

		// Token: 0x06001F52 RID: 8018 RVA: 0x0011D6FE File Offset: 0x0011B8FE
		public DateTime DosTimeToDateTime(uint _dt)
		{
			return new DateTime((int)((_dt >> 25) + 1980U), (int)(_dt >> 21 & 15U), (int)(_dt >> 16 & 31U), (int)(_dt >> 11 & 31U), (int)(_dt >> 5 & 63U), (int)((_dt & 31U) * 2U));
		}

		// Token: 0x06001F53 RID: 8019 RVA: 0x0011D730 File Offset: 0x0011B930
		public void UpdateCrcAndSizes(ZipArchiveEntry _zfe)
		{
			long position = this.ZipFileStream.Position;
			this.ZipFileStream.Position = (long)((ulong)(_zfe.HeaderOffset + 8U));
			this.ZipFileStream.Write(BitConverter.GetBytes((ushort)_zfe.Method), 0, 2);
			this.ZipFileStream.Position = (long)((ulong)(_zfe.HeaderOffset + 14U));
			this.ZipFileStream.Write(BitConverter.GetBytes(_zfe.Crc32), 0, 4);
			this.ZipFileStream.Write(BitConverter.GetBytes(_zfe.CompressedSize), 0, 4);
			this.ZipFileStream.Write(BitConverter.GetBytes(_zfe.FileSize), 0, 4);
			this.ZipFileStream.Position = position;
		}

		// Token: 0x06001F54 RID: 8020 RVA: 0x0011D7E0 File Offset: 0x0011B9E0
		public string NormalizedFilename(string _filename)
		{
			string text = _filename.Replace('\\', '/');
			int num = text.IndexOf(':');
			if (num >= 0)
			{
				text = text.Remove(0, num + 1);
			}
			return text.Trim(new char[]
			{
				'/'
			});
		}

		// Token: 0x06001F55 RID: 8021 RVA: 0x0011D824 File Offset: 0x0011BA24
		public bool ReadFileInfo()
		{
			if (this.ZipFileStream.Length < 22L)
			{
				return false;
			}
			try
			{
				this.ZipFileStream.Seek(-17L, SeekOrigin.End);
				BinaryReader binaryReader = new BinaryReader(this.ZipFileStream);
				for (;;)
				{
					this.ZipFileStream.Seek(-5L, SeekOrigin.Current);
					if (binaryReader.ReadUInt32() == 101010256U)
					{
						break;
					}
					if (this.ZipFileStream.Position <= 0L)
					{
						goto Block_6;
					}
				}
				this.ZipFileStream.Seek(6L, SeekOrigin.Current);
				ushort existingFiles = binaryReader.ReadUInt16();
				int num = binaryReader.ReadInt32();
				uint num2 = binaryReader.ReadUInt32();
				ushort num3 = binaryReader.ReadUInt16();
				if (this.ZipFileStream.Position + (long)((ulong)num3) != this.ZipFileStream.Length)
				{
					return false;
				}
				this.ExistingFiles = existingFiles;
				this.CentralDirImage = new byte[num];
				this.ZipFileStream.Seek((long)((ulong)num2), SeekOrigin.Begin);
				this.ZipFileStream.Read(this.CentralDirImage, 0, num);
				this.ZipFileStream.Seek((long)((ulong)num2), SeekOrigin.Begin);
				return true;
				Block_6:;
			}
			catch
			{
			}
			return false;
		}

		// Token: 0x06001F56 RID: 8022 RVA: 0x0011D944 File Offset: 0x0011BB44
		public void Dispose()
		{
			this.Close();
		}

		// Token: 0x040015DF RID: 5599
		public bool ForceDeflating;

		// Token: 0x040015E0 RID: 5600
		public bool KeepStreamOpen;

		// Token: 0x040015E1 RID: 5601
		public List<ZipArchiveEntry> Files = new List<ZipArchiveEntry>();

		// Token: 0x040015E2 RID: 5602
		public Stream ZipFileStream;

		// Token: 0x040015E3 RID: 5603
		public string Comment = "";

		// Token: 0x040015E4 RID: 5604
		public byte[] CentralDirImage;

		// Token: 0x040015E5 RID: 5605
		public ushort ExistingFiles;

		// Token: 0x040015E6 RID: 5606
		public bool ReadOnly;

		// Token: 0x040015E7 RID: 5607
		public static uint[] CrcTable = new uint[256];

		// Token: 0x02000704 RID: 1796
		public enum Compression : ushort
		{
			// Token: 0x0400238D RID: 9101
			Store,
			// Token: 0x0400238E RID: 9102
			Deflate = 8
		}
	}
}
