using System;

namespace MessagePack.Formatters
{
	// Token: 0x020000B4 RID: 180
	public sealed class CharArrayFormatter : IMessagePackFormatter<char[]>, IMessagePackFormatter
	{
		// Token: 0x0600046F RID: 1135 RVA: 0x00017AF2 File Offset: 0x00015CF2
		private CharArrayFormatter()
		{
		}

		// Token: 0x06000470 RID: 1136 RVA: 0x00017AFC File Offset: 0x00015CFC
		public void Serialize(ref MessagePackWriter writer, char[] value, MessagePackSerializerOptions options)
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

		// Token: 0x06000471 RID: 1137 RVA: 0x00017B34 File Offset: 0x00015D34
		public char[] Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			if (reader.TryReadNil())
			{
				return null;
			}
			int num = reader.ReadArrayHeader();
			if (num == 0)
			{
				return Array.Empty<char>();
			}
			char[] array = new char[num];
			checked
			{
				for (int i = 0; i < array.Length; i++)
				{
					array[i] = reader.ReadChar();
				}
				return array;
			}
		}

		// Token: 0x040001D5 RID: 469
		public static readonly CharArrayFormatter Instance = new CharArrayFormatter();
	}
}
