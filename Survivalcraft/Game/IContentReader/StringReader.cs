using System;
using System.IO;

namespace Game.IContentReader
{
	// Token: 0x020004A7 RID: 1191
	public class StringReader : IContentReader
	{
		// Token: 0x1700074F RID: 1871
		// (get) Token: 0x060029A7 RID: 10663 RVA: 0x00153950 File Offset: 0x00151B50
		public override string Type
		{
			get
			{
				return "System.String";
			}
		}

		// Token: 0x17000750 RID: 1872
		// (get) Token: 0x060029A8 RID: 10664 RVA: 0x00153957 File Offset: 0x00151B57
		public override string[] DefaultSuffix
		{
			get
			{
				return new string[]
				{
					"txt"
				};
			}
		}

		// Token: 0x060029A9 RID: 10665 RVA: 0x00153967 File Offset: 0x00151B67
		public override object Get(ContentInfo[] contents)
		{
			return new StreamReader(contents[0].Duplicate()).ReadToEnd();
		}
	}
}
