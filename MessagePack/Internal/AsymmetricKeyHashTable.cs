using System;
using System.Threading;

namespace MessagePack.Internal
{
	// Token: 0x0200004E RID: 78
	internal sealed class AsymmetricKeyHashTable<TKey1, TKey2, TValue>
	{
		// Token: 0x0600026E RID: 622 RVA: 0x0000EB7D File Offset: 0x0000CD7D
		public AsymmetricKeyHashTable(IAsymmetricEqualityComparer<TKey1, TKey2> comparer) : this(4, 0.72f, comparer)
		{
		}

		// Token: 0x0600026F RID: 623 RVA: 0x0000EB8C File Offset: 0x0000CD8C
		public AsymmetricKeyHashTable(int capacity, float loadFactor, IAsymmetricEqualityComparer<TKey1, TKey2> comparer)
		{
			int num = AsymmetricKeyHashTable<TKey1, TKey2, TValue>.CalculateCapacity(capacity, loadFactor);
			this.buckets = new AsymmetricKeyHashTable<TKey1, TKey2, TValue>.Entry[num];
			this.loadFactor = loadFactor;
			this.comparer = comparer;
		}

		// Token: 0x06000270 RID: 624 RVA: 0x0000EBCC File Offset: 0x0000CDCC
		public TValue AddOrGet(TKey1 key1, Func<TKey1, TValue> valueFactory)
		{
			TValue result;
			this.TryAddInternal(key1, valueFactory, out result);
			return result;
		}

		// Token: 0x06000271 RID: 625 RVA: 0x0000EBE8 File Offset: 0x0000CDE8
		public bool TryAdd(TKey1 key, TValue value)
		{
			return this.TryAdd(key, (TKey1 _) => value);
		}

		// Token: 0x06000272 RID: 626 RVA: 0x0000EC18 File Offset: 0x0000CE18
		public bool TryAdd(TKey1 key, Func<TKey1, TValue> valueFactory)
		{
			TValue tvalue;
			return this.TryAddInternal(key, valueFactory, out tvalue);
		}

