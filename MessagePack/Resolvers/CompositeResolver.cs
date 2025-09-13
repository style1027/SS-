using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using MessagePack.Formatters;
using MessagePack.Internal;

namespace MessagePack.Resolvers
{
	/// <summary>
	/// Represents a collection of formatters and resolvers acting as one.
	/// </summary>
	/// <remarks>
	/// This class is not thread-safe for mutations. It is thread-safe when not being written to.
	/// </remarks>
	// Token: 0x02000032 RID: 50
	public static class CompositeResolver
	{
		/// <summary>
		/// Initializes a new instance of an <see cref="T:MessagePack.IFormatterResolver" /> with the specified formatters and sub-resolvers.
		/// </summary>
		/// <param name="formatters">
		/// A list of instances of <see cref="T:MessagePack.Formatters.IMessagePackFormatter`1" /> to prefer (above the <paramref name="resolvers" />).
		/// The formatters are searched in the order given, so if two formatters support serializing the same type, the first one is used.
		/// May not be null, but may be <see cref="M:System.Array.Empty``1" />.
		/// </param>
		/// <param name="resolvers">
		/// A list of resolvers to use for serializing types for which <paramref name="formatters" /> does not include a formatter.
		/// The resolvers are searched in the order given, so if two resolvers support serializing the same type, the first one is used.
		/// May not be null, but may be <see cref="M:System.Array.Empty``1" />.
		/// </param>
		/// <returns>
		/// An instance of <see cref="T:MessagePack.IFormatterResolver" />.
		/// </returns>
		// Token: 0x060001CC RID: 460 RVA: 0x0000A4E0 File Offset: 0x000086E0
		public static IFormatterResolver Create(IReadOnlyList<IMessagePackFormatter> formatters, IReadOnlyList<IFormatterResolver> resolvers)
		{
			if (formatters == null)
			{
				throw new ArgumentNullException("formatters");
			}
			if (resolvers == null)
			{
				throw new ArgumentNullException("resolvers");
			}
			IMessagePackFormatter[] subFormatters = formatters.ToArray<IMessagePackFormatter>();
			IFormatterResolver[] subResolvers = resolvers.ToArray<IFormatterResolver>();
			return new CompositeResolver.CachingResolver(subFormatters, subResolvers);
		}

		// Token: 0x060001CD RID: 461 RVA: 0x0000A51C File Offset: 0x0000871C
		public static IFormatterResolver Create(params IFormatterResolver[] resolvers)
		{
			return CompositeResolver.Create(Array.Empty<IMessagePackFormatter>(), resolvers);
		}

		// Token: 0x060001CE RID: 462 RVA: 0x0000A529 File Offset: 0x00008729
		public static IFormatterResolver Create(params IMessagePackFormatter[] formatters)
		{
			return CompositeResolver.Create(formatters, Array.Empty<IFormatterResolver>());
		}

		// Token: 0x040000DA RID: 218
		private static readonly ReadOnlyDictionary<Type, IMessagePackFormatter> EmptyFormattersByType = new ReadOnlyDictionary<Type, IMessagePackFormatter>(new Dictionary<Type, IMessagePackFormatter>());

		// Token: 0x02000146 RID: 326
		private class CachingResolver : IFormatterResolver
		{
			/// <summary>
			/// Initializes a new instance of the <see cref="T:MessagePack.Resolvers.CompositeResolver.CachingResolver" /> class.
			/// </summary>
			// Token: 0x06000693 RID: 1683 RVA: 0x0001F57C File Offset: 0x0001D77C
			internal CachingResolver(IMessagePackFormatter[] subFormatters, IFormatterResolver[] subResolvers)
			{
				if (subFormatters == null)
				{
					throw new ArgumentNullException("subFormatters");
				}
				this.subFormatters = subFormatters;
				if (subResolvers == null)
				{
					throw new ArgumentNullException("subResolvers");
				}
				this.subResolvers = subResolvers;
			}

			// Token: 0x06000694 RID: 1684 RVA: 0x0001F5CC File Offset: 0x0001D7CC
			public IMessagePackFormatter<T> GetFormatter<T>()
			{
				IMessagePackFormatter messagePackFormatter;
				if (!this.formattersCache.TryGetValue(typeof(T), out messagePackFormatter))
				{
					foreach (IMessagePackFormatter messagePackFormatter2 in this.subFormatters)
					{
						if (messagePackFormatter2 is IMessagePackFormatter<T>)
						{
							messagePackFormatter = messagePackFormatter2;
							IL_62:
							this.formattersCache.TryAdd(typeof(T), messagePackFormatter);
							goto IL_79;
						}
					}
					IFormatterResolver[] array2 = this.subResolvers;
					for (int i = 0; i < array2.Length; i++)
					{
						messagePackFormatter = array2[i].GetFormatter<T>();
						if (messagePackFormatter != null)
						{
							break;
						}
					}
					goto IL_62;
				}
				IL_79:
				return (IMessagePackFormatter<T>)messagePackFormatter;
			}

			// Token: 0x04000284 RID: 644
			private readonly ThreadsafeTypeKeyHashTable<IMessagePackFormatter> formattersCache = new ThreadsafeTypeKeyHashTable<IMessagePackFormatter>(4, 0.75f);

			// Token: 0x04000285 RID: 645
			private readonly IMessagePackFormatter[] subFormatters;

			// Token: 0x04000286 RID: 646
			private readonly IFormatterResolver[] subResolvers;
		}
	}
}
