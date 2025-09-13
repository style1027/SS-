using System;

namespace MessagePack.Formatters
{
	/// <summary>
	/// Force serialize object as typeless.
	/// </summary>
	// Token: 0x02000122 RID: 290
	public sealed class ForceTypelessFormatter<T> : IMessagePackFormatter<T>, IMessagePackFormatter
	{
		// Token: 0x06000606 RID: 1542 RVA: 0x0001CAE8 File Offset: 0x0001ACE8
		public void Serialize(ref MessagePackWriter writer, T value, MessagePackSerializerOptions options)
		{
			TypelessFormatter.Instance.Serialize(ref writer, value, options);
		}

		// Token: 0x06000607 RID: 1543 RVA: 0x0001CAFC File Offset: 0x0001ACFC
		public T Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			return (T)((object)TypelessFormatter.Instance.Deserialize(ref reader, options));
		}
	}
}
