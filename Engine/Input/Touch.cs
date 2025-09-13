using System;
using System.Collections.Generic;
using System.Diagnostics;

namespace Engine.Input
{
	// Token: 0x0200011A RID: 282
	public static class Touch
	{
		// Token: 0x1700012D RID: 301
		// (get) Token: 0x06000A6B RID: 2667 RVA: 0x00034900 File Offset: 0x00032B00
		public static ReadOnlyList<TouchLocation> TouchLocations
		{
			get
			{
				return new ReadOnlyList<TouchLocation>(Touch.m_touchLocations);
			}
		}

		// Token: 0x14000018 RID: 24
		// (add) Token: 0x06000A6C RID: 2668 RVA: 0x0003490C File Offset: 0x00032B0C
		// (remove) Token: 0x06000A6D RID: 2669 RVA: 0x00034940 File Offset: 0x00032B40
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		public static event Action<TouchLocation> TouchPressed;

		// Token: 0x14000019 RID: 25
		// (add) Token: 0x06000A6E RID: 2670 RVA: 0x00034974 File Offset: 0x00032B74
		// (remove) Token: 0x06000A6F RID: 2671 RVA: 0x000349A8 File Offset: 0x00032BA8
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		public static event Action<TouchLocation> TouchReleased;

		// Token: 0x1400001A RID: 26
		// (add) Token: 0x06000A70 RID: 2672 RVA: 0x000349DC File Offset: 0x00032BDC
		// (remove) Token: 0x06000A71 RID: 2673 RVA: 0x00034A10 File Offset: 0x00032C10
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		public static event Action<TouchLocation> TouchMoved;

		// Token: 0x06000A72 RID: 2674 RVA: 0x00034A43 File Offset: 0x00032C43
		internal static void Initialize()
		{
		}

		// Token: 0x06000A73 RID: 2675 RVA: 0x00034A46 File Offset: 0x00032C46
		internal static void Dispose()
		{
		}

		// Token: 0x06000A74 RID: 2676 RVA: 0x00034A49 File Offset: 0x00032C49
		public static void Clear()
		{
			Touch.m_touchLocations.Clear();
		}

		// Token: 0x1400001B RID: 27
		// (add) Token: 0x06000A75 RID: 2677 RVA: 0x00034A58 File Offset: 0x00032C58
		// (remove) Token: 0x06000A76 RID: 2678 RVA: 0x00034A8C File Offset: 0x00032C8C
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		public static event Action NextBeforeFrame;

		// Token: 0x06000A77 RID: 2679 RVA: 0x00034ABF File Offset: 0x00032CBF
		internal static void BeforeFrame()
		{
			Action nextBeforeFrame = Touch.NextBeforeFrame;
			if (nextBeforeFrame != null)
			{
				nextBeforeFrame();
			}
			Touch.NextBeforeFrame = null;
		}

		// Token: 0x06000A78 RID: 2680 RVA: 0x00034ADC File Offset: 0x00032CDC
		internal static void AfterFrame()
		{
			int num = 0;
			while (num < Touch.m_touchLocations.Count)
			{
				bool flag = Touch.m_touchLocations[num].State == TouchLocationState.Released;
				if (flag)
				{
					Touch.m_touchLocations.RemoveAt(num);
				}
				else
				{
					bool releaseQueued = Touch.m_touchLocations[num].ReleaseQueued;
					if (releaseQueued)
					{
						List<TouchLocation> touchLocations = Touch.m_touchLocations;
						int index = num;
						TouchLocation value = new TouchLocation
						{
							Id = Touch.m_touchLocations[num].Id,
							Position = Touch.m_touchLocations[num].Position,
							State = TouchLocationState.Released
						};
						touchLocations[index] = value;
					}
					else
					{
						bool flag2 = Touch.m_touchLocations[num].State == TouchLocationState.Pressed;
						if (flag2)
						{
							List<TouchLocation> touchLocations2 = Touch.m_touchLocations;
							int index2 = num;
							TouchLocation value = new TouchLocation
							{
								Id = Touch.m_touchLocations[num].Id,
								Position = Touch.m_touchLocations[num].Position,
								State = TouchLocationState.Moved
							};
							touchLocations2[index2] = value;
						}
					}
					num++;
				}
			}
		}

