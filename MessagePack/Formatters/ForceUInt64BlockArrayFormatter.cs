using System;

namespace MessagePack.Formatters
{
	// Token: 0x0200008C RID: 140
	public sealed class ForceUInt64BlockArrayFormatter : IMessagePackFormatter<ulong[]>, IMessagePackFormatter
	{
		// Token: 0x060003CF RID: 975 RVA: 0x00016C6A File Offset: 0x00014E6A
		private ForceUInt64BlockArrayFormatter()
		{
		}

		// Token: 0x060003D0 RID: 976 RVA: 0x00016C74 File Offset: 0x00014E74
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
					writer.WriteUInt64(value[i]);
				}
			}
		}

		// Token: 0x060003D1 RID: 977 RVA: 0x00016CAC File Offset: 0x00014EAC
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
			options.Security.DepthStep(ref reader);
			checked
			{
				try
				{
					for (int i = 0; i < array.Length; i++)
					{
						array[i] = reader.ReadUInt64();
					}
				}
				finally
				{
					int depth = reader.Depth;
					reader.Depth = depth - 1;
				}
				return array;
			}
		}

		// Token: 0x040001AD RID: 429
		public static readonly ForceUInt64BlockArrayFormatter Instance = new ForceUInt64BlockArrayFormatter();
	}
}
