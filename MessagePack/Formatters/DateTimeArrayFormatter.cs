using System;

namespace MessagePack.Formatters
{
	// Token: 0x020000B7 RID: 183
	public sealed class DateTimeArrayFormatter : IMessagePackFormatter<DateTime[]>, IMessagePackFormatter
	{
		// Token: 0x0600047B RID: 1147 RVA: 0x00017C0A File Offset: 0x00015E0A
		private DateTimeArrayFormatter()
		{
		}

		// Token: 0x0600047C RID: 1148 RVA: 0x00017C14 File Offset: 0x00015E14
		public void Serialize(ref MessagePackWriter writer, DateTime[] value, MessagePackSerializerOptions options)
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

		// Token: 0x0600047D RID: 1149 RVA: 0x00017C50 File Offset: 0x00015E50
		public DateTime[] Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			if (reader.TryReadNil())
			{
				return null;
			}
			int num = reader.ReadArrayHeader();
			if (num == 0)
			{
				return Array.Empty<DateTime>();
			}
			DateTime[] array = new DateTime[num];
			checked
			{
				for (int i = 0; i < array.Length; i++)
				{
					array[i] = reader.ReadDateTime();
				}
				return array;
			}
		}

		// Token: 0x040001D8 RID: 472
		public static readonly DateTimeArrayFormatter Instance = new DateTimeArrayFormatter();
	}
}
