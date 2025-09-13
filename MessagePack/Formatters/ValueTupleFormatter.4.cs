using System;

namespace MessagePack.Formatters
{
	// Token: 0x020000C3 RID: 195
	public sealed class ValueTupleFormatter<T1, T2, T3, T4> : IMessagePackFormatter<ValueTuple<T1, T2, T3, T4>>, IMessagePackFormatter
	{
		// Token: 0x060004A0 RID: 1184 RVA: 0x000188BC File Offset: 0x00016ABC
		public void Serialize(ref MessagePackWriter writer, ValueTuple<T1, T2, T3, T4> value, MessagePackSerializerOptions options)
		{
			writer.WriteArrayHeader(4);
			IFormatterResolver resolver = options.Resolver;
			resolver.GetFormatterWithVerify<T1>().Serialize(ref writer, value.Item1, options);
			resolver.GetFormatterWithVerify<T2>().Serialize(ref writer, value.Item2, options);
			resolver.GetFormatterWithVerify<T3>().Serialize(ref writer, value.Item3, options);
			resolver.GetFormatterWithVerify<T4>().Serialize(ref writer, value.Item4, options);
		}

		// Token: 0x060004A1 RID: 1185 RVA: 0x00018924 File Offset: 0x00016B24
		public ValueTuple<T1, T2, T3, T4> Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			if (reader.IsNil)
			{
				throw new MessagePackSerializationException("Data is Nil, ValueTuple can not be null.");
			}
			if (reader.ReadArrayHeader() != 4)
			{
				throw new MessagePackSerializationException("Invalid ValueTuple count");
			}
			IFormatterResolver resolver = options.Resolver;
			options.Security.DepthStep(ref reader);
			ValueTuple<T1, T2, T3, T4> result;
			try
			{
				T1 item = resolver.GetFormatterWithVerify<T1>().Deserialize(ref reader, options);
				T2 item2 = resolver.GetFormatterWithVerify<T2>().Deserialize(ref reader, options);
				T3 item3 = resolver.GetFormatterWithVerify<T3>().Deserialize(ref reader, options);
				T4 item4 = resolver.GetFormatterWithVerify<T4>().Deserialize(ref reader, options);
				result = new ValueTuple<T1, T2, T3, T4>(item, item2, item3, item4);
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
