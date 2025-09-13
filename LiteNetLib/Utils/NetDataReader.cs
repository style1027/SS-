using System;
using System.Net;
using System.Text;

namespace LiteNetLib.Utils
{
	// Token: 0x0200002E RID: 46
	public class NetDataReader
	{
		// Token: 0x17000023 RID: 35
		// (get) Token: 0x0600014D RID: 333 RVA: 0x00009D5C File Offset: 0x00007F5C
		public byte[] RawData
		{
			get
			{
				return this._data;
			}
		}

		// Token: 0x17000024 RID: 36
		// (get) Token: 0x0600014E RID: 334 RVA: 0x00009D74 File Offset: 0x00007F74
		public int RawDataSize
		{
			get
			{
				return this._dataSize;
			}
		}

		// Token: 0x17000025 RID: 37
		// (get) Token: 0x0600014F RID: 335 RVA: 0x00009D8C File Offset: 0x00007F8C
		public int UserDataOffset
		{
			get
			{
				return this._offset;
			}
		}

		// Token: 0x17000026 RID: 38
		// (get) Token: 0x06000150 RID: 336 RVA: 0x00009DA4 File Offset: 0x00007FA4
		public int UserDataSize
		{
			get
			{
				return this._dataSize - this._offset;
			}
		}

		// Token: 0x17000027 RID: 39
		// (get) Token: 0x06000151 RID: 337 RVA: 0x00009DC4 File Offset: 0x00007FC4
		public bool IsNull
		{
			get
			{
				return this._data == null;
			}
		}

		// Token: 0x17000028 RID: 40
		// (get) Token: 0x06000152 RID: 338 RVA: 0x00009DE0 File Offset: 0x00007FE0
		public int Position
		{
			get
			{
				return this._position;
			}
		}

		// Token: 0x17000029 RID: 41
		// (get) Token: 0x06000153 RID: 339 RVA: 0x00009DF8 File Offset: 0x00007FF8
		public bool EndOfData
		{
			get
			{
				return this._position == this._dataSize;
			}
		}

		// Token: 0x1700002A RID: 42
		// (get) Token: 0x06000154 RID: 340 RVA: 0x00009E18 File Offset: 0x00008018
		public int AvailableBytes
		{
			get
			{
				return this._dataSize - this._position;
			}
		}

		// Token: 0x06000155 RID: 341 RVA: 0x00009E37 File Offset: 0x00008037
		public void SkipBytes(int count)
		{
			this._position += count;
		}

		// Token: 0x06000156 RID: 342 RVA: 0x00009E48 File Offset: 0x00008048
		public void SetSource(NetDataWriter dataWriter)
		{
			this._data = dataWriter.Data;
			this._position = 0;
			this._offset = 0;
			this._dataSize = dataWriter.Length;
		}

		// Token: 0x06000157 RID: 343 RVA: 0x00009E71 File Offset: 0x00008071
		public void SetSource(byte[] source)
		{
			this._data = source;
			this._position = 0;
			this._offset = 0;
			this._dataSize = source.Length;
		}

		// Token: 0x06000158 RID: 344 RVA: 0x00009E92 File Offset: 0x00008092
		public void SetSource(byte[] source, int offset)
		{
			this._data = source;
			this._position = offset;
			this._offset = offset;
			this._dataSize = source.Length;
		}

		// Token: 0x06000159 RID: 345 RVA: 0x00009EB3 File Offset: 0x000080B3
		public void SetSource(byte[] source, int offset, int maxSize)
		{
			this._data = source;
			this._position = offset;
			this._offset = offset;
			this._dataSize = maxSize;
		}

		// Token: 0x0600015A RID: 346 RVA: 0x00009ED2 File Offset: 0x000080D2
		public NetDataReader()
		{
		}

		// Token: 0x0600015B RID: 347 RVA: 0x00009EDC File Offset: 0x000080DC
		public NetDataReader(NetDataWriter writer)
		{
			this.SetSource(writer);
		}

		// Token: 0x0600015C RID: 348 RVA: 0x00009EEE File Offset: 0x000080EE
		public NetDataReader(byte[] source)
		{
			this.SetSource(source);
		}

		// Token: 0x0600015D RID: 349 RVA: 0x00009F00 File Offset: 0x00008100
		public NetDataReader(byte[] source, int offset)
		{
			this.SetSource(source, offset);
		}

