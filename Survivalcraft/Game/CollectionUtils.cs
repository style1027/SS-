using System;
using System.Collections.Generic;

namespace Game
{
	// Token: 0x02000293 RID: 659
	public static class CollectionUtils
	{
		// Token: 0x060017B6 RID: 6070 RVA: 0x000DE888 File Offset: 0x000DCA88
		public static T ElementAt<T, E>(E enumerator, int index) where E : IEnumerator<T>
		{
			int num = 0;
			while (enumerator.MoveNext())
			{
				num++;
				if (num > index)
				{
					return enumerator.Current;
				}
			}
			throw new IndexOutOfRangeException("ElementAt() index out of range.");
		}

		// Token: 0x060017B7 RID: 6071 RVA: 0x000DE8C8 File Offset: 0x000DCAC8
		public static void RandomShuffle<T>(this IList<T> list, Func<int, int> random)
		{
			for (int num = list.Count - 1; num > 0; num--)
			{
				int index = random(num + 1);
				T value = list[index];
				list[index] = list[num];
				list[num] = value;
			}
		}

		// Token: 0x060017B8 RID: 6072 RVA: 0x000DE910 File Offset: 0x000DCB10
		public static int FirstIndex<T>(this IEnumerable<T> collection, T value)
		{
			int num = 0;
			foreach (T item in collection)
			{
				if (object.Equals(item, value))
				{
					return num;
				}
				num++;
			}
			return -1;
		}

		// Token: 0x060017B9 RID: 6073 RVA: 0x000DE974 File Offset: 0x000DCB74
		public static int FirstIndex<T>(this IEnumerable<T> collection, Func<T, bool> predicate)
		{
			int num = 0;
			foreach (T item in collection)
			{
				if (predicate(item))
				{
					return num;
				}
				num++;
			}
			return -1;
		}

		// Token: 0x060017BA RID: 6074 RVA: 0x000DE9CC File Offset: 0x000DCBCC
		public static T SelectNth<T>(this IList<T> list, int n, IComparer<T> comparer)
		{
			if (list == null || list.Count <= n)
			{
				throw new ArgumentException();
			}
			int num = 0;
			int num2 = list.Count - 1;
			while (num < num2)
			{
				int num3 = num;
				int num4 = num2;
				T y = list[(num3 + num4) / 2];
				while (num3 < num4)
				{
					if (comparer.Compare(list[num3], y) >= 0)
					{
						T value = list[num4];
						list[num4] = list[num3];
						list[num3] = value;
						num4--;
					}
					else
					{
						num3++;
					}
				}
				if (comparer.Compare(list[num3], y) > 0)
				{
					num3--;
				}
				if (n <= num3)
				{
					num2 = num3;
				}
				else
				{
					num = num3 + 1;
				}
			}
			return list[n];
		}
	}
}
