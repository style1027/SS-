using System;
using System.Buffers;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

namespace MessagePack.Internal
{
	// Token: 0x02000051 RID: 81
	public class ByteArrayStringHashTable : IEnumerable<KeyValuePair<string, int>>, IEnumerable
	{
		// Token: 0x06000285 RID: 645 RVA: 0x0000F31D File Offset: 0x0000D51D
		public ByteArrayStringHashTable(int capacity) : this(capacity, 0.42f)
		{
		}

		// Token: 0x06000286 RID: 646 RVA: 0x0000F32C File Offset: 0x0000D52C
		public ByteArrayStringHashTable(int capacity, float loadFactor)
		{
			int num = ByteArrayStringHashTable.CalculateCapacity(capacity, loadFactor);
			this.buckets = new ByteArrayStringHashTable.Entry[num][];
			this.indexFor = checked((ulong)this.buckets.Length - 1UL);
		}

		// Token: 0x06000287 RID: 647 RVA: 0x0000F365 File Offset: 0x0000D565
		public void Add(string key, int value)
		{
			if (!this.TryAddInternal(Encoding.UTF8.GetBytes(key), value))
			{
				throw new ArgumentException("Key was already exists. Key:" + key);
			}
		}

		// Token: 0x06000288 RID: 648 RVA: 0x0000F38C File Offset: 0x0000D58C
		public void Add(byte[] key, int value)
		{
			if (!this.TryAddInternal(key, value))
			{
				throw new ArgumentException("Key was already exists. Key:" + ((key != null) ? key.ToString() : null));
			}
		}

		// Token: 0x06000289 RID: 649 RVA: 0x0000F3B8 File Offset: 0x0000D5B8
		private bool TryAddInternal(byte[] key, int value)
		{
			ulong num = ByteArrayStringHashTable.ByteArrayGetHashCode(key);
			ByteArrayStringHashTable.Entry entry = new ByteArrayStringHashTable.Entry
			{
				Key = key,
				Value = value
			};
			checked
			{
				ByteArrayStringHashTable.Entry[] array = this.buckets[(int)((IntPtr)(num & this.indexFor))];
				if (array == null)
				{
					this.buckets[(int)((IntPtr)(num & this.indexFor))] = new ByteArrayStringHashTable.Entry[]
					{
						entry
					};
				}
				else
				{
					for (int i = 0; i < array.Length; i++)
					{
						byte[] key2 = array[i].Key;
						if (key.AsSpan<byte>().SequenceEqual(key2))
						{
							return false;
						}
					}
					ByteArrayStringHashTable.Entry[] array2 = new ByteArrayStringHashTable.Entry[array.Length + 1];
					Array.Copy(array, array2, array.Length);
					array = array2;
					array[array.Length - 1] = entry;
					this.buckets[(int)((IntPtr)(num & this.indexFor))] = array;
				}
				return true;
			}
		}

		// Token: 0x0600028A RID: 650 RVA: 0x0000F48E File Offset: 0x0000D68E
		public bool TryGetValue(in ReadOnlySequence<byte> key, out int value)
		{
			return this.TryGetValue(CodeGenHelpers.GetSpanFromSequence(key), out value);
		}

		// Token: 0x0600028B RID: 651 RVA: 0x0000F4A0 File Offset: 0x0000D6A0
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public bool TryGetValue(ReadOnlySpan<byte> key, out int value)
		{
			ByteArrayStringHashTable.Entry[][] array = this.buckets;
			ulong num = ByteArrayStringHashTable.ByteArrayGetHashCode(key);
			ByteArrayStringHashTable.Entry[] array2 = array[(int)(checked((IntPtr)(num & this.indexFor)))];
			if (array2 == null)
			{
				value = 0;
				return false;
			}
			ref ByteArrayStringHashTable.Entry ptr = ref array2[0];
			if (key.SequenceEqual(ptr.Key))
			{
				value = ptr.Value;
				return true;
			}
			return this.TryGetValueSlow(key, array2, out value);
		}

		// Token: 0x0600028C RID: 652 RVA: 0x0000F4FC File Offset: 0x0000D6FC
		private bool TryGetValueSlow(ReadOnlySpan<byte> key, ByteArrayStringHashTable.Entry[] entry, out int value)
		{
			checked
			{
				for (int i = 1; i < entry.Length; i++)
				{
					ref ByteArrayStringHashTable.Entry ptr = ref entry[i];
					if (key.SequenceEqual(ptr.Key))
					{
						value = ptr.Value;
						return true;
					}
				}
				value = 0;
				return false;
			}
		}

		// Token: 0x0600028D RID: 653 RVA: 0x0000F540 File Offset: 0x0000D740
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private static ulong ByteArrayGetHashCode(ReadOnlySpan<byte> x)
		{
			if (ByteArrayStringHashTable.Is32Bit)
			{
				return (ulong)FarmHash.Hash32(x);
			}
			return FarmHash.Hash64(x);
		}

		// Token: 0x0600028E RID: 654 RVA: 0x0000F558 File Offset: 0x0000D758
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

		// Token: 0x0600028F RID: 655 RVA: 0x0000F57E File Offset: 0x0000D77E
		public IEnumerator<KeyValuePair<string, int>> GetEnumerator()
		{
			ByteArrayStringHashTable.Entry[][] array = this.buckets;
			foreach (ByteArrayStringHashTable.Entry[] array3 in array)
			{
				if (array3 != null)
				{
					foreach (ByteArrayStringHashTable.Entry entry in array3)
					{
						yield return new KeyValuePair<string, int>(Encoding.UTF8.GetString(entry.Key), entry.Value);
					}
					ByteArrayStringHashTable.Entry[] array4 = null;
				}
			}
			ByteArrayStringHashTable.Entry[][] array2 = null;
			yield break;
		}

		// Token: 0x06000290 RID: 656 RVA: 0x0000F58D File Offset: 0x0000D78D
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.GetEnumerator();
		}

		// Token: 0x04000150 RID: 336
		private readonly ByteArrayStringHashTable.Entry[][] buckets;

		// Token: 0x04000151 RID: 337
		private readonly ulong indexFor;

		// Token: 0x04000152 RID: 338
		private static readonly bool Is32Bit = IntPtr.Size == 4;

		// Token: 0x0200016A RID: 362
		private struct Entry
		{
			// Token: 0x060006E7 RID: 1767 RVA: 0x00021000 File Offset: 0x0001F200
			public override string ToString()
			{
				return string.Concat(new string[]
				{
					"(",
					Encoding.UTF8.GetString(this.Key),
					", ",
					this.Value.ToString(),
					")"
				});
			}

			// Token: 0x040002C7 RID: 711
			public byte[] Key;

			// Token: 0x040002C8 RID: 712
			public int Value;
		}
	}
}
