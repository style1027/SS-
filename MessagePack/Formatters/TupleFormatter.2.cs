using System;

namespace MessagePack.Formatters
{
	// Token: 0x020000B9 RID: 185
	public sealed class TupleFormatter<T1, T2> : IMessagePackFormatter<Tuple<T1, T2>>, IMessagePackFormatter
	{
		// Token: 0x06000482 RID: 1154 RVA: 0x00017D54 File Offset: 0x00015F54
		public void Serialize(ref MessagePackWriter writer, Tuple<T1, T2> value, MessagePackSerializerOptions options)
		{
			if (value == null)
			{
				writer.WriteNil();
				return;
			}
			writer.WriteArrayHeader(2);
			IFormatterResolver resolver = options.Resolver;
			resolver.GetFormatterWithVerify<T1>().Serialize(ref writer, value.Item1, options);
			resolver.GetFormatterWithVerify<T2>().Serialize(ref writer, value.Item2, options);
		}

		// Token: 0x06000483 RID: 1155 RVA: 0x00017D94 File Offset: 0x00015F94
		public Tuple<T1, T2> Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			if (reader.TryReadNil())
			{
				return null;
			}
			if (reader.ReadArrayHeader() != 2)
			{
				throw new MessagePackSerializationException("Invalid Tuple count");
			}
			IFormatterResolver resolver = options.Resolver;
			options.Security.DepthStep(ref reader);
			Tuple<T1, T2> result;
			try
			{
				T1 item = resolver.GetFormatterWithVerify<T1>().Deserialize(ref reader, options);
				T2 item2 = resolver.GetFormatterWithVerify<T2>().Deserialize(ref reader, options);
				result = new Tuple<T1, T2>(item, item2);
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
