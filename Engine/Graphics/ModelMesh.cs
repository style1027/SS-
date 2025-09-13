using System;
using System.Collections.Generic;

namespace Engine.Graphics
{
	// Token: 0x02000128 RID: 296
	public class ModelMesh : IDisposable
	{
		// Token: 0x1700015C RID: 348
		// (get) Token: 0x06000B45 RID: 2885 RVA: 0x0003965D File Offset: 0x0003785D
		// (set) Token: 0x06000B46 RID: 2886 RVA: 0x00039665 File Offset: 0x00037865
		public string Name { get; set; }

		// Token: 0x1700015D RID: 349
		// (get) Token: 0x06000B47 RID: 2887 RVA: 0x0003966E File Offset: 0x0003786E
		// (set) Token: 0x06000B48 RID: 2888 RVA: 0x00039676 File Offset: 0x00037876
		public ModelBone ParentBone { get; set; }

		// Token: 0x1700015E RID: 350
		// (get) Token: 0x06000B49 RID: 2889 RVA: 0x00039680 File Offset: 0x00037880
		// (set) Token: 0x06000B4A RID: 2890 RVA: 0x00039698 File Offset: 0x00037898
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

		// Token: 0x1700015F RID: 351
		// (get) Token: 0x06000B4B RID: 2891 RVA: 0x000396A2 File Offset: 0x000378A2
		public ReadOnlyList<ModelMeshPart> MeshParts
		{
			get
			{
				return new ReadOnlyList<ModelMeshPart>(this.m_meshParts);
			}
		}

		// Token: 0x06000B4D RID: 2893 RVA: 0x000396C4 File Offset: 0x000378C4
		public void Dispose()
		{
			Utilities.DisposeCollection<ModelMeshPart>(this.m_meshParts);
		}

		// Token: 0x06000B4E RID: 2894 RVA: 0x000396D4 File Offset: 0x000378D4
		public ModelMeshPart NewMeshPart(VertexBuffer vertexBuffer, IndexBuffer indexBuffer, int startIndex, int indicesCount, BoundingBox boundingBox)
		{
			bool flag = vertexBuffer == null;
			if (flag)
			{
				throw new ArgumentNullException("vertexBuffer");
			}
			bool flag2 = indexBuffer == null;
			if (flag2)
			{
				throw new ArgumentNullException("indexBuffer");
			}
			bool flag3 = startIndex < 0 || indicesCount < 0 || startIndex + indicesCount > indexBuffer.IndicesCount;
			if (flag3)
			{
				throw new InvalidOperationException("Specified range is outside of index buffer.");
			}
			ModelMeshPart modelMeshPart = new ModelMeshPart();
			this.m_meshParts.Add(modelMeshPart);
			modelMeshPart.VertexBuffer = vertexBuffer;
			modelMeshPart.IndexBuffer = indexBuffer;
			modelMeshPart.StartIndex = startIndex;
			modelMeshPart.IndicesCount = indicesCount;
			modelMeshPart.BoundingBox = boundingBox;
			return modelMeshPart;
		}

		// Token: 0x040004DB RID: 1243
		public List<ModelMeshPart> m_meshParts = new List<ModelMeshPart>();

		// Token: 0x040004DC RID: 1244
		public BoundingBox m_boundingBox;
	}
}
