using System;
using System.Buffers;

namespace MessagePack.Formatters
{
	// Token: 0x020000CC RID: 204
	public sealed class ByteArraySegmentFormatter : IMessagePackFormatter<ArraySegment<byte>>, IMessagePackFormatter
	{
		// Token: 0x060004BE RID: 1214 RVA: 0x00019229 File Offset: 0x00017429
		private ByteArraySegmentFormatter()
		{
		}

		// Token: 0x060004BF RID: 1215 RVA: 0x00019231 File Offset: 0x00017431
		public void Serialize(ref MessagePackWriter writer, ArraySegment<byte> value, MessagePackSerializerOptions options)
		{
			if (value.Array == null)
			{
				writer.WriteNil();
				return;
			}
			writer.Write(value);
		}

		// Token: 0x060004C0 RID: 1216 RVA: 0x00019250 File Offset: 0x00017450
		public ArraySegment<byte> Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			ReadOnlySequence<byte>? readOnlySequence = reader.ReadBytes();
			if (readOnlySequence != null)
			{
				ReadOnlySequence<byte> valueOrDefault = readOnlySequence.GetValueOrDefault();
				return new ArraySegment<byte>(valueOrDefault.ToArray<byte>());
			}
			return default(ArraySegment<byte>);
		}

		// Token: 0x040001DC RID: 476
		public static readonly ByteArraySegmentFormatter Instance = new ByteArraySegmentFormatter();
	}
}
