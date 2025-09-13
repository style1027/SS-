using System;
using System.Collections.Generic;
using Engine;
using Engine.Graphics;

namespace Game
{
	// Token: 0x02000012 RID: 18
	public class ArrowBlock : Block
	{
		// Token: 0x060000CB RID: 203 RVA: 0x00009728 File Offset: 0x00007928
		public override void Initialize()
		{
			Model model = ContentManager.Get<Model>("Models/Arrows", null);
			foreach (int enumValue in EnumUtils.GetEnumValues(typeof(ArrowBlock.ArrowType)))
			{
				if (enumValue > 15)
				{
					throw new InvalidOperationException("Too many arrow types.");
				}
				Matrix boneAbsoluteTransform = BlockMesh.GetBoneAbsoluteTransform(model.FindMesh(ArrowBlock.m_shaftNames[enumValue], true).ParentBone);
				Matrix boneAbsoluteTransform2 = BlockMesh.GetBoneAbsoluteTransform(model.FindMesh(ArrowBlock.m_stabilizerNames[enumValue], true).ParentBone);
				Matrix boneAbsoluteTransform3 = BlockMesh.GetBoneAbsoluteTransform(model.FindMesh(ArrowBlock.m_tipNames[enumValue], true).ParentBone);
				BlockMesh blockMesh = new BlockMesh();
				blockMesh.AppendModelMeshPart(model.FindMesh(ArrowBlock.m_tipNames[enumValue], true).MeshParts[0], boneAbsoluteTransform3 * Matrix.CreateTranslation(0f, ArrowBlock.m_offsets[enumValue], 0f), false, false, false, false, Color.White);
				blockMesh.TransformTextureCoordinates(Matrix.CreateTranslation((float)(ArrowBlock.m_tipTextureSlots[enumValue] % 16) / 16f, (float)(ArrowBlock.m_tipTextureSlots[enumValue] / 16) / 16f, 0f), -1);
				BlockMesh blockMesh2 = new BlockMesh();
				blockMesh2.AppendModelMeshPart(model.FindMesh(ArrowBlock.m_shaftNames[enumValue], true).MeshParts[0], boneAbsoluteTransform * Matrix.CreateTranslation(0f, ArrowBlock.m_offsets[enumValue], 0f), false, false, false, false, Color.White);
				blockMesh2.TransformTextureCoordinates(Matrix.CreateTranslation((float)(ArrowBlock.m_shaftTextureSlots[enumValue] % 16) / 16f, (float)(ArrowBlock.m_shaftTextureSlots[enumValue] / 16) / 16f, 0f), -1);
				BlockMesh blockMesh3 = new BlockMesh();
				blockMesh3.AppendModelMeshPart(model.FindMesh(ArrowBlock.m_stabilizerNames[enumValue], true).MeshParts[0], boneAbsoluteTransform2 * Matrix.CreateTranslation(0f, ArrowBlock.m_offsets[enumValue], 0f), false, false, true, false, Color.White);
				blockMesh3.TransformTextureCoordinates(Matrix.CreateTranslation((float)(ArrowBlock.m_stabilizerTextureSlots[enumValue] % 16) / 16f, (float)(ArrowBlock.m_stabilizerTextureSlots[enumValue] / 16) / 16f, 0f), -1);
				BlockMesh blockMesh4 = new BlockMesh();
				blockMesh4.AppendBlockMesh(blockMesh);
				blockMesh4.AppendBlockMesh(blockMesh2);
				blockMesh4.AppendBlockMesh(blockMesh3);
				this.m_standaloneBlockMeshes.Add(blockMesh4);
			}
			base.Initialize();
		}

		// Token: 0x060000CC RID: 204 RVA: 0x000099B8 File Offset: 0x00007BB8
		public override void GenerateTerrainVertices(BlockGeometryGenerator generator, TerrainGeometry geometry, int value, int x, int y, int z)
		{
		}

