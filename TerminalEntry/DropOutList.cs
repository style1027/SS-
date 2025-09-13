using System;

namespace TerminalEntry
{
	// Token: 0x02000002 RID: 2
	public class DropOutList<T>
	{
		// Token: 0x06000001 RID: 1 RVA: 0x00002050 File Offset: 0x00000250
		public DropOutList(int size)
		{
			this.data = new T[size];
		}

		// Token: 0x06000002 RID: 2 RVA: 0x000024EC File Offset: 0x000006EC
		public bool Forward(out T res)
		{
			if (this.tail == this.current || this.isEmpty)
			{
				res = default(T);
				return false;
			}
			this.current = (this.current + 1) % this.data.Length;
			res = this.data[this.current];
			return true;
		}

		// Token: 0x06000003 RID: 3 RVA: 0x00002548 File Offset: 0x00000748
		public bool Backward(out T res)
		{
			if (this.head == this.current || this.isEmpty)
			{
				res = default(T);
				return false;
			}
			this.current = (this.current - 1) % this.data.Length;
			res = this.data[this.current];
			return true;
		}

		// Token: 0x06000004 RID: 4 RVA: 0x0000206B File Offset: 0x0000026B
		public bool Current(out T res)
		{
			if (this.isEmpty)
			{
				res = default(T);
				return false;
			}
			res = this.data[this.current];
			return true;
		}

		// Token: 0x06000005 RID: 5 RVA: 0x000025A4 File Offset: 0x000007A4
		public void Put(T value)
		{
			if (this.isEmpty)
			{
				this.data[this.tail] = value;
				this.isEmpty = false;
				return;
			}
			this.tail = (this.tail + 1) % this.data.Length;
			this.current = this.tail;
			if (this.tail == this.head)
			{
				this.head = (this.head + 1) % this.data.Length;
			}
			this.data[this.current] = value;
		}

		// Token: 0x04000001 RID: 1
		private T[] data;

		// Token: 0x04000002 RID: 2
		private int head;

		// Token: 0x04000003 RID: 3
		private int tail;

		// Token: 0x04000004 RID: 4
		private int current;

		// Token: 0x04000005 RID: 5
		private bool isEmpty = true;
	}
}
