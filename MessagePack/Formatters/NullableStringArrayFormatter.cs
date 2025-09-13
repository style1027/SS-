using System;

namespace MessagePack.Formatters
{
	// Token: 0x02000113 RID: 275
	public sealed class NullableStringArrayFormatter : IMessagePackFormatter<string[]>, IMessagePackFormatter
	{
		// Token: 0x060005CD RID: 1485 RVA: 0x0001C219 File Offset: 0x0001A419
		private NullableStringArrayFormatter()
		{
		}

		// Token: 0x060005CE RID: 1486 RVA: 0x0001C224 File Offset: 0x0001A424
		public void Serialize(ref MessagePackWriter writer, string[] value, MessagePackSerializerOptions options)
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

		// Token: 0x060005CF RID: 1487 RVA: 0x0001C25C File Offset: 0x0001A45C
		public string[] Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			if (reader.TryReadNil())
			{
				return null;
			}
			int num = reader.ReadArrayHeader();
			if (num == 0)
			{
				return Array.Empty<string>();
			}
			string[] array = new string[num];
			checked
			{
				for (int i = 0; i < array.Length; i++)
				{
					array[i] = reader.ReadString();
				}
				return array;
			}
		}

		// Token: 0x040001FC RID: 508
		public static readonly NullableStringArrayFormatter Instance = new NullableStringArrayFormatter();
	}
}
