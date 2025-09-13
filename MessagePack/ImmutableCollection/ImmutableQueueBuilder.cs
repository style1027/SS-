using System;
using System.Collections.Immutable;

namespace MessagePack.ImmutableCollection
{
	// Token: 0x02000077 RID: 119
	public class ImmutableQueueBuilder<T>
	{
		// Token: 0x17000045 RID: 69
		// (get) Token: 0x06000380 RID: 896 RVA: 0x000162EB File Offset: 0x000144EB
		// (set) Token: 0x06000381 RID: 897 RVA: 0x000162F3 File Offset: 0x000144F3
		public ImmutableQueue<T> Q { get; set; } = ImmutableQueue<T>.Empty;

		// Token: 0x06000382 RID: 898 RVA: 0x000162FC File Offset: 0x000144FC
		public void Add(T value)
		{
			this.Q = this.Q.Enqueue(value);
		}
	}
}
