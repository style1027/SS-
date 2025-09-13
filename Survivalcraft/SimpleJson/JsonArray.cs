using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.ComponentModel;

namespace SimpleJson
{
	// Token: 0x02000007 RID: 7
	[GeneratedCode("simple-json", "1.0.0")]
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class JsonArray : List<object>
	{
		// Token: 0x06000050 RID: 80 RVA: 0x0000741C File Offset: 0x0000561C
		public JsonArray()
		{
		}

		// Token: 0x06000051 RID: 81 RVA: 0x00007424 File Offset: 0x00005624
		public JsonArray(int capacity) : base(capacity)
		{
		}

		// Token: 0x06000052 RID: 82 RVA: 0x0000742D File Offset: 0x0000562D
		public override string ToString()
		{
			return SimpleJson.SerializeObject(this) ?? string.Empty;
		}
	}
}
