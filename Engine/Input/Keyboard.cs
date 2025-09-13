using System;
using System.Diagnostics;

namespace Engine.Input
{
	// Token: 0x02000118 RID: 280
	public static class Keyboard
	{
		// Token: 0x17000124 RID: 292
		// (get) Token: 0x06000A35 RID: 2613 RVA: 0x00033F0E File Offset: 0x0003210E
		public static Key? LastKey
		{
			get
			{
				return Keyboard.m_lastKey;
			}
		}

		// Token: 0x17000125 RID: 293
		// (get) Token: 0x06000A36 RID: 2614 RVA: 0x00033F15 File Offset: 0x00032115
		public static char? LastChar
		{
			get
			{
				return Keyboard.m_lastChar;
			}
		}

		// Token: 0x17000126 RID: 294
		// (get) Token: 0x06000A37 RID: 2615 RVA: 0x00033F1C File Offset: 0x0003211C
		// (set) Token: 0x06000A38 RID: 2616 RVA: 0x00033F23 File Offset: 0x00032123
		public static bool IsKeyboardVisible { get; private set; }

		// Token: 0x17000127 RID: 295
		// (get) Token: 0x06000A39 RID: 2617 RVA: 0x00033F2B File Offset: 0x0003212B
		// (set) Token: 0x06000A3A RID: 2618 RVA: 0x00033F32 File Offset: 0x00032132
		public static bool BackButtonQuitsApp { get; set; }

		// Token: 0x14000012 RID: 18
		// (add) Token: 0x06000A3B RID: 2619 RVA: 0x00033F3C File Offset: 0x0003213C
		// (remove) Token: 0x06000A3C RID: 2620 RVA: 0x00033F70 File Offset: 0x00032170
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		public static event Action<Key> KeyDown;

		// Token: 0x14000013 RID: 19
		// (add) Token: 0x06000A3D RID: 2621 RVA: 0x00033FA4 File Offset: 0x000321A4
		// (remove) Token: 0x06000A3E RID: 2622 RVA: 0x00033FD8 File Offset: 0x000321D8
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		public static event Action<Key> KeyUp;

		// Token: 0x14000014 RID: 20
		// (add) Token: 0x06000A3F RID: 2623 RVA: 0x0003400C File Offset: 0x0003220C
		// (remove) Token: 0x06000A40 RID: 2624 RVA: 0x00034040 File Offset: 0x00032240
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		public static event Action<char> CharacterEntered;

		// Token: 0x06000A41 RID: 2625 RVA: 0x00034074 File Offset: 0x00032274
		public static bool IsKeyDown(Key key)
		{
			return Keyboard.m_keysDownArray[(int)key];
		}

		// Token: 0x06000A42 RID: 2626 RVA: 0x00034090 File Offset: 0x00032290
		public static bool IsKeyDownOnce(Key key)
		{
			return Keyboard.m_keysDownOnceArray[(int)key];
		}

		// Token: 0x06000A43 RID: 2627 RVA: 0x000340AC File Offset: 0x000322AC
		public static bool IsKeyDownRepeat(Key key)
		{
			double num = Keyboard.m_keysDownRepeatArray[(int)key];
			bool flag = num >= 0.0;
			bool result;
			if (flag)
			{
				bool flag2 = num != 0.0;
				result = (flag2 && Time.FrameStartTime >= num);
			}
			else
			{
				result = true;
			}
			return result;
		}

		// Token: 0x06000A44 RID: 2628 RVA: 0x00034104 File Offset: 0x00032304
		public static void ShowKeyboard(string title, string description, string defaultText, bool passwordMode, Action<string> enter, Action cancel)
		{
			bool flag = title == null;
			if (flag)
			{
				throw new ArgumentNullException("title");
			}
			bool flag2 = description == null;
			if (flag2)
			{
				throw new ArgumentNullException("description");
			}
			bool flag3 = defaultText == null;
			if (flag3)
			{
				throw new ArgumentNullException("defaultText");
			}
			bool flag4 = !Keyboard.IsKeyboardVisible;
			if (flag4)
			{
				Keyboard.Clear();
				Touch.Clear();
				Mouse.Clear();
				Keyboard.IsKeyboardVisible = true;
				try
				{
					Keyboard.ShowKeyboardInternal(title, description, defaultText, passwordMode, delegate(string text)
					{
						Dispatcher.Dispatch(delegate
						{
							Keyboard.IsKeyboardVisible = false;
							bool flag5 = enter != null;
							if (flag5)
							{
								enter(text ?? string.Empty);
							}
						}, false);
					}, delegate
					{
						Dispatcher.Dispatch(delegate
						{
							Keyboard.IsKeyboardVisible = false;
							bool flag5 = cancel != null;
							if (flag5)
							{
								cancel();
							}
						}, false);
					});
				}
				catch
				{
					Keyboard.IsKeyboardVisible = false;
					throw;
				}
			}
		}

		// Token: 0x06000A45 RID: 2629 RVA: 0x000341D0 File Offset: 0x000323D0
		public static void Clear()
		{
			Keyboard.m_lastKey = null;
			Keyboard.m_lastChar = null;
			for (int i = 0; i < Keyboard.m_keysDownArray.Length; i++)
			{
				Keyboard.m_keysDownArray[i] = false;
				Keyboard.m_keysDownOnceArray[i] = false;
				Keyboard.m_keysDownRepeatArray[i] = 0.0;
			}
		}

