using System;

namespace MessagePack.Formatters
{
	// Token: 0x020000A0 RID: 160
	public sealed class UInt32ArrayFormatter : IMessagePackFormatter<uint[]>, IMessagePackFormatter
	{
		// Token: 0x0600041F RID: 1055 RVA: 0x000173DE File Offset: 0x000155DE
		private UInt32ArrayFormatter()
		{
		}

		// Token: 0x06000420 RID: 1056 RVA: 0x000173E8 File Offset: 0x000155E8
		public void Serialize(ref MessagePackWriter writer, uint[] value, MessagePackSerializerOptions options)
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

		// Token: 0x06000421 RID: 1057 RVA: 0x00017420 File Offset: 0x00015620
		public uint[] Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			if (reader.TryReadNil())
			{
				return null;
			}
			int num = reader.ReadArrayHeader();
			if (num == 0)
			{
				return Array.Empty<uint>();
			}
			uint[] array = new uint[num];
			checked
			{
				for (int i = 0; i < array.Length; i++)
				{
					array[i] = reader.ReadUInt32();
				}
				return array;
			}
		}

		// Token: 0x040001C1 RID: 449
		public static readonly UInt32ArrayFormatter Instance = new UInt32ArrayFormatter();
	}
}
