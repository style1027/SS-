using System;

namespace Game
{
	// Token: 0x0200019B RID: 411
	public class Screen : CanvasWidget
	{
		// Token: 0x06000AA9 RID: 2729 RVA: 0x0006DA08 File Offset: 0x0006BC08
		public Screen()
		{
			Action init = Screen.Init;
			if (init == null)
			{
				return;
			}
			init();
		}

		// Token: 0x06000AAA RID: 2730 RVA: 0x0006DA1F File Offset: 0x0006BC1F
		public virtual void Enter(object[] parameters)
		{
		}

		// Token: 0x06000AAB RID: 2731 RVA: 0x0006DA21 File Offset: 0x0006BC21
		public virtual void Leave()
		{
		}

		// Token: 0x04000692 RID: 1682
		public static Action Init;
	}
}
