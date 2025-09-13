using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Xml.Linq;
using Engine;
using SimpleJson;
using XmlUtilities;

namespace Game
{
	// Token: 0x02000307 RID: 775
	public static class MotdManager
	{
		// Token: 0x17000358 RID: 856
		// (get) Token: 0x06001A18 RID: 6680 RVA: 0x000F17BA File Offset: 0x000EF9BA
		// (set) Token: 0x06001A19 RID: 6681 RVA: 0x000F17C1 File Offset: 0x000EF9C1
		public static MotdManager.Message MessageOfTheDay
		{
			get
			{
				return MotdManager.m_message;
			}
			set
			{
				MotdManager.m_message = value;
				Action messageOfTheDayUpdated = MotdManager.MessageOfTheDayUpdated;
				if (messageOfTheDayUpdated == null)
				{
					return;
				}
				messageOfTheDayUpdated();
			}
		}

		// Token: 0x14000018 RID: 24
		// (add) Token: 0x06001A1A RID: 6682 RVA: 0x000F17D8 File Offset: 0x000EF9D8
		// (remove) Token: 0x06001A1B RID: 6683 RVA: 0x000F180C File Offset: 0x000EFA0C
		public static event Action MessageOfTheDayUpdated;

		// Token: 0x06001A1C RID: 6684 RVA: 0x000F183F File Offset: 0x000EFA3F
		public static void ForceRedownload()
		{
			SettingsManager.MotdLastUpdateTime = DateTime.MinValue;
		}

		// Token: 0x06001A1D RID: 6685 RVA: 0x000F184B File Offset: 0x000EFA4B
		public static void Initialize()
		{
			if (VersionsManager.Version != VersionsManager.LastLaunchedVersion)
			{
				MotdManager.ForceRedownload();
			}
		}

		// Token: 0x06001A1E RID: 6686 RVA: 0x000F1864 File Offset: 0x000EFA64
		public static void UpdateVersion()
		{
			string url = string.Format(SettingsManager.MotdUpdateCheckUrl, new object[]
			{
				VersionsManager.SerializationVersion,
				VersionsManager.Platform,
				"1.42",
				LanguageControl.LName()
			});
			WebManager.Get(url, null, null, new CancellableProgress(), delegate(byte[] data)
			{
				MotdManager.UpdateResult = SimpleJson.DeserializeObject<JsonObject>(Encoding.UTF8.GetString(data));
			}, delegate(Exception ex)
			{
				Log.Error("Failed processing Update check. Reason: " + ex.Message);
			});
		}

		// Token: 0x06001A1F RID: 6687 RVA: 0x000F18F4 File Offset: 0x000EFAF4
		public static void DownloadMotd()
		{
			string url = MotdManager.GetMotdUrl();
			WebManager.Get(url, null, null, null, delegate(byte[] result)
			{
				try
				{
					string motdLastDownloadedData = MotdManager.UnpackMotd(result);
					MotdManager.MessageOfTheDay = null;
					SettingsManager.MotdLastDownloadedData = motdLastDownloadedData;
					Log.Information("Downloaded MOTD");
				}
				catch (Exception ex)
				{
					Log.Error("Failed processing MOTD string. Reason: " + ex.Message);
				}
			}, delegate(Exception error)
			{
				Log.Error("Failed downloading MOTD. Reason: {0}", new object[]
				{
					error.Message
				});
			});
		}

