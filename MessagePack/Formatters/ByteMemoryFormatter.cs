using System;
using System.Buffers;

namespace MessagePack.Formatters
{
	// Token: 0x020000C9 RID: 201
	public sealed class ByteMemoryFormatter : IMessagePackFormatter<Memory<byte>>, IMessagePackFormatter
	{
		// Token: 0x060004B2 RID: 1202 RVA: 0x000190CC File Offset: 0x000172CC
		private ByteMemoryFormatter()
		{
		}

		// Token: 0x060004B3 RID: 1203 RVA: 0x000190D4 File Offset: 0x000172D4
		public void Serialize(ref MessagePackWriter writer, Memory<byte> value, MessagePackSerializerOptions options)
		{
			writer.Write(value.Span);
		}

		// Token: 0x060004B4 RID: 1204 RVA: 0x000190E8 File Offset: 0x000172E8
		public Memory<byte> Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			ReadOnlySequence<byte>? readOnlySequence = reader.ReadBytes();
			if (readOnlySequence != null)
			{
				ReadOnlySequence<byte> valueOrDefault = readOnlySequence.GetValueOrDefault();
				return new Memory<byte>(valueOrDefault.ToArray<byte>());
			}
			return default(Memory<byte>);
		}

		// Token: 0x040001D9 RID: 473
		public static readonly ByteMemoryFormatter Instance = new ByteMemoryFormatter();
	}
}
