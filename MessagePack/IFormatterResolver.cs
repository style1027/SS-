using System;
using MessagePack.Formatters;

namespace MessagePack
{
	/// <summary>
	/// Allows querying for a formatter for serializing or deserializing a particular <see cref="T:System.Type" />.
	/// </summary>
	// Token: 0x02000013 RID: 19
	public interface IFormatterResolver
	{
		/// <summary>
		/// Gets an <see cref="T:MessagePack.Formatters.IMessagePackFormatter`1" /> instance that can serialize or deserialize some type <typeparamref name="T" />.
		/// </summary>
		/// <typeparam name="T">The type of value to be serialized or deserialized.</typeparam>
		/// <returns>A formatter, if this resolver supplies one for type <typeparamref name="T" />; otherwise <c>null</c>.</returns>
		// Token: 0x060000DC RID: 220
		IMessagePackFormatter<T> GetFormatter<T>();
	}
}
