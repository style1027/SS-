using System;
using System.Collections.Generic;
using Engine;
using Engine.Graphics;

namespace Game
{
	// Token: 0x02000029 RID: 41
	public class BulletBlock : FlatBlock
	{
		// Token: 0x06000146 RID: 326 RVA: 0x0000B9E5 File Offset: 0x00009BE5
		public override void GenerateTerrainVertices(BlockGeometryGenerator generator, TerrainGeometry geometry, int value, int x, int y, int z)
		{
		}

		// Token: 0x06000147 RID: 327 RVA: 0x0000B9E8 File Offset: 0x00009BE8
		public override void DrawBlock(PrimitivesRenderer3D primitivesRenderer, int value, Color color, float size, ref Matrix matrix, DrawBlockEnvironmentData environmentData)
		{
			int bulletType = (int)BulletBlock.GetBulletType(Terrain.ExtractData(value));
			float size2 = (bulletType >= 0 && bulletType < BulletBlock.m_sizes.Length) ? (size * BulletBlock.m_sizes[bulletType]) : size;
			BlocksManager.DrawFlatOrImageExtrusionBlock(primitivesRenderer, value, size2, ref matrix, null, color, false, environmentData);
		}

		// Token: 0x06000148 RID: 328 RVA: 0x0000BA30 File Offset: 0x00009C30
		public override float GetProjectilePower(int value)
		{
			int bulletType = (int)BulletBlock.GetBulletType(Terrain.ExtractData(value));
			if (bulletType < 0 || bulletType >= BulletBlock.m_weaponPowers.Length)
			{
				return 0f;
			}
			return BulletBlock.m_weaponPowers[bulletType];
		}

		// Token: 0x06000149 RID: 329 RVA: 0x0000BA64 File Offset: 0x00009C64
		public override float GetExplosionPressure(int value)
		{
			int bulletType = (int)BulletBlock.GetBulletType(Terrain.ExtractData(value));
			if (bulletType < 0 || bulletType >= BulletBlock.m_explosionPressures.Length)
			{
				return 0f;
			}
			return BulletBlock.m_explosionPressures[bulletType];
		}

		// Token: 0x0600014A RID: 330 RVA: 0x0000BA98 File Offset: 0x00009C98
		public override IEnumerable<int> GetCreativeValues()
		{
			return new BulletBlock.<GetCreativeValues>d__11(-2);
		}

		// Token: 0x0600014B RID: 331 RVA: 0x0000BAA4 File Offset: 0x00009CA4
		public override string GetDisplayName(SubsystemTerrain subsystemTerrain, int value)
		{
			int bulletType = (int)BulletBlock.GetBulletType(Terrain.ExtractData(value));
			if (bulletType < 0 || bulletType >= 3)
			{
				return string.Empty;
			}
			return LanguageControl.Get("BaseBulletBlock", bulletType + 1);
		}

		// Token: 0x0600014C RID: 332 RVA: 0x0000BAD8 File Offset: 0x00009CD8
		public override int GetFaceTextureSlot(int face, int value)
		{
			int bulletType = (int)BulletBlock.GetBulletType(Terrain.ExtractData(value));
			if (bulletType < 0 || bulletType >= BulletBlock.m_textureSlots.Length)
			{
				return 229;
			}
			return BulletBlock.m_textureSlots[bulletType];
		}

		// Token: 0x0600014D RID: 333 RVA: 0x0000BB0C File Offset: 0x00009D0C
		public static BulletBlock.BulletType GetBulletType(int data)
		{
			return (BulletBlock.BulletType)(data & 15);
		}

		// Token: 0x0600014E RID: 334 RVA: 0x0000BB12 File Offset: 0x00009D12
		public static int SetBulletType(int data, BulletBlock.BulletType bulletType)
		{
			return (data & -16) | (int)(bulletType & (BulletBlock.BulletType)15);
		}

		// Token: 0x040000B4 RID: 180
		public const int Index = 214;

		// Token: 0x040000B5 RID: 181
		public static string[] m_displayNames = new string[]
		{
			"枪弹",
			"铅弹",
			"铅弹球"
		};

		// Token: 0x040000B6 RID: 182
		public static float[] m_sizes = new float[]
		{
			1f,
			1f,
			0.33f
		};

		// Token: 0x040000B7 RID: 183
		public static int[] m_textureSlots = new int[]
		{
			229,
			231,
			229
		};

		// Token: 0x040000B8 RID: 184
		public static float[] m_weaponPowers = new float[]
		{
			80f,
			0f,
			3.6f
		};

		// Token: 0x040000B9 RID: 185
		public static float[] m_explosionPressures = new float[3];

		// Token: 0x020004E0 RID: 1248
		public enum BulletType
		{
			// Token: 0x04001C53 RID: 7251
			MusketBall,
			// Token: 0x04001C54 RID: 7252
			Buckshot,
			// Token: 0x04001C55 RID: 7253
			BuckshotBall
		}
	}
}
