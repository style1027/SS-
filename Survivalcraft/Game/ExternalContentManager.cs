using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Engine;

namespace Game
{
	// Token: 0x020002C3 RID: 707
	public static class ExternalContentManager
	{
		// Token: 0x1700030D RID: 781
		// (get) Token: 0x060018A3 RID: 6307 RVA: 0x000E5874 File Offset: 0x000E3A74
		public static IExternalContentProvider DefaultProvider
		{
			get
			{
				if (ExternalContentManager.Providers.Count <= 0)
				{
					return null;
				}
				return ExternalContentManager.Providers[0];
			}
		}

		// Token: 0x1700030E RID: 782
		// (get) Token: 0x060018A4 RID: 6308 RVA: 0x000E58A1 File Offset: 0x000E3AA1
		public static ReadOnlyList<IExternalContentProvider> Providers
		{
			get
			{
				return new ReadOnlyList<IExternalContentProvider>(ExternalContentManager.m_providers);
			}
		}

		// Token: 0x060018A5 RID: 6309 RVA: 0x000E58AD File Offset: 0x000E3AAD
		public static void Initialize()
		{
			ExternalContentManager.m_providers = new List<IExternalContentProvider>
			{
				new SchubExternalContentProvider(),
				new DiskExternalContentProvider(),
				new DropboxExternalContentProvider(),
				new TransferShExternalContentProvider()
			};
		}

		// Token: 0x060018A6 RID: 6310 RVA: 0x000E58E8 File Offset: 0x000E3AE8
		public static ExternalContentType ExtensionToType(string extension)
		{
			extension = extension.ToLower();
			Func<string, bool> <>9__0;
			foreach (object obj in Enum.GetValues(typeof(ExternalContentType)))
			{
				ExternalContentType value = (ExternalContentType)obj;
				IEnumerable<string> entryTypeExtensions = ExternalContentManager.GetEntryTypeExtensions(value);
				Func<string, bool> predicate;
				if ((predicate = <>9__0) == null)
				{
					predicate = (<>9__0 = ((string e) => e == extension));
				}
				if (entryTypeExtensions.FirstOrDefault(predicate) != null)
				{
					return value;
				}
			}
			return ExternalContentType.Unknown;
		}

		// Token: 0x060018A7 RID: 6311 RVA: 0x000E599C File Offset: 0x000E3B9C
		public static IEnumerable<string> GetEntryTypeExtensions(ExternalContentType type)
		{
			ExternalContentManager.<GetEntryTypeExtensions>d__8 <GetEntryTypeExtensions>d__ = new ExternalContentManager.<GetEntryTypeExtensions>d__8(-2);
			<GetEntryTypeExtensions>d__.<>3__type = type;
			return <GetEntryTypeExtensions>d__;
		}

		// Token: 0x060018A8 RID: 6312 RVA: 0x000E59AC File Offset: 0x000E3BAC
		public static Subtexture GetEntryTypeIcon(ExternalContentType type)
		{
			switch (type)
			{
			case ExternalContentType.Directory:
				return ContentManager.Get<Subtexture>("Textures/Atlas/FolderIcon", null);
			case ExternalContentType.World:
				return ContentManager.Get<Subtexture>("Textures/Atlas/WorldIcon", null);
			case ExternalContentType.BlocksTexture:
				return ContentManager.Get<Subtexture>("Textures/Atlas/TexturePackIcon", null);
			case ExternalContentType.CharacterSkin:
				return ContentManager.Get<Subtexture>("Textures/Atlas/CharacterSkinIcon", null);
			case ExternalContentType.FurniturePack:
				return ContentManager.Get<Subtexture>("Textures/Atlas/FurnitureIcon", null);
			default:
				return ContentManager.Get<Subtexture>("Textures/Atlas/QuestionMarkIcon", null);
			}
		}

