using System;
using System.Collections.Generic;
using MessagePack.Formatters;

namespace MessagePack.Resolvers
{
	/// <summary>
	/// Singleton version of <see cref="T:MessagePack.Resolvers.CompositeResolver" />, which can register a collection of formatters and resolvers to a single instance.
	/// </summary>
	// Token: 0x02000045 RID: 69
	public class StaticCompositeResolver : IFormatterResolver
	{
		// Token: 0x0600020A RID: 522 RVA: 0x0000BA67 File Offset: 0x00009C67
		private StaticCompositeResolver()
		{
			this.formatters = Array.Empty<IMessagePackFormatter>();
			this.resolvers = Array.Empty<IFormatterResolver>();
		}

		/// <summary>
		/// Initializes a singleton instance with the specified formatters.
		/// This method can only call before use StaticCompositeResolver.Instance.GetFormatter.
		/// If call twice in the Register methods, registered formatters and resolvers will be overridden.
		/// </summary>
		/// <param name="formatters">
		/// A list of instances of <see cref="T:MessagePack.Formatters.IMessagePackFormatter`1" />.
		/// The formatters are searched in the order given, so if two formatters support serializing the same type, the first one is used.
		/// </param>
		// Token: 0x0600020B RID: 523 RVA: 0x0000BA85 File Offset: 0x00009C85
		public void Register(params IMessagePackFormatter[] formatters)
		{
			if (this.freezed)
			{
				throw new InvalidOperationException("Register must call on startup(before use GetFormatter<T>).");
			}
			if (formatters == null)
			{
				throw new ArgumentNullException("formatters");
			}
			this.formatters = formatters;
			this.resolvers = Array.Empty<IFormatterResolver>();
		}

		/// <summary>
		/// Initializes a singleton instance with the specified formatters and sub-resolvers.
		/// This method can only call before use StaticCompositeResolver.Instance.GetFormatter.
		/// If call twice in the Register methods, registered formatters and resolvers will be overridden.
		/// </summary>
		/// <param name="resolvers">
		/// A list of resolvers to use for serializing types.
		/// The resolvers are searched in the order given, so if two resolvers support serializing the same type, the first one is used.
		/// </param>
		// Token: 0x0600020C RID: 524 RVA: 0x0000BABA File Offset: 0x00009CBA
		public void Register(params IFormatterResolver[] resolvers)
		{
			if (this.freezed)
			{
				throw new InvalidOperationException("Register must call on startup(before use GetFormatter<T>).");
			}
			if (resolvers == null)
			{
				throw new ArgumentNullException("resolvers");
			}
			this.formatters = Array.Empty<IMessagePackFormatter>();
			this.resolvers = resolvers;
		}

		/// <summary>
		/// Initializes a singleton instance with the specified formatters and sub-resolvers.
		/// This method can only call before use StaticCompositeResolver.Instance.GetFormatter.
		/// If call twice in the Register methods, registered formatters and resolvers will be overridden.
		/// </summary>
		/// <param name="formatters">
		/// A list of instances of <see cref="T:MessagePack.Formatters.IMessagePackFormatter`1" />.
		/// The formatters are searched in the order given, so if two formatters support serializing the same type, the first one is used.
		/// </param>
		/// <param name="resolvers">
		/// A list of resolvers to use for serializing types for which <paramref name="formatters" /> does not include a formatter.
		/// The resolvers are searched in the order given, so if two resolvers support serializing the same type, the first one is used.
		/// </param>
		// Token: 0x0600020D RID: 525 RVA: 0x0000BAEF File Offset: 0x00009CEF
		public void Register(IReadOnlyList<IMessagePackFormatter> formatters, IReadOnlyList<IFormatterResolver> resolvers)
		{
			if (this.freezed)
			{
				throw new InvalidOperationException("Register must call on startup(before use GetFormatter<T>).");
			}
			if (formatters == null)
			{
				throw new ArgumentNullException("formatters");
			}
			if (resolvers == null)
			{
				throw new ArgumentNullException("resolvers");
			}
			this.formatters = formatters;
			this.resolvers = resolvers;
		}

		/// <summary>
		/// Gets an <see cref="T:MessagePack.Formatters.IMessagePackFormatter`1" /> instance that can serialize or deserialize some type <typeparamref name="T" />.
		/// </summary>
		/// <typeparam name="T">The type of value to be serialized or deserialized.</typeparam>
		/// <returns>A formatter, if this resolver supplies one for type <typeparamref name="T" />; otherwise <c>null</c>.</returns>
		// Token: 0x0600020E RID: 526 RVA: 0x0000BB2E File Offset: 0x00009D2E
		public IMessagePackFormatter<T> GetFormatter<T>()
		{
			return StaticCompositeResolver.Cache<T>.Formatter;
		}

		// Token: 0x04000119 RID: 281
		public static readonly StaticCompositeResolver Instance = new StaticCompositeResolver();

		// Token: 0x0400011A RID: 282
		private bool freezed;

		// Token: 0x0400011B RID: 283
		private IReadOnlyList<IMessagePackFormatter> formatters;

		// Token: 0x0400011C RID: 284
		private IReadOnlyList<IFormatterResolver> resolvers;

		// Token: 0x02000160 RID: 352
		private static class Cache<T>
		{
			// Token: 0x060006C4 RID: 1732 RVA: 0x000202B4 File Offset: 0x0001E4B4
			static Cache()
			{
				StaticCompositeResolver.Instance.freezed = true;
				foreach (IMessagePackFormatter messagePackFormatter in StaticCompositeResolver.Instance.formatters)
				{
					IMessagePackFormatter<T> messagePackFormatter2 = messagePackFormatter as IMessagePackFormatter<T>;
					if (messagePackFormatter2 != null)
					{
						StaticCompositeResolver.Cache<T>.Formatter = messagePackFormatter2;
						return;
					}
				}
				foreach (IFormatterResolver formatterResolver in StaticCompositeResolver.Instance.resolvers)
				{
					IMessagePackFormatter<T> formatter = formatterResolver.GetFormatter<T>();
					if (formatter != null)
					{
						StaticCompositeResolver.Cache<T>.Formatter = formatter;
						break;
					}
				}
			}

			// Token: 0x040002AC RID: 684
			public static readonly IMessagePackFormatter<T> Formatter;
		}
	}
}
