using System;
using System.Reflection;
using MessagePack.Formatters;
using MessagePack.Internal;

namespace MessagePack.Resolvers
{
	/// <summary>
	/// Get formatter from <see cref="T:MessagePack.MessagePackFormatterAttribute" />.
	/// </summary>
	// Token: 0x0200002F RID: 47
	public sealed class AttributeFormatterResolver : IFormatterResolver
	{
		// Token: 0x060001C3 RID: 451 RVA: 0x0000A446 File Offset: 0x00008646
		private AttributeFormatterResolver()
		{
		}

		// Token: 0x060001C4 RID: 452 RVA: 0x0000A44E File Offset: 0x0000864E
		public IMessagePackFormatter<T> GetFormatter<T>()
		{
			return AttributeFormatterResolver.FormatterCache<T>.Formatter;
		}

		/// <summary>
		/// The singleton instance that can be used.
		/// </summary>
		// Token: 0x040000D7 RID: 215
		public static readonly AttributeFormatterResolver Instance = new AttributeFormatterResolver();

		// Token: 0x02000144 RID: 324
		private static class FormatterCache<T>
		{
			// Token: 0x06000691 RID: 1681 RVA: 0x0001F4F8 File Offset: 0x0001D6F8
			static FormatterCache()
			{
				MessagePackFormatterAttribute customAttribute = typeof(T).GetTypeInfo().GetCustomAttribute<MessagePackFormatterAttribute>();
				if (customAttribute == null)
				{
					return;
				}
				Type type = customAttribute.FormatterType;
				if (type.IsGenericType && !type.IsConstructedGenericType)
				{
					type = type.MakeGenericType(typeof(T).GetGenericArguments());
				}
				AttributeFormatterResolver.FormatterCache<T>.Formatter = (IMessagePackFormatter<T>)ResolverUtilities.ActivateFormatter(type, customAttribute.Arguments);
			}

			// Token: 0x04000282 RID: 642
			public static readonly IMessagePackFormatter<T> Formatter;
		}
	}
}
