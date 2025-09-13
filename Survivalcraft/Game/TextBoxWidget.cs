using System;
using Engine;
using Engine.Graphics;
using Engine.Input;
using Engine.Media;

namespace Game
{
	// Token: 0x020003FC RID: 1020
	public class TextBoxWidget : Widget
	{
		// Token: 0x17000558 RID: 1368
		// (get) Token: 0x060022C8 RID: 8904 RVA: 0x001375E7 File Offset: 0x001357E7
		// (set) Token: 0x060022C9 RID: 8905 RVA: 0x00137607 File Offset: 0x00135807
		public Vector2 Size
		{
			get
			{
				if (this.m_size == null)
				{
					return Vector2.Zero;
				}
				return this.m_size.Value;
			}
			set
			{
				this.m_size = new Vector2?(value);
			}
		}

		// Token: 0x17000559 RID: 1369
		// (get) Token: 0x060022CA RID: 8906 RVA: 0x00137615 File Offset: 0x00135815
		// (set) Token: 0x060022CB RID: 8907 RVA: 0x0013761D File Offset: 0x0013581D
		public new string Title { get; set; }

		// Token: 0x1700055A RID: 1370
		// (get) Token: 0x060022CC RID: 8908 RVA: 0x00137626 File Offset: 0x00135826
		// (set) Token: 0x060022CD RID: 8909 RVA: 0x0013762E File Offset: 0x0013582E
		public string Description { get; set; }

		// Token: 0x1700055B RID: 1371
		// (get) Token: 0x060022CE RID: 8910 RVA: 0x00137637 File Offset: 0x00135837
		// (set) Token: 0x060022CF RID: 8911 RVA: 0x00137640 File Offset: 0x00135840
		public string Text
		{
			get
			{
				return this.m_text;
			}
			set
			{
				string text = (value.Length > this.MaximumLength) ? value.Substring(0, this.MaximumLength) : value;
				if (text != this.m_text)
				{
					this.m_text = text;
					this.CaretPosition = this.CaretPosition;
					Action<TextBoxWidget> textChanged = this.TextChanged;
					if (textChanged == null)
					{
						return;
					}
					textChanged(this);
				}
			}
		}

		// Token: 0x1700055C RID: 1372
		// (get) Token: 0x060022D0 RID: 8912 RVA: 0x0013769E File Offset: 0x0013589E
		// (set) Token: 0x060022D1 RID: 8913 RVA: 0x001376A6 File Offset: 0x001358A6
		public int MaximumLength
		{
			get
			{
				return this.m_maximumLength;
			}
			set
			{
				this.m_maximumLength = MathUtils.Max(value, 0);
				if (this.Text.Length > this.m_maximumLength)
				{
					this.Text = this.Text.Substring(0, this.m_maximumLength);
				}
			}
		}

		// Token: 0x1700055D RID: 1373
		// (get) Token: 0x060022D2 RID: 8914 RVA: 0x001376E0 File Offset: 0x001358E0
		// (set) Token: 0x060022D3 RID: 8915 RVA: 0x001376E8 File Offset: 0x001358E8
		public bool OverwriteMode { get; set; }

		// Token: 0x1700055E RID: 1374
		// (get) Token: 0x060022D4 RID: 8916 RVA: 0x001376F1 File Offset: 0x001358F1
		// (set) Token: 0x060022D5 RID: 8917 RVA: 0x001376FC File Offset: 0x001358FC
		public bool HasFocus
		{
			get
			{
				return this.m_hasFocus;
			}
			set
			{
				if (value != this.m_hasFocus)
				{
					this.m_hasFocus = value;
					if (value)
					{
						if (this.m_hasFocus && this.Text == string.Empty)
						{
							KeyboardInput.GetInput();
						}
						this.CaretPosition = this.m_text.Length;
						Keyboard.ShowKeyboard(this.Title, this.Description, this.Text, false, delegate(string text)
						{
							this.Text = text;
						}, null);
						return;
					}
					Action<TextBoxWidget> focusLost = this.FocusLost;
					if (focusLost == null)
					{
						return;
					}
					focusLost(this);
				}
			}
		}

		// Token: 0x1700055F RID: 1375
		// (get) Token: 0x060022D6 RID: 8918 RVA: 0x00137784 File Offset: 0x00135984
		// (set) Token: 0x060022D7 RID: 8919 RVA: 0x0013778C File Offset: 0x0013598C
		public BitmapFont Font
		{
			get
			{
				return this.m_font;
			}
			set
			{
				this.m_font = value;
			}
		}

