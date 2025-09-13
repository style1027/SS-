using System;
using System.Reflection;
using MessagePack.Formatters;

namespace MessagePack.Internal
{
	// Token: 0x02000068 RID: 104
	internal static class ResolverUtilities
	{
		// Token: 0x06000345 RID: 837 RVA: 0x00015EE8 File Offset: 0x000140E8
		internal static IMessagePackFormatter ActivateFormatter(Type formatterType, object[] args = null)
		{
			if (args != null && args.Length != 0)
			{
				return (IMessagePackFormatter)Activator.CreateInstance(formatterType, args);
			}
			ConstructorInfo constructor = formatterType.GetConstructor(Type.EmptyTypes);
			if (constructor != null)
			{
				return (IMessagePackFormatter)constructor.Invoke(Array.Empty<object>());
			}
			FieldInfo fieldInfo = ResolverUtilities.FetchSingletonField(formatterType);
			if (fieldInfo != null)
			{
				return (IMessagePackFormatter)fieldInfo.GetValue(null);
			}
			throw new MessagePackSerializationException("The " + formatterType.FullName + " formatter has no default constructor nor implements the singleton pattern.");
		}

		// Token: 0x06000346 RID: 838 RVA: 0x00015F5C File Offset: 0x0001415C
		internal static FieldInfo FetchSingletonField(Type formatterType)
		{
			FieldInfo field = formatterType.GetField("Instance", BindingFlags.Static | BindingFlags.Public);
			if (field != null && field.IsInitOnly)
			{
				return field;
			}
			return null;
		}
	}
}
