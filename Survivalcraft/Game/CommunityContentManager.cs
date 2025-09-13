using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;
using Engine;
using SimpleJson;
using XmlUtilities;

namespace Game
{
	// Token: 0x02000295 RID: 661
	public static class CommunityContentManager
	{
		// Token: 0x060017BC RID: 6076 RVA: 0x000DEA80 File Offset: 0x000DCC80
		public static void Initialize()
		{
			CommunityContentManager.Load();
			WorldsManager.WorldDeleted += delegate(string path)
			{
				CommunityContentManager.m_idToAddressMap.Remove(CommunityContentManager.MakeContentIdString(ExternalContentType.World, path));
			};
			BlocksTexturesManager.BlocksTextureDeleted += delegate(string path)
			{
				CommunityContentManager.m_idToAddressMap.Remove(CommunityContentManager.MakeContentIdString(ExternalContentType.BlocksTexture, path));
			};
			CharacterSkinsManager.CharacterSkinDeleted += delegate(string path)
			{
				CommunityContentManager.m_idToAddressMap.Remove(CommunityContentManager.MakeContentIdString(ExternalContentType.CharacterSkin, path));
			};
			FurniturePacksManager.FurniturePackDeleted += delegate(string path)
			{
				CommunityContentManager.m_idToAddressMap.Remove(CommunityContentManager.MakeContentIdString(ExternalContentType.FurniturePack, path));
			};
			Window.Deactivated += delegate()
			{
				CommunityContentManager.Save();
			};
		}

		// Token: 0x060017BD RID: 6077 RVA: 0x000DEB48 File Offset: 0x000DCD48
		public static string GetDownloadedContentAddress(ExternalContentType type, string name)
		{
			string value;
			CommunityContentManager.m_idToAddressMap.TryGetValue(CommunityContentManager.MakeContentIdString(type, name), out value);
			return value;
		}

		// Token: 0x060017BE RID: 6078 RVA: 0x000DEB6C File Offset: 0x000DCD6C
		public static bool IsContentRated(string address, string userId)
		{
			string key = CommunityContentManager.MakeFeedbackCacheKey(address, "Rating", userId);
			return CommunityContentManager.m_feedbackCache.ContainsKey(key);
		}

		// Token: 0x060017BF RID: 6079 RVA: 0x000DEB94 File Offset: 0x000DCD94
		public static void List(string cursor, string userFilter, string typeFilter, string moderationFilter, string sortOrder, string keySearch, CancellableProgress progress, Action<List<CommunityContentEntry>, string> success, Action<Exception> failure)
		{
			progress = (progress ?? new CancellableProgress());
			if (!WebManager.IsInternetConnectionAvailable())
			{
				failure(new InvalidOperationException("Internet connection is unavailable."));
				return;
			}
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			Dictionary<string, string> Header = new Dictionary<string, string>();
			Header.Add("Content-Type", "application/x-www-form-urlencoded");
			dictionary.Add("Action", "list");
			dictionary.Add("Cursor", cursor ?? string.Empty);
			dictionary.Add("UserId", userFilter ?? string.Empty);
			dictionary.Add("Type", typeFilter ?? string.Empty);
			dictionary.Add("Moderation", moderationFilter ?? string.Empty);
			dictionary.Add("SortOrder", sortOrder ?? string.Empty);
			dictionary.Add("Platform", VersionsManager.Platform.ToString());
			dictionary.Add("Version", VersionsManager.Version);
			dictionary.Add("Apiv", 3.ToString());
			dictionary.Add("key", keySearch);
			WebManager.Post(CommunityContentManager.m_scResDirAddress, null, Header, WebManager.UrlParametersToStream(dictionary), progress, delegate(byte[] result)
			{
				try
				{
					XElement xElement = XmlUtils.LoadXmlFromString(Encoding.UTF8.GetString(result, 0, result.Length), true);
					string attributeValue = XmlUtils.GetAttributeValue<string>(xElement, "NextCursor");
					List<CommunityContentEntry> list = new List<CommunityContentEntry>();
					foreach (XElement item in xElement.Elements())
					{
						try
						{
							list.Add(new CommunityContentEntry
							{
								Type = XmlUtils.GetAttributeValue<ExternalContentType>(item, "Type", ExternalContentType.Unknown),
								Name = XmlUtils.GetAttributeValue<string>(item, "Name"),
								Address = XmlUtils.GetAttributeValue<string>(item, "Url"),
								UserId = XmlUtils.GetAttributeValue<string>(item, "UserId"),
								Size = XmlUtils.GetAttributeValue<long>(item, "Size"),
								ExtraText = XmlUtils.GetAttributeValue<string>(item, "ExtraText", string.Empty),
								RatingsAverage = XmlUtils.GetAttributeValue<float>(item, "RatingsAverage", 0f),
								IconSrc = XmlUtils.GetAttributeValue<string>(item, "Icon", "")
							});
						}
						catch (Exception)
						{
						}
					}
					success(list, attributeValue);
				}
				catch (Exception obj)
				{
					failure(obj);
				}
			}, delegate(Exception error)
			{
				failure(error);
			});
		}

