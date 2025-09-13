using System;
using System.IO;

namespace FluxJpeg.Core.IO
{
	// Token: 0x0200006E RID: 110
	internal class BinaryReader
	{
		// Token: 0x170000B1 RID: 177
		// (get) Token: 0x0600043A RID: 1082 RVA: 0x00017066 File Offset: 0x00015266
		public Stream BaseStream
		{
			get
			{
				return this._stream;
			}
		}

		// Token: 0x0600043B RID: 1083 RVA: 0x0001706E File Offset: 0x0001526E
		public BinaryReader(byte[] data) : this(new MemoryStream(data))
		{
		}

		// Token: 0x0600043C RID: 1084 RVA: 0x0001707E File Offset: 0x0001527E
		public BinaryReader(Stream stream)
		{
			this._stream = stream;
			this._buffer = new byte[2];
		}

		// Token: 0x0600043D RID: 1085 RVA: 0x0001709C File Offset: 0x0001529C
		public byte ReadByte()
		{
			int num = this._stream.ReadByte();
			bool flag = num == -1;
			if (flag)
			{
				throw new EndOfStreamException();
			}
			return (byte)num;
		}

		// Token: 0x0600043E RID: 1086 RVA: 0x000170CC File Offset: 0x000152CC
		public ushort ReadShort()
		{
			this._stream.Read(this._buffer, 0, 2);
			return (ushort)((int)this._buffer[0] << 8 | (int)(this._buffer[1] & byte.MaxValue));
		}

		// Token: 0x0600043F RID: 1087 RVA: 0x0001710C File Offset: 0x0001530C
		public int Read(byte[] buffer, int offset, int count)
		{
			return this._stream.Read(buffer, offset, count);
		}

		// Token: 0x04000285 RID: 645
		private Stream _stream;

		// Token: 0x04000286 RID: 646
		private byte[] _buffer;
	}
}
