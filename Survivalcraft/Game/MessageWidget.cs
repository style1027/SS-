using System;
using System.Linq;
using Engine;

namespace Game
{
	// Token: 0x020003E8 RID: 1000
	public class MessageWidget : CanvasWidget
	{
		// Token: 0x060021B6 RID: 8630 RVA: 0x0012FA27 File Offset: 0x0012DC27
		public MessageWidget()
		{
			this.m_autoCanvasWidget = new AutoCanvasWidget
			{
				Size = new Vector2(660f, 180f)
			};
		}

		// Token: 0x060021B7 RID: 8631 RVA: 0x0012FA50 File Offset: 0x0012DC50
		public void DisplayMessage(string text, Color color, bool blinking)
		{
			this.m_message = text;
			this.Children.Clear();
			this.m_autoCanvasWidget.ContentText = text;
			this.Children.Add(this.m_autoCanvasWidget);
			this.m_autoCanvasWidget.HorizontalAlignment = WidgetAlignment.Center;
			this.m_autoCanvasWidget.VerticalAlignment = WidgetAlignment.Far;
			this.m_messageStartTime = Time.RealTime;
			float duration;
			if (!blinking)
			{
				duration = 4f + MathUtils.Min(1f * (float)this.m_message.Count((char c) => c == '\n'), 4f);
			}
			else
			{
				duration = 6f;
			}
			this.m_duration = duration;
			this.m_color = color;
			this.m_blinking = blinking;
		}

		// Token: 0x060021B8 RID: 8632 RVA: 0x0012FB10 File Offset: 0x0012DD10
		public override void Update()
		{
			if (this.m_autoCanvasWidget == null)
			{
				return;
			}
			double realTime = Time.RealTime;
			if (!string.IsNullOrEmpty(this.m_message))
			{
				float num;
				if (this.m_blinking)
				{
					num = MathUtils.Saturate(1f * (float)(this.m_messageStartTime + (double)this.m_duration - realTime));
					if (realTime - this.m_messageStartTime < 0.417)
					{
						num *= MathUtils.Lerp(0.25f, 1f, 0.5f * (1f - MathUtils.Cos(37.699112f * (float)(realTime - this.m_messageStartTime))));
					}
				}
				else
				{
					num = MathUtils.Saturate(MathUtils.Min(3f * (float)(realTime - this.m_messageStartTime), 1f * (float)(this.m_messageStartTime + (double)this.m_duration - realTime)));
				}
				this.m_autoCanvasWidget.ColorTransform = this.m_color * num;
				this.m_autoCanvasWidget.IsVisible = true;
				if (realTime - this.m_messageStartTime > (double)this.m_duration)
				{
					this.m_message = null;
					return;
				}
			}
			else
			{
				this.m_autoCanvasWidget.IsVisible = false;
			}
		}

		// Token: 0x0400174E RID: 5966
		public string m_message;

		// Token: 0x0400174F RID: 5967
		public double m_messageStartTime;

		// Token: 0x04001750 RID: 5968
		public float m_duration;

		// Token: 0x04001751 RID: 5969
		public Color m_color;

		// Token: 0x04001752 RID: 5970
		public bool m_blinking;

		// Token: 0x04001753 RID: 5971
		public AutoCanvasWidget m_autoCanvasWidget;
	}
}
