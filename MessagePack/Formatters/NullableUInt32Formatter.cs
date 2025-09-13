using System;

namespace MessagePack.Formatters
{
	// Token: 0x0200009F RID: 159
	public sealed class NullableUInt32Formatter : IMessagePackFormatter<uint?>, IMessagePackFormatter
	{
		// Token: 0x0600041B RID: 1051 RVA: 0x0001737F File Offset: 0x0001557F
		private NullableUInt32Formatter()
		{
		}

		// Token: 0x0600041C RID: 1052 RVA: 0x00017387 File Offset: 0x00015587
		public void Serialize(ref MessagePackWriter writer, uint? value, MessagePackSerializerOptions options)
		{
			if (value == null)
			{
				writer.WriteNil();
				return;
			}
			writer.Write(value.Value);
		}

		// Token: 0x0600041D RID: 1053 RVA: 0x000173A8 File Offset: 0x000155A8
		public uint? Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			if (reader.TryReadNil())
			{
				return null;
			}
			return new uint?(reader.ReadUInt32());
		}

		// Token: 0x040001C0 RID: 448
		public static readonly NullableUInt32Formatter Instance = new NullableUInt32Formatter();
	}
}
