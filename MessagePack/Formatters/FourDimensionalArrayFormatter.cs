using System;

namespace MessagePack.Formatters
{
	// Token: 0x0200010B RID: 267
	public sealed class FourDimensionalArrayFormatter<T> : IMessagePackFormatter<T[,,,]>, IMessagePackFormatter
	{
		// Token: 0x060005AE RID: 1454 RVA: 0x0001B630 File Offset: 0x00019830
		public void Serialize(ref MessagePackWriter writer, T[,,,] value, MessagePackSerializerOptions options)
		{
			if (value == null)
			{
				writer.WriteNil();
				return;
			}
			int length = value.GetLength(0);
			int length2 = value.GetLength(1);
			int length3 = value.GetLength(2);
			int length4 = value.GetLength(3);
			IMessagePackFormatter<T> formatterWithVerify = options.Resolver.GetFormatterWithVerify<T>();
			writer.WriteArrayHeader(5);
			writer.Write(length);
			writer.Write(length2);
			writer.Write(length3);
			writer.Write(length4);
			writer.WriteArrayHeader(value.Length);
			int upperBound = value.GetUpperBound(0);
			int upperBound2 = value.GetUpperBound(1);
			int upperBound3 = value.GetUpperBound(2);
			int upperBound4 = value.GetUpperBound(3);
			for (int i = value.GetLowerBound(0); i <= upperBound; i++)
			{
				for (int j = value.GetLowerBound(1); j <= upperBound2; j++)
				{
					for (int k = value.GetLowerBound(2); k <= upperBound3; k++)
					{
						for (int l = value.GetLowerBound(3); l <= upperBound4; l++)
						{
							T value2 = value[i, j, k, l];
							writer.CancellationToken.ThrowIfCancellationRequested();
							formatterWithVerify.Serialize(ref writer, value2, options);
						}
					}
				}
			}
		}

		// Token: 0x060005AF RID: 1455 RVA: 0x0001B75C File Offset: 0x0001995C
		public T[,,,] Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			if (reader.TryReadNil())
			{
				return null;
			}
			IMessagePackFormatter<T> formatterWithVerify = options.Resolver.GetFormatterWithVerify<T>();
			if (reader.ReadArrayHeader() != 5)
			{
				throw new MessagePackSerializationException("Invalid T[,,,] format");
			}
			int num = reader.ReadInt32();
			int num2 = reader.ReadInt32();
			int num3 = reader.ReadInt32();
			int num4 = reader.ReadInt32();
			int num5 = reader.ReadArrayHeader();
			T[,,,] array = new T[num, num2, num3, num4];
			int num6 = 0;
			int num7 = 0;
			int num8 = 0;
			int num9 = -1;
			options.Security.DepthStep(ref reader);
			checked
			{
				try
				{
					for (int i = 0; i < num5; i++)
					{
						reader.CancellationToken.ThrowIfCancellationRequested();
						if (num9 < num4 - 1)
						{
							num9++;
						}
						else if (num8 < num3 - 1)
						{
							num9 = 0;
							num8++;
						}
						else if (num7 < num2 - 1)
						{
							num9 = 0;
							num8 = 0;
							num7++;
						}
						else
						{
							num9 = 0;
							num8 = 0;
							num7 = 0;
							num6++;
						}
						array[num6, num7, num8, num9] = formatterWithVerify.Deserialize(ref reader, options);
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

		// Token: 0x040001F4 RID: 500
		private const int ArrayLength = 5;
	}
}
