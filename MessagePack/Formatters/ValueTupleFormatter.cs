using System;

namespace MessagePack.Formatters
{
	// Token: 0x020000C0 RID: 192
	public sealed class ValueTupleFormatter<T1> : IMessagePackFormatter<ValueTuple<T1>>, IMessagePackFormatter
	{
		// Token: 0x06000497 RID: 1175 RVA: 0x00018640 File Offset: 0x00016840
		public void Serialize(ref MessagePackWriter writer, ValueTuple<T1> value, MessagePackSerializerOptions options)
		{
			writer.WriteArrayHeader(1);
			options.Resolver.GetFormatterWithVerify<T1>().Serialize(ref writer, value.Item1, options);
		}

		// Token: 0x06000498 RID: 1176 RVA: 0x00018664 File Offset: 0x00016864
		public ValueTuple<T1> Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			if (reader.IsNil)
			{
				throw new MessagePackSerializationException("Data is Nil, ValueTuple can not be null.");
			}
			if (reader.ReadArrayHeader() != 1)
			{
				throw new MessagePackSerializationException("Invalid ValueTuple count");
			}
			IFormatterResolver resolver = options.Resolver;
			options.Security.DepthStep(ref reader);
			ValueTuple<T1> result;
			try
			{
				result = new ValueTuple<T1>(resolver.GetFormatterWithVerify<T1>().Deserialize(ref reader, options));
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