		// Token: 0x060000CD RID: 205 RVA: 0x000099BC File Offset: 0x00007BBC
		public override void DrawBlock(PrimitivesRenderer3D primitivesRenderer, int value, Color color, float size, ref Matrix matrix, DrawBlockEnvironmentData environmentData)
		{
			int arrowType = (int)ArrowBlock.GetArrowType(Terrain.ExtractData(value));
			if (arrowType >= 0 && arrowType < this.m_standaloneBlockMeshes.Count)
			{
				BlocksManager.DrawMeshBlock(primitivesRenderer, this.m_standaloneBlockMeshes[arrowType], color, 2f * size, ref matrix, environmentData);
			}
		}

		// Token: 0x060000CE RID: 206 RVA: 0x00009A08 File Offset: 0x00007C08
		public override float GetProjectilePower(int value)
		{
			int arrowType = (int)ArrowBlock.GetArrowType(Terrain.ExtractData(value));
			if (arrowType < 0 || arrowType >= ArrowBlock.m_weaponPowers.Length)
			{
				return 0f;
			}
			return ArrowBlock.m_weaponPowers[arrowType];
		}

		// Token: 0x060000CF RID: 207 RVA: 0x00009A3C File Offset: 0x00007C3C
		public override float GetExplosionPressure(int value)
		{
			int arrowType = (int)ArrowBlock.GetArrowType(Terrain.ExtractData(value));
			if (arrowType < 0 || arrowType >= ArrowBlock.m_explosionPressures.Length)
			{
				return 0f;
			}
			return ArrowBlock.m_explosionPressures[arrowType];
		}

		// Token: 0x060000D0 RID: 208 RVA: 0x00009A70 File Offset: 0x00007C70
		public override float GetIconViewScale(int value, DrawBlockEnvironmentData environmentData)
		{
			int arrowType = (int)ArrowBlock.GetArrowType(Terrain.ExtractData(value));
			if (arrowType < 0 || arrowType >= ArrowBlock.m_iconViewScales.Length)
			{
				return 1f;
			}
			return ArrowBlock.m_iconViewScales[arrowType];
		}

		// Token: 0x060000D1 RID: 209 RVA: 0x00009AA4 File Offset: 0x00007CA4
		public override IEnumerable<int> GetCreativeValues()
		{
			return new ArrowBlock.<GetCreativeValues>d__21(-2);
		}

		// Token: 0x060000D2 RID: 210 RVA: 0x00009AB0 File Offset: 0x00007CB0
		public override string GetDisplayName(SubsystemTerrain subsystemTerrain, int value)
		{
			int arrowType = (int)ArrowBlock.GetArrowType(Terrain.ExtractData(value));
			if (arrowType < 0 || arrowType >= 9)
			{
				return string.Empty;
			}
			return LanguageControl.Get("BaseArrowBlock", arrowType + 1);
		}

		// Token: 0x060000D3 RID: 211 RVA: 0x00009AE5 File Offset: 0x00007CE5
		public static ArrowBlock.ArrowType GetArrowType(int data)
		{
			return (ArrowBlock.ArrowType)(data & 15);
		}

		// Token: 0x060000D4 RID: 212 RVA: 0x00009AEB File Offset: 0x00007CEB
		public static int SetArrowType(int data, ArrowBlock.ArrowType arrowType)
		{
			return (data & -16) | (int)(arrowType & (ArrowBlock.ArrowType)15);
		}

		// Token: 0x060000D6 RID: 214 RVA: 0x00009B0C File Offset: 0x00007D0C
		// Note: this type is marked as 'beforefieldinit'.
		static ArrowBlock()
		{
			float[] array = new float[9];
			array[7] = 40f;
			ArrowBlock.m_explosionPressures = array;
		}

		// Token: 0x0400007C RID: 124
		public const int Index = 192;

		// Token: 0x0400007D RID: 125
		public List<BlockMesh> m_standaloneBlockMeshes = new List<BlockMesh>();