		// Token: 0x17000560 RID: 1376
		// (get) Token: 0x060022D8 RID: 8920 RVA: 0x00137795 File Offset: 0x00135995
		// (set) Token: 0x060022D9 RID: 8921 RVA: 0x0013779D File Offset: 0x0013599D
		public float FontScale { get; set; }

		// Token: 0x17000561 RID: 1377
		// (get) Token: 0x060022DA RID: 8922 RVA: 0x001377A6 File Offset: 0x001359A6
		// (set) Token: 0x060022DB RID: 8923 RVA: 0x001377AE File Offset: 0x001359AE
		public Vector2 FontSpacing { get; set; }

		// Token: 0x17000562 RID: 1378
		// (get) Token: 0x060022DC RID: 8924 RVA: 0x001377B7 File Offset: 0x001359B7
		// (set) Token: 0x060022DD RID: 8925 RVA: 0x001377BF File Offset: 0x001359BF
		public Color Color { get; set; }

		// Token: 0x17000563 RID: 1379
		// (get) Token: 0x060022DE RID: 8926 RVA: 0x001377C8 File Offset: 0x001359C8
		// (set) Token: 0x060022DF RID: 8927 RVA: 0x001377D0 File Offset: 0x001359D0
		public bool HideText { get; set; }

		// Token: 0x17000564 RID: 1380
		// (get) Token: 0x060022E0 RID: 8928 RVA: 0x001377D9 File Offset: 0x001359D9
		// (set) Token: 0x060022E1 RID: 8929 RVA: 0x001377E1 File Offset: 0x001359E1
		public bool TextureLinearFilter { get; set; }

		// Token: 0x17000565 RID: 1381
		// (get) Token: 0x060022E2 RID: 8930 RVA: 0x001377EA File Offset: 0x001359EA
		// (set) Token: 0x060022E3 RID: 8931 RVA: 0x001377F2 File Offset: 0x001359F2
		public int CaretPosition
		{
			get
			{
				return this.m_caretPosition;
			}
			set
			{
				this.m_caretPosition = MathUtils.Clamp(value, 0, this.Text.Length);
				this.m_focusStartTime = Time.RealTime;
			}
		}

		// Token: 0x14000027 RID: 39
		// (add) Token: 0x060022E4 RID: 8932 RVA: 0x00137818 File Offset: 0x00135A18
		// (remove) Token: 0x060022E5 RID: 8933 RVA: 0x00137850 File Offset: 0x00135A50
		public event Action<TextBoxWidget> TextChanged;

		// Token: 0x14000028 RID: 40
		// (add) Token: 0x060022E6 RID: 8934 RVA: 0x00137888 File Offset: 0x00135A88
		// (remove) Token: 0x060022E7 RID: 8935 RVA: 0x001378C0 File Offset: 0x00135AC0
		public event Action<TextBoxWidget> Enter;

		// Token: 0x14000029 RID: 41
		// (add) Token: 0x060022E8 RID: 8936 RVA: 0x001378F8 File Offset: 0x00135AF8
		// (remove) Token: 0x060022E9 RID: 8937 RVA: 0x00137930 File Offset: 0x00135B30
		public event Action<TextBoxWidget> Escape;

		// Token: 0x1400002A RID: 42
		// (add) Token: 0x060022EA RID: 8938 RVA: 0x00137968 File Offset: 0x00135B68
		// (remove) Token: 0x060022EB RID: 8939 RVA: 0x001379A0 File Offset: 0x00135BA0
		public event Action<TextBoxWidget> FocusLost;

		// Token: 0x060022EC RID: 8940 RVA: 0x001379D8 File Offset: 0x00135BD8
		public TextBoxWidget()
		{
			base.ClampToBounds = true;
			this.Color = Color.White;
			this.TextureLinearFilter = true;
			this.Font = ContentManager.Get<BitmapFont>("Fonts/Pericles", null);
			this.FontScale = 1f;
			this.Title = string.Empty;
			this.Description = string.Empty;
			this.JustOpened = true;
		}