		// Token: 0x0600015E RID: 350 RVA: 0x00009F13 File Offset: 0x00008113
		public NetDataReader(byte[] source, int offset, int maxSize)
		{
			this.SetSource(source, offset, maxSize);
		}

		// Token: 0x0600015F RID: 351 RVA: 0x00009F28 File Offset: 0x00008128
		public IPEndPoint GetNetEndPoint()
		{
			string host = this.GetString(1000);
			int port = this.GetInt();
			return NetUtils.MakeEndPoint(host, port);
		}

		// Token: 0x06000160 RID: 352 RVA: 0x00009F54 File Offset: 0x00008154
		public byte GetByte()
		{
			byte res = this._data[this._position];
			this._position++;
			return res;
		}

		// Token: 0x06000161 RID: 353 RVA: 0x00009F84 File Offset: 0x00008184
		public sbyte GetSByte()
		{
			sbyte b = (sbyte)this._data[this._position];
			this._position++;
			return b;
		}

		// Token: 0x06000162 RID: 354 RVA: 0x00009FB4 File Offset: 0x000081B4
		public bool[] GetBoolArray()
		{
			ushort size = BitConverter.ToUInt16(this._data, this._position);
			this._position += 2;
			bool[] arr = new bool[(int)size];
			Buffer.BlockCopy(this._data, this._position, arr, 0, (int)size);
			this._position += (int)size;
			return arr;
		}

		// Token: 0x06000163 RID: 355 RVA: 0x0000A014 File Offset: 0x00008214
		public ushort[] GetUShortArray()
		{
			ushort size = BitConverter.ToUInt16(this._data, this._position);
			this._position += 2;
			ushort[] arr = new ushort[(int)size];
			Buffer.BlockCopy(this._data, this._position, arr, 0, (int)(size * 2));
			this._position += (int)(size * 2);
			return arr;
		}

		// Token: 0x06000164 RID: 356 RVA: 0x0000A078 File Offset: 0x00008278
		public short[] GetShortArray()
		{
			ushort size = BitConverter.ToUInt16(this._data, this._position);
			this._position += 2;
			short[] arr = new short[(int)size];
			Buffer.BlockCopy(this._data, this._position, arr, 0, (int)(size * 2));
			this._position += (int)(size * 2);
			return arr;
		}

		// Token: 0x06000165 RID: 357 RVA: 0x0000A0DC File Offset: 0x000082DC
		public long[] GetLongArray()
		{
			ushort size = BitConverter.ToUInt16(this._data, this._position);
			this._position += 2;
			long[] arr = new long[(int)size];
			Buffer.BlockCopy(this._data, this._position, arr, 0, (int)(size * 8));
			this._position += (int)(size * 8);
			return arr;
		}

		// Token: 0x06000166 RID: 358 RVA: 0x0000A140 File Offset: 0x00008340
		public ulong[] GetULongArray()
		{
			ushort size = BitConverter.ToUInt16(this._data, this._position);
			this._position += 2;
			ulong[] arr = new ulong[(int)size];
			Buffer.BlockCopy(this._data, this._position, arr, 0, (int)(size * 8));
			this._position += (int)(size * 8);
			return arr;
		}

		// Token: 0x06000167 RID: 359 RVA: 0x0000A1A4 File Offset: 0x000083A4
		public int[] GetIntArray()
		{
			ushort size = BitConverter.ToUInt16(this._data, this._position);
			this._position += 2;
			int[] arr = new int[(int)size];
			Buffer.BlockCopy(this._data, this._position, arr, 0, (int)(size * 4));
			this._position += (int)(size * 4);
			return arr;
		}

		// Token: 0x06000168 RID: 360 RVA: 0x0000A208 File Offset: 0x00008408
		public uint[] GetUIntArray()
		{
			ushort size = BitConverter.ToUInt16(this._data, this._position);
			this._position += 2;
			uint[] arr = new uint[(int)size];
			Buffer.BlockCopy(this._data, this._position, arr, 0, (int)(size * 4));
			this._position += (int)(size * 4);
			return arr;
		}

		// Token: 0x06000169 RID: 361 RVA: 0x0000A26C File Offset: 0x0000846C
		public float[] GetFloatArray()
		{
			ushort size = BitConverter.ToUInt16(this._data, this._position);
			this._position += 2;
			float[] arr = new float[(int)size];
			Buffer.BlockCopy(this._data, this._position, arr, 0, (int)(size * 4));
			this._position += (int)(size * 4);
			return arr;
		}

