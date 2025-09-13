using System;

namespace MessagePack.Formatters
{
	// Token: 0x0200007D RID: 125
	public sealed class ForceInt16BlockArrayFormatter : IMessagePackFormatter<short[]>, IMessagePackFormatter
	{
		// Token: 0x06000393 RID: 915 RVA: 0x00016602 File Offset: 0x00014802
		private ForceInt16BlockArrayFormatter()
		{
		}

		// Token: 0x06000394 RID: 916 RVA: 0x0001660C File Offset: 0x0001480C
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
					writer.WriteInt16(value[i]);
				}
			}
		}

		// Token: 0x06000395 RID: 917 RVA: 0x00016644 File Offset: 0x00014844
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
			options.Security.DepthStep(ref reader);
			checked
			{
				try
				{
					for (int i = 0; i < array.Length; i++)
					{
						array[i] = reader.ReadInt16();
					}
				}
				finally
				{
					int depth = reader.Depth;
					reader.Depth = depth - 1;
				}
				return array;
			}
		}

		// Token: 0x0400019E RID: 414
		public static readonly ForceInt16BlockArrayFormatter Instance = new ForceInt16BlockArrayFormatter();
	}
}