		// Token: 0x060018A9 RID: 6313 RVA: 0x000E5A20 File Offset: 0x000E3C20
		public static string GetEntryTypeDescription(ExternalContentType type)
		{
			switch (type)
			{
			case ExternalContentType.Directory:
				return LanguageControl.Get(new string[]
				{
					ExternalContentManager.fName,
					"Directory"
				});
			case ExternalContentType.World:
				return LanguageControl.Get(new string[]
				{
					ExternalContentManager.fName,
					"World"
				});
			case ExternalContentType.BlocksTexture:
				return LanguageControl.Get(new string[]
				{
					ExternalContentManager.fName,
					"Blocks Texture"
				});
			case ExternalContentType.CharacterSkin:
				return LanguageControl.Get(new string[]
				{
					ExternalContentManager.fName,
					"Character Skin"
				});
			case ExternalContentType.FurniturePack:
				return LanguageControl.Get(new string[]
				{
					ExternalContentManager.fName,
					"Furniture Pack"
				});
			default:
				return string.Empty;
			}
		}

		// Token: 0x060018AA RID: 6314 RVA: 0x000E5ADF File Offset: 0x000E3CDF
		public static bool IsEntryTypeDownloadSupported(ExternalContentType type)
		{
			switch (type)
			{
			case ExternalContentType.World:
				return true;
			case ExternalContentType.BlocksTexture:
				return true;
			case ExternalContentType.CharacterSkin:
				return true;
			case ExternalContentType.FurniturePack:
				return true;
			default:
				return false;
			}
		}

		// Token: 0x060018AB RID: 6315 RVA: 0x000E5B04 File Offset: 0x000E3D04
		public static bool DoesEntryTypeRequireName(ExternalContentType type)
		{
			switch (type)
			{
			case ExternalContentType.BlocksTexture:
				return true;
			case ExternalContentType.CharacterSkin:
				return true;
			case ExternalContentType.FurniturePack:
				return true;
			default:
				return false;
			}
		}

		// Token: 0x060018AC RID: 6316 RVA: 0x000E5B24 File Offset: 0x000E3D24
		public static Exception VerifyExternalContentName(string name)
		{
			if (string.IsNullOrEmpty(name))
			{
				return new InvalidOperationException(LanguageControl.Get(ExternalContentManager.fName, 1));
			}
			if (name.Length > 50)
			{
				return new InvalidOperationException(LanguageControl.Get(ExternalContentManager.fName, 2));
			}
			if (name[0] == ' ' || name[name.Length - 1] == ' ')
			{
				return new InvalidOperationException(LanguageControl.Get(ExternalContentManager.fName, 3));
			}
			return null;
		}

		// Token: 0x060018AD RID: 6317 RVA: 0x000E5B94 File Offset: 0x000E3D94
		public static void DeleteExternalContent(ExternalContentType type, string name)
		{
			switch (type)
			{
			case ExternalContentType.World:
				WorldsManager.DeleteWorld(name);
				return;
			case ExternalContentType.BlocksTexture:
				BlocksTexturesManager.DeleteBlocksTexture(name);
				return;
			case ExternalContentType.CharacterSkin:
				CharacterSkinsManager.DeleteCharacterSkin(name);
				return;
			case ExternalContentType.FurniturePack:
				FurniturePacksManager.DeleteFurniturePack(name);
				return;
			default:
				throw new InvalidOperationException(LanguageControl.Get(ExternalContentManager.fName, 4));
			}
		}

		// Token: 0x060018AE RID: 6318 RVA: 0x000E5BE8 File Offset: 0x000E3DE8
		public static void ImportExternalContent(Stream stream, ExternalContentType type, string name, Action<string> success, Action<Exception> failure)
		{
			Task.Run(delegate()
			{
				try
				{
					success(ExternalContentManager.ImportExternalContentSync(stream, type, name));
				}
				catch (Exception obj)
				{
					failure(obj);
				}
			});
		}