		// Token: 0x06000A79 RID: 2681 RVA: 0x00034C18 File Offset: 0x00032E18
		private static int FindTouchLocationIndex(int id)
		{
			for (int i = 0; i < Touch.m_touchLocations.Count; i++)
			{
				bool flag = Touch.m_touchLocations[i].Id == id;
				if (flag)
				{
					return i;
				}
			}
			return -1;
		}

		// Token: 0x06000A7A RID: 2682 RVA: 0x00034C62 File Offset: 0x00032E62
		public static void ProcessTouchPressed(int id, Vector2 position)
		{
			Touch.ProcessTouchMoved(id, position);
		}

		// Token: 0x06000A7B RID: 2683 RVA: 0x00034C70 File Offset: 0x00032E70
		private static void ProcessTouchMoved(int id, Vector2 position)
		{
			bool flag = !Window.IsActive || Keyboard.IsKeyboardVisible;
			if (!flag)
			{
				int num = Touch.FindTouchLocationIndex(id);
				bool flag2 = num >= 0;
				if (flag2)
				{
					bool flag3 = Touch.m_touchLocations[num].State == TouchLocationState.Moved;
					if (flag3)
					{
						List<TouchLocation> touchLocations = Touch.m_touchLocations;
						TouchLocation touchLocation = new TouchLocation
						{
							Id = id,
							Position = position,
							State = TouchLocationState.Moved
						};
						touchLocations[num] = touchLocation;
					}
					bool flag4 = Touch.TouchMoved != null;
					if (flag4)
					{
						Touch.TouchMoved(Touch.m_touchLocations[num]);
					}
				}
				else
				{
					List<TouchLocation> touchLocations2 = Touch.m_touchLocations;
					TouchLocation touchLocation = new TouchLocation
					{
						Id = id,
						Position = position,
						State = TouchLocationState.Pressed
					};
					touchLocations2.Add(touchLocation);
					bool flag5 = Touch.TouchPressed != null;
					if (flag5)
					{
						Touch.TouchPressed(Touch.m_touchLocations[Touch.m_touchLocations.Count - 1]);
					}
				}
			}
		}

		// Token: 0x06000A7C RID: 2684 RVA: 0x00034D88 File Offset: 0x00032F88
		public static void ProcessTouchReleased(int id, Vector2 position)
		{
			bool flag = !Window.IsActive || Keyboard.IsKeyboardVisible;
			if (!flag)
			{
				int num = Touch.FindTouchLocationIndex(id);
				bool flag2 = num >= 0;
				if (flag2)
				{
					bool flag3 = Touch.m_touchLocations[num].State == TouchLocationState.Pressed;
					if (flag3)
					{
						List<TouchLocation> touchLocations = Touch.m_touchLocations;
						TouchLocation value = new TouchLocation
						{
							Id = id,
							Position = position,
							State = TouchLocationState.Pressed,
							ReleaseQueued = true
						};
						touchLocations[num] = value;
					}
					else
					{
						List<TouchLocation> touchLocations2 = Touch.m_touchLocations;
						TouchLocation value = new TouchLocation
						{
							Id = id,
							Position = position,
							State = TouchLocationState.Released
						};
						touchLocations2[num] = value;
					}
					bool flag4 = Touch.TouchReleased != null;
					if (flag4)
					{
						Touch.TouchReleased(Touch.m_touchLocations[num]);
					}
				}
			}
		}

		// Token: 0x0400048E RID: 1166
		public static List<TouchLocation> m_touchLocations = new List<TouchLocation>();
	}
}
