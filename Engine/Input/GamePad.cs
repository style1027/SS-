using System;

namespace Engine.Input
{
	// Token: 0x02000117 RID: 279
	public static class GamePad
	{
		// Token: 0x06000A28 RID: 2600 RVA: 0x00033A38 File Offset: 0x00031C38
		public static bool IsConnected(int gamePadIndex)
		{
			bool flag = gamePadIndex < 0 || gamePadIndex >= GamePad.m_states.Length;
			if (flag)
			{
				throw new ArgumentOutOfRangeException("gamePadIndex");
			}
			return GamePad.m_states[gamePadIndex].IsConnected;
		}

		// Token: 0x06000A29 RID: 2601 RVA: 0x00033A7C File Offset: 0x00031C7C
		public static Vector2 GetStickPosition(int gamePadIndex, GamePadStick stick, float deadZone = 0f)
		{
			bool flag = deadZone < 0f || deadZone >= 1f;
			if (flag)
			{
				throw new ArgumentOutOfRangeException("deadZone");
			}
			bool flag2 = GamePad.IsConnected(gamePadIndex);
			Vector2 result2;
			if (flag2)
			{
				Vector2 result = GamePad.m_states[gamePadIndex].Sticks[(int)stick];
				bool flag3 = deadZone > 0f;
				if (flag3)
				{
					float num = result.Length();
					bool flag4 = num > 0f;
					if (flag4)
					{
						float num2 = GamePad.ApplyDeadZone(num, deadZone);
						result *= num2 / num;
					}
				}
				result2 = result;
			}
			else
			{
				result2 = Vector2.Zero;
			}
			return result2;
		}

		// Token: 0x06000A2A RID: 2602 RVA: 0x00033B1C File Offset: 0x00031D1C
		public static float GetTriggerPosition(int gamePadIndex, GamePadTrigger trigger, float deadZone = 0f)
		{
			bool flag = deadZone < 0f || deadZone >= 1f;
			if (flag)
			{
				throw new ArgumentOutOfRangeException("deadZone");
			}
			bool flag2 = GamePad.IsConnected(gamePadIndex);
			float result;
			if (flag2)
			{
				result = GamePad.ApplyDeadZone(GamePad.m_states[gamePadIndex].Triggers[(int)trigger], deadZone);
			}
			else
			{
				result = 0f;
			}
			return result;
		}

		// Token: 0x06000A2B RID: 2603 RVA: 0x00033B7C File Offset: 0x00031D7C
		public static bool IsButtonDown(int gamePadIndex, GamePadButton button)
		{
			bool flag = GamePad.IsConnected(gamePadIndex);
			return flag && GamePad.m_states[gamePadIndex].Buttons[(int)button];
		}

		// Token: 0x06000A2C RID: 2604 RVA: 0x00033BAC File Offset: 0x00031DAC
		public static bool IsButtonDownOnce(int gamePadIndex, GamePadButton button)
		{
			bool flag = GamePad.IsConnected(gamePadIndex);
			bool result;
			if (flag)
			{
				bool flag2 = GamePad.m_states[gamePadIndex].Buttons[(int)button];
				result = (flag2 && !GamePad.m_states[gamePadIndex].LastButtons[(int)button]);
			}
			else
			{
				result = false;
			}
			return result;
		}

		// Token: 0x06000A2D RID: 2605 RVA: 0x00033BF8 File Offset: 0x00031DF8
		public static bool IsButtonDownRepeat(int gamePadIndex, GamePadButton button)
		{
			bool flag = GamePad.IsConnected(gamePadIndex);
			bool result;
			if (flag)
			{
				bool flag2 = GamePad.m_states[gamePadIndex].Buttons[(int)button] && !GamePad.m_states[gamePadIndex].LastButtons[(int)button];
				if (flag2)
				{
					result = true;
				}
				else
				{
					double num = GamePad.m_states[gamePadIndex].ButtonsRepeat[(int)button];
					bool flag3 = num != 0.0;
					result = (flag3 && Time.FrameStartTime >= num);
				}
			}
			else
			{
				result = false;
			}
			return result;
		}

