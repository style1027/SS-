using System;
using System.IO;

namespace Game
{
	// Token: 0x020002E9 RID: 745
	public interface IExternalContentProvider : IDisposable
	{
		// Token: 0x1700032D RID: 813
		// (get) Token: 0x0600197C RID: 6524
		string DisplayName { get; }

		// Token: 0x1700032E RID: 814
		// (get) Token: 0x0600197D RID: 6525
		bool SupportsLinks { get; }

		// Token: 0x1700032F RID: 815
		// (get) Token: 0x0600197E RID: 6526
		bool SupportsListing { get; }

		// Token: 0x17000330 RID: 816
		// (get) Token: 0x0600197F RID: 6527
		bool RequiresLogin { get; }

		// Token: 0x17000331 RID: 817
		// (get) Token: 0x06001980 RID: 6528
		bool IsLoggedIn { get; }

		// Token: 0x17000332 RID: 818
		// (get) Token: 0x06001981 RID: 6529
		string Description { get; }

		// Token: 0x06001982 RID: 6530
		void Login(CancellableProgress progress, Action success, Action<Exception> failure);

		// Token: 0x06001983 RID: 6531
		void Logout();

		// Token: 0x06001984 RID: 6532
		void List(string path, CancellableProgress progress, Action<ExternalContentEntry> success, Action<Exception> failure);

		// Token: 0x06001985 RID: 6533
		void Download(string path, CancellableProgress progress, Action<Stream> success, Action<Exception> failure);

		// Token: 0x06001986 RID: 6534
		void Upload(string path, Stream stream, CancellableProgress progress, Action<string> success, Action<Exception> failure);

		// Token: 0x06001987 RID: 6535
		void Link(string path, CancellableProgress progress, Action<string> success, Action<Exception> failure);
	}
}
