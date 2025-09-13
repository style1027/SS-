using System;
using System.Buffers;

namespace MessagePack.Formatters
{
	// Token: 0x02000125 RID: 293
	public sealed class NativeDecimalFormatter : IMessagePackFormatter<decimal>, IMessagePackFormatter
	{
		// Token: 0x06000613 RID: 1555 RVA: 0x0001D446 File Offset: 0x0001B646
		private NativeDecimalFormatter()
		{
		}

		// Token: 0x06000614 RID: 1556 RVA: 0x0001D450 File Offset: 0x0001B650
		public unsafe void Serialize(ref MessagePackWriter writer, decimal value, MessagePackSerializerOptions options)
		{
			if (!BitConverter.IsLittleEndian)
			{
				throw new InvalidOperationException("NativeDecimalFormatter only allows on little endian env.");
			}
			ReadOnlySpan<byte> src = new ReadOnlySpan<byte>((void*)(&value), 16);
			writer.Write(src);
		}

		// Token: 0x06000615 RID: 1557 RVA: 0x0001D484 File Offset: 0x0001B684
		public unsafe decimal Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			if (!BitConverter.IsLittleEndian)
			{
				throw new InvalidOperationException("NativeDecimalFormatter only allows on little endian env.");
			}
			ReadOnlySequence<byte> value = reader.ReadBytes().Value;
			if (value.Length != 16L)
			{
				throw new MessagePackSerializationException("Invalid decimal Size.");
			}
			decimal result;
			Span<byte> destination = new Span<byte>((void*)(&result), 16);
			value.CopyTo(destination);
			return result;
		}

		/// <summary>
		/// Unsafe binary Decimal formatter. this is only allows on LittleEndian environment.
		/// </summary>
		// Token: 0x04000211 RID: 529
		public static readonly IMessagePackFormatter<decimal> Instance = new NativeDecimalFormatter();
	}
}
