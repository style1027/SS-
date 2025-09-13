using System;
using MessagePack.Formatters;

namespace MessagePack.Internal
{
	// Token: 0x02000063 RID: 99
	internal class AnonymousSerializableFormatter<T> : IMessagePackFormatter<T>, IMessagePackFormatter
	{
		// Token: 0x06000325 RID: 805 RVA: 0x00015073 File Offset: 0x00013273
		public AnonymousSerializableFormatter(byte[][] stringByteKeysField, object[] serializeCustomFormatters, object[] deserializeCustomFormatters, AnonymousSerializeFunc<T> serialize, AnonymousDeserializeFunc<T> deserialize)
		{
			this.stringByteKeysField = stringByteKeysField;
			this.serializeCustomFormatters = serializeCustomFormatters;
			this.deserializeCustomFormatters = deserializeCustomFormatters;
			this.serialize = serialize;
			this.deserialize = deserialize;
		}

		// Token: 0x06000326 RID: 806 RVA: 0x000150A0 File Offset: 0x000132A0
		public void Serialize(ref MessagePackWriter writer, T value, MessagePackSerializerOptions options)
		{
			if (this.serialize == null)
			{
				throw new MessagePackSerializationException(base.GetType().Name + " does not support Serialize.");
			}
			this.serialize(this.stringByteKeysField, this.serializeCustomFormatters, ref writer, value, options);
		}

		// Token: 0x06000327 RID: 807 RVA: 0x000150DF File Offset: 0x000132DF
		public T Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			if (this.deserialize == null)
			{
				throw new MessagePackSerializationException(base.GetType().Name + " does not support Deserialize.");
			}
			return this.deserialize(this.deserializeCustomFormatters, ref reader, options);
		}

		// Token: 0x0400018C RID: 396
		private readonly byte[][] stringByteKeysField;

		// Token: 0x0400018D RID: 397
		private readonly object[] serializeCustomFormatters;

		// Token: 0x0400018E RID: 398
		private readonly object[] deserializeCustomFormatters;

		// Token: 0x0400018F RID: 399
		private readonly AnonymousSerializeFunc<T> serialize;

		// Token: 0x04000190 RID: 400
		private readonly AnonymousDeserializeFunc<T> deserialize;
	}
}
