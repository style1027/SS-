using System;
using System.Diagnostics;

namespace Engine.Input
{
	// Token: 0x02000119 RID: 281
	public static class Mouse
	{
		// Token: 0x17000128 RID: 296
		// (get) Token: 0x06000A4F RID: 2639 RVA: 0x000344CF File Offset: 0x000326CF
		// (set) Token: 0x06000A50 RID: 2640 RVA: 0x000344D6 File Offset: 0x000326D6
		public static Point2 MouseMovement { get; private set; }

		// Token: 0x17000129 RID: 297
		// (get) Token: 0x06000A51 RID: 2641 RVA: 0x000344DE File Offset: 0x000326DE
		// (set) Token: 0x06000A52 RID: 2642 RVA: 0x000344E5 File Offset: 0x000326E5
		public static int MouseWheelMovement { get; private set; }

		// Token: 0x1700012A RID: 298
		// (get) Token: 0x06000A53 RID: 2643 RVA: 0x000344ED File Offset: 0x000326ED
		// (set) Token: 0x06000A54 RID: 2644 RVA: 0x000344F4 File Offset: 0x000326F4
		public static Point2? MousePosition { get; private set; }

		// Token: 0x1700012B RID: 299
		// (get) Token: 0x06000A55 RID: 2645 RVA: 0x000344FC File Offset: 0x000326FC
		// (set) Token: 0x06000A56 RID: 2646 RVA: 0x00034503 File Offset: 0x00032703
		public static bool IsMouseVisible { get; set; } = true;

		// Token: 0x1700012C RID: 300
		// (get) Token: 0x06000A57 RID: 2647 RVA: 0x0003450B File Offset: 0x0003270B
		// (set) Token: 0x06000A58 RID: 2648 RVA: 0x00034512 File Offset: 0x00032712
		public static Action NextBeforeFrame { private get; set; }

		// Token: 0x14000015 RID: 21
		// (add) Token: 0x06000A59 RID: 2649 RVA: 0x0003451C File Offset: 0x0003271C
		// (remove) Token: 0x06000A5A RID: 2650 RVA: 0x00034550 File Offset: 0x00032750
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		public static event Action<MouseEvent> MouseMove;

		// Token: 0x14000016 RID: 22
		// (add) Token: 0x06000A5B RID: 2651 RVA: 0x00034584 File Offset: 0x00032784
		// (remove) Token: 0x06000A5C RID: 2652 RVA: 0x000345B8 File Offset: 0x000327B8
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		public static event Action<MouseButtonEvent> MouseDown;

		// Token: 0x14000017 RID: 23
		// (add) Token: 0x06000A5D RID: 2653 RVA: 0x000345EC File Offset: 0x000327EC
		// (remove) Token: 0x06000A5E RID: 2654 RVA: 0x00034620 File Offset: 0x00032820
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		public static event Action<MouseButtonEvent> MouseUp;

		// Token: 0x06000A5F RID: 2655 RVA: 0x00034653 File Offset: 0x00032853
		public static void SetMousePosition(int x, int y)
		{
		}

		// Token: 0x06000A60 RID: 2656 RVA: 0x00034656 File Offset: 0x00032856
		internal static void Initialize()
		{
		}

		// Token: 0x06000A61 RID: 2657 RVA: 0x00034659 File Offset: 0x00032859
		internal static void Dispose()
		{
		}

		// Token: 0x06000A62 RID: 2658 RVA: 0x0003465C File Offset: 0x0003285C
		internal static void BeforeFrame()
		{
			bool flag = !Window.IsActive;
			if (flag)
			{
				Mouse.m_lastMousePosition = null;
				Mouse.m_lastMouseWheelValue = null;
			}
			bool flag2 = Mouse.NextBeforeFrame != null;
			if (flag2)
			{
				Mouse.NextBeforeFrame();
				Mouse.NextBeforeFrame = null;
			}
		}

