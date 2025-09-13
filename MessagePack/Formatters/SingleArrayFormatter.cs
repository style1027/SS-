using System;

namespace MessagePack.Formatters
{
	// Token: 0x020000A6 RID: 166
	public sealed class SingleArrayFormatter : IMessagePackFormatter<float[]>, IMessagePackFormatter
	{
		// Token: 0x06000437 RID: 1079 RVA: 0x0001760E File Offset: 0x0001580E
		private SingleArrayFormatter()
		{
		}

		// Token: 0x06000438 RID: 1080 RVA: 0x00017618 File Offset: 0x00015818
		public void Serialize(ref MessagePackWriter writer, float[] value, MessagePackSerializerOptions options)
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

		// Token: 0x06000439 RID: 1081 RVA: 0x00017650 File Offset: 0x00015850
		public float[] Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			if (reader.TryReadNil())
			{
				return null;
			}
			int num = reader.ReadArrayHeader();
			if (num == 0)
			{
				return Array.Empty<float>();
			}
			float[] array = new float[num];
			checked
			{
				for (int i = 0; i < array.Length; i++)
				{
					array[i] = reader.ReadSingle();
				}
				return array;
			}
		}

		// Token: 0x040001C7 RID: 455
		public static readonly SingleArrayFormatter Instance = new SingleArrayFormatter();
	}
}
