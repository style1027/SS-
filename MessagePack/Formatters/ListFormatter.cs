using System;
using System.Collections.Generic;

namespace MessagePack.Formatters
{
	// Token: 0x020000D1 RID: 209
	public sealed class ListFormatter<T> : IMessagePackFormatter<List<T>>, IMessagePackFormatter
	{
		// Token: 0x060004CE RID: 1230 RVA: 0x00019468 File Offset: 0x00017668
		public void Serialize(ref MessagePackWriter writer, List<T> value, MessagePackSerializerOptions options)
		{
			if (value == null)
			{
				writer.WriteNil();
				return;
			}
			IMessagePackFormatter<T> formatterWithVerify = options.Resolver.GetFormatterWithVerify<T>();
			int count = value.Count;
			writer.WriteArrayHeader(count);
			checked
			{
				for (int i = 0; i < count; i++)
				{
					writer.CancellationToken.ThrowIfCancellationRequested();
					formatterWithVerify.Serialize(ref writer, value[i], options);
				}
			}
		}

		// Token: 0x060004CF RID: 1231 RVA: 0x000194C4 File Offset: 0x000176C4
		public List<T> Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			if (reader.TryReadNil())
			{
				return null;
			}
			IMessagePackFormatter<T> formatterWithVerify = options.Resolver.GetFormatterWithVerify<T>();
			int num = reader.ReadArrayHeader();
			List<T> list = new List<T>(num);
			options.Security.DepthStep(ref reader);
			checked
			{
				try
				{
					for (int i = 0; i < num; i++)
					{
						reader.CancellationToken.ThrowIfCancellationRequested();
						list.Add(formatterWithVerify.Deserialize(ref reader, options));
					}
				}
				finally
				{
					int depth = reader.Depth;
					reader.Depth = depth - 1;
				}
				return list;
			}
		}
	}
}
