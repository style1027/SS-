using System;
using System.Collections.Generic;
using System.IO;
using Engine;
using Engine.Graphics;
using Engine.Media;
using TemplatesDatabase;

namespace Game
{
	// Token: 0x0200028E RID: 654
	public static class CharacterSkinsManager
	{
		// Token: 0x170002F2 RID: 754
		// (get) Token: 0x0600179D RID: 6045 RVA: 0x000DE037 File Offset: 0x000DC237
		public static ReadOnlyList<string> CharacterSkinsNames
		{
			get
			{
				return new ReadOnlyList<string>(CharacterSkinsManager.m_characterSkinNames);
			}
		}

		// Token: 0x14000015 RID: 21
		// (add) Token: 0x0600179E RID: 6046 RVA: 0x000DE044 File Offset: 0x000DC244
		// (remove) Token: 0x0600179F RID: 6047 RVA: 0x000DE078 File Offset: 0x000DC278
		public static event Action<string> CharacterSkinDeleted;

		// Token: 0x060017A0 RID: 6048 RVA: 0x000DE0AB File Offset: 0x000DC2AB
		public static void Initialize()
		{
			Storage.CreateDirectory("app:/CharacterSkins");
		}

		// Token: 0x060017A1 RID: 6049 RVA: 0x000DE0B7 File Offset: 0x000DC2B7
		public static bool IsBuiltIn(string name)
		{
			return name.StartsWith("$");
		}

		// Token: 0x060017A2 RID: 6050 RVA: 0x000DE0C4 File Offset: 0x000DC2C4
		public static bool HasSkinRes(string name)
		{
			string filename;
			return CharacterSkinsManager.IsBuiltIn(name) || CharacterSkinsManager.GetFileName(name, out filename);
		}

		// Token: 0x060017A3 RID: 6051 RVA: 0x000DE0E8 File Offset: 0x000DC2E8
		public static void SaveSkinToFile(string name, byte[] skinData)
		{
			string path = Path.Combine("app:/CharacterSkins", name);
			using (Stream s = Storage.OpenFile(path, OpenFileMode.CreateOrOpen))
			{
				s.Write(skinData, 0, skinData.Length);
			}
		}

		// Token: 0x060017A4 RID: 6052 RVA: 0x000DE130 File Offset: 0x000DC330
		public static PlayerClass? GetPlayerClass(string name)
		{
			name = name.ToLower();
			if (name.Contains("female") || name.Contains("girl") || name.Contains("woman"))
			{
				return new PlayerClass?(PlayerClass.Female);
			}
			if (name.Contains("male") || name.Contains("boy") || name.Contains("man"))
			{
				return new PlayerClass?(PlayerClass.Male);
			}
			return null;
		}

		// Token: 0x060017A5 RID: 6053 RVA: 0x000DE1AA File Offset: 0x000DC3AA
		public static bool GetFileName(string name, out string filename)
		{
			filename = null;
			if (CharacterSkinsManager.IsBuiltIn(name))
			{
				return false;
			}
			if (string.IsNullOrEmpty(name))
			{
				return false;
			}
			filename = Storage.CombinePaths(new string[]
			{
				"app:/CharacterSkins",
				name
			});
			return Storage.FileExists(filename);
		}

		// Token: 0x060017A6 RID: 6054 RVA: 0x000DE1E8 File Offset: 0x000DC3E8
		public static string GetDisplayName(string name)
		{
			if (!CharacterSkinsManager.IsBuiltIn(name))
			{
				return Storage.GetFileNameWithoutExtension(name);
			}
			if (name.Contains("Female"))
			{
				if (name.Contains("1"))
				{
					return "Doris";
				}
				if (name.Contains("2"))
				{
					return "Mabel";
				}
				if (name.Contains("3"))
				{
					return "Ada";
				}
				return "Shirley";
			}
			else
			{
				if (name.Contains("1"))
				{
					return "Walter";
				}
				if (name.Contains("2"))
				{
					return "Basil";
				}
				if (name.Contains("3"))
				{
					return "Geoffrey";
				}
				return "Zachary";
			}
		}

