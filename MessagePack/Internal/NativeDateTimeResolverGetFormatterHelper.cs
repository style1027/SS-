using System;
using MessagePack.Formatters;

namespace MessagePack.Internal
{
	// Token: 0x02000067 RID: 103
	internal static class NativeDateTimeResolverGetFormatterHelper
	{
		// Token: 0x06000344 RID: 836 RVA: 0x00015E8C File Offset: 0x0001408C
		internal static object GetFormatter(Type t)
		{
			if (t == typeof(DateTime))
			{
				return NativeDateTimeFormatter.Instance;
			}
			if (t == typeof(DateTime?))
			{
				return new StaticNullableFormatter<DateTime>(NativeDateTimeFormatter.Instance);
			}
			if (t == typeof(DateTime[]))
			{
				return NativeDateTimeArrayFormatter.Instance;
			}
			return null;
		}
	}
}
