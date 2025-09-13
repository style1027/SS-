using System;

namespace MessagePack.Formatters
{
	// Token: 0x02000109 RID: 265
	public sealed class TwoDimensionalArrayFormatter<T> : IMessagePackFormatter<T[,]>, IMessagePackFormatter
	{
		// Token: 0x060005A8 RID: 1448 RVA: 0x0001B2A4 File Offset: 0x000194A4
		public void Serialize(ref MessagePackWriter writer, T[,] value, MessagePackSerializerOptions options)
		{
			if (value == null)
			{
				writer.WriteNil();
				return;
			}
			int length = value.GetLength(0);
			int length2 = value.GetLength(1);
			IMessagePackFormatter<T> formatterWithVerify = options.Resolver.GetFormatterWithVerify<T>();
			writer.WriteArrayHeader(3);
			writer.Write(length);
			writer.Write(length2);
			writer.WriteArrayHeader(value.Length);
			int upperBound = value.GetUpperBound(0);
			int upperBound2 = value.GetUpperBound(1);
			for (int i = value.GetLowerBound(0); i <= upperBound; i++)
			{
				for (int j = value.GetLowerBound(1); j <= upperBound2; j++)
				{
					T value2 = value[i, j];
					writer.CancellationToken.ThrowIfCancellationRequested();
					formatterWithVerify.Serialize(ref writer, value2, options);
				}
			}
		}

		// Token: 0x060005A9 RID: 1449 RVA: 0x0001B360 File Offset: 0x00019560
		public T[,] Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			if (reader.TryReadNil())
			{
				return null;
			}
			IMessagePackFormatter<T> formatterWithVerify = options.Resolver.GetFormatterWithVerify<T>();
			if (reader.ReadArrayHeader() != 3)
			{
				throw new MessagePackSerializationException("Invalid T[,] format");
			}
			int num = reader.ReadInt32();
			int num2 = reader.ReadInt32();
			int num3 = reader.ReadArrayHeader();
			T[,] array = new T[num, num2];
			int num4 = 0;
			int num5 = -1;
			options.Security.DepthStep(ref reader);
			checked
			{
				try
				{
					for (int i = 0; i < num3; i++)
					{
						reader.CancellationToken.ThrowIfCancellationRequested();
						if (num5 < num2 - 1)
						{
							num5++;
						}
						else
						{
							num5 = 0;
							num4++;
						}
						array[num4, num5] = formatterWithVerify.Deserialize(ref reader, options);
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

		// Token: 0x040001F2 RID: 498
		private const int ArrayLength = 3;
	}
}
