using System;
using System.IO;

namespace FluxJpeg.Core.IO
{
	// Token: 0x0200006F RID: 111
	internal class BinaryWriter
	{
		// Token: 0x06000440 RID: 1088 RVA: 0x0001712C File Offset: 0x0001532C
		internal BinaryWriter(Stream stream)
		{
			this._stream = stream;
		}

		// Token: 0x06000441 RID: 1089 RVA: 0x0001713D File Offset: 0x0001533D
		internal void Write(byte[] val)
		{
			this._stream.Write(val, 0, val.Length);
		}

		// Token: 0x06000442 RID: 1090 RVA: 0x00017151 File Offset: 0x00015351
		internal void Write(byte[] val, int offset, int count)
		{
			this._stream.Write(val, offset, count);
		}

		// Token: 0x06000443 RID: 1091 RVA: 0x00017163 File Offset: 0x00015363
		internal void Write(short val)
		{
			this._stream.WriteByte((byte)(val >> 8 & 255));
			this._stream.WriteByte((byte)(val & 255));
		}

		// Token: 0x06000444 RID: 1092 RVA: 0x00017190 File Offset: 0x00015390
		internal void Write(byte val)
		{
			this._stream.WriteByte(val);
		}

		// Token: 0x04000287 RID: 647
		private Stream _stream;
	}
}
