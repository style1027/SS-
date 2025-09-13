using System;
using System.Net;
using System.Text;

namespace LiteNetLib.Utils
{
	// Token: 0x0200002F RID: 47
	public class NetDataWriter
	{
		// Token: 0x1700002B RID: 43
		// (get) Token: 0x0600019E RID: 414 RVA: 0x0000AE78 File Offset: 0x00009078
		public int Capacity
		{
			get
			{
				return this._data.Length;
			}
		}

		// Token: 0x0600019F RID: 415 RVA: 0x0000AE92 File Offset: 0x00009092
		public NetDataWriter() : this(true, 64)
		{
		}

		// Token: 0x060001A0 RID: 416 RVA: 0x0000AE9F File Offset: 0x0000909F
		public NetDataWriter(bool autoResize) : this(autoResize, 64)
		{
		}

		// Token: 0x060001A1 RID: 417 RVA: 0x0000AEAC File Offset: 0x000090AC
		public NetDataWriter(bool autoResize, int initialSize)
		{
			this._data = new byte[initialSize];
			this._autoResize = autoResize;
		}

		// Token: 0x060001A2 RID: 418 RVA: 0x0000AECC File Offset: 0x000090CC
		public static NetDataWriter FromBytes(byte[] bytes, bool copy)
		{
			NetDataWriter result;
			if (copy)
			{
				NetDataWriter netDataWriter = new NetDataWriter(true, bytes.Length);
				netDataWriter.Put(bytes);
				result = netDataWriter;
			}
			else
			{
				result = new NetDataWriter(true, 0)
				{
					_data = bytes,
					_position = bytes.Length
				};
			}
			return result;
		}

		// Token: 0x060001A3 RID: 419 RVA: 0x0000AF14 File Offset: 0x00009114
		public static NetDataWriter FromBytes(byte[] bytes, int offset, int length)
		{
			NetDataWriter netDataWriter = new NetDataWriter(true, bytes.Length);
			netDataWriter.Put(bytes, offset, length);
			return netDataWriter;
		}

		// Token: 0x060001A4 RID: 420 RVA: 0x0000AF3C File Offset: 0x0000913C
		public static NetDataWriter FromString(string value)
		{
			NetDataWriter netDataWriter = new NetDataWriter();
			netDataWriter.Put(value);
			return netDataWriter;
		}

		// Token: 0x060001A5 RID: 421 RVA: 0x0000AF60 File Offset: 0x00009160
		public void ResizeIfNeed(int newSize)
		{
			int len = this._data.Length;
			bool flag = len < newSize;
			if (flag)
			{
				while (len < newSize)
				{
					len *= 2;
				}
				Array.Resize<byte>(ref this._data, len);
			}
		}

		// Token: 0x060001A6 RID: 422 RVA: 0x0000AF9C File Offset: 0x0000919C
		public void Reset(int size)
		{
			this.ResizeIfNeed(size);
			this._position = 0;
		}

		// Token: 0x060001A7 RID: 423 RVA: 0x0000AFAE File Offset: 0x000091AE
		public void Reset()
		{
			this._position = 0;
		}

		// Token: 0x060001A8 RID: 424 RVA: 0x0000AFB8 File Offset: 0x000091B8
		public byte[] CopyData()
		{
			byte[] resultData = new byte[this._position];
			Buffer.BlockCopy(this._data, 0, resultData, 0, this._position);
			return resultData;
		}

		// Token: 0x1700002C RID: 44
		// (get) Token: 0x060001A9 RID: 425 RVA: 0x0000AFEC File Offset: 0x000091EC
		public byte[] Data
		{
			get
			{
				return this._data;
			}
		}

		// Token: 0x1700002D RID: 45
		// (get) Token: 0x060001AA RID: 426 RVA: 0x0000B004 File Offset: 0x00009204
		public int Length
		{
			get
			{
				return this._position;
			}
		}

		// Token: 0x060001AB RID: 427 RVA: 0x0000B01C File Offset: 0x0000921C
		public int SetPosition(int position)
		{
			int prevPosition = this._position;
			this._position = position;
			return prevPosition;
		}

