using System;

namespace MessagePack.Formatters
{
	// Token: 0x020000AB RID: 171
	public sealed class NullableBooleanFormatter : IMessagePackFormatter<bool?>, IMessagePackFormatter
	{
		// Token: 0x0600044B RID: 1099 RVA: 0x000177DF File Offset: 0x000159DF
		private NullableBooleanFormatter()
		{
		}

		// Token: 0x0600044C RID: 1100 RVA: 0x000177E7 File Offset: 0x000159E7
		public void Serialize(ref MessagePackWriter writer, bool? value, MessagePackSerializerOptions options)
		{
			if (value == null)
			{
				writer.WriteNil();
				return;
			}
			writer.Write(value.Value);
		}

		// Token: 0x0600044D RID: 1101 RVA: 0x00017808 File Offset: 0x00015A08
		public bool? Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			if (reader.TryReadNil())
			{
				return null;
			}
			return new bool?(reader.ReadBoolean());
		}

		// Token: 0x040001CC RID: 460
		public static readonly NullableBooleanFormatter Instance = new NullableBooleanFormatter();
	}
}
