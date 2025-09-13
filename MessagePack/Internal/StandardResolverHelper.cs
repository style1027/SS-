using System;
using MessagePack.Formatters;
using MessagePack.ImmutableCollection;
using MessagePack.Resolvers;

namespace MessagePack.Internal
{
	// Token: 0x02000069 RID: 105
	internal static class StandardResolverHelper
	{
		// Token: 0x04000198 RID: 408
		public static readonly IFormatterResolver[] DefaultResolvers = new IFormatterResolver[]
		{
			BuiltinResolver.Instance,
			AttributeFormatterResolver.Instance,
			ImmutableCollectionResolver.Instance,
			CompositeResolver.Create(new IMessagePackFormatter[]
			{
				ExpandoObjectFormatter.Instance
			}),
			DynamicGenericResolver.Instance,
			DynamicUnionResolver.Instance
		};
	}
}
