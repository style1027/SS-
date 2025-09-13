using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;

namespace Engine
{
	// Token: 0x0200008B RID: 139
	public class DynamicArray<T> : IEnumerable<T>, IEnumerable, IList<T>, ICollection<T>
	{
		// Token: 0x170000DB RID: 219
		// (get) Token: 0x06000562 RID: 1378 RVA: 0x0001EE68 File Offset: 0x0001D068
		// (set) Token: 0x06000563 RID: 1379 RVA: 0x0001EE84 File Offset: 0x0001D084
		public int Capacity
		{
			get
			{
				return this.m_array.Length;
			}
			set
			{
				bool flag = value < this.m_count;
				if (flag)
				{
					throw new InvalidOperationException("Capacity cannot be made smaller than number of elements.");
				}
				bool flag2 = value == this.Capacity;
				if (!flag2)
				{
					bool flag3 = value > 0;
					if (flag3)
					{
						T[] array = new T[value];
						bool flag4 = this.m_array != null;
						if (flag4)
						{
							System.Array.Copy(this.m_array, 0, array, 0, this.m_count);
						}
						this.m_array = array;
					}
					else
					{
						this.m_array = DynamicArray<T>.m_emptyArray;
					}
				}
			}
		}

		// Token: 0x170000DC RID: 220
		// (get) Token: 0x06000564 RID: 1380 RVA: 0x0001EF08 File Offset: 0x0001D108
		// (set) Token: 0x06000565 RID: 1381 RVA: 0x0001EF20 File Offset: 0x0001D120
		public int Count
		{
			get
			{
				return this.m_count;
			}
			set
			{
				while (this.Capacity < value)
				{
					this.Capacity = MathUtils.Max(this.Capacity * 2, 4);
				}
				this.m_count = value;
			}
		}

		// Token: 0x170000DD RID: 221
		public T this[int index]
		{
			get
			{
				bool flag = index >= this.m_count;
				if (flag)
				{
					throw new IndexOutOfRangeException();
				}
				return this.m_array[index];
			}
			set
			{
				bool flag = index >= this.m_count;
				if (flag)
				{
					throw new IndexOutOfRangeException();
				}
				this.m_array[index] = value;
			}
		}

		// Token: 0x170000DE RID: 222
		// (get) Token: 0x06000568 RID: 1384 RVA: 0x0001EFC6 File Offset: 0x0001D1C6
		public T[] Array
		{
			get
			{
				return this.m_array;
			}
		}

		// Token: 0x170000DF RID: 223
		// (get) Token: 0x06000569 RID: 1385 RVA: 0x0001EFCE File Offset: 0x0001D1CE
		public bool IsReadOnly
		{
			get
			{
				return false;
			}
		}

		// Token: 0x0600056A RID: 1386 RVA: 0x0001EFD1 File Offset: 0x0001D1D1
		public DynamicArray()
		{
		}

		// Token: 0x0600056B RID: 1387 RVA: 0x0001EFE6 File Offset: 0x0001D1E6
		public DynamicArray(int capacity)
		{
			this.Capacity = capacity;
		}

		// Token: 0x0600056C RID: 1388 RVA: 0x0001F004 File Offset: 0x0001D204
		public DynamicArray(IEnumerable<T> items)
		{
			bool flag = items == null;
			if (flag)
			{
				throw new ArgumentNullException("items");
			}
			this.Capacity = items.Count<T>();
			foreach (T item in items)
			{
				this.Add(item);
			}
		}

		// Token: 0x0600056D RID: 1389 RVA: 0x0001F088 File Offset: 0x0001D288
		public int IndexOf(T item)
		{
			EqualityComparer<T> @default = EqualityComparer<T>.Default;
			for (int i = 0; i < this.m_count; i++)
			{
				bool flag = @default.Equals(item, this.m_array[i]);
				if (flag)
				{
					return i;
				}
			}
			return -1;
		}

		// Token: 0x0600056E RID: 1390 RVA: 0x0001F0D8 File Offset: 0x0001D2D8
		public void Add(T item)
		{
			bool flag = this.m_count >= this.Capacity;
			if (flag)
			{
				this.Capacity = MathUtils.Max(this.Capacity * 2, 4);
			}
			this.m_array[this.m_count] = item;
			this.m_count++;
		}

