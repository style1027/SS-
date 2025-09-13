using System;
using System.Buffers;

namespace MessagePack.Formatters
{
	// Token: 0x02000124 RID: 292
	public sealed class NativeGuidFormatter : IMessagePackFormatter<Guid>, IMessagePackFormatter
	{
		// Token: 0x0600060F RID: 1551 RVA: 0x0001D398 File Offset: 0x0001B598
		private NativeGuidFormatter()
		{
		}

		// Token: 0x06000610 RID: 1552 RVA: 0x0001D3A0 File Offset: 0x0001B5A0
		public unsafe void Serialize(ref MessagePackWriter writer, Guid value, MessagePackSerializerOptions options)
		{
			if (!BitConverter.IsLittleEndian)
			{
				throw new InvalidOperationException("NativeGuidFormatter only allows on little endian env.");
			}
			ReadOnlySpan<byte> src = new ReadOnlySpan<byte>((void*)(&value), sizeof(Guid));
			writer.Write(src);
		}

		// Token: 0x06000611 RID: 1553 RVA: 0x0001D3D8 File Offset: 0x0001B5D8
		public unsafe Guid Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			if (!BitConverter.IsLittleEndian)
			{
				throw new InvalidOperationException("NativeGuidFormatter only allows on little endian env.");
			}
			ReadOnlySequence<byte> value = reader.ReadBytes().Value;
			if (value.Length != (long)sizeof(Guid))
			{
				throw new MessagePackSerializationException("Invalid Guid Size.");
			}
			Guid result;
			Span<byte> destination = new Span<byte>((void*)(&result), sizeof(Guid));
			value.CopyTo(destination);
			return result;
		}

		/// <summary>
		/// Unsafe binary Guid formatter. this is only allowed on LittleEndian environment.
		/// </summary>
		// Token: 0x04000210 RID: 528
		public static readonly IMessagePackFormatter<Guid> Instance = new NativeGuidFormatter();
	}
}
