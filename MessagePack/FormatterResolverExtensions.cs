using System;
using System.Linq.Expressions;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.ExceptionServices;
using MessagePack.Formatters;
using MessagePack.Internal;

namespace MessagePack
{
	// Token: 0x02000014 RID: 20
	public static class FormatterResolverExtensions
	{
		// Token: 0x060000DD RID: 221 RVA: 0x000068F0 File Offset: 0x00004AF0
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static IMessagePackFormatter<T> GetFormatterWithVerify<T>(this IFormatterResolver resolver)
		{
			if (resolver == null)
			{
				throw new ArgumentNullException("resolver");
			}
			IMessagePackFormatter<T> formatter;
			try
			{
				formatter = resolver.GetFormatter<T>();
			}
			catch (TypeInitializationException ex)
			{
				FormatterResolverExtensions.Throw(ex);
				return null;
			}
			if (formatter == null)
			{
				FormatterResolverExtensions.Throw(typeof(T), resolver);
			}
			return formatter;
		}

		// Token: 0x060000DE RID: 222 RVA: 0x00006944 File Offset: 0x00004B44
		private static void Throw(TypeInitializationException ex)
		{
			ExceptionDispatchInfo.Capture(ex.InnerException ?? ex).Throw();
		}

		// Token: 0x060000DF RID: 223 RVA: 0x0000695B File Offset: 0x00004B5B
		private static void Throw(Type t, IFormatterResolver resolver)
		{
			string fullName = t.FullName;
			string str = " is not registered in resolver: ";
			Type type = resolver.GetType();
			throw new FormatterNotRegisteredException(fullName + str + ((type != null) ? type.ToString() : null));
		}

		// Token: 0x060000E0 RID: 224 RVA: 0x00006984 File Offset: 0x00004B84
		public static object GetFormatterDynamic(this IFormatterResolver resolver, Type type)
		{
			if (resolver == null)
			{
				throw new ArgumentNullException("resolver");
			}
			if (type == null)
			{
				throw new ArgumentNullException("type");
			}
			Func<IFormatterResolver, IMessagePackFormatter> func;
			if (!FormatterResolverExtensions.FormatterGetters.TryGetValue(type, out func))
			{
				MethodInfo method = FormatterResolverExtensions.GetFormatterRuntimeMethod.MakeGenericMethod(new Type[]
				{
					type
				});
				ParameterExpression parameterExpression;
				func = Expression.Lambda<Func<IFormatterResolver, IMessagePackFormatter>>(Expression.Call(parameterExpression, method), new ParameterExpression[]
				{
					parameterExpression
				}).Compile();
				FormatterResolverExtensions.FormatterGetters.TryAdd(type, func);
			}
			return func(resolver);
		}

		// Token: 0x060000E1 RID: 225 RVA: 0x00006A16 File Offset: 0x00004C16
		internal static object GetFormatterDynamicWithVerify(this IFormatterResolver resolver, Type type)
		{
			object formatterDynamic = resolver.GetFormatterDynamic(type);
			if (formatterDynamic == null)
			{
				FormatterResolverExtensions.Throw(type, resolver);
			}
			return formatterDynamic;
		}

		// Token: 0x04000040 RID: 64
		private static readonly ThreadsafeTypeKeyHashTable<Func<IFormatterResolver, IMessagePackFormatter>> FormatterGetters = new ThreadsafeTypeKeyHashTable<Func<IFormatterResolver, IMessagePackFormatter>>(4, 0.75f);

		// Token: 0x04000041 RID: 65
		private static readonly MethodInfo GetFormatterRuntimeMethod = typeof(IFormatterResolver).GetRuntimeMethod("GetFormatter", Type.EmptyTypes);
	}
}
