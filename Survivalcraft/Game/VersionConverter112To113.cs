using System;
using System.IO;
using System.Xml.Linq;
using Engine;
using XmlUtilities;

namespace Game
{
	// Token: 0x02000386 RID: 902
	public class VersionConverter112To113 : VersionConverter
	{
		// Token: 0x17000418 RID: 1048
		// (get) Token: 0x06001E1F RID: 7711 RVA: 0x001141C8 File Offset: 0x001123C8
		public override string SourceVersion
		{
			get
			{
				return "1.12";
			}
		}

		// Token: 0x17000419 RID: 1049
		// (get) Token: 0x06001E20 RID: 7712 RVA: 0x001141CF File Offset: 0x001123CF
		public override string TargetVersion
		{
			get
			{
				return "1.13";
			}
		}

		// Token: 0x06001E21 RID: 7713 RVA: 0x001141D6 File Offset: 0x001123D6
		public override void ConvertProjectXml(XElement projectNode)
		{
			XmlUtils.SetAttributeValue(projectNode, "Version", this.TargetVersion);
			this.ProcessNode(projectNode);
		}

		// Token: 0x06001E22 RID: 7714 RVA: 0x001141F0 File Offset: 0x001123F0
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

		// Token: 0x06001E23 RID: 7715 RVA: 0x00114274 File Offset: 0x00112474
		public void ProcessNode(XElement node)
		{
			foreach (XAttribute item in node.Attributes())
			{
				this.ProcessAttribute(item);
			}
			foreach (XElement item2 in node.Elements())
			{
				this.ProcessNode(item2);
			}
		}

		// Token: 0x06001E24 RID: 7716 RVA: 0x00114300 File Offset: 0x00112500
		public void ProcessAttribute(XAttribute attribute)
		{
			if (attribute.Name == "Value" && attribute.Value == "Dangerous")
			{
				attribute.Value = "Normal";
			}
		}
	}
}