		// Token: 0x0600056F RID: 1391 RVA: 0x0001F134 File Offset: 0x0001D334
		public void AddRange(IEnumerable<T> items)
		{
			bool flag = items == null;
			if (flag)
			{
				throw new ArgumentNullException("items");
			}
			ICollection collection = items as ICollection;
			bool flag2 = collection != null;
			if (flag2)
			{
				this.Capacity = MathUtils.Max(this.Capacity, this.Count + collection.Count);
				foreach (T item in items)
				{
					this.m_array[this.m_count] = item;
					this.m_count++;
				}
			}
			else
			{
				foreach (T item2 in items)
				{
					this.Add(item2);
				}
			}
		}

		// Token: 0x06000570 RID: 1392 RVA: 0x0001F228 File Offset: 0x0001D428
		public void AddRange(DynamicArray<T> items)
		{
			bool flag = items == null;
			if (flag)
			{
				throw new ArgumentNullException("items");
			}
			this.Capacity = MathUtils.Max(this.Capacity, this.Count + items.Count);
			for (int i = 0; i < items.Count; i++)
			{
				this.m_array[this.m_count] = items.Array[i];
				this.m_count++;
			}
		}

		// Token: 0x06000571 RID: 1393 RVA: 0x0001F2AC File Offset: 0x0001D4AC
		public bool Remove(T item)
		{
			int num = this.IndexOf(item);
			bool flag = num >= 0;
			bool result;
			if (flag)
			{
				this.RemoveAt(num);
				result = true;
			}
			else
			{
				result = false;
			}
			return result;
		}

		// Token: 0x06000572 RID: 1394 RVA: 0x0001F2E0 File Offset: 0x0001D4E0
		public void RemoveAt(int index)
		{
			bool flag = index < this.m_count;
			if (flag)
			{
				this.m_count--;
				bool flag2 = index < this.m_count;
				if (flag2)
				{
					System.Array.Copy(this.m_array, index + 1, this.m_array, index, this.m_count - index);
				}
				return;
			}
			throw new IndexOutOfRangeException();
		}

		// Token: 0x06000573 RID: 1395 RVA: 0x0001F340 File Offset: 0x0001D540
		public void RemoveAtEnd()
		{
			bool flag = this.m_count > 0;
			if (flag)
			{
				this.m_count--;
				return;
			}
			throw new IndexOutOfRangeException();
		}

		// Token: 0x06000574 RID: 1396 RVA: 0x0001F374 File Offset: 0x0001D574
		public int RemoveAll(Predicate<T> match)
		{
			bool flag = match == null;
			if (flag)
			{
				throw new ArgumentNullException("match");
			}
			int i = 0;
			while (i < this.m_count && !match(this.m_array[i]))
			{
				i++;
			}
			bool flag2 = i >= this.m_count;
			int result2;
			if (flag2)
			{
				result2 = 0;
			}
			else
			{
				int j = i + 1;
				while (j < this.m_count)
				{
					while (j < this.m_count && match(this.m_array[j]))
					{
						j++;
					}
					bool flag3 = j < this.m_count;
					if (flag3)
					{
						this.m_array[i++] = this.m_array[j++];
					}
				}
				int result = this.m_count - i;
				this.m_count = i;
				result2 = result;
			}
			return result2;
		}

		// Token: 0x06000575 RID: 1397 RVA: 0x0001F470 File Offset: 0x0001D670
		public void RemoveRange(int index, int count)
		{
			bool flag = index < 0 || count < 0 || this.m_count - index < count;
			if (flag)
			{
				throw new IndexOutOfRangeException();
			}
			bool flag2 = count > 0;
			if (flag2)
			{
				this.m_count -= count;
				bool flag3 = index < this.m_count;
				if (flag3)
				{
					System.Array.Copy(this.m_array, index + count, this.m_array, index, this.m_count - index);
				}
				System.Array.Clear(this.m_array, this.m_count, count);
			}
		}

		// Token: 0x06000576 RID: 1398 RVA: 0x0001F4F8 File Offset: 0x0001D6F8
		public void Insert(int index, T item)
		{
			bool flag = index <= this.m_count;
			if (flag)
			{
				bool flag2 = this.m_count >= this.Capacity;
				if (flag2)
				{
					this.Capacity = MathUtils.Max(this.Capacity * 2, 4);
				}
				bool flag3 = index < this.m_count;
				if (flag3)
				{
					System.Array.Copy(this.m_array, index, this.m_array, index + 1, this.m_count - index);
				}
				this.m_array[index] = item;
				this.m_count++;
				return;
			}
			throw new IndexOutOfRangeException();
		}

