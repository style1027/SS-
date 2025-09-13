using System;
using System.Collections;
using System.Collections.Generic;

namespace MessagePack.Formatters
{
	// Token: 0x020000EA RID: 234
	public sealed class NonGenericInterfaceDictionaryFormatter : IMessagePackFormatter<IDictionary>, IMessagePackFormatter
	{
		// Token: 0x06000536 RID: 1334 RVA: 0x0001A260 File Offset: 0x00018460
		private NonGenericInterfaceDictionaryFormatter()
		{
		}

		// Token: 0x06000537 RID: 1335 RVA: 0x0001A268 File Offset: 0x00018468
		public void Serialize(ref MessagePackWriter writer, IDictionary value, MessagePackSerializerOptions options)
		{
			if (value == null)
			{
				writer.WriteNil();
				return;
			}
			IMessagePackFormatter<object> formatterWithVerify = options.Resolver.GetFormatterWithVerify<object>();
			writer.WriteMapHeader(value.Count);
			foreach (object obj in value)
			{
				DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
				writer.CancellationToken.ThrowIfCancellationRequested();
				formatterWithVerify.Serialize(ref writer, dictionaryEntry.Key, options);
				formatterWithVerify.Serialize(ref writer, dictionaryEntry.Value, options);
			}
		}

		// Token: 0x06000538 RID: 1336 RVA: 0x0001A308 File Offset: 0x00018508
		public IDictionary Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			if (reader.TryReadNil())
			{
				return null;
			}
			IMessagePackFormatter<object> formatterWithVerify = options.Resolver.GetFormatterWithVerify<object>();
			int num = reader.ReadMapHeader();
			Dictionary<object, object> dictionary = new Dictionary<object, object>(num, options.Security.GetEqualityComparer<object>());
			options.Security.DepthStep(ref reader);
			checked
			{
				try
				{
					for (int i = 0; i < num; i++)
					{
						reader.CancellationToken.ThrowIfCancellationRequested();
						object key = formatterWithVerify.Deserialize(ref reader, options);
						object value = formatterWithVerify.Deserialize(ref reader, options);
						dictionary.Add(key, value);
					}
				}
				finally
				{
					int depth = reader.Depth;
					reader.Depth = depth - 1;
				}
				return dictionary;
			}
		}

		// Token: 0x040001E3 RID: 483
		public static readonly IMessagePackFormatter<IDictionary> Instance = new NonGenericInterfaceDictionaryFormatter();
	}
}