		// Token: 0x060017C0 RID: 6080 RVA: 0x000DECF4 File Offset: 0x000DCEF4
		public static void Download(string address, string name, ExternalContentType type, string userId, CancellableProgress progress, Action success, Action<Exception> failure)
		{
			progress = (progress ?? new CancellableProgress());
			if (!WebManager.IsInternetConnectionAvailable())
			{
				failure(new InvalidOperationException("Internet connection is unavailable."));
				return;
			}
			WebManager.Get(address, null, null, progress, delegate(byte[] data)
			{
				string hash = CommunityContentManager.CalculateContentHashString(data);
				ExternalContentManager.ImportExternalContent(new MemoryStream(data), type, name, delegate(string downloadedName)
				{
					CommunityContentManager.m_idToAddressMap[CommunityContentManager.MakeContentIdString(type, downloadedName)] = address;
					CommunityContentManager.Feedback(address, "Success", null, hash, (long)data.Length, userId, progress, delegate
					{
					}, delegate
					{
					});
					success();
				}, delegate(Exception error)
				{
					CommunityContentManager.Feedback(address, "ImportFailure", null, hash, (long)data.Length, userId, null, delegate
					{
					}, delegate
					{
					});
					failure(error);
				});
			}, delegate(Exception error)
			{
				CommunityContentManager.Feedback(address, "DownloadFailure", null, null, 0L, userId, null, delegate
				{
				}, delegate
				{
				});
				failure(error);
			});
		}

		// Token: 0x060017C1 RID: 6081 RVA: 0x000DED98 File Offset: 0x000DCF98
		public static void Publish(string address, string name, ExternalContentType type, string userId, CancellableProgress progress, Action success, Action<Exception> failure)
		{
			progress = (progress ?? new CancellableProgress());
			if (!WebManager.IsInternetConnectionAvailable())
			{
				failure(new InvalidOperationException("Internet connection is unavailable."));
				return;
			}
			CommunityContentManager.VerifyLinkContent(address, name, type, progress, delegate(byte[] data)
			{
				string value = CommunityContentManager.CalculateContentHashString(data);
				WebManager.Post(CommunityContentManager.m_scResDirAddress, null, null, WebManager.UrlParametersToStream(new Dictionary<string, string>
				{
					{
						"Action",
						"publish"
					},
					{
						"UserId",
						userId
					},
					{
						"Name",
						name
					},
					{
						"Url",
						address
					},
					{
						"Type",
						type.ToString()
					},
					{
						"Hash",
						value
					},
					{
						"Size",
						data.Length.ToString(CultureInfo.InvariantCulture)
					},
					{
						"Platform",
						VersionsManager.Platform.ToString()
					},
					{
						"Version",
						VersionsManager.Version
					}
				}), progress, delegate
				{
					success();
				}, delegate(Exception error)
				{
					failure(error);
				});
			}, failure);
		}