		// Token: 0x060001AC RID: 428 RVA: 0x0000B040 File Offset: 0x00009240
		public void Put(float value)
		{
			bool autoResize = this._autoResize;
			if (autoResize)
			{
				this.ResizeIfNeed(this._position + 4);
			}
			FastBitConverter.GetBytes(this._data, this._position, value);
			this._position += 4;
		}

		// Token: 0x060001AD RID: 429 RVA: 0x0000B088 File Offset: 0x00009288
		public void Put(double value)
		{
			bool autoResize = this._autoResize;
			if (autoResize)
			{
				this.ResizeIfNeed(this._position + 8);
			}
			FastBitConverter.GetBytes(this._data, this._position, value);
			this._position += 8;
		}

		// Token: 0x060001AE RID: 430 RVA: 0x0000B0D0 File Offset: 0x000092D0
		public void Put(long value)
		{
			bool autoResize = this._autoResize;
			if (autoResize)
			{
				this.ResizeIfNeed(this._position + 8);
			}
			FastBitConverter.GetBytes(this._data, this._position, value);
			this._position += 8;
		}

		// Token: 0x060001AF RID: 431 RVA: 0x0000B118 File Offset: 0x00009318
		public void Put(ulong value)
		{
			bool autoResize = this._autoResize;
			if (autoResize)
			{
				this.ResizeIfNeed(this._position + 8);
			}
			FastBitConverter.GetBytes(this._data, this._position, value);
			this._position += 8;
		}

		// Token: 0x060001B0 RID: 432 RVA: 0x0000B160 File Offset: 0x00009360
		public void Put(int value)
		{
			bool autoResize = this._autoResize;
			if (autoResize)
			{
				this.ResizeIfNeed(this._position + 4);
			}
			FastBitConverter.GetBytes(this._data, this._position, value);
			this._position += 4;
		}

		// Token: 0x060001B1 RID: 433 RVA: 0x0000B1A8 File Offset: 0x000093A8
		public void Put(uint value)
		{
			bool autoResize = this._autoResize;
			if (autoResize)
			{
				this.ResizeIfNeed(this._position + 4);
			}
			FastBitConverter.GetBytes(this._data, this._position, value);
			this._position += 4;
		}

		// Token: 0x060001B2 RID: 434 RVA: 0x0000B1F0 File Offset: 0x000093F0
		public void Put(char value)
		{
			bool autoResize = this._autoResize;
			if (autoResize)
			{
				this.ResizeIfNeed(this._position + 2);
			}
			FastBitConverter.GetBytes(this._data, this._position, (ushort)value);
			this._position += 2;
		}

		// Token: 0x060001B3 RID: 435 RVA: 0x0000B238 File Offset: 0x00009438
		public void Put(ushort value)
		{
			bool autoResize = this._autoResize;
			if (autoResize)
			{
				this.ResizeIfNeed(this._position + 2);
			}
			FastBitConverter.GetBytes(this._data, this._position, value);
			this._position += 2;
		}

		// Token: 0x060001B4 RID: 436 RVA: 0x0000B280 File Offset: 0x00009480
		public void Put(short value)
		{
			bool autoResize = this._autoResize;
			if (autoResize)
			{
				this.ResizeIfNeed(this._position + 2);
			}
			FastBitConverter.GetBytes(this._data, this._position, value);
			this._position += 2;
		}

		// Token: 0x060001B5 RID: 437 RVA: 0x0000B2C8 File Offset: 0x000094C8
		public void Put(sbyte value)
		{
			bool autoResize = this._autoResize;
			if (autoResize)
			{
				this.ResizeIfNeed(this._position + 1);
			}
			this._data[this._position] = (byte)value;
			this._position++;
		}

		// Token: 0x060001B6 RID: 438 RVA: 0x0000B30C File Offset: 0x0000950C
		public void Put(byte value)
		{
			bool autoResize = this._autoResize;
			if (autoResize)
			{
				this.ResizeIfNeed(this._position + 1);
			}
			this._data[this._position] = value;
			this._position++;
		}

