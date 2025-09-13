using System;

namespace Hjg.Pngcs
{
	// Token: 0x02000030 RID: 48
	internal abstract class ProgressiveOutputStream : CustomMemoryStream
	{
		// Token: 0x06000264 RID: 612 RVA: 0x0000F780 File Offset: 0x0000D980
		public ProgressiveOutputStream(int size_0)
		{
			this.size = size_0;
			bool flag = this.size < 8;
			if (flag)
			{
				throw new PngjException("bad size for ProgressiveOutputStream: " + this.size.ToString());
			}
		}

		// Token: 0x06000265 RID: 613 RVA: 0x0000F7C5 File Offset: 0x0000D9C5
		public override void Close()
		{
			this.Flush();
			base.Close();
		}

		// Token: 0x06000266 RID: 614 RVA: 0x0000F7D6 File Offset: 0x0000D9D6
		public override void Flush()
		{
			base.Flush();
			this.CheckFlushBuffer(true);
		}

		// Token: 0x06000267 RID: 615 RVA: 0x0000F7E8 File Offset: 0x0000D9E8
		public override void Write(byte[] b, int off, int len)
		{
			base.Write(b, off, len);
			this.CheckFlushBuffer(false);
		}

		// Token: 0x06000268 RID: 616 RVA: 0x0000F7FD File Offset: 0x0000D9FD
		public void Write(byte[] b)
		{
			this.Write(b, 0, b.Length);
			this.CheckFlushBuffer(false);
		}

		// Token: 0x06000269 RID: 617 RVA: 0x0000F814 File Offset: 0x0000DA14
		private void CheckFlushBuffer(bool forced)
		{
			int num = (int)this.Position;
			byte[] array = this.ToArray();
			while (forced || num >= this.size)
			{
				int num2 = this.size;
				bool flag = num2 > num;
				if (flag)
				{
					num2 = num;
				}
				bool flag2 = num2 == 0;
				if (flag2)
				{
					break;
				}
				this.FlushBuffer(array, num2);
				this.countFlushed += (long)num2;
				int num3 = num - num2;
				num = num3;
				this.Position = 0L;
				bool flag3 = num3 > 0;
				if (flag3)
				{
					this.Write(array, num2, num3);
				}
			}
		}

		// Token: 0x0600026A RID: 618
		protected abstract void FlushBuffer(byte[] b, int n);

		// Token: 0x0600026B RID: 619 RVA: 0x0000F8AC File Offset: 0x0000DAAC
		public long GetCountFlushed()
		{
			return this.countFlushed;
		}

		// Token: 0x0400013F RID: 319
		private readonly int size;

		// Token: 0x04000140 RID: 320
		private long countFlushed;
	}
}