		// Token: 0x060017C2 RID: 6082 RVA: 0x000DEE40 File Offset: 0x000DD040
		public static void Delete(string address, string userId, CancellableProgress progress, Action success, Action<Exception> failure)
		{
			progress = (progress ?? new CancellableProgress());
			if (!WebManager.IsInternetConnectionAvailable())
			{
				failure(new InvalidOperationException("Internet connection is unavailable."));
				return;
			}
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			dictionary.Add("Action", "delete");
			dictionary.Add("UserId", userId);
			dictionary.Add("Url", address);
			dictionary.Add("Platform", VersionsManager.Platform.ToString());
			dictionary.Add("Version", VersionsManager.Version);
			WebManager.Post(CommunityContentManager.m_scResDirAddress, null, null, WebManager.UrlParametersToStream(dictionary), progress, delegate
			{
				success();
			}, delegate(Exception error)
			{
				failure(error);
			});
		}

		// Token: 0x060017C3 RID: 6083 RVA: 0x000DEF14 File Offset: 0x000DD114
		public static void Rate(string address, string userId, int rating, CancellableProgress progress, Action success, Action<Exception> failure)
		{
			rating = MathUtils.Clamp(rating, 1, 5);
			CommunityContentManager.Feedback(address, "Rating", rating.ToString(CultureInfo.InvariantCulture), null, 0L, userId, progress, success, failure);
		}

		// Token: 0x060017C4 RID: 6084 RVA: 0x000DEF4C File Offset: 0x000DD14C
		public static void Report(string address, string userId, string report, CancellableProgress progress, Action success, Action<Exception> failure)
		{
			CommunityContentManager.Feedback(address, "Report", report, null, 0L, userId, progress, success, failure);
		}

		// Token: 0x060017C5 RID: 6085 RVA: 0x000DEF70 File Offset: 0x000DD170
		public static void SendPlayTime(string address, string userId, double time, CancellableProgress progress, Action success, Action<Exception> failure)
		{
			CommunityContentManager.Feedback(address, "PlayTime", MathUtils.Round(time).ToString(CultureInfo.InvariantCulture), null, 0L, userId, progress, success, failure);
		}

		// Token: 0x060017C6 RID: 6086 RVA: 0x000DEFA4 File Offset: 0x000DD1A4
		public static void VerifyLinkContent(string address, string name, ExternalContentType type, CancellableProgress progress, Action<byte[]> success, Action<Exception> failure)
		{
			progress = (progress ?? new CancellableProgress());
			WebManager.Get(address, null, null, progress, delegate(byte[] data)
			{
				ExternalContentManager.ImportExternalContent(new MemoryStream(data), type, "__Temp", delegate(string downloadedName)
				{
					ExternalContentManager.DeleteExternalContent(type, downloadedName);
					success(data);
				}, failure);
			}, failure);
		}

		// Token: 0x060017C7 RID: 6087 RVA: 0x000DEFF8 File Offset: 0x000DD1F8
		public static void Feedback(string address, string feedback, string feedbackParameter, string hash, long size, string userId, CancellableProgress progress, Action success, Action<Exception> failure)
		{
			progress = (progress ?? new CancellableProgress());
			if (!WebManager.IsInternetConnectionAvailable())
			{
				failure(new InvalidOperationException("Internet connection is unavailable."));
				return;
			}
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			dictionary.Add("Action", "feedback");
			dictionary.Add("Feedback", feedback);
			if (feedbackParameter != null)
			{
				dictionary.Add("FeedbackParameter", feedbackParameter);
			}
			dictionary.Add("UserId", userId);
			if (address != null)
			{
				dictionary.Add("Url", address);
			}
			if (hash != null)
			{
				dictionary.Add("Hash", hash);
			}
			if (size > 0L)
			{
				dictionary.Add("Size", size.ToString(CultureInfo.InvariantCulture));
			}
			dictionary.Add("Platform", VersionsManager.Platform.ToString());
			dictionary.Add("Version", VersionsManager.Version);
			WebManager.Post(CommunityContentManager.m_scResDirAddress, null, null, WebManager.UrlParametersToStream(dictionary), progress, delegate(byte[] data)
			{
				string r = Encoding.UTF8.GetString(data);
				string key = CommunityContentManager.MakeFeedbackCacheKey(address, feedback, userId);
				if (CommunityContentManager.m_feedbackCache.ContainsKey(key))
				{
					Task.Run(delegate()
					{
						Task.Delay(1500).Wait();
						failure(new InvalidOperationException("Duplicate feedback."));
					});
					return;
				}
				CommunityContentManager.m_feedbackCache[key] = true;
				success();
			}, delegate(Exception error)
			{
				failure(error);
			});
		}

