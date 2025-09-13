using System;
using System.Runtime.CompilerServices;
using System.Threading;

namespace System.Buffers
{
	/// <summary>Provides a resource pool that enables reusing instances of type <see cref="T[]"></see>.</summary>
	/// <typeparam name="T">The type of the objects that are in the resource pool.</typeparam>
	// Token: 0x02000004 RID: 4
	public abstract class ArrayPool<T>
	{
		/// <summary>Gets a shared <see cref="T:System.Buffers.ArrayPool`1"></see> instance.</summary>
		/// <returns>A shared <see cref="System.Buffers.ArrayPool`1"></see> instance.</returns>
		// Token: 0x17000004 RID: 4
		// (get) Token: 0x0600000B RID: 11 RVA: 0x00002186 File Offset: 0x00000386
		public static ArrayPool<T> Shared
		{
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			get
			{
				return Volatile.Read<ArrayPool<T>>(ref ArrayPool<T>.s_sharedInstance) ?? ArrayPool<T>.EnsureSharedCreated();
			}
		}

		// Token: 0x0600000C RID: 12 RVA: 0x0000219B File Offset: 0x0000039B
		[MethodImpl(MethodImplOptions.NoInlining)]
		private static ArrayPool<T> EnsureSharedCreated()
		{
			Interlocked.CompareExchange<ArrayPool<T>>(ref ArrayPool<T>.s_sharedInstance, ArrayPool<T>.Create(), null);
			return ArrayPool<T>.s_sharedInstance;
		}

		/// <summary>Creates a new instance of the <see cref="T:System.Buffers.ArrayPool`1"></see> class.</summary>
		/// <returns>A new instance of the <see cref="System.Buffers.ArrayPool`1"></see> class.</returns>
		// Token: 0x0600000D RID: 13 RVA: 0x000021B3 File Offset: 0x000003B3
		public static ArrayPool<T> Create()
		{
			return new DefaultArrayPool<T>();
		}

		/// <summary>Creates a new instance of the <see cref="T:System.Buffers.ArrayPool`1"></see> class using the specifed configuration.</summary>
		/// <param name="maxArrayLength">The maximum length of an array instance that may be stored in the pool.</param>
		/// <param name="maxArraysPerBucket">The maximum number of array instances that may be stored in each bucket in the pool. The pool groups arrays of similar lengths into buckets for faster access.</param>
		/// <returns>A new instance of the <see cref="System.Buffers.ArrayPool`1"></see> class with the specified configuration.</returns>
		// Token: 0x0600000E RID: 14 RVA: 0x000021BA File Offset: 0x000003BA
		public static ArrayPool<T> Create(int maxArrayLength, int maxArraysPerBucket)
		{
			return new DefaultArrayPool<T>(maxArrayLength, maxArraysPerBucket);
		}

		/// <summary>Retrieves a buffer that is at least the requested length.</summary>
		/// <param name="minimumLength">The minimum length of the array.</param>
		/// <returns>An array of type <see cref="T[]"></see> that is at least <paramref name="minimumLength">minimumLength</paramref> in length.</returns>
		// Token: 0x0600000F RID: 15
		public abstract T[] Rent(int minimumLength);

		/// <summary>Returns an array to the pool that was previously obtained using the <see cref="M:System.Buffers.ArrayPool`1.Rent(System.Int32)"></see> method on the same <see cref="T:System.Buffers.ArrayPool`1"></see> instance.</summary>
		/// <param name="array">A buffer to return to the pool that was previously obtained using the <see cref="M:System.Buffers.ArrayPool`1.Rent(System.Int32)"></see> method.</param>
		/// <param name="clearArray">Indicates whether the contents of the buffer should be cleared before reuse. If <paramref name="clearArray">clearArray</paramref> is set to true, and if the pool will store the buffer to enable subsequent reuse, the <see cref="M:System.Buffers.ArrayPool`1.Return(`0[],System.Boolean)"></see> method will clear the <paramref name="array">array</paramref> of its contents so that a subsequent caller using the <see cref="M:System.Buffers.ArrayPool`1.Rent(System.Int32)"></see> method will not see the content of the previous caller. If <paramref name="clearArray">clearArray</paramref> is set to false or if the pool will release the buffer, the array&amp;#39;s contents are left unchanged.</param>
		// Token: 0x06000010 RID: 16
		public abstract void Return(T[] array, bool clearArray = false);

		// Token: 0x04000003 RID: 3
		private static ArrayPool<T> s_sharedInstance;
	}
}
