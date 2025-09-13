using System;
using Engine;
using Engine.Graphics;

namespace Game.IContentReader
{
	// Token: 0x020004A8 RID: 1192
	public class SubtextureReader : IContentReader
	{
		// Token: 0x17000751 RID: 1873
		// (get) Token: 0x060029AB RID: 10667 RVA: 0x00153983 File Offset: 0x00151B83
		public override string[] DefaultSuffix
		{
			get
			{
				return new string[]
				{
					"png",
					"txt"
				};
			}
		}

		// Token: 0x17000752 RID: 1874
		// (get) Token: 0x060029AC RID: 10668 RVA: 0x0015399B File Offset: 0x00151B9B
		public override string Type
		{
			get
			{
				return "Game.Subtexture";
			}
		}

		// Token: 0x060029AD RID: 10669 RVA: 0x001539A4 File Offset: 0x00151BA4
		public override object Get(ContentInfo[] contents)
		{
			if (contents[0].ContentPath.Contains("Textures/Atlas/"))
			{
				return TextureAtlasManager.GetSubtexture(contents[0].ContentPath);
			}
			return new Subtexture(ContentManager.Get<Texture2D>(contents[0].ContentPath, null), Vector2.Zero, Vector2.One);
		}
	}
}
