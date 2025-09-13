using System;

namespace MessagePack.Formatters
{
	// Token: 0x02000091 RID: 145
	public sealed class ForceSByteBlockArrayFormatter : IMessagePackFormatter<sbyte[]>, IMessagePackFormatter
	{
		// Token: 0x060003E3 RID: 995 RVA: 0x00016E36 File Offset: 0x00015036
		private ForceSByteBlockArrayFormatter()
		{
		}

		// Token: 0x060003E4 RID: 996 RVA: 0x00016E40 File Offset: 0x00015040
		public void Serialize(ref MessagePackWriter writer, sbyte[] value, MessagePackSerializerOptions options)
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
					writer.WriteInt8(value[i]);
				}
			}
		}

		// Token: 0x060003E5 RID: 997 RVA: 0x00016E78 File Offset: 0x00015078
		public sbyte[] Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			if (reader.TryReadNil())
			{
				return null;
			}
			int num = reader.ReadArrayHeader();
			if (num == 0)
			{
				return Array.Empty<sbyte>();
			}
			sbyte[] array = new sbyte[num];
			options.Security.DepthStep(ref reader);
			checked
			{
				try
				{
					for (int i = 0; i < array.Length; i++)
					{
						array[i] = reader.ReadSByte();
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

		// Token: 0x040001B2 RID: 434
		public static readonly ForceSByteBlockArrayFormatter Instance = new ForceSByteBlockArrayFormatter();
	}
}
