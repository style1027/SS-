using System;

namespace Game
{
	// Token: 0x020003E1 RID: 993
	public interface IDragTargetWidget
	{
		// Token: 0x0600212B RID: 8491
		void DragOut(Widget dragWidget, object data);

		// Token: 0x0600212C RID: 8492
		void DragIn(Widget dragWidget, object data);

		// Token: 0x0600212D RID: 8493
		void DragOver(Widget dragWidget, object data);

		// Token: 0x0600212E RID: 8494
		void DragDrop(Widget dragWidget, object data);
	}
}
