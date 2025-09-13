using System;
using System.Collections.Generic;
using Engine;
using Engine.Graphics;

namespace Game
{
	// Token: 0x02000100 RID: 256
	public class SoilBlock : CubeBlock
	{
		// Token: 0x06000538 RID: 1336 RVA: 0x0001E460 File Offset: 0x0001C660
		public override int GetFaceTextureSlot(int face, int value)
		{
			int nitrogen = SoilBlock.GetNitrogen(Terrain.ExtractData(value));
			if (face != 4)
			{
				return 2;
			}
			if (nitrogen <= 0)
			{
				return 37;
			}
			return 53;
		}

		// Token: 0x06000539 RID: 1337 RVA: 0x0001E488 File Offset: 0x0001C688
		public static bool GetHydration(int data)
		{
			return (data & 1) != 0;
		}

		// Token: 0x0600053A RID: 1338 RVA: 0x0001E490 File Offset: 0x0001C690
		public static int GetNitrogen(int data)
		{
			return data >> 1 & 3;
		}

		// Token: 0x0600053B RID: 1339 RVA: 0x0001E497 File Offset: 0x0001C697
		public static int SetHydration(int data, bool hydration)
		{
			if (!hydration)
			{
				return data & -2;
			}
			return data | 1;
		}

		// Token: 0x0600053C RID: 1340 RVA: 0x0001E4A4 File Offset: 0x0001C6A4
		public static int SetNitrogen(int data, int nitrogen)
		{
			nitrogen = MathUtils.Clamp(nitrogen, 0, 3);
			return (data & -7) | (nitrogen & 3) << 1;
		}

		// Token: 0x0600053D RID: 1341 RVA: 0x0001E4BA File Offset: 0x0001C6BA
		public override IEnumerable<int> GetCreativeValues()
		{
			SoilBlock.<GetCreativeValues>d__8 <GetCreativeValues>d__ = new SoilBlock.<GetCreativeValues>d__8(-2);
			<GetCreativeValues>d__.<>4__this = this;
			return <GetCreativeValues>d__;
		}

		// Token: 0x0600053E RID: 1342 RVA: 0x0001E4CC File Offset: 0x0001C6CC
		public override string GetDisplayName(SubsystemTerrain subsystemTerrain, int value)
		{
			int data = Terrain.ExtractData(value);
			int nitrogen = SoilBlock.GetNitrogen(data);
			bool hydration = SoilBlock.GetHydration(data);
			if (nitrogen > 0 && hydration)
			{
				LanguageControl.Get(SoilBlock.fName, 2);
				return LanguageControl.Get(SoilBlock.fName, 1);
			}
			if (nitrogen > 0)
			{
				LanguageControl.Get(SoilBlock.fName, 2);
				return LanguageControl.Get(SoilBlock.fName, 2);
			}
			if (hydration)
			{
				return LanguageControl.Get(SoilBlock.fName, 3);
			}
			return LanguageControl.Get(SoilBlock.fName, 4);
		}

		// Token: 0x0600053F RID: 1343 RVA: 0x0001E544 File Offset: 0x0001C744
		public override void GenerateTerrainVertices(BlockGeometryGenerator generator, TerrainGeometry geometry, int value, int x, int y, int z)
		{
			Color color = SoilBlock.GetHydration(Terrain.ExtractData(value)) ? new Color(180, 170, 150) : Color.White;
			generator.GenerateCubeVertices(this, value, x, y, z, 0.9375f, 0.9375f, 0.9375f, 0.9375f, color, color, color, color, color, -1, geometry.OpaqueSubsetsByFace);
		}

		// Token: 0x06000540 RID: 1344 RVA: 0x0001E5A8 File Offset: 0x0001C7A8
		public override void DrawBlock(PrimitivesRenderer3D primitivesRenderer, int value, Color color, float size, ref Matrix matrix, DrawBlockEnvironmentData environmentData)
		{
			Color c = SoilBlock.GetHydration(Terrain.ExtractData(value)) ? new Color(180, 170, 150) : Color.White;
			base.DrawBlock(primitivesRenderer, value, color * c, size, ref matrix, environmentData);
		}

		// Token: 0x06000541 RID: 1345 RVA: 0x0001E5F3 File Offset: 0x0001C7F3
		public override BoundingBox[] GetCustomCollisionBoxes(SubsystemTerrain terrain, int value)
		{
			return SoilBlock.m_collisionBoxes;
		}

		// Token: 0x06000542 RID: 1346 RVA: 0x0001E5FA File Offset: 0x0001C7FA
		public override bool IsFaceTransparent(SubsystemTerrain subsystemTerrain, int face, int value)
		{
			return face != 5;
		}

		// Token: 0x04000267 RID: 615
		public const int Index = 168;

		// Token: 0x04000268 RID: 616
		public new static string fName = "SoilBlock";

		// Token: 0x04000269 RID: 617
		public static BoundingBox[] m_collisionBoxes = new BoundingBox[]
		{
			new BoundingBox(new Vector3(0f, 0f, 0f), new Vector3(1f, 0.9375f, 1f))
		};
	}
}