		// Token: 0x06000273 RID: 627 RVA: 0x0000EC30 File Offset: 0x0000CE30
		private bool TryAddInternal(TKey1 key, Func<TKey1, TValue> valueFactory, out TValue resultingValue)
		{
			object obj = this.writerLock;
			checked
			{
				bool result;
				lock (obj)
				{
					int num = AsymmetricKeyHashTable<TKey1, TKey2, TValue>.CalculateCapacity(this.size + 1, this.loadFactor);
					if (this.buckets.Length < num)
					{
						AsymmetricKeyHashTable<TKey1, TKey2, TValue>.Entry[] value = new AsymmetricKeyHashTable<TKey1, TKey2, TValue>.Entry[num];
						for (int i = 0; i < this.buckets.Length; i++)
						{
							for (AsymmetricKeyHashTable<TKey1, TKey2, TValue>.Entry entry = this.buckets[i]; entry != null; entry = entry.Next)
							{
								AsymmetricKeyHashTable<TKey1, TKey2, TValue>.Entry newEntryOrNull = new AsymmetricKeyHashTable<TKey1, TKey2, TValue>.Entry
								{
									Key = entry.Key,
									Value = entry.Value,
									Hash = entry.Hash
								};
								this.AddToBuckets(value, key, newEntryOrNull, null, out resultingValue);
							}
						}
						bool flag2 = this.AddToBuckets(value, key, null, valueFactory, out resultingValue);
						AsymmetricKeyHashTable<TKey1, TKey2, TValue>.VolatileWrite(ref this.buckets, value);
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

		// Token: 0x06000274 RID: 628 RVA: 0x0000ED50 File Offset: 0x0000CF50
		private bool AddToBuckets(AsymmetricKeyHashTable<TKey1, TKey2, TValue>.Entry[] buckets, TKey1 newKey, AsymmetricKeyHashTable<TKey1, TKey2, TValue>.Entry newEntryOrNull, Func<TKey1, TValue> valueFactory, out TValue resultingValue)
		{
			int num = (newEntryOrNull != null) ? newEntryOrNull.Hash : this.comparer.GetHashCode(newKey);
			checked
			{
				if (buckets[num & buckets.Length - 1] != null)
				{
					AsymmetricKeyHashTable<TKey1, TKey2, TValue>.Entry entry = buckets[num & buckets.Length - 1];
					while (!this.comparer.Equals(entry.Key, newKey))
					{
						if (entry.Next == null)
						{
							if (newEntryOrNull != null)
							{
								resultingValue = newEntryOrNull.Value;
								AsymmetricKeyHashTable<TKey1, TKey2, TValue>.VolatileWrite(ref entry.Next, newEntryOrNull);
								return true;
							}
							resultingValue = valueFactory(newKey);
							AsymmetricKeyHashTable<TKey1, TKey2, TValue>.VolatileWrite(ref entry.Next, new AsymmetricKeyHashTable<TKey1, TKey2, TValue>.Entry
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
					AsymmetricKeyHashTable<TKey1, TKey2, TValue>.VolatileWrite(ref buckets[num & buckets.Length - 1], newEntryOrNull);
				}
				else
				{
					resultingValue = valueFactory(newKey);
					AsymmetricKeyHashTable<TKey1, TKey2, TValue>.VolatileWrite(ref buckets[num & buckets.Length - 1], new AsymmetricKeyHashTable<TKey1, TKey2, TValue>.Entry
					{
						Key = newKey,
						Value = resultingValue,
						Hash = num
					});
				}
				return true;
			}
		}

		// Token: 0x06000275 RID: 629 RVA: 0x0000EE8C File Offset: 0x0000D08C
		public bool TryGetValue(TKey2 key, out TValue value)
		{
			AsymmetricKeyHashTable<TKey1, TKey2, TValue>.Entry[] array = this.buckets;
			int hashCode = this.comparer.GetHashCode(key);
			AsymmetricKeyHashTable<TKey1, TKey2, TValue>.Entry entry = array[hashCode & checked(array.Length - 1)];
			if (entry != null)
			{
				if (this.comparer.Equals(entry.Key, key))
				{
					value = entry.Value;
					return true;
				}
				for (AsymmetricKeyHashTable<TKey1, TKey2, TValue>.Entry next = entry.Next; next != null; next = next.Next)
				{
					if (this.comparer.Equals(next.Key, key))
					{
						value = next.Value;
						return true;
					}
				}
			}
			value = default(TValue);
			return false;
		}

		// Token: 0x06000276 RID: 630 RVA: 0x0000EF1C File Offset: 0x0000D11C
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

		// Token: 0x06000277 RID: 631 RVA: 0x0000EF42 File Offset: 0x0000D142
		private static void VolatileWrite(ref AsymmetricKeyHashTable<TKey1, TKey2, TValue>.Entry location, AsymmetricKeyHashTable<TKey1, TKey2, TValue>.Entry value)
		{
			Volatile.Write<AsymmetricKeyHashTable<TKey1, TKey2, TValue>.Entry>(ref location, value);
		}

		// Token: 0x06000278 RID: 632 RVA: 0x0000EF4B File Offset: 0x0000D14B
		private static void VolatileWrite(ref AsymmetricKeyHashTable<TKey1, TKey2, TValue>.Entry[] location, AsymmetricKeyHashTable<TKey1, TKey2, TValue>.Entry[] value)
		{
			Volatile.Write<AsymmetricKeyHashTable<TKey1, TKey2, TValue>.Entry[]>(ref location, value);
		}

		// Token: 0x04000149 RID: 329
		private AsymmetricKeyHashTable<TKey1, TKey2, TValue>.Entry[] buckets;

		// Token: 0x0400014A RID: 330
		private int size;

		// Token: 0x0400014B RID: 331
		private readonly object writerLock = new object();

		// Token: 0x0400014C RID: 332
		private readonly float loadFactor;

		// Token: 0x0400014D RID: 333
		private readonly IAsymmetricEqualityComparer<TKey1, TKey2> comparer;

		// Token: 0x02000166 RID: 358
		private class Entry
		{
			// Token: 0x060006CE RID: 1742 RVA: 0x00020734 File Offset: 0x0001E934
			public override string ToString()
			{
				return "Count:" + this.Count.ToString();
			}

			// Token: 0x17000056 RID: 86
			// (get) Token: 0x060006CF RID: 1743 RVA: 0x0002075C File Offset: 0x0001E95C
			internal int Count
			{
				get
				{
					int num = 1;
					AsymmetricKeyHashTable<TKey1, TKey2, TValue>.Entry entry = this;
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
			}

			// Token: 0x040002B4 RID: 692
			internal TKey1 Key;

			// Token: 0x040002B5 RID: 693
			internal TValue Value;

			// Token: 0x040002B6 RID: 694
			internal int Hash;

			// Token: 0x040002B7 RID: 695
			internal AsymmetricKeyHashTable<TKey1, TKey2, TValue>.Entry Next;
		}
	}
}