		// Token: 0x0600016A RID: 362 RVA: 0x0000A2D0 File Offset: 0x000084D0
		public double[] GetDoubleArray()
		{
			ushort size = BitConverter.ToUInt16(this._data, this._position);
			this._position += 2;
			double[] arr = new double[(int)size];
			Buffer.BlockCopy(this._data, this._position, arr, 0, (int)(size * 8));
			this._position += (int)(size * 8);
			return arr;
		}

		// Token: 0x0600016B RID: 363 RVA: 0x0000A334 File Offset: 0x00008534
		public string[] GetStringArray()
		{
			ushort size = BitConverter.ToUInt16(this._data, this._position);
			this._position += 2;
			string[] arr = new string[(int)size];
			for (int i = 0; i < (int)size; i++)
			{
				arr[i] = this.GetString();
			}
			return arr;
		}

		// Token: 0x0600016C RID: 364 RVA: 0x0000A38C File Offset: 0x0000858C
		public string[] GetStringArray(int maxStringLength)
		{
			ushort size = BitConverter.ToUInt16(this._data, this._position);
			this._position += 2;
			string[] arr = new string[(int)size];
			for (int i = 0; i < (int)size; i++)
			{
				arr[i] = this.GetString(maxStringLength);
			}
			return arr;
		}

		// Token: 0x0600016D RID: 365 RVA: 0x0000A3E4 File Offset: 0x000085E4
		public bool GetBool()
		{
			bool res = this._data[this._position] > 0;
			this._position++;
			return res;
		}

		// Token: 0x0600016E RID: 366 RVA: 0x0000A418 File Offset: 0x00008618
		public char GetChar()
		{
			char result = BitConverter.ToChar(this._data, this._position);
			this._position += 2;
			return result;
		}

		// Token: 0x0600016F RID: 367 RVA: 0x0000A44C File Offset: 0x0000864C
		public ushort GetUShort()
		{
			ushort result = BitConverter.ToUInt16(this._data, this._position);
			this._position += 2;
			return result;
		}

		// Token: 0x06000170 RID: 368 RVA: 0x0000A480 File Offset: 0x00008680
		public short GetShort()
		{
			short result = BitConverter.ToInt16(this._data, this._position);
			this._position += 2;
			return result;
		}

		// Token: 0x06000171 RID: 369 RVA: 0x0000A4B4 File Offset: 0x000086B4
		public long GetLong()
		{
			long result = BitConverter.ToInt64(this._data, this._position);
			this._position += 8;
			return result;
		}

		// Token: 0x06000172 RID: 370 RVA: 0x0000A4E8 File Offset: 0x000086E8
		public ulong GetULong()
		{
			ulong result = BitConverter.ToUInt64(this._data, this._position);
			this._position += 8;
			return result;
		}

		// Token: 0x06000173 RID: 371 RVA: 0x0000A51C File Offset: 0x0000871C
		public int GetInt()
		{
			int result = BitConverter.ToInt32(this._data, this._position);
			this._position += 4;
			return result;
		}

		// Token: 0x06000174 RID: 372 RVA: 0x0000A550 File Offset: 0x00008750
		public uint GetUInt()
		{
			uint result = BitConverter.ToUInt32(this._data, this._position);
			this._position += 4;
			return result;
		}

		// Token: 0x06000175 RID: 373 RVA: 0x0000A584 File Offset: 0x00008784
		public float GetFloat()
		{
			float result = BitConverter.ToSingle(this._data, this._position);
			this._position += 4;
			return result;
		}

		// Token: 0x06000176 RID: 374 RVA: 0x0000A5B8 File Offset: 0x000087B8
		public double GetDouble()
		{
			double result = BitConverter.ToDouble(this._data, this._position);
			this._position += 8;
			return result;
		}

		// Token: 0x06000177 RID: 375 RVA: 0x0000A5EC File Offset: 0x000087EC
		public string GetString(int maxLength)
		{
			int bytesCount = this.GetInt();
			bool flag = bytesCount <= 0 || bytesCount > maxLength * 2;
			string result2;
			if (flag)
			{
				result2 = string.Empty;
			}
			else
			{
				int charCount = Encoding.UTF8.GetCharCount(this._data, this._position, bytesCount);
				bool flag2 = charCount > maxLength;
				if (flag2)
				{
					result2 = string.Empty;
				}
				else
				{
					string result = Encoding.UTF8.GetString(this._data, this._position, bytesCount);
					this._position += bytesCount;
					result2 = result;
				}
			}
			return result2;
		}

