using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Net;
using System.Text;
using System.Xml.Linq;
using Engine;
using Engine.Graphics;
using Engine.Media;
using Game.NetWork;
using Game.NetWork.Packages;

namespace Game
{
	// Token: 0x0200018C RID: 396
	public class GameLoadingScreen : Screen
	{
		// Token: 0x060009F5 RID: 2549 RVA: 0x00066A58 File Offset: 0x00064C58
		public GameLoadingScreen()
		{
			XElement node = ContentManager.Get<XElement>("Screens/GameLoadingScreen", null);
			base.LoadContents(this, node);
			this.m_stateMachine.AddState("WaitingForFadeIn", null, delegate
			{
				if (!ScreensManager.IsAnimating)
				{
					if (string.IsNullOrEmpty(this.m_worldSnapshotName))
					{
						this.SetSpwanDialogMessage("连接服务器", 0.2f);
						if (this.m_serverEndPoint != null)
						{
							CommonLib.Net.ConnectServer(this.m_serverEndPoint, this.m_password);
							DialogsManager.ShowDialog(this, this.spawnDialog);
							this.m_stateMachine.TransitionTo("WaitServerReply");
							CommonLib.Net.OnRecieve += this.Hanlde;
							return;
						}
						this.m_stateMachine.TransitionTo("Loading");
						return;
					}
					else
					{
						this.m_stateMachine.TransitionTo("RestoringSnapshot");
					}
				}
			}, null);
			this.m_stateMachine.AddState("WaitServerReply", delegate
			{
				this.timer = Stopwatch.StartNew();
			}, delegate
			{
				this.SetSpwanDialogMessage("等待服务器响应", 0.25f);
				if (CommonLib.Net.CurrentStage == NetNode.Stage.WaitForClientList)
				{
					if (this.timer.ElapsedMilliseconds >= 10000L)
					{
						CommonLib.Net.Stop("连接超时");
						return;
					}
				}
				else
				{
					if (CommonLib.Net.CurrentStage == NetNode.Stage.Connected)
					{
						this.m_stateMachine.TransitionTo("Loading");
						return;
					}
					CommonLib.Net.Stop("连接断开");
				}
			}, delegate
			{
				if (CommonLib.Net.CurrentStage == NetNode.Stage.Connected)
				{
					CommonLib.Net.QueuePackage(new ClientPackage(CommonLib.Net.Self.ID, ClientState.Connected));
				}
			});
			this.m_stateMachine.AddState("Loading", null, delegate
			{
				if (this.m_serverEndPoint != null)
				{
					this.SetSpwanDialogMessage("等待Project和材质", 0.4f);
					if (this.IsServerReply)
					{
						this.m_stateMachine.TransitionTo("LoadServerReply");
					}
					if (!CommonLib.Net.IsConnected)
					{
						CommonLib.Net.Stop("与服务器连接断开");
						return;
					}
				}
				else
				{
					ContainerWidget gamesWidget = ScreensManager.FindScreen<GameScreen>("Game").Children.Find<ContainerWidget>("GamesWidget", true);
					GameManager.LoadProject(this.m_worldInfo, gamesWidget, true);
					if (this.IsAdventureRestart && CommonLib.WorkType == WorkType.Client)
					{
						CommonLib.Net.QueuePackage(new ComponentPlayerPackage(CommonLib.MainPlayer, ComponentPlayerPackage.PlayerAction.IntoPlaying));
					}
					ScreensManager.SwitchScreen("Game", Array.Empty<object>());
				}
			}, delegate
			{
				this.IsServerReply = false;
			});
			this.m_stateMachine.AddState("LoadServerReply", null, delegate
			{
				this.SetSpwanDialogMessage("加载服务器Project", 0.6f);
				if (CommonLib.Net.CurrentStage == NetNode.Stage.Connected)
				{
					GameManager.LoadProject(this.m_projectXmlData, ScreensManager.FindScreen<GameScreen>("Game").Children.Find<ContainerWidget>("GamesWidget", true), true);
					ScreensManager.SwitchScreen("Game", Array.Empty<object>());
					this.m_projectXmlData = null;
					this.m_blockTextureData = null;
					this.IsServerReply = false;
					this.existBlockTexture = false;
				}
			}, null);
			this.m_stateMachine.AddState("RestoringSnapshot", null, delegate
			{
				GameManager.DisposeProject();
				WorldsManager.RestoreWorldFromSnapshot(this.m_worldInfo.DirectoryName, this.m_worldSnapshotName);
				this.m_stateMachine.TransitionTo("Loading");
			}, null);
		}

		// Token: 0x060009F6 RID: 2550 RVA: 0x00066B6C File Offset: 0x00064D6C
		public void Hanlde(NetNode node, IEnumerable<IPackage> packages)
		{
			foreach (IPackage p in packages)
			{
				if (p is ClientPackage || p is ProjectPackage)
				{
					try
					{
						p.Handle(null, node, false);
						continue;
					}
					catch (Exception e)
					{
						Log.Error(string.Format("[{0}]{1}", p.GetType().Name, e.Message));
						continue;
					}
				}
				CommonLib.Net.AddPendingHanldePackage(p);
			}
		}

