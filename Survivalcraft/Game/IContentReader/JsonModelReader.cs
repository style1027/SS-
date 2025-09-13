using System;

namespace Game.IContentReader
{
	// Token: 0x020004A0 RID: 1184
	public class JsonModelReader : IContentReader
	{
		// Token: 0x17000741 RID: 1857
		// (get) Token: 0x0600298B RID: 10635 RVA: 0x00153791 File Offset: 0x00151991
		public override string Type
		{
			get
			{
				return "Game.JsonModel";
			}
		}

		// Token: 0x17000742 RID: 1858
		// (get) Token: 0x0600298C RID: 10636 RVA: 0x00153798 File Offset: 0x00151998
		public override string[] DefaultSuffix
		{
			get
			{
				return new string[]
				{
					"json"
				};
			}
		}

		// Token: 0x0600298D RID: 10637 RVA: 0x001537A8 File Offset: 0x001519A8
		public override object Get(ContentInfo[] contents)
		{
			return JsonModelReader.Load(contents[0].Duplicate());
		}
	}
}