		// Token: 0x060017C8 RID: 6088 RVA: 0x000DF144 File Offset: 0x000DD344
		public static string CalculateContentHashString(byte[] data)
		{
			string result;
			using (SHA1Managed sHA1Managed = new SHA1Managed())
			{
				result = Convert.ToBase64String(sHA1Managed.ComputeHash(data));
			}
			return result;
		}

		// Token: 0x060017C9 RID: 6089 RVA: 0x000DF184 File Offset: 0x000DD384
		public static string MakeFeedbackCacheKey(string address, string feedback, string userId)
		{
			return string.Concat(new string[]
			{
				address,
				"\n",
				feedback,
				"\n",
				userId
			});
		}

		// Token: 0x060017CA RID: 6090 RVA: 0x000DF1AD File Offset: 0x000DD3AD
		public static string MakeContentIdString(ExternalContentType type, string name)
		{
			return type.ToString() + ":" + name;
		}

		// Token: 0x060017CB RID: 6091 RVA: 0x000DF1C8 File Offset: 0x000DD3C8
		public static void Load()
		{
			try
			{
				if (Storage.FileExists("app:CommunityContentCache.xml"))
				{
					using (Stream stream = Storage.OpenFile("app:CommunityContentCache.xml", OpenFileMode.Read))
					{
						XElement xElement = XmlUtils.LoadXmlFromStream(stream, null, true);
						foreach (XElement item in xElement.Element("Feedback").Elements())
						{
							string attributeValue = XmlUtils.GetAttributeValue<string>(item, "Key");
							CommunityContentManager.m_feedbackCache[attributeValue] = true;
						}
						foreach (XElement item2 in xElement.Element("Content").Elements())
						{
							string attributeValue2 = XmlUtils.GetAttributeValue<string>(item2, "Path");
							string attributeValue3 = XmlUtils.GetAttributeValue<string>(item2, "Address");
							CommunityContentManager.m_idToAddressMap[attributeValue2] = attributeValue3;
						}
					}
				}
			}
			catch (Exception e)
			{
				ExceptionManager.ReportExceptionToUser("Loading Community Content cache failed.", e);
			}
		}

		// Token: 0x060017CC RID: 6092 RVA: 0x000DF308 File Offset: 0x000DD508
		public static void Save()
		{
			try
			{
				XElement xElement = new XElement("Cache");
				XElement xElement2 = new XElement("Feedback");
				xElement.Add(xElement2);
				foreach (string key in CommunityContentManager.m_feedbackCache.Keys)
				{
					XElement xElement3 = new XElement("Item");
					XmlUtils.SetAttributeValue(xElement3, "Key", key);
					xElement2.Add(xElement3);
				}
				XElement xElement4 = new XElement("Content");
				xElement.Add(xElement4);
				foreach (KeyValuePair<string, string> item in CommunityContentManager.m_idToAddressMap)
				{
					XElement xElement5 = new XElement("Item");
					XmlUtils.SetAttributeValue(xElement5, "Path", item.Key);
					XmlUtils.SetAttributeValue(xElement5, "Address", item.Value);
					xElement4.Add(xElement5);
				}
				using (Stream stream = Storage.OpenFile("app:CommunityContentCache.xml", OpenFileMode.Create))
				{
					XmlUtils.SaveXmlToStream(xElement, stream, null, true);
				}
			}
			catch (Exception e)
			{
				ExceptionManager.ReportExceptionToUser("Saving Community Content cache failed.", e);
			}
		}

