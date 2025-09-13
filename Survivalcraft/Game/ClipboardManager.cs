using System;
using System.Windows.Forms;

namespace Game
{
	// Token: 0x02000290 RID: 656
	public static class ClipboardManager
	{
		// Token: 0x170002F3 RID: 755
		// (get) Token: 0x060017B3 RID: 6067 RVA: 0x000DE836 File Offset: 0x000DCA36
		// (set) Token: 0x060017B4 RID: 6068 RVA: 0x000DE840 File Offset: 0x000DCA40
		public static string ClipboardString
		{
			get
			{
				return Clipboard.GetText();
			}
			set
			{
				try
				{
					Clipboard.SetText(value);
				}
				catch (Exception e)
				{
					DialogsManager.Alert("复制文本失败：" + e.Message, null);
				}
			}
		}
	}
}