		// Token: 0x060001B7 RID: 439 RVA: 0x0000B350 File Offset: 0x00009550
		public void Put(byte[] data, int offset, int length)
		{
			bool autoResize = this._autoResize;
			if (autoResize)
			{
				this.ResizeIfNeed(this._position + length);
			}
			Buffer.BlockCopy(data, offset, this._data, this._position, length);
			this._position += length;
		}

		// Token: 0x060001B8 RID: 440 RVA: 0x0000B39C File Offset: 0x0000959C
		public void Put(byte[] data)
		{
			bool autoResize = this._autoResize;
			if (autoResize)
			{
				this.ResizeIfNeed(this._position + data.Length);
			}
			Buffer.BlockCopy(data, 0, this._data, this._position, data.Length);
			this._position += data.Length;
		}

		// Token: 0x060001B9 RID: 441 RVA: 0x0000B3EC File Offset: 0x000095EC
		public void PutSBytesWithLength(sbyte[] data, int offset, int length)
		{
			bool autoResize = this._autoResize;
			if (autoResize)
			{
				this.ResizeIfNeed(this._position + length + 4);
			}
			FastBitConverter.GetBytes(this._data, this._position, length);
			Buffer.BlockCopy(data, offset, this._data, this._position + 4, length);
			this._position += length + 4;
		}

		// Token: 0x060001BA RID: 442 RVA: 0x0000B450 File Offset: 0x00009650
		public void PutSBytesWithLength(sbyte[] data)
		{
			bool autoResize = this._autoResize;
			if (autoResize)
			{
				this.ResizeIfNeed(this._position + data.Length + 4);
			}
			FastBitConverter.GetBytes(this._data, this._position, data.Length);
			Buffer.BlockCopy(data, 0, this._data, this._position + 4, data.Length);
			this._position += data.Length + 4;
		}

		// Token: 0x060001BB RID: 443 RVA: 0x0000B4BC File Offset: 0x000096BC
		public void PutBytesWithLength(byte[] data, int offset, int length)
		{
			bool autoResize = this._autoResize;
			if (autoResize)
			{
				this.ResizeIfNeed(this._position + length + 4);
			}
			FastBitConverter.GetBytes(this._data, this._position, length);
			Buffer.BlockCopy(data, offset, this._data, this._position + 4, length);
			this._position += length + 4;
		}

		// Token: 0x060001BC RID: 444 RVA: 0x0000B520 File Offset: 0x00009720
		public void PutBytesWithLength(byte[] data)
		{
			bool autoResize = this._autoResize;
			if (autoResize)
			{
				this.ResizeIfNeed(this._position + data.Length + 4);
			}
			FastBitConverter.GetBytes(this._data, this._position, data.Length);
			Buffer.BlockCopy(data, 0, this._data, this._position + 4, data.Length);
			this._position += data.Length + 4;
		}

		// Token: 0x060001BD RID: 445 RVA: 0x0000B58C File Offset: 0x0000978C
		public void Put(bool value)
		{
			bool autoResize = this._autoResize;
			if (autoResize)
			{
				this.ResizeIfNeed(this._position + 1);
			}
			this._data[this._position] = (value ? 1 : 0);
			this._position++;
		}

		// Token: 0x060001BE RID: 446 RVA: 0x0000B5D8 File Offset: 0x000097D8
		private void PutArray(Array arr, int sz)
		{
			ushort length = (arr == null) ? 0 : ((ushort)arr.Length);
			sz *= (int)length;
			bool autoResize = this._autoResize;
			if (autoResize)
			{
				this.ResizeIfNeed(this._position + sz + 2);
			}
			FastBitConverter.GetBytes(this._data, this._position, length);
			bool flag = arr != null;
			if (flag)
			{
				Buffer.BlockCopy(arr, 0, this._data, this._position + 2, sz);
			}
			this._position += sz + 2;
		}

		// Token: 0x060001BF RID: 447 RVA: 0x0000B656 File Offset: 0x00009856
		public void PutArray(float[] value)
		{
			this.PutArray(value, 4);
		}

		// Token: 0x060001C0 RID: 448 RVA: 0x0000B662 File Offset: 0x00009862
		public void PutArray(double[] value)
		{
			this.PutArray(value, 8);
		}

		// Token: 0x060001C1 RID: 449 RVA: 0x0000B66E File Offset: 0x0000986E
		public void PutArray(long[] value)
		{
			this.PutArray(value, 8);
		}

