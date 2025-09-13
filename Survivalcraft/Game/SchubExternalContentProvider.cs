using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using Engine;
using SimpleJson;

namespace Game
{
	// Token: 0x02000265 RID: 613
	public class SchubExternalContentProvider : IExternalContentProvider, IDisposable
	{
		// Token: 0x170002BB RID: 699
		// (get) Token: 0x06001630 RID: 5680 RVA: 0x000D27B3 File Offset: 0x000D09B3
		public string DisplayName
		{
			get
			{
				return "SC中文社区";
			}
		}

		// Token: 0x06001631 RID: 5681 RVA: 0x000D27BA File Offset: 0x000D09BA
		public static string GetPath(string path)
		{
			return "https://m.schub.top" + path;
		}

		// Token: 0x170002BC RID: 700
		// (get) Token: 0x06001632 RID: 5682 RVA: 0x000D27C7 File Offset: 0x000D09C7
		public string Description
		{
			get
			{
				if (!this.IsLoggedIn)
				{
					return "未登录";
				}
				return "登陆";
			}
		}

		// Token: 0x170002BD RID: 701
		// (get) Token: 0x06001633 RID: 5683 RVA: 0x000D27DC File Offset: 0x000D09DC
		public bool SupportsListing
		{
			get
			{
				return true;
			}
		}

		// Token: 0x170002BE RID: 702
		// (get) Token: 0x06001634 RID: 5684 RVA: 0x000D27DF File Offset: 0x000D09DF
		public bool SupportsLinks
		{
			get
			{
				return true;
			}
		}

		// Token: 0x170002BF RID: 703
		// (get) Token: 0x06001635 RID: 5685 RVA: 0x000D27E2 File Offset: 0x000D09E2
		public bool RequiresLogin
		{
			get
			{
				return true;
			}
		}

		// Token: 0x170002C0 RID: 704
		// (get) Token: 0x06001636 RID: 5686 RVA: 0x000D27E5 File Offset: 0x000D09E5
		public bool IsLoggedIn
		{
			get
			{
				return !string.IsNullOrEmpty(SettingsManager.CommunityAccessToken);
			}
		}

		// Token: 0x06001637 RID: 5687 RVA: 0x000D27F4 File Offset: 0x000D09F4
		public SchubExternalContentProvider()
		{
			Program.HandleUri += this.HandleUri;
			Window.Activated += this.WindowActivated;
		}

		// Token: 0x06001638 RID: 5688 RVA: 0x000D281E File Offset: 0x000D0A1E
		public void Dispose()
		{
			Program.HandleUri -= this.HandleUri;
			Window.Activated -= this.WindowActivated;
		}

		// Token: 0x06001639 RID: 5689 RVA: 0x000D2844 File Offset: 0x000D0A44
		public void Login(CancellableProgress progress, Action success, Action<Exception> failure)
		{
			try
			{
				if (!WebManager.IsInternetConnectionAvailable())
				{
					throw new InvalidOperationException("网络连接错误");
				}
				this.Logout();
				this.LoginLaunchBrowser();
			}
			catch (Exception obj)
			{
				failure(obj);
			}
		}

		// Token: 0x0600163A RID: 5690 RVA: 0x000D288C File Offset: 0x000D0A8C
		public void Logout()
		{
			this.m_loginProcessData = null;
			SettingsManager.CommunityAccessToken = string.Empty;
			SettingsManager.ScpboxUserInfo = string.Empty;
		}

