using System;

namespace MessagePack.Formatters
{
	// Token: 0x0200011F RID: 287
	public sealed class LazyFormatter<T> : IMessagePackFormatter<Lazy<T>>, IMessagePackFormatter
	{
		// Token: 0x060005FC RID: 1532 RVA: 0x0001C904 File Offset: 0x0001AB04
		public void Serialize(ref MessagePackWriter writer, Lazy<T> value, MessagePackSerializerOptions options)
		{
			if (value == null)
			{
				writer.WriteNil();
				return;
			}
			options.Resolver.GetFormatterWithVerify<T>().Serialize(ref writer, value.Value, options);
		}

		// Token: 0x060005FD RID: 1533 RVA: 0x0001C928 File Offset: 0x0001AB28
		public Lazy<T> Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			if (reader.TryReadNil())
			{
				return null;
			}
			options.Security.DepthStep(ref reader);
			Lazy<T> result;
			try
			{
				IFormatterResolver resolver = options.Resolver;
				T v = resolver.GetFormatterWithVerify<T>().Deserialize(ref reader, options);
				result = new Lazy<T>(() => v);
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
