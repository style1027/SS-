using System;
using Engine;
using Engine.Graphics;

namespace Game
{
	// Token: 0x0200035A RID: 858
	public class Subtexture
	{
		// Token: 0x06001C94 RID: 7316 RVA: 0x001008B3 File Offset: 0x000FEAB3
		public Subtexture(Texture2D texture, Vector2 topLeft, Vector2 bottomRight)
		{
			this.Texture = texture;
			this.TopLeft = topLeft;
			this.BottomRight = bottomRight;
		}

		// Token: 0x040013EF RID: 5103
		public readonly Texture2D Texture;

		// Token: 0x040013F0 RID: 5104
		public readonly Vector2 TopLeft;

		// Token: 0x040013F1 RID: 5105
		public readonly Vector2 BottomRight;
	}
}