		// Token: 0x060017A7 RID: 6055 RVA: 0x000DE294 File Offset: 0x000DC494
		public static DateTime GetCreationDate(string name)
		{
			try
			{
				string fileName;
				if (CharacterSkinsManager.GetFileName(name, out fileName))
				{
					return Storage.GetFileLastWriteTime(fileName);
				}
			}
			catch
			{
			}
			return new DateTime(2000, 1, 1);
		}

		// Token: 0x060017A8 RID: 6056 RVA: 0x000DE2D8 File Offset: 0x000DC4D8
		public static bool GetChatacterSkinImage(string name, out Texture2D image)
		{
			image = null;
			bool result;
			try
			{
				string fileName;
				if (CharacterSkinsManager.GetFileName(name, out fileName))
				{
					if (Storage.FileExists(fileName))
					{
						using (Stream stream = Storage.OpenFile(fileName, OpenFileMode.Read))
						{
							CharacterSkinsManager.ValidateCharacterSkin(stream);
							stream.Position = 0L;
							image = Texture2D.Load(stream, false, 1);
							goto IL_6D;
						}
					}
					return false;
				}
				image = ContentManager.Get<Texture2D>("Textures/Creatures/Human" + name.Substring(1).Replace(" ", ""), null);
				IL_6D:
				result = true;
			}
			catch (Exception ex)
			{
				result = false;
			}
			return result;
		}

		// Token: 0x060017A9 RID: 6057 RVA: 0x000DE378 File Offset: 0x000DC578
		public static Texture2D LoadTexture(string name)
		{
			Texture2D image;
			CharacterSkinsManager.GetChatacterSkinImage(name, out image);
			return image;
		}

		// Token: 0x060017AA RID: 6058 RVA: 0x000DE390 File Offset: 0x000DC590
		public static string ImportCharacterSkin(string name, Stream stream)
		{
			Exception ex = ExternalContentManager.VerifyExternalContentName(name);
			if (ex != null)
			{
				throw ex;
			}
			if (Storage.GetExtension(name) != ".scskin")
			{
				name += ".scskin";
			}
			CharacterSkinsManager.ValidateCharacterSkin(stream);
			stream.Position = 0L;
			string fileName;
			CharacterSkinsManager.GetFileName(name, out fileName);
			using (Stream destination = Storage.OpenFile(fileName, OpenFileMode.Create))
			{
				stream.CopyTo(destination);
			}
			return name;
		}

		// Token: 0x060017AB RID: 6059 RVA: 0x000DE40C File Offset: 0x000DC60C
		public static void DeleteCharacterSkin(string name)
		{
			try
			{
				string fileName;
				if (CharacterSkinsManager.GetFileName(name, out fileName))
				{
					Storage.DeleteFile(fileName);
					Action<string> characterSkinDeleted = CharacterSkinsManager.CharacterSkinDeleted;
					if (characterSkinDeleted != null)
					{
						characterSkinDeleted(name);
					}
				}
			}
			catch (Exception e)
			{
				ExceptionManager.ReportExceptionToUser("Unable to delete character skin \"" + name + "\"", e);
			}
		}

		// Token: 0x060017AC RID: 6060 RVA: 0x000DE468 File Offset: 0x000DC668
		public static void UpdateCharacterSkinsList()
		{
			CharacterSkinsManager.m_characterSkinNames.Clear();
			CharacterSkinsManager.m_characterSkinNames.Add("$Male1");
			CharacterSkinsManager.m_characterSkinNames.Add("$Male2");
			CharacterSkinsManager.m_characterSkinNames.Add("$Male3");
			CharacterSkinsManager.m_characterSkinNames.Add("$Male4");
			CharacterSkinsManager.m_characterSkinNames.Add("$Female1");
			CharacterSkinsManager.m_characterSkinNames.Add("$Female2");
			CharacterSkinsManager.m_characterSkinNames.Add("$Female3");
			CharacterSkinsManager.m_characterSkinNames.Add("$Female4");
			foreach (string item in Storage.ListFileNames("app:/CharacterSkins"))
			{
				if (Storage.GetExtension(item).ToLower() == ".scskin")
				{
					CharacterSkinsManager.m_characterSkinNames.Add(item);
				}
			}
		}