		// Token: 0x060022ED RID: 8941 RVA: 0x00137A54 File Offset: 0x00135C54
		public override void Update()
		{
			if (this.HasFocus)
			{
				if (KeyboardInput.DeletePressed && this.CaretPosition != 0)
				{
					int num2 = this.CaretPosition;
					this.CaretPosition = num2 - 1;
					this.CaretPosition = Math.Max(0, this.CaretPosition);
					if (this.Text.Length > 0)
					{
						if (this.DeleteOneText != null)
						{
							this.Text = this.DeleteOneText(this.CaretPosition, this.Text);
						}
						else
						{
							this.Text = this.Text.Remove(this.CaretPosition, 1);
						}
					}
					float num = this.Font.CalculateCharacterPosition(this.Text, 0, new Vector2(this.FontScale), this.FontSpacing);
					this.m_scroll = num - base.ActualSize.X;
					this.m_scroll = MathUtils.Max(0f, this.m_scroll);
				}
				string inputString = KeyboardInput.GetInput();
				if (this.JustOpened)
				{
					inputString = string.Empty;
					this.JustOpened = false;
				}
				if (!string.IsNullOrEmpty(inputString))
				{
					this.EnterText(inputString);
				}
			}
			if (base.Input.Click != null)
			{
				this.HasFocus = (base.HitTestGlobal(base.Input.Click.Value.Start, null) == this && base.HitTestGlobal(base.Input.Click.Value.End, null) == this);
			}
			if (this.HasFocus)
			{
				if (base.Input.IsKeyDown(Key.Control))
				{
					if (base.Input.IsKeyDownOnce(Key.V))
					{
						this.Text += ClipboardManager.ClipboardString;
					}
					else if (base.Input.IsKeyDownOnce(Key.C))
					{
						ClipboardManager.ClipboardString = this.Text;
					}
					else if (base.Input.IsKeyDownOnce(Key.X))
					{
						ClipboardManager.ClipboardString = this.Text;
						this.Text = string.Empty;
					}
				}
				if (base.Input.IsKeyDownOnce(Key.Tab))
				{
					this.MoveNext(ScreensManager.CurrentScreen.Children);
				}
				if (base.Input.IsKeyDownRepeat(Key.LeftArrow))
				{
					int x = 0;
					int num2 = this.CaretPosition - 1;
					this.CaretPosition = num2;
					this.CaretPosition = MathUtils.Max(x, num2);
					if (this.MoveCursor != null)
					{
						this.MoveCursor(this.CaretPosition, this.Text);
					}
				}
				if (base.Input.IsKeyDownRepeat(Key.RightArrow))
				{
					int length = this.Text.Length;
					int num2 = this.CaretPosition + 1;
					this.CaretPosition = num2;
					this.CaretPosition = MathUtils.Min(length, num2);
					if (this.MoveCursor != null)
					{
						this.MoveCursor(this.CaretPosition, this.Text);
					}
				}
				if (base.Input.IsKeyDownRepeat(Key.UpArrow))
				{
					this.CaretPosition = 0;
				}
				if (base.Input.IsKeyDownRepeat(Key.DownArrow))
				{
					this.CaretPosition = this.Text.Length;
				}
				if (base.Input.IsKeyDownRepeat(Key.Enter))
				{
					Action<TextBoxWidget> enter = this.Enter;
					if (enter != null)
					{
						enter(this);
					}
				}
				if (base.Input.IsKeyDownRepeat(Key.Escape))
				{
					Action<TextBoxWidget> escape = this.Escape;
					if (escape == null)
					{
						return;
					}
					escape(this);
				}
			}
		}

		// Token: 0x060022EE RID: 8942 RVA: 0x00137D80 File Offset: 0x00135F80
		public void MoveNext(WidgetsList widgets)
		{
			foreach (Widget widget in widgets)
			{
				if (widget is TextBoxWidget)
				{
					if (!this.MoveNextFlag && widget == this)
					{
						this.MoveNextFlag = true;
					}
					else if (this.MoveNextFlag)
					{
						TextBoxWidget textBox = widget as TextBoxWidget;
						textBox.HasFocus = true;
						this.HasFocus = false;
						this.MoveNextFlag = false;
					}
				}
				if (widget is ContainerWidget)
				{
					ContainerWidget container = widget as ContainerWidget;
					this.MoveNext(container.Children);
				}
			}
		}

		// Token: 0x060022EF RID: 8943 RVA: 0x00137E24 File Offset: 0x00136024
		public override void MeasureOverride(Vector2 parentAvailableSize)
		{
			base.IsDrawRequired = true;
			if (this.m_size != null)
			{
				base.DesiredSize = this.m_size.Value;
				return;
			}
			if (this.Text.Length == 0)
			{
				base.DesiredSize = this.Font.MeasureText(" ", new Vector2(this.FontScale), this.FontSpacing);
			}
			else
			{
				base.DesiredSize = this.Font.MeasureText(this.Text, new Vector2(this.FontScale), this.FontSpacing);
			}
			base.DesiredSize += new Vector2(1f * this.FontScale * this.Font.Scale, 0f);
		}

