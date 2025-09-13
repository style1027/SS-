using System;
using Engine;
using Engine.Graphics;
using Engine.Input;

namespace Game
{
	// Token: 0x02000404 RID: 1028
	public class WidgetInput
	{
		// Token: 0x17000598 RID: 1432
		// (get) Token: 0x06002381 RID: 9089 RVA: 0x0013B255 File Offset: 0x00139455
		// (set) Token: 0x06002382 RID: 9090 RVA: 0x0013B25D File Offset: 0x0013945D
		public bool Any { get; set; }

		// Token: 0x17000599 RID: 1433
		// (get) Token: 0x06002383 RID: 9091 RVA: 0x0013B266 File Offset: 0x00139466
		// (set) Token: 0x06002384 RID: 9092 RVA: 0x0013B26E File Offset: 0x0013946E
		public bool Ok { get; set; }

		// Token: 0x1700059A RID: 1434
		// (get) Token: 0x06002385 RID: 9093 RVA: 0x0013B277 File Offset: 0x00139477
		// (set) Token: 0x06002386 RID: 9094 RVA: 0x0013B27F File Offset: 0x0013947F
		public bool Cancel { get; set; }

		// Token: 0x1700059B RID: 1435
		// (get) Token: 0x06002387 RID: 9095 RVA: 0x0013B288 File Offset: 0x00139488
		// (set) Token: 0x06002388 RID: 9096 RVA: 0x0013B290 File Offset: 0x00139490
		public bool Back { get; set; }

		// Token: 0x1700059C RID: 1436
		// (get) Token: 0x06002389 RID: 9097 RVA: 0x0013B299 File Offset: 0x00139499
		// (set) Token: 0x0600238A RID: 9098 RVA: 0x0013B2A1 File Offset: 0x001394A1
		public bool Left { get; set; }

		// Token: 0x1700059D RID: 1437
		// (get) Token: 0x0600238B RID: 9099 RVA: 0x0013B2AA File Offset: 0x001394AA
		// (set) Token: 0x0600238C RID: 9100 RVA: 0x0013B2B2 File Offset: 0x001394B2
		public bool Right { get; set; }

		// Token: 0x1700059E RID: 1438
		// (get) Token: 0x0600238D RID: 9101 RVA: 0x0013B2BB File Offset: 0x001394BB
		// (set) Token: 0x0600238E RID: 9102 RVA: 0x0013B2C3 File Offset: 0x001394C3
		public bool Up { get; set; }

		// Token: 0x1700059F RID: 1439
		// (get) Token: 0x0600238F RID: 9103 RVA: 0x0013B2CC File Offset: 0x001394CC
		// (set) Token: 0x06002390 RID: 9104 RVA: 0x0013B2D4 File Offset: 0x001394D4
		public bool Down { get; set; }

		// Token: 0x170005A0 RID: 1440
		// (get) Token: 0x06002391 RID: 9105 RVA: 0x0013B2DD File Offset: 0x001394DD
		// (set) Token: 0x06002392 RID: 9106 RVA: 0x0013B2E5 File Offset: 0x001394E5
		public Vector2? Press { get; set; }

		// Token: 0x170005A1 RID: 1441
		// (get) Token: 0x06002393 RID: 9107 RVA: 0x0013B2EE File Offset: 0x001394EE
		// (set) Token: 0x06002394 RID: 9108 RVA: 0x0013B2F6 File Offset: 0x001394F6
		public Vector2? Tap { get; set; }

		// Token: 0x170005A2 RID: 1442
		// (get) Token: 0x06002395 RID: 9109 RVA: 0x0013B2FF File Offset: 0x001394FF
		// (set) Token: 0x06002396 RID: 9110 RVA: 0x0013B307 File Offset: 0x00139507
		public Segment2? Click { get; set; }

		// Token: 0x170005A3 RID: 1443
		// (get) Token: 0x06002397 RID: 9111 RVA: 0x0013B310 File Offset: 0x00139510
		// (set) Token: 0x06002398 RID: 9112 RVA: 0x0013B318 File Offset: 0x00139518
		public Segment2? SpecialClick { get; set; }

		// Token: 0x170005A4 RID: 1444
		// (get) Token: 0x06002399 RID: 9113 RVA: 0x0013B321 File Offset: 0x00139521
		// (set) Token: 0x0600239A RID: 9114 RVA: 0x0013B329 File Offset: 0x00139529
		public Vector2? Drag { get; set; }

		// Token: 0x170005A5 RID: 1445
		// (get) Token: 0x0600239B RID: 9115 RVA: 0x0013B332 File Offset: 0x00139532
		// (set) Token: 0x0600239C RID: 9116 RVA: 0x0013B33A File Offset: 0x0013953A
		public DragMode DragMode { get; set; }

		// Token: 0x170005A6 RID: 1446
		// (get) Token: 0x0600239D RID: 9117 RVA: 0x0013B343 File Offset: 0x00139543
		// (set) Token: 0x0600239E RID: 9118 RVA: 0x0013B34B File Offset: 0x0013954B
		public Vector2? Hold { get; set; }

		// Token: 0x170005A7 RID: 1447
		// (get) Token: 0x0600239F RID: 9119 RVA: 0x0013B354 File Offset: 0x00139554
		// (set) Token: 0x060023A0 RID: 9120 RVA: 0x0013B35C File Offset: 0x0013955C
		public float HoldTime { get; set; }

		// Token: 0x170005A8 RID: 1448
		// (get) Token: 0x060023A1 RID: 9121 RVA: 0x0013B365 File Offset: 0x00139565
		// (set) Token: 0x060023A2 RID: 9122 RVA: 0x0013B36D File Offset: 0x0013956D
		public Vector3? Scroll { get; set; }

