using System;
using Engine;
using Engine.Media;

namespace Game.IContentReader
{
	// Token: 0x0200049B RID: 1179
	public class BitmapFontReader : IContentReader
	{
		// Token: 0x17000737 RID: 1847
		// (get) Token: 0x06002977 RID: 10615 RVA: 0x00153681 File Offset: 0x00151881
		public override string Type
		{
			get
			{
				return "Engine.Media.BitmapFont";
			}
		}

		// Token: 0x17000738 RID: 1848
		// (get) Token: 0x06002978 RID: 10616 RVA: 0x00153688 File Offset: 0x00151888
		public override string[] DefaultSuffix
		{
			get
			{
				return new string[]
				{
					"lst",
					"png"
				};
			}
		}

		// Token: 0x06002979 RID: 10617 RVA: 0x001536A0 File Offset: 0x001518A0
		public override object Get(ContentInfo[] contents)
		{
			if (contents.Length != 2)
			{
				throw new Exception("not matches content count");
			}
			return BitmapFont.Initialize(contents[1].Duplicate(), contents[0].Duplicate(), new Vector2?(new Vector2(0f, -3f)));
		}
	}
}
