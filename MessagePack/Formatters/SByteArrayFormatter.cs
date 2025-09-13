using System;

namespace MessagePack.Formatters
{
	// Token: 0x020000B1 RID: 177
	public sealed class SByteArrayFormatter : IMessagePackFormatter<sbyte[]>, IMessagePackFormatter
	{
		// Token: 0x06000463 RID: 1123 RVA: 0x000179DA File Offset: 0x00015BDA
		private SByteArrayFormatter()
		{
		}

		// Token: 0x06000464 RID: 1124 RVA: 0x000179E4 File Offset: 0x00015BE4
		public void Serialize(ref MessagePackWriter writer, sbyte[] value, MessagePackSerializerOptions options)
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

		// Token: 0x06000465 RID: 1125 RVA: 0x00017A1C File Offset: 0x00015C1C
		public sbyte[] Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			if (reader.TryReadNil())
			{
				return null;
			}
			int num = reader.ReadArrayHeader();
			if (num == 0)
			{
				return Array.Empty<sbyte>();
			}
			sbyte[] array = new sbyte[num];
			checked
			{
				for (int i = 0; i < array.Length; i++)
				{
					array[i] = reader.ReadSByte();
				}
				return array;
			}
		}

		// Token: 0x040001D2 RID: 466
		public static readonly SByteArrayFormatter Instance = new SByteArrayFormatter();
	}
}