		// Token: 0x060017AD RID: 6061 RVA: 0x000DE558 File Offset: 0x000DC758
		public static Model GetPlayerModel(PlayerClass playerClass)
		{
			Model value;
			if (!CharacterSkinsManager.m_playerModels.TryGetValue(playerClass, out value))
			{
				ValuesDictionary valuesDictionary;
				if (playerClass != PlayerClass.Male)
				{
					if (playerClass != PlayerClass.Female)
					{
						throw new InvalidOperationException("Unknown player class.");
					}
					valuesDictionary = DatabaseManager.FindEntityValuesDictionary("FemalePlayer", true);
				}
				else
				{
					valuesDictionary = DatabaseManager.FindEntityValuesDictionary("MalePlayer", true);
				}
				value = ContentManager.Get<Model>(valuesDictionary.GetValue<ValuesDictionary>("HumanModel").GetValue<string>("ModelName"), null);
				CharacterSkinsManager.m_playerModels.Add(playerClass, value);
			}
			return value;
		}

		// Token: 0x060017AE RID: 6062 RVA: 0x000DE5D0 File Offset: 0x000DC7D0
		public static Model GetOuterClothingModel(PlayerClass playerClass)
		{
			Model value;
			if (!CharacterSkinsManager.m_outerClothingModels.TryGetValue(playerClass, out value))
			{
				ValuesDictionary valuesDictionary;
				if (playerClass != PlayerClass.Male)
				{
					if (playerClass != PlayerClass.Female)
					{
						throw new InvalidOperationException("Unknown player class.");
					}
					valuesDictionary = DatabaseManager.FindEntityValuesDictionary("FemalePlayer", true);
				}
				else
				{
					valuesDictionary = DatabaseManager.FindEntityValuesDictionary("MalePlayer", true);
				}
				value = ContentManager.Get<Model>(valuesDictionary.GetValue<ValuesDictionary>("OuterClothingModel").GetValue<string>("ModelName"), null);
				CharacterSkinsManager.m_outerClothingModels.Add(playerClass, value);
			}
			return value;
		}

		// Token: 0x060017AF RID: 6063 RVA: 0x000DE648 File Offset: 0x000DC848
		public static void ValidateCharacterSkin(Stream stream)
		{
			Image image = Image.Load(stream);
			if (image.Width > 1024 || image.Height > 1024)
			{
				throw new InvalidOperationException(string.Format("Character skin is larger than 1024x1024 pixels (size={0}x{1})", image.Width, image.Height));
			}
			if (!MathUtils.IsPowerOf2((long)image.Width) || !MathUtils.IsPowerOf2((long)image.Height))
			{
				throw new InvalidOperationException(string.Format("Character skin does not have power-of-two size (size={0}x{1})", image.Width, image.Height));
			}
		}

		// Token: 0x04000FA0 RID: 4000
		public static List<string> m_characterSkinNames = new List<string>();

		// Token: 0x04000FA1 RID: 4001
		public static Dictionary<PlayerClass, Model> m_playerModels = new Dictionary<PlayerClass, Model>();

		// Token: 0x04000FA2 RID: 4002
		public static Dictionary<PlayerClass, Model> m_outerClothingModels = new Dictionary<PlayerClass, Model>();

		// Token: 0x04000FA4 RID: 4004
		public static List<string> waitReplyList = new List<string>();

		// Token: 0x0200064D RID: 1613
		public class NetCharacterSkin
		{
			// Token: 0x04002133 RID: 8499
			public Dictionary<string, Image> Cache = new Dictionary<string, Image>();
		}
	}
}
