using System;
using System.IO;
using System.Xml.Linq;
using Engine;
using XmlUtilities;

namespace Game
{
	// Token: 0x02000387 RID: 903
	public class VersionConverter113To114 : VersionConverter
	{
		// Token: 0x1700041A RID: 1050
		// (get) Token: 0x06001E26 RID: 7718 RVA: 0x0011433E File Offset: 0x0011253E
		public override string SourceVersion
		{
			get
			{
				return "1.13";
			}
		}

		// Token: 0x1700041B RID: 1051
		// (get) Token: 0x06001E27 RID: 7719 RVA: 0x00114345 File Offset: 0x00112545
		public override string TargetVersion
		{
			get
			{
				return "1.14";
			}
		}

		// Token: 0x06001E28 RID: 7720 RVA: 0x0011434C File Offset: 0x0011254C
		public override void ConvertProjectXml(XElement projectNode)
		{
			XmlUtils.SetAttributeValue(projectNode, "Version", this.TargetVersion);
			this.ProcessNode(projectNode);
		}

		// Token: 0x06001E29 RID: 7721 RVA: 0x00114368 File Offset: 0x00112568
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

		// Token: 0x06001E2A RID: 7722 RVA: 0x001143EC File Offset: 0x001125EC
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

		// Token: 0x06001E2B RID: 7723 RVA: 0x00114478 File Offset: 0x00112678
		public void ProcessAttribute(XAttribute attribute)
		{
			if (attribute.Name == "Value" && attribute.Value == "Dangerous")
			{
				attribute.Value = "Normal";
			}
		}
	}
}
