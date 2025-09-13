using System;
using Engine;

namespace Game.NetWork
{
	// Token: 0x0200045F RID: 1119
	public static class FrpSecurityHelper
	{
		// Token: 0x0600262E RID: 9774 RVA: 0x00144364 File Offset: 0x00142564
		public static string GetWhitelistGuide()
		{
			return "请将frpc.exe添加到杀毒软件白名单:\r\n\r\n1. Windows Defender:\r\n   - 打开 Windows 安全中心\r\n   - 选择 病毒和威胁防护\r\n   - 点击 排除项 -> 添加或删除排除项\r\n   - 添加文件: C:\\Users\\trk\\Desktop\\frp\\bin\\frpc.exe\r\n\r\n2. 360安全卫士:\r\n   - 打开 360安全卫士\r\n   - 选择 信任与阻止 -> 信任区\r\n   - 添加信任文件\r\n\r\n3. 火绒安全:\r\n   - 打开 火绒安全软件\r\n   - 选择 信任区管理\r\n   - 添加信任文件\r\n\r\n4. 腾讯电脑管家:\r\n   - 打开 腾讯电脑管家\r\n   - 选择 病毒查杀 -> 信任区\r\n   - 添加信任文件\r\n\r\n添加完成后请重启游戏。";
		}

		// Token: 0x0600262F RID: 9775 RVA: 0x0014436B File Offset: 0x0014256B
		public static string GetPermissionGuide()
		{
			return "FRP工具需要网络访问权限:\r\n\r\n1. 以管理员身份运行游戏\r\n2. 确保Windows防火墙允许frpc.exe访问网络\r\n3. 检查网络代理设置\r\n\r\n如果问题仍然存在，请联系技术支持。";
		}

		// Token: 0x06002630 RID: 9776 RVA: 0x00144374 File Offset: 0x00142574
		public static bool PrepareSecurityEnvironment()
		{
			FrpcStatus status = WindowsFrpManager.DetectFrpcStatus();
			switch (status)
			{
			case FrpcStatus.Available:
				Log.Information("FRPC可用");
				return true;
			case FrpcStatus.Blocked:
				Log.Warning("FRPC被杀毒软件阻止");
				FrpSecurityHelper.ShowAntivirusDialog();
				return false;
			case FrpcStatus.Missing:
				Log.Error("FRPC文件不存在");
				FrpSecurityHelper.ShowMissingFileDialog();
				return false;
			case FrpcStatus.PermissionDenied:
				Log.Warning("FRPC权限不足");
				FrpSecurityHelper.ShowPermissionDialog();
				return false;
			default:
				Log.Error(string.Format("未知的FRPC状态: {0}", status));
				return false;
			}
		}

		// Token: 0x06002631 RID: 9777 RVA: 0x001443F4 File Offset: 0x001425F4
		private static void ShowMissingFileDialog()
		{
			DialogsManager.ShowDialog(null, new MessageDialog("FRP工具缺失", "未找到FRP工具文件:\n" + WindowsFrpManager.FrpcPath + "\n\n请确保文件存在后重试。", "确定", null, null));
		}

		// Token: 0x06002632 RID: 9778 RVA: 0x00144421 File Offset: 0x00142621
		private static void ShowAntivirusDialog()
		{
			DialogsManager.ShowDialog(null, new MessageDialog("FRP工具被阻止", "检测到frpc.exe被杀毒软件阻止。\n\n请将其添加到白名单后重试。", "查看指导", "我知道了", delegate(MessageDialogButton button)
			{
				if (button == MessageDialogButton.Button1)
				{
					FrpSecurityHelper.ShowWhitelistGuide();
				}
			}));
		}

		// Token: 0x06002633 RID: 9779 RVA: 0x00144461 File Offset: 0x00142661
		private static void ShowPermissionDialog()
		{
			DialogsManager.ShowDialog(null, new MessageDialog("权限不足", "FRP工具权限不足。\n\n请以管理员身份运行游戏或检查防火墙设置。", "查看指导", "我知道了", delegate(MessageDialogButton button)
			{
				if (button == MessageDialogButton.Button1)
				{
					FrpSecurityHelper.ShowPermissionGuideDialog();
				}
			}));
		}

		// Token: 0x06002634 RID: 9780 RVA: 0x001444A1 File Offset: 0x001426A1
		private static void ShowWhitelistGuide()
		{
			DialogsManager.ShowDialog(null, new MessageDialog("杀毒软件白名单设置", FrpSecurityHelper.GetWhitelistGuide(), "我知道了", null, null));
		}

		// Token: 0x06002635 RID: 9781 RVA: 0x001444BF File Offset: 0x001426BF
		private static void ShowPermissionGuideDialog()
		{
			DialogsManager.ShowDialog(null, new MessageDialog("权限设置指导", FrpSecurityHelper.GetPermissionGuide(), "我知道了", null, null));
		}
	}
}
