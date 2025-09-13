using System;
using Engine;

namespace Game
{
	// Token: 0x02000171 RID: 369
	public class Territoriy
	{
		// Token: 0x060007FD RID: 2045 RVA: 0x000302AC File Offset: 0x0002E4AC
		public void CalculateBox(int TerritoriySize)
		{
			this.BoundBox = new BoundingBox(new Vector3((float)(this.Origin.X - 16 * TerritoriySize), (float)this.OwnChunkCoord.Y, (float)(this.Origin.Y - 16 * TerritoriySize)), new Vector3((float)(this.Origin.X + 16 * TerritoriySize + 1), (float)(this.OwnChunkCoord.Y + 32), (float)(this.Origin.Y + 16 * TerritoriySize + 1)));
			this.ViewBoundBox = new BoundingBox(new Vector3((float)(this.Origin.X - 16 * TerritoriySize - 16), (float)this.OwnChunkCoord.Y, (float)(this.Origin.Y - 16 * TerritoriySize - 16)), new Vector3((float)(this.Origin.X + 16 * TerritoriySize + 16 + 1), (float)(this.OwnChunkCoord.Y + 32), (float)(this.Origin.Y + 16 * TerritoriySize + 16 + 1)));
		}

		// Token: 0x040003C5 RID: 965
		public Point3 OwnChunkCoord;

		// Token: 0x040003C6 RID: 966
		public Point2 Origin;

		// Token: 0x040003C7 RID: 967
		public Guid OwnerGuid;

		// Token: 0x040003C8 RID: 968
		public bool AllowPlace;

		// Token: 0x040003C9 RID: 969
		public bool AllowDig;

		// Token: 0x040003CA RID: 970
		public readonly bool AllowBlockBehavior = true;

		// Token: 0x040003CB RID: 971
		public bool IsVisible;

		// Token: 0x040003CC RID: 972
		public bool ApplyToFirend;

		// Token: 0x040003CD RID: 973
		public BoundingBox BoundBox;

		// Token: 0x040003CE RID: 974
		public BoundingBox ViewBoundBox;

		// Token: 0x040003CF RID: 975
		private const int height = 32;

		// Token: 0x040003D0 RID: 976
		private const int rangeFix = 16;
	}
}
