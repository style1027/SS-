using System;
using System.Collections.Generic;

namespace Engine.Graphics
{
	// Token: 0x02000127 RID: 295
	public class ModelBone
	{
		// Token: 0x17000156 RID: 342
		// (get) Token: 0x06000B39 RID: 2873 RVA: 0x000395D5 File Offset: 0x000377D5
		// (set) Token: 0x06000B3A RID: 2874 RVA: 0x000395DD File Offset: 0x000377DD
		public Model Model { get; set; }

		// Token: 0x17000157 RID: 343
		// (get) Token: 0x06000B3B RID: 2875 RVA: 0x000395E6 File Offset: 0x000377E6
		// (set) Token: 0x06000B3C RID: 2876 RVA: 0x000395EE File Offset: 0x000377EE
		public int Index { get; set; }

		// Token: 0x17000158 RID: 344
		// (get) Token: 0x06000B3D RID: 2877 RVA: 0x000395F7 File Offset: 0x000377F7
		// (set) Token: 0x06000B3E RID: 2878 RVA: 0x000395FF File Offset: 0x000377FF
		public string Name { get; set; }

		// Token: 0x17000159 RID: 345
		// (get) Token: 0x06000B3F RID: 2879 RVA: 0x00039608 File Offset: 0x00037808
		// (set) Token: 0x06000B40 RID: 2880 RVA: 0x00039620 File Offset: 0x00037820
		public Matrix Transform
		{
			get
			{
				return this.m_transform;
			}
			set
			{
				this.m_transform = value;
			}
		}

		// Token: 0x1700015A RID: 346
		// (get) Token: 0x06000B41 RID: 2881 RVA: 0x0003962A File Offset: 0x0003782A
		// (set) Token: 0x06000B42 RID: 2882 RVA: 0x00039632 File Offset: 0x00037832
		public ModelBone ParentBone { get; set; }

		// Token: 0x1700015B RID: 347
		// (get) Token: 0x06000B43 RID: 2883 RVA: 0x0003963B File Offset: 0x0003783B
		public ReadOnlyList<ModelBone> ChildBones
		{
			get
			{
				return new ReadOnlyList<ModelBone>(this.m_childBones);
			}
		}

		// Token: 0x040004D5 RID: 1237
		public List<ModelBone> m_childBones = new List<ModelBone>();

		// Token: 0x040004D6 RID: 1238
		public Matrix m_transform;
	}
}
