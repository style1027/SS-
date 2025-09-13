using System;
using System.Collections.Generic;
using Engine.Graphics;

namespace Game
{
	// Token: 0x02000368 RID: 872
	public class TerrainGeometry
	{
		// Token: 0x06001D67 RID: 7527 RVA: 0x0010DD29 File Offset: 0x0010BF29
		public TerrainGeometry(Dictionary<Texture2D, TerrainGeometry[]> Draws, int slice = 0)
		{
			this.InitSubsets();
			this.Draws = Draws;
			this.slice = slice;
		}

		// Token: 0x06001D68 RID: 7528 RVA: 0x0010DD45 File Offset: 0x0010BF45
		public TerrainGeometry()
		{
			this.InitSubsets();
		}

		// Token: 0x06001D69 RID: 7529 RVA: 0x0010DD54 File Offset: 0x0010BF54
		public void InitSubsets()
		{
			this.Subsets = new TerrainGeometrySubset[7];
			for (int i = 0; i < 7; i++)
			{
				this.Subsets[i] = new TerrainGeometrySubset();
			}
			this.SubsetOpaque = this.Subsets[4];
			this.SubsetAlphaTest = this.Subsets[5];
			this.SubsetTransparent = this.Subsets[6];
			this.OpaqueSubsetsByFace = new TerrainGeometrySubset[]
			{
				this.Subsets[0],
				this.Subsets[1],
				this.Subsets[2],
				this.Subsets[3],
				this.Subsets[4],
				this.Subsets[4]
			};
			this.AlphaTestSubsetsByFace = new TerrainGeometrySubset[]
			{
				this.Subsets[5],
				this.Subsets[5],
				this.Subsets[5],
				this.Subsets[5],
				this.Subsets[5],
				this.Subsets[5]
			};
			this.TransparentSubsetsByFace = new TerrainGeometrySubset[]
			{
				this.Subsets[6],
				this.Subsets[6],
				this.Subsets[6],
				this.Subsets[6],
				this.Subsets[6],
				this.Subsets[6]
			};
		}

		// Token: 0x06001D6A RID: 7530 RVA: 0x0010DE9C File Offset: 0x0010C09C
		public TerrainGeometry GetGeometry(Texture2D texture)
		{
			if (this.Draws == null)
			{
				Console.WriteLine("Error: Draws is null.");
				return this.CreateDefaultGeometry();
			}
			if (texture == null)
			{
				Console.WriteLine("Error: texture is null.");
				return this.CreateDefaultGeometry();
			}
			TerrainGeometry[] geometries;
			if (!this.Draws.TryGetValue(texture, out geometries))
			{
				geometries = new TerrainGeometry[16];
				for (int i = 0; i < 16; i++)
				{
					TerrainGeometry t = new TerrainGeometry(this.Draws, i);
					geometries[i] = t;
				}
				this.Draws.Add(texture, geometries);
			}
			return geometries[this.slice];
		}

		// Token: 0x06001D6B RID: 7531 RVA: 0x0010DF24 File Offset: 0x0010C124
		public void Dispose()
		{
			for (int i = 0; i < this.Subsets.Length; i++)
			{
				this.Subsets[i].Dispose();
			}
			this.Draws = null;
		}

		// Token: 0x06001D6C RID: 7532 RVA: 0x0010DF58 File Offset: 0x0010C158
		private TerrainGeometry CreateDefaultGeometry()
		{
			return new TerrainGeometry();
		}

		// Token: 0x040014B9 RID: 5305
		public TerrainGeometrySubset SubsetOpaque;

		// Token: 0x040014BA RID: 5306
		public TerrainGeometrySubset SubsetAlphaTest;

		// Token: 0x040014BB RID: 5307
		public TerrainGeometrySubset SubsetTransparent;

		// Token: 0x040014BC RID: 5308
		public TerrainGeometrySubset[] OpaqueSubsetsByFace;

		// Token: 0x040014BD RID: 5309
		public TerrainGeometrySubset[] AlphaTestSubsetsByFace;

		// Token: 0x040014BE RID: 5310
		public TerrainGeometrySubset[] TransparentSubsetsByFace;

		// Token: 0x040014BF RID: 5311
		public TerrainGeometrySubset[] Subsets;

		// Token: 0x040014C0 RID: 5312
		public Dictionary<Texture2D, TerrainGeometry[]> Draws;

		// Token: 0x040014C1 RID: 5313
		public int slice;
	}
}
