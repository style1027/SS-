using System;
using System.IO;
using System.Xml.Linq;
using Engine;
using XmlUtilities;

namespace Game
{
	// Token: 0x0200038D RID: 909
	public class VersionConverter119To120 : VersionConverter
	{
		// Token: 0x17000426 RID: 1062
		// (get) Token: 0x06001E46 RID: 7750 RVA: 0x00114824 File Offset: 0x00112A24
		public override string SourceVersion
		{
			get
			{
				return "1.19";
			}
		}

		// Token: 0x17000427 RID: 1063
		// (get) Token: 0x06001E47 RID: 7751 RVA: 0x0011482B File Offset: 0x00112A2B
		public override string TargetVersion
		{
			get
			{
				return "1.20";
			}
		}

		// Token: 0x06001E48 RID: 7752 RVA: 0x00114832 File Offset: 0x00112A32
		public override void ConvertProjectXml(XElement projectNode)
		{
			XmlUtils.SetAttributeValue(projectNode, "Version", this.TargetVersion);
		}

		// Token: 0x06001E49 RID: 7753 RVA: 0x00114848 File Offset: 0x00112A48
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
