using System;

namespace MessagePack.Formatters
{
	// Token: 0x020000C4 RID: 196
	public sealed class ValueTupleFormatter<T1, T2, T3, T4, T5> : IMessagePackFormatter<ValueTuple<T1, T2, T3, T4, T5>>, IMessagePackFormatter
	{
		// Token: 0x060004A3 RID: 1187 RVA: 0x000189E0 File Offset: 0x00016BE0
		public void Serialize(ref MessagePackWriter writer, ValueTuple<T1, T2, T3, T4, T5> value, MessagePackSerializerOptions options)
		{
			writer.WriteArrayHeader(5);
			IFormatterResolver resolver = options.Resolver;
			resolver.GetFormatterWithVerify<T1>().Serialize(ref writer, value.Item1, options);
			resolver.GetFormatterWithVerify<T2>().Serialize(ref writer, value.Item2, options);
			resolver.GetFormatterWithVerify<T3>().Serialize(ref writer, value.Item3, options);
			resolver.GetFormatterWithVerify<T4>().Serialize(ref writer, value.Item4, options);
			resolver.GetFormatterWithVerify<T5>().Serialize(ref writer, value.Item5, options);
		}

		// Token: 0x060004A4 RID: 1188 RVA: 0x00018A58 File Offset: 0x00016C58
		public ValueTuple<T1, T2, T3, T4, T5> Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			if (reader.IsNil)
			{
				throw new MessagePackSerializationException("Data is Nil, ValueTuple can not be null.");
			}
			if (reader.ReadArrayHeader() != 5)
			{
				throw new MessagePackSerializationException("Invalid ValueTuple count");
			}
			IFormatterResolver resolver = options.Resolver;
			options.Security.DepthStep(ref reader);
			ValueTuple<T1, T2, T3, T4, T5> result;
			try
			{
				T1 item = resolver.GetFormatterWithVerify<T1>().Deserialize(ref reader, options);
				T2 item2 = resolver.GetFormatterWithVerify<T2>().Deserialize(ref reader, options);
				T3 item3 = resolver.GetFormatterWithVerify<T3>().Deserialize(ref reader, options);
				T4 item4 = resolver.GetFormatterWithVerify<T4>().Deserialize(ref reader, options);
				T5 item5 = resolver.GetFormatterWithVerify<T5>().Deserialize(ref reader, options);
				result = new ValueTuple<T1, T2, T3, T4, T5>(item, item2, item3, item4, item5);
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
