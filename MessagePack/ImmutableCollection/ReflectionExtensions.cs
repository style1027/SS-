using System;
using System.Reflection;

namespace MessagePack.ImmutableCollection
{
	// Token: 0x0200007A RID: 122
	internal static class ReflectionExtensions
	{
		// Token: 0x0600038A RID: 906 RVA: 0x0001655D File Offset: 0x0001475D
		public static bool IsNullable(this TypeInfo type)
		{
			return type.IsGenericType && type.GetGenericTypeDefinition() == typeof(Nullable<>);
		}
	}
}
