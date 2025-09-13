using System;
using System.Xml.Linq;
using Engine;
using Engine.Media;

namespace Game
{
	// Token: 0x020003F7 RID: 1015
	public class SliderWidget : CanvasWidget
	{
		// Token: 0x1700053E RID: 1342
		// (get) Token: 0x06002279 RID: 8825 RVA: 0x00136058 File Offset: 0x00134258
		// (set) Token: 0x0600227A RID: 8826 RVA: 0x00136065 File Offset: 0x00134265
		public Color TextColor
		{
			get
			{
				return this.m_labelWidget.Color;
			}
			set
			{
				this.m_labelWidget.Color = value;
			}
		}

		// Token: 0x1700053F RID: 1343
		// (get) Token: 0x0600227B RID: 8827 RVA: 0x00136073 File Offset: 0x00134273
		// (set) Token: 0x0600227C RID: 8828 RVA: 0x0013607B File Offset: 0x0013427B
		public bool IsSliding { get; set; }

		// Token: 0x17000540 RID: 1344
		// (get) Token: 0x0600227D RID: 8829 RVA: 0x00136084 File Offset: 0x00134284
		// (set) Token: 0x0600227E RID: 8830 RVA: 0x0013608C File Offset: 0x0013428C
		public LayoutDirection LayoutDirection { get; set; }

		// Token: 0x17000541 RID: 1345
		// (get) Token: 0x0600227F RID: 8831 RVA: 0x00136095 File Offset: 0x00134295
		// (set) Token: 0x06002280 RID: 8832 RVA: 0x001360A0 File Offset: 0x001342A0
		public float MinValue
		{
			get
			{
				return this.m_minValue;
			}
			set
			{
				if (value != this.m_minValue)
				{
					this.m_minValue = value;
					this.MaxValue = MathUtils.Max(this.MinValue, this.MaxValue);
					this.Value = MathUtils.Clamp(this.Value, this.MinValue, this.MaxValue);
				}
			}
		}

		// Token: 0x17000542 RID: 1346
		// (get) Token: 0x06002281 RID: 8833 RVA: 0x001360F1 File Offset: 0x001342F1
		// (set) Token: 0x06002282 RID: 8834 RVA: 0x001360FC File Offset: 0x001342FC
		public float MaxValue
		{
			get
			{
				return this.m_maxValue;
			}
			set
			{
				if (value != this.m_maxValue)
				{
					this.m_maxValue = value;
					this.MinValue = MathUtils.Min(this.MinValue, this.MaxValue);
					this.Value = MathUtils.Clamp(this.Value, this.MinValue, this.MaxValue);
				}
			}
		}

		// Token: 0x17000543 RID: 1347
		// (get) Token: 0x06002283 RID: 8835 RVA: 0x0013614D File Offset: 0x0013434D
		// (set) Token: 0x06002284 RID: 8836 RVA: 0x00136158 File Offset: 0x00134358
		public float Value
		{
			get
			{
				return this.m_value;
			}
			set
			{
				this.m_value = ((this.m_granularity > 0f) ? (MathUtils.Round(MathUtils.Clamp(value, this.MinValue, this.MaxValue) / this.m_granularity) * this.m_granularity) : MathUtils.Clamp(value, this.MinValue, this.MaxValue));
			}
		}

		// Token: 0x17000544 RID: 1348
		// (get) Token: 0x06002285 RID: 8837 RVA: 0x001361B1 File Offset: 0x001343B1
		// (set) Token: 0x06002286 RID: 8838 RVA: 0x001361B9 File Offset: 0x001343B9
		public float Granularity
		{
			get
			{
				return this.m_granularity;
			}
			set
			{
				this.m_granularity = MathUtils.Max(value, 0f);
			}
		}

		// Token: 0x17000545 RID: 1349
		// (get) Token: 0x06002287 RID: 8839 RVA: 0x001361CC File Offset: 0x001343CC
		// (set) Token: 0x06002288 RID: 8840 RVA: 0x001361D9 File Offset: 0x001343D9
		public string Text
		{
			get
			{
				return this.m_labelWidget.Text;
			}
			set
			{
				this.m_labelWidget.Text = value;
			}
		}

		// Token: 0x17000546 RID: 1350
		// (get) Token: 0x06002289 RID: 8841 RVA: 0x001361E7 File Offset: 0x001343E7
		// (set) Token: 0x0600228A RID: 8842 RVA: 0x001361F4 File Offset: 0x001343F4
		public BitmapFont Font
		{
			get
			{
				return this.m_labelWidget.Font;
			}
			set
			{
				this.m_labelWidget.Font = value;
			}
		}

		// Token: 0x17000547 RID: 1351
		// (get) Token: 0x0600228B RID: 8843 RVA: 0x00136202 File Offset: 0x00134402
		// (set) Token: 0x0600228C RID: 8844 RVA: 0x0013620A File Offset: 0x0013440A
		public string SoundName { get; set; }

		// Token: 0x17000548 RID: 1352
		// (get) Token: 0x0600228D RID: 8845 RVA: 0x00136213 File Offset: 0x00134413
		// (set) Token: 0x0600228E RID: 8846 RVA: 0x00136220 File Offset: 0x00134420
		public bool IsLabelVisible
		{
			get
			{
				return this.m_labelCanvasWidget.IsVisible;
			}
			set
			{
				this.m_labelCanvasWidget.IsVisible = value;
			}
		}

		// Token: 0x17000549 RID: 1353
		// (get) Token: 0x0600228F RID: 8847 RVA: 0x0013622E File Offset: 0x0013442E
		// (set) Token: 0x06002290 RID: 8848 RVA: 0x00136240 File Offset: 0x00134440
		public float LabelWidth
		{
			get
			{
				return this.m_labelCanvasWidget.Size.X;
			}
			set
			{
				this.m_labelCanvasWidget.Size = new Vector2(value, this.m_labelCanvasWidget.Size.Y);
			}
		}

