using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;

namespace Microsoft.NET.StringTools
{
	/// <summary>
	/// Implements the WeakStringCache functionality on modern .NET versions where ConcurrentDictionary is available.
	/// </summary>
	/// <summary>
	/// A cache of weak GC handles pointing to strings. Weak GC handles are functionally equivalent to WeakReference's but have less overhead
	/// (they're a struct as opposed to WR which is a finalizable class) at the expense of requiring manual lifetime management. As long as
	/// a string has an ordinary strong GC root elsewhere in the process and another string with the same hashcode hasn't reused the entry,
	/// the cache has a reference to it and can match it to an internable. When the string is collected, it is also automatically "removed"
	/// from the cache by becoming unrecoverable from the GC handle. GC handles that do not reference a live string anymore are freed lazily.
	/// </summary>
	// Token: 0x02000008 RID: 8
	internal sealed class WeakStringCache : IDisposable
	{
		// Token: 0x06000028 RID: 40 RVA: 0x0000290E File Offset: 0x00000B0E
		public WeakStringCache()
		{
			this._stringsByHashCode = new ConcurrentDictionary<int, WeakStringCache.StringWeakHandle>(Environment.ProcessorCount, 503);
		}

		/// <summary>
		/// Main entrypoint of this cache. Tries to look up a string that matches the given internable. If it succeeds, returns
		/// the string and sets cacheHit to true. If the string is not found, calls ExpensiveConvertToString on the internable,
		/// adds the resulting string to the cache, and returns it, setting cacheHit to false.
		/// </summary>
		/// <param name="internable">The internable describing the string we're looking for.</param>
		/// <param name="cacheHit">true if match found in cache, false otherwise.</param>
		/// <returns>A string matching the given internable.</returns>
		// Token: 0x06000029 RID: 41 RVA: 0x00002938 File Offset: 0x00000B38
		[NullableContext(1)]
		public string GetOrCreateEntry(ref InternableString internable, out bool cacheHit)
		{
			int hashCode = internable.GetHashCode();
			WeakStringCache.StringWeakHandle handle;
			string result;
			if (this._stringsByHashCode.TryGetValue(hashCode, out handle))
			{
				WeakStringCache.StringWeakHandle obj = handle;
				lock (obj)
				{
					result = handle.GetString(ref internable);
					if (result != null)
					{
						cacheHit = true;
						return result;
					}
					result = internable.ExpensiveConvertToString();
					handle.SetString(result);
					cacheHit = false;
					return result;
				}
			}
			result = internable.ExpensiveConvertToString();
			handle = new WeakStringCache.StringWeakHandle();
			handle.SetString(result);
			this._stringsByHashCode.TryAdd(hashCode, handle);
			int scavengeThreshold = this._scavengeThreshold;
			if (this._stringsByHashCode.Count >= scavengeThreshold && Interlocked.CompareExchange(ref this._scavengeThreshold, 2147483647, scavengeThreshold) == scavengeThreshold)
			{
				try
				{
					this.Scavenge();
				}
				finally
				{
					this._scavengeThreshold = this._stringsByHashCode.Count * 2;
				}
			}
			cacheHit = false;
			return result;
		}

		/// <summary>
		/// Iterates over the cache and removes unused GC handles, i.e. handles that don't reference live strings.
		/// This is expensive so try to call such that the cost is amortized to O(1) per GetOrCreateEntry() invocation.
		/// </summary>
		// Token: 0x0600002A RID: 42 RVA: 0x00002A34 File Offset: 0x00000C34
		public void Scavenge()
		{
			foreach (KeyValuePair<int, WeakStringCache.StringWeakHandle> entry in this._stringsByHashCode)
			{
				WeakStringCache.StringWeakHandle removedHandle;
				if (!entry.Value.IsUsed && this._stringsByHashCode.TryRemove(entry.Key, out removedHandle))
				{
					WeakStringCache.StringWeakHandle obj = removedHandle;
					lock (obj)
					{
						if (!removedHandle.IsUsed || !this._stringsByHashCode.TryAdd(entry.Key, removedHandle))
						{
							removedHandle.Free();
						}
					}
				}
			}
		}

		/// <summary>
		/// Returns internal debug counters calculated based on the current state of the cache.
		/// </summary>
		// Token: 0x0600002B RID: 43 RVA: 0x00002AE8 File Offset: 0x00000CE8
		public WeakStringCache.DebugInfo GetDebugInfo()
		{
			return this.GetDebugInfoImpl();
		}

