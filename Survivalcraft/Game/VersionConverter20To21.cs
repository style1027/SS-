using System;
using System.IO;
using System.Linq;
using System.Xml.Linq;
using Engine;
using XmlUtilities;

namespace Game
{
	// Token: 0x0200039F RID: 927
	public class VersionConverter20To21 : VersionConverter
	{
		// Token: 0x1700044A RID: 1098
		// (get) Token: 0x06001EA8 RID: 7848 RVA: 0x001169EC File Offset: 0x00114BEC
		public override string SourceVersion
		{
			get
			{
				return "2.0";
			}
		}

		// Token: 0x1700044B RID: 1099
		// (get) Token: 0x06001EA9 RID: 7849 RVA: 0x001169F3 File Offset: 0x00114BF3
		public override string TargetVersion
		{
			get
			{
				return "2.1";
			}
		}

		// Token: 0x06001EAA RID: 7850 RVA: 0x001169FC File Offset: 0x00114BFC
		public override void ConvertProjectXml(XElement projectNode)
		{
			XmlUtils.SetAttributeValue(projectNode, "Version", this.TargetVersion);
			string value = string.Empty;
			foreach (XElement item in from e in projectNode.Element("Subsystems").Elements()
			where XmlUtils.GetAttributeValue<string>(e, "Name", string.Empty) == "GameInfo"
			select e)
			{
				foreach (XElement item2 in item.Elements("Value").Where((XElement e) => XmlUtils.GetAttributeValue<string>(e, "Name", string.Empty) == "TerrainGenerationMode"))
				{
					if (XmlUtils.GetAttributeValue<string>(item2, "Value", "") == "Normal")
					{
						XmlUtils.SetAttributeValue(item2, "Value", "Continent");
					}
				}
				XElement xElement = item.Elements("Value").Where((XElement e) => XmlUtils.GetAttributeValue<string>(e, "Name", string.Empty) == "CharacterSkinName").FirstOrDefault<XElement>();
				if (xElement != null)
				{
					value = XmlUtils.GetAttributeValue<string>(xElement, "Value", string.Empty);
				}
			}
			if (string.IsNullOrEmpty(value))
			{
				value = "$Male1";
			}
			foreach (XElement item3 in from e in projectNode.Element("Subsystems").Elements()
			where XmlUtils.GetAttributeValue<string>(e, "Name", string.Empty) == "Player"
			select e)
			{
				XmlUtils.SetAttributeValue(item3, "Name", "Players");
				XElement xElement2 = new XElement("Values");
				xElement2.SetAttributeValue("Name", "Players");
				XElement xElement3 = new XElement("Values");
				xElement3.SetAttributeValue("Name", "1");
				xElement2.Add(xElement3);
				XElement[] array = item3.Elements().ToArray<XElement>();
				foreach (XElement xElement4 in array)
				{
					xElement4.Remove();
					xElement3.Add(xElement4);
				}
				xElement3.Add(new XElement("Value", new object[]
				{
					new XAttribute("Name", "CharacterSkinName"),
					new XAttribute("Type", "string"),
					new XAttribute("Value", value)
				}));
				item3.Add(xElement2);
				item3.Add(new XElement("Value", new object[]
				{
					new XAttribute("Name", "NextPlayerIndex"),
					new XAttribute("Type", "int"),
					new XAttribute("Value", "2")
				}));
			}
			foreach (XElement item4 in from e in projectNode.Element("Subsystems").Elements()
			where XmlUtils.GetAttributeValue<string>(e, "Name", string.Empty) == "PlayerStats"
			select e)
			{
				XElement xElement5 = item4.Elements("Values").Where((XElement e) => XmlUtils.GetAttributeValue<string>(e, "Name", string.Empty) == "PlayerStats").FirstOrDefault<XElement>();
				if (xElement5 != null)
				{
					XElement xElement6 = new XElement("Values");
					XmlUtils.SetAttributeValue(xElement6, "Name", "Stats");
					item4.Add(xElement6);
					XmlUtils.SetAttributeValue(xElement5, "Name", "1");
					xElement5.Remove();
					xElement6.Add(xElement5);
				}
			}
			foreach (XElement item5 in from e in projectNode.Element("Entities").Elements()
			where XmlUtils.GetAttributeValue<string>(e, "Name", string.Empty).StartsWith("Player")
			select e)
			{
				XmlUtils.SetAttributeValue(item5, "Guid", "bef1b918-6418-41c9-a598-95e8ffd39ab3");
				XmlUtils.SetAttributeValue(item5, "Name", "MalePlayer");
			}
			foreach (XElement item6 in projectNode.Element("Entities").Elements())
			{
				foreach (XElement item7 in (from e in item6.Descendants("Value")
				where XmlUtils.GetAttributeValue<string>(e, "Name", string.Empty) == "SpawnPool"
				select e).ToList<XElement>())
				{
					item7.Remove();
				}
			}
		}

		// Token: 0x06001EAB RID: 7851 RVA: 0x0011700C File Offset: 0x0011520C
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
	}
}
