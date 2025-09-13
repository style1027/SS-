using System;

namespace MessagePack.Formatters
{
	// Token: 0x020000F5 RID: 245
	public sealed class NativeDateTimeArrayFormatter : IMessagePackFormatter<DateTime[]>, IMessagePackFormatter
	{
		// Token: 0x06000560 RID: 1376 RVA: 0x0001A5EC File Offset: 0x000187EC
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
					writer.Write(value[i].ToBinary());
				}
			}
		}

		// Token: 0x06000561 RID: 1377 RVA: 0x0001A62C File Offset: 0x0001882C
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
					long dateData = reader.ReadInt64();
					array[i] = DateTime.FromBinary(dateData);
				}
				return array;
			}
		}

		// Token: 0x040001E6 RID: 486
		public static readonly NativeDateTimeArrayFormatter Instance = new NativeDateTimeArrayFormatter();
	}
}