		/// <summary>
		/// Frees all GC handles and clears the cache.
		/// </summary>
		// Token: 0x0600002C RID: 44 RVA: 0x00002AF0 File Offset: 0x00000CF0
		private void DisposeImpl()
		{
			foreach (KeyValuePair<int, WeakStringCache.StringWeakHandle> entry in this._stringsByHashCode)
			{
				entry.Value.Free();
			}
			this._stringsByHashCode.Clear();
		}

		// Token: 0x0600002D RID: 45 RVA: 0x00002B50 File Offset: 0x00000D50
		public void Dispose()
		{
			this.DisposeImpl();
			GC.SuppressFinalize(this);
		}

		// Token: 0x0600002E RID: 46 RVA: 0x00002B60 File Offset: 0x00000D60
		~WeakStringCache()
		{
			this.DisposeImpl();
		}

		/// <summary>
		/// Returns internal debug counters calculated based on the current state of the cache.
		/// </summary>
		// Token: 0x0600002F RID: 47 RVA: 0x00002B8C File Offset: 0x00000D8C
		private WeakStringCache.DebugInfo GetDebugInfoImpl()
		{
			WeakStringCache.DebugInfo debugInfo = default(WeakStringCache.DebugInfo);
			foreach (KeyValuePair<int, WeakStringCache.StringWeakHandle> entry in this._stringsByHashCode)
			{
				if (entry.Value.IsUsed)
				{
					debugInfo.LiveStringCount++;
				}
				else
				{
					debugInfo.CollectedStringCount++;
				}
			}
			return debugInfo;
		}

		// Token: 0x04000009 RID: 9
		[Nullable(1)]
		private readonly ConcurrentDictionary<int, WeakStringCache.StringWeakHandle> _stringsByHashCode;

		/// <summary>
		/// Initial capacity of the underlying dictionary.
		/// </summary>
		// Token: 0x0400000A RID: 10
		private const int _initialCapacity = 503;

		/// <summary>
		/// The maximum size we let the collection grow before scavenging unused entries.
		/// </summary>
		// Token: 0x0400000B RID: 11
		private int _scavengeThreshold = 503;

		/// <summary>
		/// Debug stats returned by GetDebugInfo().
		/// </summary>
		// Token: 0x0200000C RID: 12
		public struct DebugInfo
		{
			// Token: 0x04000019 RID: 25
			public int LiveStringCount;

			// Token: 0x0400001A RID: 26
			public int CollectedStringCount;
		}

		/// <summary>
		/// Holds a weak GC handle to a string. Shared by all strings with the same hash code and referencing the last such string we've seen.
		/// </summary>
		// Token: 0x0200000D RID: 13
		private class StringWeakHandle
		{
			/// <summary>
			/// Returns true if the string referenced by the handle is still alive.
			/// </summary>
			// Token: 0x17000007 RID: 7
			// (get) Token: 0x0600003D RID: 61 RVA: 0x00003139 File Offset: 0x00001339
			public bool IsUsed
			{
				get
				{
					return this.WeakHandle.Target != null;
				}
			}

			/// <summary>
			/// Returns the string referenced by this handle if it is equal to the given internable.
			/// </summary>
			/// <param name="internable">The internable describing the string we're looking for.</param>
			/// <returns>The string matching the internable or null if the handle is referencing a collected string or the string is different.</returns>
			// Token: 0x0600003E RID: 62 RVA: 0x0000314C File Offset: 0x0000134C
			[NullableContext(2)]
			public string GetString(ref InternableString internable)
			{
				if (this.WeakHandle.IsAllocated)
				{
					string str = this.WeakHandle.Target as string;
					if (str != null && internable.Equals(str))
					{
						return str;
					}
				}
				return null;
			}

			/// <summary>
			/// Sets the handle to the given string. If the handle is still referencing another live string, that string is effectively forgotten.
			/// </summary>
			/// <param name="str">The string to set.</param>
			// Token: 0x0600003F RID: 63 RVA: 0x00003186 File Offset: 0x00001386
			[NullableContext(1)]
			public void SetString(string str)
			{
				if (!this.WeakHandle.IsAllocated)
				{
					this.WeakHandle = GCHandle.Alloc(str, GCHandleType.Weak);
					return;
				}
				this.WeakHandle.Target = str;
			}

			/// <summary>
			/// Frees the GC handle.
			/// </summary>
			// Token: 0x06000040 RID: 64 RVA: 0x000031AF File Offset: 0x000013AF
			public void Free()
			{
				this.WeakHandle.Free();
			}

			/// <summary>
			/// Weak GC handle to the last string of the given hashcode we've seen.
			/// </summary>
			// Token: 0x0400001B RID: 27
			public GCHandle WeakHandle;
		}
	}
}
