using System;

namespace Game.NetWork
{
	// Token: 0x02000447 RID: 1095
	public class SafeInt
	{
		// Token: 0x0600253A RID: 9530 RVA: 0x00141C39 File Offset: 0x0013FE39
		public SafeInt()
		{
			this.random = new Random();
		}

		// Token: 0x0600253B RID: 9531 RVA: 0x00141C4C File Offset: 0x0013FE4C
		public int Get()
		{
			int i = this.value ^ this.seed;
			byte[] data = BitConverter.GetBytes(i);
			return BitConverter.ToInt32(data, 0);
		}

		// Token: 0x0600253C RID: 9532 RVA: 0x00141C78 File Offset: 0x0013FE78
		public void Set(int v)
		{
			this.seed = this.random.Int();
			byte[] data = BitConverter.GetBytes(v);
			int i = BitConverter.ToInt32(data, 0);
			i ^= this.seed;
			this.value = i;
		}

		// Token: 0x040018F3 RID: 6387
		private int seed;

		// Token: 0x040018F4 RID: 6388
		private int value;

		// Token: 0x040018F5 RID: 6389
		private Random random;
	}
}
