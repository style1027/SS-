using System;
using System.Xml.Linq;
using Engine;
using Engine.Media;

namespace Game
{
	// Token: 0x020003C8 RID: 968
	public class CheckboxWidget : CanvasWidget
	{
		// Token: 0x170004A3 RID: 1187
		// (get) Token: 0x06002041 RID: 8257 RVA: 0x001242CB File Offset: 0x001224CB
		public bool IsPressed
		{
			get
			{
				return this.m_clickableWidget.IsPressed;
			}
		}

		// Token: 0x170004A4 RID: 1188
		// (get) Token: 0x06002042 RID: 8258 RVA: 0x001242D8 File Offset: 0x001224D8
		public bool IsClicked
		{
			get
			{
				return this.m_clickableWidget.IsClicked;
			}
		}

		// Token: 0x170004A5 RID: 1189
		// (get) Token: 0x06002043 RID: 8259 RVA: 0x001242E5 File Offset: 0x001224E5
		public bool IsTapped
		{
			get
			{
				return this.m_clickableWidget.IsTapped;
			}
		}

		// Token: 0x170004A6 RID: 1190
		// (get) Token: 0x06002044 RID: 8260 RVA: 0x001242F2 File Offset: 0x001224F2
		// (set) Token: 0x06002045 RID: 8261 RVA: 0x001242FA File Offset: 0x001224FA
		public bool IsChecked { get; set; }

		// Token: 0x14000022 RID: 34
		// (add) Token: 0x06002046 RID: 8262 RVA: 0x00124304 File Offset: 0x00122504
		// (remove) Token: 0x06002047 RID: 8263 RVA: 0x0012433C File Offset: 0x0012253C
		public event Action<bool> CheckStatusChanged;

		// Token: 0x170004A7 RID: 1191
		// (get) Token: 0x06002048 RID: 8264 RVA: 0x00124371 File Offset: 0x00122571
		// (set) Token: 0x06002049 RID: 8265 RVA: 0x00124379 File Offset: 0x00122579
		public bool IsAutoCheckingEnabled { get; set; }

		// Token: 0x170004A8 RID: 1192
		// (get) Token: 0x0600204A RID: 8266 RVA: 0x00124382 File Offset: 0x00122582
		// (set) Token: 0x0600204B RID: 8267 RVA: 0x0012438F File Offset: 0x0012258F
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

		// Token: 0x170004A9 RID: 1193
		// (get) Token: 0x0600204C RID: 8268 RVA: 0x0012439D File Offset: 0x0012259D
		// (set) Token: 0x0600204D RID: 8269 RVA: 0x001243AA File Offset: 0x001225AA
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

		// Token: 0x170004AA RID: 1194
		// (get) Token: 0x0600204E RID: 8270 RVA: 0x001243B8 File Offset: 0x001225B8
		// (set) Token: 0x0600204F RID: 8271 RVA: 0x001243C5 File Offset: 0x001225C5
		public Subtexture TickSubtexture
		{
			get
			{
				return this.m_tickWidget.Subtexture;
			}
			set
			{
				this.m_tickWidget.Subtexture = value;
			}
		}

		// Token: 0x170004AB RID: 1195
		// (get) Token: 0x06002050 RID: 8272 RVA: 0x001243D3 File Offset: 0x001225D3
		// (set) Token: 0x06002051 RID: 8273 RVA: 0x001243DB File Offset: 0x001225DB
		public Color Color { get; set; }

		// Token: 0x170004AC RID: 1196
		// (get) Token: 0x06002052 RID: 8274 RVA: 0x001243E4 File Offset: 0x001225E4
		// (set) Token: 0x06002053 RID: 8275 RVA: 0x001243F1 File Offset: 0x001225F1
		public Vector2 CheckboxSize
		{
			get
			{
				return this.m_canvasWidget.Size;
			}
			set
			{
				this.m_canvasWidget.Size = value;
			}
		}

		// Token: 0x06002054 RID: 8276 RVA: 0x00124400 File Offset: 0x00122600
		public CheckboxWidget()
		{
			XElement node = ContentManager.Get<XElement>("Widgets/CheckboxContents", null);
			base.LoadChildren(this, node);
			this.m_canvasWidget = this.Children.Find<CanvasWidget>("Checkbox.Canvas", true);
			this.m_rectangleWidget = this.Children.Find<RectangleWidget>("Checkbox.Rectangle", true);
			this.m_tickWidget = this.Children.Find<RectangleWidget>("Checkbox.Tick", true);
			this.m_labelWidget = this.Children.Find<LabelWidget>("Checkbox.Label", true);
			this.m_clickableWidget = this.Children.Find<ClickableWidget>("Checkbox.Clickable", true);
			base.LoadProperties(this, node);
		}

		// Token: 0x06002055 RID: 8277 RVA: 0x001244A2 File Offset: 0x001226A2
		public override void Update()
		{
			if (this.IsClicked && this.IsAutoCheckingEnabled)
			{
				this.IsChecked = !this.IsChecked;
				Action<bool> checkStatusChanged = this.CheckStatusChanged;
				if (checkStatusChanged == null)
				{
					return;
				}
				checkStatusChanged(this.IsChecked);
			}
		}

		// Token: 0x06002056 RID: 8278 RVA: 0x001244DC File Offset: 0x001226DC
		public override void MeasureOverride(Vector2 parentAvailableSize)
		{
			bool isEnabledGlobal = base.IsEnabledGlobal;
			this.m_labelWidget.Color = (isEnabledGlobal ? this.Color : new Color(112, 112, 112));
			this.m_rectangleWidget.FillColor = new Color(0, 0, 0, 128);
			this.m_rectangleWidget.OutlineColor = (isEnabledGlobal ? new Color(128, 128, 128) : new Color(112, 112, 112));
			this.m_tickWidget.IsVisible = this.IsChecked;
			this.m_tickWidget.FillColor = (isEnabledGlobal ? this.Color : new Color(112, 112, 112));
			this.m_tickWidget.OutlineColor = Color.Transparent;
			this.m_tickWidget.Subtexture = this.TickSubtexture;
			base.MeasureOverride(parentAvailableSize);
		}

		// Token: 0x0400165F RID: 5727
		public CanvasWidget m_canvasWidget;

		// Token: 0x04001660 RID: 5728
		public RectangleWidget m_rectangleWidget;

		// Token: 0x04001661 RID: 5729
		public RectangleWidget m_tickWidget;

		// Token: 0x04001662 RID: 5730
		public LabelWidget m_labelWidget;

		// Token: 0x04001663 RID: 5731
		public ClickableWidget m_clickableWidget;
	}
}