		// Token: 0x06000178 RID: 376 RVA: 0x0000A678 File Offset: 0x00008878
		public string GetString()
		{
			int bytesCount = this.GetInt();
			bool flag = bytesCount <= 0;
			string result2;
			if (flag)
			{
				result2 = string.Empty;
			}
			else
			{
				string result = Encoding.UTF8.GetString(this._data, this._position, bytesCount);
				this._position += bytesCount;
				result2 = result;
			}
			return result2;
		}

		// Token: 0x06000179 RID: 377 RVA: 0x0000A6CC File Offset: 0x000088CC
		public ArraySegment<byte> GetRemainingBytesSegment()
		{
			ArraySegment<byte> segment = new ArraySegment<byte>(this._data, this._position, this.AvailableBytes);
			this._position = this._data.Length;
			return segment;
		}

		// Token: 0x0600017A RID: 378 RVA: 0x0000A708 File Offset: 0x00008908
		public T Get<T>() where T : INetSerializable, new()
		{
			T obj = Activator.CreateInstance<T>();
			obj.Deserialize(this);
			return obj;
		}

		// Token: 0x0600017B RID: 379 RVA: 0x0000A730 File Offset: 0x00008930
		public byte[] GetRemainingBytes()
		{
			byte[] outgoingData = new byte[this.AvailableBytes];
			Buffer.BlockCopy(this._data, this._position, outgoingData, 0, this.AvailableBytes);
			this._position = this._data.Length;
			return outgoingData;
		}

		// Token: 0x0600017C RID: 380 RVA: 0x0000A777 File Offset: 0x00008977
		public void GetBytes(byte[] destination, int start, int count)
		{
			Buffer.BlockCopy(this._data, this._position, destination, start, count);
			this._position += count;
		}

		// Token: 0x0600017D RID: 381 RVA: 0x0000A79D File Offset: 0x0000899D
		public void GetBytes(byte[] destination, int count)
		{
			Buffer.BlockCopy(this._data, this._position, destination, 0, count);
			this._position += count;
		}

		// Token: 0x0600017E RID: 382 RVA: 0x0000A7C4 File Offset: 0x000089C4
		public sbyte[] GetSBytesWithLength()
		{
			int length = this.GetInt();
			sbyte[] outgoingData = new sbyte[length];
			Buffer.BlockCopy(this._data, this._position, outgoingData, 0, length);
			this._position += length;
			return outgoingData;
		}

		// Token: 0x0600017F RID: 383 RVA: 0x0000A808 File Offset: 0x00008A08
		public byte[] GetBytesWithLength()
		{
			int length = this.GetInt();
			byte[] outgoingData = new byte[length];
			Buffer.BlockCopy(this._data, this._position, outgoingData, 0, length);
			this._position += length;
			return outgoingData;
		}

		// Token: 0x06000180 RID: 384 RVA: 0x0000A84C File Offset: 0x00008A4C
		public byte PeekByte()
		{
			return this._data[this._position];
		}

		// Token: 0x06000181 RID: 385 RVA: 0x0000A86C File Offset: 0x00008A6C
		public sbyte PeekSByte()
		{
			return (sbyte)this._data[this._position];
		}

		// Token: 0x06000182 RID: 386 RVA: 0x0000A88C File Offset: 0x00008A8C
		public bool PeekBool()
		{
			return this._data[this._position] > 0;
		}

		// Token: 0x06000183 RID: 387 RVA: 0x0000A8B0 File Offset: 0x00008AB0
		public char PeekChar()
		{
			return BitConverter.ToChar(this._data, this._position);
		}

		// Token: 0x06000184 RID: 388 RVA: 0x0000A8D4 File Offset: 0x00008AD4
		public ushort PeekUShort()
		{
			return BitConverter.ToUInt16(this._data, this._position);
		}

		// Token: 0x06000185 RID: 389 RVA: 0x0000A8F8 File Offset: 0x00008AF8
		public short PeekShort()
		{
			return BitConverter.ToInt16(this._data, this._position);
		}

		// Token: 0x06000186 RID: 390 RVA: 0x0000A91C File Offset: 0x00008B1C
		public long PeekLong()
		{
			return BitConverter.ToInt64(this._data, this._position);
		}

		// Token: 0x06000187 RID: 391 RVA: 0x0000A940 File Offset: 0x00008B40
		public ulong PeekULong()
		{
			return BitConverter.ToUInt64(this._data, this._position);
		}

