using System;
using System.Collections.Generic;
using Engine;
using Engine.Input;
using Engine.Media;

namespace Game
{
	// Token: 0x020003EA RID: 1002
	public class MotdWidget : CanvasWidget
	{
		// Token: 0x060021D8 RID: 8664 RVA: 0x00130398 File Offset: 0x0012E598
		public MotdWidget()
		{
			this.m_containerWidget = new CanvasWidget();
			this.Children.Add(this.m_containerWidget);
			MotdManager.MessageOfTheDayUpdated += this.MotdManager_MessageOfTheDayUpdated;
			this.MotdManager_MessageOfTheDayUpdated();
		}

		// Token: 0x060021D9 RID: 8665 RVA: 0x001303EC File Offset: 0x0012E5EC
		public override void Update()
		{
			Vector2? tap = base.Input.Tap;
			if (tap != null)
			{
				tap = base.Input.Tap;
				Widget widget = base.HitTestGlobal(tap.Value, null);
				if (widget != null && (widget == this || widget.IsChildWidgetOf(this)))
				{
					this.m_tapsCount++;
				}
			}
			if (this.m_tapsCount >= 5)
			{
				this.m_tapsCount = 0;
				MotdManager.ForceRedownload();
				AudioManager.PlaySound("Audio/UI/ButtonClick", 1f, 0f, 0f);
			}
			if (base.Input.IsKeyDownOnce(Key.PageUp))
			{
				this.GotoLine(this.m_currentLineIndex - 1);
			}
			if (base.Input.IsKeyDownOnce(Key.PageDown))
			{
				this.GotoLine(this.m_currentLineIndex + 1);
			}
			if (this.m_lines.Count > 0)
			{
				this.m_currentLineIndex %= this.m_lines.Count;
				double realTime = Time.RealTime;
				if (this.m_lastLineChangeTime == 0.0 || realTime - this.m_lastLineChangeTime >= (double)this.m_lines[this.m_currentLineIndex].Time)
				{
					this.GotoLine((this.m_lastLineChangeTime != 0.0) ? (this.m_currentLineIndex + 1) : 0);
				}
				float num2 = (float)(realTime - this.m_lastLineChangeTime);
				float num3 = (float)(this.m_lastLineChangeTime + (double)this.m_lines[this.m_currentLineIndex].Time - 0.33000001311302185 - realTime);
				tap = new Vector2?(new Vector2((num2 >= num3) ? (base.ActualSize.X * (1f - MathUtils.PowSign(MathUtils.Sin(MathUtils.Saturate(1.5f * num3) * 3.1415927f / 2f), 0.33f))) : (base.ActualSize.X * (MathUtils.PowSign(MathUtils.Sin(MathUtils.Saturate(1.5f * num2) * 3.1415927f / 2f), 0.33f) - 1f)), 0f));
				base.SetWidgetPosition(this.m_containerWidget, tap);
				this.m_containerWidget.Size = base.ActualSize;
				return;
			}
			this.m_containerWidget.Children.Clear();
		}

		// Token: 0x060021DA RID: 8666 RVA: 0x00130624 File Offset: 0x0012E824
		public void GotoLine(int index)
		{
			if (this.m_lines.Count > 0)
			{
				this.m_currentLineIndex = MathUtils.Max(index, 0) % this.m_lines.Count;
				this.m_containerWidget.Children.Clear();
				this.m_containerWidget.Children.Add(this.m_lines[this.m_currentLineIndex].Widget);
				this.m_lastLineChangeTime = Time.RealTime;
				this.m_tapsCount = 0;
			}
		}

		// Token: 0x060021DB RID: 8667 RVA: 0x001306A0 File Offset: 0x0012E8A0
		public void Restart()
		{
			this.m_currentLineIndex = 0;
			this.m_lastLineChangeTime = 0.0;
		}

		// Token: 0x060021DC RID: 8668 RVA: 0x001306B8 File Offset: 0x0012E8B8
		public void MotdManager_MessageOfTheDayUpdated()
		{
			this.m_lines.Clear();
			if (MotdManager.MessageOfTheDay != null)
			{
				foreach (MotdManager.Line line in MotdManager.MessageOfTheDay.Lines)
				{
					try
					{
						MotdWidget.LineData item = this.ParseLine(line);
						this.m_lines.Add(item);
					}
					catch (Exception ex)
					{
						Log.Warning(string.Format("Error loading MOTD line {0}. Reason: {1}", MotdManager.MessageOfTheDay.Lines.IndexOf(line) + 1, ex.Message));
					}
				}
			}
			this.Restart();
		}

		// Token: 0x060021DD RID: 8669 RVA: 0x00130774 File Offset: 0x0012E974
		public MotdWidget.LineData ParseLine(MotdManager.Line line)
		{
			MotdWidget.LineData lineData = new MotdWidget.LineData
			{
				Time = line.Time
			};
			if (line.Node != null)
			{
				lineData.Widget = Widget.LoadWidget(null, line.Node, null);
			}
			else
			{
				if (string.IsNullOrEmpty(line.Text))
				{
					throw new InvalidOperationException("Invalid MOTD line.");
				}
				StackPanelWidget stackPanelWidget = new StackPanelWidget
				{
					Direction = LayoutDirection.Vertical,
					HorizontalAlignment = WidgetAlignment.Center,
					VerticalAlignment = WidgetAlignment.Center
				};
				string[] array = line.Text.Replace("\r", "").Split(new string[]
				{
					"\n"
				}, StringSplitOptions.None);
				for (int i = 0; i < array.Length; i++)
				{
					string text = array[i].Trim();
					if (!string.IsNullOrEmpty(text))
					{
						LabelWidget widget = new LabelWidget
						{
							Text = text,
							Font = ContentManager.Get<BitmapFont>("Fonts/Pericles", null),
							HorizontalAlignment = WidgetAlignment.Center,
							VerticalAlignment = WidgetAlignment.Center,
							DropShadow = true
						};
						stackPanelWidget.Children.Add(widget);
					}
				}
				lineData.Widget = stackPanelWidget;
			}
			return lineData;
		}

		// Token: 0x04001764 RID: 5988
		public CanvasWidget m_containerWidget;

		// Token: 0x04001765 RID: 5989
		public List<MotdWidget.LineData> m_lines = new List<MotdWidget.LineData>();

		// Token: 0x04001766 RID: 5990
		public int m_currentLineIndex;

		// Token: 0x04001767 RID: 5991
		public double m_lastLineChangeTime;

		// Token: 0x04001768 RID: 5992
		public int m_tapsCount;

		// Token: 0x02000724 RID: 1828
		public class LineData
		{
			// Token: 0x040023E4 RID: 9188
			public float Time;

			// Token: 0x040023E5 RID: 9189
			public Widget Widget;
		}
	}
}