		// Token: 0x170005A9 RID: 1449
		// (get) Token: 0x060023A3 RID: 9123 RVA: 0x0013B378 File Offset: 0x00139578
		public Key? LastKey
		{
			get
			{
				if (this.m_isCleared || (this.Devices & WidgetInputDevice.Keyboard) == WidgetInputDevice.None)
				{
					return null;
				}
				return Keyboard.LastKey;
			}
		}

		// Token: 0x170005AA RID: 1450
		// (get) Token: 0x060023A4 RID: 9124 RVA: 0x0013B3A8 File Offset: 0x001395A8
		public char? LastChar
		{
			get
			{
				if (this.m_isCleared || (this.Devices & WidgetInputDevice.Keyboard) == WidgetInputDevice.None)
				{
					return null;
				}
				return Keyboard.LastChar;
			}
		}

		// Token: 0x170005AB RID: 1451
		// (get) Token: 0x060023A5 RID: 9125 RVA: 0x0013B3D6 File Offset: 0x001395D6
		// (set) Token: 0x060023A6 RID: 9126 RVA: 0x0013B3DE File Offset: 0x001395DE
		public bool UseSoftMouseCursor
		{
			get
			{
				return this.m_useSoftMouseCursor;
			}
			set
			{
				this.m_useSoftMouseCursor = value;
			}
		}

		// Token: 0x170005AC RID: 1452
		// (get) Token: 0x060023A7 RID: 9127 RVA: 0x0013B3E7 File Offset: 0x001395E7
		// (set) Token: 0x060023A8 RID: 9128 RVA: 0x0013B3FB File Offset: 0x001395FB
		public bool IsMouseCursorVisible
		{
			get
			{
				return (this.Devices & WidgetInputDevice.Mouse) != WidgetInputDevice.None && this.m_isMouseCursorVisible;
			}
			set
			{
				this.m_isMouseCursorVisible = value;
			}
		}

		// Token: 0x170005AD RID: 1453
		// (get) Token: 0x060023A9 RID: 9129 RVA: 0x0013B404 File Offset: 0x00139604
		// (set) Token: 0x060023AA RID: 9130 RVA: 0x0013B474 File Offset: 0x00139674
		public Vector2? MousePosition
		{
			get
			{
				if (this.m_isCleared || (this.Devices & WidgetInputDevice.Mouse) == WidgetInputDevice.None)
				{
					return null;
				}
				if (this.m_useSoftMouseCursor)
				{
					return new Vector2?(this.m_softMouseCursorPosition);
				}
				if (Mouse.MousePosition == null)
				{
					return null;
				}
				return new Vector2?(new Vector2(Mouse.MousePosition.Value));
			}
			set
			{
				if ((this.Devices & WidgetInputDevice.Mouse) == WidgetInputDevice.None || value == null)
				{
					return;
				}
				if (this.m_useSoftMouseCursor)
				{
					Vector2 vector;
					Vector2 vector2;
					if (this.Widget != null)
					{
						vector = this.Widget.GlobalBounds.Min;
						vector2 = this.Widget.GlobalBounds.Max;
					}
					else
					{
						vector = Vector2.Zero;
						vector2 = new Vector2(Window.Size);
					}
					this.m_softMouseCursorPosition = new Vector2(MathUtils.Clamp(value.Value.X, vector.X, vector2.X - 1f), MathUtils.Clamp(value.Value.Y, vector.Y, vector2.Y - 1f));
					return;
				}
				Mouse.SetMousePosition((int)value.Value.X, (int)value.Value.Y);
			}
		}

		// Token: 0x170005AE RID: 1454
		// (get) Token: 0x060023AB RID: 9131 RVA: 0x0013B54F File Offset: 0x0013974F
		public Point2 MouseMovement
		{
			get
			{
				if (!this.m_isCleared && (this.Devices & WidgetInputDevice.Mouse) != WidgetInputDevice.None)
				{
					return Mouse.MouseMovement;
				}
				return Point2.Zero;
			}
		}

		// Token: 0x170005AF RID: 1455
		// (get) Token: 0x060023AC RID: 9132 RVA: 0x0013B56E File Offset: 0x0013976E
		public int MouseWheelMovement
		{
			get
			{
				if (!this.m_isCleared && (this.Devices & WidgetInputDevice.Mouse) != WidgetInputDevice.None)
				{
					return Mouse.MouseWheelMovement;
				}
				return 0;
			}
		}

		// Token: 0x170005B0 RID: 1456
		// (get) Token: 0x060023AD RID: 9133 RVA: 0x0013B58C File Offset: 0x0013978C
		// (set) Token: 0x060023AE RID: 9134 RVA: 0x0013B5F0 File Offset: 0x001397F0
		public bool IsPadCursorVisible
		{
			get
			{
				return this.m_isPadCursorVisible && (((this.Devices & WidgetInputDevice.GamePad1) != WidgetInputDevice.None && GamePad.IsConnected(0)) || ((this.Devices & WidgetInputDevice.GamePad2) != WidgetInputDevice.None && GamePad.IsConnected(1)) || ((this.Devices & WidgetInputDevice.GamePad3) != WidgetInputDevice.None && GamePad.IsConnected(2)) || ((this.Devices & WidgetInputDevice.GamePad4) != WidgetInputDevice.None && GamePad.IsConnected(3)));
			}
			set
			{
				this.m_isPadCursorVisible = value;
			}
		}