		// Token: 0x0400007E RID: 126
		public static int[] m_order = new int[]
		{
			0,
			1,
			8,
			2,
			3,
			4,
			5,
			6,
			7
		};

		// Token: 0x0400007F RID: 127
		public static string[] m_tipNames = new string[]
		{
			"ArrowTip",
			"ArrowTip",
			"ArrowTip",
			"ArrowTip",
			"ArrowFireTip",
			"BoltTip",
			"BoltTip",
			"BoltExplosiveTip",
			"ArrowTip"
		};

		// Token: 0x04000080 RID: 128
		public static int[] m_tipTextureSlots = new int[]
		{
			47,
			1,
			63,
			182,
			62,
			63,
			182,
			183,
			79
		};

		// Token: 0x04000081 RID: 129
		public static string[] m_shaftNames = new string[]
		{
			"ArrowShaft",
			"ArrowShaft",
			"ArrowShaft",
			"ArrowShaft",
			"ArrowShaft",
			"BoltShaft",
			"BoltShaft",
			"BoltShaft",
			"ArrowShaft"
		};

		// Token: 0x04000082 RID: 130
		public static int[] m_shaftTextureSlots = new int[]
		{
			4,
			4,
			4,
			4,
			4,
			63,
			63,
			63,
			4
		};

		// Token: 0x04000083 RID: 131
		public static string[] m_stabilizerNames = new string[]
		{
			"ArrowStabilizer",
			"ArrowStabilizer",
			"ArrowStabilizer",
			"ArrowStabilizer",
			"ArrowStabilizer",
			"BoltStabilizer",
			"BoltStabilizer",
			"BoltStabilizer",
			"ArrowStabilizer"
		};

		// Token: 0x04000084 RID: 132
		public static int[] m_stabilizerTextureSlots = new int[]
		{
			15,
			15,
			15,
			15,
			15,
			63,
			63,
			63,
			15
		};

		// Token: 0x04000085 RID: 133
		public static string[] m_displayNames = new string[]
		{
			"木尖箭头",
			"石尖箭头",
			"铁尖箭头",
			"钻石尖箭头",
			"火尖箭头",
			"铁螺栓",
			"钻石尖螺栓",
			"爆炸螺栓",
			"铜尖箭头"
		};

		// Token: 0x04000086 RID: 134
		public static float[] m_offsets = new float[]
		{
			-0.5f,
			-0.5f,
			-0.5f,
			-0.5f,
			-0.5f,
			-0.3f,
			-0.3f,
			-0.3f,
			-0.5f
		};

		// Token: 0x04000087 RID: 135
		public static float[] m_weaponPowers = new float[]
		{
			5f,
			7f,
			14f,
			18f,
			4f,
			28f,
			36f,
			8f,
			10f
		};

		// Token: 0x04000088 RID: 136
		public static float[] m_iconViewScales = new float[]
		{
			0.8f,
			0.8f,
			0.8f,
			0.8f,
			0.8f,
			1.1f,
			1.1f,
			1.1f,
			0.8f
		};

		// Token: 0x04000089 RID: 137
		public static float[] m_explosionPressures;

		// Token: 0x020004DD RID: 1245
		public enum ArrowType
		{
			// Token: 0x04001C41 RID: 7233
			WoodenArrow,
			// Token: 0x04001C42 RID: 7234
			StoneArrow,
			// Token: 0x04001C43 RID: 7235
			IronArrow,
			// Token: 0x04001C44 RID: 7236
			DiamondArrow,
			// Token: 0x04001C45 RID: 7237
			FireArrow,
			// Token: 0x04001C46 RID: 7238
			IronBolt,
			// Token: 0x04001C47 RID: 7239
			DiamondBolt,
			// Token: 0x04001C48 RID: 7240
			ExplosiveBolt,
			// Token: 0x04001C49 RID: 7241
			CopperArrow
		}
	}
}
