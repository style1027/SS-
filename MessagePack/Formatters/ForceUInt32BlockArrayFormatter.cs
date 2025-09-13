using System;

namespace MessagePack.Formatters
{
	// Token: 0x02000089 RID: 137
	public sealed class ForceUInt32BlockArrayFormatter : IMessagePackFormatter<uint[]>, IMessagePackFormatter
	{
		// Token: 0x060003C3 RID: 963 RVA: 0x00016B22 File Offset: 0x00014D22
		private ForceUInt32BlockArrayFormatter()
		{
		}

		// Token: 0x060003C4 RID: 964 RVA: 0x00016B2C File Offset: 0x00014D2C
		public void Serialize(ref MessagePackWriter writer, uint[] value, MessagePackSerializerOptions options)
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
					writer.WriteUInt32(value[i]);
				}
			}
		}

		// Token: 0x060003C5 RID: 965 RVA: 0x00016B64 File Offset: 0x00014D64
		public uint[] Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			if (reader.TryReadNil())
			{
				return null;
			}
			int num = reader.ReadArrayHeader();
			if (num == 0)
			{
				return Array.Empty<uint>();
			}
			uint[] array = new uint[num];
			options.Security.DepthStep(ref reader);
			checked
			{
				try
				{
					for (int i = 0; i < array.Length; i++)
					{
						array[i] = reader.ReadUInt32();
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

		// Token: 0x040001AA RID: 426
		public static readonly ForceUInt32BlockArrayFormatter Instance = new ForceUInt32BlockArrayFormatter();
	}
}
