using System;

namespace MessagePack.Formatters
{
	// Token: 0x020000BB RID: 187
	public sealed class TupleFormatter<T1, T2, T3, T4> : IMessagePackFormatter<Tuple<T1, T2, T3, T4>>, IMessagePackFormatter
	{
		// Token: 0x06000488 RID: 1160 RVA: 0x00017F24 File Offset: 0x00016124
		public void Serialize(ref MessagePackWriter writer, Tuple<T1, T2, T3, T4> value, MessagePackSerializerOptions options)
		{
			if (value == null)
			{
				writer.WriteNil();
				return;
			}
			writer.WriteArrayHeader(4);
			IFormatterResolver resolver = options.Resolver;
			resolver.GetFormatterWithVerify<T1>().Serialize(ref writer, value.Item1, options);
			resolver.GetFormatterWithVerify<T2>().Serialize(ref writer, value.Item2, options);
			resolver.GetFormatterWithVerify<T3>().Serialize(ref writer, value.Item3, options);
			resolver.GetFormatterWithVerify<T4>().Serialize(ref writer, value.Item4, options);
		}

		// Token: 0x06000489 RID: 1161 RVA: 0x00017F94 File Offset: 0x00016194
		public Tuple<T1, T2, T3, T4> Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			if (reader.TryReadNil())
			{
				return null;
			}
			if (reader.ReadArrayHeader() != 4)
			{
				throw new MessagePackSerializationException("Invalid Tuple count");
			}
			IFormatterResolver resolver = options.Resolver;
			options.Security.DepthStep(ref reader);
			Tuple<T1, T2, T3, T4> result;
			try
			{
				T1 item = resolver.GetFormatterWithVerify<T1>().Deserialize(ref reader, options);
				T2 item2 = resolver.GetFormatterWithVerify<T2>().Deserialize(ref reader, options);
				T3 item3 = resolver.GetFormatterWithVerify<T3>().Deserialize(ref reader, options);
				T4 item4 = resolver.GetFormatterWithVerify<T4>().Deserialize(ref reader, options);
				result = new Tuple<T1, T2, T3, T4>(item, item2, item3, item4);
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
