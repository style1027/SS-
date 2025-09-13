using System;

namespace Game.IContentReader
{
	// Token: 0x020004A2 RID: 1186
	public class MtllibStructReader : IContentReader
	{
		// Token: 0x17000745 RID: 1861
		// (get) Token: 0x06002993 RID: 10643 RVA: 0x001537F7 File Offset: 0x001519F7
		public override string Type
		{
			get
			{
				return "Game.MtllibStruct";
			}
		}

		// Token: 0x17000746 RID: 1862
		// (get) Token: 0x06002994 RID: 10644 RVA: 0x001537FE File Offset: 0x001519FE
		public override string[] DefaultSuffix
		{
			get
			{
				return new string[]
				{
					"mtl"
				};
			}
		}

		// Token: 0x06002995 RID: 10645 RVA: 0x0015380E File Offset: 0x00151A0E
		public override object Get(ContentInfo[] contents)
		{
			return MtllibStruct.Load(contents[0].Duplicate());
		}
	}
}