		// Token: 0x170005B1 RID: 1457
		// (get) Token: 0x060023AF RID: 9135 RVA: 0x0013B5F9 File Offset: 0x001397F9
		// (set) Token: 0x060023B0 RID: 9136 RVA: 0x0013B604 File Offset: 0x00139804
		public Vector2 PadCursorPosition
		{
			get
			{
				return this.m_padCursorPosition;
			}
			set
			{
				Vector2 vector;
				Vector2 vector2;
				if (this.Widget != null)
				{
					vector = this.Widget.GlobalBounds.Min;
					vector2 = this.Widget.GlobalBounds.Max;
				}
				else
				{
					vector = Vector2.Zero;
					vector2 = new Vector2(Window.Size);
				}
				value.X = MathUtils.Clamp(value.X, vector.X, vector2.X - 1f);
				value.Y = MathUtils.Clamp(value.Y, vector.Y, vector2.Y - 1f);
				this.m_padCursorPosition = value;
			}
		}

		// Token: 0x170005B2 RID: 1458
		// (get) Token: 0x060023B1 RID: 9137 RVA: 0x0013B69E File Offset: 0x0013989E
		public ReadOnlyList<TouchLocation> TouchLocations
		{
			get
			{
				if (!this.m_isCleared && (this.Devices & WidgetInputDevice.Touch) != WidgetInputDevice.None)
				{
					return Touch.TouchLocations;
				}
				return ReadOnlyList<TouchLocation>.Empty;
			}
		}

		// Token: 0x170005B3 RID: 1459
		// (get) Token: 0x060023B2 RID: 9138 RVA: 0x0013B6BD File Offset: 0x001398BD
		// (set) Token: 0x060023B3 RID: 9139 RVA: 0x0013B6C5 File Offset: 0x001398C5
		public Matrix? VrQuadMatrix { get; set; }

		// Token: 0x170005B4 RID: 1460
		// (get) Token: 0x060023B4 RID: 9140 RVA: 0x0013B6CE File Offset: 0x001398CE
		// (set) Token: 0x060023B5 RID: 9141 RVA: 0x0013B6EF File Offset: 0x001398EF
		public bool IsVrCursorVisible
		{
			get
			{
				return this.m_isVrCursorVisible && (this.Devices & WidgetInputDevice.VrControllers) != WidgetInputDevice.None && VrManager.IsVrStarted;
			}
			set
			{
				this.m_isVrCursorVisible = value;
			}
		}

		// Token: 0x170005B5 RID: 1461
		// (get) Token: 0x060023B6 RID: 9142 RVA: 0x0013B6F8 File Offset: 0x001398F8
		// (set) Token: 0x060023B7 RID: 9143 RVA: 0x0013B700 File Offset: 0x00139900
		public Vector2? VrCursorPosition { get; set; }

		// Token: 0x170005B6 RID: 1462
		// (get) Token: 0x060023B8 RID: 9144 RVA: 0x0013B709 File Offset: 0x00139909
		public static WidgetInput EmptyInput { get; } = new WidgetInput(WidgetInputDevice.None);

		// Token: 0x170005B7 RID: 1463
		// (get) Token: 0x060023B9 RID: 9145 RVA: 0x0013B710 File Offset: 0x00139910
		public Widget Widget
		{
			get
			{
				return this.m_widget;
			}
		}

		// Token: 0x170005B8 RID: 1464
		// (get) Token: 0x060023BA RID: 9146 RVA: 0x0013B718 File Offset: 0x00139918
		// (set) Token: 0x060023BB RID: 9147 RVA: 0x0013B720 File Offset: 0x00139920
		public WidgetInputDevice Devices { get; set; }

		// Token: 0x060023BC RID: 9148 RVA: 0x0013B729 File Offset: 0x00139929
		public bool IsKeyDown(Key key)
		{
			return !this.m_isCleared && (this.Devices & WidgetInputDevice.Keyboard) != WidgetInputDevice.None && Keyboard.IsKeyDown(key);
		}

		// Token: 0x060023BD RID: 9149 RVA: 0x0013B745 File Offset: 0x00139945
		public bool IsKeyDownOnce(Key key)
		{
			return !this.m_isCleared && (this.Devices & WidgetInputDevice.Keyboard) != WidgetInputDevice.None && Keyboard.IsKeyDownOnce(key);
		}

		// Token: 0x060023BE RID: 9150 RVA: 0x0013B761 File Offset: 0x00139961
		public bool IsKeyDownRepeat(Key key)
		{
			return !this.m_isCleared && (this.Devices & WidgetInputDevice.Keyboard) != WidgetInputDevice.None && Keyboard.IsKeyDownRepeat(key);
		}

		// Token: 0x060023BF RID: 9151 RVA: 0x0013B780 File Offset: 0x00139980
		public void EnterText(ContainerWidget parentWidget, string title, string text, int maxLength, Action<string> handler)
		{
			Keyboard.ShowKeyboard(title, string.Empty, text, false, delegate(string s)
			{
				if (s.Length > maxLength)
				{
					s = s.Substring(0, maxLength);
				}
				handler(s);
			}, delegate
			{
				handler(null);
			});
		}

		// Token: 0x060023C0 RID: 9152 RVA: 0x0013B7C8 File Offset: 0x001399C8
		public bool IsMouseButtonDown(MouseButton button)
		{
			return !this.m_isCleared && (this.Devices & WidgetInputDevice.Mouse) != WidgetInputDevice.None && Mouse.IsMouseButtonDown(button);
		}

		// Token: 0x060023C1 RID: 9153 RVA: 0x0013B7E4 File Offset: 0x001399E4
		public bool IsMouseButtonDownOnce(MouseButton button)
		{
			return !this.m_isCleared && (this.Devices & WidgetInputDevice.Mouse) != WidgetInputDevice.None && Mouse.IsMouseButtonDownOnce(button);
		}

		// Token: 0x060023C2 RID: 9154 RVA: 0x0013B800 File Offset: 0x00139A00
		public Vector2 GetPadStickPosition(GamePadStick stick, float deadZone = 0f)
		{
			if (this.m_isCleared)
			{
				return Vector2.Zero;
			}
			Vector2 zero = Vector2.Zero;
			for (int i = 0; i < 4; i++)
			{
				if ((this.Devices & (WidgetInputDevice)(8 << i)) != WidgetInputDevice.None)
				{
					zero += GamePad.GetStickPosition(i, stick, deadZone);
				}
			}
			if (zero.LengthSquared() <= 1f)
			{
				return zero;
			}
			return Vector2.Normalize(zero);
		}

