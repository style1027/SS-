using System;
using System.Runtime.InteropServices;

namespace Engine.Graphics
{
	// Token: 0x02000137 RID: 311
	public sealed class IndexBuffer : GraphicsResource
	{
		// Token: 0x17000175 RID: 373
		// (get) Token: 0x06000BB1 RID: 2993 RVA: 0x0003BD4C File Offset: 0x00039F4C
		// (set) Token: 0x06000BB2 RID: 2994 RVA: 0x0003BD63 File Offset: 0x00039F63
		public string DebugName
		{
			get
			{
				return string.Empty;
			}
			set
			{
			}
		}

		// Token: 0x17000176 RID: 374
		// (get) Token: 0x06000BB3 RID: 2995 RVA: 0x0003BD66 File Offset: 0x00039F66
		// (set) Token: 0x06000BB4 RID: 2996 RVA: 0x0003BD6E File Offset: 0x00039F6E
		public IndexFormat IndexFormat { get; private set; }

		// Token: 0x17000177 RID: 375
		// (get) Token: 0x06000BB5 RID: 2997 RVA: 0x0003BD77 File Offset: 0x00039F77
		// (set) Token: 0x06000BB6 RID: 2998 RVA: 0x0003BD7F File Offset: 0x00039F7F
		public int IndicesCount { get; private set; }

		// Token: 0x17000178 RID: 376
		// (get) Token: 0x06000BB7 RID: 2999 RVA: 0x0003BD88 File Offset: 0x00039F88
		// (set) Token: 0x06000BB8 RID: 3000 RVA: 0x0003BD90 File Offset: 0x00039F90
		public object Tag { get; set; }

		// Token: 0x06000BB9 RID: 3001 RVA: 0x0003BD99 File Offset: 0x00039F99
		public IndexBuffer(IndexFormat indexFormat, int indicesCount)
		{
			this.InitializeIndexBuffer(indexFormat, indicesCount);
			this.AllocateBuffer();
		}

		// Token: 0x06000BBA RID: 3002 RVA: 0x0003BDB3 File Offset: 0x00039FB3
		public override void Dispose()
		{
			base.Dispose();
			this.DeleteBuffer();
		}

		// Token: 0x06000BBB RID: 3003 RVA: 0x0003BDC4 File Offset: 0x00039FC4
		public void SetData<T>(T[] source, int sourceStartIndex, int sourceCount, int targetStartIndex = 0) where T : struct
		{
			this.VerifyParametersSetData<T>(source, sourceStartIndex, sourceCount, targetStartIndex);
			GCHandle gCHandle = GCHandle.Alloc(source, GCHandleType.Pinned);
			try
			{
				int num = Utilities.SizeOf<T>();
				int size = this.IndexFormat.GetSize();
			}
			finally
			{
				gCHandle.Free();
			}
		}

		// Token: 0x06000BBC RID: 3004 RVA: 0x0003BE18 File Offset: 0x0003A018
		public override void HandleDeviceLost()
		{
			this.DeleteBuffer();
		}

		// Token: 0x06000BBD RID: 3005 RVA: 0x0003BE22 File Offset: 0x0003A022
		public override void HandleDeviceReset()
		{
			this.AllocateBuffer();
		}

		// Token: 0x06000BBE RID: 3006 RVA: 0x0003BE2C File Offset: 0x0003A02C
		private void AllocateBuffer()
		{
		}

		// Token: 0x06000BBF RID: 3007 RVA: 0x0003BE30 File Offset: 0x0003A030
		private void DeleteBuffer()
		{
			bool flag = this.m_buffer != 0;
			if (flag)
			{
				this.m_buffer = 0;
			}
		}

		// Token: 0x06000BC0 RID: 3008 RVA: 0x0003BE54 File Offset: 0x0003A054
		public override int GetGpuMemoryUsage()
		{
			return this.IndicesCount * this.IndexFormat.GetSize();
		}

		// Token: 0x06000BC1 RID: 3009 RVA: 0x0003BE78 File Offset: 0x0003A078
		private void InitializeIndexBuffer(IndexFormat indexFormat, int indicesCount)
		{
			bool flag = indicesCount <= 0;
			if (flag)
			{
				throw new ArgumentException("Indices count must be greater than 0.");
			}
			this.IndexFormat = indexFormat;
			this.IndicesCount = indicesCount;
		}

		// Token: 0x06000BC2 RID: 3010 RVA: 0x0003BEB0 File Offset: 0x0003A0B0
		private void VerifyParametersSetData<T>(T[] source, int sourceStartIndex, int sourceCount, int targetStartIndex = 0) where T : struct
		{
			base.VerifyNotDisposed();
			int num = Utilities.SizeOf<T>();
			int size = this.IndexFormat.GetSize();
			bool flag = source == null;
			if (flag)
			{
				throw new ArgumentNullException("source");
			}
			bool flag2 = sourceStartIndex < 0 || sourceCount < 0 || sourceStartIndex + sourceCount > source.Length;
			if (flag2)
			{
				throw new ArgumentException("Range is out of source bounds.");
			}
			bool flag3 = targetStartIndex < 0 || targetStartIndex * size + sourceCount * num > this.IndicesCount * size;
			if (flag3)
			{
				throw new ArgumentException("Range is out of target bounds.");
			}
		}

		// Token: 0x04000544 RID: 1348
		internal int m_buffer;
	}
}
