using System;
using MessagePack.Formatters;

namespace MessagePack.Resolvers
{
	// Token: 0x0200003F RID: 63
	public sealed class NativeGuidResolver : IFormatterResolver
	{
		// Token: 0x060001F7 RID: 503 RVA: 0x0000B892 File Offset: 0x00009A92
		private NativeGuidResolver()
		{
		}

		// Token: 0x060001F8 RID: 504 RVA: 0x0000B89A File Offset: 0x00009A9A
		public IMessagePackFormatter<T> GetFormatter<T>()
		{
			return NativeGuidResolver.FormatterCache<T>.Formatter;
		}

		// Token: 0x060001F9 RID: 505 RVA: 0x0000B8A1 File Offset: 0x00009AA1
		private static object GetFormatterHelper(Type t)
		{
			if (t == typeof(Guid))
			{
				return NativeGuidFormatter.Instance;
			}
			if (t == typeof(Guid?))
			{
				return new StaticNullableFormatter<Guid>(NativeGuidFormatter.Instance);
			}
			return null;
		}

		/// <summary>
		/// The singleton instance that can be used.
		/// </summary>
		// Token: 0x0400010A RID: 266
		public static readonly NativeGuidResolver Instance = new NativeGuidResolver();

		// Token: 0x0200015A RID: 346
		private static class FormatterCache<T>
		{
			// Token: 0x040002A6 RID: 678
			public static readonly IMessagePackFormatter<T> Formatter = (IMessagePackFormatter<T>)NativeGuidResolver.GetFormatterHelper(typeof(T));
		}
	}
}
