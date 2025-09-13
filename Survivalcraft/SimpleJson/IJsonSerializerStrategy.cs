using System;
using System.CodeDom.Compiler;

namespace SimpleJson
{
	// Token: 0x02000006 RID: 6
	[GeneratedCode("simple-json", "1.0.0")]
	public interface IJsonSerializerStrategy
	{
		// Token: 0x0600004E RID: 78
		bool TrySerializeNonPrimitiveObject(object input, out object output);

		// Token: 0x0600004F RID: 79
		object DeserializeObject(object value, Type type);
	}
}
