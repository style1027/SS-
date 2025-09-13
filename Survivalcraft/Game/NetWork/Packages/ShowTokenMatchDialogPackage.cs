using System;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;

namespace Game.NetWork.Packages
{
	// Token: 0x02000482 RID: 1154
	public class ShowTokenMatchDialogPackage : IPackage
	{
		// Token: 0x170006D5 RID: 1749
		// (get) Token: 0x0600283F RID: 10303 RVA: 0x0014D8C9 File Offset: 0x0014BAC9
		public byte ID
		{
			get
			{
				return 39;
			}
		}

		// Token: 0x170006D6 RID: 1750
		// (get) Token: 0x06002840 RID: 10304 RVA: 0x0014D8CD File Offset: 0x0014BACD
		// (set) Token: 0x06002841 RID: 10305 RVA: 0x0014D8D5 File Offset: 0x0014BAD5
		public Client To { get; set; }

		// Token: 0x170006D7 RID: 1751
		// (get) Token: 0x06002842 RID: 10306 RVA: 0x0014D8DE File Offset: 0x0014BADE
		// (set) Token: 0x06002843 RID: 10307 RVA: 0x0014D8E6 File Offset: 0x0014BAE6
		public Client Except { get; set; }

		// Token: 0x170006D8 RID: 1752
		// (get) Token: 0x06002844 RID: 10308 RVA: 0x0014D8EF File Offset: 0x0014BAEF
		// (set) Token: 0x06002845 RID: 10309 RVA: 0x0014D8F7 File Offset: 0x0014BAF7
		public Client From { get; set; }

		// Token: 0x170006D9 RID: 1753
		// (get) Token: 0x06002846 RID: 10310 RVA: 0x0014D900 File Offset: 0x0014BB00
		public ClientState MinNeedState
		{
			get
			{
				return ClientState.ProjectLoaded;
			}
		}

		// Token: 0x170006DA RID: 1754
		// (get) Token: 0x06002847 RID: 10311 RVA: 0x0014D903 File Offset: 0x0014BB03
		// (set) Token: 0x06002848 RID: 10312 RVA: 0x0014D90B File Offset: 0x0014BB0B
		public string Token { get; set; }

		// Token: 0x06002849 RID: 10313 RVA: 0x0014D914 File Offset: 0x0014BB14
		public ShowTokenMatchDialogPackage()
		{
		}

		// Token: 0x0600284A RID: 10314 RVA: 0x0014D91C File Offset: 0x0014BB1C
		public ShowTokenMatchDialogPackage(string token)
		{
			this.Token = token;
		}

		// Token: 0x0600284B RID: 10315 RVA: 0x0014D92B File Offset: 0x0014BB2B
		public void WriteData(PackageStreamWriter writer)
		{
			writer.Write(this.Token);
		}

		// Token: 0x0600284C RID: 10316 RVA: 0x0014D939 File Offset: 0x0014BB39
		public void ReadData(PackageStreamReader reader)
		{
			this.Token = reader.ReadString();
		}

		// Token: 0x0600284D RID: 10317 RVA: 0x0014D947 File Offset: 0x0014BB47
		public void Handle(ProjectNet projectNet, NetNode netNode, bool isServer)
		{
			if (isServer)
			{
				return;
			}
			this.ShowTokenMatchDialogMultipleTimesAsync(this.Token, 1, 500);
		}

		// Token: 0x0600284E RID: 10318 RVA: 0x0014D960 File Offset: 0x0014BB60
		private Task ShowTokenMatchDialogMultipleTimesAsync(string token, int times, int delayMilliseconds)
		{
			ShowTokenMatchDialogPackage.<ShowTokenMatchDialogMultipleTimesAsync>d__25 <ShowTokenMatchDialogMultipleTimesAsync>d__;
			<ShowTokenMatchDialogMultipleTimesAsync>d__.<>t__builder = AsyncTaskMethodBuilder.Create();
			<ShowTokenMatchDialogMultipleTimesAsync>d__.<>4__this = this;
			<ShowTokenMatchDialogMultipleTimesAsync>d__.token = token;
			<ShowTokenMatchDialogMultipleTimesAsync>d__.times = times;
			<ShowTokenMatchDialogMultipleTimesAsync>d__.delayMilliseconds = delayMilliseconds;
			<ShowTokenMatchDialogMultipleTimesAsync>d__.<>1__state = -1;
			<ShowTokenMatchDialogMultipleTimesAsync>d__.<>t__builder.Start<ShowTokenMatchDialogPackage.<ShowTokenMatchDialogMultipleTimesAsync>d__25>(ref <ShowTokenMatchDialogMultipleTimesAsync>d__);
			return <ShowTokenMatchDialogMultipleTimesAsync>d__.<>t__builder.Task;
		}

		// Token: 0x0600284F RID: 10319 RVA: 0x0014D9BC File Offset: 0x0014BBBC
		private void ShowTokenMatchDialog(string token)
		{
			ManipulateOfflineTokenDialog dialog = new ManipulateOfflineTokenDialog();
			dialog.m_tokenTextBoxWidget.Text = token;
			ContainerWidget containerWidget = ScreensManager.CurrentScreen;
			DialogsManager.ShowDialog(containerWidget, dialog);
		}
	}
}
