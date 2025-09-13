using System;
using System.Buffers;
using System.Collections;
using Nerdbank.Streams;

namespace MessagePack.Formatters
{
	// Token: 0x020000E7 RID: 231
	public sealed class NonGenericInterfaceEnumerableFormatter : IMessagePackFormatter<IEnumerable>, IMessagePackFormatter
	{
		// Token: 0x0600052B RID: 1323 RVA: 0x00019E40 File Offset: 0x00018040
		private NonGenericInterfaceEnumerableFormatter()
		{
		}

		// Token: 0x0600052C RID: 1324 RVA: 0x00019E48 File Offset: 0x00018048
		public void Serialize(ref MessagePackWriter writer, IEnumerable value, MessagePackSerializerOptions options)
		{
			if (value == null)
			{
				writer.WriteNil();
				return;
			}
			IMessagePackFormatter<object> formatterWithVerify = options.Resolver.GetFormatterWithVerify<object>();
			checked
			{
				using (SequencePool.Rental rental = options.SequencePool.Rent())
				{
					Sequence<byte> value2 = rental.Value;
					MessagePackWriter messagePackWriter = writer.Clone(value2);
					int num = 0;
					using (IEnumerator enumerator = value.GetEnumerator())
					{
						while (enumerator.MoveNext())
						{
							writer.CancellationToken.ThrowIfCancellationRequested();
							num++;
							formatterWithVerify.Serialize(ref messagePackWriter, enumerator.Current, options);
						}
					}
					messagePackWriter.Flush();
					writer.WriteArrayHeader(num);
					ReadOnlySequence<byte> asReadOnlySequence = value2.AsReadOnlySequence;
					writer.WriteRaw(asReadOnlySequence);
				}
			}
		}

		// Token: 0x0600052D RID: 1325 RVA: 0x00019F24 File Offset: 0x00018124
		public IEnumerable Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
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

		// Token: 0x040001E1 RID: 481
		public static readonly IMessagePackFormatter<IEnumerable> Instance = new NonGenericInterfaceEnumerableFormatter();
	}
}