		// Token: 0x06000A2E RID: 2606 RVA: 0x00033C7C File Offset: 0x00031E7C
		public static void Clear()
		{
			for (int i = 0; i < GamePad.m_states.Length; i++)
			{
				for (int j = 0; j < GamePad.m_states[i].Sticks.Length; j++)
				{
					GamePad.m_states[i].Sticks[j] = Vector2.Zero;
				}
				for (int k = 0; k < GamePad.m_states[i].Triggers.Length; k++)
				{
					GamePad.m_states[i].Triggers[k] = 0f;
				}
				for (int l = 0; l < GamePad.m_states[i].Buttons.Length; l++)
				{
					GamePad.m_states[i].Buttons[l] = false;
					GamePad.m_states[i].ButtonsRepeat[l] = 0.0;
				}
			}
		}

		// Token: 0x06000A2F RID: 2607 RVA: 0x00033D64 File Offset: 0x00031F64
		internal static void AfterFrame()
		{
			for (int i = 0; i < GamePad.m_states.Length; i++)
			{
				bool flag = Keyboard.BackButtonQuitsApp && GamePad.IsButtonDownOnce(i, GamePadButton.Back);
				if (flag)
				{
					Window.Close();
				}
				GamePad.State state = GamePad.m_states[i];
				for (int j = 0; j < state.Buttons.Length; j++)
				{
					bool flag2 = state.Buttons[j];
					if (flag2)
					{
						bool flag3 = !state.LastButtons[j];
						if (flag3)
						{
							state.ButtonsRepeat[j] = Time.FrameStartTime + 0.2;
						}
						else
						{
							bool flag4 = Time.FrameStartTime >= state.ButtonsRepeat[j];
							if (flag4)
							{
								state.ButtonsRepeat[j] = MathUtils.Max(Time.FrameStartTime, state.ButtonsRepeat[j] + 0.04);
							}
						}
					}
					else
					{
						state.ButtonsRepeat[j] = 0.0;
					}
					state.LastButtons[j] = state.Buttons[j];
				}
			}
		}

		// Token: 0x06000A30 RID: 2608 RVA: 0x00033E78 File Offset: 0x00032078
		private static float ApplyDeadZone(float value, float deadZone)
		{
			return MathUtils.Sign(value) * MathUtils.Max(MathUtils.Abs(value) - deadZone, 0f) / (1f - deadZone);
		}

		// Token: 0x06000A31 RID: 2609 RVA: 0x00033EAB File Offset: 0x000320AB
		internal static void Initialize()
		{
		}

		// Token: 0x06000A32 RID: 2610 RVA: 0x00033EAE File Offset: 0x000320AE
		internal static void Dispose()
		{
		}

		// Token: 0x06000A33 RID: 2611 RVA: 0x00033EB4 File Offset: 0x000320B4
		internal static void BeforeFrame()
		{
			for (int i = 0; i < 4; i++)
			{
				GamePad.m_states[i].IsConnected = false;
			}
		}

		// Token: 0x04000473 RID: 1139
		private const double m_buttonFirstRepeatTime = 0.2;

		// Token: 0x04000474 RID: 1140
		private const double m_buttonNextRepeatTime = 0.04;

		// Token: 0x04000475 RID: 1141
		private static GamePad.State[] m_states = new GamePad.State[]
		{
			new GamePad.State(),
			new GamePad.State(),
			new GamePad.State(),
			new GamePad.State()
		};

		// Token: 0x020001B2 RID: 434
		private class State
		{
			// Token: 0x04000761 RID: 1889
			public bool IsConnected;

			// Token: 0x04000762 RID: 1890
			public Vector2[] Sticks = new Vector2[2];

			// Token: 0x04000763 RID: 1891
			public float[] Triggers = new float[2];

			// Token: 0x04000764 RID: 1892
			public bool[] Buttons = new bool[14];

			// Token: 0x04000765 RID: 1893
			public bool[] LastButtons = new bool[14];

			// Token: 0x04000766 RID: 1894
			public double[] ButtonsRepeat = new double[14];
		}
	}
}
