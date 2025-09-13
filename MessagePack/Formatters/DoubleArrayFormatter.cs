using System;

namespace MessagePack.Formatters
{
	// Token: 0x020000A9 RID: 169
	public sealed class DoubleArrayFormatter : IMessagePackFormatter<double[]>, IMessagePackFormatter
	{
		// Token: 0x06000443 RID: 1091 RVA: 0x00017726 File Offset: 0x00015926
		private DoubleArrayFormatter()
		{
		}

		// Token: 0x06000444 RID: 1092 RVA: 0x00017730 File Offset: 0x00015930
		public void Serialize(ref MessagePackWriter writer, double[] value, MessagePackSerializerOptions options)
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

		// Token: 0x06000445 RID: 1093 RVA: 0x00017768 File Offset: 0x00015968
		public double[] Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			if (reader.TryReadNil())
			{
				return null;
			}
			int num = reader.ReadArrayHeader();
			if (num == 0)
			{
				return Array.Empty<double>();
			}
			double[] array = new double[num];
			checked
			{
				for (int i = 0; i < array.Length; i++)
				{
					array[i] = reader.ReadDouble();
				}
				return array;
			}
		}

		// Token: 0x040001CA RID: 458
		public static readonly DoubleArrayFormatter Instance = new DoubleArrayFormatter();
	}
}
