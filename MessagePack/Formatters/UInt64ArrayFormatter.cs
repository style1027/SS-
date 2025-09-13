using System;

namespace MessagePack.Formatters
{
	// Token: 0x020000A3 RID: 163
	public sealed class UInt64ArrayFormatter : IMessagePackFormatter<ulong[]>, IMessagePackFormatter
	{
		// Token: 0x0600042B RID: 1067 RVA: 0x000174F6 File Offset: 0x000156F6
		private UInt64ArrayFormatter()
		{
		}

		// Token: 0x0600042C RID: 1068 RVA: 0x00017500 File Offset: 0x00015700
		public void Serialize(ref MessagePackWriter writer, ulong[] value, MessagePackSerializerOptions options)
		{
			if (value == null)
			{
				writer.WriteNil();
				return;
			}
			writer.WriteArrayHeader(value.Length);
			checked
			{
				for (int i = 0; i < value.Length; i++)
				{
					writer.Write(value[i]);
				}
			}
		}

		// Token: 0x0600042D RID: 1069 RVA: 0x00017538 File Offset: 0x00015738
		public ulong[] Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			if (reader.TryReadNil())
			{
				return null;
			}
			int num = reader.ReadArrayHeader();
			if (num == 0)
			{
				return Array.Empty<ulong>();
			}
			ulong[] array = new ulong[num];
			checked
			{
				for (int i = 0; i < array.Length; i++)
				{
					array[i] = reader.ReadUInt64();
				}
				return array;
			}
		}

		// Token: 0x040001C4 RID: 452
		public static readonly UInt64ArrayFormatter Instance = new UInt64ArrayFormatter();
	}
}
