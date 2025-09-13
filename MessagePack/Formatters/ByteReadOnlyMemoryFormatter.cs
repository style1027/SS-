using System;
using System.Buffers;

namespace MessagePack.Formatters
{
	// Token: 0x020000CA RID: 202
	public sealed class ByteReadOnlyMemoryFormatter : IMessagePackFormatter<ReadOnlyMemory<byte>>, IMessagePackFormatter
	{
		// Token: 0x060004B6 RID: 1206 RVA: 0x00019131 File Offset: 0x00017331
		private ByteReadOnlyMemoryFormatter()
		{
		}

		// Token: 0x060004B7 RID: 1207 RVA: 0x00019139 File Offset: 0x00017339
		public void Serialize(ref MessagePackWriter writer, ReadOnlyMemory<byte> value, MessagePackSerializerOptions options)
		{
			writer.Write(value.Span);
		}

		// Token: 0x060004B8 RID: 1208 RVA: 0x00019148 File Offset: 0x00017348
		public ReadOnlyMemory<byte> Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			ReadOnlySequence<byte>? readOnlySequence = reader.ReadBytes();
			if (readOnlySequence != null)
			{
				ReadOnlySequence<byte> valueOrDefault = readOnlySequence.GetValueOrDefault();
				return new ReadOnlyMemory<byte>(valueOrDefault.ToArray<byte>());
			}
			return default(ReadOnlyMemory<byte>);
		}

		// Token: 0x040001DA RID: 474
		public static readonly ByteReadOnlyMemoryFormatter Instance = new ByteReadOnlyMemoryFormatter();
	}
}
