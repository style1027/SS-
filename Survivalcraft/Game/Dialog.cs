using System;
using Engine;

namespace Game
{
	// Token: 0x020002A4 RID: 676
	public class Dialog : CanvasWidget
	{
		// Token: 0x0600180A RID: 6154 RVA: 0x000E13CC File Offset: 0x000DF5CC
		public Dialog()
		{
			this.IsHitTestVisible = true;
			base.Size = new Vector2(float.PositiveInfinity);
		}
	}
}