		// Token: 0x060023C3 RID: 9155 RVA: 0x0013B864 File Offset: 0x00139A64
		public float GetPadTriggerPosition(GamePadTrigger trigger, float deadZone = 0f)
		{
			if (this.m_isCleared)
			{
				return 0f;
			}
			float num = 0f;
			for (int i = 0; i < 4; i++)
			{
				if ((this.Devices & (WidgetInputDevice)(8 << i)) != WidgetInputDevice.None)
				{
					num += GamePad.GetTriggerPosition(i, trigger, deadZone);
				}
			}
			return MathUtils.Min(num, 1f);
		}

		// Token: 0x060023C4 RID: 9156 RVA: 0x0013B8B8 File Offset: 0x00139AB8
		public bool IsPadButtonDown(GamePadButton button)
		{
			if (this.m_isCleared)
			{
				return false;
			}
			for (int i = 0; i < 4; i++)
			{
				if ((this.Devices & (WidgetInputDevice)(8 << i)) != WidgetInputDevice.None && GamePad.IsButtonDown(i, button))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x060023C5 RID: 9157 RVA: 0x0013B8F8 File Offset: 0x00139AF8
		public bool IsPadButtonDownOnce(GamePadButton button)
		{
			if (this.m_isCleared)
			{
				return false;
			}
			for (int i = 0; i < 4; i++)
			{
				if ((this.Devices & (WidgetInputDevice)(8 << i)) != WidgetInputDevice.None && GamePad.IsButtonDownOnce(i, button))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x060023C6 RID: 9158 RVA: 0x0013B938 File Offset: 0x00139B38
		public bool IsPadButtonDownRepeat(GamePadButton button)
		{
			if (this.m_isCleared)
			{
				return false;
			}
			for (int i = 0; i < 4; i++)
			{
				if ((this.Devices & (WidgetInputDevice)(8 << i)) != WidgetInputDevice.None && GamePad.IsButtonDownRepeat(i, button))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x060023C7 RID: 9159 RVA: 0x0013B976 File Offset: 0x00139B76
		public Vector2 GetVrStickPosition(VrController controller, float deadZone = 0f)
		{
			if (!this.m_isCleared && (this.Devices & WidgetInputDevice.VrControllers) != WidgetInputDevice.None)
			{
				return VrManager.GetStickPosition(controller, deadZone);
			}
			return Vector2.Zero;
		}

		// Token: 0x060023C8 RID: 9160 RVA: 0x0013B99C File Offset: 0x00139B9C
		public Vector2? GetVrTouchpadPosition(VrController controller, float deadZone = 0f)
		{
			if (!this.m_isCleared && (this.Devices & WidgetInputDevice.VrControllers) != WidgetInputDevice.None)
			{
				return VrManager.GetTouchpadPosition(controller, deadZone);
			}
			return null;
		}

		// Token: 0x060023C9 RID: 9161 RVA: 0x0013B9D0 File Offset: 0x00139BD0
		public float GetVrTriggerPosition(VrController controller, float deadZone = 0f)
		{
			if (!this.m_isCleared && (this.Devices & WidgetInputDevice.VrControllers) != WidgetInputDevice.None)
			{
				return VrManager.GetTriggerPosition(controller, deadZone);
			}
			return 0f;
		}

		// Token: 0x060023CA RID: 9162 RVA: 0x0013B9F5 File Offset: 0x00139BF5
		public bool IsVrButtonDown(VrController controller, VrControllerButton button)
		{
			return !this.m_isCleared && (this.Devices & WidgetInputDevice.VrControllers) != WidgetInputDevice.None && VrManager.IsButtonDown(controller, button);
		}

		// Token: 0x060023CB RID: 9163 RVA: 0x0013BA16 File Offset: 0x00139C16
		public bool IsVrButtonDownOnce(VrController controller, VrControllerButton button)
		{
			return !this.m_isCleared && (this.Devices & WidgetInputDevice.VrControllers) != WidgetInputDevice.None && VrManager.IsButtonDownOnce(controller, button);
		}

		// Token: 0x060023CC RID: 9164 RVA: 0x0013BA37 File Offset: 0x00139C37
		public WidgetInput(WidgetInputDevice devices = WidgetInputDevice.All)
		{
			this.Devices = devices;
		}

		// Token: 0x060023CD RID: 9165 RVA: 0x0013BA5C File Offset: 0x00139C5C
		public void Clear()
		{
			this.m_isCleared = true;
			this.m_mouseDownPoint = null;
			this.m_mouseDragInProgress = false;
			this.m_touchCleared = true;
			this.m_padDownPoint = null;
			this.m_padDragInProgress = false;
			this.m_vrDownPoint = null;
			this.m_vrDragInProgress = false;
			this.ClearInput();
		}

		// Token: 0x060023CE RID: 9166 RVA: 0x0013BAB8 File Offset: 0x00139CB8
		public void Update()
		{
			this.m_isCleared = false;
			this.ClearInput();
			if (Window.IsActive)
			{
				if ((this.Devices & WidgetInputDevice.Keyboard) != WidgetInputDevice.None)
				{
					this.UpdateInputFromKeyboard();
				}
				if ((this.Devices & WidgetInputDevice.Mouse) != WidgetInputDevice.None)
				{
					this.UpdateInputFromMouse();
				}
				if ((this.Devices & WidgetInputDevice.Gamepads) != WidgetInputDevice.None)
				{
					this.UpdateInputFromGamepads();
				}
				if ((this.Devices & WidgetInputDevice.VrControllers) != WidgetInputDevice.None && VrManager.IsVrStarted)
				{
					this.UpdateInputFromVrControllers();
				}
				if ((this.Devices & WidgetInputDevice.Touch) != WidgetInputDevice.None)
				{
					this.UpdateInputFromTouch();
				}
			}
		}

		// Token: 0x060023CF RID: 9167 RVA: 0x0013BB38 File Offset: 0x00139D38
		public void Draw(Widget.DrawContext dc)
		{
			if (this.IsMouseCursorVisible && this.UseSoftMouseCursor && this.MousePosition != null)
			{
				Texture2D texture2D = this.m_mouseDragInProgress ? ContentManager.Get<Texture2D>("Textures/Gui/PadCursorDrag", null) : ((this.m_mouseDownPoint == null) ? ContentManager.Get<Texture2D>("Textures/Gui/PadCursor", null) : ContentManager.Get<Texture2D>("Textures/Gui/PadCursorDown", null));
				TexturedBatch2D texturedBatch2D = dc.CursorPrimitivesRenderer2D.TexturedBatch(texture2D, false, 0, null, null, null, null);
				Vector2 corner3;
				Vector2 corner2 = (corner3 = Vector2.Transform(this.MousePosition.Value, this.Widget.InvertedGlobalTransform)) + new Vector2((float)texture2D.Width, (float)texture2D.Height) * 0.8f;
				int count = texturedBatch2D.TriangleVertices.Count;
				texturedBatch2D.QueueQuad(corner3, corner2, 0f, Vector2.Zero, Vector2.One, Color.White);
				texturedBatch2D.TransformTriangles(this.Widget.GlobalTransform, count, -1);
			}
			if (this.IsPadCursorVisible)
			{
				Texture2D texture2D2 = this.m_padDragInProgress ? ContentManager.Get<Texture2D>("Textures/Gui/PadCursorDrag", null) : ((this.m_padDownPoint == null) ? ContentManager.Get<Texture2D>("Textures/Gui/PadCursor", null) : ContentManager.Get<Texture2D>("Textures/Gui/PadCursorDown", null));
				TexturedBatch2D texturedBatch2D2 = dc.CursorPrimitivesRenderer2D.TexturedBatch(texture2D2, false, 0, null, null, null, null);
				Vector2 corner5;
				Vector2 corner4 = (corner5 = Vector2.Transform(this.PadCursorPosition, this.Widget.InvertedGlobalTransform)) + new Vector2((float)texture2D2.Width, (float)texture2D2.Height) * 0.8f;
				int count2 = texturedBatch2D2.TriangleVertices.Count;
				texturedBatch2D2.QueueQuad(corner5, corner4, 0f, Vector2.Zero, Vector2.One, Color.White);
				texturedBatch2D2.TransformTriangles(this.Widget.GlobalTransform, count2, -1);
			}
			if (this.VrCursorPosition != null)
			{
				dc.CursorPrimitivesRenderer2D.FlatBatch(0, null, null, null).QueueDisc(this.VrCursorPosition.Value, new Vector2(10f, 10f), 0f, Color.White, 32, 0f, 6.2831855f);
			}
		}

		// Token: 0x060023D0 RID: 9168 RVA: 0x0013BD74 File Offset: 0x00139F74
		public void ClearInput()
		{
			this.Any = false;
			this.Ok = false;
			this.Cancel = false;
			this.Back = false;
			this.Left = false;
			this.Right = false;
			this.Up = false;
			this.Down = false;
			this.Press = null;
			this.Tap = null;
			this.Click = null;
			this.SpecialClick = null;
			this.Drag = null;
			this.DragMode = DragMode.AllItems;
			this.Hold = null;
			this.HoldTime = 0f;
			this.Scroll = null;
		}

		// Token: 0x060023D1 RID: 9169 RVA: 0x0013BE34 File Offset: 0x0013A034
		public void UpdateInputFromKeyboard()
		{
			if (this.LastKey != null && this.LastKey.GetValueOrDefault() != Key.Escape)
			{
				this.Any = true;
			}
			if (this.IsKeyDownOnce(Key.Escape))
			{
				this.Back = true;
				this.Cancel = true;
			}
			if (this.IsKeyDownRepeat(Key.LeftArrow))
			{
				this.Left = true;
			}
			if (this.IsKeyDownRepeat(Key.RightArrow))
			{
				this.Right = true;
			}
			if (this.IsKeyDownRepeat(Key.UpArrow))
			{
				this.Up = true;
			}
			if (this.IsKeyDownRepeat(Key.DownArrow))
			{
				this.Down = true;
			}
			this.Back |= Keyboard.IsKeyDownOnce(Key.Back);
		}

		// Token: 0x060023D2 RID: 9170 RVA: 0x0013BEDC File Offset: 0x0013A0DC
		public void UpdateInputFromMouse()
		{
			if (this.IsMouseButtonDownOnce(MouseButton.Left))
			{
				this.Any = true;
			}
			if (this.IsMouseCursorVisible && this.MousePosition != null)
			{
				Vector2 value = this.MousePosition.Value;
				if (this.IsMouseButtonDown(MouseButton.Left) || this.IsMouseButtonDown(MouseButton.Right))
				{
					this.Press = new Vector2?(value);
				}
				if (this.IsMouseButtonDownOnce(MouseButton.Left) || this.IsMouseButtonDownOnce(MouseButton.Right))
				{
					this.Tap = new Vector2?(value);
					this.m_mouseDownPoint = new Vector2?(value);
					this.m_mouseDownButton = ((!this.IsMouseButtonDownOnce(MouseButton.Left)) ? MouseButton.Right : MouseButton.Left);
					this.m_mouseDragTime = Time.FrameStartTime;
				}
				if (!this.IsMouseButtonDown(MouseButton.Left) && this.m_mouseDownPoint != null && this.m_mouseDownButton == MouseButton.Left)
				{
					if (this.IsKeyDown(Key.Shift))
					{
						this.SpecialClick = new Segment2?(new Segment2(this.m_mouseDownPoint.Value, value));
					}
					else
					{
						this.Click = new Segment2?(new Segment2(this.m_mouseDownPoint.Value, value));
					}
				}
				if (!this.IsMouseButtonDown(MouseButton.Right) && this.m_mouseDownPoint != null && this.m_mouseDownButton == MouseButton.Right)
				{
					this.SpecialClick = new Segment2?(new Segment2(this.m_mouseDownPoint.Value, value));
				}
				if (this.MouseWheelMovement != 0)
				{
					this.Scroll = new Vector3?(new Vector3(value, (float)this.MouseWheelMovement / 120f));
				}
				if (this.m_mouseHoldInProgress && this.m_mouseDownPoint != null)
				{
					this.Hold = new Vector2?(this.m_mouseDownPoint.Value);
					this.HoldTime = (float)(Time.FrameStartTime - this.m_mouseDragTime);
				}
				if (this.m_mouseDragInProgress)
				{
					this.Drag = new Vector2?(value);
				}
				else if ((this.IsMouseButtonDown(MouseButton.Left) || this.IsMouseButtonDown(MouseButton.Right)) && this.m_mouseDownPoint != null)
				{
					if (Vector2.Distance(this.m_mouseDownPoint.Value, value) > SettingsManager.MinimumDragDistance * this.Widget.GlobalScale)
					{
						this.m_mouseDragInProgress = true;
						this.DragMode = ((!this.IsMouseButtonDown(MouseButton.Left)) ? DragMode.SingleItem : DragMode.AllItems);
						this.Drag = new Vector2?(this.m_mouseDownPoint.Value);
					}
					else if (Time.FrameStartTime - this.m_mouseDragTime > (double)SettingsManager.MinimumHoldDuration)
					{
						this.m_mouseHoldInProgress = true;
					}
				}
			}
			if (!this.IsMouseButtonDown(MouseButton.Left) && !this.IsMouseButtonDown(MouseButton.Right))
			{
				this.m_mouseDragInProgress = false;
				this.m_mouseHoldInProgress = false;
				this.m_mouseDownPoint = null;
			}
			if (this.m_useSoftMouseCursor && this.IsMouseCursorVisible)
			{
				this.MousePosition = new Vector2?((this.MousePosition ?? Vector2.Zero) + new Vector2(this.MouseMovement));
			}
		}

		// Token: 0x060023D3 RID: 9171 RVA: 0x0013C1AC File Offset: 0x0013A3AC
		public void UpdateInputFromGamepads()
		{
			if (this.IsPadButtonDownRepeat(GamePadButton.DPadLeft))
			{
				this.Left = true;
			}
			if (this.IsPadButtonDownRepeat(GamePadButton.DPadRight))
			{
				this.Right = true;
			}
			if (this.IsPadButtonDownRepeat(GamePadButton.DPadUp))
			{
				this.Up = true;
			}
			if (this.IsPadButtonDownRepeat(GamePadButton.DPadDown))
			{
				this.Down = true;
			}
			if (this.IsPadCursorVisible)
			{
				if (this.IsPadButtonDownRepeat(GamePadButton.DPadUp))
				{
					this.Scroll = new Vector3?(new Vector3(this.PadCursorPosition, 1f));
				}
				if (this.IsPadButtonDownRepeat(GamePadButton.DPadDown))
				{
					this.Scroll = new Vector3?(new Vector3(this.PadCursorPosition, -1f));
				}
				if (this.IsPadButtonDown(GamePadButton.A))
				{
					this.Press = new Vector2?(this.PadCursorPosition);
				}
				if (this.IsPadButtonDownOnce(GamePadButton.A))
				{
					this.Ok = true;
					this.Tap = new Vector2?(this.PadCursorPosition);
					this.m_padDownPoint = new Vector2?(this.PadCursorPosition);
					this.m_padDragTime = Time.FrameStartTime;
				}
				if (!this.IsPadButtonDown(GamePadButton.A) && this.m_padDownPoint != null)
				{
					if (this.GetPadTriggerPosition(GamePadTrigger.Left, 0f) > 0.5f)
					{
						this.SpecialClick = new Segment2?(new Segment2(this.m_padDownPoint.Value, this.PadCursorPosition));
					}
					else
					{
						this.Click = new Segment2?(new Segment2(this.m_padDownPoint.Value, this.PadCursorPosition));
					}
				}
			}
			if (this.IsPadButtonDownOnce(GamePadButton.A) || this.IsPadButtonDownOnce(GamePadButton.B) || this.IsPadButtonDownOnce(GamePadButton.X) || this.IsPadButtonDownOnce(GamePadButton.Y))
			{
				this.Any = true;
			}
			if (!this.IsPadButtonDown(GamePadButton.A))
			{
				this.m_padDragInProgress = false;
				this.m_padDownPoint = null;
			}
			if (this.IsPadButtonDownOnce(GamePadButton.B))
			{
				this.Cancel = true;
			}
			if (this.IsPadButtonDownOnce(GamePadButton.Back))
			{
				this.Back = true;
			}
			if (this.m_padDragInProgress)
			{
				this.Drag = new Vector2?(this.PadCursorPosition);
			}
			else if (this.IsPadButtonDown(GamePadButton.A) && this.m_padDownPoint != null)
			{
				if (Vector2.Distance(this.m_padDownPoint.Value, this.PadCursorPosition) > SettingsManager.MinimumDragDistance * this.Widget.GlobalScale)
				{
					this.m_padDragInProgress = true;
					this.Drag = new Vector2?(this.m_padDownPoint.Value);
					this.DragMode = DragMode.AllItems;
				}
				else if (Time.FrameStartTime - this.m_padDragTime > (double)SettingsManager.MinimumHoldDuration)
				{
					this.Hold = new Vector2?(this.m_padDownPoint.Value);
					this.HoldTime = (float)(Time.FrameStartTime - this.m_padDragTime);
				}
			}
			if (this.IsPadCursorVisible)
			{
				Vector2 v = Vector2.Transform(this.PadCursorPosition, this.Widget.InvertedGlobalTransform);
				Vector2 padStickPosition = this.GetPadStickPosition(GamePadStick.Left, SettingsManager.GamepadDeadZone);
				Vector2 v2 = new Vector2(padStickPosition.X, 0f - padStickPosition.Y);
				v2 = 1200f * SettingsManager.GamepadCursorSpeed * v2.LengthSquared() * Vector2.Normalize(v2) * Time.FrameDuration;
				v += v2;
				this.PadCursorPosition = Vector2.Transform(v, this.Widget.GlobalTransform);
			}
		}

		// Token: 0x060023D4 RID: 9172 RVA: 0x0013C4D4 File Offset: 0x0013A6D4
		public void UpdateInputFromTouch()
		{
			foreach (TouchLocation touchLocation in this.TouchLocations)
			{
				if (touchLocation.State == TouchLocationState.Pressed)
				{
					if (this.Widget.HitTest(touchLocation.Position))
					{
						this.Any = true;
						this.Tap = new Vector2?(touchLocation.Position);
						this.Press = new Vector2?(touchLocation.Position);
						this.m_touchStartPoint = touchLocation.Position;
						this.m_touchId = new int?(touchLocation.Id);
						this.m_touchCleared = false;
						this.m_touchStartTime = Time.FrameStartTime;
						this.m_touchDragInProgress = false;
						this.m_touchHoldInProgress = false;
					}
				}
				else if (touchLocation.State == TouchLocationState.Moved)
				{
					int? touchId = this.m_touchId;
					int id = touchLocation.Id;
					if (touchId.GetValueOrDefault() == id & touchId != null)
					{
						this.Press = new Vector2?(touchLocation.Position);
						if (!this.m_touchCleared)
						{
							if (this.m_touchDragInProgress)
							{
								this.Drag = new Vector2?(touchLocation.Position);
							}
							else if (Vector2.Distance(touchLocation.Position, this.m_touchStartPoint) > SettingsManager.MinimumDragDistance * this.Widget.GlobalScale)
							{
								this.m_touchDragInProgress = true;
								this.Drag = new Vector2?(this.m_touchStartPoint);
							}
							if (!this.m_touchDragInProgress)
							{
								if (this.m_touchHoldInProgress)
								{
									this.Hold = new Vector2?(this.m_touchStartPoint);
									this.HoldTime = (float)(Time.FrameStartTime - this.m_touchStartTime);
								}
								else if (Time.FrameStartTime - this.m_touchStartTime > (double)SettingsManager.MinimumHoldDuration)
								{
									this.m_touchHoldInProgress = true;
								}
							}
						}
					}
				}
				else if (touchLocation.State == TouchLocationState.Released)
				{
					int? touchId = this.m_touchId;
					int id = touchLocation.Id;
					if (touchId.GetValueOrDefault() == id & touchId != null)
					{
						if (!this.m_touchCleared)
						{
							this.Click = new Segment2?(new Segment2(this.m_touchStartPoint, touchLocation.Position));
						}
						this.m_touchId = null;
						this.m_touchCleared = false;
						this.m_touchDragInProgress = false;
						this.m_touchHoldInProgress = false;
					}
				}
			}
		}

		// Token: 0x060023D5 RID: 9173 RVA: 0x0013C734 File Offset: 0x0013A934
		public void UpdateInputFromVrControllers()
		{
			this.VrCursorPosition = null;
			if (this.VrQuadMatrix != null)
			{
				Matrix value = this.VrQuadMatrix.Value;
				Matrix controllerMatrix = VrManager.GetControllerMatrix(VrController.Right);
				Plane plane = new Plane(value.Translation, value.Translation + value.Right, value.Translation + value.Up);
				Ray3 ray = new Ray3(controllerMatrix.Translation, controllerMatrix.Forward);
				float? num = ray.Intersection(plane);
				if (num != null)
				{
					Vector3 v = ray.Position + num.Value * ray.Direction - value.Translation;
					float x = Vector3.Dot(v, Vector3.Normalize(value.Right)) / value.Right.Length() * this.Widget.ActualSize.X;
					float y = (1f - Vector3.Dot(v, Vector3.Normalize(value.Up)) / value.Up.Length()) * this.Widget.ActualSize.Y;
					this.VrCursorPosition = new Vector2?(Vector2.Transform(new Vector2(x, y), this.Widget.GlobalTransform));
				}
			}
			if (this.IsVrButtonDownOnce(VrController.Left, VrControllerButton.TouchpadLeft))
			{
				this.Left = true;
			}
			if (this.IsVrButtonDownOnce(VrController.Left, VrControllerButton.TouchpadRight))
			{
				this.Right = true;
			}
			if (this.IsVrButtonDownOnce(VrController.Left, VrControllerButton.TouchpadUp))
			{
				this.Up = true;
			}
			if (this.IsVrButtonDownOnce(VrController.Left, VrControllerButton.TouchpadDown))
			{
				this.Down = true;
			}
			if (this.IsVrButtonDownOnce(VrController.Right, VrControllerButton.TouchpadLeft))
			{
				this.Left = true;
			}
			if (this.IsVrButtonDownOnce(VrController.Right, VrControllerButton.TouchpadRight))
			{
				this.Right = true;
			}
			if (this.IsVrButtonDownOnce(VrController.Right, VrControllerButton.TouchpadUp))
			{
				this.Up = true;
			}
			if (this.IsVrButtonDownOnce(VrController.Right, VrControllerButton.TouchpadDown))
			{
				this.Down = true;
			}
			if (this.IsVrButtonDownOnce(VrController.Right, VrControllerButton.Grip))
			{
				this.Back = true;
				this.Cancel = true;
			}
			if (this.IsVrButtonDownOnce(VrController.Left, VrControllerButton.Touchpad) || this.IsVrButtonDownOnce(VrController.Left, VrControllerButton.Trigger) || this.IsVrButtonDownOnce(VrController.Right, VrControllerButton.Touchpad) || this.IsVrButtonDownOnce(VrController.Right, VrControllerButton.Trigger))
			{
				this.Any = true;
			}
			if (this.IsVrCursorVisible && this.VrCursorPosition != null)
			{
				if (this.IsVrButtonDownOnce(VrController.Right, VrControllerButton.TouchpadUp))
				{
					this.Scroll = new Vector3?(new Vector3(this.VrCursorPosition.Value, 1f));
				}
				if (this.IsVrButtonDownOnce(VrController.Right, VrControllerButton.TouchpadDown))
				{
					this.Scroll = new Vector3?(new Vector3(this.VrCursorPosition.Value, -1f));
				}
				if (this.IsVrButtonDown(VrController.Right, VrControllerButton.Trigger))
				{
					this.Press = new Vector2?(this.VrCursorPosition.Value);
				}
				if (this.IsVrButtonDownOnce(VrController.Right, VrControllerButton.Trigger))
				{
					this.Ok = true;
					this.Tap = new Vector2?(this.VrCursorPosition.Value);
					this.m_vrDownPoint = new Vector2?(this.VrCursorPosition.Value);
					this.m_vrDragTime = Time.FrameStartTime;
				}
				if (!this.IsVrButtonDown(VrController.Right, VrControllerButton.Trigger) && this.m_vrDownPoint != null)
				{
					if (this.GetVrTriggerPosition(VrController.Left, 0f) > 0.5f)
					{
						this.SpecialClick = new Segment2?(new Segment2(this.m_vrDownPoint.Value, this.VrCursorPosition.Value));
					}
					else
					{
						this.Click = new Segment2?(new Segment2(this.m_vrDownPoint.Value, this.VrCursorPosition.Value));
					}
				}
			}
			if (!this.IsVrButtonDown(VrController.Right, VrControllerButton.Trigger))
			{
				this.m_vrDragInProgress = false;
				this.m_vrDownPoint = null;
			}
			if (this.m_vrDragInProgress && this.VrCursorPosition != null)
			{
				this.Drag = this.VrCursorPosition;
				return;
			}
			if (this.IsVrButtonDown(VrController.Right, VrControllerButton.Trigger) && this.m_vrDownPoint != null)
			{
				if (Vector2.Distance(this.m_vrDownPoint.Value, this.VrCursorPosition.Value) > SettingsManager.MinimumDragDistance * this.Widget.GlobalScale)
				{
					this.m_vrDragInProgress = true;
					this.Drag = new Vector2?(this.m_vrDownPoint.Value);
					this.DragMode = DragMode.AllItems;
					return;
				}
				if (Time.FrameStartTime - this.m_vrDragTime > (double)SettingsManager.MinimumHoldDuration)
				{
					this.Hold = new Vector2?(this.m_vrDownPoint.Value);
					this.HoldTime = (float)(Time.FrameStartTime - this.m_vrDragTime);
				}
			}
		}

		// Token: 0x0400187A RID: 6266
		public bool m_isCleared;

		// Token: 0x0400187B RID: 6267
		public Widget m_widget;

		// Token: 0x0400187C RID: 6268
		public Vector2 m_softMouseCursorPosition;

		// Token: 0x0400187D RID: 6269
		public Vector2? m_mouseDownPoint;

		// Token: 0x0400187E RID: 6270
		public MouseButton m_mouseDownButton;

		// Token: 0x0400187F RID: 6271
		public double m_mouseDragTime;

		// Token: 0x04001880 RID: 6272
		public bool m_mouseDragInProgress;

		// Token: 0x04001881 RID: 6273
		public bool m_mouseHoldInProgress;

		// Token: 0x04001882 RID: 6274
		public bool m_isMouseCursorVisible = true;

		// Token: 0x04001883 RID: 6275
		public bool m_useSoftMouseCursor;

		// Token: 0x04001884 RID: 6276
		public int? m_touchId;

		// Token: 0x04001885 RID: 6277
		public bool m_touchCleared;

		// Token: 0x04001886 RID: 6278
		public Vector2 m_touchStartPoint;

		// Token: 0x04001887 RID: 6279
		public double m_touchStartTime;

		// Token: 0x04001888 RID: 6280
		public bool m_touchDragInProgress;

		// Token: 0x04001889 RID: 6281
		public bool m_touchHoldInProgress;

		// Token: 0x0400188A RID: 6282
		public Vector2 m_padCursorPosition;

		// Token: 0x0400188B RID: 6283
		public Vector2? m_padDownPoint;

		// Token: 0x0400188C RID: 6284
		public double m_padDragTime;

		// Token: 0x0400188D RID: 6285
		public bool m_padDragInProgress;

		// Token: 0x0400188E RID: 6286
		public bool m_isPadCursorVisible = true;

		// Token: 0x0400188F RID: 6287
		public Vector2? m_vrDownPoint;

		// Token: 0x04001890 RID: 6288
		public double m_vrDragTime;

		// Token: 0x04001891 RID: 6289
		public bool m_vrDragInProgress;

		// Token: 0x04001892 RID: 6290
		public bool m_isVrCursorVisible = true;
	}
}
