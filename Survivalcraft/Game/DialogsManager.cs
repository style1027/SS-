using System;
using System.Collections.Generic;
using Engine;

namespace Game
{
	// Token: 0x020002A5 RID: 677
	public static class DialogsManager
	{
		// Token: 0x170002FA RID: 762
		// (get) Token: 0x0600180B RID: 6155 RVA: 0x000E13EB File Offset: 0x000DF5EB
		public static ReadOnlyList<Dialog> Dialogs
		{
			get
			{
				return new ReadOnlyList<Dialog>(DialogsManager.m_dialogs);
			}
		}

		// Token: 0x0600180C RID: 6156 RVA: 0x000E13F8 File Offset: 0x000DF5F8
		public static bool HasDialogs(Widget parentWidget)
		{
			if (parentWidget == null)
			{
				parentWidget = (ScreensManager.CurrentScreen ?? ScreensManager.RootWidget);
			}
			foreach (Dialog dialog in DialogsManager.m_dialogs)
			{
				if (dialog.ParentWidget == parentWidget)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x0600180D RID: 6157 RVA: 0x000E1468 File Offset: 0x000DF668
		public static void ShowDialog(ContainerWidget parentWidget, Dialog dialog)
		{
			Dispatcher.Dispatch(delegate
			{
				if (!DialogsManager.m_dialogs.Contains(dialog))
				{
					if (parentWidget == null)
					{
						parentWidget = (ScreensManager.CurrentScreen ?? ScreensManager.RootWidget);
					}
					dialog.WidgetsHierarchyInput = null;
					DialogsManager.m_dialogs.Add(dialog);
					DialogsManager.AnimationData animationData = new DialogsManager.AnimationData
					{
						Direction = 1
					};
					DialogsManager.m_animationData[dialog] = animationData;
					parentWidget.Children.Add(animationData.CoverRectangle);
					if (dialog.ParentWidget != null)
					{
						dialog.ParentWidget.Children.Remove(dialog);
					}
					parentWidget.Children.Add(dialog);
					DialogsManager.UpdateDialog(dialog, animationData);
					dialog.Input.Clear();
				}
			}, false);
		}

		// Token: 0x0600180E RID: 6158 RVA: 0x000E149C File Offset: 0x000DF69C
		public static void HideDialog(Dialog dialog)
		{
			Dispatcher.Dispatch(delegate
			{
				if (DialogsManager.m_dialogs.Contains(dialog))
				{
					dialog.ParentWidget.Input.Clear();
					dialog.WidgetsHierarchyInput = new WidgetInput(WidgetInputDevice.None);
					DialogsManager.m_dialogs.Remove(dialog);
					DialogsManager.m_animationData[dialog].Direction = -1;
				}
			}, false);
		}

		// Token: 0x0600180F RID: 6159 RVA: 0x000E14C8 File Offset: 0x000DF6C8
		public static void HideLoaddingDialogs()
		{
			Dialog[] array = DialogsManager.m_loadingDialogs.ToArray();
			for (int i = 0; i < array.Length; i++)
			{
				DialogsManager.HideDialog(array[i]);
			}
			DialogsManager.m_loadingDialogs.Clear();
		}

		// Token: 0x06001810 RID: 6160 RVA: 0x000E1500 File Offset: 0x000DF700
		public static void HideAllDialogs()
		{
			Dialog[] array = DialogsManager.m_dialogs.ToArray();
			for (int i = 0; i < array.Length; i++)
			{
				DialogsManager.HideDialog(array[i]);
			}
		}

		// Token: 0x06001811 RID: 6161 RVA: 0x000E152E File Offset: 0x000DF72E
		public static void Alert(string title, string msg, ContainerWidget parentWidget = null)
		{
			DialogsManager.ShowDialog(parentWidget, new MessageDialog(title, msg, LanguageControl.Ok, null, null));
		}

		// Token: 0x06001812 RID: 6162 RVA: 0x000E1544 File Offset: 0x000DF744
		public static void Alert(string msg, ContainerWidget parentWidget = null)
		{
			DialogsManager.Alert("提示", msg, parentWidget);
		}

		// Token: 0x06001813 RID: 6163 RVA: 0x000E1554 File Offset: 0x000DF754
		public static void Confirm(string msg, Action<MessageDialogButton> clickEvent, ContainerWidget parentWidget = null)
		{
			MessageDialog dialog = null;
			dialog = new MessageDialog("提示", msg, LanguageControl.Yes, LanguageControl.No, delegate(MessageDialogButton e)
			{
				DialogsManager.HideDialog(dialog);
				clickEvent(e);
			});
			DialogsManager.ShowDialog(parentWidget, dialog);
		}

		// Token: 0x06001814 RID: 6164 RVA: 0x000E15A8 File Offset: 0x000DF7A8
		public static void Promit(string title, string defaultValue, Action<string> Ok, int maxTextLength = 64, ContainerWidget parentWidget = null)
		{
			DialogsManager.ShowDialog(parentWidget, new TextBoxDialog(title, defaultValue, maxTextLength, Ok));
		}

		// Token: 0x06001815 RID: 6165 RVA: 0x000E15BC File Offset: 0x000DF7BC
		public static void Loading(string title, string msg)
		{
			BusyDialog dialog = new BusyDialog(title, msg);
			DialogsManager.ShowDialog(null, dialog);
			DialogsManager.m_loadingDialogs.Add(dialog);
		}

		// Token: 0x06001816 RID: 6166 RVA: 0x000E15E3 File Offset: 0x000DF7E3
		public static void Loading(string msg)
		{
			DialogsManager.Loading(string.Empty, msg);
		}

		// Token: 0x06001817 RID: 6167 RVA: 0x000E15F0 File Offset: 0x000DF7F0
		public static void Update()
		{
			foreach (KeyValuePair<Dialog, DialogsManager.AnimationData> animationDatum in DialogsManager.m_animationData)
			{
				Dialog key = animationDatum.Key;
				DialogsManager.AnimationData value = animationDatum.Value;
				if (value.Direction > 0)
				{
					value.Factor = MathUtils.Min(value.Factor + 6f * Time.FrameDuration, 1f);
				}
				else if (value.Direction < 0)
				{
					value.Factor = MathUtils.Max(value.Factor - 6f * Time.FrameDuration, 0f);
					if (value.Factor <= 0f)
					{
						DialogsManager.m_toRemove.Add(key);
					}
				}
				DialogsManager.UpdateDialog(key, value);
			}
			foreach (Dialog item in DialogsManager.m_toRemove)
			{
				DialogsManager.AnimationData animationData = DialogsManager.m_animationData[item];
				DialogsManager.m_animationData.Remove(item);
				item.ParentWidget.Children.Remove(item);
				animationData.CoverRectangle.ParentWidget.Children.Remove(animationData.CoverRectangle);
			}
			DialogsManager.m_toRemove.Clear();
		}

		// Token: 0x06001818 RID: 6168 RVA: 0x000E175C File Offset: 0x000DF95C
		public static void UpdateDialog(Dialog dialog, DialogsManager.AnimationData animationData)
		{
			if (animationData.Factor < 1f)
			{
				float factor = animationData.Factor;
				float num = 0.75f + 0.25f * MathUtils.Pow(animationData.Factor, 0.25f);
				dialog.RenderTransform = Matrix.CreateTranslation((0f - dialog.ActualSize.X) / 2f, (0f - dialog.ActualSize.Y) / 2f, 0f) * Matrix.CreateScale(num, num, 1f) * Matrix.CreateTranslation(dialog.ActualSize.X / 2f, dialog.ActualSize.Y / 2f, 0f);
				dialog.ColorTransform = Color.White * factor;
				animationData.CoverRectangle.ColorTransform = Color.White * factor;
				return;
			}
			dialog.RenderTransform = Matrix.Identity;
			dialog.ColorTransform = Color.White;
			animationData.CoverRectangle.ColorTransform = Color.White;
		}

		// Token: 0x04001007 RID: 4103
		public static Dictionary<Dialog, DialogsManager.AnimationData> m_animationData = new Dictionary<Dialog, DialogsManager.AnimationData>();

		// Token: 0x04001008 RID: 4104
		public static List<Dialog> m_dialogs = new List<Dialog>();

		// Token: 0x04001009 RID: 4105
		private static List<Dialog> m_loadingDialogs = new List<Dialog>();

		// Token: 0x0400100A RID: 4106
		public static List<Dialog> m_toRemove = new List<Dialog>();

		// Token: 0x02000660 RID: 1632
		public class AnimationData
		{
			// Token: 0x04002171 RID: 8561
			public float Factor;

			// Token: 0x04002172 RID: 8562
			public int Direction;

			// Token: 0x04002173 RID: 8563
			public RectangleWidget CoverRectangle = new RectangleWidget
			{
				OutlineColor = Color.Transparent,
				FillColor = new Color(0, 0, 0, 192),
				IsHitTestVisible = true
			};
		}
	}
}
