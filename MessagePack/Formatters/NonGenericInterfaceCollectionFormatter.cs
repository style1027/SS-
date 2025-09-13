using System;
using System.Collections;

namespace MessagePack.Formatters
{
	// Token: 0x020000E6 RID: 230
	public sealed class NonGenericInterfaceCollectionFormatter : IMessagePackFormatter<ICollection>, IMessagePackFormatter
	{
		// Token: 0x06000527 RID: 1319 RVA: 0x00019D14 File Offset: 0x00017F14
		private NonGenericInterfaceCollectionFormatter()
		{
		}

		// Token: 0x06000528 RID: 1320 RVA: 0x00019D1C File Offset: 0x00017F1C
		public void Serialize(ref MessagePackWriter writer, ICollection value, MessagePackSerializerOptions options)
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

		// Token: 0x06000529 RID: 1321 RVA: 0x00019DA0 File Offset: 0x00017FA0
		public ICollection Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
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

		// Token: 0x040001E0 RID: 480
		public static readonly IMessagePackFormatter<ICollection> Instance = new NonGenericInterfaceCollectionFormatter();
	}
}
