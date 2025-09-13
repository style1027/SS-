using System;

namespace MessagePack.Formatters
{
	/// <summary>
	/// Serializes any instance of <see cref="T:System.Type" /> by its <see cref="P:System.Type.AssemblyQualifiedName" /> value.
	/// </summary>
	/// <typeparam name="T">The <see cref="T:System.Type" /> class itself or a derived type.</typeparam>
	// Token: 0x02000120 RID: 288
	public sealed class TypeFormatter<T> : IMessagePackFormatter<T>, IMessagePackFormatter where T : Type
	{
		// Token: 0x060005FF RID: 1535 RVA: 0x0001C9A8 File Offset: 0x0001ABA8
		private TypeFormatter()
		{
		}

		// Token: 0x06000600 RID: 1536 RVA: 0x0001C9B0 File Offset: 0x0001ABB0
		public void Serialize(ref MessagePackWriter writer, T value, MessagePackSerializerOptions options)
		{
			if (value == null)
			{
				writer.WriteNil();
				return;
			}
			writer.Write(value.AssemblyQualifiedName);
		}

		// Token: 0x06000601 RID: 1537 RVA: 0x0001C9D4 File Offset: 0x0001ABD4
		public T Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			if (reader.TryReadNil())
			{
				return default(T);
			}
			return (T)((object)Type.GetType(reader.ReadString(), true));
		}

		// Token: 0x04000207 RID: 519
		public static readonly IMessagePackFormatter<T> Instance = new TypeFormatter<T>();
	}
}
