using System;

namespace MessagePack.Formatters
{
	// Token: 0x020000C8 RID: 200
	public sealed class ArrayFormatter<T> : IMessagePackFormatter<T[]>, IMessagePackFormatter
	{
		// Token: 0x060004AF RID: 1199 RVA: 0x00018FD4 File Offset: 0x000171D4
		public void Serialize(ref MessagePackWriter writer, T[] value, MessagePackSerializerOptions options)
		{
			if (value == null)
			{
				writer.WriteNil();
				return;
			}
			IMessagePackFormatter<T> formatterWithVerify = options.Resolver.GetFormatterWithVerify<T>();
			writer.WriteArrayHeader(value.Length);
			checked
			{
				for (int i = 0; i < value.Length; i++)
				{
					writer.CancellationToken.ThrowIfCancellationRequested();
					formatterWithVerify.Serialize(ref writer, value[i], options);
				}
			}
		}

		// Token: 0x060004B0 RID: 1200 RVA: 0x0001902C File Offset: 0x0001722C
		public T[] Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			if (reader.TryReadNil())
			{
				return null;
			}
			int num = reader.ReadArrayHeader();
			if (num == 0)
			{
				return Array.Empty<T>();
			}
			IMessagePackFormatter<T> formatterWithVerify = options.Resolver.GetFormatterWithVerify<T>();
			T[] array = new T[num];
			options.Security.DepthStep(ref reader);
			checked
			{
				try
				{
					for (int i = 0; i < array.Length; i++)
					{
						reader.CancellationToken.ThrowIfCancellationRequested();
						array[i] = formatterWithVerify.Deserialize(ref reader, options);
					}
				}
				finally
				{
					int depth = reader.Depth;
					reader.Depth = depth - 1;
				}
				return array;
			}
		}
	}
}
