using System;
using System.Collections.Generic;
using Engine;
using Engine.Graphics;

namespace Game
{
	// Token: 0x020000C8 RID: 200
	public class PaintBucketBlock : BucketBlock
	{
		// Token: 0x0600041D RID: 1053 RVA: 0x00019374 File Offset: 0x00017574
		public override void Initialize()
		{
			Model model = ContentManager.Get<Model>("Models/FullBucket", null);
			Matrix boneAbsoluteTransform = BlockMesh.GetBoneAbsoluteTransform(model.FindMesh("Bucket", true).ParentBone);
			Matrix boneAbsoluteTransform2 = BlockMesh.GetBoneAbsoluteTransform(model.FindMesh("Contents", true).ParentBone);
			this.m_standaloneBucketBlockMesh.AppendModelMeshPart(model.FindMesh("Bucket", true).MeshParts[0], boneAbsoluteTransform * Matrix.CreateRotationY(MathUtils.DegToRad(180f)) * Matrix.CreateTranslation(0f, -0.3f, 0f), false, false, false, false, Color.White);
			this.m_standalonePaintBlockMesh.AppendModelMeshPart(model.FindMesh("Contents", true).MeshParts[0], boneAbsoluteTransform2 * Matrix.CreateRotationY(MathUtils.DegToRad(180f)) * Matrix.CreateTranslation(0f, -0.3f, 0f), false, false, false, false, Color.White);
			this.m_standalonePaintBlockMesh.TransformTextureCoordinates(Matrix.CreateTranslation(0.9375f, 0f, 0f), -1);
			base.Initialize();
		}

		// Token: 0x0600041E RID: 1054 RVA: 0x0001949C File Offset: 0x0001769C
		public override void DrawBlock(PrimitivesRenderer3D primitivesRenderer, int value, Color color, float size, ref Matrix matrix, DrawBlockEnvironmentData environmentData)
		{
			int color2 = PaintBucketBlock.GetColor(Terrain.ExtractData(value));
			BlocksManager.DrawMeshBlock(primitivesRenderer, this.m_standaloneBucketBlockMesh, color, 2f * size, ref matrix, environmentData);
			BlocksManager.DrawMeshBlock(primitivesRenderer, this.m_standalonePaintBlockMesh, color * SubsystemPalette.GetColor(environmentData, new int?(color2)), 2f * size, ref matrix, environmentData);
		}

		// Token: 0x0600041F RID: 1055 RVA: 0x000194F9 File Offset: 0x000176F9
		public override IEnumerable<int> GetCreativeValues()
		{
			return new PaintBucketBlock.<GetCreativeValues>d__5(-2);
		}

		// Token: 0x06000420 RID: 1056 RVA: 0x00019502 File Offset: 0x00017702
		public override IEnumerable<CraftingRecipe> GetProceduralCraftingRecipes()
		{
			return new PaintBucketBlock.<GetProceduralCraftingRecipes>d__6(-2);
		}

		// Token: 0x06000421 RID: 1057 RVA: 0x0001950C File Offset: 0x0001770C
		public override string GetDisplayName(SubsystemTerrain subsystemTerrain, int value)
		{
			int color = PaintBucketBlock.GetColor(Terrain.ExtractData(value));
			return SubsystemPalette.GetName(subsystemTerrain, new int?(color), LanguageControl.Get("BasePaintBucketBlock", 1));
		}

		// Token: 0x06000422 RID: 1058 RVA: 0x0001953C File Offset: 0x0001773C
		public override int GetDamageDestructionValue(int value)
		{
			return Terrain.MakeBlockValue(90);
		}

		// Token: 0x06000423 RID: 1059 RVA: 0x00019545 File Offset: 0x00017745
		public static int GetColor(int data)
		{
			return data & 15;
		}

		// Token: 0x06000424 RID: 1060 RVA: 0x0001954B File Offset: 0x0001774B
		public static int SetColor(int data, int color)
		{
			return (data & -16) | (color & 15);
		}

		// Token: 0x06000425 RID: 1061 RVA: 0x00019558 File Offset: 0x00017758
		public static Vector4 ColorToCmyk(int color)
		{
			int num = color & 1;
			int num2 = color >> 1 & 1;
			int num3 = color >> 2 & 1;
			int num4 = color >> 3 & 1;
			return new Vector4((float)num, (float)num2, (float)num3, (float)num4);
		}

		// Token: 0x06000426 RID: 1062 RVA: 0x00019588 File Offset: 0x00017788
		public static int CmykToColor(Vector4 cmyk)
		{
			if (cmyk.W <= 1f)
			{
				int num = (int)MathUtils.Round(MathUtils.Saturate(cmyk.X));
				int num2 = (int)MathUtils.Round(MathUtils.Saturate(cmyk.Y));
				int num3 = (int)MathUtils.Round(MathUtils.Saturate(cmyk.Z));
				int num4 = (int)MathUtils.Round(MathUtils.Saturate(cmyk.W));
				return num | num2 << 1 | num3 << 2 | num4 << 3;
			}
			return 15;
		}

		// Token: 0x06000427 RID: 1063 RVA: 0x000195FA File Offset: 0x000177FA
		public static int CombineColors(int color1, int color2)
		{
			return PaintBucketBlock.CmykToColor(PaintBucketBlock.ColorToCmyk(color1) + PaintBucketBlock.ColorToCmyk(color2));
		}

		// Token: 0x040001F7 RID: 503
		public const int Index = 129;

		// Token: 0x040001F8 RID: 504
		public BlockMesh m_standaloneBucketBlockMesh = new BlockMesh();

		// Token: 0x040001F9 RID: 505
		public BlockMesh m_standalonePaintBlockMesh = new BlockMesh();
	}
}