		// Token: 0x060009F7 RID: 2551 RVA: 0x00066C04 File Offset: 0x00064E04
		public void ReplyCall(bool hasTexure, byte[] textureData, byte[] projectData)
		{
			CommonLib.Net.OnRecieve -= this.Hanlde;
			this.IsServerReply = true;
			if (hasTexure)
			{
				if (CommonLib.BlockTexture != null)
				{
					CommonLib.BlockTexture.Dispose();
				}
				CommonLib.BlockTexture = Texture2D.Load(Image.Load(new MemoryStream(textureData)), 1);
			}
			this.m_projectXmlData = projectData;
		}

		// Token: 0x060009F8 RID: 2552 RVA: 0x00066C60 File Offset: 0x00064E60
		public void SetSpwanDialogMessage(string msg, float Progress)
		{
			this.builder.Clear();
			this.builder.Append(msg);
			int d = (int)Time.RealTime;
			switch (d % 4)
			{
			case 1:
				this.builder.Append(".");
				break;
			case 2:
				this.builder.Append("..");
				break;
			case 3:
				this.builder.Append("...");
				break;
			}
			this.spawnDialog.LargeMessage = this.builder.ToString();
			this.spawnDialog.Progress = Progress;
		}

		// Token: 0x060009F9 RID: 2553 RVA: 0x00066D00 File Offset: 0x00064F00
		public override void Update()
		{
			if (base.Input.Back || base.Input.Cancel)
			{
				ScreensManager.SwitchScreen(ScreensManager.PreviousScreen, Array.Empty<object>());
			}
			try
			{
				GameManager.UpdateProject();
				this.m_stateMachine.Update();
			}
			catch (Exception e)
			{
				Log.Error(e);
				ScreensManager.SwitchScreen(ScreensManager.PreviousScreen, Array.Empty<object>());
				DialogsManager.ShowDialog(null, new MessageDialog(LanguageControl.Get(GameLoadingScreen.fName, 1), ExceptionManager.MakeFullErrorMessage(e), LanguageControl.Get(new string[]
				{
					"Usual",
					"ok"
				}), null, null));
			}
		}

		// Token: 0x060009FA RID: 2554 RVA: 0x00066DAC File Offset: 0x00064FAC
		public override void Leave()
		{
			DialogsManager.HideDialog(this.spawnDialog);
		}

		// Token: 0x060009FB RID: 2555 RVA: 0x00066DBC File Offset: 0x00064FBC
		public override void Enter(object[] parameters)
		{
			if (CommonLib.WorkType == WorkType.Local)
			{
				CommonLib.Net.StartLocal();
			}
			if (parameters.Length < 3)
			{
				this.m_worldInfo = (WorldInfo)parameters[0];
				this.m_worldSnapshotName = (string)parameters[1];
				this.m_serverEndPoint = null;
				this.IsAdventureRestart = (this.m_worldSnapshotName == "AdventureRestart");
			}
			else
			{
				this.m_worldSnapshotName = null;
				this.m_serverEndPoint = (IPEndPoint)parameters[2];
				if (parameters.Length == 4)
				{
					this.m_password = (string)parameters[3];
				}
			}
			this.m_stateMachine.TransitionTo("WaitingForFadeIn");
			ProgressManager.UpdateProgress("Loading World", 0f);
		}

		// Token: 0x04000605 RID: 1541
		public WorldInfo m_worldInfo;

		// Token: 0x04000606 RID: 1542
		public string m_worldSnapshotName;

		// Token: 0x04000607 RID: 1543
		public StateMachine m_stateMachine = new StateMachine();

		// Token: 0x04000608 RID: 1544
		public static string fName = "GameLoadingScreen";

		// Token: 0x04000609 RID: 1545
		public UnSeasonSpawnDialog spawnDialog = new UnSeasonSpawnDialog();

		// Token: 0x0400060A RID: 1546
		private IPEndPoint m_serverEndPoint;

		// Token: 0x0400060B RID: 1547
		public byte[] m_projectXmlData;

		// Token: 0x0400060C RID: 1548
		public byte[] m_blockTextureData;

		// Token: 0x0400060D RID: 1549
		public bool IsServerReply;

		// Token: 0x0400060E RID: 1550
		public bool existBlockTexture;

		// Token: 0x0400060F RID: 1551
		private string m_password;

		// Token: 0x04000610 RID: 1552
		private bool IsAdventureRestart;

		// Token: 0x04000611 RID: 1553
		private Stopwatch timer;

		// Token: 0x04000612 RID: 1554
		private StringBuilder builder = new StringBuilder();
	}
}
