using System;
using System.Diagnostics;

namespace Nerdbank.Streams
{
	// Token: 0x02000009 RID: 9
	internal static class Requires
	{
		/// <summary>
		/// Throws an <see cref="T:System.ArgumentOutOfRangeException" /> if a condition does not evaluate to true.
		/// </summary>
		// Token: 0x06000023 RID: 35 RVA: 0x00002678 File Offset: 0x00000878
		[DebuggerStepThrough]
		public static void Range(bool condition, string parameterName, string message = null)
		{
			if (!condition)
			{
				Requires.FailRange(parameterName, message);
			}
		}

		/// <summary>
		/// Throws an <see cref="T:System.ArgumentOutOfRangeException" /> if a condition does not evaluate to true.
		/// </summary>
		/// <returns>Nothing.  This method always throws.</returns>
		// Token: 0x06000024 RID: 36 RVA: 0x00002685 File Offset: 0x00000885
		[DebuggerStepThrough]
		public static Exception FailRange(string parameterName, string message = null)
		{
			if (string.IsNullOrEmpty(message))
			{
				throw new ArgumentOutOfRangeException(parameterName);
			}
			throw new ArgumentOutOfRangeException(parameterName, message);
		}

		/// <summary>
		/// Throws an exception if the specified parameter's value is null.
		/// </summary>
		/// <typeparam name="T">The type of the parameter.</typeparam>
		/// <param name="value">The value of the argument.</param>
		/// <param name="parameterName">The name of the parameter to include in any thrown exception.</param>
		/// <returns>The value of the parameter.</returns>
		/// <exception cref="T:System.ArgumentNullException">Thrown if <paramref name="value" /> is <c>null</c>.</exception>
		// Token: 0x06000025 RID: 37 RVA: 0x0000269D File Offset: 0x0000089D
		[DebuggerStepThrough]
		public static T NotNull<T>(T value, string parameterName) where T : class
		{
			if (value == null)
			{
				throw new ArgumentNullException(parameterName);
			}
			return value;
		}

		/// <summary>
		/// Throws an ArgumentException if a condition does not evaluate to true.
		/// </summary>
		// Token: 0x06000026 RID: 38 RVA: 0x000026AF File Offset: 0x000008AF
		[DebuggerStepThrough]
		public static void Argument(bool condition, string parameterName, string message)
		{
			if (!condition)
			{
				throw new ArgumentException(message, parameterName);
			}
		}

		/// <summary>
		/// Throws an ArgumentException if a condition does not evaluate to true.
		/// </summary>
		// Token: 0x06000027 RID: 39 RVA: 0x000026BC File Offset: 0x000008BC
		[DebuggerStepThrough]
		public static void Argument(bool condition, string parameterName, string message, object arg1)
		{
			if (!condition)
			{
				throw new ArgumentException(string.Format(message, arg1), parameterName);
			}
		}

		/// <summary>
		/// Throws an ArgumentException if a condition does not evaluate to true.
		/// </summary>
		// Token: 0x06000028 RID: 40 RVA: 0x000026CF File Offset: 0x000008CF
		[DebuggerStepThrough]
		public static void Argument(bool condition, string parameterName, string message, object arg1, object arg2)
		{
			if (!condition)
			{
				throw new ArgumentException(string.Format(message, arg1, arg2), parameterName);
			}
		}

		/// <summary>
		/// Throws an ArgumentException if a condition does not evaluate to true.
		/// </summary>
		// Token: 0x06000029 RID: 41 RVA: 0x000026E4 File Offset: 0x000008E4
		[DebuggerStepThrough]
		public static void Argument(bool condition, string parameterName, string message, params object[] args)
		{
			if (!condition)
			{
				throw new ArgumentException(string.Format(message, args), parameterName);
			}
		}
	}
}
