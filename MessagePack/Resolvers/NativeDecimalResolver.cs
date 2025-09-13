using System;
using MessagePack.Formatters;

namespace MessagePack.Resolvers
{
	// Token: 0x0200003E RID: 62
	public sealed class NativeDecimalResolver : IFormatterResolver
	{
		// Token: 0x060001F3 RID: 499 RVA: 0x0000B83F File Offset: 0x00009A3F
		private NativeDecimalResolver()
		{
		}

		// Token: 0x060001F4 RID: 500 RVA: 0x0000B847 File Offset: 0x00009A47
		public IMessagePackFormatter<T> GetFormatter<T>()
		{
			return NativeDecimalResolver.FormatterCache<T>.Formatter;
		}

		// Token: 0x060001F5 RID: 501 RVA: 0x0000B84E File Offset: 0x00009A4E
		private static object GetFormatterHelper(Type t)
		{
			if (t == typeof(decimal))
			{
				return NativeDecimalFormatter.Instance;
			}
			if (t == typeof(decimal?))
			{
				return new StaticNullableFormatter<decimal>(NativeDecimalFormatter.Instance);
			}
			return null;
		}

		/// <summary>
		/// The singleton instance that can be used.
		/// </summary>
		// Token: 0x04000109 RID: 265
		public static readonly NativeDecimalResolver Instance = new NativeDecimalResolver();

		// Token: 0x02000159 RID: 345
		private static class FormatterCache<T>
		{
			// Token: 0x040002A5 RID: 677
			public static readonly IMessagePackFormatter<T> Formatter = (IMessagePackFormatter<T>)NativeDecimalResolver.GetFormatterHelper(typeof(T));
		}
	}
}
