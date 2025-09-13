using System;

namespace OpenTK.Platform.Linux
{
	// Token: 0x02000B7A RID: 2938
	internal struct BufferObject : IEquatable<BufferObject>
	{
		// Token: 0x06005BCC RID: 23500 RVA: 0x000F8C38 File Offset: 0x000F6E38
		public unsafe int Write(byte[] data)
		{
			fixed (byte* ptr = data)
			{
				return Gbm.BOWrite(this.buffer, (IntPtr)((void*)ptr), (IntPtr)data.Length);
			}
		}

		// Token: 0x06005BCD RID: 23501 RVA: 0x000F8C7C File Offset: 0x000F6E7C
		public void SetUserData(IntPtr data, DestroyUserDataCallback destroyFB)
		{
			Gbm.BOSetUserData(this.buffer, data, destroyFB);
		}

		// Token: 0x170004E5 RID: 1253
		// (get) Token: 0x06005BCE RID: 23502 RVA: 0x000F8C8C File Offset: 0x000F6E8C
		public IntPtr Device
		{
			get
			{
				return Gbm.BOGetDevice(this.buffer);
			}
		}

		// Token: 0x170004E6 RID: 1254
		// (get) Token: 0x06005BCF RID: 23503 RVA: 0x000F8C9C File Offset: 0x000F6E9C
		public int Handle
		{
			get
			{
				return Gbm.BOGetHandle(this.buffer).ToInt32();
			}
		}

		// Token: 0x170004E7 RID: 1255
		// (get) Token: 0x06005BD0 RID: 23504 RVA: 0x000F8CBC File Offset: 0x000F6EBC
		public int Width
		{
			get
			{
				return Gbm.BOGetWidth(this.buffer);
			}
		}

		// Token: 0x170004E8 RID: 1256
		// (get) Token: 0x06005BD1 RID: 23505 RVA: 0x000F8CCC File Offset: 0x000F6ECC
		public int Height
		{
			get
			{
				return Gbm.BOGetHeight(this.buffer);
			}
		}

		// Token: 0x170004E9 RID: 1257
		// (get) Token: 0x06005BD2 RID: 23506 RVA: 0x000F8CDC File Offset: 0x000F6EDC
		public int Stride
		{
			get
			{
				return Gbm.BOGetStride(this.buffer);
			}
		}

		// Token: 0x06005BD3 RID: 23507 RVA: 0x000F8CEC File Offset: 0x000F6EEC
		public void Dispose()
		{
			Gbm.DestroyBuffer(this);
			this.buffer = IntPtr.Zero;
		}

		// Token: 0x06005BD4 RID: 23508 RVA: 0x000F8D04 File Offset: 0x000F6F04
		public static bool operator ==(BufferObject left, BufferObject right)
		{
			return left.Equals(right);
		}

		// Token: 0x06005BD5 RID: 23509 RVA: 0x000F8D10 File Offset: 0x000F6F10
		public static bool operator !=(BufferObject left, BufferObject right)
		{
			return !left.Equals(right);
		}

		// Token: 0x06005BD6 RID: 23510 RVA: 0x000F8D20 File Offset: 0x000F6F20
		public override bool Equals(object obj)
		{
			return obj is BufferObject && this.Equals((BufferObject)obj);
		}

		// Token: 0x06005BD7 RID: 23511 RVA: 0x000F8D38 File Offset: 0x000F6F38
		public override int GetHashCode()
		{
			return this.buffer.GetHashCode();
		}

		// Token: 0x06005BD8 RID: 23512 RVA: 0x000F8D4C File Offset: 0x000F6F4C
		public override string ToString()
		{
			return string.Format("[BufferObject: {0}]", this.buffer);
		}

		// Token: 0x06005BD9 RID: 23513 RVA: 0x000F8D64 File Offset: 0x000F6F64
		public bool Equals(BufferObject other)
		{
			return this.buffer == other.buffer;
		}

		// Token: 0x0400B894 RID: 47252
		private IntPtr buffer;

		// Token: 0x0400B895 RID: 47253
		public static readonly BufferObject Zero = default(BufferObject);
	}
}
