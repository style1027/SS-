using System;

namespace Engine.Graphics
{
	// Token: 0x02000129 RID: 297
	public class ModelMeshPart : IDisposable
	{
		// Token: 0x17000160 RID: 352
		// (get) Token: 0x06000B4F RID: 2895 RVA: 0x00039776 File Offset: 0x00037976
		// (set) Token: 0x06000B50 RID: 2896 RVA: 0x0003977E File Offset: 0x0003797E
		public VertexBuffer VertexBuffer { get; set; }

		// Token: 0x17000161 RID: 353
		// (get) Token: 0x06000B51 RID: 2897 RVA: 0x00039787 File Offset: 0x00037987
		// (set) Token: 0x06000B52 RID: 2898 RVA: 0x0003978F File Offset: 0x0003798F
		public IndexBuffer IndexBuffer { get; set; }

		// Token: 0x17000162 RID: 354
		// (get) Token: 0x06000B53 RID: 2899 RVA: 0x00039798 File Offset: 0x00037998
		// (set) Token: 0x06000B54 RID: 2900 RVA: 0x000397A0 File Offset: 0x000379A0
		public int StartIndex { get; set; }

		// Token: 0x17000163 RID: 355
		// (get) Token: 0x06000B55 RID: 2901 RVA: 0x000397A9 File Offset: 0x000379A9
		// (set) Token: 0x06000B56 RID: 2902 RVA: 0x000397B1 File Offset: 0x000379B1
		public int IndicesCount { get; set; }

		// Token: 0x17000164 RID: 356
		// (get) Token: 0x06000B57 RID: 2903 RVA: 0x000397BC File Offset: 0x000379BC
		// (set) Token: 0x06000B58 RID: 2904 RVA: 0x000397D4 File Offset: 0x000379D4
		public BoundingBox BoundingBox
		{
			get
			{
				return this.m_boundingBox;
			}
			set
			{
				this.m_boundingBox = value;
			}
		}

		// Token: 0x06000B5A RID: 2906 RVA: 0x000397E8 File Offset: 0x000379E8
		public void Dispose()
		{
			bool flag = this.VertexBuffer != null;
			if (flag)
			{
				this.VertexBuffer.Dispose();
				this.VertexBuffer = null;
			}
			bool flag2 = this.IndexBuffer != null;
			if (flag2)
			{
				this.IndexBuffer.Dispose();
				this.IndexBuffer = null;
			}
		}

		// Token: 0x040004DF RID: 1247
		public BoundingBox m_boundingBox;

		// Token: 0x040004E0 RID: 1248
		public string TexturePath;
	}
}
