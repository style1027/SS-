using System;
using System.IO;
using System.Threading.Tasks;
using System.Xml.Linq;
using Engine;
using XmlUtilities;

namespace Game
{
	// Token: 0x02000394 RID: 916
	public class VersionConverter126To127 : VersionConverter
	{
		// Token: 0x17000434 RID: 1076
		// (get) Token: 0x06001E69 RID: 7785 RVA: 0x001150FC File Offset: 0x001132FC
		public override string SourceVersion
		{
			get
			{
				return "1.26";
			}
		}

		// Token: 0x17000435 RID: 1077
		// (get) Token: 0x06001E6A RID: 7786 RVA: 0x00115103 File Offset: 0x00113303
		public override string TargetVersion
		{
			get
			{
				return "1.27";
			}
		}

		// Token: 0x06001E6B RID: 7787 RVA: 0x0011510A File Offset: 0x0011330A
		public override void ConvertProjectXml(XElement projectNode)
		{
			XmlUtils.SetAttributeValue(projectNode, "Version", this.TargetVersion);
			this.ConvertTypesToEngine(projectNode);
		}

		// Token: 0x06001E6C RID: 7788 RVA: 0x00115124 File Offset: 0x00113324
		public override void ConvertWorld(string directoryName)
		{
			string path = Storage.CombinePaths(new string[]
			{
				directoryName,
				"Project.xml"
			});
			XElement xElement;
			using (Stream stream = Storage.OpenFile(path, OpenFileMode.Read))
			{
				xElement = XmlUtils.LoadXmlFromStream(stream, null, true);
			}
			this.ConvertProjectXml(xElement);
			using (Stream stream2 = Storage.OpenFile(path, OpenFileMode.Create))
			{
				XmlUtils.SaveXmlToStream(xElement, stream2, null, true);
			}
		}

		// Token: 0x06001E6D RID: 7789 RVA: 0x001151A8 File Offset: 0x001133A8
		public static void MigrateDataFromIsolatedStorageWithDialog()
		{
			try
			{
				if (Storage.DirectoryExists("app:/.config/.isolated-storage"))
				{
					Log.Information("1.26 data found, starting migration to 1.27.");
					BusyDialog dialog = new BusyDialog("Please wait", "Migrating 1.26 data to 1.27 format...");
					DialogsManager.ShowDialog(null, dialog);
					Task.Run(delegate()
					{
						string empty = string.Empty;
						string empty2 = string.Empty;
						try
						{
							int num = VersionConverter126To127.MigrateFolder("app:/.config/.isolated-storage", "data:");
							empty = "Migration Successful";
							empty2 = string.Format("{0} file(s) were migrated from 1.26 to 1.27.", num);
							AnalyticsManager.LogEvent("[Migration to 1.27]", new AnalyticsParameter[]
							{
								new AnalyticsParameter("Details", empty2)
							});
						}
						catch (Exception ex2)
						{
							empty = "Migration Failed";
							empty2 = ex2.Message;
							Log.Error("Migration to 1.27 failed, reason: {0}", new object[]
							{
								ex2.Message
							});
							AnalyticsManager.LogError("Migration to 1.27 failed", ex2);
						}
						DialogsManager.HideDialog(dialog);
						DialogsManager.ShowDialog(null, new MessageDialog(empty, empty2, "OK", null, null));
						Dispatcher.Dispatch(delegate
						{
							SettingsManager.LoadSettings();
						}, false);
					});
				}
			}
			catch (Exception ex)
			{
				Log.Error("Failed to migrate data. Reason: {0}", new object[]
				{
					ex.Message
				});
				AnalyticsManager.LogError("Migration to 1.27 failed", ex);
			}
		}

		// Token: 0x06001E6E RID: 7790 RVA: 0x00115240 File Offset: 0x00113440
		public void ConvertTypesToEngine(XElement node)
		{
			foreach (XElement item in node.DescendantsAndSelf("Value"))
			{
				XAttribute xAttribute = item.Attribute("Type");
				if (xAttribute != null)
				{
					if (xAttribute.Value == "Microsoft.Xna.Framework.Vector2")
					{
						xAttribute.Value = "Engine.Vector2";
					}
					else if (xAttribute.Value == "Microsoft.Xna.Framework.Vector3")
					{
						xAttribute.Value = "Engine.Vector3";
					}
					else if (xAttribute.Value == "Microsoft.Xna.Framework.Vector4")
					{
						xAttribute.Value = "Engine.Vector4";
					}
					else if (xAttribute.Value == "Microsoft.Xna.Framework.Quaternion")
					{
						xAttribute.Value = "Engine.Quaternion";
					}
					else if (xAttribute.Value == "Microsoft.Xna.Framework.Matrix")
					{
						xAttribute.Value = "Engine.Matrix";
					}
					else if (xAttribute.Value == "Microsoft.Xna.Framework.Point")
					{
						xAttribute.Value = "Engine.Point2";
					}
					else if (xAttribute.Value == "Microsoft.Xna.Framework.Color")
					{
						xAttribute.Value = "Engine.Color";
					}
					else if (xAttribute.Value == "Game.Point3")
					{
						xAttribute.Value = "Engine.Point3";
					}
				}
			}
		}

		// Token: 0x06001E6F RID: 7791 RVA: 0x001153B8 File Offset: 0x001135B8
		public static int MigrateFolder(string sourceFolderName, string targetFolderName)
		{
			int num = 0;
			Storage.CreateDirectory(targetFolderName);
			foreach (string item in Storage.ListDirectoryNames(sourceFolderName))
			{
				num += VersionConverter126To127.MigrateFolder(Storage.CombinePaths(new string[]
				{
					sourceFolderName,
					item
				}), Storage.CombinePaths(new string[]
				{
					targetFolderName,
					item
				}));
			}
			foreach (string item2 in Storage.ListFileNames(sourceFolderName))
			{
				VersionConverter126To127.MigrateFile(Storage.CombinePaths(new string[]
				{
					sourceFolderName,
					item2
				}), targetFolderName);
				num++;
			}
			Storage.DeleteDirectory(sourceFolderName);
			Log.Information("Migrated {0}", new object[]
			{
				sourceFolderName
			});
			return num;
		}

		// Token: 0x06001E70 RID: 7792 RVA: 0x001154A4 File Offset: 0x001136A4
		public static void MigrateFile(string sourceFileName, string targetFolderName)
		{
			Storage.CopyFile(sourceFileName, Storage.CombinePaths(new string[]
			{
				targetFolderName,
				Storage.GetFileName(sourceFileName)
			}));
			Storage.DeleteFile(sourceFileName);
			Log.Information("Migrated {0}", new object[]
			{
				sourceFileName
			});
		}
	}
}
