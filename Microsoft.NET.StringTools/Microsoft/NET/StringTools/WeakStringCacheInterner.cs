using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;

namespace Microsoft.NET.StringTools
{
	/// <summary>
	/// Implements interning based on a WeakStringCache.
	/// </summary>
	// Token: 0x02000009 RID: 9
	[NullableContext(1)]
	[Nullable(0)]
	internal class WeakStringCacheInterner : IDisposable
	{
		/// <summary>
		/// Try to intern the string.
		/// The return value indicates the how the string was interned.
		/// </summary>
		// Token: 0x06000030 RID: 48 RVA: 0x00002C04 File Offset: 0x00000E04
		private WeakStringCacheInterner.InternResult Intern(ref InternableString candidate, out string interned)
		{
			bool cacheHit;
			interned = this._weakStringCache.GetOrCreateEntry(ref candidate, out cacheHit);
			if (!cacheHit)
			{
				return WeakStringCacheInterner.InternResult.AddedToWeakStringCache;
			}
			return WeakStringCacheInterner.InternResult.FoundInWeakStringCache;
		}

		/// <summary>
		/// WeakIntern the given InternableString.
		/// </summary>
		// Token: 0x06000031 RID: 49 RVA: 0x00002C28 File Offset: 0x00000E28
		public string InternableToString(ref InternableString candidate)
		{
			if (candidate.Length == 0)
			{
				return string.Empty;
			}
			string internedString;
			WeakStringCacheInterner.InternResult resultForStatistics = this.Intern(ref candidate, out internedString);
			if (this._internCallCountsByString != null)
			{
				Dictionary<string, int> internCallCountsByString = this._internCallCountsByString;
				lock (internCallCountsByString)
				{
					if (resultForStatistics != WeakStringCacheInterner.InternResult.FoundInWeakStringCache)
					{
						if (resultForStatistics == WeakStringCacheInterner.InternResult.AddedToWeakStringCache)
						{
							this._regularInternMisses++;
						}
					}
					else
					{
						this._regularInternHits++;
					}
					int priorCount;
					this._internCallCountsByString.TryGetValue(internedString, out priorCount);
					this._internCallCountsByString[internedString] = priorCount + 1;
					if (!candidate.ReferenceEquals(internedString))
					{
						this._internEliminatedStrings++;
						this._internEliminatedChars += candidate.Length;
					}
				}
			}
			return internedString;
		}

		/// <summary>
		///
		/// </summary>
		// Token: 0x06000032 RID: 50 RVA: 0x00002CF8 File Offset: 0x00000EF8
		public void EnableStatistics()
		{
			this._internCallCountsByString = new Dictionary<string, int>();
		}

		/// <summary>
		/// Returns a string with human-readable statistics.
		/// </summary>
		// Token: 0x06000033 RID: 51 RVA: 0x00002D08 File Offset: 0x00000F08
		public string FormatStatistics()
		{
			StringBuilder result = new StringBuilder(1024);
			string title = "Opportunistic Intern";
			if (this._internCallCountsByString != null)
			{
				result.AppendLine(string.Format("\n{0}{1}{0}", new string('=', 41 - title.Length / 2), title));
				result.AppendLine(string.Format("||{0,50}|{1,20:N0}|{2,8}|", "WeakStringCache Hits", this._regularInternHits, "hits"));
				result.AppendLine(string.Format("||{0,50}|{1,20:N0}|{2,8}|", "WeakStringCache Misses", this._regularInternMisses, "misses"));
				result.AppendLine(string.Format("||{0,50}|{1,20:N0}|{2,8}|", "Eliminated Strings*", this._internEliminatedStrings, "strings"));
				result.AppendLine(string.Format("||{0,50}|{1,20:N0}|{2,8}|", "Eliminated Chars", this._internEliminatedChars, "chars"));
				result.AppendLine(string.Format("||{0,50}|{1,20:N0}|{2,8}|", "Estimated Eliminated Bytes", this._internEliminatedChars * 2, "bytes"));
				result.AppendLine("Elimination assumes that strings provided were unique objects.");
				result.AppendLine("|---------------------------------------------------------------------------------|");
				IEnumerable<string> topInternedStrings = from kv in (from kv in this._internCallCountsByString
				orderby kv.Value * kv.Key.Length descending
				where kv.Value > 1
				select kv).Take(15)
				select string.Format(CultureInfo.InvariantCulture, "({1} instances x each {2} chars)\n{0}", kv.Key, kv.Value, kv.Key.Length);
				result.AppendLine(string.Format("##########Top Top Interned Strings:  \n{0} ", string.Join("\n==============\n", topInternedStrings.ToArray<string>())));
				result.AppendLine();
				WeakStringCache.DebugInfo debugInfo = this._weakStringCache.GetDebugInfo();
				result.AppendLine("WeakStringCache statistics:");
				result.AppendLine(string.Format("String count live/collected/total = {0}/{1}/{2}", debugInfo.LiveStringCount, debugInfo.CollectedStringCount, debugInfo.LiveStringCount + debugInfo.CollectedStringCount));
			}
			else
			{
				result.Append(title);
				result.AppendLine(" - EnableStatisticsGathering() has not been called");
			}
			return result.ToString();
		}

		/// <summary>
		/// Releases all strings from the underlying intern table.
		/// </summary>
		// Token: 0x06000034 RID: 52 RVA: 0x00002F3C File Offset: 0x0000113C
		public void Dispose()
		{
			this._weakStringCache.Dispose();
		}

		// Token: 0x0400000C RID: 12
		internal static WeakStringCacheInterner Instance = new WeakStringCacheInterner();

		/// <summary>
		/// The cache to keep strings in.
		/// </summary>
		// Token: 0x0400000D RID: 13
		private readonly WeakStringCache _weakStringCache = new WeakStringCache();

		/// <summary>
		/// Number of times the regular interning path found the string in the cache.
		/// </summary>
		// Token: 0x0400000E RID: 14
		private int _regularInternHits;

		/// <summary>
		/// Number of times the regular interning path added the string to the cache.
		/// </summary>
		// Token: 0x0400000F RID: 15
		private int _regularInternMisses;

		/// <summary>
		/// Total number of strings eliminated by interning.
		/// </summary>
		// Token: 0x04000010 RID: 16
		private int _internEliminatedStrings;

		/// <summary>
		/// Total number of chars eliminated across all strings.
		/// </summary>
		// Token: 0x04000011 RID: 17
		private int _internEliminatedChars;

		/// <summary>
		/// Maps strings that went though the interning path to the number of times they have been
		/// seen. The higher the number the better the payoff of interning. Null if statistics
		/// gathering has not been enabled.
		/// </summary>
		// Token: 0x04000012 RID: 18
		[Nullable(new byte[]
		{
			2,
			1
		})]
		private Dictionary<string, int> _internCallCountsByString;

		/// <summary>
		/// Enumerates the possible interning results.
		/// </summary>
		// Token: 0x0200000E RID: 14
		[NullableContext(0)]
		private enum InternResult
		{
			// Token: 0x0400001D RID: 29
			FoundInWeakStringCache,
			// Token: 0x0400001E RID: 30
			AddedToWeakStringCache
		}
	}
}
