using System;
using System.Collections.Generic;
using Engine;
using Engine.Graphics;

namespace Game
{
	// Token: 0x020000D6 RID: 214
	public class PumpkinSoupBucketBlock : BucketBlock
	{
		// Token: 0x060004A2 RID: 1186 RVA: 0x0001B908 File Offset: 0x00019B08
		public override void Initialize()
		{
			Model model = ContentManager.Get<Model>("Models/FullBucket", null);
			Matrix boneAbsoluteTransform = BlockMesh.GetBoneAbsoluteTransform(model.FindMesh("Bucket", true).ParentBone);
			Matrix boneAbsoluteTransform2 = BlockMesh.GetBoneAbsoluteTransform(model.FindMesh("Contents", true).ParentBone);
			this.m_standaloneBlockMesh.AppendModelMeshPart(model.FindMesh("Contents", true).MeshParts[0], boneAbsoluteTransform2 * Matrix.CreateRotationY(MathUtils.DegToRad(180f)) * Matrix.CreateTranslation(0f, -0.3f, 0f), false, false, false, false, new Color(200, 130, 35));
			this.m_standaloneBlockMesh.TransformTextureCoordinates(Matrix.CreateTranslation(0.0625f, 0.4375f, 0f), -1);
			this.m_standaloneBlockMesh.AppendModelMeshPart(model.FindMesh("Bucket", true).MeshParts[0], boneAbsoluteTransform * Matrix.CreateRotationY(MathUtils.DegToRad(180f)) * Matrix.CreateTranslation(0f, -0.3f, 0f), false, false, false, false, Color.White);
			base.Initialize();
		}

		// Token: 0x060004A3 RID: 1187 RVA: 0x0001BA39 File Offset: 0x00019C39
		public override void DrawBlock(PrimitivesRenderer3D primitivesRenderer, int value, Color color, float size, ref Matrix matrix, DrawBlockEnvironmentData environmentData)
		{
			BlocksManager.DrawMeshBlock(primitivesRenderer, this.m_standaloneBlockMesh, color, 2f * size, ref matrix, environmentData);
		}

		// Token: 0x060004A4 RID: 1188 RVA: 0x0001BA54 File Offset: 0x00019C54
		public override int GetDamageDestructionValue(int value)
		{
			return 252;
		}

		// Token: 0x060004A5 RID: 1189 RVA: 0x0001BA5B File Offset: 0x00019C5B
		public override IEnumerable<CraftingRecipe> GetProceduralCraftingRecipes()
		{
			PumpkinSoupBucketBlock.<GetProceduralCraftingRecipes>d__5 <GetProceduralCraftingRecipes>d__ = new PumpkinSoupBucketBlock.<GetProceduralCraftingRecipes>d__5(-2);
			<GetProceduralCraftingRecipes>d__.<>4__this = this;
			return <GetProceduralCraftingRecipes>d__;
		}

		// Token: 0x04000220 RID: 544
		public const int Index = 251;

		// Token: 0x04000221 RID: 545
		public BlockMesh m_standaloneBlockMesh = new BlockMesh();
	}
}
