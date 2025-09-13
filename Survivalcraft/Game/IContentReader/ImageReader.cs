using System;
using Engine.Media;

namespace Game.IContentReader
{
	// Token: 0x0200049E RID: 1182
	public class ImageReader : IContentReader
	{
		// Token: 0x1700073D RID: 1853
		// (get) Token: 0x06002983 RID: 10627 RVA: 0x0015371B File Offset: 0x0015191B
		public override string Type
		{
			get
			{
				return "Engine.Media.Image";
			}
		}

		// Token: 0x1700073E RID: 1854
		// (get) Token: 0x06002984 RID: 10628 RVA: 0x00153722 File Offset: 0x00151922
		public override string[] DefaultSuffix
		{
			get
			{
				return new string[]
				{
					"png",
					"jpeg",
					"jpg"
				};
			}
		}

		// Token: 0x06002985 RID: 10629 RVA: 0x00153742 File Offset: 0x00151942
		public override object Get(ContentInfo[] contents)
		{
			return Image.Load(contents[0].Duplicate());
		}
	}
}