		// Token: 0x1700054A RID: 1354
		// (get) Token: 0x06002291 RID: 8849 RVA: 0x00136263 File Offset: 0x00134463
		// (set) Token: 0x06002292 RID: 8850 RVA: 0x0013626B File Offset: 0x0013446B
		public bool SlidingCompleted { get; private set; }

		// Token: 0x06002293 RID: 8851 RVA: 0x00136274 File Offset: 0x00134474
		public SliderWidget()
		{
			XElement node = ContentManager.Get<XElement>("Widgets/SliderContents", null);
			base.LoadChildren(this, node);
			this.m_canvasWidget = this.Children.Find<CanvasWidget>("Slider.Canvas", true);
			this.m_labelCanvasWidget = this.Children.Find<CanvasWidget>("Slider.LabelCanvas", true);
			this.m_tabWidget = this.Children.Find<Widget>("Slider.Tab", true);
			this.m_labelWidget = this.Children.Find<LabelWidget>("Slider.Label", true);
			base.LoadProperties(this, node);
		}

		// Token: 0x06002294 RID: 8852 RVA: 0x00136315 File Offset: 0x00134515
		public override void MeasureOverride(Vector2 parentAvailableSize)
		{
			base.MeasureOverride(parentAvailableSize);
			base.IsDrawRequired = true;
		}

		// Token: 0x06002295 RID: 8853 RVA: 0x00136328 File Offset: 0x00134528
		public override void ArrangeOverride()
		{
			base.ArrangeOverride();
			float num = (this.LayoutDirection == LayoutDirection.Horizontal) ? this.m_canvasWidget.ActualSize.X : this.m_canvasWidget.ActualSize.Y;
			float num2 = (this.LayoutDirection == LayoutDirection.Horizontal) ? this.m_tabWidget.ActualSize.X : this.m_tabWidget.ActualSize.Y;
			float num3 = (this.MaxValue > this.MinValue) ? ((this.Value - this.MinValue) / (this.MaxValue - this.MinValue)) : 0f;
			if (this.LayoutDirection == LayoutDirection.Horizontal)
			{
				Vector2 zero = Vector2.Zero;
				zero.X = num3 * (num - num2);
				zero.Y = MathUtils.Max((base.ActualSize.Y - this.m_tabWidget.ActualSize.Y) / 2f, 0f);
				this.m_canvasWidget.SetWidgetPosition(this.m_tabWidget, new Vector2?(zero));
			}
			else
			{
				Vector2 zero2 = Vector2.Zero;
				zero2.X = MathUtils.Max(base.ActualSize.X - this.m_tabWidget.ActualSize.X, 0f) / 2f;
				zero2.Y = num3 * (num - num2);
				this.m_canvasWidget.SetWidgetPosition(this.m_tabWidget, new Vector2?(zero2));
			}
			base.ArrangeOverride();
		}

		// Token: 0x06002296 RID: 8854 RVA: 0x0013648C File Offset: 0x0013468C
		public override void Update()
		{
			float num = (this.LayoutDirection == LayoutDirection.Horizontal) ? this.m_canvasWidget.ActualSize.X : this.m_canvasWidget.ActualSize.Y;
			float num2 = (this.LayoutDirection == LayoutDirection.Horizontal) ? this.m_tabWidget.ActualSize.X : this.m_tabWidget.ActualSize.Y;
			if (base.Input.Tap != null && base.HitTestGlobal(base.Input.Tap.Value, null) == this.m_tabWidget)
			{
				this.m_dragStartPoint = new Vector2?(base.ScreenToWidget(base.Input.Press.Value));
			}
			if (base.Input.Press != null)
			{
				if (this.m_dragStartPoint != null)
				{
					Vector2 vector = base.ScreenToWidget(base.Input.Press.Value);
					float value = this.Value;
					if (this.LayoutDirection == LayoutDirection.Horizontal)
					{
						float f = (vector.X - num2 / 2f) / (num - num2);
						this.Value = MathUtils.Lerp(this.MinValue, this.MaxValue, f);
					}
					else
					{
						float f2 = (vector.Y - num2 / 2f) / (num - num2);
						this.Value = MathUtils.Lerp(this.MinValue, this.MaxValue, f2);
					}
					if (this.Value != value && this.m_granularity > 0f && !string.IsNullOrEmpty(this.SoundName))
					{
						AudioManager.PlaySound(this.SoundName, 1f, 0f, 0f);
					}
				}
			}
			else
			{
				this.m_dragStartPoint = null;
			}
			bool flag = this.m_dragStartPoint != null && base.IsEnabledGlobal && base.IsVisibleGlobal;
			this.SlidingCompleted = (this.IsSliding && !flag);
			this.IsSliding = flag;
			if (this.m_dragStartPoint != null)
			{
				base.Input.Clear();
			}
		}

		// Token: 0x040017DA RID: 6106
		public CanvasWidget m_canvasWidget;

		// Token: 0x040017DB RID: 6107
		public CanvasWidget m_labelCanvasWidget;

		// Token: 0x040017DC RID: 6108
		public Widget m_tabWidget;

		// Token: 0x040017DD RID: 6109
		public LabelWidget m_labelWidget;

		// Token: 0x040017DE RID: 6110
		public float m_minValue;

		// Token: 0x040017DF RID: 6111
		public float m_maxValue = 1f;

		// Token: 0x040017E0 RID: 6112
		public float m_granularity = 0.1f;

		// Token: 0x040017E1 RID: 6113
		public float m_value;

		// Token: 0x040017E2 RID: 6114
		public Vector2? m_dragStartPoint;
	}
}