		// Token: 0x06000188 RID: 392 RVA: 0x0000A964 File Offset: 0x00008B64
		public int PeekInt()
		{
			return BitConverter.ToInt32(this._data, this._position);
		}

		// Token: 0x06000189 RID: 393 RVA: 0x0000A988 File Offset: 0x00008B88
		public uint PeekUInt()
		{
			return BitConverter.ToUInt32(this._data, this._position);
		}

		// Token: 0x0600018A RID: 394 RVA: 0x0000A9AC File Offset: 0x00008BAC
		public float PeekFloat()
		{
			return BitConverter.ToSingle(this._data, this._position);
		}

		// Token: 0x0600018B RID: 395 RVA: 0x0000A9D0 File Offset: 0x00008BD0
		public double PeekDouble()
		{
			return BitConverter.ToDouble(this._data, this._position);
		}

		// Token: 0x0600018C RID: 396 RVA: 0x0000A9F4 File Offset: 0x00008BF4
		public string PeekString(int maxLength)
		{
			int bytesCount = BitConverter.ToInt32(this._data, this._position);
			bool flag = bytesCount <= 0 || bytesCount > maxLength * 2;
			string result2;
			if (flag)
			{
				result2 = string.Empty;
			}
			else
			{
				int charCount = Encoding.UTF8.GetCharCount(this._data, this._position + 4, bytesCount);
				bool flag2 = charCount > maxLength;
				if (flag2)
				{
					result2 = string.Empty;
				}
				else
				{
					string result = Encoding.UTF8.GetString(this._data, this._position + 4, bytesCount);
					result2 = result;
				}
			}
			return result2;
		}

		// Token: 0x0600018D RID: 397 RVA: 0x0000AA80 File Offset: 0x00008C80
		public string PeekString()
		{
			int bytesCount = BitConverter.ToInt32(this._data, this._position);
			bool flag = bytesCount <= 0;
			string result2;
			if (flag)
			{
				result2 = string.Empty;
			}
			else
			{
				string result = Encoding.UTF8.GetString(this._data, this._position + 4, bytesCount);
				result2 = result;
			}
			return result2;
		}

		// Token: 0x0600018E RID: 398 RVA: 0x0000AAD4 File Offset: 0x00008CD4
		public bool TryGetByte(out byte result)
		{
			bool flag = this.AvailableBytes >= 1;
			bool result2;
			if (flag)
			{
				result = this.GetByte();
				result2 = true;
			}
			else
			{
				result = 0;
				result2 = false;
			}
			return result2;
		}

		// Token: 0x0600018F RID: 399 RVA: 0x0000AB08 File Offset: 0x00008D08
		public bool TryGetSByte(out sbyte result)
		{
			bool flag = this.AvailableBytes >= 1;
			bool result2;
			if (flag)
			{
				result = this.GetSByte();
				result2 = true;
			}
			else
			{
				result = 0;
				result2 = false;
			}
			return result2;
		}

		// Token: 0x06000190 RID: 400 RVA: 0x0000AB3C File Offset: 0x00008D3C
		public bool TryGetBool(out bool result)
		{
			bool flag = this.AvailableBytes >= 1;
			bool result2;
			if (flag)
			{
				result = this.GetBool();
				result2 = true;
			}
			else
			{
				result = false;
				result2 = false;
			}
			return result2;
		}

		// Token: 0x06000191 RID: 401 RVA: 0x0000AB70 File Offset: 0x00008D70
		public bool TryGetChar(out char result)
		{
			bool flag = this.AvailableBytes >= 2;
			bool result2;
			if (flag)
			{
				result = this.GetChar();
				result2 = true;
			}
			else
			{
				result = '\0';
				result2 = false;
			}
			return result2;
		}

		// Token: 0x06000192 RID: 402 RVA: 0x0000ABA4 File Offset: 0x00008DA4
		public bool TryGetShort(out short result)
		{
			bool flag = this.AvailableBytes >= 2;
			bool result2;
			if (flag)
			{
				result = this.GetShort();
				result2 = true;
			}
			else
			{
				result = 0;
				result2 = false;
			}
			return result2;
		}

		// Token: 0x06000193 RID: 403 RVA: 0x0000ABD8 File Offset: 0x00008DD8
		public bool TryGetUShort(out ushort result)
		{
			bool flag = this.AvailableBytes >= 2;
			bool result2;
			if (flag)
			{
				result = this.GetUShort();
				result2 = true;
			}
			else
			{
				result = 0;
				result2 = false;
			}
			return result2;
		}

