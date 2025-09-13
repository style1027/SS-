using System;
using System.Collections.Generic;

namespace Engine.Media
{
	// Token: 0x02000104 RID: 260
	public class ModelMeshData
	{
		// Token: 0x040003EC RID: 1004
		public string Name;

		// Token: 0x040003ED RID: 1005
		public int ParentBoneIndex;

		// Token: 0x040003EE RID: 1006
		public List<ModelMeshPartData> MeshParts = new List<ModelMeshPartData>();

		// Token: 0x040003EF RID: 1007
		public BoundingBox BoundingBox;
	}
}
