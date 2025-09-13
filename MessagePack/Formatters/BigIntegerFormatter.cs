using System;
using System.Buffers;
using System.Numerics;

namespace MessagePack.Formatters
{
	// Token: 0x0200011D RID: 285
	public sealed class BigIntegerFormatter : IMessagePackFormatter<BigInteger>, IMessagePackFormatter
	{
		// Token: 0x060005F4 RID: 1524 RVA: 0x0001C84B File Offset: 0x0001AA4B
		private BigIntegerFormatter()
		{
		}

		// Token: 0x060005F5 RID: 1525 RVA: 0x0001C853 File Offset: 0x0001AA53
		public void Serialize(ref MessagePackWriter writer, BigInteger value, MessagePackSerializerOptions options)
		{
			writer.Write(value.ToByteArray());
		}

		// Token: 0x060005F6 RID: 1526 RVA: 0x0001C864 File Offset: 0x0001AA64
		public BigInteger Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			ReadOnlySequence<byte> value = reader.ReadBytes().Value;
			return new BigInteger(value.ToArray<byte>());
		}

		// Token: 0x04000205 RID: 517
		public static readonly IMessagePackFormatter<BigInteger> Instance = new BigIntegerFormatter();
	}
}
