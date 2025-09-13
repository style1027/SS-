using System;
using System.Runtime.InteropServices;

namespace Engine.Graphics
{
	// Token: 0x0200014A RID: 330
	public sealed class VertexBuffer : GraphicsResource
	{
		// Token: 0x17000196 RID: 406
		// (get) Token: 0x06000C46 RID: 3142 RVA: 0x0003DC30 File Offset: 0x0003BE30
		// (set) Token: 0x06000C47 RID: 3143 RVA: 0x0003DC47 File Offset: 0x0003BE47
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

		// Token: 0x17000197 RID: 407
		// (get) Token: 0x06000C48 RID: 3144 RVA: 0x0003DC4A File Offset: 0x0003BE4A
		// (set) Token: 0x06000C49 RID: 3145 RVA: 0x0003DC52 File Offset: 0x0003BE52
		public VertexDeclaration VertexDeclaration { get; private set; }

		// Token: 0x17000198 RID: 408
		// (get) Token: 0x06000C4A RID: 3146 RVA: 0x0003DC5B File Offset: 0x0003BE5B
		// (set) Token: 0x06000C4B RID: 3147 RVA: 0x0003DC63 File Offset: 0x0003BE63
		public int VerticesCount { get; private set; }

		// Token: 0x17000199 RID: 409
		// (get) Token: 0x06000C4C RID: 3148 RVA: 0x0003DC6C File Offset: 0x0003BE6C
		// (set) Token: 0x06000C4D RID: 3149 RVA: 0x0003DC74 File Offset: 0x0003BE74
		public object Tag { get; set; }

		// Token: 0x06000C4E RID: 3150 RVA: 0x0003DC7D File Offset: 0x0003BE7D
		public VertexBuffer(VertexDeclaration vertexDeclaration, int verticesCount)
		{
			this.InitializeVertexBuffer(vertexDeclaration, verticesCount);
			this.AllocateBuffer();
		}

		// Token: 0x06000C4F RID: 3151 RVA: 0x0003DC97 File Offset: 0x0003BE97
		public override void Dispose()
		{
			base.Dispose();
			this.DeleteBuffer();
		}

		// Token: 0x06000C50 RID: 3152 RVA: 0x0003DCA8 File Offset: 0x0003BEA8
		public void SetData<T>(T[] source, int sourceStartIndex, int sourceCount, int targetStartIndex = 0) where T : struct
		{
			this.VerifyParametersSetData<T>(source, sourceStartIndex, sourceCount, targetStartIndex);
			GCHandle gCHandle = GCHandle.Alloc(source, GCHandleType.Pinned);
			try
			{
				int num = Utilities.SizeOf<T>();
				int vertexStride = this.VertexDeclaration.VertexStride;
			}
			finally
			{
				gCHandle.Free();
			}
		}

		// Token: 0x06000C51 RID: 3153 RVA: 0x0003DCFC File Offset: 0x0003BEFC
		public override void HandleDeviceLost()
		{
			this.DeleteBuffer();
		}

		// Token: 0x06000C52 RID: 3154 RVA: 0x0003DD06 File Offset: 0x0003BF06
		public override void HandleDeviceReset()
		{
			this.AllocateBuffer();
		}

		// Token: 0x06000C53 RID: 3155 RVA: 0x0003DD10 File Offset: 0x0003BF10
		private void AllocateBuffer()
		{
		}

		// Token: 0x06000C54 RID: 3156 RVA: 0x0003DD14 File Offset: 0x0003BF14
		private void DeleteBuffer()
		{
			bool flag = this.m_buffer != 0;
			if (flag)
			{
				this.m_buffer = 0;
			}
		}

		// Token: 0x06000C55 RID: 3157 RVA: 0x0003DD38 File Offset: 0x0003BF38
		public override int GetGpuMemoryUsage()
		{
			return this.VertexDeclaration.VertexStride * this.VerticesCount;
		}

		// Token: 0x06000C56 RID: 3158 RVA: 0x0003DD5C File Offset: 0x0003BF5C
		private void InitializeVertexBuffer(VertexDeclaration vertexDeclaration, int verticesCount)
		{
			bool flag = vertexDeclaration == null;
			if (flag)
			{
				throw new ArgumentNullException("vertexDeclaration");
			}
			bool flag2 = verticesCount <= 0;
			if (flag2)
			{
				throw new ArgumentException("verticesCount must be greater than 0.");
			}
			this.VertexDeclaration = vertexDeclaration;
			this.VerticesCount = verticesCount;
		}

		// Token: 0x06000C57 RID: 3159 RVA: 0x0003DDA8 File Offset: 0x0003BFA8
		private void VerifyParametersSetData<T>(T[] source, int sourceStartIndex, int sourceCount, int targetStartIndex = 0) where T : struct
		{
			base.VerifyNotDisposed();
			int num = Utilities.SizeOf<T>();
			int vertexStride = this.VertexDeclaration.VertexStride;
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
			bool flag3 = targetStartIndex < 0 || targetStartIndex * vertexStride + sourceCount * num > this.VerticesCount * vertexStride;
			if (flag3)
			{
				throw new ArgumentException("Range is out of target bounds.");
			}
		}

		// Token: 0x040005AE RID: 1454
		internal int m_buffer;
	}
}
