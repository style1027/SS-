using System;
using System.Buffers;
using System.Collections.Generic;
using Nerdbank.Streams;

namespace MessagePack
{
	/// <summary>
	/// A thread-safe, alloc-free reusable object pool.
	/// </summary>
	// Token: 0x02000028 RID: 40
	public class SequencePool
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:MessagePack.SequencePool" /> class.
		/// </summary>
		/// <remarks>
		/// We use a <see cref="F:MessagePack.SequencePool.maxSize" /> that allows every processor to be involved in messagepack serialization concurrently,
		/// plus one nested serialization per processor (since LZ4 and sometimes other nested serializations may exist).
		/// </remarks>
		// Token: 0x0600018A RID: 394 RVA: 0x00009681 File Offset: 0x00007881
		public SequencePool() : this(checked(Environment.ProcessorCount * 2), ArrayPool<byte>.Create(81920, 100))
		{
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:MessagePack.SequencePool" /> class.
		/// </summary>
		/// <param name="maxSize">The maximum size to allow the pool to grow.</param>
		/// <devremarks>
		/// We allow 100 arrays to be shared (instead of the default 50) and reduce the max array length from the default 1MB to something more reasonable for our expected use.
		/// </devremarks>
		// Token: 0x0600018B RID: 395 RVA: 0x0000969C File Offset: 0x0000789C
		public SequencePool(int maxSize) : this(maxSize, ArrayPool<byte>.Create(81920, 100))
		{
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:MessagePack.SequencePool" /> class.
		/// </summary>
		/// <param name="maxSize">The maximum size to allow the pool to grow.</param>
		/// <param name="arrayPool">Array pool that will be used.</param>
		// Token: 0x0600018C RID: 396 RVA: 0x000096B1 File Offset: 0x000078B1
		public SequencePool(int maxSize, ArrayPool<byte> arrayPool)
		{
			this.maxSize = maxSize;
			this.arrayPool = arrayPool;
		}

		/// <summary>
		/// Gets an instance of <see cref="T:Nerdbank.Streams.Sequence`1" />
		/// This is taken from the recycled pool if one is available; otherwise a new one is created.
		/// </summary>
		/// <returns>The rental tracker that provides access to the object as well as a means to return it.</returns>
		// Token: 0x0600018D RID: 397 RVA: 0x000096D4 File Offset: 0x000078D4
		internal SequencePool.Rental Rent()
		{
			Stack<Sequence<byte>> obj = this.pool;
			lock (obj)
			{
				if (this.pool.Count > 0)
				{
					return new SequencePool.Rental(this, this.pool.Pop());
				}
			}
			return new SequencePool.Rental(this, new Sequence<byte>(this.arrayPool)
			{
				MinimumSpanLength = 32768
			});
		}

		// Token: 0x0600018E RID: 398 RVA: 0x00009750 File Offset: 0x00007950
		private void Return(Sequence<byte> value)
		{
			value.Reset();
			Stack<Sequence<byte>> obj = this.pool;
			lock (obj)
			{
				if (this.pool.Count < this.maxSize)
				{
					value.MinimumSpanLength = 32768;
					this.pool.Push(value);
				}
			}
		}

		/// <summary>
		/// A thread-safe pool of reusable <see cref="T:Nerdbank.Streams.Sequence`1" /> objects.
		/// </summary>
		// Token: 0x040000B9 RID: 185
		internal static readonly SequencePool Shared = new SequencePool();

		/// <summary>
		/// The value to use for <see cref="P:Nerdbank.Streams.Sequence`1.MinimumSpanLength" />.
		/// </summary>
		/// <remarks>
		/// Individual users that want a different value for this can modify the setting on the rented <see cref="T:Nerdbank.Streams.Sequence`1" />
		/// or by supplying their own <see cref="T:System.Buffers.IBufferWriter`1" />.
		/// </remarks>
		/// <devremarks>
		/// We use 32KB so that when LZ4Codec.MaximumOutputLength is used on this length it does not require a
		/// buffer that would require the Large Object Heap.
		/// </devremarks>
		// Token: 0x040000BA RID: 186
		private const int MinimumSpanLength = 32768;

		// Token: 0x040000BB RID: 187
		private readonly int maxSize;

		// Token: 0x040000BC RID: 188
		private readonly Stack<Sequence<byte>> pool = new Stack<Sequence<byte>>();

		/// <summary>
		/// The array pool which we share with all <see cref="T:Nerdbank.Streams.Sequence`1" /> objects created by this <see cref="T:MessagePack.SequencePool" /> instance.
		/// </summary>
		// Token: 0x040000BD RID: 189
		private readonly ArrayPool<byte> arrayPool;

		// Token: 0x02000140 RID: 320
		internal struct Rental : IDisposable
		{
			// Token: 0x06000686 RID: 1670 RVA: 0x0001F257 File Offset: 0x0001D457
			internal Rental(SequencePool owner, Sequence<byte> value)
			{
				this.owner = owner;
				this.Value = value;
			}

			/// <summary>
			/// Gets the recyclable object.
			/// </summary>
			// Token: 0x17000055 RID: 85
			// (get) Token: 0x06000687 RID: 1671 RVA: 0x0001F267 File Offset: 0x0001D467
			public readonly Sequence<byte> Value { get; }

			/// <summary>
			/// Returns the recyclable object to the pool.
			/// </summary>
			/// <remarks>
			/// The instance is cleaned first, if a clean delegate was provided.
			/// It is dropped instead of being returned to the pool if the pool is already at its maximum size.
			/// </remarks>
			// Token: 0x06000688 RID: 1672 RVA: 0x0001F26F File Offset: 0x0001D46F
			public void Dispose()
			{
				SequencePool sequencePool = this.owner;
				if (sequencePool == null)
				{
					return;
				}
				sequencePool.Return(this.Value);
			}

			// Token: 0x04000273 RID: 627
			private readonly SequencePool owner;
		}
	}
}
