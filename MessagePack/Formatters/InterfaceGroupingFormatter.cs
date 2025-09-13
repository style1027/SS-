using System;
using System.Collections.Generic;
using System.Linq;

namespace MessagePack.Formatters
{
	// Token: 0x020000E1 RID: 225
	public sealed class InterfaceGroupingFormatter<TKey, TElement> : IMessagePackFormatter<IGrouping<TKey, TElement>>, IMessagePackFormatter
	{
		// Token: 0x06000513 RID: 1299 RVA: 0x00019A3F File Offset: 0x00017C3F
		public void Serialize(ref MessagePackWriter writer, IGrouping<TKey, TElement> value, MessagePackSerializerOptions options)
		{
			if (value == null)
			{
				writer.WriteNil();
				return;
			}
			writer.WriteArrayHeader(2);
			options.Resolver.GetFormatterWithVerify<TKey>().Serialize(ref writer, value.Key, options);
			options.Resolver.GetFormatterWithVerify<IEnumerable<TElement>>().Serialize(ref writer, value, options);
		}

		// Token: 0x06000514 RID: 1300 RVA: 0x00019A80 File Offset: 0x00017C80
		public IGrouping<TKey, TElement> Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			if (reader.TryReadNil())
			{
				return null;
			}
			if (reader.ReadArrayHeader() != 2)
			{
				throw new MessagePackSerializationException("Invalid Grouping format.");
			}
			options.Security.DepthStep(ref reader);
			IGrouping<TKey, TElement> result;
			try
			{
				TKey key = options.Resolver.GetFormatterWithVerify<TKey>().Deserialize(ref reader, options);
				IEnumerable<TElement> elements = options.Resolver.GetFormatterWithVerify<IEnumerable<TElement>>().Deserialize(ref reader, options);
				result = new Grouping<TKey, TElement>(key, elements);
			}
			finally
			{
				int depth = reader.Depth;
				reader.Depth = checked(depth - 1);
			}
			return result;
		}
	}
}
