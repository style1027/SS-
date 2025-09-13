using System;
using Microsoft.NET.StringTools;

namespace MessagePack.Formatters
{
	/// <summary>
	/// A <see cref="T:System.String" /> formatter that interns strings on deserialization.
	/// </summary>
	// Token: 0x02000121 RID: 289
	public sealed class StringInterningFormatter : IMessagePackFormatter<string>, IMessagePackFormatter
	{
		/// <inheritdoc />
		// Token: 0x06000603 RID: 1539 RVA: 0x0001CA10 File Offset: 0x0001AC10
		public unsafe string Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			if (reader.TryReadNil())
			{
				return null;
			}
			MessagePackReader messagePackReader = reader;
			ReadOnlySpan<byte> readOnlySpan;
			if (reader.TryReadStringSpan(out readOnlySpan))
			{
				if (readOnlySpan.Length < 4096)
				{
					if (readOnlySpan.Length == 0)
					{
						return string.Empty;
					}
					int length = readOnlySpan.Length;
					Span<char> span = new Span<char>(stackalloc byte[checked(unchecked((UIntPtr)length) * 2)], length);
					int chars2;
					fixed (byte* pinnableReference = readOnlySpan.GetPinnableReference())
					{
						byte* bytes = pinnableReference;
						fixed (char* pinnableReference2 = span.GetPinnableReference())
						{
							char* chars = pinnableReference2;
							chars2 = StringEncoding.UTF8.GetChars(bytes, readOnlySpan.Length, chars, span.Length);
						}
					}
					return Strings.WeakIntern(span.Slice(0, chars2));
				}
				else
				{
					reader = messagePackReader;
				}
			}
			return Strings.WeakIntern(reader.ReadString());
		}

		/// <inheritdoc />
		// Token: 0x06000604 RID: 1540 RVA: 0x0001CAD7 File Offset: 0x0001ACD7
		public void Serialize(ref MessagePackWriter writer, string value, MessagePackSerializerOptions options)
		{
			writer.Write(value);
		}
	}
}
