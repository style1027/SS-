using System;

namespace Game.NetWork
{
	// Token: 0x02000460 RID: 1120
	public static class FrpErrorHandler
	{
		// Token: 0x06002636 RID: 9782 RVA: 0x001444E0 File Offset: 0x001426E0
		public static void HandleFrpError(FrpError error)
		{
			string title = "FRP连接错误";
			string message = FrpErrorHandler.GetErrorMessage(error);
			DialogsManager.ShowDialog(null, new MessageDialog(title, message, "确定", FrpErrorHandler.GetSecondaryButton(error.Type), delegate(MessageDialogButton button)
			{
				if (button == MessageDialogButton.Button2)
				{
					FrpErrorHandler.HandleSecondaryAction(error.Type);
				}
			}));
		}

		// Token: 0x06002637 RID: 9783 RVA: 0x0014453C File Offset: 0x0014273C
		private static string GetErrorMessage(FrpError error)
		{
			switch (error.Type)
			{
			case FrpErrorType.ProcessBlocked:
				return "frpc.exe被杀毒软件阻止，请添加到白名单后重试。";
			case FrpErrorType.NetworkError:
				return "网络连接失败，请检查网络设置或选择其他节点。";
			case FrpErrorType.ServerFull:
				return "当前节点已满，请选择其他节点重试。";
			case FrpErrorType.AuthFailed:
				return "认证失败，请检查节点配置或联系管理员。";
			case FrpErrorType.ConfigError:
				return "配置文件错误，请重试或联系技术支持。";
			case FrpErrorType.PermissionDenied:
				return "权限不足，请以管理员身份运行游戏。";
			default:
				return "未知错误: " + error.Message;
			}
		}

		// Token: 0x06002638 RID: 9784 RVA: 0x001445A4 File Offset: 0x001427A4
		private static string GetSecondaryButton(FrpErrorType errorType)
		{
			if (errorType == FrpErrorType.ProcessBlocked || errorType == FrpErrorType.PermissionDenied)
			{
				return "查看指导";
			}
			return null;
		}

		// Token: 0x06002639 RID: 9785 RVA: 0x001445B4 File Offset: 0x001427B4
		private static void HandleSecondaryAction(FrpErrorType errorType)
		{
			if (errorType == FrpErrorType.ProcessBlocked)
			{
				DialogsManager.ShowDialog(null, new MessageDialog("杀毒软件白名单设置", FrpSecurityHelper.GetWhitelistGuide(), "我知道了", null, null));
				return;
			}
			if (errorType != FrpErrorType.PermissionDenied)
			{
				return;
			}
			DialogsManager.ShowDialog(null, new MessageDialog("权限设置指导", FrpSecurityHelper.GetPermissionGuide(), "我知道了", null, null));
		}
	}
}
