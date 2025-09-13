using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using Engine;

namespace Game.NetWork
{
	// Token: 0x02000453 RID: 1107
	public static class RoomManager
	{
		// Token: 0x1700062B RID: 1579
		// (get) Token: 0x060025BE RID: 9662 RVA: 0x0014311D File Offset: 0x0014131D
		public static RoomInfo CurrentRoom
		{
			get
			{
				return RoomManager._currentRoom;
			}
		}

		// Token: 0x1700062C RID: 1580
		// (get) Token: 0x060025BF RID: 9663 RVA: 0x00143124 File Offset: 0x00141324
		public static List<RoomInfo> DiscoveredRooms
		{
			get
			{
				object lockObject = RoomManager._lockObject;
				List<RoomInfo> result;
				lock (lockObject)
				{
					result = RoomManager._discoveredRooms.ToList<RoomInfo>();
				}
				return result;
			}
		}

		// Token: 0x1400002B RID: 43
		// (add) Token: 0x060025C0 RID: 9664 RVA: 0x0014316C File Offset: 0x0014136C
		// (remove) Token: 0x060025C1 RID: 9665 RVA: 0x001431A0 File Offset: 0x001413A0
		public static event Action<List<RoomInfo>> OnRoomListUpdated;

		// Token: 0x1400002C RID: 44
		// (add) Token: 0x060025C2 RID: 9666 RVA: 0x001431D4 File Offset: 0x001413D4
		// (remove) Token: 0x060025C3 RID: 9667 RVA: 0x00143208 File Offset: 0x00141408
		public static event Action<RoomInfo> OnRoomStatusChanged;

		// Token: 0x060025C4 RID: 9668 RVA: 0x0014323C File Offset: 0x0014143C
		public static Task<RoomCreationResult> CreateRoom(RoomCreationSettings settings)
		{
			RoomManager.<CreateRoom>d__14 <CreateRoom>d__;
			<CreateRoom>d__.<>t__builder = AsyncTaskMethodBuilder<RoomCreationResult>.Create();
			<CreateRoom>d__.settings = settings;
			<CreateRoom>d__.<>1__state = -1;
			<CreateRoom>d__.<>t__builder.Start<RoomManager.<CreateRoom>d__14>(ref <CreateRoom>d__);
			return <CreateRoom>d__.<>t__builder.Task;
		}

		// Token: 0x060025C5 RID: 9669 RVA: 0x00143280 File Offset: 0x00141480
		private static Task<FrpConnectionResult> TryFrpConnection(RoomCreationSettings settings, RoomInfo room)
		{
			RoomManager.<TryFrpConnection>d__15 <TryFrpConnection>d__;
			<TryFrpConnection>d__.<>t__builder = AsyncTaskMethodBuilder<FrpConnectionResult>.Create();
			<TryFrpConnection>d__.settings = settings;
			<TryFrpConnection>d__.room = room;
			<TryFrpConnection>d__.<>1__state = -1;
			<TryFrpConnection>d__.<>t__builder.Start<RoomManager.<TryFrpConnection>d__15>(ref <TryFrpConnection>d__);
			return <TryFrpConnection>d__.<>t__builder.Task;
		}

		// Token: 0x060025C6 RID: 9670 RVA: 0x001432CC File Offset: 0x001414CC
		public static Task CloseCurrentRoom()
		{
			RoomManager.<CloseCurrentRoom>d__16 <CloseCurrentRoom>d__;
			<CloseCurrentRoom>d__.<>t__builder = AsyncTaskMethodBuilder.Create();
			<CloseCurrentRoom>d__.<>1__state = -1;
			<CloseCurrentRoom>d__.<>t__builder.Start<RoomManager.<CloseCurrentRoom>d__16>(ref <CloseCurrentRoom>d__);
			return <CloseCurrentRoom>d__.<>t__builder.Task;
		}

		// Token: 0x060025C7 RID: 9671 RVA: 0x00143308 File Offset: 0x00141508
		public static void CleanupFrpManager()
		{
			try
			{
				if (RoomManager._frpManager != null)
				{
					Log.Information("正在清理FRP管理器...");
					RoomManager._frpManager.StopTunnel();
					RoomManager._frpManager.Dispose();
					RoomManager._frpManager = null;
					Log.Information("FRP管理器已清理");
				}
				WindowsFrpManager.KillAllFrpcProcesses();
			}
			catch (Exception ex)
			{
				Log.Error("清理FRP管理器失败: " + ex.Message);
			}
		}