		// Token: 0x060017CD RID: 6093 RVA: 0x000DF4B8 File Offset: 0x000DD6B8
		public static void List(string cursor, string userFilter, string typeFilter, string moderationFilter, string sortOrder, string keySearch, string searchType, CancellableProgress progress, Action<List<CommunityContentEntry>, string> success, Action<Exception> failure)
		{
			progress = (progress ?? new CancellableProgress());
			if (!WebManager.IsInternetConnectionAvailable())
			{
				failure(new InvalidOperationException("Internet connection is unavailable."));
				return;
			}
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			Dictionary<string, string> Header = new Dictionary<string, string>();
			Header.Add("Content-Type", "application/x-www-form-urlencoded");
			dictionary.Add("Action", "list");
			dictionary.Add("Cursor", cursor ?? string.Empty);
			dictionary.Add("UserId", userFilter ?? string.Empty);
			dictionary.Add("Type", typeFilter ?? string.Empty);
			dictionary.Add("Moderation", moderationFilter ?? string.Empty);
			dictionary.Add("SortOrder", sortOrder ?? string.Empty);
			dictionary.Add("Platform", VersionsManager.Platform.ToString());
			dictionary.Add("Version", VersionsManager.Version);
			dictionary.Add("Apiv", 3.ToString());
			dictionary.Add("key", keySearch);
			dictionary.Add("SearchType", searchType);
			WebManager.Post(CommunityContentManager.m_scResDirAddress, null, Header, WebManager.UrlParametersToStream(dictionary), progress, delegate(byte[] result)
			{
				try
				{
					XElement xElement = XmlUtils.LoadXmlFromString(Encoding.UTF8.GetString(result, 0, result.Length), true);
					string attributeValue = XmlUtils.GetAttributeValue<string>(xElement, "NextCursor");
					List<CommunityContentEntry> list = new List<CommunityContentEntry>();
					foreach (XElement item in xElement.Elements())
					{
						try
						{
							list.Add(new CommunityContentEntry
							{
								Type = XmlUtils.GetAttributeValue<ExternalContentType>(item, "Type", ExternalContentType.Unknown),
								Name = XmlUtils.GetAttributeValue<string>(item, "Name", string.Empty),
								Address = XmlUtils.GetAttributeValue<string>(item, "Url", string.Empty),
								UserId = XmlUtils.GetAttributeValue<string>(item, "UserId", string.Empty),
								UserName = XmlUtils.GetAttributeValue<string>(item, "UName", string.Empty),
								Boutique = XmlUtils.GetAttributeValue<int>(item, "Boutique", 0),
								IsShow = XmlUtils.GetAttributeValue<int>(item, "IsShow", 0),
								Size = XmlUtils.GetAttributeValue<long>(item, "Size", 0L),
								ExtraText = XmlUtils.GetAttributeValue<string>(item, "ExtraText", string.Empty),
								RatingsAverage = XmlUtils.GetAttributeValue<float>(item, "RatingsAverage", 0f),
								IconSrc = XmlUtils.GetAttributeValue<string>(item, "Icon", string.Empty),
								Index = XmlUtils.GetAttributeValue<int>(item, "Id", 0)
							});
						}
						catch (Exception)
						{
						}
					}
					success(list, attributeValue);
				}
				catch (Exception obj)
				{
					failure(obj);
				}
			}, delegate(Exception error)
			{
				failure(error);
			});
		}

