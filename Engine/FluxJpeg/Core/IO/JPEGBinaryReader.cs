using System;
using System.IO;

namespace FluxJpeg.Core.IO
{
	// Token: 0x02000070 RID: 112
	internal class JPEGBinaryReader : BinaryReader
	{
		// Token: 0x170000B2 RID: 178
		// (get) Token: 0x06000445 RID: 1093 RVA: 0x000171A0 File Offset: 0x000153A0
		// (set) Token: 0x06000446 RID: 1094 RVA: 0x000171BC File Offset: 0x000153BC
		public int BitOffset
		{
			get
			{
				return (8 - this._bitsLeft) % 8;
			}
			set
			{
				bool flag = this._bitsLeft != 0;
				if (flag)
				{
					base.BaseStream.Seek(-1L, SeekOrigin.Current);
				}
				this._bitsLeft = (8 - value) % 8;
			}
		}

		// Token: 0x06000447 RID: 1095 RVA: 0x000171F3 File Offset: 0x000153F3
		public JPEGBinaryReader(Stream input) : base(input)
		{
		}

		// Token: 0x06000448 RID: 1096 RVA: 0x00017200 File Offset: 0x00015400
		public byte GetNextMarker()
		{
			byte result;
			try
			{
				for (;;)
				{
					this.ReadJpegByte();
				}
			}
			catch (JPEGMarkerFoundException ex)
			{
				result = ex.Marker;
			}
			return result;
		}

		// Token: 0x06000449 RID: 1097 RVA: 0x0001723C File Offset: 0x0001543C
		public int ReadBits(int n)
		{
			int num = 0;
			bool flag = this._bitsLeft >= n;
			int result;
			if (flag)
			{
				this._bitsLeft -= n;
				num = this._bitBuffer >> 8 - n;
				this._bitBuffer = (byte)(this._bitBuffer << n);
				result = num;
			}
			else
			{
				while (n > 0)
				{
					bool flag2 = this._bitsLeft == 0;
					if (flag2)
					{
						this._bitBuffer = this.ReadJpegByte();
						this._bitsLeft = 8;
					}
					int num2 = (n <= this._bitsLeft) ? n : this._bitsLeft;
					num |= this._bitBuffer >> 8 - num2 << n - num2;
					this._bitBuffer = (byte)(this._bitBuffer << num2);
					this._bitsLeft -= num2;
					n -= num2;
				}
				result = num;
			}
			return result;
		}

		// Token: 0x0600044A RID: 1098 RVA: 0x00017318 File Offset: 0x00015518
		protected byte ReadJpegByte()
		{
			byte b = base.ReadByte();
			bool flag = b == byte.MaxValue;
			if (flag)
			{
				while ((b = base.ReadByte()) == 255)
				{
				}
				bool flag2 = b > 0;
				if (flag2)
				{
					this.marker = b;
					throw new JPEGMarkerFoundException(this.marker);
				}
				b = byte.MaxValue;
			}
			return b;
		}

		// Token: 0x04000288 RID: 648
		public int eob_run;

		// Token: 0x04000289 RID: 649
		private byte marker;

		// Token: 0x0400028A RID: 650
		private byte _bitBuffer;

		// Token: 0x0400028B RID: 651
		protected int _bitsLeft;
	}
}
