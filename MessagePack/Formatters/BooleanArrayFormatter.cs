using System;

namespace MessagePack.Formatters
{
	// Token: 0x020000AC RID: 172
	public sealed class BooleanArrayFormatter : IMessagePackFormatter<bool[]>, IMessagePackFormatter
	{
		// Token: 0x0600044F RID: 1103 RVA: 0x0001783E File Offset: 0x00015A3E
		private BooleanArrayFormatter()
		{
		}

		// Token: 0x06000450 RID: 1104 RVA: 0x00017848 File Offset: 0x00015A48
		public void Serialize(ref MessagePackWriter writer, bool[] value, MessagePackSerializerOptions options)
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

		// Token: 0x06000451 RID: 1105 RVA: 0x00017880 File Offset: 0x00015A80
		public bool[] Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			if (reader.TryReadNil())
			{
				return null;
			}
			int num = reader.ReadArrayHeader();
			if (num == 0)
			{
				return Array.Empty<bool>();
			}
			bool[] array = new bool[num];
			checked
			{
				for (int i = 0; i < array.Length; i++)
				{
					array[i] = reader.ReadBoolean();
				}
				return array;
			}
		}

		// Token: 0x040001CD RID: 461
		public static readonly BooleanArrayFormatter Instance = new BooleanArrayFormatter();
	}
}