		// Token: 0x060017CE RID: 6094 RVA: 0x000DF624 File Offset: 0x000DD824
		public static void UserList(string cursor, string searchKey, string searchType, string filter, int order, CancellableProgress progress, Action<List<ManageUserScreen.ComUserInfo>, string> success, Action<Exception> failure)
		{
			progress = (progress ?? new CancellableProgress());
			if (!WebManager.IsInternetConnectionAvailable())
			{
				failure(new InvalidOperationException("Internet connection is unavailable."));
				return;
			}
			Dictionary<string, string> Header = new Dictionary<string, string>();
			Header.Add("Content-Type", "application/x-www-form-urlencoded");
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			dictionary.Add("Cursor", cursor ?? string.Empty);
			dictionary.Add("Action", "GetUserList");
			dictionary.Add("Operater", SettingsManager.CommunityAccessToken);
			dictionary.Add("SearchKey", searchKey);
			dictionary.Add("SearchType", searchType);
			dictionary.Add("Filter", filter);
			dictionary.Add("Order", order.ToString());
			WebManager.Post(SchubExternalContentProvider.GetPath("/com/api/zh/userList"), null, Header, WebManager.UrlParametersToStream(dictionary), progress, delegate(byte[] result)
			{
				try
				{
					XElement xElement = XmlUtils.LoadXmlFromString(Encoding.UTF8.GetString(result, 0, result.Length), true);
					string attributeValue = XmlUtils.GetAttributeValue<string>(xElement, "NextCursor");
					List<ManageUserScreen.ComUserInfo> list = new List<ManageUserScreen.ComUserInfo>();
					foreach (XElement item in xElement.Elements())
					{
						try
						{
							list.Add(new ManageUserScreen.ComUserInfo
							{
								Id = XmlUtils.GetAttributeValue<int>(item, "Id"),
								UserNo = XmlUtils.GetAttributeValue<string>(item, "User"),
								Name = XmlUtils.GetAttributeValue<string>(item, "Nickname"),
								Token = XmlUtils.GetAttributeValue<string>(item, "Token"),
								LastLoginTime = XmlUtils.GetAttributeValue<string>(item, "LastLoginTime"),
								ErrCount = XmlUtils.GetAttributeValue<int>(item, "ErrorTimes", 0),
								IsLock = XmlUtils.GetAttributeValue<int>(item, "IsLock", 0),
								LockTime = XmlUtils.GetAttributeValue<string>(item, "LockTime"),
								UnlockTime = XmlUtils.GetAttributeValue<string>(item, "UnlockTime"),
								LockDuration = XmlUtils.GetAttributeValue<int>(item, "LockDuration", 0),
								Money = XmlUtils.GetAttributeValue<int>(item, "Money", 0),
								Authority = XmlUtils.GetAttributeValue<string>(item, "Authority"),
								HeadImg = XmlUtils.GetAttributeValue<string>(item, "HeadImg"),
								IsAdmin = XmlUtils.GetAttributeValue<int>(item, "IsAdmin", 0),
								RegTime = XmlUtils.GetAttributeValue<string>(item, "RegTime"),
								LoginIP = XmlUtils.GetAttributeValue<string>(item, "LoginIP"),
								MGroup = XmlUtils.GetAttributeValue<string>(item, "MGroup"),
								PawToken = XmlUtils.GetAttributeValue<string>(item, "PassToken"),
								Email = XmlUtils.GetAttributeValue<string>(item, "Email"),
								Status = XmlUtils.GetAttributeValue<int>(item, "Status", 1),
								LockReason = XmlUtils.GetAttributeValue<string>(item, "LockReason"),
								EmailCount = XmlUtils.GetAttributeValue<int>(item, "EmailCount", 0),
								EmailTime = XmlUtils.GetAttributeValue<string>(item, "EmailTime"),
								Die = XmlUtils.GetAttributeValue<int>(item, "Die", 0),
								Moblie = XmlUtils.GetAttributeValue<string>(item, "Moblie"),
								AreaCode = XmlUtils.GetAttributeValue<string>(item, "AreaCode")
							});
						}
						catch (Exception)
						{
						}
					}
					success(list, attributeValue);
				}
				catch (Exception obj)
				{
					failure(obj);
				}
			}, delegate(Exception error)
			{
				failure(error);
			});
		}

