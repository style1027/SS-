using System;
using System.Collections;

namespace MessagePack.Formatters
{
	// Token: 0x0200011C RID: 284
	public sealed class BitArrayFormatter : IMessagePackFormatter<BitArray>, IMessagePackFormatter
	{
		// Token: 0x060005F0 RID: 1520 RVA: 0x0001C7B7 File Offset: 0x0001A9B7
		private BitArrayFormatter()
		{
		}

		// Token: 0x060005F1 RID: 1521 RVA: 0x0001C7C0 File Offset: 0x0001A9C0
		public void Serialize(ref MessagePackWriter writer, BitArray value, MessagePackSerializerOptions options)
		{
			if (value == null)
			{
				writer.WriteNil();
				return;
			}
			int length = value.Length;
			writer.WriteArrayHeader(length);
			checked
			{
				for (int i = 0; i < length; i++)
				{
					writer.Write(value.Get(i));
				}
			}
		}

		// Token: 0x060005F2 RID: 1522 RVA: 0x0001C800 File Offset: 0x0001AA00
		public BitArray Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			if (reader.TryReadNil())
			{
				return null;
			}
			int num = reader.ReadArrayHeader();
			BitArray bitArray = new BitArray(num);
			checked
			{
				for (int i = 0; i < num; i++)
				{
					bitArray[i] = reader.ReadBoolean();
				}
				return bitArray;
			}
		}

		// Token: 0x04000204 RID: 516
		public static readonly IMessagePackFormatter<BitArray> Instance = new BitArrayFormatter();
	}
}
