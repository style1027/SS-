using System;
using System.Collections.Generic;
using System.Dynamic;
using MessagePack.Formatters;

namespace MessagePack.Resolvers
{
	/// <summary>
	/// A resolver for use when deserializing MessagePack data where the schema is not known at compile-time
	/// such that strong-types can be instantiated.
	/// Instead, <see cref="T:System.Dynamic.ExpandoObject" /> is used wherever a MessagePack <em>map</em> is encountered.
	/// </summary>
	// Token: 0x0200003C RID: 60
	public static class ExpandoObjectResolver
	{
		/// <summary>
		/// The resolver to use to deserialize into C#'s <c>dynamic</c> keyword.
		/// </summary>
		/// <remarks>
		/// This resolver includes more than just the <see cref="T:MessagePack.Formatters.ExpandoObjectFormatter" />.
		/// </remarks>
		// Token: 0x04000105 RID: 261
		public static readonly IFormatterResolver Instance = CompositeResolver.Create(new IMessagePackFormatter[]
		{
			ExpandoObjectFormatter.Instance,
			new ExpandoObjectResolver.PrimitiveObjectWithExpandoMaps()
		}, new IFormatterResolver[]
		{
			BuiltinResolver.Instance
		});

		/// <summary>
		/// A set of options that includes the <see cref="F:MessagePack.Resolvers.ExpandoObjectResolver.Instance" />
		/// and puts the deserializer into <see cref="F:MessagePack.MessagePackSecurity.UntrustedData" /> mode.
		/// </summary>
		// Token: 0x04000106 RID: 262
		public static readonly MessagePackSerializerOptions Options = MessagePackSerializerOptions.Standard.WithSecurity(MessagePackSecurity.UntrustedData).WithResolver(ExpandoObjectResolver.Instance);

		// Token: 0x02000157 RID: 343
		private class PrimitiveObjectWithExpandoMaps : PrimitiveObjectFormatter
		{
			// Token: 0x060006BA RID: 1722 RVA: 0x00020054 File Offset: 0x0001E254
			protected override object DeserializeMap(ref MessagePackReader reader, int length, MessagePackSerializerOptions options)
			{
				IMessagePackFormatter<string> formatterWithVerify = options.Resolver.GetFormatterWithVerify<string>();
				IMessagePackFormatter<object> formatter = options.Resolver.GetFormatter<object>();
				IDictionary<string, object> dictionary = new ExpandoObject();
				checked
				{
					for (int i = 0; i < length; i++)
					{
						string key = formatterWithVerify.Deserialize(ref reader, options);
						object value = formatter.Deserialize(ref reader, options);
						dictionary.Add(key, value);
					}
					return dictionary;
				}
			}
		}
	}
}