		// Token: 0x06001A20 RID: 6688 RVA: 0x000F1950 File Offset: 0x000EFB50
		public static void ClientCheck()
		{
			try
			{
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
						"version",
						"x25.01.17"
					}
				};
				WebManager.Post(SchubExternalContentProvider.GetPath("/com/api/zh/forceCheckCode"), null, header, WebManager.UrlParametersToStream(dictionary), new CancellableProgress(), delegate(byte[] data)
				{
					MotdManager.forceChecked = true;
					JsonObject result = (JsonObject)WebManager.JsonFromBytes(data);
					if (result.ContainsKey("code") && result["code"].ToString() == "200" && result.ContainsKey("msg") && result["msg"].ToString() == "Bomb")
					{
						Log.Warning("当前版本已过期，请等待新版本");
						Environment.Exit(0);
					}
				}, delegate(Exception ex)
				{
				});
			}
			catch
			{
			}
		}

		// Token: 0x06001A21 RID: 6689 RVA: 0x000F19F8 File Offset: 0x000EFBF8
		public static void Update()
		{
			if (Time.PeriodicEvent(60.0, 15.0))
			{
				DatabaseManager.CheckDataBaseValid();
			}
			if (!MotdManager.forceChecked && Time.PeriodicEvent(30.0, 15.0))
			{
				MotdManager.ClientCheck();
			}
			if (MotdManager.CanDownloadMotd)
			{
				MotdManager.DownloadMotd();
				CommunityContentManager.IsAdmin(new CancellableProgress(), delegate(bool isAdmin)
				{
					MotdManager.m_isAdmin = isAdmin;
				}, delegate(Exception e)
				{
				});
				MotdManager.CanDownloadMotd = false;
			}
			if (MotdManager.MessageOfTheDay == null && !string.IsNullOrEmpty(SettingsManager.MotdLastDownloadedData))
			{
				MotdManager.MessageOfTheDay = MotdManager.ParseMotd(SettingsManager.MotdLastDownloadedData);
				if (MotdManager.MessageOfTheDay == null)
				{
					SettingsManager.MotdLastDownloadedData = string.Empty;
				}
				if (MotdManager.m_bulletin != null && SettingsManager.BulletinTime != MotdManager.m_bulletin.Time)
				{
					if (MotdManager.IsCNLanguageType() && MotdManager.m_bulletin.Title.ToLower() != "null")
					{
						MotdManager.CanShowBulletin = true;
						return;
					}
					if (!MotdManager.IsCNLanguageType() && MotdManager.m_bulletin.EnTitle.ToLower() != "null")
					{
						MotdManager.CanShowBulletin = true;
					}
				}
			}
		}

		// Token: 0x06001A22 RID: 6690 RVA: 0x000F1B4C File Offset: 0x000EFD4C
		public static string UnpackMotd(byte[] data)
		{
			string result;
			using (MemoryStream stream = new MemoryStream(data))
			{
				result = new StreamReader(stream).ReadToEnd();
			}
			return result;
		}

		// Token: 0x06001A23 RID: 6691 RVA: 0x000F1B8C File Offset: 0x000EFD8C
		public static MotdManager.Message ParseMotd(string dataString)
		{
			try
			{
				int num = dataString.IndexOf("<Motd");
				if (num < 0)
				{
					throw new InvalidOperationException("Invalid MOTD data string.");
				}
				int num2 = dataString.IndexOf("</Motd>");
				if (num2 >= 0 && num2 > num)
				{
					num2 += 7;
				}
				XElement xElement = XmlUtils.LoadXmlFromString(dataString.Substring(num, num2 - num), true);
				SettingsManager.MotdUpdatePeriodHours = (double)XmlUtils.GetAttributeValue<int>(xElement, "UpdatePeriodHours", 24);
				SettingsManager.MotdUpdateUrl = XmlUtils.GetAttributeValue<string>(xElement, "UpdateUrl", SettingsManager.MotdUpdateUrl);
				MotdManager.Message message = new MotdManager.Message();
				foreach (XElement item2 in xElement.Elements())
				{
					if (Widget.IsNodeIncludedOnCurrentPlatform(item2))
					{
						MotdManager.Line item3 = new MotdManager.Line
						{
							Time = XmlUtils.GetAttributeValue<float>(item2, "Time"),
							Node = item2.Elements().FirstOrDefault<XElement>(),
							Text = item2.Value
						};
						message.Lines.Add(item3);
					}
				}
				MotdManager.LoadBulletin(dataString);
				MotdManager.LoadFilterMods(dataString);
				return message;
			}
			catch (Exception ex)
			{
				Log.Warning("Failed extracting MOTD string. Reason: " + ex.Message);
			}
			return null;
		}

		// Token: 0x06001A24 RID: 6692 RVA: 0x000F1CEC File Offset: 0x000EFEEC
		public static void LoadBulletin(string dataString)
		{
			int num = dataString.IndexOf("<Motd2");
			if (num < 0)
			{
				throw new InvalidOperationException("Invalid MOTD2 data string.");
			}
			int num2 = dataString.IndexOf("</Motd2>");
			if (num2 >= 0 && num2 > num)
			{
				num2 += 8;
			}
			XElement xElement = XmlUtils.LoadXmlFromString(dataString.Substring(num, num2 - num), true);
			string languageType = (!ModsManager.Configs.ContainsKey("Language")) ? "zh-CN" : ModsManager.Configs["Language"];
			foreach (XElement item in xElement.Elements())
			{
				if (item.Name.LocalName == "Bulletin")
				{
					MotdManager.m_bulletin = new MotdManager.Bulletin();
					MotdManager.m_bulletin.Title = item.Attribute("Title").Value;
					MotdManager.m_bulletin.EnTitle = item.Attribute("EnTitle").Value;
					MotdManager.m_bulletin.Time = languageType + "$" + item.Attribute("Time").Value;
					MotdManager.m_bulletin.Content = item.Element("Content").Value;
					MotdManager.m_bulletin.EnContent = item.Element("EnContent").Value;
					break;
				}
			}
		}

		// Token: 0x06001A25 RID: 6693 RVA: 0x000F1E7C File Offset: 0x000F007C
		public static void SaveBulletin(string dataString, CancellableProgress progress, Action<byte[]> success, Action<Exception> failure)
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
				},
				{
					"Content",
					dataString
				}
			};
			WebManager.Post(SchubExternalContentProvider.GetPath("/com/api/zh/setnotice"), null, header, WebManager.UrlParametersToStream(dictionary), progress, delegate(byte[] data)
			{
				success(data);
			}, delegate(Exception error)
			{
				failure(error);
			});
		}

		// Token: 0x06001A26 RID: 6694 RVA: 0x000F1F30 File Offset: 0x000F0130
		public static void LoadFilterMods(string dataString)
		{
			int num = dataString.IndexOf("<Motd3");
			if (num < 0)
			{
				throw new InvalidOperationException("Invalid MOTD3 data string.");
			}
			int num2 = dataString.IndexOf("</Motd3>");
			if (num2 >= 0 && num2 > num)
			{
				num2 += 8;
			}
			XElement xElement = XmlUtils.LoadXmlFromString(dataString.Substring(num, num2 - num), true);
			MotdManager.FilterModAll.Clear();
			foreach (XElement item in xElement.Elements())
			{
				if (item.Name.LocalName == "FilterMod")
				{
					MotdManager.FilterMod filterMod = new MotdManager.FilterMod();
					filterMod.Name = item.Attribute("Name").Value;
					filterMod.PackageName = item.Attribute("PackageName").Value;
					filterMod.Version = item.Attribute("Version").Value;
					filterMod.FilterAPIVersion = item.Attribute("FilterAPIVersion").Value;
					filterMod.Explanation = item.Value;
					MotdManager.FilterModAll.Add(filterMod);
				}
			}
		}

		// Token: 0x06001A27 RID: 6695 RVA: 0x000F207C File Offset: 0x000F027C
		public static void ShowBulletin()
		{
			try
			{
				string time = MotdManager.m_bulletin.Time.Contains("$") ? MotdManager.m_bulletin.Time.Split(new char[]
				{
					'$'
				}, StringSplitOptions.RemoveEmptyEntries)[1] : string.Empty;
				if (!string.IsNullOrEmpty(time))
				{
					time = (MotdManager.IsCNLanguageType() ? "公告发布时间: " : "Time: ") + time;
				}
				string title = MotdManager.IsCNLanguageType() ? MotdManager.m_bulletin.Title : MotdManager.m_bulletin.EnTitle;
				string content = MotdManager.IsCNLanguageType() ? MotdManager.m_bulletin.Content : MotdManager.m_bulletin.EnContent;
				BulletinDialog bulletinDialog = new BulletinDialog(title, content, time, delegate()
				{
					SettingsManager.BulletinTime = MotdManager.m_bulletin.Time;
				}, delegate(LabelWidget titleLabel, LabelWidget contentLabel)
				{
					DialogsManager.ShowDialog(null, new TextBoxDialog("请输入标题", titleLabel.Text, 1024, delegate(string inputTitle)
					{
						DialogsManager.ShowDialog(null, new TextBoxDialog("请输入内容", contentLabel.Text.Replace("\n", "[n]"), 8192, delegate(string inputContent)
						{
							if (!string.IsNullOrEmpty(inputTitle) && !string.IsNullOrEmpty(inputContent))
							{
								titleLabel.Text = inputTitle;
								contentLabel.Text = inputContent.Replace("[n]", "\n");
								if (MotdManager.IsCNLanguageType())
								{
									MotdManager.m_bulletin.Title = titleLabel.Text;
									MotdManager.m_bulletin.Content = contentLabel.Text;
								}
								else
								{
									MotdManager.m_bulletin.EnTitle = titleLabel.Text;
									MotdManager.m_bulletin.EnContent = contentLabel.Text;
								}
								string languageType = (!ModsManager.Configs.ContainsKey("Language")) ? "zh-CN" : ModsManager.Configs["Language"];
								MotdManager.m_bulletin.Time = languageType + "$" + DateTime.Now.ToString();
							}
						}, delegate(TextBoxWidget textBox)
						{
							textBox.Text = textBox.Text.Replace("\n", "[n]");
						}));
					}));
				}, delegate(LabelWidget titleLabel, LabelWidget contentLabel)
				{
					int num = SettingsManager.MotdLastDownloadedData.IndexOf("<Motd2");
					int num2 = SettingsManager.MotdLastDownloadedData.IndexOf("</Motd2>") + 8;
					XElement xElement = XmlUtils.LoadXmlFromString(SettingsManager.MotdLastDownloadedData.Substring(num, num2 - num), true);
					string text = (!ModsManager.Configs.ContainsKey("Language")) ? "zh-CN" : ModsManager.Configs["Language"];
					foreach (XElement item in xElement.Elements())
					{
						if (item.Name.LocalName == "Bulletin")
						{
							if (MotdManager.IsCNLanguageType())
							{
								item.Attribute("Title").Value = titleLabel.m_text;
								item.Element("Content").Value = contentLabel.m_text;
							}
							else
							{
								item.Attribute("EnTitle").Value = titleLabel.m_text;
								item.Element("EnContent").Value = contentLabel.m_text;
							}
							item.Attribute("Time").Value = DateTime.Now.ToString();
							break;
						}
					}
					string newDownloadedData = SettingsManager.MotdLastDownloadedData.Substring(0, num);
					newDownloadedData += xElement.ToString();
					newDownloadedData += SettingsManager.MotdLastDownloadedData.Substring(num2);
					CancellableBusyDialog busyDialog = new CancellableBusyDialog("操作等待中", false, false);
					DialogsManager.ShowDialog(null, busyDialog);
					MotdManager.SaveBulletin(newDownloadedData, busyDialog.Progress, delegate(byte[] data)
					{
						DialogsManager.HideDialog(busyDialog);
						JsonObject result = (JsonObject)WebManager.JsonFromBytes(data);
						string msg = (result[0].ToString() == "200") ? "公告已更新,建议重启游戏检查效果" : result[1].ToString();
						if (result[0].ToString() == "200")
						{
							SettingsManager.MotdLastDownloadedData = newDownloadedData;
						}
						DialogsManager.ShowDialog(null, new MessageDialog("操作成功", msg, LanguageControl.Ok, null, null));
					}, delegate(Exception e)
					{
						DialogsManager.HideDialog(busyDialog);
						Log.Error("SaveBulletin:" + e.Message);
					});
				});
				CommunityContentManager.IsAdmin(new CancellableProgress(), delegate(bool isAdmin)
				{
					MotdManager.m_isAdmin = isAdmin;
				}, delegate(Exception e)
				{
				});
				bulletinDialog.m_editButton.IsVisible = MotdManager.m_isAdmin;
				bulletinDialog.m_updateButton.IsVisible = MotdManager.m_isAdmin;
				DialogsManager.ShowDialog(null, bulletinDialog);
				MotdManager.CanShowBulletin = false;
			}
			catch (Exception ex)
			{
				Log.Warning("Failed ShowBulletin. Reason: " + ex.Message);
			}
		}

		// Token: 0x06001A28 RID: 6696 RVA: 0x000F2238 File Offset: 0x000F0438
		public static bool IsCNLanguageType()
		{
			string languageType = (!ModsManager.Configs.ContainsKey("Language")) ? "zh-CN" : ModsManager.Configs["Language"];
			return languageType == "zh-CN";
		}

		// Token: 0x06001A29 RID: 6697 RVA: 0x000F2278 File Offset: 0x000F0478
		public static string GetMotdUrl()
		{
			string languageType = (!ModsManager.Configs.ContainsKey("Language")) ? "zh-CN" : ModsManager.Configs["Language"];
			return string.Format(SettingsManager.MotdUpdateUrl, VersionsManager.SerializationVersion, languageType);
		}

		// Token: 0x040011B9 RID: 4537
		public static MotdManager.Bulletin m_bulletin;

		// Token: 0x040011BA RID: 4538
		public static bool CanShowBulletin = false;

		// Token: 0x040011BB RID: 4539
		public static bool CanDownloadMotd = true;

		// Token: 0x040011BC RID: 4540
		public static bool forceChecked = false;

		// Token: 0x040011BD RID: 4541
		public static List<MotdManager.FilterMod> FilterModAll = new List<MotdManager.FilterMod>();

		// Token: 0x040011BE RID: 4542
		public static MotdManager.Message m_message;

		// Token: 0x040011BF RID: 4543
		public static JsonObject UpdateResult = null;

		// Token: 0x040011C0 RID: 4544
		public static bool m_isAdmin;

		// Token: 0x02000697 RID: 1687
		public class Message
		{
			// Token: 0x04002221 RID: 8737
			public List<MotdManager.Line> Lines = new List<MotdManager.Line>();
		}

		// Token: 0x02000698 RID: 1688
		public class Line
		{
			// Token: 0x04002222 RID: 8738
			public float Time;

			// Token: 0x04002223 RID: 8739
			public XElement Node;

			// Token: 0x04002224 RID: 8740
			public string Text;
		}

		// Token: 0x02000699 RID: 1689
		public class Bulletin
		{
			// Token: 0x04002225 RID: 8741
			public string Title = string.Empty;

			// Token: 0x04002226 RID: 8742
			public string EnTitle = string.Empty;

			// Token: 0x04002227 RID: 8743
			public string Time = string.Empty;

			// Token: 0x04002228 RID: 8744
			public string Content = string.Empty;

			// Token: 0x04002229 RID: 8745
			public string EnContent = string.Empty;
		}

		// Token: 0x0200069A RID: 1690
		public class FilterMod
		{
			// Token: 0x0400222A RID: 8746
			public string Name = string.Empty;

			// Token: 0x0400222B RID: 8747
			public string PackageName = string.Empty;

			// Token: 0x0400222C RID: 8748
			public string Version = string.Empty;

			// Token: 0x0400222D RID: 8749
			public string FilterAPIVersion = string.Empty;

			// Token: 0x0400222E RID: 8750
			public string Explanation = string.Empty;
		}
	}
}
