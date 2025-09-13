using System;

namespace MessagePack.Formatters
{
	// Token: 0x020000C7 RID: 199
	public sealed class ValueTupleFormatter<T1, T2, T3, T4, T5, T6, T7, TRest> : IMessagePackFormatter<ValueTuple<T1, T2, T3, T4, T5, T6, T7, TRest>>, IMessagePackFormatter where TRest : struct
	{
		// Token: 0x060004AC RID: 1196 RVA: 0x00018E20 File Offset: 0x00017020
		public void Serialize(ref MessagePackWriter writer, ValueTuple<T1, T2, T3, T4, T5, T6, T7, TRest> value, MessagePackSerializerOptions options)
		{
			writer.WriteArrayHeader(8);
			IFormatterResolver resolver = options.Resolver;
			resolver.GetFormatterWithVerify<T1>().Serialize(ref writer, value.Item1, options);
			resolver.GetFormatterWithVerify<T2>().Serialize(ref writer, value.Item2, options);
			resolver.GetFormatterWithVerify<T3>().Serialize(ref writer, value.Item3, options);
			resolver.GetFormatterWithVerify<T4>().Serialize(ref writer, value.Item4, options);
			resolver.GetFormatterWithVerify<T5>().Serialize(ref writer, value.Item5, options);
			resolver.GetFormatterWithVerify<T6>().Serialize(ref writer, value.Item6, options);
			resolver.GetFormatterWithVerify<T7>().Serialize(ref writer, value.Item7, options);
			resolver.GetFormatterWithVerify<TRest>().Serialize(ref writer, value.Rest, options);
		}

		// Token: 0x060004AD RID: 1197 RVA: 0x00018ED4 File Offset: 0x000170D4
		public ValueTuple<T1, T2, T3, T4, T5, T6, T7, TRest> Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			if (reader.IsNil)
			{
				throw new MessagePackSerializationException("Data is Nil, ValueTuple can not be null.");
			}
			if (reader.ReadArrayHeader() != 8)
			{
				throw new MessagePackSerializationException("Invalid ValueTuple count");
			}
			IFormatterResolver resolver = options.Resolver;
			options.Security.DepthStep(ref reader);
			ValueTuple<T1, T2, T3, T4, T5, T6, T7, TRest> result;
			try
			{
				T1 item = resolver.GetFormatterWithVerify<T1>().Deserialize(ref reader, options);
				T2 item2 = resolver.GetFormatterWithVerify<T2>().Deserialize(ref reader, options);
				T3 item3 = resolver.GetFormatterWithVerify<T3>().Deserialize(ref reader, options);
				T4 item4 = resolver.GetFormatterWithVerify<T4>().Deserialize(ref reader, options);
				T5 item5 = resolver.GetFormatterWithVerify<T5>().Deserialize(ref reader, options);
				T6 item6 = resolver.GetFormatterWithVerify<T6>().Deserialize(ref reader, options);
				T7 item7 = resolver.GetFormatterWithVerify<T7>().Deserialize(ref reader, options);
				TRest rest = resolver.GetFormatterWithVerify<TRest>().Deserialize(ref reader, options);
				result = new ValueTuple<T1, T2, T3, T4, T5, T6, T7, TRest>(item, item2, item3, item4, item5, item6, item7, rest);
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
