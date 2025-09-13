using System;

namespace MessagePack.Formatters
{
	// Token: 0x0200009D RID: 157
	public sealed class UInt16ArrayFormatter : IMessagePackFormatter<ushort[]>, IMessagePackFormatter
	{
		// Token: 0x06000413 RID: 1043 RVA: 0x000172C6 File Offset: 0x000154C6
		private UInt16ArrayFormatter()
		{
		}

		// Token: 0x06000414 RID: 1044 RVA: 0x000172D0 File Offset: 0x000154D0
		public void Serialize(ref MessagePackWriter writer, ushort[] value, MessagePackSerializerOptions options)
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

		// Token: 0x06000415 RID: 1045 RVA: 0x00017308 File Offset: 0x00015508
		public ushort[] Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			if (reader.TryReadNil())
			{
				return null;
			}
			int num = reader.ReadArrayHeader();
			if (num == 0)
			{
				return Array.Empty<ushort>();
			}
			ushort[] array = new ushort[num];
			checked
			{
				for (int i = 0; i < array.Length; i++)
				{
					array[i] = reader.ReadUInt16();
				}
				return array;
			}
		}

		// Token: 0x040001BE RID: 446
		public static readonly UInt16ArrayFormatter Instance = new UInt16ArrayFormatter();
	}
}
