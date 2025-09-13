using System;
using System.IO;
using SimpleJson;

namespace Game.IContentReader
{
	// Token: 0x0200049F RID: 1183
	public class JsonArrayReader : IContentReader
	{
		// Token: 0x1700073F RID: 1855
		// (get) Token: 0x06002987 RID: 10631 RVA: 0x00153759 File Offset: 0x00151959
		public override string Type
		{
			get
			{
				return "SimpleJson.JsonArray";
			}
		}

		// Token: 0x17000740 RID: 1856
		// (get) Token: 0x06002988 RID: 10632 RVA: 0x00153760 File Offset: 0x00151960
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

		// Token: 0x06002989 RID: 10633 RVA: 0x00153770 File Offset: 0x00151970
		public override object Get(ContentInfo[] contents)
		{
			return SimpleJson.DeserializeObject<JsonArray>(new StreamReader(contents[0].Duplicate()).ReadToEnd());
		}
	}
}
