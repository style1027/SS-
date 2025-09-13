using System;
using System.Xml.Linq;
using Engine;
using Engine.Media;

namespace Game
{
	// Token: 0x020003C2 RID: 962
	public class BitmapButtonWidget : ButtonWidget
	{
		// Token: 0x17000488 RID: 1160
		// (get) Token: 0x06001FF7 RID: 8183 RVA: 0x001235EB File Offset: 0x001217EB
		public override bool IsClicked
		{
			get
			{
				return this.m_clickableWidget.IsClicked;
			}
		}

		// Token: 0x17000489 RID: 1161
		// (get) Token: 0x06001FF8 RID: 8184 RVA: 0x001235F8 File Offset: 0x001217F8
		// (set) Token: 0x06001FF9 RID: 8185 RVA: 0x00123605 File Offset: 0x00121805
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

		// Token: 0x1700048A RID: 1162
		// (get) Token: 0x06001FFA RID: 8186 RVA: 0x00123613 File Offset: 0x00121813
		// (set) Token: 0x06001FFB RID: 8187 RVA: 0x00123620 File Offset: 0x00121820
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

		// Token: 0x1700048B RID: 1163
		// (get) Token: 0x06001FFC RID: 8188 RVA: 0x0012362E File Offset: 0x0012182E
		// (set) Token: 0x06001FFD RID: 8189 RVA: 0x0012363B File Offset: 0x0012183B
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

		// Token: 0x1700048C RID: 1164
		// (get) Token: 0x06001FFE RID: 8190 RVA: 0x00123649 File Offset: 0x00121849
		// (set) Token: 0x06001FFF RID: 8191 RVA: 0x00123656 File Offset: 0x00121856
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

		// Token: 0x1700048D RID: 1165
		// (get) Token: 0x06002000 RID: 8192 RVA: 0x00123664 File Offset: 0x00121864
		// (set) Token: 0x06002001 RID: 8193 RVA: 0x0012366C File Offset: 0x0012186C
		public Subtexture NormalSubtexture { get; set; }

		// Token: 0x1700048E RID: 1166
		// (get) Token: 0x06002002 RID: 8194 RVA: 0x00123675 File Offset: 0x00121875
		// (set) Token: 0x06002003 RID: 8195 RVA: 0x0012367D File Offset: 0x0012187D
		public Subtexture ClickedSubtexture { get; set; }

		// Token: 0x1700048F RID: 1167
		// (get) Token: 0x06002004 RID: 8196 RVA: 0x00123686 File Offset: 0x00121886
		// (set) Token: 0x06002005 RID: 8197 RVA: 0x0012368E File Offset: 0x0012188E
		public override Color Color { get; set; }

		// Token: 0x06002006 RID: 8198 RVA: 0x00123698 File Offset: 0x00121898
		public BitmapButtonWidget()
		{
			this.Color = Color.White;
			XElement node = ContentManager.Get<XElement>("Widgets/BitmapButtonContents", null);
			base.LoadChildren(this, node);
			this.m_rectangleWidget = this.Children.Find<RectangleWidget>("Button.Rectangle", true);
			this.m_imageWidget = this.Children.Find<RectangleWidget>("Button.Image", true);
			this.m_labelWidget = this.Children.Find<LabelWidget>("Button.Label", true);
			this.m_clickableWidget = this.Children.Find<ClickableWidget>("Button.Clickable", true);
			base.LoadProperties(this, node);
		}

		// Token: 0x06002007 RID: 8199 RVA: 0x0012372E File Offset: 0x0012192E
		public void SetImageSize(Vector2 size)
		{
			this.m_rectangleWidget.Size = size;
		}

		// Token: 0x06002008 RID: 8200 RVA: 0x0012373C File Offset: 0x0012193C
		public void SetFontScale(float scale)
		{
			this.m_labelWidget.FontScale = scale;
		}

		// Token: 0x06002009 RID: 8201 RVA: 0x0012374A File Offset: 0x0012194A
		public void SetImageColor(Color color)
		{
			this.m_rectangleWidget.FillColor = color;
		}

		// Token: 0x0600200A RID: 8202 RVA: 0x00123758 File Offset: 0x00121958
		public override void MeasureOverride(Vector2 parentAvailableSize)
		{
			bool isEnabledGlobal = base.IsEnabledGlobal;
			this.m_labelWidget.Color = (isEnabledGlobal ? this.Color : new Color(112, 112, 112));
			this.m_imageWidget.FillColor = (isEnabledGlobal ? this.Color : new Color(112, 112, 112));
			this.m_rectangleWidget.Subtexture = ((this.m_clickableWidget.IsPressed || this.IsChecked) ? this.ClickedSubtexture : this.NormalSubtexture);
			base.MeasureOverride(parentAvailableSize);
		}

		// Token: 0x04001641 RID: 5697
		public RectangleWidget m_rectangleWidget;

		// Token: 0x04001642 RID: 5698
		public RectangleWidget m_imageWidget;

		// Token: 0x04001643 RID: 5699
		public LabelWidget m_labelWidget;

		// Token: 0x04001644 RID: 5700
		public ClickableWidget m_clickableWidget;
	}
}
