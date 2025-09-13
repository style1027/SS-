using System;
using System.Runtime.CompilerServices;
using System.Threading;

namespace MessagePack.Internal
{
	/// <summary>
	/// A dictionary where <see cref="T:System.Type" /> is the key, and a configurable <typeparamref name="TValue" /> type
	/// that is thread-safe to read and write, allowing concurrent reads and exclusive writes.
	/// </summary>
	/// <typeparam name="TValue">The type of value stored in the dictionary.</typeparam>
	// Token: 0x0200005C RID: 92
	internal class ThreadsafeTypeKeyHashTable<TValue>
	{
		// Token: 0x060002F2 RID: 754 RVA: 0x00011750 File Offset: 0x0000F950
		public ThreadsafeTypeKeyHashTable(int capacity = 4, float loadFactor = 0.75f)
		{
			int num = ThreadsafeTypeKeyHashTable<TValue>.CalculateCapacity(capacity, loadFactor);
			this.buckets = new ThreadsafeTypeKeyHashTable<TValue>.Entry[num];
			this.loadFactor = loadFactor;
		}

		// Token: 0x060002F3 RID: 755 RVA: 0x0001178C File Offset: 0x0000F98C
		public bool TryAdd(Type key, TValue value)
		{
			return this.TryAdd(key, (Type _) => value);
		}

		// Token: 0x060002F4 RID: 756 RVA: 0x000117BC File Offset: 0x0000F9BC
		public bool TryAdd(Type key, Func<Type, TValue> valueFactory)
		{
			TValue tvalue;
			return this.TryAddInternal(key, valueFactory, out tvalue);
		}

		// Token: 0x060002F5 RID: 757 RVA: 0x000117D4 File Offset: 0x0000F9D4
		private bool TryAddInternal(Type key, Func<Type, TValue> valueFactory, out TValue resultingValue)
		{
			object obj = this.writerLock;
			checked
			{
				bool result;
				lock (obj)
				{
					int num = ThreadsafeTypeKeyHashTable<TValue>.CalculateCapacity(this.size + 1, this.loadFactor);
					if (this.buckets.Length < num)
					{
						ThreadsafeTypeKeyHashTable<TValue>.Entry[] value = new ThreadsafeTypeKeyHashTable<TValue>.Entry[num];
						for (int i = 0; i < this.buckets.Length; i++)
						{
							for (ThreadsafeTypeKeyHashTable<TValue>.Entry entry = this.buckets[i]; entry != null; entry = entry.Next)
							{
								ThreadsafeTypeKeyHashTable<TValue>.Entry newEntryOrNull = new ThreadsafeTypeKeyHashTable<TValue>.Entry
								{
									Key = entry.Key,
									Value = entry.Value,
									Hash = entry.Hash
								};
								this.AddToBuckets(value, key, newEntryOrNull, null, out resultingValue);
							}
						}
						bool flag2 = this.AddToBuckets(value, key, null, valueFactory, out resultingValue);
						ThreadsafeTypeKeyHashTable<TValue>.VolatileWrite(ref this.buckets, value);
						if (flag2)
						{
							this.size++;
						}
						result = flag2;
					}
					else
					{
						bool flag3 = this.AddToBuckets(this.buckets, key, null, valueFactory, out resultingValue);
						if (flag3)
						{
							this.size++;
						}
						result = flag3;
					}
				}
				return result;
			}
		}

		// Token: 0x060002F6 RID: 758 RVA: 0x000118F4 File Offset: 0x0000FAF4
		private bool AddToBuckets(ThreadsafeTypeKeyHashTable<TValue>.Entry[] buckets, Type newKey, ThreadsafeTypeKeyHashTable<TValue>.Entry newEntryOrNull, Func<Type, TValue> valueFactory, out TValue resultingValue)
		{
			int num = (newEntryOrNull != null) ? newEntryOrNull.Hash : newKey.GetHashCode();
			checked
			{
				if (buckets[num & buckets.Length - 1] != null)
				{
					ThreadsafeTypeKeyHashTable<TValue>.Entry entry = buckets[num & buckets.Length - 1];
					while (!(entry.Key == newKey))
					{
						if (entry.Next == null)
						{
							if (newEntryOrNull != null)
							{
								resultingValue = newEntryOrNull.Value;
								ThreadsafeTypeKeyHashTable<TValue>.VolatileWrite(ref entry.Next, newEntryOrNull);
								return true;
							}
							resultingValue = valueFactory(newKey);
							ThreadsafeTypeKeyHashTable<TValue>.VolatileWrite(ref entry.Next, new ThreadsafeTypeKeyHashTable<TValue>.Entry
							{
								Key = newKey,
								Value = resultingValue,
								Hash = num
							});
							return true;
						}
						else
						{
							entry = entry.Next;
						}
					}
					resultingValue = entry.Value;
					return false;
				}
				if (newEntryOrNull != null)
				{
					resultingValue = newEntryOrNull.Value;
					ThreadsafeTypeKeyHashTable<TValue>.VolatileWrite(ref buckets[num & buckets.Length - 1], newEntryOrNull);
				}
				else
				{
					resultingValue = valueFactory(newKey);
					ThreadsafeTypeKeyHashTable<TValue>.VolatileWrite(ref buckets[num & buckets.Length - 1], new ThreadsafeTypeKeyHashTable<TValue>.Entry
					{
						Key = newKey,
						Value = resultingValue,
						Hash = num
					});
				}
				return true;
			}
		}

