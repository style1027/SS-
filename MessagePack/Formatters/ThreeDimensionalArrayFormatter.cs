using System;

namespace MessagePack.Formatters
{
	// Token: 0x0200010A RID: 266
	public sealed class ThreeDimensionalArrayFormatter<T> : IMessagePackFormatter<T[,,]>, IMessagePackFormatter
	{
		// Token: 0x060005AB RID: 1451 RVA: 0x0001B43C File Offset: 0x0001963C
		public void Serialize(ref MessagePackWriter writer, T[,,] value, MessagePackSerializerOptions options)
		{
			if (value == null)
			{
				writer.WriteNil();
				return;
			}
			int length = value.GetLength(0);
			int length2 = value.GetLength(1);
			int length3 = value.GetLength(2);
			IMessagePackFormatter<T> formatterWithVerify = options.Resolver.GetFormatterWithVerify<T>();
			writer.WriteArrayHeader(4);
			writer.Write(length);
			writer.Write(length2);
			writer.Write(length3);
			writer.WriteArrayHeader(value.Length);
			int upperBound = value.GetUpperBound(0);
			int upperBound2 = value.GetUpperBound(1);
			int upperBound3 = value.GetUpperBound(2);
			for (int i = value.GetLowerBound(0); i <= upperBound; i++)
			{
				for (int j = value.GetLowerBound(1); j <= upperBound2; j++)
				{
					for (int k = value.GetLowerBound(2); k <= upperBound3; k++)
					{
						T value2 = value[i, j, k];
						writer.CancellationToken.ThrowIfCancellationRequested();
						formatterWithVerify.Serialize(ref writer, value2, options);
					}
				}
			}
		}

		// Token: 0x060005AC RID: 1452 RVA: 0x0001B530 File Offset: 0x00019730
		public T[,,] Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			if (reader.TryReadNil())
			{
				return null;
			}
			IMessagePackFormatter<T> formatterWithVerify = options.Resolver.GetFormatterWithVerify<T>();
			if (reader.ReadArrayHeader() != 4)
			{
				throw new MessagePackSerializationException("Invalid T[,,] format");
			}
			int num = reader.ReadInt32();
			int num2 = reader.ReadInt32();
			int num3 = reader.ReadInt32();
			int num4 = reader.ReadArrayHeader();
			T[,,] array = new T[num, num2, num3];
			int num5 = 0;
			int num6 = 0;
			int num7 = -1;
			options.Security.DepthStep(ref reader);
			checked
			{
				try
				{
					for (int i = 0; i < num4; i++)
					{
						reader.CancellationToken.ThrowIfCancellationRequested();
						if (num7 < num3 - 1)
						{
							num7++;
						}
						else if (num6 < num2 - 1)
						{
							num7 = 0;
							num6++;
						}
						else
						{
							num7 = 0;
							num6 = 0;
							num5++;
						}
						array[num5, num6, num7] = formatterWithVerify.Deserialize(ref reader, options);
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

		// Token: 0x040001F3 RID: 499
		private const int ArrayLength = 4;
	}
}
