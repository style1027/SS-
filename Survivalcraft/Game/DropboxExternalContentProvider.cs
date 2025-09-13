using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using Engine;
using SimpleJson;

namespace Game
{
	// Token: 0x020002AC RID: 684
	public class DropboxExternalContentProvider : IExternalContentProvider, IDisposable
	{
		// Token: 0x17000301 RID: 769
		// (get) Token: 0x06001835 RID: 6197 RVA: 0x000E21E8 File Offset: 0x000E03E8
		public string DisplayName
		{
			get
			{
				return "Dropbox";
			}
		}

		// Token: 0x17000302 RID: 770
		// (get) Token: 0x06001836 RID: 6198 RVA: 0x000E21EF File Offset: 0x000E03EF
		public string Description
		{
			get
			{
				if (!this.IsLoggedIn)
				{
					return "Not logged in";
				}
				return "Logged in";
			}
		}

		// Token: 0x17000303 RID: 771
		// (get) Token: 0x06001837 RID: 6199 RVA: 0x000E2204 File Offset: 0x000E0404
		public bool SupportsListing
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17000304 RID: 772
		// (get) Token: 0x06001838 RID: 6200 RVA: 0x000E2207 File Offset: 0x000E0407
		public bool SupportsLinks
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17000305 RID: 773
		// (get) Token: 0x06001839 RID: 6201 RVA: 0x000E220A File Offset: 0x000E040A
		public bool RequiresLogin
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17000306 RID: 774
		// (get) Token: 0x0600183A RID: 6202 RVA: 0x000E220D File Offset: 0x000E040D
		public bool IsLoggedIn
		{
			get
			{
				return !string.IsNullOrEmpty(SettingsManager.DropboxAccessToken);
			}
		}

		// Token: 0x0600183B RID: 6203 RVA: 0x000E221C File Offset: 0x000E041C
		public DropboxExternalContentProvider()
		{
			Program.HandleUri += this.HandleUri;
			Window.Activated += this.WindowActivated;
		}

		// Token: 0x0600183C RID: 6204 RVA: 0x000E2246 File Offset: 0x000E0446
		public void Dispose()
		{
			Program.HandleUri -= this.HandleUri;
			Window.Activated -= this.WindowActivated;
		}

		// Token: 0x0600183D RID: 6205 RVA: 0x000E226C File Offset: 0x000E046C
		public void Login(CancellableProgress progress, Action success, Action<Exception> failure)
		{
			try
			{
				if (this.m_loginProcessData != null)
				{
					throw new InvalidOperationException("Login already in progress.");
				}
				if (!WebManager.IsInternetConnectionAvailable())
				{
					throw new InvalidOperationException("Internet connection is unavailable.");
				}
				this.Logout();
				progress.Cancelled += delegate()
				{
					if (this.m_loginProcessData != null)
					{
						DropboxExternalContentProvider.LoginProcessData loginProcessData = this.m_loginProcessData;
						this.m_loginProcessData = null;
						loginProcessData.Fail(this, null);
					}
				};
				this.m_loginProcessData = new DropboxExternalContentProvider.LoginProcessData
				{
					Progress = progress,
					Success = success,
					Failure = failure
				};
				this.LoginLaunchBrowser();
			}
			catch (Exception obj)
			{
				failure(obj);
			}
		}

		// Token: 0x0600183E RID: 6206 RVA: 0x000E22F8 File Offset: 0x000E04F8
		public void Logout()
		{
			SettingsManager.DropboxAccessToken = string.Empty;
		}

