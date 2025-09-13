using System;
using Engine;
using Engine.Graphics;

namespace Game
{
	// Token: 0x02000067 RID: 103
	public class ExperienceBlock : Block
	{
		// Token: 0x06000249 RID: 585 RVA: 0x0000FE3C File Offset: 0x0000E03C
		public override void Initialize()
		{
			base.Initialize();
			this.m_texture = ContentManager.Get<Texture2D>("Textures/Experience", null);
		}

		// Token: 0x0600024A RID: 586 RVA: 0x0000FE55 File Offset: 0x0000E055
		public override void GenerateTerrainVertices(BlockGeometryGenerator generator, TerrainGeometry geometry, int value, int x, int y, int z)
		{
		}

		// Token: 0x0600024B RID: 587 RVA: 0x0000FE57 File Offset: 0x0000E057
		public override int GetFaceTextureSlot(int face, int value)
		{
			return 0;
		}

		// Token: 0x0600024C RID: 588 RVA: 0x0000FE5A File Offset: 0x0000E05A
		public override int GetTextureSlotCount(int value)
		{
			return 1;
		}

		// Token: 0x0600024D RID: 589 RVA: 0x0000FE5D File Offset: 0x0000E05D
		public override void DrawBlock(PrimitivesRenderer3D primitivesRenderer, int value, Color color, float size, ref Matrix matrix, DrawBlockEnvironmentData environmentData)
		{
			BlocksManager.DrawFlatBlock(primitivesRenderer, value, size * 0.18f, ref matrix, this.m_texture, Color.White, true, environmentData);
		}

		// Token: 0x0400012E RID: 302
		public const int Index = 248;

		// Token: 0x0400012F RID: 303
		public Texture2D m_texture;
	}
}
