using System;
using System.Xml.Linq;
using Engine;
using Engine.Graphics;
using Engine.Media;

namespace Game
{
	// Token: 0x020003E5 RID: 997
	public class LinkWidget : FixedSizePanelWidget
	{
		// Token: 0x170004FA RID: 1274
		// (get) Token: 0x0600217C RID: 8572 RVA: 0x0012E7C0 File Offset: 0x0012C9C0
		// (set) Token: 0x0600217D RID: 8573 RVA: 0x0012E7CD File Offset: 0x0012C9CD
		public Vector2 Size
		{
			get
			{
				return this.m_labelWidget.Size;
			}
			set
			{
				this.m_labelWidget.Size = value;
			}
		}

		// Token: 0x170004FB RID: 1275
		// (get) Token: 0x0600217E RID: 8574 RVA: 0x0012E7DB File Offset: 0x0012C9DB
		public bool IsClicked
		{
			get
			{
				return this.m_clickableWidget.IsClicked;
			}
		}

		// Token: 0x170004FC RID: 1276
		// (get) Token: 0x0600217F RID: 8575 RVA: 0x0012E7E8 File Offset: 0x0012C9E8
		public bool IsPressed
		{
			get
			{
				return this.m_clickableWidget.IsPressed;
			}
		}

		// Token: 0x170004FD RID: 1277
		// (get) Token: 0x06002180 RID: 8576 RVA: 0x0012E7F5 File Offset: 0x0012C9F5
		// (set) Token: 0x06002181 RID: 8577 RVA: 0x0012E802 File Offset: 0x0012CA02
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

		// Token: 0x170004FE RID: 1278
		// (get) Token: 0x06002182 RID: 8578 RVA: 0x0012E810 File Offset: 0x0012CA10
		// (set) Token: 0x06002183 RID: 8579 RVA: 0x0012E81D File Offset: 0x0012CA1D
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

		// Token: 0x170004FF RID: 1279
		// (get) Token: 0x06002184 RID: 8580 RVA: 0x0012E82B File Offset: 0x0012CA2B
		// (set) Token: 0x06002185 RID: 8581 RVA: 0x0012E838 File Offset: 0x0012CA38
		public TextAnchor TextAnchor
		{
			get
			{
				return this.m_labelWidget.TextAnchor;
			}
			set
			{
				this.m_labelWidget.TextAnchor = value;
			}
		}

		// Token: 0x17000500 RID: 1280
		// (get) Token: 0x06002186 RID: 8582 RVA: 0x0012E846 File Offset: 0x0012CA46
		// (set) Token: 0x06002187 RID: 8583 RVA: 0x0012E853 File Offset: 0x0012CA53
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

		// Token: 0x17000501 RID: 1281
		// (get) Token: 0x06002188 RID: 8584 RVA: 0x0012E861 File Offset: 0x0012CA61
		// (set) Token: 0x06002189 RID: 8585 RVA: 0x0012E86E File Offset: 0x0012CA6E
		public Color Color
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

		// Token: 0x17000502 RID: 1282
		// (get) Token: 0x0600218A RID: 8586 RVA: 0x0012E87C File Offset: 0x0012CA7C
		// (set) Token: 0x0600218B RID: 8587 RVA: 0x0012E889 File Offset: 0x0012CA89
		public bool DropShadow
		{
			get
			{
				return this.m_labelWidget.DropShadow;
			}
			set
			{
				this.m_labelWidget.DropShadow = value;
			}
		}

		// Token: 0x17000503 RID: 1283
		// (get) Token: 0x0600218C RID: 8588 RVA: 0x0012E897 File Offset: 0x0012CA97
		// (set) Token: 0x0600218D RID: 8589 RVA: 0x0012E89F File Offset: 0x0012CA9F
		public string Url { get; set; }

		// Token: 0x0600218E RID: 8590 RVA: 0x0012E8A8 File Offset: 0x0012CAA8
		public LinkWidget()
		{
			XElement node = ContentManager.Get<XElement>("Widgets/LinkContents", null);
			base.LoadChildren(this, node);
			this.m_labelWidget = this.Children.Find<LabelWidget>("Label", true);
			this.m_clickableWidget = this.Children.Find<ClickableWidget>("Clickable", true);
			base.LoadProperties(this, node);
		}

		// Token: 0x0600218F RID: 8591 RVA: 0x0012E905 File Offset: 0x0012CB05
		public override void Update()
		{
			if (!string.IsNullOrEmpty(this.Url) && this.IsClicked)
			{
				WebBrowserManager.LaunchBrowser(this.Url);
			}
		}

		// Token: 0x04001736 RID: 5942
		public LabelWidget m_labelWidget;

		// Token: 0x04001737 RID: 5943
		public ClickableWidget m_clickableWidget;
	}
}
