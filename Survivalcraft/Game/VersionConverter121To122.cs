using System;
using System.IO;
using System.Linq;
using System.Xml.Linq;
using Engine;
using XmlUtilities;

namespace Game
{
	// Token: 0x0200038F RID: 911
	public class VersionConverter121To122 : VersionConverter
	{
		// Token: 0x1700042A RID: 1066
		// (get) Token: 0x06001E50 RID: 7760 RVA: 0x00114B94 File Offset: 0x00112D94
		public override string SourceVersion
		{
			get
			{
				return "1.21";
			}
		}

		// Token: 0x1700042B RID: 1067
		// (get) Token: 0x06001E51 RID: 7761 RVA: 0x00114B9B File Offset: 0x00112D9B
		public override string TargetVersion
		{
			get
			{
				return "1.22";
			}
		}

		// Token: 0x06001E52 RID: 7762 RVA: 0x00114BA4 File Offset: 0x00112DA4
		public override void ConvertProjectXml(XElement projectNode)
		{
			XmlUtils.SetAttributeValue(projectNode, "Version", this.TargetVersion);
			foreach (XElement item in projectNode.Element("Subsystems").Elements())
			{
				foreach (XElement item2 in from e in item.Elements("Values")
				where XmlUtils.GetAttributeValue<string>(e, "Name", string.Empty) == "CreatureSpawn"
				select e)
				{
					XmlUtils.SetAttributeValue(item2, "Name", "Spawn");
					foreach (XElement item3 in item2.Elements("Value").Where((XElement e) => XmlUtils.GetAttributeValue<string>(e, "Name", string.Empty) == "CreaturesData"))
					{
						XmlUtils.SetAttributeValue(item3, "Name", "SpawnsData");
					}
					foreach (XElement item4 in item2.Elements("Value").Where((XElement e) => XmlUtils.GetAttributeValue<string>(e, "Name", string.Empty) == "CreaturesGenerated"))
					{
						XmlUtils.SetAttributeValue(item4, "Name", "IsSpawned");
					}
				}
			}
		}

		// Token: 0x06001E53 RID: 7763 RVA: 0x00114DB0 File Offset: 0x00112FB0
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
