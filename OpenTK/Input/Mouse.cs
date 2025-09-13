using System;
using OpenTK.Platform;

namespace OpenTK.Input
{
	// Token: 0x02000525 RID: 1317
	public static class Mouse
	{
		// Token: 0x06003DBF RID: 15807 RVA: 0x000A1F9C File Offset: 0x000A019C
		public static MouseState GetState()
		{
			MouseState state;
			lock (Mouse.SyncRoot)
			{
				state = Mouse.driver.GetState();
			}
			return state;
		}

		// Token: 0x06003DC0 RID: 15808 RVA: 0x000A1FDC File Offset: 0x000A01DC
		public static MouseState GetState(int index)
		{
			if (index < 0)
			{
				throw new ArgumentOutOfRangeException("index");
			}
			MouseState state;
			lock (Mouse.SyncRoot)
			{
				state = Mouse.driver.GetState(index);
			}
			return state;
		}

		// Token: 0x06003DC1 RID: 15809 RVA: 0x000A202C File Offset: 0x000A022C
		public static MouseState GetCursorState()
		{
			MouseState cursorState;
			lock (Mouse.SyncRoot)
			{
				cursorState = Mouse.driver.GetCursorState();
			}
			return cursorState;
		}

		// Token: 0x06003DC2 RID: 15810 RVA: 0x000A206C File Offset: 0x000A026C
		public static void SetPosition(double x, double y)
		{
			lock (Mouse.SyncRoot)
			{
				Mouse.driver.SetPosition(x, y);
			}
		}

		// Token: 0x04004DD1 RID: 19921
		private static readonly IMouseDriver2 driver = Factory.Default.CreateMouseDriver();

		// Token: 0x04004DD2 RID: 19922
		private static readonly object SyncRoot = new object();
	}
}
