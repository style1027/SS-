using System;

namespace MessagePack.Formatters
{
	// Token: 0x02000080 RID: 128
	public sealed class ForceInt32BlockArrayFormatter : IMessagePackFormatter<int[]>, IMessagePackFormatter
	{
		// Token: 0x0600039F RID: 927 RVA: 0x0001674A File Offset: 0x0001494A
		private ForceInt32BlockArrayFormatter()
		{
		}

		// Token: 0x060003A0 RID: 928 RVA: 0x00016754 File Offset: 0x00014954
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
					writer.WriteInt32(value[i]);
				}
			}
		}

		// Token: 0x060003A1 RID: 929 RVA: 0x0001678C File Offset: 0x0001498C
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
			options.Security.DepthStep(ref reader);
			checked
			{
				try
				{
					for (int i = 0; i < array.Length; i++)
					{
						array[i] = reader.ReadInt32();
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

		// Token: 0x040001A1 RID: 417
		public static readonly ForceInt32BlockArrayFormatter Instance = new ForceInt32BlockArrayFormatter();
	}
}
