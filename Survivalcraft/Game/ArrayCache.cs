using System;
using System.Collections.Generic;
using Engine;

namespace Game
{
	// Token: 0x02000143 RID: 323
	public class ArrayCache<T>
	{
		// Token: 0x0600064B RID: 1611 RVA: 0x000246C8 File Offset: 0x000228C8
		public T[] Rent(int capacity, bool clearArray)
		{
			object @lock = this.m_lock;
			object obj = @lock;
			T[] array2;
			lock (obj)
			{
				ArrayCache<T>.Bucket bucket = this.GetBucket(capacity);
				if (bucket != null)
				{
					if (bucket.Stack.Count > 0)
					{
						T[] array = bucket.Stack.Pop();
						if (clearArray)
						{
							Array.Clear(array, 0, array.Length);
						}
						this.m_cachedCount -= (long)array.Length;
						this.m_usedCount += (long)array.Length;
						array2 = array;
					}
					else
					{
						this.m_usedCount += (long)bucket.Capacity;
						array2 = new T[bucket.Capacity];
					}
				}
				else
				{
					array2 = new T[capacity];
				}
			}
			return array2;
		}

		// Token: 0x0600064C RID: 1612 RVA: 0x00024794 File Offset: 0x00022994
		public void Return(T[] array)
		{
			object @lock = this.m_lock;
			object obj = @lock;
			lock (obj)
			{
				ArrayCache<T>.Bucket bucket = this.GetBucket(array.Length);
				if (bucket != null)
				{
					bucket.Stack.Push(array);
					this.m_cachedCount += (long)array.Length;
					this.m_usedCount -= (long)array.Length;
				}
				float num = this.CalculateCacheRatio();
				if (num >= this.m_minCacheRatio1)
				{
					this.m_minCacheRatioLastTime1 = Time.FrameStartTime;
				}
				if (num >= this.m_minCacheRatio2)
				{
					this.m_minCacheRatioLastTime2 = Time.FrameStartTime;
				}
			}
		}

		// Token: 0x0600064D RID: 1613 RVA: 0x00024840 File Offset: 0x00022A40
		private void CheckCache()
		{
			object @lock = this.m_lock;
			object obj = @lock;
			lock (obj)
			{
				float num = this.CalculateCacheRatio();
				if ((num < this.m_minCacheRatio1 && Time.FrameStartTime - this.m_minCacheRatioLastTime1 > (double)this.m_minCacheDuration1) || (num < this.m_minCacheRatio2 && Time.FrameStartTime - this.m_minCacheRatioLastTime2 > (double)this.m_minCacheDuration2))
				{
					this.ClearCache();
				}
				Time.QueueTimeDelayedExecution(Time.FrameStartTime + (double)(MathUtils.Min(this.m_minCacheDuration1, this.m_minCacheDuration2) / 5f), new Action(this.CheckCache));
			}
		}

		// Token: 0x0600064E RID: 1614 RVA: 0x000248F4 File Offset: 0x00022AF4
		private ArrayCache<T>.Bucket GetBucket(int capacity)
		{
			for (int i = 0; i < this.m_buckets.Length; i++)
			{
				if (this.m_buckets[i].Capacity >= capacity)
				{
					return this.m_buckets[i];
				}
			}
			return null;
		}

		// Token: 0x0600064F RID: 1615 RVA: 0x00024930 File Offset: 0x00022B30
		private void ClearCache()
		{
			ArrayCache<T>.Bucket[] buckets = this.m_buckets;
			for (int i = 0; i < buckets.Length; i++)
			{
				buckets[i].Stack.Clear();
			}
			this.m_cachedCount = 0L;
			this.m_minCacheRatioLastTime1 = Time.FrameStartTime;
			this.m_minCacheRatioLastTime2 = Time.FrameStartTime;
		}

		// Token: 0x06000650 RID: 1616 RVA: 0x0002497D File Offset: 0x00022B7D
		private float CalculateCacheRatio()
		{
			if (this.m_cachedCount <= 0L)
			{
				return 1f;
			}
			return (float)this.m_usedCount / (float)(this.m_usedCount + this.m_cachedCount);
		}

		// Token: 0x040002F1 RID: 753
		private object m_lock = new object();

		// Token: 0x040002F2 RID: 754
		private ArrayCache<T>.Bucket[] m_buckets;

		// Token: 0x040002F3 RID: 755
		private long m_cachedCount;

		// Token: 0x040002F4 RID: 756
		private long m_usedCount;

		// Token: 0x040002F5 RID: 757
		private float m_minCacheRatio1;

		// Token: 0x040002F6 RID: 758
		private float m_minCacheDuration1;

		// Token: 0x040002F7 RID: 759
		private double m_minCacheRatioLastTime1;

		// Token: 0x040002F8 RID: 760
		private float m_minCacheRatio2;

		// Token: 0x040002F9 RID: 761
		private float m_minCacheDuration2;

		// Token: 0x040002FA RID: 762
		private double m_minCacheRatioLastTime2;

		// Token: 0x02000512 RID: 1298
		private class Bucket
		{
			// Token: 0x04001D2D RID: 7469
			public int Capacity;

			// Token: 0x04001D2E RID: 7470
			public Stack<T[]> Stack = new Stack<T[]>();
		}
	}
}
