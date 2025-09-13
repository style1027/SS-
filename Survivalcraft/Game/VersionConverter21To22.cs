using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Xml.Linq;
using Engine;
using Engine.Serialization;
using XmlUtilities;

namespace Game
{
	// Token: 0x020003A0 RID: 928
	public class VersionConverter21To22 : VersionConverter
	{
		// Token: 0x1700044C RID: 1100
		// (get) Token: 0x06001EAD RID: 7853 RVA: 0x00117098 File Offset: 0x00115298
		public override string SourceVersion
		{
			get
			{
				return "2.1";
			}
		}

		// Token: 0x1700044D RID: 1101
		// (get) Token: 0x06001EAE RID: 7854 RVA: 0x0011709F File Offset: 0x0011529F
		public override string TargetVersion
		{
			get
			{
				return "2.2";
			}
		}

		// Token: 0x06001EAF RID: 7855 RVA: 0x001170A8 File Offset: 0x001152A8
		public override void ConvertProjectXml(XElement projectNode)
		{
			XmlUtils.SetAttributeValue(projectNode, "Version", this.TargetVersion);
			string empty = string.Empty;
			foreach (XElement item in from e in projectNode.Element("Subsystems").Elements()
			where XmlUtils.GetAttributeValue<string>(e, "Name", string.Empty) == "GameInfo"
			select e)
			{
				foreach (XElement item2 in item.Elements("Value").Where((XElement e) => XmlUtils.GetAttributeValue<string>(e, "Name", string.Empty) == "TerrainGenerationMode"))
				{
					if (XmlUtils.GetAttributeValue<string>(item2, "Value", "") == "Flat")
					{
						XmlUtils.SetAttributeValue(item2, "Value", "FlatContinent");
					}
				}
			}
			foreach (XElement item3 in from e in projectNode.Element("Subsystems").Elements()
			where XmlUtils.GetAttributeValue<string>(e, "Name", string.Empty) == "Pickables"
			select e)
			{
				foreach (XElement item4 in item3.Elements("Values").Where((XElement e) => XmlUtils.GetAttributeValue<string>(e, "Name", string.Empty) == "Pickables"))
				{
					foreach (XElement item5 in item4.Elements("Values"))
					{
						foreach (XElement item6 in item5.Elements("Value").Where((XElement e) => XmlUtils.GetAttributeValue<string>(e, "Name", string.Empty) == "Value"))
						{
							int num = VersionConverter21To22.ConvertValue(XmlUtils.GetAttributeValue<int>(item6, "Value"));
							XmlUtils.SetAttributeValue(item6, "Value", num);
						}
					}
				}
			}
			foreach (XElement item7 in from e in projectNode.Element("Subsystems").Elements()
			where XmlUtils.GetAttributeValue<string>(e, "Name", string.Empty) == "Projectiles"
			select e)
			{
				foreach (XElement item8 in item7.Elements("Values").Where((XElement e) => XmlUtils.GetAttributeValue<string>(e, "Name", string.Empty) == "Projectiles"))
				{
					foreach (XElement item9 in item8.Elements("Values"))
					{
						foreach (XElement item10 in item9.Elements("Value").Where((XElement e) => XmlUtils.GetAttributeValue<string>(e, "Name", string.Empty) == "Value"))
						{
							int num2 = VersionConverter21To22.ConvertValue(XmlUtils.GetAttributeValue<int>(item10, "Value"));
							XmlUtils.SetAttributeValue(item10, "Value", num2);
						}
					}
				}
			}
			foreach (XElement item11 in from e in projectNode.Element("Subsystems").Elements()
			where XmlUtils.GetAttributeValue<string>(e, "Name", string.Empty) == "CollapsingBlockBehavior"
			select e)
			{
				foreach (XElement item12 in item11.Elements("Values").Where((XElement e) => XmlUtils.GetAttributeValue<string>(e, "Name", string.Empty) == "CollapsingBlocks"))
				{
					foreach (XElement item13 in item12.Elements("Values"))
					{
						foreach (XElement item14 in item13.Elements("Value").Where((XElement e) => XmlUtils.GetAttributeValue<string>(e, "Name", string.Empty) == "Value"))
						{
							int num3 = VersionConverter21To22.ConvertValue(XmlUtils.GetAttributeValue<int>(item14, "Value"));
							XmlUtils.SetAttributeValue(item14, "Value", num3);
						}
					}
				}
			}
			foreach (XElement item15 in projectNode.Element("Entities").Elements())
			{
				foreach (XElement item16 in from e in item15.Elements("Values")
				where XmlUtils.GetAttributeValue<string>(e, "Name", string.Empty) == "Clothing"
				select e)
				{
					foreach (XElement item17 in item16.Elements("Values").Where((XElement e) => XmlUtils.GetAttributeValue<string>(e, "Name", string.Empty) == "Clothes"))
					{
						foreach (XElement item18 in item17.Elements())
						{
							string attributeValue = XmlUtils.GetAttributeValue<string>(item18, "Value");
							int[] array = HumanReadableConverter.ValuesListFromString<int>(';', attributeValue);
							for (int i = 0; i < array.Length; i++)
							{
								array[i] = VersionConverter21To22.ConvertValue(array[i]);
							}
							string value = HumanReadableConverter.ValuesListToString<int>(';', array);
							XmlUtils.SetAttributeValue(item18, "Value", value);
						}
					}
				}
			}
			string[] inventoryNames = new string[]
			{
				"Inventory",
				"CreativeInventory",
				"CraftingTable",
				"Chest",
				"Furnace",
				"Dispenser"
			};
			Func<XElement, bool> <>9__13;
			foreach (XElement item19 in projectNode.Element("Entities").Elements())
			{
				IEnumerable<XElement> source = item19.Elements("Values");
				Func<XElement, bool> predicate;
				if ((predicate = <>9__13) == null)
				{
					predicate = (<>9__13 = ((XElement e) => inventoryNames.Contains(XmlUtils.GetAttributeValue<string>(e, "Name", string.Empty))));
				}
				foreach (XElement item20 in source.Where(predicate))
				{
					foreach (XElement item21 in from e in item20.Elements("Values")
					where XmlUtils.GetAttributeValue<string>(e, "Name", string.Empty) == "Slots"
					select e)
					{
						foreach (XElement item22 in item21.Elements())
						{
							foreach (XElement item23 in item22.Elements("Value").Where((XElement e) => XmlUtils.GetAttributeValue<string>(e, "Name", string.Empty) == "Contents"))
							{
								int num4 = VersionConverter21To22.ConvertValue(XmlUtils.GetAttributeValue<int>(item23, "Value"));
								XmlUtils.SetAttributeValue(item23, "Value", num4);
							}
						}
					}
				}
			}
		}

