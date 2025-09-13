using System;

namespace MessagePack.Formatters
{
	// Token: 0x0200010E RID: 270
	public sealed class NullableFormatter<T> : IMessagePackFormatter<T?>, IMessagePackFormatter where T : struct
	{
		// Token: 0x060005B9 RID: 1465 RVA: 0x0001B8D1 File Offset: 0x00019AD1
		public void Serialize(ref MessagePackWriter writer, T? value, MessagePackSerializerOptions options)
		{
			if (value == null)
			{
				writer.WriteNil();
				return;
			}
			options.Resolver.GetFormatterWithVerify<T>().Serialize(ref writer, value.Value, options);
		}

		// Token: 0x060005BA RID: 1466 RVA: 0x0001B8FC File Offset: 0x00019AFC
		public T? Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			if (reader.IsNil)
			{
				reader.ReadNil();
				return null;
			}
			return new T?(options.Resolver.GetFormatterWithVerify<T>().Deserialize(ref reader, options));
		}
	}
}
