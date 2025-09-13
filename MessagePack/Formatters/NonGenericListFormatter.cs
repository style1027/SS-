using System;
using System.Collections;

namespace MessagePack.Formatters
{
	// Token: 0x020000E5 RID: 229
	public sealed class NonGenericListFormatter<T> : IMessagePackFormatter<T>, IMessagePackFormatter where T : class, IList, new()
	{
		// Token: 0x06000524 RID: 1316 RVA: 0x00019BD8 File Offset: 0x00017DD8
		public void Serialize(ref MessagePackWriter writer, T value, MessagePackSerializerOptions options)
		{
			if (value == null)
			{
				writer.WriteNil();
				return;
			}
			IMessagePackFormatter<object> formatterWithVerify = options.Resolver.GetFormatterWithVerify<object>();
			writer.WriteArrayHeader(value.Count);
			foreach (object value2 in value)
			{
				writer.CancellationToken.ThrowIfCancellationRequested();
				formatterWithVerify.Serialize(ref writer, value2, options);
			}
		}

		// Token: 0x06000525 RID: 1317 RVA: 0x00019C6C File Offset: 0x00017E6C
		public T Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			if (reader.TryReadNil())
			{
				return default(T);
			}
			IMessagePackFormatter<object> formatterWithVerify = options.Resolver.GetFormatterWithVerify<object>();
			int num = reader.ReadArrayHeader();
			T t = Activator.CreateInstance<T>();
			options.Security.DepthStep(ref reader);
			checked
			{
				try
				{
					for (int i = 0; i < num; i++)
					{
						reader.CancellationToken.ThrowIfCancellationRequested();
						t.Add(formatterWithVerify.Deserialize(ref reader, options));
					}
				}
				finally
				{
					int depth = reader.Depth;
					reader.Depth = depth - 1;
				}
				return t;
			}
		}
	}
}