		// Token: 0x060002F7 RID: 759 RVA: 0x00011A24 File Offset: 0x0000FC24
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public bool TryGetValue(Type key, out TValue value)
		{
			ThreadsafeTypeKeyHashTable<TValue>.Entry[] array = this.buckets;
			int hashCode = key.GetHashCode();
			for (ThreadsafeTypeKeyHashTable<TValue>.Entry entry = array[hashCode & checked(array.Length - 1)]; entry != null; entry = entry.Next)
			{
				if (entry.Key == key)
				{
					value = entry.Value;
					return true;
				}
			}
			value = default(TValue);
			return false;
		}

		// Token: 0x060002F8 RID: 760 RVA: 0x00011A7C File Offset: 0x0000FC7C
		public TValue GetOrAdd(Type key, Func<Type, TValue> valueFactory)
		{
			TValue result;
			if (this.TryGetValue(key, out result))
			{
				return result;
			}
			this.TryAddInternal(key, valueFactory, out result);
			return result;
		}

		// Token: 0x060002F9 RID: 761 RVA: 0x00011AA4 File Offset: 0x0000FCA4
		private static int CalculateCapacity(int collectionSize, float loadFactor)
		{
			int num = checked((int)((float)collectionSize / loadFactor));
			int i;
			for (i = 1; i < num; i <<= 1)
			{
			}
			if (i < 8)
			{
				return 8;
			}
			return i;
		}

		// Token: 0x060002FA RID: 762 RVA: 0x00011ACA File Offset: 0x0000FCCA
		private static void VolatileWrite(ref ThreadsafeTypeKeyHashTable<TValue>.Entry location, ThreadsafeTypeKeyHashTable<TValue>.Entry value)
		{
			Volatile.Write<ThreadsafeTypeKeyHashTable<TValue>.Entry>(ref location, value);
		}

		// Token: 0x060002FB RID: 763 RVA: 0x00011AD3 File Offset: 0x0000FCD3
		private static void VolatileWrite(ref ThreadsafeTypeKeyHashTable<TValue>.Entry[] location, ThreadsafeTypeKeyHashTable<TValue>.Entry[] value)
		{
			Volatile.Write<ThreadsafeTypeKeyHashTable<TValue>.Entry[]>(ref location, value);
		}

		// Token: 0x04000172 RID: 370
		private ThreadsafeTypeKeyHashTable<TValue>.Entry[] buckets;

		// Token: 0x04000173 RID: 371
		private int size;

		// Token: 0x04000174 RID: 372
		private readonly object writerLock = new object();

		// Token: 0x04000175 RID: 373
		private readonly float loadFactor;

		// Token: 0x0200016E RID: 366
		private class Entry
		{
			// Token: 0x060006F4 RID: 1780 RVA: 0x000211C0 File Offset: 0x0001F3C0
			public override string ToString()
			{
				Type key = this.Key;
				return ((key != null) ? key.ToString() : null) + "(" + this.Count().ToString() + ")";
			}

			// Token: 0x060006F5 RID: 1781 RVA: 0x000211FC File Offset: 0x0001F3FC
			private int Count()
			{
				int num = 1;
				ThreadsafeTypeKeyHashTable<TValue>.Entry entry = this;
				checked
				{
					while (entry.Next != null)
					{
						num++;
						entry = entry.Next;
					}
					return num;
				}
			}

			// Token: 0x040002D4 RID: 724
			internal Type Key;

			// Token: 0x040002D5 RID: 725
			internal TValue Value;

			// Token: 0x040002D6 RID: 726
			internal int Hash;

			// Token: 0x040002D7 RID: 727
			internal ThreadsafeTypeKeyHashTable<TValue>.Entry Next;
		}
	}
}
