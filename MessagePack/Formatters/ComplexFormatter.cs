using System;
using System.Numerics;

namespace MessagePack.Formatters
{
	// Token: 0x0200011E RID: 286
	public sealed class ComplexFormatter : IMessagePackFormatter<Complex>, IMessagePackFormatter
	{
		// Token: 0x060005F8 RID: 1528 RVA: 0x0001C898 File Offset: 0x0001AA98
		private ComplexFormatter()
		{
		}

		// Token: 0x060005F9 RID: 1529 RVA: 0x0001C8A0 File Offset: 0x0001AAA0
		public void Serialize(ref MessagePackWriter writer, Complex value, MessagePackSerializerOptions options)
		{
			writer.WriteArrayHeader(2);
			writer.Write(value.Real);
			writer.Write(value.Imaginary);
		}

		// Token: 0x060005FA RID: 1530 RVA: 0x0001C8C4 File Offset: 0x0001AAC4
		public Complex Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			if (reader.ReadArrayHeader() != 2)
			{
				throw new MessagePackSerializationException("Invalid Complex format.");
			}
			double real = reader.ReadDouble();
			double imaginary = reader.ReadDouble();
			return new Complex(real, imaginary);
		}

		// Token: 0x04000206 RID: 518
		public static readonly IMessagePackFormatter<Complex> Instance = new ComplexFormatter();
	}
}
