using System;
using System.Collections.Generic;
using System.Linq;
using Engine;
using Game.NetWork;
using Game.NetWork.Packages;
using GameEntitySystem;
using TemplatesDatabase;

namespace Game
{
	// Token: 0x020003FB RID: 1019
	public class SubsystemGameWidgets : Subsystem, IUpdateable
	{
		// Token: 0x17000553 RID: 1363
		// (get) Token: 0x060022B1 RID: 8881 RVA: 0x001370F4 File Offset: 0x001352F4
		// (set) Token: 0x060022B2 RID: 8882 RVA: 0x001370FC File Offset: 0x001352FC
		public GamesWidget GamesWidget { get; set; }

		// Token: 0x17000554 RID: 1364
		// (get) Token: 0x060022B3 RID: 8883 RVA: 0x00137105 File Offset: 0x00135305
		public ReadOnlyList<GameWidget> GameWidgets
		{
			get
			{
				return new ReadOnlyList<GameWidget>(this.m_gameWidgets);
			}
		}

		// Token: 0x17000555 RID: 1365
		// (get) Token: 0x060022B4 RID: 8884 RVA: 0x00137112 File Offset: 0x00135312
		// (set) Token: 0x060022B5 RID: 8885 RVA: 0x0013711A File Offset: 0x0013531A
		public SubsystemTerrain SubsystemTerrain { get; set; }

		// Token: 0x17000556 RID: 1366
		// (get) Token: 0x060022B6 RID: 8886 RVA: 0x00137123 File Offset: 0x00135323
		public UpdateOrder UpdateOrder
		{
			get
			{
				return UpdateOrder.Views;
			}
		}

		// Token: 0x17000557 RID: 1367
		// (get) Token: 0x060022B7 RID: 8887 RVA: 0x0013712A File Offset: 0x0013532A
		public List<string> PlayerMessages
		{
			get
			{
				return new List<string>(this.m_playerMessages);
			}
		}

		// Token: 0x14000026 RID: 38
		// (add) Token: 0x060022B8 RID: 8888 RVA: 0x00137138 File Offset: 0x00135338
		// (remove) Token: 0x060022B9 RID: 8889 RVA: 0x00137170 File Offset: 0x00135370
		public event Action<string> OnMessageRecieved;

		// Token: 0x060022BA RID: 8890 RVA: 0x001371A8 File Offset: 0x001353A8
		public void AddMessage(string msg, string playerName = null, byte type = 0, List<byte> toClients = null)
		{
			string[] arr = base.Project.FindSubsystem<SubsystemGameInfo>().WorldSettings.KeywordBlocking.Split(new char[]
			{
				';'
			}, StringSplitOptions.None);
			foreach (string block in arr)
			{
				if (!string.IsNullOrEmpty(block))
				{
					msg = msg.Replace(block, "*");
				}
			}
			CommonLib.Net.QueuePackage(new MessagePackage(playerName, msg, type, toClients));
			if (toClients != null && CommonLib.MainPlayer != null && CommonLib.MainPlayer.PlayerData.ClientId != null)
			{
				toClients.Add(CommonLib.MainPlayer.PlayerData.ClientId.Value);
			}
			this.AddNetMessage(msg, playerName, type, toClients, false);
		}

		// Token: 0x060022BB RID: 8891 RVA: 0x0013726C File Offset: 0x0013546C
		public void AddNetMessage(string msg, string playerName = null, byte type = 0, List<byte> toClients = null, bool external = false)
		{
			string typeStr = "";
			if (type != 1)
			{
				if (type == 2)
				{
					typeStr = "<c=Violet>[私]</c>";
				}
			}
			else
			{
				typeStr = "<c=blue>[队]</c>";
			}
			string message = string.Format("{0}{1}{2}", typeStr, (playerName == null) ? "<c=red>[系统]</c>" : ("[" + playerName + "]"), msg);
			if (toClients != null && toClients.Count > 0 && toClients.Contains(CommonLib.Net.Self.ID))
			{
				this.insert(message, type, external);
				return;
			}
			if (type == 0)
			{
				this.insert(message, 0, external);
			}
		}

		// Token: 0x060022BC RID: 8892 RVA: 0x001372FC File Offset: 0x001354FC
		public void insert(string msg, byte type = 0, bool external = false)
		{
			if (type == 0)
			{
				while (this.m_playerMessages.Count >= 200)
				{
					this.m_playerMessages.Dequeue();
				}
				this.m_playerMessages.Enqueue(msg);
			}
			if (!external)
			{
				Log.Information(msg);
			}
			Action<string> onMessageRecieved = this.OnMessageRecieved;
			if (onMessageRecieved == null)
			{
				return;
			}
			onMessageRecieved(msg);
		}

