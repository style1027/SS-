using System;
using System.Runtime.CompilerServices;

namespace Microsoft.NET.StringTools
{
	// Token: 0x02000007 RID: 7
	[NullableContext(1)]
	[Nullable(0)]
	public static class Strings
	{
		/// <summary>
		/// Interns the given string, keeping only a weak reference to the returned value.
		/// </summary>
		/// <param name="str">The string to intern.</param>
		/// <returns>A string equal to <paramref name="str" />, could be the same object as <paramref name="str" />.</returns>
		/// <remarks>
		/// The intern pool does not retain strong references to the strings it's holding so strings are automatically evicted
		/// after they become unrooted. This is in contrast to <c>System.String.Intern</c> which holds strings forever.
		/// </remarks>
		// Token: 0x06000022 RID: 34 RVA: 0x0000287C File Offset: 0x00000A7C
		public static string WeakIntern(string str)
		{
			InternableString internableString = new InternableString(str);
			return WeakStringCacheInterner.Instance.InternableToString(ref internableString);
		}

		/// <summary>
		/// Interns the given readonly span of characters, keeping only a weak reference to the returned value.
		/// </summary>
		/// <param name="str">The character span to intern.</param>
		/// <returns>A string equal to <paramref name="str" />, could be the result of calling ToString() on <paramref name="str" />.</returns>
		/// <remarks>
		/// The intern pool does not retain strong references to the strings it's holding so strings are automatically evicted
		/// after they become unrooted. This is in contrast to <c>System.String.Intern</c> which holds strings forever.
		/// </remarks>
		// Token: 0x06000023 RID: 35 RVA: 0x000028A0 File Offset: 0x00000AA0
		[NullableContext(0)]
		[return: Nullable(1)]
		public static string WeakIntern(ReadOnlySpan<char> str)
		{
			InternableString internableString = new InternableString(str);
			return WeakStringCacheInterner.Instance.InternableToString(ref internableString);
		}

		/// <summary>
		/// Returns a new or recycled <see cref="T:Microsoft.NET.StringTools.SpanBasedStringBuilder" />.
		/// </summary>
		/// <returns>The SpanBasedStringBuilder.</returns>
		/// <remarks>
		/// Call <see cref="M:System.IDisposable.Dispose" /> on the returned instance to recycle it.
		/// </remarks>
		// Token: 0x06000024 RID: 36 RVA: 0x000028C4 File Offset: 0x00000AC4
		public static SpanBasedStringBuilder GetSpanBasedStringBuilder()
		{
			SpanBasedStringBuilder stringBuilder = Strings._spanBasedStringBuilder;
			if (stringBuilder == null)
			{
				return new SpanBasedStringBuilder(4);
			}
			Strings._spanBasedStringBuilder = null;
			return stringBuilder;
		}

		/// <summary>
		/// Enables diagnostics in the interner. Call <see cref="M:Microsoft.NET.StringTools.Strings.CreateDiagnosticReport" /> to retrieve the diagnostic data.
		/// </summary>
		// Token: 0x06000025 RID: 37 RVA: 0x000028E8 File Offset: 0x00000AE8
		public static void EnableDiagnostics()
		{
			WeakStringCacheInterner.Instance.EnableStatistics();
		}

		/// <summary>
		/// Retrieves the diagnostic data describing the current state of the interner. Make sure to call <see cref="M:Microsoft.NET.StringTools.Strings.EnableDiagnostics" /> beforehand.
		/// </summary>
		// Token: 0x06000026 RID: 38 RVA: 0x000028F4 File Offset: 0x00000AF4
		public static string CreateDiagnosticReport()
		{
			return WeakStringCacheInterner.Instance.FormatStatistics();
		}

		/// <summary>
		/// Returns a <see cref="T:Microsoft.NET.StringTools.SpanBasedStringBuilder" /> instance back to the pool if possible.
		/// </summary>
		/// <param name="stringBuilder">The instance to return.</param>
		// Token: 0x06000027 RID: 39 RVA: 0x00002900 File Offset: 0x00000B00
		internal static void ReturnSpanBasedStringBuilder(SpanBasedStringBuilder stringBuilder)
		{
			stringBuilder.Clear();
			Strings._spanBasedStringBuilder = stringBuilder;
		}

		/// <summary>
		/// Per-thread instance of the SpanBasedStringBuilder, created lazily.
		/// </summary>
		/// <remarks>
		/// This field serves as a per-thread one-item object pool, which is adequate for most use
		/// cases as the builder is not expected to be held for extended periods of time.
		/// </remarks>
		// Token: 0x04000008 RID: 8
		[Nullable(2)]
		[ThreadStatic]
		private static SpanBasedStringBuilder _spanBasedStringBuilder;
	}
}
