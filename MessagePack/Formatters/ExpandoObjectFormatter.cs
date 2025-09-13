using System;
using System.Collections.Generic;
using System.Dynamic;

namespace MessagePack.Formatters
{
	// Token: 0x02000104 RID: 260
	public class ExpandoObjectFormatter : IMessagePackFormatter<ExpandoObject>, IMessagePackFormatter
	{
		// Token: 0x0600059C RID: 1436 RVA: 0x0001AE71 File Offset: 0x00019071
		private ExpandoObjectFormatter()
		{
		}

		// Token: 0x0600059D RID: 1437 RVA: 0x0001AE7C File Offset: 0x0001907C
		public ExpandoObject Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			if (reader.TryReadNil())
			{
				return null;
			}
			ExpandoObject expandoObject = new ExpandoObject();
			int num = reader.ReadMapHeader();
			checked
			{
				if (num > 0)
				{
					IFormatterResolver resolver = options.Resolver;
					IMessagePackFormatter<string> formatterWithVerify = resolver.GetFormatterWithVerify<string>();
					IMessagePackFormatter<object> formatterWithVerify2 = resolver.GetFormatterWithVerify<object>();
					IDictionary<string, object> dictionary = expandoObject;
					options.Security.DepthStep(ref reader);
					try
					{
						for (int i = 0; i < num; i++)
						{
							string key = formatterWithVerify.Deserialize(ref reader, options);
							object value = formatterWithVerify2.Deserialize(ref reader, options);
							dictionary.Add(key, value);
						}
					}
					finally
					{
						int depth = reader.Depth;
						reader.Depth = depth - 1;
					}
				}
				return expandoObject;
			}
		}

		// Token: 0x0600059E RID: 1438 RVA: 0x0001AF1C File Offset: 0x0001911C
		public void Serialize(ref MessagePackWriter writer, ExpandoObject value, MessagePackSerializerOptions options)
		{
			IMessagePackFormatter<string> formatterWithVerify = options.Resolver.GetFormatterWithVerify<string>();
			IMessagePackFormatter<object> formatterWithVerify2 = options.Resolver.GetFormatterWithVerify<object>();
			writer.WriteMapHeader(((ICollection<KeyValuePair<string, object>>)value).Count);
			foreach (KeyValuePair<string, object> keyValuePair in ((IEnumerable<KeyValuePair<string, object>>)value))
			{
				formatterWithVerify.Serialize(ref writer, keyValuePair.Key, options);
				formatterWithVerify2.Serialize(ref writer, keyValuePair.Value, options);
			}
		}

		// Token: 0x040001EF RID: 495
		public static readonly IMessagePackFormatter<ExpandoObject> Instance = new ExpandoObjectFormatter();
	}
}