		// Token: 0x06000A46 RID: 2630 RVA: 0x0003422C File Offset: 0x0003242C
		internal static void BeforeFrame()
		{
		}

		// Token: 0x06000A47 RID: 2631 RVA: 0x00034230 File Offset: 0x00032430
		internal static void AfterFrame()
		{
			bool flag = Keyboard.BackButtonQuitsApp && Keyboard.IsKeyDownOnce(Key.Back);
			if (flag)
			{
				Window.Close();
			}
			Keyboard.m_lastKey = null;
			Keyboard.m_lastChar = null;
			for (int i = 0; i < Keyboard.m_keysDownOnceArray.Length; i++)
			{
				Keyboard.m_keysDownOnceArray[i] = false;
			}
			for (int j = 0; j < Keyboard.m_keysDownRepeatArray.Length; j++)
			{
				bool flag2 = Keyboard.m_keysDownArray[j];
				if (flag2)
				{
					bool flag3 = Keyboard.m_keysDownRepeatArray[j] < 0.0;
					if (flag3)
					{
						Keyboard.m_keysDownRepeatArray[j] = Time.FrameStartTime + 0.2;
					}
					else
					{
						bool flag4 = Time.FrameStartTime >= Keyboard.m_keysDownRepeatArray[j];
						if (flag4)
						{
							Keyboard.m_keysDownRepeatArray[j] = MathUtils.Max(Time.FrameStartTime, Keyboard.m_keysDownRepeatArray[j] + 0.033);
						}
					}
				}
				else
				{
					Keyboard.m_keysDownRepeatArray[j] = 0.0;
				}
			}
		}

		// Token: 0x06000A48 RID: 2632 RVA: 0x00034340 File Offset: 0x00032540
		private static bool ProcessKeyDown(Key key)
		{
			bool flag = !Window.IsActive || Keyboard.IsKeyboardVisible;
			bool result;
			if (flag)
			{
				result = false;
			}
			else
			{
				Keyboard.m_lastKey = new Key?(key);
				bool flag2 = !Keyboard.m_keysDownArray[(int)key];
				if (flag2)
				{
					Keyboard.m_keysDownArray[(int)key] = true;
					Keyboard.m_keysDownOnceArray[(int)key] = true;
					Keyboard.m_keysDownRepeatArray[(int)key] = -1.0;
				}
				Action<Key> keyDown = Keyboard.KeyDown;
				if (keyDown != null)
				{
					keyDown(key);
				}
				result = true;
			}
			return result;
		}

		// Token: 0x06000A49 RID: 2633 RVA: 0x000343B8 File Offset: 0x000325B8
		private static bool ProcessKeyUp(Key key)
		{
			bool flag = !Window.IsActive || Keyboard.IsKeyboardVisible;
			bool result;
			if (flag)
			{
				result = false;
			}
			else
			{
				bool flag2 = Keyboard.m_keysDownArray[(int)key];
				if (flag2)
				{
					Keyboard.m_keysDownArray[(int)key] = false;
				}
				Action<Key> keyUp = Keyboard.KeyUp;
				if (keyUp != null)
				{
					keyUp(key);
				}
				result = true;
			}
			return result;
		}

		// Token: 0x06000A4A RID: 2634 RVA: 0x0003440C File Offset: 0x0003260C
		private static bool ProcessCharacterEntered(char ch)
		{
			bool flag = !Window.IsActive || Keyboard.IsKeyboardVisible;
			bool result;
			if (flag)
			{
				result = false;
			}
			else
			{
				Keyboard.m_lastChar = new char?(ch);
				Action<char> characterEntered = Keyboard.CharacterEntered;
				if (characterEntered != null)
				{
					characterEntered(ch);
				}
				result = true;
			}
			return result;
		}

		// Token: 0x06000A4B RID: 2635 RVA: 0x00034454 File Offset: 0x00032654
		internal static void Initialize()
		{
		}

		// Token: 0x06000A4C RID: 2636 RVA: 0x00034457 File Offset: 0x00032657
		internal static void Dispose()
		{
		}

		// Token: 0x06000A4D RID: 2637 RVA: 0x0003445A File Offset: 0x0003265A
		private static void ShowKeyboardInternal(string title, string description, string defaultText, bool passwordMode, Action<string> enter, Action cancel)
		{
			cancel();
		}

		// Token: 0x04000476 RID: 1142
		private const double m_keyFirstRepeatTime = 0.2;

		// Token: 0x04000477 RID: 1143
		private const double m_keyNextRepeatTime = 0.033;

		// Token: 0x04000478 RID: 1144
		private static bool[] m_keysDownArray = new bool[Enum.GetValues(typeof(Key)).Length];

		// Token: 0x04000479 RID: 1145
		private static bool[] m_keysDownOnceArray = new bool[Enum.GetValues(typeof(Key)).Length];

		// Token: 0x0400047A RID: 1146
		private static double[] m_keysDownRepeatArray = new double[Enum.GetValues(typeof(Key)).Length];

		// Token: 0x0400047B RID: 1147
		private static Key? m_lastKey;

		// Token: 0x0400047C RID: 1148
		public static char? m_lastChar;
	}
}