		// Token: 0x060017CF RID: 6095 RVA: 0x000DF72C File Offset: 0x000DD92C
		public static void UpdateLockState(int id, int lockState, string reason, int duration, CancellableProgress progress, Action<byte[]> success, Action<Exception> failure)
		{
			progress = (progress ?? new CancellableProgress());
			if (!WebManager.IsInternetConnectionAvailable())
			{
				failure(new InvalidOperationException("Internet connection is unavailable."));
				return;
			}
			Dictionary<string, string> header = new Dictionary<string, string>();
			header.Add("Content-Type", "application/x-www-form-urlencoded");
			Dictionary<string, string> dictionary = new Dictionary<string, string>
			{
				{
					"Action",
					"UpdateLockState"
				},
				{
					"Id",
					id.ToString()
				},
				{
					"Operater",
					SettingsManager.CommunityAccessToken
				},
				{
					"LockState",
					lockState.ToString()
				},
				{
					"Duration",
					duration.ToString()
				},
				{
					"Reason",
					reason
				}
			};
			WebManager.Post(SchubExternalContentProvider.GetPath("/com/api/zh/userList"), null, header, WebManager.UrlParametersToStream(dictionary), progress, delegate(byte[] data)
			{
				success(data);
			}, delegate(Exception error)
			{
				failure(error);
			});
		}

		// Token: 0x060017D0 RID: 6096 RVA: 0x000DF828 File Offset: 0x000DDA28
		public static void ResetPassword(int id, CancellableProgress progress, Action<byte[]> success, Action<Exception> failure)
		{
			progress = (progress ?? new CancellableProgress());
			if (!WebManager.IsInternetConnectionAvailable())
			{
				failure(new InvalidOperationException("Internet connection is unavailable."));
				return;
			}
			Dictionary<string, string> header = new Dictionary<string, string>
			{
				{
					"Content-Type",
					"application/x-www-form-urlencoded"
				}
			};
			Dictionary<string, string> dictionary = new Dictionary<string, string>
			{
				{
					"Action",
					"ResetPassword"
				},
				{
					"Id",
					id.ToString()
				},
				{
					"Operater",
					SettingsManager.CommunityAccessToken
				}
			};
			WebManager.Post(SchubExternalContentProvider.GetPath("/com/api/zh/userList"), null, header, WebManager.UrlParametersToStream(dictionary), progress, delegate(byte[] data)
			{
				success(data);
			}, delegate(Exception error)
			{
				failure(error);
			});
		}

		// Token: 0x060017D1 RID: 6097 RVA: 0x000DF8F0 File Offset: 0x000DDAF0
		public static void UpdateBoutique(string type, int id, int boutique, CancellableProgress progress, Action<byte[]> success, Action<Exception> failure)
		{
			progress = (progress ?? new CancellableProgress());
			if (!WebManager.IsInternetConnectionAvailable())
			{
				failure(new InvalidOperationException("Internet connection is unavailable."));
				return;
			}
			Dictionary<string, string> header = new Dictionary<string, string>
			{
				{
					"Content-Type",
					"application/x-www-form-urlencoded"
				}
			};
			Dictionary<string, string> dictionary = new Dictionary<string, string>
			{
				{
					"Type",
					type
				},
				{
					"Id",
					id.ToString()
				},
				{
					"Operater",
					SettingsManager.CommunityAccessToken
				},
				{
					"Boutique",
					boutique.ToString()
				}
			};
			WebManager.Post(SchubExternalContentProvider.GetPath("/com/api/zh/boutique"), null, header, WebManager.UrlParametersToStream(dictionary), progress, delegate(byte[] data)
			{
				success(data);
			}, delegate(Exception error)
			{
				failure(error);
			});
		}

