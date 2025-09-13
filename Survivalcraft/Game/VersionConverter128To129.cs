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
	// Token: 0x02000396 RID: 918
	public class VersionConverter128To129 : VersionConverter
	{
		// Token: 0x17000438 RID: 1080
		// (get) Token: 0x06001E77 RID: 7799 RVA: 0x00115594 File Offset: 0x00113794
		public override string SourceVersion
		{
			get
			{
				return "1.28";
			}
		}

		// Token: 0x17000439 RID: 1081
		// (get) Token: 0x06001E78 RID: 7800 RVA: 0x0011559B File Offset: 0x0011379B
		public override string TargetVersion
		{
			get
			{
				return "1.29";
			}
		}

		// Token: 0x06001E79 RID: 7801 RVA: 0x001155A4 File Offset: 0x001137A4
		public override void ConvertProjectXml(XElement projectNode)
		{
			XmlUtils.SetAttributeValue(projectNode, "Version", this.TargetVersion);
			foreach (XElement item in from e in projectNode.Element("Subsystems").Elements()
			where XmlUtils.GetAttributeValue<string>(e, "Name", string.Empty) == "Pickables"
			select e)
			{
				foreach (XElement item2 in item.Elements("Values").Where((XElement e) => XmlUtils.GetAttributeValue<string>(e, "Name", string.Empty) == "Pickables"))
				{
					foreach (XElement item3 in item2.Elements("Values"))
					{
						foreach (XElement item4 in item3.Elements("Value").Where((XElement e) => XmlUtils.GetAttributeValue<string>(e, "Name", string.Empty) == "Value"))
						{
							int num = VersionConverter128To129.ConvertValue(XmlUtils.GetAttributeValue<int>(item4, "Value"));
							XmlUtils.SetAttributeValue(item4, "Value", num);
						}
					}
				}
			}
			foreach (XElement item5 in from e in projectNode.Element("Subsystems").Elements()
			where XmlUtils.GetAttributeValue<string>(e, "Name", string.Empty) == "Projectiles"
			select e)
			{
				foreach (XElement item6 in item5.Elements("Values").Where((XElement e) => XmlUtils.GetAttributeValue<string>(e, "Name", string.Empty) == "Projectiles"))
				{
					foreach (XElement item7 in item6.Elements("Values"))
					{
						foreach (XElement item8 in item7.Elements("Value").Where((XElement e) => XmlUtils.GetAttributeValue<string>(e, "Name", string.Empty) == "Value"))
						{
							int num2 = VersionConverter128To129.ConvertValue(XmlUtils.GetAttributeValue<int>(item8, "Value"));
							XmlUtils.SetAttributeValue(item8, "Value", num2);
						}
					}
				}
			}
			foreach (XElement item9 in from e in projectNode.Element("Subsystems").Elements()
			where XmlUtils.GetAttributeValue<string>(e, "Name", string.Empty) == "CollapsingBlockBehavior"
			select e)
			{
				foreach (XElement item10 in item9.Elements("Values").Where((XElement e) => XmlUtils.GetAttributeValue<string>(e, "Name", string.Empty) == "CollapsingBlocks"))
				{
					foreach (XElement item11 in item10.Elements("Values"))
					{
						foreach (XElement item12 in item11.Elements("Value").Where((XElement e) => XmlUtils.GetAttributeValue<string>(e, "Name", string.Empty) == "Value"))
						{
							int num3 = VersionConverter128To129.ConvertValue(XmlUtils.GetAttributeValue<int>(item12, "Value"));
							XmlUtils.SetAttributeValue(item12, "Value", num3);
						}
					}
				}
			}
			foreach (XElement item13 in projectNode.Element("Entities").Elements())
			{
				foreach (XElement item14 in from e in item13.Elements("Values")
				where XmlUtils.GetAttributeValue<string>(e, "Name", string.Empty) == "Clothing"
				select e)
				{
					foreach (XElement item15 in item14.Elements("Values").Where((XElement e) => XmlUtils.GetAttributeValue<string>(e, "Name", string.Empty) == "Clothes"))
					{
						foreach (XElement item16 in item15.Elements())
						{
							string attributeValue = XmlUtils.GetAttributeValue<string>(item16, "Value");
							int[] array = HumanReadableConverter.ValuesListFromString<int>(';', attributeValue);
							for (int i = 0; i < array.Length; i++)
							{
								array[i] = VersionConverter128To129.ConvertValue(array[i]);
							}
							string value = HumanReadableConverter.ValuesListToString<int>(';', array);
							XmlUtils.SetAttributeValue(item16, "Value", value);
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
			Func<XElement, bool> <>9__11;
			foreach (XElement item17 in projectNode.Element("Entities").Elements())
			{
				IEnumerable<XElement> source = item17.Elements("Values");
				Func<XElement, bool> predicate;
				if ((predicate = <>9__11) == null)
				{
					predicate = (<>9__11 = ((XElement e) => inventoryNames.Contains(XmlUtils.GetAttributeValue<string>(e, "Name", string.Empty))));
				}
				foreach (XElement item18 in source.Where(predicate))
				{
					foreach (XElement item19 in from e in item18.Elements("Values")
					where XmlUtils.GetAttributeValue<string>(e, "Name", string.Empty) == "Slots"
					select e)
					{
						foreach (XElement item20 in item19.Elements())
						{
							foreach (XElement item21 in item20.Elements("Value").Where((XElement e) => XmlUtils.GetAttributeValue<string>(e, "Name", string.Empty) == "Contents"))
							{
								int num4 = VersionConverter128To129.ConvertValue(XmlUtils.GetAttributeValue<int>(item21, "Value"));
								XmlUtils.SetAttributeValue(item21, "Value", num4);
							}
						}
					}
				}
			}
		}

		// Token: 0x06001E7A RID: 7802 RVA: 0x00115FFC File Offset: 0x001141FC
		public override void ConvertWorld(string directoryName)
		{
			this.ConvertProject(directoryName);
			this.ConvertChunks(directoryName);
		}

		// Token: 0x06001E7B RID: 7803 RVA: 0x0011600C File Offset: 0x0011420C
		public void ConvertProject(string directoryName)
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

		// Token: 0x06001E7C RID: 7804 RVA: 0x00116090 File Offset: 0x00114290
		public void ConvertChunks(string directoryName)
		{
			string path = Storage.CombinePaths(new string[]
			{
				directoryName,
				"Chunks.dat"
			});
			string path2 = Storage.CombinePaths(new string[]
			{
				directoryName,
				"Chunks32.dat"
			});
			using (Stream stream2 = Storage.OpenFile(path, OpenFileMode.Read))
			{
				using (Stream stream3 = Storage.OpenFile(path2, OpenFileMode.Create))
				{
					byte[] array = new byte[65536];
					byte[] array2 = new byte[131072];
					for (int i = 0; i < 65537; i++)
					{
						TerrainSerializer129.WriteTOCEntry(stream3, 0, 0, -1);
					}
					int num = 0;
					for (;;)
					{
						stream2.Position = (long)(12 * num);
						int cx;
						int cz;
						int offset;
						TerrainSerializer14.ReadTOCEntry(stream2, out cx, out cz, out offset);
						if (offset == 0)
						{
							break;
						}
						stream3.Position = (long)(12 * num);
						TerrainSerializer129.WriteTOCEntry(stream3, cx, cz, num);
						stream2.Position = (long)offset;
						stream3.Position = stream3.Length;
						TerrainSerializer14.ReadChunkHeader(stream2);
						TerrainSerializer129.WriteChunkHeader(stream3, cx, cz);
						stream2.Read(array, 0, 65536);
						int num2 = 0;
						for (int j = 0; j < 16; j++)
						{
							for (int k = 0; k < 16; k++)
							{
								for (int l = 0; l < 128; l++)
								{
									int num3 = (int)array[2 * num2] | (int)array[2 * num2 + 1] << 8;
									int num4 = VersionConverter128To129.ConvertValue(num3);
									if (l < 127)
									{
										int num5 = num3 & 255;
										if (num5 == 18 || num5 == 92)
										{
											int num6 = ((int)array[2 * num2 + 2] | (int)array[2 * num2 + 3] << 8) & 255;
											if (num5 != num6)
											{
												num4 |= 262144;
											}
										}
									}
									array2[4 * num2] = (byte)num4;
									array2[4 * num2 + 1] = (byte)(num4 >> 8);
									array2[4 * num2 + 2] = (byte)(num4 >> 16);
									array2[4 * num2 + 3] = (byte)(num4 >> 24);
									num2++;
								}
							}
						}
						stream3.Write(array2, 0, 131072);
						stream2.Read(array, 0, 1024);
						stream3.Write(array, 0, 1024);
						num++;
					}
				}
			}
			Storage.DeleteFile(path);
		}

		// Token: 0x06001E7D RID: 7805 RVA: 0x001162F4 File Offset: 0x001144F4
		public static int ConvertValue(int value)
		{
			int contents = value & 255;
			int light = value >> 8 & 15;
			int data = value >> 12;
			VersionConverter128To129.ConvertContentsLightData(ref contents, ref light, ref data);
			return contents | light << 10 | data << 14;
		}

		// Token: 0x06001E7E RID: 7806 RVA: 0x0011632C File Offset: 0x0011452C
		public static void ConvertContentsLightData(ref int contents, ref int light, ref int data)
		{
			if (contents >= 133 && contents <= 136)
			{
				data |= contents - 133 << 4;
				contents = 133;
				return;
			}
			if (contents == 152)
			{
				int num = data & 1;
				int num2 = data >> 1 & 7;
				int num3 = (num == 0) ? 2 : 5;
				data = (num2 | num3 << 3);
				return;
			}
			if (contents == 182)
			{
				int num4 = data & 1;
				int num5 = data >> 1 & 7;
				int num6 = (num4 == 0) ? 3 : 0;
				data = (num5 | num6 << 3);
				return;
			}
			if (contents == 185)
			{
				int num7 = data & 3;
				int num8 = data >> 2 & 3;
				int num9 = 0;
				if (num7 == 0)
				{
					num9 = 2;
				}
				if (num7 == 1)
				{
					num9 = 5;
				}
				if (num7 == 2)
				{
					num9 = 3;
				}
				data = (num8 | num9 << 3);
				return;
			}
			if (contents == 139)
			{
				int num10 = data & 1;
				int num11 = data >> 1 & 7;
				int num12 = num10 * 15;
				data = (num11 | num12 << 3);
				return;
			}
			if (contents == 128)
			{
				contents = 21;
				data = (data << 1 | 1);
			}
			if (contents == 163)
			{
				contents = 3;
				data = (data << 1 | 1);
			}
			if (contents == 164)
			{
				contents = 73;
				data = (data << 1 | 1);
			}
			if (contents == 165)
			{
				contents = 67;
				data = (data << 1 | 1);
			}
		}
	}
}
