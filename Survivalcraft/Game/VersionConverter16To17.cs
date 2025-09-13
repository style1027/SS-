using System;
using System.IO;
using System.Xml.Linq;
using Engine;
using XmlUtilities;

namespace Game
{
	// Token: 0x0200039B RID: 923
	public class VersionConverter16To17 : VersionConverter
	{
		// Token: 0x17000442 RID: 1090
		// (get) Token: 0x06001E94 RID: 7828 RVA: 0x0011672C File Offset: 0x0011492C
		public override string SourceVersion
		{
			get
			{
				return "1.6";
			}
		}

		// Token: 0x17000443 RID: 1091
		// (get) Token: 0x06001E95 RID: 7829 RVA: 0x00116733 File Offset: 0x00114933
		public override string TargetVersion
		{
			get
			{
				return "1.7";
			}
		}

		// Token: 0x06001E96 RID: 7830 RVA: 0x0011673A File Offset: 0x0011493A
		public override void ConvertProjectXml(XElement projectNode)
		{
			XmlUtils.SetAttributeValue(projectNode, "Version", this.TargetVersion);
		}

		// Token: 0x06001E97 RID: 7831 RVA: 0x00116750 File Offset: 0x00114950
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