		// Token: 0x0600183F RID: 6207 RVA: 0x000E2304 File Offset: 0x000E0504
		public void List(string path, CancellableProgress progress, Action<ExternalContentEntry> success, Action<Exception> failure)
		{
			try
			{
				this.VerifyLoggedIn();
				Dictionary<string, string> dictionary = new Dictionary<string, string>
				{
					{
						"Authorization",
						"Bearer " + SettingsManager.DropboxAccessToken
					},
					{
						"Content-Type",
						"application/json"
					}
				};
				JsonObject jsonObject = new JsonObject
				{
					{
						"path",
						DropboxExternalContentProvider.NormalizePath(path)
					},
					{
						"recursive",
						false
					},
					{
						"include_media_info",
						false
					},
					{
						"include_deleted",
						false
					},
					{
						"include_has_explicit_shared_members",
						false
					}
				};
				MemoryStream data = new MemoryStream(Encoding.UTF8.GetBytes(jsonObject.ToString()));
				WebManager.Post("https://api.dropboxapi.com/2/files/list_folder", null, dictionary, data, progress, delegate(byte[] result)
				{
					try
					{
						JsonObject jsonObject2 = (JsonObject)WebManager.JsonFromBytes(result);
						success(DropboxExternalContentProvider.JsonObjectToEntry(jsonObject2));
					}
					catch (Exception obj2)
					{
						failure(obj2);
					}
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

		// Token: 0x06001840 RID: 6208 RVA: 0x000E2418 File Offset: 0x000E0618
		public void Download(string path, CancellableProgress progress, Action<Stream> success, Action<Exception> failure)
		{
			try
			{
				this.VerifyLoggedIn();
				JsonObject jsonObject = new JsonObject
				{
					{
						"path",
						DropboxExternalContentProvider.NormalizePath(path)
					}
				};
				Dictionary<string, string> dictionary = new Dictionary<string, string>
				{
					{
						"Authorization",
						"Bearer " + SettingsManager.DropboxAccessToken
					},
					{
						"Dropbox-API-Arg",
						jsonObject.ToString()
					}
				};
				WebManager.Get("https://content.dropboxapi.com/2/files/download", null, dictionary, progress, delegate(byte[] result)
				{
					success(new MemoryStream(result));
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

		// Token: 0x06001841 RID: 6209 RVA: 0x000E24D0 File Offset: 0x000E06D0
		public void Upload(string path, Stream stream, CancellableProgress progress, Action<string> success, Action<Exception> failure)
		{
			try
			{
				this.VerifyLoggedIn();
				JsonObject jsonObject = new JsonObject
				{
					{
						"path",
						DropboxExternalContentProvider.NormalizePath(path)
					},
					{
						"mode",
						"add"
					},
					{
						"autorename",
						true
					},
					{
						"mute",
						false
					}
				};
				Dictionary<string, string> dictionary = new Dictionary<string, string>
				{
					{
						"Authorization",
						"Bearer " + SettingsManager.DropboxAccessToken
					},
					{
						"Content-Type",
						"application/octet-stream"
					},
					{
						"Dropbox-API-Arg",
						jsonObject.ToString()
					}
				};
				WebManager.Post("https://content.dropboxapi.com/2/files/upload", null, dictionary, stream, progress, delegate
				{
					success(null);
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

		// Token: 0x06001842 RID: 6210 RVA: 0x000E25CC File Offset: 0x000E07CC
		public void Link(string path, CancellableProgress progress, Action<string> success, Action<Exception> failure)
		{
			try
			{
				this.VerifyLoggedIn();
				Dictionary<string, string> dictionary = new Dictionary<string, string>
				{
					{
						"Authorization",
						"Bearer " + SettingsManager.DropboxAccessToken
					},
					{
						"Content-Type",
						"application/json"
					}
				};
				JsonObject jsonObject = new JsonObject
				{
					{
						"path",
						DropboxExternalContentProvider.NormalizePath(path)
					},
					{
						"short_url",
						false
					}
				};
				MemoryStream data = new MemoryStream(Encoding.UTF8.GetBytes(jsonObject.ToString()));
				WebManager.Post("https://api.dropboxapi.com/2/sharing/create_shared_link", null, dictionary, data, progress, delegate(byte[] result)
				{
					try
					{
						JsonObject jsonObject2 = (JsonObject)WebManager.JsonFromBytes(result);
						success(DropboxExternalContentProvider.JsonObjectToLinkAddress(jsonObject2));
					}
					catch (Exception obj2)
					{
						failure(obj2);
					}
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

		// Token: 0x06001843 RID: 6211 RVA: 0x000E26AC File Offset: 0x000E08AC
		public void LoginLaunchBrowser()
		{
			try
			{
				this.m_loginProcessData.IsTokenFlow = true;
				Dictionary<string, string> dictionary = new Dictionary<string, string>
				{
					{
						"response_type",
						"token"
					},
					{
						"client_id",
						"1unnzwkb8igx70k"
					},
					{
						"redirect_uri",
						"com.candyrufusgames.survivalcraft2://redirect"
					}
				};
				WebBrowserManager.LaunchBrowser("https://www.dropbox.com/oauth2/authorize?" + WebManager.UrlParametersToString(dictionary));
			}
			catch (Exception error)
			{
				this.m_loginProcessData.Fail(this, error);
			}
		}

		// Token: 0x06001844 RID: 6212 RVA: 0x000E2734 File Offset: 0x000E0934
		public void WindowActivated()
		{
			if (this.m_loginProcessData != null && !this.m_loginProcessData.IsTokenFlow)
			{
				DropboxExternalContentProvider.LoginProcessData loginProcessData = this.m_loginProcessData;
				this.m_loginProcessData = null;
				TextBoxDialog dialog = new TextBoxDialog("Enter Dropbox authorization code", "", 256, delegate(string s)
				{
					if (s != null)
					{
						try
						{
							WebManager.Post("https://api.dropboxapi.com/oauth2/token", new Dictionary<string, string>
							{
								{
									"code",
									s.Trim()
								},
								{
									"client_id",
									"1unnzwkb8igx70k"
								},
								{
									"client_secret",
									"3i5u3j3141php7u"
								},
								{
									"grant_type",
									"authorization_code"
								}
							}, null, new MemoryStream(), loginProcessData.Progress, delegate(byte[] result)
							{
								SettingsManager.DropboxAccessToken = ((IDictionary<string, object>)WebManager.JsonFromBytes(result))["access_token"].ToString();
								loginProcessData.Succeed(this);
							}, delegate(Exception error)
							{
								loginProcessData.Fail(this, error);
							});
							return;
						}
						catch (Exception error2)
						{
							loginProcessData.Fail(this, error2);
							return;
						}
					}
					loginProcessData.Fail(this, null);
				});
				DialogsManager.ShowDialog(null, dialog);
			}
		}

		// Token: 0x06001845 RID: 6213 RVA: 0x000E27A0 File Offset: 0x000E09A0
		public void HandleUri(Program.HandleUriItem uri)
		{
			if (this.m_loginProcessData == null)
			{
				this.m_loginProcessData = new DropboxExternalContentProvider.LoginProcessData
				{
					IsTokenFlow = true
				};
			}
			DropboxExternalContentProvider.LoginProcessData loginProcessData = this.m_loginProcessData;
			this.m_loginProcessData = null;
			if (loginProcessData.IsTokenFlow && uri.m_uri.Host == "login")
			{
				Log.Information("[DROPBOX]URI::" + uri.m_uri.Fragment);
				try
				{
					if (uri == null || string.IsNullOrEmpty(uri.m_uri.Fragment))
					{
						throw new Exception("Could not retrieve Dropbox access token.");
					}
					Dictionary<string, string> dictionary = WebManager.UrlParametersFromString(uri.m_uri.Fragment.TrimStart(new char[]
					{
						'#'
					}));
					if (!dictionary.ContainsKey("access_token"))
					{
						if (dictionary.ContainsKey("error"))
						{
							throw new Exception(dictionary["error"]);
						}
						throw new Exception("Could not retrieve Dropbox access token.");
					}
					else
					{
						SettingsManager.DropboxAccessToken = dictionary["access_token"];
						loginProcessData.Succeed(this);
						uri.IsHandle = true;
					}
				}
				catch (Exception error)
				{
					loginProcessData.Fail(this, error);
				}
			}
		}

		// Token: 0x06001846 RID: 6214 RVA: 0x000E28C8 File Offset: 0x000E0AC8
		public void VerifyLoggedIn()
		{
			if (!this.IsLoggedIn)
			{
				throw new InvalidOperationException("Not logged in to Dropbox in this app.");
			}
		}

		// Token: 0x06001847 RID: 6215 RVA: 0x000E28E0 File Offset: 0x000E0AE0
		public static ExternalContentEntry JsonObjectToEntry(JsonObject jsonObject)
		{
			ExternalContentEntry externalContentEntry = new ExternalContentEntry();
			if (jsonObject.ContainsKey("entries"))
			{
				foreach (object obj in ((JsonArray)jsonObject["entries"]))
				{
					JsonObject item = (JsonObject)obj;
					ExternalContentEntry externalContentEntry2 = new ExternalContentEntry
					{
						Path = item["path_display"].ToString()
					};
					externalContentEntry2.Type = ((item[".tag"].ToString() == "folder") ? ExternalContentType.Directory : ExternalContentManager.ExtensionToType(Storage.GetExtension(externalContentEntry2.Path)));
					if (externalContentEntry2.Type != ExternalContentType.Directory)
					{
						externalContentEntry2.Time = (item.ContainsKey("server_modified") ? DateTime.Parse(item["server_modified"].ToString(), CultureInfo.InvariantCulture) : new DateTime(2000, 1, 1));
						externalContentEntry2.Size = (item.ContainsKey("size") ? ((long)item["size"]) : 0L);
					}
					externalContentEntry.ChildEntries.Add(externalContentEntry2);
				}
				return externalContentEntry;
			}
			return externalContentEntry;
		}

		// Token: 0x06001848 RID: 6216 RVA: 0x000E2A24 File Offset: 0x000E0C24
		public static string JsonObjectToLinkAddress(JsonObject jsonObject)
		{
			if (jsonObject.ContainsKey("url"))
			{
				return jsonObject["url"].ToString().Replace("www.dropbox.", "dl.dropbox.").Replace("?dl=0", "") + "?dl=1";
			}
			throw new InvalidOperationException("Share information not found.");
		}

		// Token: 0x06001849 RID: 6217 RVA: 0x000E2A81 File Offset: 0x000E0C81
		public static string NormalizePath(string path)
		{
			if (path == "/")
			{
				return string.Empty;
			}
			if (path.Length > 0 && path[0] != '/')
			{
				return "/" + path;
			}
			return path;
		}

		// Token: 0x0400101F RID: 4127
		public const string m_appKey = "1unnzwkb8igx70k";

		// Token: 0x04001020 RID: 4128
		public const string m_appSecret = "3i5u3j3141php7u";

		// Token: 0x04001021 RID: 4129
		public const string m_redirectUri = "com.candyrufusgames.survivalcraft2://redirect";

		// Token: 0x04001022 RID: 4130
		public DropboxExternalContentProvider.LoginProcessData m_loginProcessData;

		// Token: 0x02000666 RID: 1638
		public class LoginProcessData
		{
			// Token: 0x06002F4D RID: 12109 RVA: 0x00163D39 File Offset: 0x00161F39
			public void Succeed(DropboxExternalContentProvider provider)
			{
				provider.m_loginProcessData = null;
				Action success = this.Success;
				if (success == null)
				{
					return;
				}
				success();
			}

			// Token: 0x06002F4E RID: 12110 RVA: 0x00163D52 File Offset: 0x00161F52
			public void Fail(DropboxExternalContentProvider provider, Exception error)
			{
				provider.m_loginProcessData = null;
				Action<Exception> failure = this.Failure;
				if (failure == null)
				{
					return;
				}
				failure(error);
			}

			// Token: 0x0400217D RID: 8573
			public bool IsTokenFlow;

			// Token: 0x0400217E RID: 8574
			public Action Success;

			// Token: 0x0400217F RID: 8575
			public Action<Exception> Failure;

			// Token: 0x04002180 RID: 8576
			public CancellableProgress Progress;
		}
	}
}
