using System;

namespace MessagePack.Formatters
{
	// Token: 0x020000C6 RID: 198
	public sealed class ValueTupleFormatter<T1, T2, T3, T4, T5, T6, T7> : IMessagePackFormatter<ValueTuple<T1, T2, T3, T4, T5, T6, T7>>, IMessagePackFormatter
	{
		// Token: 0x060004A9 RID: 1193 RVA: 0x00018C90 File Offset: 0x00016E90
		public void Serialize(ref MessagePackWriter writer, ValueTuple<T1, T2, T3, T4, T5, T6, T7> value, MessagePackSerializerOptions options)
		{
			writer.WriteArrayHeader(7);
			IFormatterResolver resolver = options.Resolver;
			resolver.GetFormatterWithVerify<T1>().Serialize(ref writer, value.Item1, options);
			resolver.GetFormatterWithVerify<T2>().Serialize(ref writer, value.Item2, options);
			resolver.GetFormatterWithVerify<T3>().Serialize(ref writer, value.Item3, options);
			resolver.GetFormatterWithVerify<T4>().Serialize(ref writer, value.Item4, options);
			resolver.GetFormatterWithVerify<T5>().Serialize(ref writer, value.Item5, options);
			resolver.GetFormatterWithVerify<T6>().Serialize(ref writer, value.Item6, options);
			resolver.GetFormatterWithVerify<T7>().Serialize(ref writer, value.Item7, options);
		}

		// Token: 0x060004AA RID: 1194 RVA: 0x00018D30 File Offset: 0x00016F30
		public ValueTuple<T1, T2, T3, T4, T5, T6, T7> Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			if (reader.IsNil)
			{
				throw new MessagePackSerializationException("Data is Nil, ValueTuple can not be null.");
			}
			if (reader.ReadArrayHeader() != 7)
			{
				throw new MessagePackSerializationException("Invalid ValueTuple count");
			}
			IFormatterResolver resolver = options.Resolver;
			options.Security.DepthStep(ref reader);
			ValueTuple<T1, T2, T3, T4, T5, T6, T7> result;
			try
			{
				T1 item = resolver.GetFormatterWithVerify<T1>().Deserialize(ref reader, options);
				T2 item2 = resolver.GetFormatterWithVerify<T2>().Deserialize(ref reader, options);
				T3 item3 = resolver.GetFormatterWithVerify<T3>().Deserialize(ref reader, options);
				T4 item4 = resolver.GetFormatterWithVerify<T4>().Deserialize(ref reader, options);
				T5 item5 = resolver.GetFormatterWithVerify<T5>().Deserialize(ref reader, options);
				T6 item6 = resolver.GetFormatterWithVerify<T6>().Deserialize(ref reader, options);
				T7 item7 = resolver.GetFormatterWithVerify<T7>().Deserialize(ref reader, options);
				result = new ValueTuple<T1, T2, T3, T4, T5, T6, T7>(item, item2, item3, item4, item5, item6, item7);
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
