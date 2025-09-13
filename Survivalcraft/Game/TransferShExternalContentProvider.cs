using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace Game
{
	// Token: 0x0200037A RID: 890
	public class TransferShExternalContentProvider : IExternalContentProvider, IDisposable
	{
		// Token: 0x17000409 RID: 1033
		// (get) Token: 0x06001DEB RID: 7659 RVA: 0x001135DA File Offset: 0x001117DA
		public string DisplayName
		{
			get
			{
				return "transfer.sh";
			}
		}

		// Token: 0x1700040A RID: 1034
		// (get) Token: 0x06001DEC RID: 7660 RVA: 0x001135E1 File Offset: 0x001117E1
		public string Description
		{
			get
			{
				return "No login required";
			}
		}

		// Token: 0x1700040B RID: 1035
		// (get) Token: 0x06001DED RID: 7661 RVA: 0x001135E8 File Offset: 0x001117E8
		public bool SupportsListing
		{
			get
			{
				return false;
			}
		}

		// Token: 0x1700040C RID: 1036
		// (get) Token: 0x06001DEE RID: 7662 RVA: 0x001135EB File Offset: 0x001117EB
		public bool SupportsLinks
		{
			get
			{
				return false;
			}
		}

		// Token: 0x1700040D RID: 1037
		// (get) Token: 0x06001DEF RID: 7663 RVA: 0x001135EE File Offset: 0x001117EE
		public bool RequiresLogin
		{
			get
			{
				return false;
			}
		}

		// Token: 0x1700040E RID: 1038
		// (get) Token: 0x06001DF0 RID: 7664 RVA: 0x001135F1 File Offset: 0x001117F1
		public bool IsLoggedIn
		{
			get
			{
				return true;
			}
		}

		// Token: 0x06001DF1 RID: 7665 RVA: 0x001135F4 File Offset: 0x001117F4
		public void Dispose()
		{
		}

		// Token: 0x06001DF2 RID: 7666 RVA: 0x001135F6 File Offset: 0x001117F6
		public void Login(CancellableProgress progress, Action success, Action<Exception> failure)
		{
			failure(new NotSupportedException());
		}

		// Token: 0x06001DF3 RID: 7667 RVA: 0x00113603 File Offset: 0x00111803
		public void Logout()
		{
			throw new NotSupportedException();
		}

		// Token: 0x06001DF4 RID: 7668 RVA: 0x0011360A File Offset: 0x0011180A
		public void List(string path, CancellableProgress progress, Action<ExternalContentEntry> success, Action<Exception> failure)
		{
			failure(new NotSupportedException());
		}

		// Token: 0x06001DF5 RID: 7669 RVA: 0x00113618 File Offset: 0x00111818
		public void Download(string path, CancellableProgress progress, Action<Stream> success, Action<Exception> failure)
		{
			failure(new NotSupportedException());
		}

		// Token: 0x06001DF6 RID: 7670 RVA: 0x00113628 File Offset: 0x00111828
		public void Upload(string path, Stream stream, CancellableProgress progress, Action<string> success, Action<Exception> failure)
		{
			try
			{
				Dictionary<string, string> dictionary = new Dictionary<string, string>
				{
					{
						"Content-Type",
						"application/octet-stream"
					}
				};
				WebManager.Put("https://transfer.sh/" + path, null, dictionary, stream, progress, delegate(byte[] result)
				{
					string obj2 = Encoding.UTF8.GetString(result, 0, result.Length).Trim();
					success(obj2);
				}, delegate(Exception error)
				{
					failure(error);
				});
			}
			catch (Exception obj)
			{
				failure(obj);
			}
		}

		// Token: 0x06001DF7 RID: 7671 RVA: 0x001136B0 File Offset: 0x001118B0
		public void Link(string path, CancellableProgress progress, Action<string> success, Action<Exception> failure)
		{
			failure(new NotSupportedException());
		}
	}
}
