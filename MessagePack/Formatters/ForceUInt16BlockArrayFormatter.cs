using System;

namespace MessagePack.Formatters
{
	// Token: 0x02000086 RID: 134
	public sealed class ForceUInt16BlockArrayFormatter : IMessagePackFormatter<ushort[]>, IMessagePackFormatter
	{
		// Token: 0x060003B7 RID: 951 RVA: 0x000169DA File Offset: 0x00014BDA
		private ForceUInt16BlockArrayFormatter()
		{
		}

		// Token: 0x060003B8 RID: 952 RVA: 0x000169E4 File Offset: 0x00014BE4
		public void Serialize(ref MessagePackWriter writer, ushort[] value, MessagePackSerializerOptions options)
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
					writer.WriteUInt16(value[i]);
				}
			}
		}

		// Token: 0x060003B9 RID: 953 RVA: 0x00016A1C File Offset: 0x00014C1C
		public ushort[] Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			if (reader.TryReadNil())
			{
				return null;
			}
			int num = reader.ReadArrayHeader();
			if (num == 0)
			{
				return Array.Empty<ushort>();
			}
			ushort[] array = new ushort[num];
			options.Security.DepthStep(ref reader);
			checked
			{
				try
				{
					for (int i = 0; i < array.Length; i++)
					{
						array[i] = reader.ReadUInt16();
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

		// Token: 0x040001A7 RID: 423
		public static readonly ForceUInt16BlockArrayFormatter Instance = new ForceUInt16BlockArrayFormatter();
	}
}
