using System;
using System.Buffers;
using System.Buffers.Text;
using System.Globalization;

namespace MessagePack.Formatters
{
	// Token: 0x02000114 RID: 276
	public sealed class DecimalFormatter : IMessagePackFormatter<decimal>, IMessagePackFormatter
	{
		// Token: 0x060005D1 RID: 1489 RVA: 0x0001C2AE File Offset: 0x0001A4AE
		private DecimalFormatter()
		{
		}

		// Token: 0x060005D2 RID: 1490 RVA: 0x0001C2B8 File Offset: 0x0001A4B8
		public unsafe void Serialize(ref MessagePackWriter writer, decimal value, MessagePackSerializerOptions options)
		{
			Span<byte> span = writer.GetSpan(31);
			checked
			{
				int num;
				if (Utf8Formatter.TryFormat(value, span.Slice(1), out num, default(StandardFormat)))
				{
					*span[0] = (byte)(160 | num);
					writer.Advance(num + 1);
					return;
				}
				writer.Advance(0);
				writer.Write(value.ToString(CultureInfo.InvariantCulture));
			}
		}

		// Token: 0x060005D3 RID: 1491 RVA: 0x0001C320 File Offset: 0x0001A520
		public unsafe decimal Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			ReadOnlySequence<byte>? readOnlySequence = reader.ReadStringSequence();
			if (readOnlySequence != null)
			{
				ReadOnlySequence<byte> valueOrDefault = readOnlySequence.GetValueOrDefault();
				if (valueOrDefault.IsSingleSegment)
				{
					ReadOnlySpan<byte> span = valueOrDefault.First.Span;
					decimal result;
					int num;
					if (Utf8Parser.TryParse(span, out result, out num, '\0'))
					{
						if (span.Length != num)
						{
							throw new MessagePackSerializationException("Unexpected length of string.");
						}
						return result;
					}
				}
				else
				{
					int num2 = checked((int)valueOrDefault.Length);
					if (num2 < 128)
					{
						int num3 = num2;
						Span<byte> span2 = new Span<byte>(stackalloc byte[(UIntPtr)num3], num3);
						valueOrDefault.CopyTo(span2);
						decimal result2;
						int num4;
						if (Utf8Parser.TryParse(span2, out result2, out num4, '\0'))
						{
							if (num2 != num4)
							{
								throw new MessagePackSerializationException("Unexpected length of string.");
							}
							return result2;
						}
					}
					else
					{
						byte[] array = ArrayPool<byte>.Shared.Rent(num2);
						try
						{
							valueOrDefault.CopyTo(array);
							decimal result3;
							int num5;
							if (Utf8Parser.TryParse(array.AsSpan(0, num2), out result3, out num5, '\0'))
							{
								if (num2 != num5)
								{
									throw new MessagePackSerializationException("Unexpected length of string.");
								}
								return result3;
							}
						}
						finally
						{
							ArrayPool<byte>.Shared.Return(array, false);
						}
					}
				}
				throw new MessagePackSerializationException("Can't parse to decimal, input string was not in a correct format.");
			}
			throw new MessagePackSerializationException(string.Format("Unexpected msgpack code {0} ({1}) encountered.", 192, MessagePackCode.ToFormatName(192)));
		}

		// Token: 0x040001FD RID: 509
		public static readonly DecimalFormatter Instance = new DecimalFormatter();
	}
}
