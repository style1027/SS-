using System;
using System.Collections;

namespace MessagePack.Formatters
{
	// Token: 0x020000E8 RID: 232
	public sealed class NonGenericInterfaceListFormatter : IMessagePackFormatter<IList>, IMessagePackFormatter
	{
		// Token: 0x0600052F RID: 1327 RVA: 0x00019FC4 File Offset: 0x000181C4
		private NonGenericInterfaceListFormatter()
		{
		}

		// Token: 0x06000530 RID: 1328 RVA: 0x00019FCC File Offset: 0x000181CC
		public void Serialize(ref MessagePackWriter writer, IList value, MessagePackSerializerOptions options)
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

		// Token: 0x06000531 RID: 1329 RVA: 0x0001A050 File Offset: 0x00018250
		public IList Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			if (reader.TryReadNil())
			{
				return null;
			}
			int num = reader.ReadArrayHeader();
			if (num == 0)
			{
				return Array.Empty<object>();
			}
			IMessagePackFormatter<object> formatterWithVerify = options.Resolver.GetFormatterWithVerify<object>();
			object[] array = new object[num];
			options.Security.DepthStep(ref reader);
			checked
			{
				try
				{
					for (int i = 0; i < num; i++)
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

		// Token: 0x040001E2 RID: 482
		public static readonly IMessagePackFormatter<IList> Instance = new NonGenericInterfaceListFormatter();
	}
}