		// Token: 0x060022F0 RID: 8944 RVA: 0x00137EE8 File Offset: 0x001360E8
		public override void Draw(Widget.DrawContext dc)
		{
			Color color = this.Color * base.GlobalColorTransform;
			if (!string.IsNullOrEmpty(this.m_text) && !this.HideText)
			{
				Vector2 position = new Vector2(0f - this.m_scroll, base.ActualSize.Y / 2f);
				SamplerState samplerState = this.TextureLinearFilter ? SamplerState.LinearClamp : SamplerState.PointClamp;
				FontBatch2D fontBatch2D = dc.PrimitivesRenderer2D.FontBatch(this.Font, 1, DepthStencilState.None, null, null, samplerState);
				int count = fontBatch2D.TriangleVertices.Count;
				fontBatch2D.QueueText(this.Text, position, 0f, color, TextAnchor.VerticalCenter, new Vector2(this.FontScale), this.FontSpacing, 0f);
				fontBatch2D.TransformTriangles(base.GlobalTransform, count, -1);
			}
			if (!this.m_hasFocus || MathUtils.Remainder(Time.RealTime - this.m_focusStartTime, 0.5) >= 0.25)
			{
				return;
			}
			float num;
			if (this.CalculateCharacterPosition != null)
			{
				num = this.CalculateCharacterPosition(this.Text, this.CaretPosition, this.FontScale, this.FontSpacing);
			}
			else
			{
				num = this.Font.CalculateCharacterPosition(this.Text, this.CaretPosition, new Vector2(this.FontScale), this.FontSpacing);
			}
			Vector2 v = new Vector2(0f, base.ActualSize.Y / 2f) + new Vector2(num - this.m_scroll, 0f);
			if (this.m_hasFocus)
			{
				if (v.X < 0f)
				{
					this.m_scroll = MathUtils.Max(this.m_scroll + v.X, 0f);
				}
				if (v.X > base.ActualSize.X)
				{
					this.m_scroll += v.X - base.ActualSize.X + 1f;
				}
			}
			FlatBatch2D flatBatch2D = dc.PrimitivesRenderer2D.FlatBatch(1, DepthStencilState.None, null, null);
			int count2 = flatBatch2D.TriangleVertices.Count;
			flatBatch2D.QueueQuad(v - new Vector2(0f, this.Font.GlyphHeight / 2f * this.FontScale * this.Font.Scale), v + new Vector2(1f, this.Font.GlyphHeight / 2f * this.FontScale * this.Font.Scale), 0f, color);
			flatBatch2D.TransformTriangles(base.GlobalTransform, count2, -1);
		}

		// Token: 0x060022F1 RID: 8945 RVA: 0x0013818C File Offset: 0x0013638C
		public void EnterText(string s)
		{
			if (this.OverwriteMode)
			{
				if (this.CaretPosition + s.Length <= this.MaximumLength)
				{
					if (this.CaretPosition < this.m_text.Length)
					{
						string text = this.Text;
						text = text.Remove(this.CaretPosition, s.Length);
						string text2 = this.Text = text.Insert(this.CaretPosition, s);
					}
					else
					{
						this.Text = this.m_text + s;
					}
					this.CaretPosition += s.Length;
					return;
				}
			}
			else if (this.m_text.Length + s.Length <= this.MaximumLength)
			{
				if (this.CaretPosition < this.m_text.Length)
				{
					this.Text = this.Text.Insert(this.CaretPosition, s);
				}
				else
				{
					this.Text = this.m_text + s;
				}
				this.CaretPosition += s.Length;
			}
		}

		// Token: 0x04001801 RID: 6145
		public BitmapFont m_font;

		// Token: 0x04001802 RID: 6146
		public string m_text = string.Empty;

		// Token: 0x04001803 RID: 6147
		public int m_maximumLength = 512;

		// Token: 0x04001804 RID: 6148
		public bool m_hasFocus;

		// Token: 0x04001805 RID: 6149
		public int m_caretPosition;

		// Token: 0x04001806 RID: 6150
		public double m_focusStartTime;

		// Token: 0x04001807 RID: 6151
		public float m_scroll;

		// Token: 0x04001808 RID: 6152
		public Vector2? m_size;

		// Token: 0x04001815 RID: 6165
		public Func<string, int, float, Vector2, float> CalculateCharacterPosition;

		// Token: 0x04001816 RID: 6166
		public Func<int, string, string> DeleteOneText;

		// Token: 0x04001817 RID: 6167
		public Action<int, string> MoveCursor;

		// Token: 0x04001818 RID: 6168
		public bool MoveNextFlag;

		// Token: 0x04001819 RID: 6169
		public bool JustOpened;
	}
}
