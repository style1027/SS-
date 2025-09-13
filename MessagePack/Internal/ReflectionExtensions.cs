using System;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;

namespace MessagePack.Internal
{
	// Token: 0x0200005A RID: 90
	internal static class ReflectionExtensions
	{
		// Token: 0x060002E6 RID: 742 RVA: 0x00011615 File Offset: 0x0000F815
		public static bool IsNullable(this TypeInfo type)
		{
			return type.IsGenericType && type.GetGenericTypeDefinition() == typeof(Nullable<>);
		}

		// Token: 0x060002E7 RID: 743 RVA: 0x00011636 File Offset: 0x0000F836
		public static bool IsPublic(this TypeInfo type)
		{
			return type.IsPublic;
		}

		// Token: 0x060002E8 RID: 744 RVA: 0x00011640 File Offset: 0x0000F840
		public static bool IsAnonymous(this TypeInfo type)
		{
			return type.Namespace == null && type.IsSealed && (type.Name.StartsWith("<>f__AnonymousType", StringComparison.Ordinal) || type.Name.StartsWith("<>__AnonType", StringComparison.Ordinal) || type.Name.StartsWith("VB$AnonymousType_", StringComparison.Ordinal)) && type.IsDefined(typeof(CompilerGeneratedAttribute), false);
		}

		// Token: 0x060002E9 RID: 745 RVA: 0x000116A9 File Offset: 0x0000F8A9
		public static bool IsIndexer(this PropertyInfo propertyInfo)
		{
			return propertyInfo.GetIndexParameters().Length != 0;
		}

		// Token: 0x060002EA RID: 746 RVA: 0x000116B5 File Offset: 0x0000F8B5
		public static bool IsConstructedGenericType(this TypeInfo type)
		{
			return type.AsType().IsConstructedGenericType;
		}

		// Token: 0x060002EB RID: 747 RVA: 0x000116C2 File Offset: 0x0000F8C2
		public static MethodInfo GetGetMethod(this PropertyInfo propInfo)
		{
			return propInfo.GetMethod;
		}

		// Token: 0x060002EC RID: 748 RVA: 0x000116CA File Offset: 0x0000F8CA
		public static MethodInfo GetSetMethod(this PropertyInfo propInfo)
		{
			return propInfo.SetMethod;
		}

		// Token: 0x060002ED RID: 749 RVA: 0x000116D4 File Offset: 0x0000F8D4
		public static bool HasPrivateCtorForSerialization(this TypeInfo type)
		{
			ConstructorInfo constructorInfo = type.DeclaredConstructors.SingleOrDefault((ConstructorInfo x) => x.GetCustomAttribute(false) != null);
			return constructorInfo != null && constructorInfo.Attributes.HasFlag(MethodAttributes.Private);
		}
	}
}
