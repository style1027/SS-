using System;

namespace MessagePack.Formatters
{
	// Token: 0x0200010F RID: 271
	public sealed class StaticNullableFormatter<T> : IMessagePackFormatter<T?>, IMessagePackFormatter where T : struct
	{
		// Token: 0x060005BC RID: 1468 RVA: 0x0001B941 File Offset: 0x00019B41
		public StaticNullableFormatter(IMessagePackFormatter<T> underlyingFormatter)
		{
			this.underlyingFormatter = underlyingFormatter;
		}

		// Token: 0x060005BD RID: 1469 RVA: 0x0001B950 File Offset: 0x00019B50
		public void Serialize(ref MessagePackWriter writer, T? value, MessagePackSerializerOptions options)
		{
			if (value == null)
			{
				writer.WriteNil();
				return;
			}
			this.underlyingFormatter.Serialize(ref writer, value.Value, options);
		}

		// Token: 0x060005BE RID: 1470 RVA: 0x0001B978 File Offset: 0x00019B78
		public T? Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			if (reader.TryReadNil())
			{
				return null;
			}
			return new T?(this.underlyingFormatter.Deserialize(ref reader, options));
		}

		// Token: 0x040001F7 RID: 503
		private readonly IMessagePackFormatter<T> underlyingFormatter;
	}
}
