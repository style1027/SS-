using System;

namespace MessagePack.Formatters
{
	// Token: 0x020000C5 RID: 197
	public sealed class ValueTupleFormatter<T1, T2, T3, T4, T5, T6> : IMessagePackFormatter<ValueTuple<T1, T2, T3, T4, T5, T6>>, IMessagePackFormatter
	{
		// Token: 0x060004A6 RID: 1190 RVA: 0x00018B24 File Offset: 0x00016D24
		public void Serialize(ref MessagePackWriter writer, ValueTuple<T1, T2, T3, T4, T5, T6> value, MessagePackSerializerOptions options)
		{
			writer.WriteArrayHeader(6);
			IFormatterResolver resolver = options.Resolver;
			resolver.GetFormatterWithVerify<T1>().Serialize(ref writer, value.Item1, options);
			resolver.GetFormatterWithVerify<T2>().Serialize(ref writer, value.Item2, options);
			resolver.GetFormatterWithVerify<T3>().Serialize(ref writer, value.Item3, options);
			resolver.GetFormatterWithVerify<T4>().Serialize(ref writer, value.Item4, options);
			resolver.GetFormatterWithVerify<T5>().Serialize(ref writer, value.Item5, options);
			resolver.GetFormatterWithVerify<T6>().Serialize(ref writer, value.Item6, options);
		}

		// Token: 0x060004A7 RID: 1191 RVA: 0x00018BB0 File Offset: 0x00016DB0
		public ValueTuple<T1, T2, T3, T4, T5, T6> Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			if (reader.IsNil)
			{
				throw new MessagePackSerializationException("Data is Nil, ValueTuple can not be null.");
			}
			if (reader.ReadArrayHeader() != 6)
			{
				throw new MessagePackSerializationException("Invalid ValueTuple count");
			}
			IFormatterResolver resolver = options.Resolver;
			options.Security.DepthStep(ref reader);
			ValueTuple<T1, T2, T3, T4, T5, T6> result;
			try
			{
				T1 item = resolver.GetFormatterWithVerify<T1>().Deserialize(ref reader, options);
				T2 item2 = resolver.GetFormatterWithVerify<T2>().Deserialize(ref reader, options);
				T3 item3 = resolver.GetFormatterWithVerify<T3>().Deserialize(ref reader, options);
				T4 item4 = resolver.GetFormatterWithVerify<T4>().Deserialize(ref reader, options);
				T5 item5 = resolver.GetFormatterWithVerify<T5>().Deserialize(ref reader, options);
				T6 item6 = resolver.GetFormatterWithVerify<T6>().Deserialize(ref reader, options);
				result = new ValueTuple<T1, T2, T3, T4, T5, T6>(item, item2, item3, item4, item5, item6);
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
