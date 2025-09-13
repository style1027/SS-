using System;
using System.Collections.Generic;
using MessagePack.Formatters;

namespace MessagePack.Resolvers
{
	/// <summary>
	/// Embeds the full name of .NET types for <see cref="T:System.Object" /> typed fields/collection items
	/// Preserves .NET <see cref="T:System.DateTime" /> timezone.
	/// </summary>
	// Token: 0x02000046 RID: 70
	public sealed class TypelessContractlessStandardResolver : IFormatterResolver
	{
		// Token: 0x06000210 RID: 528 RVA: 0x0000BB44 File Offset: 0x00009D44
		static TypelessContractlessStandardResolver()
		{
			TypelessContractlessStandardResolver.Instance = new TypelessContractlessStandardResolver();
			TypelessContractlessStandardResolver.Options = new MessagePackSerializerOptions(TypelessContractlessStandardResolver.Instance);
		}

		// Token: 0x06000211 RID: 529 RVA: 0x0000BBC7 File Offset: 0x00009DC7
		public IMessagePackFormatter<T> GetFormatter<T>()
		{
			return this.resolverCache.GetFormatter<T>();
		}

		/// <summary>
		/// The singleton instance that can be used.
		/// </summary>
		// Token: 0x0400011D RID: 285
		public static readonly TypelessContractlessStandardResolver Instance;

		/// <summary>
		/// A <see cref="T:MessagePack.MessagePackSerializerOptions" /> instance with this formatter pre-configured.
		/// </summary>
		// Token: 0x0400011E RID: 286
		public static readonly MessagePackSerializerOptions Options;

		/// <summary>
		/// A *private* list of resolvers. If we ever want to expose any of these (so the user can adjust settings, etc.)
		/// then we must make this an instance collection instead of a static collection so that each consumer can have their own settings.
		/// </summary>
		// Token: 0x0400011F RID: 287
		private static readonly IReadOnlyList<IFormatterResolver> Resolvers = new IFormatterResolver[]
		{
			NativeDateTimeResolver.Instance,
			ForceSizePrimitiveObjectResolver.Instance,
			BuiltinResolver.Instance,
			AttributeFormatterResolver.Instance,
			DynamicEnumResolver.Instance,
			DynamicGenericResolver.Instance,
			DynamicUnionResolver.Instance,
			DynamicObjectResolver.Instance,
			DynamicContractlessObjectResolverAllowPrivate.Instance,
			TypelessObjectResolver.Instance
		};

		// Token: 0x04000120 RID: 288
		private readonly TypelessContractlessStandardResolver.ResolverCache resolverCache = new TypelessContractlessStandardResolver.ResolverCache(TypelessContractlessStandardResolver.Resolvers);

		// Token: 0x02000161 RID: 353
		private class ResolverCache : CachingFormatterResolver
		{
			// Token: 0x060006C5 RID: 1733 RVA: 0x00020364 File Offset: 0x0001E564
			internal ResolverCache(IReadOnlyList<IFormatterResolver> resolvers)
			{
				if (resolvers == null)
				{
					throw new ArgumentNullException("resolvers");
				}
				this.resolvers = resolvers;
			}

			// Token: 0x060006C6 RID: 1734 RVA: 0x00020384 File Offset: 0x0001E584
			protected override IMessagePackFormatter<T> GetFormatterCore<T>()
			{
				foreach (IFormatterResolver formatterResolver in this.resolvers)
				{
					IMessagePackFormatter<T> formatter = formatterResolver.GetFormatter<T>();
					if (formatter != null)
					{
						return formatter;
					}
				}
				return null;
			}

			// Token: 0x040002AD RID: 685
			private readonly IReadOnlyList<IFormatterResolver> resolvers;
		}
	}
}