		// Token: 0x060018AF RID: 6319 RVA: 0x000E5C34 File Offset: 0x000E3E34
		public static string ImportExternalContentSync(Stream stream, ExternalContentType type, string name)
		{
			switch (type)
			{
			case ExternalContentType.World:
				return WorldsManager.ImportWorld(stream);
			case ExternalContentType.BlocksTexture:
				return BlocksTexturesManager.ImportBlocksTexture(name, stream);
			case ExternalContentType.CharacterSkin:
				return CharacterSkinsManager.ImportCharacterSkin(name, stream);
			case ExternalContentType.FurniturePack:
				return FurniturePacksManager.ImportFurniturePack(name, stream);
			default:
				throw new InvalidOperationException(LanguageControl.Get(ExternalContentManager.fName, 4));
			}
		}

		// Token: 0x060018B0 RID: 6320 RVA: 0x000E5C8C File Offset: 0x000E3E8C
		public static void ShowLoginUiIfNeeded(IExternalContentProvider provider, bool showWarningDialog, Action handler)
		{
			if (provider.RequiresLogin && !provider.IsLoggedIn)
			{
				Action loginAction = delegate()
				{
					CancellableBusyDialog busyDialog = new CancellableBusyDialog(LanguageControl.Get(ExternalContentManager.fName, 5), true, false);
					DialogsManager.ShowDialog(null, busyDialog);
					provider.Login(busyDialog.Progress, delegate
					{
						DialogsManager.HideDialog(busyDialog);
						Action handler3 = handler;
						if (handler3 == null)
						{
							return;
						}
						handler3();
					}, delegate(Exception error)
					{
						DialogsManager.HideDialog(busyDialog);
						if (error != null)
						{
							DialogsManager.ShowDialog(null, new MessageDialog(LanguageControl.Get(new string[]
							{
								"Usual",
								"error"
							}), error.Message, LanguageControl.Get(new string[]
							{
								"Usual",
								"ok"
							}), null, null));
						}
					});
				};
				if (showWarningDialog)
				{
					DialogsManager.ShowDialog(null, new MessageDialog(LanguageControl.Get(ExternalContentManager.fName, 6), string.Format(LanguageControl.Get(ExternalContentManager.fName, 7), provider.DisplayName), LanguageControl.Get(ExternalContentManager.fName, 8), LanguageControl.Get(new string[]
					{
						"Usual",
						"cancel"
					}), delegate(MessageDialogButton b)
					{
						if (b == MessageDialogButton.Button1)
						{
							loginAction();
						}
					}));
					return;
				}
				loginAction();
				return;
			}
			else
			{
				Action handler2 = handler;
				if (handler2 == null)
				{
					return;
				}
				handler2();
				return;
			}
		}

