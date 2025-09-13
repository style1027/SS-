using System;
using System.Buffers;

namespace MessagePack.Formatters
{
	/// <summary>
	/// Serializes a <see cref="T:System.Byte" /> array as a bin type.
	/// Deserializes a bin type or an array of byte-sized integers into a <see cref="T:System.Byte" /> array.
	/// </summary>
	// Token: 0x02000111 RID: 273
	public sealed class ByteArrayFormatter : IMessagePackFormatter<byte[]>, IMessagePackFormatter
	{
		// Token: 0x060005C5 RID: 1477 RVA: 0x0001C12E File Offset: 0x0001A32E
		private ByteArrayFormatter()
		{
		}

		// Token: 0x060005C6 RID: 1478 RVA: 0x0001C136 File Offset: 0x0001A336
		public void Serialize(ref MessagePackWriter writer, byte[] value, MessagePackSerializerOptions options)
		{
			writer.Write(value);
		}

		// Token: 0x060005C7 RID: 1479 RVA: 0x0001C140 File Offset: 0x0001A340
		public byte[] Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			checked
			{
				if (reader.NextMessagePackType == MessagePackType.Array)
				{
					int num = reader.ReadArrayHeader();
					if (num == 0)
					{
						return Array.Empty<byte>();
					}
					byte[] array = new byte[num];
					options.Security.DepthStep(ref reader);
					try
					{
						for (int i = 0; i < num; i++)
						{
							reader.CancellationToken.ThrowIfCancellationRequested();
							array[i] = reader.ReadByte();
						}
					}
					finally
					{
						int depth = reader.Depth;
						reader.Depth = depth - 1;
					}
					return array;
				}
				else
				{
					if (reader.ReadBytes() == null)
					{
						return null;
					}
					ReadOnlySequence<byte>? readOnlySequence;
					ReadOnlySequence<byte> valueOrDefault = readOnlySequence.GetValueOrDefault();
					return valueOrDefault.ToArray<byte>();
				}
			}
		}

		// Token: 0x040001FA RID: 506
		public static readonly ByteArrayFormatter Instance = new ByteArrayFormatter();
	}
}