		// Token: 0x06001EB0 RID: 7856 RVA: 0x00117C2C File Offset: 0x00115E2C
		public override void ConvertWorld(string directoryName)
		{
			try
			{
				this.ConvertChunks(directoryName);
				this.ConvertProject(directoryName);
				foreach (string item in from f in Storage.ListFileNames(directoryName)
				where Storage.GetExtension(f) == ".new"
				select f)
				{
					string sourcePath = Storage.CombinePaths(new string[]
					{
						directoryName,
						item
					});
					string destinationPath = Storage.CombinePaths(new string[]
					{
						directoryName,
						Storage.GetFileNameWithoutExtension(item)
					});
					Storage.MoveFile(sourcePath, destinationPath);
				}
				foreach (string item2 in from f in Storage.ListFileNames(directoryName)
				where Storage.GetExtension(f) == ".old"
				select f)
				{
					Storage.DeleteFile(Storage.CombinePaths(new string[]
					{
						directoryName,
						item2
					}));
				}
			}
			catch (Exception ex)
			{
				foreach (string item3 in from f in Storage.ListFileNames(directoryName)
				where Storage.GetExtension(f) == ".old"
				select f)
				{
					string sourcePath2 = Storage.CombinePaths(new string[]
					{
						directoryName,
						item3
					});
					string destinationPath2 = Storage.CombinePaths(new string[]
					{
						directoryName,
						Storage.GetFileNameWithoutExtension(item3)
					});
					Storage.MoveFile(sourcePath2, destinationPath2);
				}
				foreach (string item4 in from f in Storage.ListFileNames(directoryName)
				where Storage.GetExtension(f) == ".new"
				select f)
				{
					Storage.DeleteFile(Storage.CombinePaths(new string[]
					{
						directoryName,
						item4
					}));
				}
				throw ex;
			}
		}

		// Token: 0x06001EB1 RID: 7857 RVA: 0x00117EB4 File Offset: 0x001160B4
		public void ConvertProject(string directoryName)
		{
			string path = Storage.CombinePaths(new string[]
			{
				directoryName,
				"Project.xml"
			});
			string path2 = Storage.CombinePaths(new string[]
			{
				directoryName,
				"Project.xml.new"
			});
			XElement xElement;
			using (Stream stream = Storage.OpenFile(path, OpenFileMode.Read))
			{
				xElement = XmlUtils.LoadXmlFromStream(stream, null, true);
			}
			this.ConvertProjectXml(xElement);
			using (Stream stream2 = Storage.OpenFile(path2, OpenFileMode.Create))
			{
				XmlUtils.SaveXmlToStream(xElement, stream2, null, true);
			}
		}

