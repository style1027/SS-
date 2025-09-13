using System;

namespace MessagePack.Formatters
{
	// Token: 0x020000B8 RID: 184
	public sealed class TupleFormatter<T1> : IMessagePackFormatter<Tuple<T1>>, IMessagePackFormatter
	{
		// Token: 0x0600047F RID: 1151 RVA: 0x00017CA6 File Offset: 0x00015EA6
		public void Serialize(ref MessagePackWriter writer, Tuple<T1> value, MessagePackSerializerOptions options)
		{
			if (value == null)
			{
				writer.WriteNil();
				return;
			}
			writer.WriteArrayHeader(1);
			options.Resolver.GetFormatterWithVerify<T1>().Serialize(ref writer, value.Item1, options);
		}

		// Token: 0x06000480 RID: 1152 RVA: 0x00017CD4 File Offset: 0x00015ED4
		public Tuple<T1> Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			if (reader.TryReadNil())
			{
				return null;
			}
			if (reader.ReadArrayHeader() != 1)
			{
				throw new MessagePackSerializationException("Invalid Tuple count");
			}
			IFormatterResolver resolver = options.Resolver;
			options.Security.DepthStep(ref reader);
			Tuple<T1> result;
			try
			{
				result = new Tuple<T1>(resolver.GetFormatterWithVerify<T1>().Deserialize(ref reader, options));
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
