using System;
using System.Buffers;
using MessagePack.Internal;

namespace MessagePack.Formatters
{
	// Token: 0x02000117 RID: 279
	public sealed class GuidFormatter : IMessagePackFormatter<Guid>, IMessagePackFormatter
	{
		// Token: 0x060005DD RID: 1501 RVA: 0x0001C552 File Offset: 0x0001A752
		private GuidFormatter()
		{
		}

		// Token: 0x060005DE RID: 1502 RVA: 0x0001C55C File Offset: 0x0001A75C
		public unsafe void Serialize(ref MessagePackWriter writer, Guid value, MessagePackSerializerOptions options)
		{
			byte* pointer = stackalloc byte[(UIntPtr)36];
			Span<byte> span = new Span<byte>((void*)pointer, 36);
			new GuidBits(ref value).Write(span);
			writer.WriteString(span);
		}

		// Token: 0x060005DF RID: 1503 RVA: 0x0001C598 File Offset: 0x0001A798
		public unsafe Guid Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			ReadOnlySequence<byte> value = reader.ReadStringSequence().Value;
			if (value.Length != 36L)
			{
				throw new MessagePackSerializationException("Unexpected length of string.");
			}
			GuidBits guidBits;
			if (value.IsSingleSegment)
			{
				guidBits = new GuidBits(value.First.Span);
			}
			else
			{
				Span<byte> span = new Span<byte>(stackalloc byte[(UIntPtr)36], 36);
				value.CopyTo(span);
				guidBits = new GuidBits(span);
			}
			return guidBits.Value;
		}

		// Token: 0x04000200 RID: 512
		public static readonly IMessagePackFormatter<Guid> Instance = new GuidFormatter();
	}
}
