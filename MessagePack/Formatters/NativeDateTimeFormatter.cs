using System;

namespace MessagePack.Formatters
{
	/// <summary>
	/// Serialize by .NET native DateTime binary format.
	/// </summary>
	// Token: 0x020000F4 RID: 244
	public sealed class NativeDateTimeFormatter : IMessagePackFormatter<DateTime>, IMessagePackFormatter
	{
		// Token: 0x0600055C RID: 1372 RVA: 0x0001A5AC File Offset: 0x000187AC
		public void Serialize(ref MessagePackWriter writer, DateTime value, MessagePackSerializerOptions options)
		{
			long value2 = value.ToBinary();
			writer.Write(value2);
		}

		// Token: 0x0600055D RID: 1373 RVA: 0x0001A5C8 File Offset: 0x000187C8
		public DateTime Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			return DateTime.FromBinary(reader.ReadInt64());
		}

		// Token: 0x040001E5 RID: 485
		public static readonly NativeDateTimeFormatter Instance = new NativeDateTimeFormatter();
	}
}