		// Token: 0x060017D2 RID: 6098 RVA: 0x000DF9C8 File Offset: 0x000DDBC8
		public static void UpdateHidePara(int id, int isShow, CancellableProgress progress, Action<byte[]> success, Action<Exception> failure)
		{
			progress = (progress ?? new CancellableProgress());
			if (!WebManager.IsInternetConnectionAvailable())
			{
				failure(new InvalidOperationException("Internet connection is unavailable."));
				return;
			}
			Dictionary<string, string> header = new Dictionary<string, string>
			{
				{
					"Content-Type",
					"application/x-www-form-urlencoded"
				}
			};
			Dictionary<string, string> dictionary = new Dictionary<string, string>
			{
				{
					"Id",
					id.ToString()
				},
				{
					"Operater",
					SettingsManager.CommunityAccessToken
				},
				{
					"IsShow",
					isShow.ToString()
				}
			};
			WebManager.Post(SchubExternalContentProvider.GetPath("/com/api/zh/hide"), null, header, WebManager.UrlParametersToStream(dictionary), progress, delegate(byte[] data)
			{
				success(data);
			}, delegate(Exception error)
			{
				failure(error);
			});
		}

		// Token: 0x060017D3 RID: 6099 RVA: 0x000DFA94 File Offset: 0x000DDC94
		public static void DeleteFile(int id, CancellableProgress progress, Action<byte[]> success, Action<Exception> failure)
		{
			progress = (progress ?? new CancellableProgress());
			if (!WebManager.IsInternetConnectionAvailable())
			{
				failure(new InvalidOperationException("Internet connection is unavailable."));
				return;
			}
			Dictionary<string, string> header = new Dictionary<string, string>();
			header.Add("Content-Type", "application/x-www-form-urlencoded");
			Dictionary<string, string> dictionary = new Dictionary<string, string>
			{
				{
					"Id",
					id.ToString()
				},
				{
					"Operater",
					SettingsManager.CommunityAccessToken
				}
			};
			WebManager.Post(SchubExternalContentProvider.GetPath("/com/api/zh/deleteFile"), null, header, WebManager.UrlParametersToStream(dictionary), progress, delegate(byte[] data)
			{
				success(data);
			}, delegate(Exception error)
			{
				failure(error);
			});
		}

		// Token: 0x060017D4 RID: 6100 RVA: 0x000DFB4C File Offset: 0x000DDD4C
		public static void IsAdmin(CancellableProgress progress, Action<bool> success, Action<Exception> failure)
		{
			progress = (progress ?? new CancellableProgress());
			if (!WebManager.IsInternetConnectionAvailable())
			{
				failure(new InvalidOperationException("Internet connection is unavailable."));
				return;
			}
			Dictionary<string, string> header = new Dictionary<string, string>
			{
				{
					"Content-Type",
					"application/x-www-form-urlencoded"
				}
			};
			Dictionary<string, string> dictionary = new Dictionary<string, string>
			{
				{
					"Operater",
					SettingsManager.CommunityAccessToken
				}
			};
			WebManager.Post(SchubExternalContentProvider.GetPath("/com/api/zh/userList"), null, header, WebManager.UrlParametersToStream(dictionary), progress, delegate(byte[] data)
			{
				JsonObject result = (JsonObject)WebManager.JsonFromBytes(data);
				if (result.ContainsKey("code"))
				{
					success(result["code"].ToString() == "200");
				}
			}, delegate(Exception error)
			{
				failure(error);
			});
		}

		// Token: 0x04000FCB RID: 4043
		public static string m_scResDirAddress = SchubExternalContentProvider.GetPath("/com/list");

		// Token: 0x04000FCC RID: 4044
		public static Dictionary<string, string> m_idToAddressMap = new Dictionary<string, string>();

		// Token: 0x04000FCD RID: 4045
		public static Dictionary<string, bool> m_feedbackCache = new Dictionary<string, bool>();
	}
}