		// Token: 0x060018B1 RID: 6321 RVA: 0x000E5D7C File Offset: 0x000E3F7C
		public static void ShowUploadUi(ExternalContentType type, string name)
		{
			DialogsManager.ShowDialog(null, new SelectExternalContentProviderDialog(LanguageControl.Get(ExternalContentManager.fName, 9), false, delegate(IExternalContentProvider provider)
			{
				try
				{
					if (provider != null)
					{
						ExternalContentManager.ShowLoginUiIfNeeded(provider, true, delegate
						{
							CancellableBusyDialog busyDialog = new CancellableBusyDialog(LanguageControl.Get(ExternalContentManager.fName, 10), false, false);
							DialogsManager.ShowDialog(null, busyDialog);
							Task.Run(delegate()
							{
								bool needsDelete = false;
								string sourcePath = null;
								Stream stream = null;
								Action cleanup = delegate()
								{
									Utilities.Dispose<Stream>(ref stream);
									if (needsDelete && sourcePath != null)
									{
										try
										{
											Storage.DeleteFile(sourcePath);
										}
										catch
										{
										}
									}
								};
								try
								{
									string path;
									if (type == ExternalContentType.BlocksTexture)
									{
										sourcePath = BlocksTexturesManager.GetFileName(name);
										if (sourcePath == null)
										{
											throw new InvalidOperationException(LanguageControl.Get(ExternalContentManager.fName, 11));
										}
										path = Storage.GetFileName(sourcePath);
									}
									else if (type == ExternalContentType.CharacterSkin)
									{
										if (CharacterSkinsManager.GetFileName(name, out sourcePath))
										{
											throw new InvalidOperationException(LanguageControl.Get(ExternalContentManager.fName, 11));
										}
										path = Storage.GetFileName(sourcePath);
									}
									else if (type == ExternalContentType.FurniturePack)
									{
										sourcePath = FurniturePacksManager.GetFileName(name);
										if (sourcePath == null)
										{
											throw new InvalidOperationException(LanguageControl.Get(ExternalContentManager.fName, 11));
										}
										path = Storage.GetFileName(sourcePath);
									}
									else
									{
										if (type != ExternalContentType.World)
										{
											throw new InvalidOperationException(LanguageControl.Get(ExternalContentManager.fName, 12));
										}
										busyDialog.LargeMessage = LanguageControl.Get(ExternalContentManager.fName, 13);
										if (!Storage.DirectoryExists("app:/files"))
										{
											Storage.CreateDirectory("app:/files");
										}
										sourcePath = "app:/files/WorldUpload.tmp";
										needsDelete = true;
										string name2 = WorldsManager.GetWorldInfo(name).WorldSettings.Name;
										path = name2 + ".scworld";
										using (Stream targetStream = Storage.OpenFile(sourcePath, OpenFileMode.Create))
										{
											WorldsManager.ExportWorld(name, targetStream);
										}
									}
									busyDialog.LargeMessage = LanguageControl.Get(ExternalContentManager.fName, 14);
									stream = Storage.OpenFile(sourcePath, OpenFileMode.Read);
									provider.Upload(path, stream, busyDialog.Progress, delegate(string link)
									{
										long length = stream.Length;
										cleanup();
										DialogsManager.HideDialog(busyDialog);
										if (string.IsNullOrEmpty(link))
										{
											DialogsManager.ShowDialog(null, new MessageDialog(LanguageControl.Get(new string[]
											{
												"Usual",
												"success"
											}), string.Format(LanguageControl.Get(ExternalContentManager.fName, 15), DataSizeFormatter.Format(length)), LanguageControl.Get(new string[]
											{
												"Usual",
												"ok"
											}), null, null));
											return;
										}
										DialogsManager.ShowDialog(null, new ExternalContentLinkDialog(link));
									}, delegate(Exception error)
									{
										cleanup();
										DialogsManager.HideDialog(busyDialog);
										DialogsManager.ShowDialog(null, new MessageDialog(LanguageControl.Get(new string[]
										{
											"Usual",
											"error"
										}), error.Message, LanguageControl.Get(new string[]
										{
											"Usual",
											"ok"
										}), null, null));
									});
								}
								catch (Exception ex2)
								{
									cleanup();
									DialogsManager.HideDialog(busyDialog);
									DialogsManager.ShowDialog(null, new MessageDialog(LanguageControl.Get(new string[]
									{
										"Usual",
										"error"
									}), ex2.Message, LanguageControl.Get(new string[]
									{
										"Usual",
										"ok"
									}), null, null));
								}
							});
						});
					}
				}
				catch (Exception ex)
				{
					DialogsManager.ShowDialog(null, new MessageDialog(LanguageControl.Get(new string[]
					{
						"Usual",
						"error"
					}), ex.Message, LanguageControl.Get(new string[]
					{
						"Usual",
						"ok"
					}), null, null));
				}
			}));
		}

		// Token: 0x040010AD RID: 4269
		public static List<IExternalContentProvider> m_providers;

		// Token: 0x040010AE RID: 4270
		public static string fName = "ExternalContentManager";
	}
}
