using System;

namespace MessagePack.Formatters
{
	// Token: 0x02000094 RID: 148
	public sealed class Int16ArrayFormatter : IMessagePackFormatter<short[]>, IMessagePackFormatter
	{
		// Token: 0x060003EF RID: 1007 RVA: 0x00016F7E File Offset: 0x0001517E
		private Int16ArrayFormatter()
		{
		}

		// Token: 0x060003F0 RID: 1008 RVA: 0x00016F88 File Offset: 0x00015188
		public void Serialize(ref MessagePackWriter writer, short[] value, MessagePackSerializerOptions options)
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

		// Token: 0x060003F1 RID: 1009 RVA: 0x00016FC0 File Offset: 0x000151C0
		public short[] Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			if (reader.TryReadNil())
			{
				return null;
			}
			int num = reader.ReadArrayHeader();
			if (num == 0)
			{
				return Array.Empty<short>();
			}
			short[] array = new short[num];
			checked
			{
				for (int i = 0; i < array.Length; i++)
				{
					array[i] = reader.ReadInt16();
				}
				return array;
			}
		}

		// Token: 0x040001B5 RID: 437
		public static readonly Int16ArrayFormatter Instance = new Int16ArrayFormatter();
	}
}