		// Token: 0x06000194 RID: 404 RVA: 0x0000AC0C File Offset: 0x00008E0C
		public bool TryGetInt(out int result)
		{
			bool flag = this.AvailableBytes >= 4;
			bool result2;
			if (flag)
			{
				result = this.GetInt();
				result2 = true;
			}
			else
			{
				result = 0;
				result2 = false;
			}
			return result2;
		}

		// Token: 0x06000195 RID: 405 RVA: 0x0000AC40 File Offset: 0x00008E40
		public bool TryGetUInt(out uint result)
		{
			bool flag = this.AvailableBytes >= 4;
			bool result2;
			if (flag)
			{
				result = this.GetUInt();
				result2 = true;
			}
			else
			{
				result = 0U;
				result2 = false;
			}
			return result2;
		}

		// Token: 0x06000196 RID: 406 RVA: 0x0000AC74 File Offset: 0x00008E74
		public bool TryGetLong(out long result)
		{
			bool flag = this.AvailableBytes >= 8;
			bool result2;
			if (flag)
			{
				result = this.GetLong();
				result2 = true;
			}
			else
			{
				result = 0L;
				result2 = false;
			}
			return result2;
		}

		// Token: 0x06000197 RID: 407 RVA: 0x0000ACA8 File Offset: 0x00008EA8
		public bool TryGetULong(out ulong result)
		{
			bool flag = this.AvailableBytes >= 8;
			bool result2;
			if (flag)
			{
				result = this.GetULong();
				result2 = true;
			}
			else
			{
				result = 0UL;
				result2 = false;
			}
			return result2;
		}

		// Token: 0x06000198 RID: 408 RVA: 0x0000ACDC File Offset: 0x00008EDC
		public bool TryGetFloat(out float result)
		{
			bool flag = this.AvailableBytes >= 4;
			bool result2;
			if (flag)
			{
				result = this.GetFloat();
				result2 = true;
			}
			else
			{
				result = 0f;
				result2 = false;
			}
			return result2;
		}

		// Token: 0x06000199 RID: 409 RVA: 0x0000AD14 File Offset: 0x00008F14
		public bool TryGetDouble(out double result)
		{
			bool flag = this.AvailableBytes >= 8;
			bool result2;
			if (flag)
			{
				result = this.GetDouble();
				result2 = true;
			}
			else
			{
				result = 0.0;
				result2 = false;
			}
			return result2;
		}

		// Token: 0x0600019A RID: 410 RVA: 0x0000AD50 File Offset: 0x00008F50
		public bool TryGetString(out string result)
		{
			bool flag = this.AvailableBytes >= 4;
			if (flag)
			{
				int bytesCount = this.PeekInt();
				bool flag2 = this.AvailableBytes >= bytesCount + 4;
				if (flag2)
				{
					result = this.GetString();
					return true;
				}
			}
			result = null;
			return false;
		}

		// Token: 0x0600019B RID: 411 RVA: 0x0000ADA0 File Offset: 0x00008FA0
		public bool TryGetStringArray(out string[] result)
		{
			ushort size;
			bool flag = !this.TryGetUShort(out size);
			bool result2;
			if (flag)
			{
				result = null;
				result2 = false;
			}
			else
			{
				result = new string[(int)size];
				for (int i = 0; i < (int)size; i++)
				{
					bool flag2 = !this.TryGetString(out result[i]);
					if (flag2)
					{
						result = null;
						return false;
					}
				}
				result2 = true;
			}
			return result2;
		}

		// Token: 0x0600019C RID: 412 RVA: 0x0000AE08 File Offset: 0x00009008
		public bool TryGetBytesWithLength(out byte[] result)
		{
			bool flag = this.AvailableBytes >= 4;
			if (flag)
			{
				int length = this.PeekInt();
				bool flag2 = length >= 0 && this.AvailableBytes >= length + 4;
				if (flag2)
				{
					result = this.GetBytesWithLength();
					return true;
				}
			}
			result = null;
			return false;
		}

		// Token: 0x0600019D RID: 413 RVA: 0x0000AE5D File Offset: 0x0000905D
		public void Clear()
		{
			this._position = 0;
			this._dataSize = 0;
			this._data = null;
		}

		// Token: 0x04000130 RID: 304
		protected byte[] _data;

		// Token: 0x04000131 RID: 305
		protected int _position;

		// Token: 0x04000132 RID: 306
		protected int _dataSize;

		// Token: 0x04000133 RID: 307
		private int _offset;
	}
}