		// Token: 0x060022BD RID: 8893 RVA: 0x00137354 File Offset: 0x00135554
		public float CalculateSquaredDistanceFromNearestView(Vector3 p)
		{
			float num = float.MaxValue;
			foreach (GameWidget gameWidget in this.m_gameWidgets)
			{
				float num2 = Vector3.DistanceSquared(p, gameWidget.ActiveCamera.ViewPosition);
				if (num2 < num)
				{
					num = num2;
				}
			}
			return num;
		}

		// Token: 0x060022BE RID: 8894 RVA: 0x001373C0 File Offset: 0x001355C0
		public float CalculateDistanceFromNearestView(Vector3 p)
		{
			return MathUtils.Sqrt(this.CalculateSquaredDistanceFromNearestView(p));
		}

		// Token: 0x060022BF RID: 8895 RVA: 0x001373D0 File Offset: 0x001355D0
		public void Update(float dt)
		{
			foreach (GameWidget gameWidget in this.GameWidgets)
			{
				gameWidget.ActiveCamera.Update(Time.FrameDuration);
			}
		}

		// Token: 0x060022C0 RID: 8896 RVA: 0x00137430 File Offset: 0x00135630
		public override void Load(ValuesDictionary valuesDictionary)
		{
			this.m_subsystemPlayers = base.Project.FindSubsystem<SubsystemPlayers>(true);
			this.SubsystemTerrain = base.Project.FindSubsystem<SubsystemTerrain>(true);
			this.m_subsystemPlayers.PlayerAdded += delegate(PlayerData playerData)
			{
				this.AddGameWidgetForPlayer(playerData);
			};
			this.m_subsystemPlayers.PlayerRemoved += delegate(PlayerData playerData)
			{
				if (playerData.GameWidget != null)
				{
					this.RemoveGameWidget(playerData.GameWidget);
				}
			};
			if (CommonLib.MainPlayer != null)
			{
				this.MainPlayerData = CommonLib.MainPlayer.PlayerData;
			}
			this.GamesWidget = valuesDictionary.GetValue<GamesWidget>("GamesWidget");
			foreach (PlayerData playersDatum in this.m_subsystemPlayers.PlayersData)
			{
				this.AddGameWidgetForPlayer(playersDatum);
			}
		}

		// Token: 0x060022C1 RID: 8897 RVA: 0x00137508 File Offset: 0x00135708
		public override void Save(ValuesDictionary valuesDictionary)
		{
		}

		// Token: 0x060022C2 RID: 8898 RVA: 0x0013750C File Offset: 0x0013570C
		public override void Dispose()
		{
			GameWidget[] array = this.GameWidgets.ToArray<GameWidget>();
			foreach (GameWidget gameWidget in array)
			{
				this.RemoveGameWidget(gameWidget);
				gameWidget.Dispose();
			}
		}

		// Token: 0x060022C3 RID: 8899 RVA: 0x0013754C File Offset: 0x0013574C
		public void AddGameWidgetForPlayer(PlayerData playerData)
		{
			GameWidget gameWidget = new GameWidget(playerData, playerData.PlayerIndex);
			this.m_gameWidgets.Add(gameWidget);
			this.GamesWidget.Children.Add(gameWidget);
			playerData.GameWidget = gameWidget;
		}

		// Token: 0x060022C4 RID: 8900 RVA: 0x0013758A File Offset: 0x0013578A
		public void RemoveGameWidget(GameWidget gameWidget)
		{
			this.m_gameWidgets.Remove(gameWidget);
			this.GamesWidget.Children.Remove(gameWidget);
		}

		// Token: 0x040017F8 RID: 6136
		public const int MaxMassageCount = 200;

		// Token: 0x040017F9 RID: 6137
		public SubsystemPlayers m_subsystemPlayers;

		// Token: 0x040017FA RID: 6138
		public List<GameWidget> m_gameWidgets = new List<GameWidget>();

		// Token: 0x040017FB RID: 6139
		public GameWidget mainPlayerWidget;

		// Token: 0x040017FE RID: 6142
		private Queue<string> m_playerMessages = new Queue<string>();

		// Token: 0x04001800 RID: 6144
		public PlayerData MainPlayerData;
	}
}
