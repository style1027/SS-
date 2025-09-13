using System;
using MessagePack.Formatters;
using MessagePack.Internal;

namespace MessagePack.Resolvers
{
	/// <summary>
	/// A base class for <see cref="T:MessagePack.IFormatterResolver" /> classes that want to cache their responses for perf reasons.
	/// </summary>
	// Token: 0x02000031 RID: 49
	internal abstract class CachingFormatterResolver : IFormatterResolver
	{
		/// <inheritdoc />
		// Token: 0x060001C9 RID: 457 RVA: 0x0000A47C File Offset: 0x0000867C
		public IMessagePackFormatter<T> GetFormatter<T>()
		{
			IMessagePackFormatter formatterCore;
			if (!this.formatters.TryGetValue(typeof(T), out formatterCore))
			{
				formatterCore = this.GetFormatterCore<T>();
				this.formatters.TryAdd(typeof(T), formatterCore);
			}
			return (IMessagePackFormatter<T>)formatterCore;
		}

		/// <summary>
		/// Looks up a formatter for a type that has not been previously cached.
		/// </summary>
		/// <typeparam name="T">The type to be formatted.</typeparam>
		/// <returns>The formatter to use, or <c>null</c> if none found.</returns>
		// Token: 0x060001CA RID: 458
		protected abstract IMessagePackFormatter<T> GetFormatterCore<T>();

		/// <summary>
		/// The cache of types to their formatters.
		/// </summary>
		// Token: 0x040000D9 RID: 217
		private readonly ThreadsafeTypeKeyHashTable<IMessagePackFormatter> formatters = new ThreadsafeTypeKeyHashTable<IMessagePackFormatter>(4, 0.75f);
	}
}
