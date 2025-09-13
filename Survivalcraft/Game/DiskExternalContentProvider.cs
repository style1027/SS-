using System;
using System.IO;
using System.Windows.Forms;

namespace Game
{
	// Token: 0x020002A7 RID: 679
	public class DiskExternalContentProvider : IExternalContentProvider, IDisposable
	{
		// Token: 0x170002FB RID: 763
		// (get) Token: 0x0600181D RID: 6173 RVA: 0x000E19EC File Offset: 0x000DFBEC
		public string DisplayName
		{
			get
			{
				return "disk";
			}
		}

		// Token: 0x170002FC RID: 764
		// (get) Token: 0x0600181E RID: 6174 RVA: 0x000E19F3 File Offset: 0x000DFBF3
		public bool SupportsLinks
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170002FD RID: 765
		// (get) Token: 0x0600181F RID: 6175 RVA: 0x000E19F6 File Offset: 0x000DFBF6
		public bool SupportsListing
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170002FE RID: 766
		// (get) Token: 0x06001820 RID: 6176 RVA: 0x000E19F9 File Offset: 0x000DFBF9
		public bool RequiresLogin
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170002FF RID: 767
		// (get) Token: 0x06001821 RID: 6177 RVA: 0x000E19FC File Offset: 0x000DFBFC
		public bool IsLoggedIn
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17000300 RID: 768
		// (get) Token: 0x06001822 RID: 6178 RVA: 0x000E19FF File Offset: 0x000DFBFF
		public string Description
		{
			get
			{
				return "No login required; Save to disk";
			}
		}

		// Token: 0x06001823 RID: 6179 RVA: 0x000E1A06 File Offset: 0x000DFC06
		public void Dispose()
		{
		}

		// Token: 0x06001824 RID: 6180 RVA: 0x000E1A08 File Offset: 0x000DFC08
		public void Download(string path, CancellableProgress progress, Action<Stream> success, Action<Exception> failure)
		{
			failure(new NotSupportedException());
		}

		// Token: 0x06001825 RID: 6181 RVA: 0x000E1A16 File Offset: 0x000DFC16
		public void Link(string path, CancellableProgress progress, Action<string> success, Action<Exception> failure)
		{
			failure(new NotSupportedException());
		}

		// Token: 0x06001826 RID: 6182 RVA: 0x000E1A24 File Offset: 0x000DFC24
		public void List(string path, CancellableProgress progress, Action<ExternalContentEntry> success, Action<Exception> failure)
		{
			failure(new NotSupportedException());
		}

		// Token: 0x06001827 RID: 6183 RVA: 0x000E1A32 File Offset: 0x000DFC32
		public void Login(CancellableProgress progress, Action success, Action<Exception> failure)
		{
			failure(new NotSupportedException());
		}

		// Token: 0x06001828 RID: 6184 RVA: 0x000E1A3F File Offset: 0x000DFC3F
		public void Logout()
		{
			throw new NotSupportedException();
		}

		// Token: 0x06001829 RID: 6185 RVA: 0x000E1A48 File Offset: 0x000DFC48
		public void Upload(string path, Stream stream, CancellableProgress progress, Action<string> success, Action<Exception> failure)
		{
			SaveFileDialog saveFileDialog = new SaveFileDialog
			{
				Filter = "Survivalcraft World|*.scworld",
				Title = "Save an Survivalcraft World File"
			};
			saveFileDialog.ShowDialog();
			try
			{
				using (Stream s = saveFileDialog.OpenFile())
				{
					stream.CopyTo(s);
				}
				success(null);
			}
			catch (Exception e)
			{
				failure(e);
			}
		}
	}
}
