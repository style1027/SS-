using System;
using System.Xml.Linq;
using Engine;
using Engine.Media;

namespace Game
{
	// Token: 0x020003C0 RID: 960
	public class BevelledButtonWidget : ButtonWidget
	{
		// Token: 0x1700046D RID: 1133
		// (get) Token: 0x06001FBC RID: 8124 RVA: 0x00122525 File Offset: 0x00120725
		// (set) Token: 0x06001FBD RID: 8125 RVA: 0x00122532 File Offset: 0x00120732
		public float FontScale
		{
			get
			{
				return this.m_labelWidget.FontScale;
			}
			set
			{
				this.m_labelWidget.FontScale = value;
			}
		}

		// Token: 0x1700046E RID: 1134
		// (get) Token: 0x06001FBE RID: 8126 RVA: 0x00122540 File Offset: 0x00120740
		public override bool IsClicked
		{
			get
			{
				return this.m_clickableWidget.IsClicked;
			}
		}

		// Token: 0x1700046F RID: 1135
		// (get) Token: 0x06001FBF RID: 8127 RVA: 0x0012254D File Offset: 0x0012074D
		// (set) Token: 0x06001FC0 RID: 8128 RVA: 0x0012255A File Offset: 0x0012075A
		public override bool IsChecked
		{
			get
			{
				return this.m_clickableWidget.IsChecked;
			}
			set
			{
				this.m_clickableWidget.IsChecked = value;
			}
		}

		// Token: 0x17000470 RID: 1136
		// (get) Token: 0x06001FC1 RID: 8129 RVA: 0x00122568 File Offset: 0x00120768
		// (set) Token: 0x06001FC2 RID: 8130 RVA: 0x00122575 File Offset: 0x00120775
		public override bool IsAutoCheckingEnabled
		{
			get
			{
				return this.m_clickableWidget.IsAutoCheckingEnabled;
			}
			set
			{
				this.m_clickableWidget.IsAutoCheckingEnabled = value;
			}
		}

		// Token: 0x17000471 RID: 1137
		// (get) Token: 0x06001FC3 RID: 8131 RVA: 0x00122583 File Offset: 0x00120783
		// (set) Token: 0x06001FC4 RID: 8132 RVA: 0x00122590 File Offset: 0x00120790
		public override string Text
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

		// Token: 0x17000472 RID: 1138
		// (get) Token: 0x06001FC5 RID: 8133 RVA: 0x0012259E File Offset: 0x0012079E
		// (set) Token: 0x06001FC6 RID: 8134 RVA: 0x001225AB File Offset: 0x001207AB
		public override BitmapFont Font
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

		// Token: 0x17000473 RID: 1139
		// (get) Token: 0x06001FC7 RID: 8135 RVA: 0x001225B9 File Offset: 0x001207B9
		// (set) Token: 0x06001FC8 RID: 8136 RVA: 0x001225C6 File Offset: 0x001207C6
		public Subtexture Subtexture
		{
			get
			{
				return this.m_imageWidget.Subtexture;
			}
			set
			{
				this.m_imageWidget.Subtexture = value;
			}
		}

		// Token: 0x17000474 RID: 1140
		// (get) Token: 0x06001FC9 RID: 8137 RVA: 0x001225D4 File Offset: 0x001207D4
		// (set) Token: 0x06001FCA RID: 8138 RVA: 0x001225DC File Offset: 0x001207DC
		public override Color Color { get; set; }

		// Token: 0x17000475 RID: 1141
		// (get) Token: 0x06001FCB RID: 8139 RVA: 0x001225E5 File Offset: 0x001207E5
		// (set) Token: 0x06001FCC RID: 8140 RVA: 0x001225F2 File Offset: 0x001207F2
		public Color BevelColor
		{
			get
			{
				return this.m_rectangleWidget.BevelColor;
			}
			set
			{
				this.m_rectangleWidget.BevelColor = value;
			}
		}

		// Token: 0x17000476 RID: 1142
		// (get) Token: 0x06001FCD RID: 8141 RVA: 0x00122600 File Offset: 0x00120800
		// (set) Token: 0x06001FCE RID: 8142 RVA: 0x0012260D File Offset: 0x0012080D
		public Color CenterColor
		{
			get
			{
				return this.m_rectangleWidget.CenterColor;
			}
			set
			{
				this.m_rectangleWidget.CenterColor = value;
			}
		}

		// Token: 0x17000477 RID: 1143
		// (get) Token: 0x06001FCF RID: 8143 RVA: 0x0012261B File Offset: 0x0012081B
		// (set) Token: 0x06001FD0 RID: 8144 RVA: 0x00122628 File Offset: 0x00120828
		public float AmbientLight
		{
			get
			{
				return this.m_rectangleWidget.AmbientLight;
			}
			set
			{
				this.m_rectangleWidget.AmbientLight = value;
			}
		}

		// Token: 0x17000478 RID: 1144
		// (get) Token: 0x06001FD1 RID: 8145 RVA: 0x00122636 File Offset: 0x00120836
		// (set) Token: 0x06001FD2 RID: 8146 RVA: 0x00122643 File Offset: 0x00120843
		public float DirectionalLight
		{
			get
			{
				return this.m_rectangleWidget.DirectionalLight;
			}
			set
			{
				this.m_rectangleWidget.DirectionalLight = value;
			}
		}

		// Token: 0x17000479 RID: 1145
		// (get) Token: 0x06001FD3 RID: 8147 RVA: 0x00122651 File Offset: 0x00120851
		// (set) Token: 0x06001FD4 RID: 8148 RVA: 0x00122659 File Offset: 0x00120859
		public float BevelSize { get; set; }

		// Token: 0x06001FD5 RID: 8149 RVA: 0x00122664 File Offset: 0x00120864
		public BevelledButtonWidget()
		{
			this.Color = Color.White;
			this.BevelSize = 2f;
			XElement node = ContentManager.Get<XElement>("Widgets/BevelledButtonContents", null);
			base.LoadChildren(this, node);
			this.m_rectangleWidget = this.Children.Find<BevelledRectangleWidget>("BevelledButton.Rectangle", true);
			this.m_imageWidget = this.Children.Find<RectangleWidget>("BevelledButton.Image", true);
			this.m_labelWidget = this.Children.Find<LabelWidget>("BevelledButton.Label", true);
			this.m_clickableWidget = this.Children.Find<ClickableWidget>("BevelledButton.Clickable", true);
			this.m_labelWidget.VerticalAlignment = WidgetAlignment.Center;
			base.LoadProperties(this, node);
		}

		// Token: 0x06001FD6 RID: 8150 RVA: 0x00122714 File Offset: 0x00120914
		public override void MeasureOverride(Vector2 parentAvailableSize)
		{
			bool isEnabledGlobal = base.IsEnabledGlobal;
			this.m_labelWidget.Color = (isEnabledGlobal ? this.Color : new Color(112, 112, 112));
			this.m_imageWidget.FillColor = (isEnabledGlobal ? this.Color : new Color(112, 112, 112));
			this.m_rectangleWidget.BevelSize = ((this.m_clickableWidget.IsPressed || this.IsChecked) ? (-0.5f * this.BevelSize) : this.BevelSize);
			base.MeasureOverride(parentAvailableSize);
		}

		// Token: 0x04001625 RID: 5669
		public BevelledRectangleWidget m_rectangleWidget;

		// Token: 0x04001626 RID: 5670
		public RectangleWidget m_imageWidget;

		// Token: 0x04001627 RID: 5671
		public LabelWidget m_labelWidget;

		// Token: 0x04001628 RID: 5672
		public ClickableWidget m_clickableWidget;
	}
}
