using System;
using System.IO;
using System.Xml.Linq;
using Engine;
using XmlUtilities;

namespace Game
{
	// Token: 0x02000390 RID: 912
	public class VersionConverter122To123 : VersionConverter
	{
		// Token: 0x1700042C RID: 1068
		// (get) Token: 0x06001E55 RID: 7765 RVA: 0x00114E3C File Offset: 0x0011303C
		public override string SourceVersion
		{
			get
			{
				return "1.22";
			}
		}

		// Token: 0x1700042D RID: 1069
		// (get) Token: 0x06001E56 RID: 7766 RVA: 0x00114E43 File Offset: 0x00113043
		public override string TargetVersion
		{
			get
			{
				return "1.23";
			}
		}

		// Token: 0x06001E57 RID: 7767 RVA: 0x00114E4A File Offset: 0x0011304A
		public override void ConvertProjectXml(XElement projectNode)
		{
			XmlUtils.SetAttributeValue(projectNode, "Version", this.TargetVersion);
		}

		// Token: 0x06001E58 RID: 7768 RVA: 0x00114E60 File Offset: 0x00113060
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
