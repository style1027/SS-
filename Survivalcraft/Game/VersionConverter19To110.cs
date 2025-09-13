using System;
using System.IO;
using System.Xml.Linq;
using Engine;
using XmlUtilities;

namespace Game
{
	// Token: 0x0200039E RID: 926
	public class VersionConverter19To110 : VersionConverter
	{
		// Token: 0x17000448 RID: 1096
		// (get) Token: 0x06001EA3 RID: 7843 RVA: 0x0011693C File Offset: 0x00114B3C
		public override string SourceVersion
		{
			get
			{
				return "1.9";
			}
		}

		// Token: 0x17000449 RID: 1097
		// (get) Token: 0x06001EA4 RID: 7844 RVA: 0x00116943 File Offset: 0x00114B43
		public override string TargetVersion
		{
			get
			{
				return "1.10";
			}
		}

		// Token: 0x06001EA5 RID: 7845 RVA: 0x0011694A File Offset: 0x00114B4A
		public override void ConvertProjectXml(XElement projectNode)
		{
			XmlUtils.SetAttributeValue(projectNode, "Version", this.TargetVersion);
		}

		// Token: 0x06001EA6 RID: 7846 RVA: 0x00116960 File Offset: 0x00114B60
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
