using System;
using System.IO;
using SimpleJson;

namespace Game.IContentReader
{
	// Token: 0x020004A1 RID: 1185
	public class JsonObjectReader : IContentReader
	{
		// Token: 0x17000743 RID: 1859
		// (get) Token: 0x0600298F RID: 10639 RVA: 0x001537BF File Offset: 0x001519BF
		public override string Type
		{
			get
			{
				return "SimpleJson.JsonObject";
			}
		}

		// Token: 0x17000744 RID: 1860
		// (get) Token: 0x06002990 RID: 10640 RVA: 0x001537C6 File Offset: 0x001519C6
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

		// Token: 0x06002991 RID: 10641 RVA: 0x001537D6 File Offset: 0x001519D6
		public override object Get(ContentInfo[] contents)
		{
			return SimpleJson.DeserializeObject<JsonObject>(new StreamReader(contents[0].Duplicate()).ReadToEnd());
		}
	}
}
