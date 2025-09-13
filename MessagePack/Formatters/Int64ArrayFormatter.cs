using System;

namespace MessagePack.Formatters
{
	// Token: 0x0200009A RID: 154
	public sealed class Int64ArrayFormatter : IMessagePackFormatter<long[]>, IMessagePackFormatter
	{
		// Token: 0x06000407 RID: 1031 RVA: 0x000171AE File Offset: 0x000153AE
		private Int64ArrayFormatter()
		{
		}

		// Token: 0x06000408 RID: 1032 RVA: 0x000171B8 File Offset: 0x000153B8
		public void Serialize(ref MessagePackWriter writer, long[] value, MessagePackSerializerOptions options)
		{
			if (value == null)
			{
				writer.WriteNil();
				return;
			}
			writer.WriteArrayHeader(value.Length);
			checked
			{
				for (int i = 0; i < value.Length; i++)
				{
					writer.Write(value[i]);
				}
			}
		}

		// Token: 0x06000409 RID: 1033 RVA: 0x000171F0 File Offset: 0x000153F0
		public long[] Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			if (reader.TryReadNil())
			{
				return null;
			}
			int num = reader.ReadArrayHeader();
			if (num == 0)
			{
				return Array.Empty<long>();
			}
			long[] array = new long[num];
			checked
			{
				for (int i = 0; i < array.Length; i++)
				{
					array[i] = reader.ReadInt64();
				}
				return array;
			}
		}

		// Token: 0x040001BB RID: 443
		public static readonly Int64ArrayFormatter Instance = new Int64ArrayFormatter();
	}
}
