using System;

namespace MessagePack.Formatters
{
	// Token: 0x02000096 RID: 150
	public sealed class NullableInt32Formatter : IMessagePackFormatter<int?>, IMessagePackFormatter
	{
		// Token: 0x060003F7 RID: 1015 RVA: 0x00017037 File Offset: 0x00015237
		private NullableInt32Formatter()
		{
		}

		// Token: 0x060003F8 RID: 1016 RVA: 0x0001703F File Offset: 0x0001523F
		public void Serialize(ref MessagePackWriter writer, int? value, MessagePackSerializerOptions options)
		{
			if (value == null)
			{
				writer.WriteNil();
				return;
			}
			writer.Write(value.Value);
		}

		// Token: 0x060003F9 RID: 1017 RVA: 0x00017060 File Offset: 0x00015260
		public int? Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			if (reader.TryReadNil())
			{
				return null;
			}
			return new int?(reader.ReadInt32());
		}

		// Token: 0x040001B7 RID: 439
		public static readonly NullableInt32Formatter Instance = new NullableInt32Formatter();
	}
}
