using System;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using Engine;

namespace Game.NetWork
{
	// Token: 0x0200045E RID: 1118
	public class WindowsFrpManager : IDisposable
	{
		// Token: 0x17000648 RID: 1608
		// (get) Token: 0x0600261C RID: 9756 RVA: 0x00143D34 File Offset: 0x00141F34
		public static string FrpcPath
		{
			get
			{
				string frpcPath;
				try
				{
					frpcPath = FrpResourceManager.GetFrpcPath();
				}
				catch (FileNotFoundException)
				{
					throw new InvalidOperationException("frpc.exe不可用，需要先下载");
				}
				return frpcPath;
			}
		}

		// Token: 0x1400002D RID: 45
		// (add) Token: 0x0600261D RID: 9757 RVA: 0x00143D68 File Offset: 0x00141F68
		// (remove) Token: 0x0600261E RID: 9758 RVA: 0x00143DA0 File Offset: 0x00141FA0
		public event Action<FrpConnectionStatus, string> OnStatusChanged;

		// Token: 0x17000649 RID: 1609
		// (get) Token: 0x0600261F RID: 9759 RVA: 0x00143DD5 File Offset: 0x00141FD5
		// (set) Token: 0x06002620 RID: 9760 RVA: 0x00143DDD File Offset: 0x00141FDD
		public FrpConnectionStatus Status { get; private set; }

		// Token: 0x06002621 RID: 9761 RVA: 0x00143DE8 File Offset: 0x00141FE8
		public static FrpcStatus DetectFrpcStatus()
		{
			FrpcStatus result;
			try
			{
				if (!File.Exists(WindowsFrpManager.FrpcPath))
				{
					result = FrpcStatus.Missing;
				}
				else
				{
					Process testProcess = new Process
					{
						StartInfo = new ProcessStartInfo
						{
							FileName = WindowsFrpManager.FrpcPath,
							Arguments = "--version",
							UseShellExecute = false,
							CreateNoWindow = true,
							RedirectStandardOutput = true,
							RedirectStandardError = true
						}
					};
					testProcess.Start();
					if (testProcess.WaitForExit(5000))
					{
						result = FrpcStatus.Available;
					}
					else
					{
						testProcess.Kill();
						result = FrpcStatus.Blocked;
					}
				}
			}
			catch (Win32Exception ex)
			{
				Log.Warning("FRPC被阻止: " + ex.Message);
				result = FrpcStatus.Blocked;
			}
			catch (UnauthorizedAccessException ex2)
			{
				Log.Warning("FRPC权限不足: " + ex2.Message);
				result = FrpcStatus.PermissionDenied;
			}
			catch (Exception ex3)
			{
				Log.Error("检测FRPC状态失败: " + ex3.Message);
				result = FrpcStatus.Missing;
			}
			return result;
		}

		// Token: 0x06002622 RID: 9762 RVA: 0x00143EE8 File Offset: 0x001420E8
		public Task<FrpConnectionResult> CreateTunnel(int localPort, FrpNode node, string roomId)
		{
			WindowsFrpManager.<CreateTunnel>d__15 <CreateTunnel>d__;
			<CreateTunnel>d__.<>t__builder = AsyncTaskMethodBuilder<FrpConnectionResult>.Create();
			<CreateTunnel>d__.<>4__this = this;
			<CreateTunnel>d__.localPort = localPort;
			<CreateTunnel>d__.node = node;
			<CreateTunnel>d__.roomId = roomId;
			<CreateTunnel>d__.<>1__state = -1;
			<CreateTunnel>d__.<>t__builder.Start<WindowsFrpManager.<CreateTunnel>d__15>(ref <CreateTunnel>d__);
			return <CreateTunnel>d__.<>t__builder.Task;
		}

		// Token: 0x06002623 RID: 9763 RVA: 0x00143F44 File Offset: 0x00142144
		private Task<FrpConnectionResult> StartFrpcProcess()
		{
			WindowsFrpManager.<StartFrpcProcess>d__16 <StartFrpcProcess>d__;
			<StartFrpcProcess>d__.<>t__builder = AsyncTaskMethodBuilder<FrpConnectionResult>.Create();
			<StartFrpcProcess>d__.<>4__this = this;
			<StartFrpcProcess>d__.<>1__state = -1;
			<StartFrpcProcess>d__.<>t__builder.Start<WindowsFrpManager.<StartFrpcProcess>d__16>(ref <StartFrpcProcess>d__);
			return <StartFrpcProcess>d__.<>t__builder.Task;
		}

		// Token: 0x06002624 RID: 9764 RVA: 0x00143F88 File Offset: 0x00142188
		private Task<FrpConnectionResult> WaitForConnection(int timeoutMs)
		{
			WindowsFrpManager.<WaitForConnection>d__17 <WaitForConnection>d__;
			<WaitForConnection>d__.<>t__builder = AsyncTaskMethodBuilder<FrpConnectionResult>.Create();
			<WaitForConnection>d__.<>4__this = this;
			<WaitForConnection>d__.timeoutMs = timeoutMs;
			<WaitForConnection>d__.<>1__state = -1;
			<WaitForConnection>d__.<>t__builder.Start<WindowsFrpManager.<WaitForConnection>d__17>(ref <WaitForConnection>d__);
			return <WaitForConnection>d__.<>t__builder.Task;
		}

