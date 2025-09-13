using System;
using Engine;
using Engine.Graphics;

namespace Game
{
	// Token: 0x020003CC RID: 972
	public class ClickTextWidget : CanvasWidget
	{
		// Token: 0x06002079 RID: 8313 RVA: 0x00124A64 File Offset: 0x00122C64
		public ClickTextWidget(Vector2 vector2, string text, Action click, bool box = false)
		{
			base.Size = vector2;
			this.HorizontalAlignment = WidgetAlignment.Center;
			this.VerticalAlignment = WidgetAlignment.Center;
			this.labelWidget = new LabelWidget
			{
				Text = text,
				FontScale = 0.8f,
				HorizontalAlignment = WidgetAlignment.Center,
				VerticalAlignment = WidgetAlignment.Center
			};
			this.Children.Add(this.labelWidget);
			base.IsDrawEnabled = true;
			base.IsDrawRequired = true;
			base.IsUpdateEnabled = true;
			this.click = click;
		}

		// Token: 0x0600207A RID: 8314 RVA: 0x00124AFC File Offset: 0x00122CFC
		public override void Draw(Widget.DrawContext dc)
		{
			Matrix i = base.GlobalTransform;
			Vector2 v = Vector2.Zero;
			Vector2 v2 = new Vector2(base.ActualSize.X, 0f);
			Vector2 v3 = base.ActualSize;
			Vector2 v4 = new Vector2(0f, base.ActualSize.Y);
			Vector2 result;
			Vector2.Transform(ref v, ref i, out result);
			Vector2 result2;
			Vector2.Transform(ref v2, ref i, out result2);
			Vector2 result3;
			Vector2.Transform(ref v3, ref i, out result3);
			Vector2 result4;
			Vector2.Transform(ref v4, ref i, out result4);
			FlatBatch2D flatBatch2D = dc.PrimitivesRenderer2D.FlatBatch(1, DepthStencilState.DepthWrite, null, null);
			Vector2 vector = Vector2.Normalize(base.GlobalTransform.Right.XY);
			Vector2 v5 = -Vector2.Normalize(base.GlobalTransform.Up.XY);
			for (int j = 0; j < 1; j++)
			{
				flatBatch2D.QueueLine(result, result2, 1f, this.BorderColor);
				flatBatch2D.QueueLine(result2, result3, 1f, this.BorderColor);
				flatBatch2D.QueueLine(result3, result4, 1f, this.BorderColor);
				flatBatch2D.QueueLine(result4, result, 1f, this.BorderColor);
				result += vector - v5;
				result2 += -vector - v5;
				result3 += -vector + v5;
				result4 += vector + v5;
			}
		}

		// Token: 0x0600207B RID: 8315 RVA: 0x00124C90 File Offset: 0x00122E90
		public override void Update()
		{
			if (base.Input.Click != null && this.HitTest(base.Input.Click.Value.Start) && this.HitTest(base.Input.Click.Value.End))
			{
				Action action = this.click;
				if (action == null)
				{
					return;
				}
				action();
			}
		}

		// Token: 0x04001679 RID: 5753
		public LabelWidget labelWidget;

		// Token: 0x0400167A RID: 5754
		public Action click;

		// Token: 0x0400167B RID: 5755
		public RectangleWidget rectangleWidget;

		// Token: 0x0400167C RID: 5756
		public Color pressColor = Color.Red;

		// Token: 0x0400167D RID: 5757
		public Color BorderColor = Color.Transparent;
	}
}
