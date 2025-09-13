using System;
using Engine;
using Engine.Graphics;

namespace Game
{
	// Token: 0x020000B8 RID: 184
	public class MilkBucketBlock : BucketBlock
	{
		// Token: 0x060003D0 RID: 976 RVA: 0x00018110 File Offset: 0x00016310
		public override void Initialize()
		{
			Model model = ContentManager.Get<Model>("Models/FullBucket", null);
			Matrix boneAbsoluteTransform = BlockMesh.GetBoneAbsoluteTransform(model.FindMesh("Bucket", true).ParentBone);
			Matrix boneAbsoluteTransform2 = BlockMesh.GetBoneAbsoluteTransform(model.FindMesh("Contents", true).ParentBone);
			this.m_standaloneBlockMesh.AppendModelMeshPart(model.FindMesh("Contents", true).MeshParts[0], boneAbsoluteTransform2 * Matrix.CreateRotationY(MathUtils.DegToRad(180f)) * Matrix.CreateTranslation(0f, -0.3f, 0f), false, false, false, false, Color.White);
			this.m_standaloneBlockMesh.TransformTextureCoordinates(Matrix.CreateTranslation(0.9375f, 0f, 0f), -1);
			this.m_standaloneBlockMesh.AppendModelMeshPart(model.FindMesh("Bucket", true).MeshParts[0], boneAbsoluteTransform * Matrix.CreateRotationY(MathUtils.DegToRad(180f)) * Matrix.CreateTranslation(0f, -0.3f, 0f), false, false, false, false, Color.White);
			base.Initialize();
		}

		// Token: 0x060003D1 RID: 977 RVA: 0x00018235 File Offset: 0x00016435
		public override void DrawBlock(PrimitivesRenderer3D primitivesRenderer, int value, Color color, float size, ref Matrix matrix, DrawBlockEnvironmentData environmentData)
		{
			BlocksManager.DrawMeshBlock(primitivesRenderer, this.m_standaloneBlockMesh, color, 2f * size, ref matrix, environmentData);
		}

		// Token: 0x060003D2 RID: 978 RVA: 0x00018250 File Offset: 0x00016450
		public override int GetDamageDestructionValue(int value)
		{
			return 245;
		}

		// Token: 0x040001D9 RID: 473
		public const int Index = 110;

		// Token: 0x040001DA RID: 474
		public BlockMesh m_standaloneBlockMesh = new BlockMesh();
	}
}