		// Token: 0x06002625 RID: 9765 RVA: 0x00143FD3 File Offset: 0x001421D3
		private void OnOutputReceived(object sender, DataReceivedEventArgs e)
		{
			if (!string.IsNullOrEmpty(e.Data))
			{
				Log.Information("FRPC输出: " + e.Data);
				this.ParseFrpcOutput(e.Data);
			}
		}

		// Token: 0x06002626 RID: 9766 RVA: 0x00144003 File Offset: 0x00142203
		private void OnErrorReceived(object sender, DataReceivedEventArgs e)
		{
			if (!string.IsNullOrEmpty(e.Data))
			{
				Log.Warning("FRPC错误: " + e.Data);
			}
		}

		// Token: 0x06002627 RID: 9767 RVA: 0x00144027 File Offset: 0x00142227
		private void OnProcessExited(object sender, EventArgs e)
		{
			Log.Information("FRPC进程已退出");
			this.SetStatus(FrpConnectionStatus.Disconnected, "连接已断开");
		}

		// Token: 0x06002628 RID: 9768 RVA: 0x00144040 File Offset: 0x00142240
		private void ParseFrpcOutput(string output)
		{
			if (output.Contains("start proxy success"))
			{
				this.SetStatus(FrpConnectionStatus.Connected, "隧道已建立");
				Log.Information("FRP代理启动成功: " + output);
				return;
			}
			if (output.Contains("login to server success"))
			{
				this.SetStatus(FrpConnectionStatus.Connecting, "登录成功，正在建立隧道...");
				Log.Information("FRP服务器登录成功: " + output);
				return;
			}
			if (output.Contains("error") || output.Contains("failed"))
			{
				Log.Warning("FRP输出包含错误信息: " + output);
			}
		}

		// Token: 0x06002629 RID: 9769 RVA: 0x001440CB File Offset: 0x001422CB
		private void SetStatus(FrpConnectionStatus status, string message)
		{
			this.Status = status;
			Action<FrpConnectionStatus, string> onStatusChanged = this.OnStatusChanged;
			if (onStatusChanged == null)
			{
				return;
			}
			onStatusChanged(status, message);
		}

		// Token: 0x0600262A RID: 9770 RVA: 0x001440E8 File Offset: 0x001422E8
		public void StopTunnel()
		{
			try
			{
				if (this.frpcProcess != null)
				{
					if (!this.frpcProcess.HasExited)
					{
						Log.Information(string.Format("正在终止FRPC进程 (PID: {0})...", this.frpcProcess.Id));
						this.frpcProcess.CloseMainWindow();
						if (!this.frpcProcess.WaitForExit(2000))
						{
							Log.Warning("FRPC进程未响应优雅关闭，强制终止...");
							this.frpcProcess.Kill();
							if (!this.frpcProcess.WaitForExit(3000))
							{
								Log.Error("无法终止FRPC进程，可能需要手动结束");
							}
							else
							{
								Log.Information("FRPC进程已被强制终止");
							}
						}
						else
						{
							Log.Information("FRPC进程已优雅退出");
						}
					}
					this.frpcProcess.Dispose();
					this.frpcProcess = null;
				}
				if (!string.IsNullOrEmpty(this.configPath))
				{
					FrpConfigGenerator.CleanupConfig(this.configPath);
					this.configPath = null;
				}
				this.SetStatus(FrpConnectionStatus.Disconnected, "隧道已关闭");
				Log.Information("FRP隧道已停止");
			}
			catch (Exception ex)
			{
				Log.Error("停止FRP隧道失败: " + ex.Message);
				try
				{
					Process process = this.frpcProcess;
					if (process != null)
					{
						process.Dispose();
					}
					this.frpcProcess = null;
				}
				catch
				{
				}
			}
		}

		// Token: 0x0600262B RID: 9771 RVA: 0x00144230 File Offset: 0x00142430
		public void Dispose()
		{
			if (!this.isDisposed)
			{
				this.StopTunnel();
				Process process = this.frpcProcess;
				if (process != null)
				{
					process.Dispose();
				}
				this.isDisposed = true;
			}
		}

		// Token: 0x0600262C RID: 9772 RVA: 0x00144258 File Offset: 0x00142458
		public static void KillAllFrpcProcesses()
		{
			try
			{
				Log.Information("正在查找并清理所有FRPC进程...");
				Process[] processes = Process.GetProcessesByName("frpc");
				if (processes.Length != 0)
				{
					Log.Information(string.Format("发现 {0} 个FRPC进程", processes.Length));
					foreach (Process process in processes)
					{
						try
						{
							if (!process.HasExited)
							{
								Log.Information(string.Format("终止FRPC进程 (PID: {0})", process.Id));
								process.Kill();
								process.WaitForExit(2000);
							}
							process.Dispose();
						}
						catch (Exception ex)
						{
							Log.Warning(string.Format("清理FRPC进程失败 (PID: {0}): {1}", process.Id, ex.Message));
						}
					}
					Log.Information("FRPC进程清理完成");
				}
				else
				{
					Log.Information("未发现运行中的FRPC进程");
				}
			}
			catch (Exception ex2)
			{
				Log.Error("清理FRPC进程时发生错误: " + ex2.Message);
			}
		}

		// Token: 0x04001981 RID: 6529
		private Process frpcProcess;

		// Token: 0x04001982 RID: 6530
		private string configPath;

		// Token: 0x04001983 RID: 6531
		private FrpNode currentNode;

		// Token: 0x04001984 RID: 6532
		private string currentTunnelId;

		// Token: 0x04001985 RID: 6533
		private bool isDisposed;
	}
}