		// Token: 0x06000577 RID: 1399 RVA: 0x0001F593 File Offset: 0x0001D793
		public void Clear()
		{
			System.Array.Clear(this.m_array, 0, this.m_count);
			this.m_count = 0;
		}

		// Token: 0x06000578 RID: 1400 RVA: 0x0001F5B0 File Offset: 0x0001D7B0
		public void Reverse()
		{
			int num = 0;
			int num2 = this.m_count - 1;
			while (num < num2)
			{
				T val = this.m_array[num];
				this.m_array[num] = this.m_array[num2];
				this.m_array[num2] = val;
				num++;
				num2--;
			}
		}

		// Token: 0x06000579 RID: 1401 RVA: 0x0001F610 File Offset: 0x0001D810
		public List<T> ToList()
		{
			List<T> list = new List<T>(this.Count);
			for (int i = 0; i < this.Count; i++)
			{
				list.Add(this.Array[i]);
			}
			return list;
		}

		// Token: 0x0600057A RID: 1402 RVA: 0x0001F65C File Offset: 0x0001D85C
		public DynamicArray<T>.Enumerator GetEnumerator()
		{
			return new DynamicArray<T>.Enumerator(this);
		}

		// Token: 0x0600057B RID: 1403 RVA: 0x0001F674 File Offset: 0x0001D874
		IEnumerator<T> IEnumerable<!0>.GetEnumerator()
		{
			return new DynamicArray<T>.Enumerator(this);
		}

		// Token: 0x0600057C RID: 1404 RVA: 0x0001F694 File Offset: 0x0001D894
		IEnumerator IEnumerable.GetEnumerator()
		{
			return new DynamicArray<T>.Enumerator(this);
		}

		// Token: 0x0600057D RID: 1405 RVA: 0x0001F6B4 File Offset: 0x0001D8B4
		public bool Contains(T item)
		{
			EqualityComparer<T> @default = EqualityComparer<T>.Default;
			for (int i = 0; i < this.m_count; i++)
			{
				bool flag = @default.Equals(item, this.m_array[i]);
				if (flag)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x0600057E RID: 1406 RVA: 0x0001F702 File Offset: 0x0001D902
		public void CopyTo(T[] array, int arrayIndex)
		{
			System.Array.Copy(this.m_array, 0, array, arrayIndex, this.m_count);
		}

		// Token: 0x0400032B RID: 811
		private const int MinCapacity = 4;

		// Token: 0x0400032C RID: 812
		private T[] m_array = DynamicArray<T>.m_emptyArray;

		// Token: 0x0400032D RID: 813
		private int m_count;

		// Token: 0x0400032E RID: 814
		private static T[] m_emptyArray = new T[0];

		// Token: 0x02000177 RID: 375
		public struct Enumerator : IEnumerator<T>, IDisposable, IEnumerator
		{
			// Token: 0x170001C6 RID: 454
			// (get) Token: 0x06000D2E RID: 3374 RVA: 0x00041187 File Offset: 0x0003F387
			public T Current
			{
				get
				{
					return this.m_array.Array[this.m_index];
				}
			}

			// Token: 0x170001C7 RID: 455
			// (get) Token: 0x06000D2F RID: 3375 RVA: 0x0004119F File Offset: 0x0003F39F
			object IEnumerator.Current
			{
				get
				{
					return this.m_array.Array[this.m_index];
				}
			}

			// Token: 0x06000D30 RID: 3376 RVA: 0x000411BC File Offset: 0x0003F3BC
			public Enumerator(DynamicArray<T> array)
			{
				this.m_array = array;
				this.m_index = -1;
			}

			// Token: 0x06000D31 RID: 3377 RVA: 0x000411CD File Offset: 0x0003F3CD
			public void Dispose()
			{
			}

			// Token: 0x06000D32 RID: 3378 RVA: 0x000411D0 File Offset: 0x0003F3D0
			public bool MoveNext()
			{
				this.m_index++;
				return this.m_index < this.m_array.Count;
			}

			// Token: 0x06000D33 RID: 3379 RVA: 0x00041203 File Offset: 0x0003F403
			public void Reset()
			{
				this.m_index = -1;
			}

			// Token: 0x0400069A RID: 1690
			private DynamicArray<T> m_array;

			// Token: 0x0400069B RID: 1691
			private int m_index;
		}
	}
}