		// Token: 0x060025C8 RID: 9672 RVA: 0x0014337C File Offset: 0x0014157C
		public static void UpdateRoomInfo()
		{
			if (RoomManager._currentRoom == null)
			{
				return;
			}
			try
			{
				RoomManager._currentRoom.CurrentPlayers = CommonLib.Net.Clients.Count;
				RoomManager._currentRoom.UpdateHeartbeat();
				if (RoomManager._currentRoom.CurrentPlayers >= RoomManager._currentRoom.MaxPlayers)
				{
					RoomManager._currentRoom.Status = RoomStatus.Full;
				}
				else
				{
					RoomManager._currentRoom.Status = RoomStatus.Running;
				}
				Action<RoomInfo> onRoomStatusChanged = RoomManager.OnRoomStatusChanged;
				if (onRoomStatusChanged != null)
				{
					onRoomStatusChanged(RoomManager._currentRoom);
				}
			}
			catch (Exception ex)
			{
				Log.Error("更新房间信息失败: " + ex.Message);
			}
		}

		// Token: 0x060025C9 RID: 9673 RVA: 0x00143424 File Offset: 0x00141624
		public static Task<bool> ConnectToRoom(RoomInfo room, string password = null)
		{
			RoomManager.<ConnectToRoom>d__19 <ConnectToRoom>d__;
			<ConnectToRoom>d__.<>t__builder = AsyncTaskMethodBuilder<bool>.Create();
			<ConnectToRoom>d__.room = room;
			<ConnectToRoom>d__.password = password;
			<ConnectToRoom>d__.<>1__state = -1;
			<ConnectToRoom>d__.<>t__builder.Start<RoomManager.<ConnectToRoom>d__19>(ref <ConnectToRoom>d__);
			return <ConnectToRoom>d__.<>t__builder.Task;
		}

		// Token: 0x060025CA RID: 9674 RVA: 0x0014346F File Offset: 0x0014166F
		private static string GetManualConfigGuide(RoomInfo room)
		{
			return "无法建立公网连接，房间仅限局域网访问。\n\n如需公网访问，请：\n1. 检查网络连接\n2. 确保FRP工具正常运行\n3. 尝试选择其他FRP节点\n4. 检查杀毒软件是否阻止frpc.exe";
		}

		// Token: 0x060025CB RID: 9675 RVA: 0x00143478 File Offset: 0x00141678
		private static Task RegisterRoomToServer(RoomInfo room)
		{
			RoomManager.<RegisterRoomToServer>d__21 <RegisterRoomToServer>d__;
			<RegisterRoomToServer>d__.<>t__builder = AsyncTaskMethodBuilder.Create();
			<RegisterRoomToServer>d__.room = room;
			<RegisterRoomToServer>d__.<>1__state = -1;
			<RegisterRoomToServer>d__.<>t__builder.Start<RoomManager.<RegisterRoomToServer>d__21>(ref <RegisterRoomToServer>d__);
			return <RegisterRoomToServer>d__.<>t__builder.Task;
		}

		// Token: 0x060025CC RID: 9676 RVA: 0x001434BC File Offset: 0x001416BC
		private static Task UnregisterRoomFromServer(RoomInfo room)
		{
			RoomManager.<UnregisterRoomFromServer>d__22 <UnregisterRoomFromServer>d__;
			<UnregisterRoomFromServer>d__.<>t__builder = AsyncTaskMethodBuilder.Create();
			<UnregisterRoomFromServer>d__.room = room;
			<UnregisterRoomFromServer>d__.<>1__state = -1;
			<UnregisterRoomFromServer>d__.<>t__builder.Start<RoomManager.<UnregisterRoomFromServer>d__22>(ref <UnregisterRoomFromServer>d__);
			return <UnregisterRoomFromServer>d__.<>t__builder.Task;
		}

		// Token: 0x0400194A RID: 6474
		private static RoomInfo _currentRoom = null;

		// Token: 0x0400194B RID: 6475
		private static readonly List<RoomInfo> _discoveredRooms = new List<RoomInfo>();

		// Token: 0x0400194C RID: 6476
		private static readonly object _lockObject = new object();

		// Token: 0x0400194D RID: 6477
		private static WindowsFrpManager _frpManager = null;
	}
}
