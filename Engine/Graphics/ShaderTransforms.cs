using System;

namespace Engine.Graphics
{
	// Token: 0x02000144 RID: 324
	public class ShaderTransforms
	{
		// Token: 0x17000188 RID: 392
		// (get) Token: 0x06000C1B RID: 3099 RVA: 0x0003D0FE File Offset: 0x0003B2FE
		public int MaxWorldMatrices
		{
			get
			{
				return this.m_world.Length;
			}
		}

		// Token: 0x17000189 RID: 393
		// (get) Token: 0x06000C1C RID: 3100 RVA: 0x0003D108 File Offset: 0x0003B308
		public Matrix[] World
		{
			get
			{
				return this.m_world;
			}
		}

		// Token: 0x1700018A RID: 394
		// (get) Token: 0x06000C1D RID: 3101 RVA: 0x0003D110 File Offset: 0x0003B310
		// (set) Token: 0x06000C1E RID: 3102 RVA: 0x0003D128 File Offset: 0x0003B328
		public Matrix View
		{
			get
			{
				return this.m_view;
			}
			set
			{
				this.m_view = value;
			}
		}

		// Token: 0x1700018B RID: 395
		// (get) Token: 0x06000C1F RID: 3103 RVA: 0x0003D134 File Offset: 0x0003B334
		// (set) Token: 0x06000C20 RID: 3104 RVA: 0x0003D14C File Offset: 0x0003B34C
		public Matrix Projection
		{
			get
			{
				return this.m_projection;
			}
			set
			{
				this.m_projection = value;
			}
		}

		// Token: 0x1700018C RID: 396
		// (get) Token: 0x06000C21 RID: 3105 RVA: 0x0003D156 File Offset: 0x0003B356
		public Matrix ViewProjection
		{
			get
			{
				return this.m_viewProjection;
			}
		}

		// Token: 0x1700018D RID: 397
		// (get) Token: 0x06000C22 RID: 3106 RVA: 0x0003D15E File Offset: 0x0003B35E
		public Matrix[] WorldView
		{
			get
			{
				return this.m_worldView;
			}
		}

		// Token: 0x1700018E RID: 398
		// (get) Token: 0x06000C23 RID: 3107 RVA: 0x0003D166 File Offset: 0x0003B366
		public Matrix[] WorldViewProjection
		{
			get
			{
				return this.m_worldViewProjection;
			}
		}

		// Token: 0x06000C24 RID: 3108 RVA: 0x0003D170 File Offset: 0x0003B370
		public ShaderTransforms(int maxWorldMatrices)
		{
			this.m_world = new Matrix[maxWorldMatrices];
			this.m_worldView = new Matrix[maxWorldMatrices];
			this.m_worldViewProjection = new Matrix[maxWorldMatrices];
			for (int i = 0; i < maxWorldMatrices; i++)
			{
				this.m_world[i] = Matrix.Identity;
				this.m_worldView[i] = Matrix.Identity;
				this.m_worldViewProjection[i] = Matrix.Identity;
			}
		}

		// Token: 0x06000C25 RID: 3109 RVA: 0x0003D210 File Offset: 0x0003B410
		public void UpdateMatrices(int count, bool worldView, bool viewProjection, bool worldViewProjection)
		{
			bool flag = count < 1 || count > this.MaxWorldMatrices;
			if (flag)
			{
				throw new ArgumentOutOfRangeException("count");
			}
			if (worldView)
			{
				for (int i = 0; i < count; i++)
				{
					Matrix.MultiplyRestricted(ref this.m_world[i], ref this.m_view, out this.m_worldView[i]);
				}
			}
			if (viewProjection)
			{
				Matrix.MultiplyRestricted(ref this.m_view, ref this.m_projection, out this.m_viewProjection);
			}
			bool flag2 = !worldViewProjection;
			if (!flag2)
			{
				if (worldView)
				{
					for (int j = 0; j < count; j++)
					{
						Matrix.MultiplyRestricted(ref this.m_worldView[j], ref this.m_projection, out this.m_worldViewProjection[j]);
					}
				}
				else
				{
					bool flag3 = !viewProjection;
					if (flag3)
					{
						Matrix.MultiplyRestricted(ref this.m_view, ref this.m_projection, out this.m_viewProjection);
					}
					for (int k = 0; k < count; k++)
					{
						Matrix.MultiplyRestricted(ref this.m_world[k], ref this.m_viewProjection, out this.m_worldViewProjection[k]);
					}
				}
			}
		}

		// Token: 0x0400058C RID: 1420
		private Matrix[] m_world;

		// Token: 0x0400058D RID: 1421
		private Matrix m_view = Matrix.Identity;

		// Token: 0x0400058E RID: 1422
		private Matrix m_projection = Matrix.Identity;

		// Token: 0x0400058F RID: 1423
		private Matrix[] m_worldView;

		// Token: 0x04000590 RID: 1424
		private Matrix m_viewProjection = Matrix.Identity;

		// Token: 0x04000591 RID: 1425
		private Matrix[] m_worldViewProjection;
	}
}
