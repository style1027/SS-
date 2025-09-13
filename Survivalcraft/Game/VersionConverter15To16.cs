using System;
using System.IO;
using System.Xml.Linq;
using Engine;
using XmlUtilities;

namespace Game
{
	// Token: 0x0200039A RID: 922
	public class VersionConverter15To16 : VersionConverter
	{
		// Token: 0x17000440 RID: 1088
		// (get) Token: 0x06001E8F RID: 7823 RVA: 0x0011667C File Offset: 0x0011487C
		public override string SourceVersion
		{
			get
			{
				return "1.5";
			}
		}

		// Token: 0x17000441 RID: 1089
		// (get) Token: 0x06001E90 RID: 7824 RVA: 0x00116683 File Offset: 0x00114883
		public override string TargetVersion
		{
			get
			{
				return "1.6";
			}
		}

		// Token: 0x06001E91 RID: 7825 RVA: 0x0011668A File Offset: 0x0011488A
		public override void ConvertProjectXml(XElement projectNode)
		{
			XmlUtils.SetAttributeValue(projectNode, "Version", this.TargetVersion);
		}

		// Token: 0x06001E92 RID: 7826 RVA: 0x001166A0 File Offset: 0x001148A0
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
