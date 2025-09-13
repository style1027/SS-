using System;
using System.Xml.Linq;

namespace Game.IContentReader
{
	// Token: 0x020004AA RID: 1194
	public class XmlReader : IContentReader
	{
		// Token: 0x17000755 RID: 1877
		// (get) Token: 0x060029B3 RID: 10675 RVA: 0x00153A38 File Offset: 0x00151C38
		public override string Type
		{
			get
			{
				return "System.Xml.Linq.XElement";
			}
		}

		// Token: 0x17000756 RID: 1878
		// (get) Token: 0x060029B4 RID: 10676 RVA: 0x00153A3F File Offset: 0x00151C3F
		public override string[] DefaultSuffix
		{
			get
			{
				return new string[]
				{
					"xml",
					"xdb"
				};
			}
		}

		// Token: 0x060029B5 RID: 10677 RVA: 0x00153A57 File Offset: 0x00151C57
		public override object Get(ContentInfo[] contents)
		{
			return XElement.Load(contents[0].Duplicate());
		}
	}
}
