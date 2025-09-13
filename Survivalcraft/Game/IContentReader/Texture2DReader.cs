using System;
using Engine.Graphics;

namespace Game.IContentReader
{
	// Token: 0x020004A9 RID: 1193
	public class Texture2DReader : IContentReader
	{
		// Token: 0x17000753 RID: 1875
		// (get) Token: 0x060029AF RID: 10671 RVA: 0x001539F8 File Offset: 0x00151BF8
		public override string Type
		{
			get
			{
				return "Engine.Graphics.Texture2D";
			}
		}

		// Token: 0x17000754 RID: 1876
		// (get) Token: 0x060029B0 RID: 10672 RVA: 0x001539FF File Offset: 0x00151BFF
		public override string[] DefaultSuffix
		{
			get
			{
				return new string[]
				{
					"png",
					"jpg",
					"jpeg"
				};
			}
		}

		// Token: 0x060029B1 RID: 10673 RVA: 0x00153A1F File Offset: 0x00151C1F
		public override object Get(ContentInfo[] contents)
		{
			return Texture2D.Load(contents[0].Duplicate(), false, 1);
		}
	}
}