		// Token: 0x0600163B RID: 5691 RVA: 0x000D28AC File Offset: 0x000D0AAC
		public void List(string path, CancellableProgress progress, Action<ExternalContentEntry> success, Action<Exception> failure)
		{
			try
			{
				this.VerifyLoggedIn();
				Dictionary<string, string> dictionary = new Dictionary<string, string>
				{
					{
						"Authorization",
						"Bearer " + SettingsManager.CommunityAccessToken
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
						SchubExternalContentProvider.NormalizePath(path)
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
				WebManager.Post("https://m.schub.top/com/files/list_folder", null, dictionary, data, progress, delegate(byte[] result)
				{
					try
					{
						success(SchubExternalContentProvider.JsonObjectToEntry((JsonObject)WebManager.JsonFromBytes(result)));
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

		// Token: 0x0600163C RID: 5692 RVA: 0x000D29C0 File Offset: 0x000D0BC0
		public void Download(string path, CancellableProgress progress, Action<Stream> success, Action<Exception> failure)
		{
			try
			{
				this.VerifyLoggedIn();
				JsonObject jsonObject = new JsonObject
				{
					{
						"path",
						SchubExternalContentProvider.NormalizePath(path)
					}
				};
				Dictionary<string, string> dictionary = new Dictionary<string, string>
				{
					{
						"Authorization",
						"Bearer " + SettingsManager.CommunityAccessToken
					},
					{
						"Dropbox-API-Arg",
						jsonObject.ToString()
					}
				};
				WebManager.Get("https://m.schub.top/com/files/download", null, dictionary, progress, delegate(byte[] result)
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

		// Token: 0x0600163D RID: 5693 RVA: 0x000D2A78 File Offset: 0x000D0C78
		public void Upload(string path, Stream stream, CancellableProgress progress, Action<string> success, Action<Exception> failure)
		{
			try
			{
				this.VerifyLoggedIn();
				JsonObject jsonObject = new JsonObject
				{
					{
						"path",
						SchubExternalContentProvider.NormalizePath(path)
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
						"Bearer " + SettingsManager.CommunityAccessToken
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
				WebManager.Post("https://m.schub.top/com/files/upload", null, dictionary, stream, progress, delegate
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

		// Token: 0x0600163E RID: 5694 RVA: 0x000D2B74 File Offset: 0x000D0D74
		public void Link(string path, CancellableProgress progress, Action<string> success, Action<Exception> failure)
		{
			try
			{
				this.VerifyLoggedIn();
				Dictionary<string, string> dictionary = new Dictionary<string, string>
				{
					{
						"Authorization",
						"Bearer " + SettingsManager.CommunityAccessToken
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
						SchubExternalContentProvider.NormalizePath(path)
					},
					{
						"short_url",
						false
					}
				};
				MemoryStream data = new MemoryStream(Encoding.UTF8.GetBytes(jsonObject.ToString()));
				WebManager.Post("https://m.schub.top/com/sharing/create_shared_link", null, dictionary, data, progress, delegate(byte[] result)
				{
					try
					{
						JsonObject jsonObject2 = (JsonObject)WebManager.JsonFromBytes(result);
						success(SchubExternalContentProvider.JsonObjectToLinkAddress(jsonObject2));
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

		// Token: 0x0600163F RID: 5695 RVA: 0x000D2C54 File Offset: 0x000D0E54
		public void LoginLaunchBrowser()
		{
			try
			{
				LoginDialog login = new LoginDialog();
				DialogsManager.ShowDialog(null, login);
			}
			catch (Exception error)
			{
				this.m_loginProcessData.Fail(this, error);
			}
		}

		// Token: 0x06001640 RID: 5696 RVA: 0x000D2C90 File Offset: 0x000D0E90
		public void WindowActivated()
		{
			if (this.m_loginProcessData != null && !this.m_loginProcessData.IsTokenFlow)
			{
				SchubExternalContentProvider.LoginProcessData loginProcessData = this.m_loginProcessData;
				this.m_loginProcessData = null;
				TextBoxDialog dialog = new TextBoxDialog("输入用户登录Token:", "", 256, delegate(string s)
				{
					if (s != null)
					{
						try
						{
							WebManager.Post("https://m.schub.top/com/oauth2/token", new Dictionary<string, string>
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
								SettingsManager.CommunityAccessToken = ((IDictionary<string, object>)WebManager.JsonFromBytes(result))["access_token"].ToString();
								loginProcessData.Succeed(this);
							}, delegate(Exception error)
							{
								loginProcessData.Fail(this, error);
							});
							return;
						}
						catch (Exception err)
						{
							loginProcessData.Fail(this, err);
							return;
						}
					}
					loginProcessData.Fail(this, null);
				});
				DialogsManager.ShowDialog(null, dialog);
			}
		}

		// Token: 0x06001641 RID: 5697 RVA: 0x000D2CFC File Offset: 0x000D0EFC
		public void HandleUri(Program.HandleUriItem uri)
		{
			if (this.m_loginProcessData == null)
			{
				this.m_loginProcessData = new SchubExternalContentProvider.LoginProcessData
				{
					IsTokenFlow = true
				};
			}
			SchubExternalContentProvider.LoginProcessData loginProcessData = this.m_loginProcessData;
			this.m_loginProcessData = null;
			if (loginProcessData.IsTokenFlow && uri.m_uri.Host == "login")
			{
				try
				{
					if (uri == null || string.IsNullOrEmpty(uri.m_uri.Fragment))
					{
						throw new Exception("不能接收来自SC中文社区的身份验证信息");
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
						throw new Exception("不能接收来自SC中文社区的身份验证信息");
					}
					else
					{
						SettingsManager.CommunityAccessToken = dictionary["access_token"];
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

		// Token: 0x06001642 RID: 5698 RVA: 0x000D2E08 File Offset: 0x000D1008
		public void VerifyLoggedIn()
		{
			if (!this.IsLoggedIn)
			{
				throw new InvalidOperationException("这个应用未登录到SC中文社区中国社区");
			}
		}

		// Token: 0x06001643 RID: 5699 RVA: 0x000D2E20 File Offset: 0x000D1020
		internal static ExternalContentEntry JsonObjectToEntry(JsonObject jsonObject)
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

		// Token: 0x06001644 RID: 5700 RVA: 0x000D2F64 File Offset: 0x000D1164
		internal static string JsonObjectToLinkAddress(JsonObject jsonObject)
		{
			if (jsonObject.ContainsKey("url"))
			{
				return jsonObject["url"].ToString();
			}
			throw new InvalidOperationException("没有分享链接信息");
		}

		// Token: 0x06001645 RID: 5701 RVA: 0x000D2F8E File Offset: 0x000D118E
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

		// Token: 0x04000EA9 RID: 3753
		public const string m_appKey = "1uGA5aADX43p";

		// Token: 0x04000EAA RID: 3754
		public const string m_appSecret = "9aux67wg5z";

		// Token: 0x04000EAB RID: 3755
		public const string m_redirectUri = "https://m.schub.top";

		// Token: 0x04000EAC RID: 3756
		public SchubExternalContentProvider.LoginProcessData m_loginProcessData;

		// Token: 0x0200063B RID: 1595
		public class LoginProcessData
		{
			// Token: 0x06002EC7 RID: 11975 RVA: 0x001628EE File Offset: 0x00160AEE
			public void Succeed(SchubExternalContentProvider provider)
			{
				provider.m_loginProcessData = null;
				Action success = this.Success;
				if (success == null)
				{
					return;
				}
				success();
			}

			// Token: 0x06002EC8 RID: 11976 RVA: 0x00162907 File Offset: 0x00160B07
			public void Fail(SchubExternalContentProvider provider, Exception error)
			{
				provider.m_loginProcessData = null;
				Action<Exception> failure = this.Failure;
				if (failure == null)
				{
					return;
				}
				failure(error);
			}

			// Token: 0x040020FE RID: 8446
			public bool IsTokenFlow;

			// Token: 0x040020FF RID: 8447
			public Action Success;

			// Token: 0x04002100 RID: 8448
			public Action<Exception> Failure;

			// Token: 0x04002101 RID: 8449
			public CancellableProgress Progress;
		}
	}
}
