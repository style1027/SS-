using System;

namespace MessagePack.Formatters
{
	/// <summary>
	/// The contract for serialization of some specific type.
	/// </summary>
	/// <typeparam name="T">The type to be serialized or deserialized.</typeparam>
	// Token: 0x02000108 RID: 264
	public interface IMessagePackFormatter<T> : IMessagePackFormatter
	{
		/// <summary>
		/// Serializes a value.
		/// </summary>
		/// <param name="writer">The writer to use when serializing the value.</param>
		/// <param name="value">The value to be serialized.</param>
		/// <param name="options">The serialization settings to use, including the resolver to use to obtain formatters for types that make up the composite type <typeparamref name="T" />.</param>
		// Token: 0x060005A6 RID: 1446
		void Serialize(ref MessagePackWriter writer, T value, MessagePackSerializerOptions options);

		/// <summary>
		/// Deserializes a value.
		/// </summary>
		/// <param name="reader">The reader to deserialize from.</param>
		/// <param name="options">The serialization settings to use, including the resolver to use to obtain formatters for types that make up the composite type <typeparamref name="T" />.</param>
		/// <returns>The deserialized value.</returns>
		// Token: 0x060005A7 RID: 1447
		T Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options);
	}
}
