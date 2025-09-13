using System;

namespace MessagePack.Formatters
{
	// Token: 0x02000083 RID: 131
	public sealed class ForceInt64BlockArrayFormatter : IMessagePackFormatter<long[]>, IMessagePackFormatter
	{
		// Token: 0x060003AB RID: 939 RVA: 0x00016892 File Offset: 0x00014A92
		private ForceInt64BlockArrayFormatter()
		{
		}

		// Token: 0x060003AC RID: 940 RVA: 0x0001689C File Offset: 0x00014A9C
		public void Serialize(ref MessagePackWriter writer, long[] value, MessagePackSerializerOptions options)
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
					writer.WriteInt64(value[i]);
				}
			}
		}

		// Token: 0x060003AD RID: 941 RVA: 0x000168D4 File Offset: 0x00014AD4
		public long[] Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			if (reader.TryReadNil())
			{
				return null;
			}
			int num = reader.ReadArrayHeader();
			if (num == 0)
			{
				return Array.Empty<long>();
			}
			long[] array = new long[num];
			options.Security.DepthStep(ref reader);
			checked
			{
				try
				{
					for (int i = 0; i < array.Length; i++)
					{
						array[i] = reader.ReadInt64();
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

		// Token: 0x040001A4 RID: 420
		public static readonly ForceInt64BlockArrayFormatter Instance = new ForceInt64BlockArrayFormatter();
	}
}