		// Token: 0x060001C2 RID: 450 RVA: 0x0000B67A File Offset: 0x0000987A
		public void PutArray(ulong[] value)
		{
			this.PutArray(value, 8);
		}

		// Token: 0x060001C3 RID: 451 RVA: 0x0000B686 File Offset: 0x00009886
		public void PutArray(int[] value)
		{
			this.PutArray(value, 4);
		}

		// Token: 0x060001C4 RID: 452 RVA: 0x0000B692 File Offset: 0x00009892
		public void PutArray(uint[] value)
		{
			this.PutArray(value, 4);
		}

		// Token: 0x060001C5 RID: 453 RVA: 0x0000B69E File Offset: 0x0000989E
		public void PutArray(ushort[] value)
		{
			this.PutArray(value, 2);
		}

		// Token: 0x060001C6 RID: 454 RVA: 0x0000B6AA File Offset: 0x000098AA
		public void PutArray(short[] value)
		{
			this.PutArray(value, 2);
		}

		// Token: 0x060001C7 RID: 455 RVA: 0x0000B6B6 File Offset: 0x000098B6
		public void PutArray(bool[] value)
		{
			this.PutArray(value, 1);
		}

		// Token: 0x060001C8 RID: 456 RVA: 0x0000B6C4 File Offset: 0x000098C4
		public void PutArray(string[] value)
		{
			ushort len = (value == null) ? 0 : ((ushort)value.Length);
			this.Put(len);
			for (int i = 0; i < (int)len; i++)
			{
				this.Put(value[i]);
			}
		}

		// Token: 0x060001C9 RID: 457 RVA: 0x0000B700 File Offset: 0x00009900
		public void PutArray(string[] value, int maxLength)
		{
			ushort len = (value == null) ? 0 : ((ushort)value.Length);
			this.Put(len);
			for (int i = 0; i < (int)len; i++)
			{
				this.Put(value[i], maxLength);
			}
		}

		// Token: 0x060001CA RID: 458 RVA: 0x0000B73C File Offset: 0x0000993C
		public void Put(IPEndPoint endPoint)
		{
			this.Put(endPoint.Address.ToString());
			this.Put(endPoint.Port);
		}

		// Token: 0x060001CB RID: 459 RVA: 0x0000B760 File Offset: 0x00009960
		public void Put(string value)
		{
			bool flag = string.IsNullOrEmpty(value);
			if (flag)
			{
				this.Put(0);
			}
			else
			{
				int bytesCount = Encoding.UTF8.GetByteCount(value);
				bool autoResize = this._autoResize;
				if (autoResize)
				{
					this.ResizeIfNeed(this._position + bytesCount + 4);
				}
				this.Put(bytesCount);
				Encoding.UTF8.GetBytes(value, 0, value.Length, this._data, this._position);
				this._position += bytesCount;
			}
		}

		// Token: 0x060001CC RID: 460 RVA: 0x0000B7E0 File Offset: 0x000099E0
		public void Put(string value, int maxLength)
		{
			bool flag = string.IsNullOrEmpty(value);
			if (flag)
			{
				this.Put(0);
			}
			else
			{
				int length = (value.Length > maxLength) ? maxLength : value.Length;
				int bytesCount = Encoding.UTF8.GetByteCount(value);
				bool autoResize = this._autoResize;
				if (autoResize)
				{
					this.ResizeIfNeed(this._position + bytesCount + 4);
				}
				this.Put(bytesCount);
				Encoding.UTF8.GetBytes(value, 0, length, this._data, this._position);
				this._position += bytesCount;
			}
		}

		// Token: 0x060001CD RID: 461 RVA: 0x0000B86D File Offset: 0x00009A6D
		public void Put<T>(T obj) where T : INetSerializable
		{
			obj.Serialize(this);
		}

		// Token: 0x04000134 RID: 308
		protected byte[] _data;

		// Token: 0x04000135 RID: 309
		protected int _position;

		// Token: 0x04000136 RID: 310
		private const int InitialSize = 64;

		// Token: 0x04000137 RID: 311
		private readonly bool _autoResize;
	}
}
