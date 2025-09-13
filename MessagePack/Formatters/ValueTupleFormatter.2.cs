using System;

namespace MessagePack.Formatters
{
	// Token: 0x020000C1 RID: 193
	public sealed class ValueTupleFormatter<T1, T2> : IMessagePackFormatter<ValueTuple<T1, T2>>, IMessagePackFormatter
	{
		// Token: 0x0600049A RID: 1178 RVA: 0x000186EC File Offset: 0x000168EC
		public void Serialize(ref MessagePackWriter writer, ValueTuple<T1, T2> value, MessagePackSerializerOptions options)
		{
			writer.WriteArrayHeader(2);
			IFormatterResolver resolver = options.Resolver;
			resolver.GetFormatterWithVerify<T1>().Serialize(ref writer, value.Item1, options);
			resolver.GetFormatterWithVerify<T2>().Serialize(ref writer, value.Item2, options);
		}

		// Token: 0x0600049B RID: 1179 RVA: 0x00018720 File Offset: 0x00016920
		public ValueTuple<T1, T2> Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			if (reader.IsNil)
			{
				throw new MessagePackSerializationException("Data is Nil, ValueTuple can not be null.");
			}
			if (reader.ReadArrayHeader() != 2)
			{
				throw new MessagePackSerializationException("Invalid ValueTuple count");
			}
			IFormatterResolver resolver = options.Resolver;
			options.Security.DepthStep(ref reader);
			ValueTuple<T1, T2> result;
			try
			{
				T1 item = resolver.GetFormatterWithVerify<T1>().Deserialize(ref reader, options);
				T2 item2 = resolver.GetFormatterWithVerify<T2>().Deserialize(ref reader, options);
				result = new ValueTuple<T1, T2>(item, item2);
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
