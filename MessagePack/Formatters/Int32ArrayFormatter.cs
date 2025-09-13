using System;

namespace MessagePack.Formatters
{
	// Token: 0x02000097 RID: 151
	public sealed class Int32ArrayFormatter : IMessagePackFormatter<int[]>, IMessagePackFormatter
	{
		// Token: 0x060003FB RID: 1019 RVA: 0x00017096 File Offset: 0x00015296
		private Int32ArrayFormatter()
		{
		}

		// Token: 0x060003FC RID: 1020 RVA: 0x000170A0 File Offset: 0x000152A0
		public void Serialize(ref MessagePackWriter writer, int[] value, MessagePackSerializerOptions options)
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

		// Token: 0x060003FD RID: 1021 RVA: 0x000170D8 File Offset: 0x000152D8
		public int[] Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			if (reader.TryReadNil())
			{
				return null;
			}
			int num = reader.ReadArrayHeader();
			if (num == 0)
			{
				return Array.Empty<int>();
			}
			int[] array = new int[num];
			checked
			{
				for (int i = 0; i < array.Length; i++)
				{
					array[i] = reader.ReadInt32();
				}
				return array;
			}
		}

		// Token: 0x040001B8 RID: 440
		public static readonly Int32ArrayFormatter Instance = new Int32ArrayFormatter();
	}
}