		// Token: 0x06001EB2 RID: 7858 RVA: 0x00117F54 File Offset: 0x00116154
		public void ConvertChunks(string directoryName)
		{
			string path = Storage.CombinePaths(new string[]
			{
				directoryName,
				"Chunks32.dat"
			});
			string path2 = Storage.CombinePaths(new string[]
			{
				directoryName,
				"Chunks32h.dat.new"
			});
			long num = 2L * Storage.GetFileSize(path) + 52428800L;
			if (Storage.FreeSpace < num)
			{
				throw new InvalidOperationException(string.Format("Not enough free space to convert world. {0}MB required.", num / 1024L / 1024L));
			}
			using (Stream stream2 = Storage.OpenFile(path, OpenFileMode.Read))
			{
				using (Stream stream3 = Storage.OpenFile(path2, OpenFileMode.Create))
				{
					byte[] array = new byte[131072];
					byte[] array2 = new byte[262144];
					for (int i = 0; i < 65537; i++)
					{
						TerrainSerializer22.WriteTOCEntry(stream3, 0, 0, -1);
					}
					int num2 = 0;
					for (;;)
					{
						stream2.Position = (long)(12 * num2);
						int cx;
						int cz;
						int index;
						TerrainSerializer129.ReadTOCEntry(stream2, out cx, out cz, out index);
						if (index < 0)
						{
							break;
						}
						stream3.Position = (long)(12 * num2);
						TerrainSerializer22.WriteTOCEntry(stream3, cx, cz, num2);
						stream2.Position = 786444L + 132112L * (long)index;
						stream3.Position = stream3.Length;
						TerrainSerializer129.ReadChunkHeader(stream2);
						TerrainSerializer22.WriteChunkHeader(stream3, cx, cz);
						stream2.Read(array, 0, 131072);
						int num3 = 0;
						int num4 = 0;
						for (int j = 0; j < 16; j++)
						{
							for (int k = 0; k < 16; k++)
							{
								for (int l = 0; l < 256; l++)
								{
									int num5;
									if (l <= 127)
									{
										num5 = VersionConverter21To22.ConvertValue((int)array[4 * num3] | (int)array[4 * num3 + 1] << 8 | (int)array[4 * num3 + 2] << 16 | (int)array[4 * num3 + 3] << 24);
										num3++;
									}
									else
									{
										num5 = 0;
									}
									array2[4 * num4] = (byte)num5;
									array2[4 * num4 + 1] = (byte)(num5 >> 8);
									array2[4 * num4 + 2] = (byte)(num5 >> 16);
									array2[4 * num4 + 3] = (byte)(num5 >> 24);
									num4++;
								}
							}
						}
						stream3.Write(array2, 0, 262144);
						stream2.Read(array, 0, 1024);
						stream3.Write(array, 0, 1024);
						num2++;
					}
				}
			}
			Storage.MoveFile(Storage.CombinePaths(new string[]
			{
				directoryName,
				"Chunks32.dat"
			}), Storage.CombinePaths(new string[]
			{
				directoryName,
				"Chunks32.dat.old"
			}));
		}

		// Token: 0x06001EB3 RID: 7859 RVA: 0x00118220 File Offset: 0x00116420
		public static int ConvertValue(int value)
		{
			int contents = value & 1023;
			int light = value >> 10 & 15;
			int data = value >> 14;
			VersionConverter21To22.ConvertContentsLightData(ref contents, ref light, ref data);
			return contents | light << 10 | data << 14;
		}

		// Token: 0x06001EB4 RID: 7860 RVA: 0x00118258 File Offset: 0x00116458
		public static void ConvertContentsLightData(ref int contents, ref int light, ref int data)
		{
			if (contents == 30)
			{
				contents = 29;
			}
			if (contents == 34)
			{
				contents = 29;
			}
			if (contents == 32)
			{
				contents = 29;
			}
			if (contents == 35)
			{
				contents = 29;
			}
			if (contents == 33)
			{
				contents = 29;
			}
			if (contents == 170)
			{
				contents = 169;
			}
			if (contents == 122)
			{
				contents = 122;
			}
			if (contents == 123)
			{
				contents = 123;
			}
		}
	}
}
