using System;
using System.Collections.Generic;
using System.IO;
using System.Xml.Linq;
using Engine;
using TemplatesDatabase;

namespace Game
{
	// Token: 0x020002D5 RID: 725
	public static class FurniturePacksManager
	{
		// Token: 0x17000329 RID: 809
		// (get) Token: 0x06001933 RID: 6451 RVA: 0x000EB7A8 File Offset: 0x000E99A8
		public static ReadOnlyList<string> FurniturePackNames
		{
			get
			{
				return new ReadOnlyList<string>(FurniturePacksManager.m_furniturePackNames);
			}
		}

		// Token: 0x14000016 RID: 22
		// (add) Token: 0x06001934 RID: 6452 RVA: 0x000EB7B4 File Offset: 0x000E99B4
		// (remove) Token: 0x06001935 RID: 6453 RVA: 0x000EB7E8 File Offset: 0x000E99E8
		public static event Action<string> FurniturePackDeleted;

		// Token: 0x06001937 RID: 6455 RVA: 0x000EB827 File Offset: 0x000E9A27
		public static void Initialize()
		{
			Storage.CreateDirectory("app:/FurniturePacks");
		}

		// Token: 0x06001938 RID: 6456 RVA: 0x000EB833 File Offset: 0x000E9A33
		public static string GetFileName(string name)
		{
			return Storage.CombinePaths(new string[]
			{
				"app:/FurniturePacks",
				name
			});
		}

		// Token: 0x06001939 RID: 6457 RVA: 0x000EB84C File Offset: 0x000E9A4C
		public static string GetDisplayName(string name)
		{
			return Storage.GetFileNameWithoutExtension(name);
		}

		// Token: 0x0600193A RID: 6458 RVA: 0x000EB854 File Offset: 0x000E9A54
		public static DateTime GetCreationDate(string name)
		{
			DateTime result;
			try
			{
				result = Storage.GetFileLastWriteTime(FurniturePacksManager.GetFileName(name));
			}
			catch
			{
				result = new DateTime(2000, 1, 1);
			}
			return result;
		}

		// Token: 0x0600193B RID: 6459 RVA: 0x000EB890 File Offset: 0x000E9A90
		public static string ImportFurniturePack(string name, Stream stream)
		{
			FurniturePacksManager.ValidateFurniturePack(stream);
			stream.Position = 0L;
			string fileNameWithoutExtension = Storage.GetFileNameWithoutExtension(name);
			name = fileNameWithoutExtension + ".scfpack";
			string fileName = FurniturePacksManager.GetFileName(name);
			int num = 0;
			while (Storage.FileExists(fileName))
			{
				num++;
				if (num > 9)
				{
					throw new InvalidOperationException("Duplicate name. Delete existing content with conflicting names.");
				}
				name = string.Format("{0} ({1}).scfpack", fileNameWithoutExtension, num);
				fileName = FurniturePacksManager.GetFileName(name);
			}
			string result;
			using (Stream destination = Storage.OpenFile(fileName, OpenFileMode.Create))
			{
				stream.CopyTo(destination);
				result = name;
			}
			return result;
		}

		// Token: 0x0600193C RID: 6460 RVA: 0x000EB930 File Offset: 0x000E9B30
		public static void ExportFurniturePack(string name, Stream stream)
		{
			using (Stream stream2 = Storage.OpenFile(FurniturePacksManager.GetFileName(name), OpenFileMode.Read))
			{
				stream2.CopyTo(stream);
			}
		}

		// Token: 0x0600193D RID: 6461 RVA: 0x000EB970 File Offset: 0x000E9B70
		public static string CreateFurniturePack(string name, ICollection<FurnitureDesign> designs)
		{
			MemoryStream memoryStream = new MemoryStream();
			using (ZipArchive zipArchive = ZipArchive.Create(memoryStream, true))
			{
				ValuesDictionary valuesDictionary = new ValuesDictionary();
				SubsystemFurnitureBlockBehavior.SaveFurnitureDesigns(valuesDictionary, designs);
				XElement xElement = new XElement("FurnitureDesigns");
				valuesDictionary.Save(xElement);
				MemoryStream memoryStream2 = new MemoryStream();
				xElement.Save(memoryStream2);
				memoryStream2.Position = 0L;
				zipArchive.AddStream("FurnitureDesigns.xml", memoryStream2);
			}
			memoryStream.Position = 0L;
			return FurniturePacksManager.ImportFurniturePack(name, memoryStream);
		}

		// Token: 0x0600193E RID: 6462 RVA: 0x000EBA00 File Offset: 0x000E9C00
		public static void DeleteFurniturePack(string name)
		{
			try
			{
				Storage.DeleteFile(FurniturePacksManager.GetFileName(name));
				Action<string> furniturePackDeleted = FurniturePacksManager.FurniturePackDeleted;
				if (furniturePackDeleted != null)
				{
					furniturePackDeleted(name);
				}
			}
			catch (Exception e)
			{
				ExceptionManager.ReportExceptionToUser("Unable to delete furniture pack \"" + name + "\"", e);
			}
		}

		// Token: 0x0600193F RID: 6463 RVA: 0x000EBA54 File Offset: 0x000E9C54
		public static void UpdateFurniturePacksList()
		{
			FurniturePacksManager.m_furniturePackNames.Clear();
			foreach (string item in Storage.ListFileNames("app:/FurniturePacks"))
			{
				if (Storage.GetExtension(item).ToLower() == ".scfpack")
				{
					FurniturePacksManager.m_furniturePackNames.Add(item);
				}
			}
		}

		// Token: 0x06001940 RID: 6464 RVA: 0x000EBACC File Offset: 0x000E9CCC
		public static List<FurnitureDesign> LoadFurniturePack(SubsystemTerrain subsystemTerrain, string name)
		{
			List<FurnitureDesign> result;
			using (Stream stream = Storage.OpenFile(FurniturePacksManager.GetFileName(name), OpenFileMode.Read))
			{
				result = FurniturePacksManager.LoadFurniturePack(subsystemTerrain, stream);
			}
			return result;
		}

		// Token: 0x06001941 RID: 6465 RVA: 0x000EBB0C File Offset: 0x000E9D0C
		public static void ValidateFurniturePack(Stream stream)
		{
			FurniturePacksManager.LoadFurniturePack(null, stream);
		}

		// Token: 0x06001942 RID: 6466 RVA: 0x000EBB18 File Offset: 0x000E9D18
		public static List<FurnitureDesign> LoadFurniturePack(SubsystemTerrain subsystemTerrain, Stream stream)
		{
			List<FurnitureDesign> result;
			using (ZipArchive zipArchive = ZipArchive.Open(stream, true))
			{
				List<ZipArchiveEntry> list = zipArchive.ReadCentralDir();
				if (list.Count != 1 || list[0].FilenameInZip != "FurnitureDesigns.xml")
				{
					throw new InvalidOperationException("Invalid furniture pack.");
				}
				MemoryStream memoryStream = new MemoryStream();
				zipArchive.ExtractFile(list[0], memoryStream);
				memoryStream.Position = 0L;
				XElement overridesNode = XElement.Load(memoryStream);
				ValuesDictionary valuesDictionary = new ValuesDictionary();
				valuesDictionary.ApplyOverrides(overridesNode);
				result = SubsystemFurnitureBlockBehavior.LoadFurnitureDesigns(subsystemTerrain, valuesDictionary);
			}
			return result;
		}

		// Token: 0x04001111 RID: 4369
		public static List<string> m_furniturePackNames = new List<string>();
	}
}
