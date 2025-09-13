using System;
using Engine;
using Engine.Graphics;

namespace Game
{
	// Token: 0x02000065 RID: 101
	public class EmptyBucketBlock : BucketBlock
	{
		// Token: 0x06000243 RID: 579 RVA: 0x0000FD10 File Offset: 0x0000DF10
		public override void Initialize()
		{
			Model model = ContentManager.Get<Model>("Models/EmptyBucket", null);
			Matrix boneAbsoluteTransform = BlockMesh.GetBoneAbsoluteTransform(model.FindMesh("Bucket", true).ParentBone);
			this.m_standaloneBlockMesh.AppendModelMeshPart(model.FindMesh("Bucket", true).MeshParts[0], boneAbsoluteTransform * Matrix.CreateRotationY(MathUtils.DegToRad(180f)) * Matrix.CreateTranslation(0f, -0.3f, 0f), false, false, false, false, Color.White);
			base.Initialize();
		}

		// Token: 0x06000244 RID: 580 RVA: 0x0000FDA2 File Offset: 0x0000DFA2
		public override void DrawBlock(PrimitivesRenderer3D primitivesRenderer, int value, Color color, float size, ref Matrix matrix, DrawBlockEnvironmentData environmentData)
		{
			BlocksManager.DrawMeshBlock(primitivesRenderer, this.m_standaloneBlockMesh, color, 2f * size, ref matrix, environmentData);
		}

		// Token: 0x0400012C RID: 300
		public const int Index = 90;

		// Token: 0x0400012D RID: 301
		public BlockMesh m_standaloneBlockMesh = new BlockMesh();
	}
}
