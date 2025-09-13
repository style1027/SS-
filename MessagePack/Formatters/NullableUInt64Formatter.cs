using System;

namespace MessagePack.Formatters
{
	// Token: 0x020000A2 RID: 162
	public sealed class NullableUInt64Formatter : IMessagePackFormatter<ulong?>, IMessagePackFormatter
	{
		// Token: 0x06000427 RID: 1063 RVA: 0x00017497 File Offset: 0x00015697
		private NullableUInt64Formatter()
		{
		}

		// Token: 0x06000428 RID: 1064 RVA: 0x0001749F File Offset: 0x0001569F
		public void Serialize(ref MessagePackWriter writer, ulong? value, MessagePackSerializerOptions options)
		{
			if (value == null)
			{
				writer.WriteNil();
				return;
			}
			writer.Write(value.Value);
		}

		// Token: 0x06000429 RID: 1065 RVA: 0x000174C0 File Offset: 0x000156C0
		public ulong? Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			if (reader.TryReadNil())
			{
				return null;
			}
			return new ulong?(reader.ReadUInt64());
		}

		// Token: 0x040001C3 RID: 451
		public static readonly NullableUInt64Formatter Instance = new NullableUInt64Formatter();
	}
}
