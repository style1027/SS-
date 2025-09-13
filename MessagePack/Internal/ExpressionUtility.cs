using System;
using System.Linq.Expressions;
using System.Reflection;

namespace MessagePack.Internal
{
	// Token: 0x02000055 RID: 85
	internal static class ExpressionUtility
	{
		// Token: 0x0600029C RID: 668 RVA: 0x0000F7E5 File Offset: 0x0000D9E5
		private static MethodInfo GetMethodInfoCore(LambdaExpression expression)
		{
			if (expression == null)
			{
				throw new ArgumentNullException("expression");
			}
			return (expression.Body as MethodCallExpression).Method;
		}

		/// <summary>
		/// Get MethodInfo from Expression for Static(with result) method.
		/// </summary>
		// Token: 0x0600029D RID: 669 RVA: 0x0000F805 File Offset: 0x0000DA05
		public static MethodInfo GetMethodInfo<T>(Expression<Func<T>> expression)
		{
			return ExpressionUtility.GetMethodInfoCore(expression);
		}

		/// <summary>
		/// Get MethodInfo from Expression for Static(void) method.
		/// </summary>
		// Token: 0x0600029E RID: 670 RVA: 0x0000F80D File Offset: 0x0000DA0D
		public static MethodInfo GetMethodInfo(Expression<Action> expression)
		{
			return ExpressionUtility.GetMethodInfoCore(expression);
		}

		/// <summary>
		/// Get MethodInfo from Expression for Instance(with result) method.
		/// </summary>
		// Token: 0x0600029F RID: 671 RVA: 0x0000F815 File Offset: 0x0000DA15
		public static MethodInfo GetMethodInfo<T, TR>(Expression<Func<T, TR>> expression)
		{
			return ExpressionUtility.GetMethodInfoCore(expression);
		}

		/// <summary>
		/// Get MethodInfo from Expression for Instance(void) method.
		/// </summary>
		// Token: 0x060002A0 RID: 672 RVA: 0x0000F81D File Offset: 0x0000DA1D
		public static MethodInfo GetMethodInfo<T>(Expression<Action<T>> expression)
		{
			return ExpressionUtility.GetMethodInfoCore(expression);
		}

		/// <summary>
		/// Get MethodInfo from Expression for Instance(with result) method.
		/// </summary>
		// Token: 0x060002A1 RID: 673 RVA: 0x0000F825 File Offset: 0x0000DA25
		public static MethodInfo GetMethodInfo<T, TArg1, TR>(Expression<Func<T, TArg1, TR>> expression)
		{
			return ExpressionUtility.GetMethodInfoCore(expression);
		}

		// Token: 0x060002A2 RID: 674 RVA: 0x0000F82D File Offset: 0x0000DA2D
		private static MemberInfo GetMemberInfoCore<T>(Expression<T> source)
		{
			if (source == null)
			{
				throw new ArgumentNullException("source");
			}
			return (source.Body as MemberExpression).Member;
		}

		// Token: 0x060002A3 RID: 675 RVA: 0x0000F84D File Offset: 0x0000DA4D
		public static PropertyInfo GetPropertyInfo<T, TR>(Expression<Func<T, TR>> expression)
		{
			return ExpressionUtility.GetMemberInfoCore<Func<T, TR>>(expression) as PropertyInfo;
		}

		// Token: 0x060002A4 RID: 676 RVA: 0x0000F85A File Offset: 0x0000DA5A
		public static FieldInfo GetFieldInfo<T, TR>(Expression<Func<T, TR>> expression)
		{
			return ExpressionUtility.GetMemberInfoCore<Func<T, TR>>(expression) as FieldInfo;
		}
	}
}
