using System;

namespace Game.NetWork
{
	// Token: 0x02000446 RID: 1094
	public class SafeFloat
	{
		// Token: 0x06002537 RID: 9527 RVA: 0x00141BBB File Offset: 0x0013FDBB
		public SafeFloat()
		{
			this.random = new Random();
		}

		// Token: 0x06002538 RID: 9528 RVA: 0x00141BD0 File Offset: 0x0013FDD0
		public float Get()
		{
			int i = this.value ^ this.seed;
			byte[] data = BitConverter.GetBytes(i);
			return BitConverter.ToSingle(data, 0);
		}

		// Token: 0x06002539 RID: 9529 RVA: 0x00141BFC File Offset: 0x0013FDFC
		public void Set(float v)
		{
			this.seed = this.random.Int();
			byte[] data = BitConverter.GetBytes(v);
			int i = BitConverter.ToInt32(data, 0);
			i ^= this.seed;
			this.value = i;
		}

		// Token: 0x040018F0 RID: 6384
		private int seed;

		// Token: 0x040018F1 RID: 6385
		private int value;

		// Token: 0x040018F2 RID: 6386
		private Random random;
	}
}