		// Token: 0x06000A64 RID: 2660 RVA: 0x00034704 File Offset: 0x00032904
		public static bool IsMouseButtonDown(MouseButton mouseButton)
		{
			return Mouse.m_mouseButtonsDownArray[(int)mouseButton];
		}

		// Token: 0x06000A65 RID: 2661 RVA: 0x00034720 File Offset: 0x00032920
		public static bool IsMouseButtonDownOnce(MouseButton mouseButton)
		{
			return Mouse.m_mouseButtonsDownOnceArray[(int)mouseButton];
		}

		// Token: 0x06000A66 RID: 2662 RVA: 0x0003473C File Offset: 0x0003293C
		public static void Clear()
		{
			for (int i = 0; i < Mouse.m_mouseButtonsDownArray.Length; i++)
			{
				Mouse.m_mouseButtonsDownArray[i] = false;
				Mouse.m_mouseButtonsDownOnceArray[i] = false;
			}
		}

		// Token: 0x06000A67 RID: 2663 RVA: 0x00034774 File Offset: 0x00032974
		internal static void AfterFrame()
		{
			for (int i = 0; i < Mouse.m_mouseButtonsDownOnceArray.Length; i++)
			{
				Mouse.m_mouseButtonsDownOnceArray[i] = false;
			}
			bool flag = !Mouse.IsMouseVisible;
			if (flag)
			{
				Mouse.MousePosition = null;
			}
		}

		// Token: 0x06000A68 RID: 2664 RVA: 0x000347C0 File Offset: 0x000329C0
		public static void ProcessMouseDown(MouseButton mouseButton, Point2 position)
		{
			bool flag = Window.IsActive && !Keyboard.IsKeyboardVisible;
			if (flag)
			{
				Mouse.m_mouseButtonsDownArray[(int)mouseButton] = true;
				Mouse.m_mouseButtonsDownOnceArray[(int)mouseButton] = true;
				bool flag2 = Mouse.IsMouseVisible && Mouse.MouseDown != null;
				if (flag2)
				{
					Mouse.MouseDown(new MouseButtonEvent
					{
						Button = mouseButton,
						Position = position
					});
				}
			}
		}

		// Token: 0x06000A69 RID: 2665 RVA: 0x00034834 File Offset: 0x00032A34
		public static void ProcessMouseUp(MouseButton mouseButton, Point2 position)
		{
			bool flag = Window.IsActive && !Keyboard.IsKeyboardVisible;
			if (flag)
			{
				Mouse.m_mouseButtonsDownArray[(int)mouseButton] = false;
				bool flag2 = Mouse.IsMouseVisible && Mouse.MouseUp != null;
				if (flag2)
				{
					Mouse.MouseUp(new MouseButtonEvent
					{
						Button = mouseButton,
						Position = position
					});
				}
			}
		}

		// Token: 0x06000A6A RID: 2666 RVA: 0x000348A0 File Offset: 0x00032AA0
		public static void ProcessMouseMove(Point2 position)
		{
			bool flag = Window.IsActive && !Keyboard.IsKeyboardVisible && Mouse.IsMouseVisible;
			if (flag)
			{
				Mouse.MousePosition = new Point2?(position);
				bool flag2 = Mouse.MouseMove != null;
				if (flag2)
				{
					Mouse.MouseMove(new MouseEvent
					{
						Position = position
					});
				}
			}
		}

		// Token: 0x04000482 RID: 1154
		private static Point2? m_lastMousePosition;

		// Token: 0x04000483 RID: 1155
		private static int? m_lastMouseWheelValue;

		// Token: 0x04000484 RID: 1156
		private static bool[] m_mouseButtonsDownArray = new bool[Enum.GetValues(typeof(MouseButton)).Length];

		// Token: 0x04000485 RID: 1157
		private static bool[] m_mouseButtonsDownOnceArray = new bool[Enum.GetValues(typeof(MouseButton)).Length];
	}
}
