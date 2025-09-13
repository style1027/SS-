using System;
using System.IO;
using System.Xml.Linq;
using Engine;
using XmlUtilities;

namespace Game
{
	// Token: 0x0200038A RID: 906
	public class VersionConverter116To117 : VersionConverter
	{
		// Token: 0x17000420 RID: 1056
		// (get) Token: 0x06001E37 RID: 7735 RVA: 0x00114614 File Offset: 0x00112814
		public override string SourceVersion
		{
			get
			{
				return "1.16";
			}
		}

		// Token: 0x17000421 RID: 1057
		// (get) Token: 0x06001E38 RID: 7736 RVA: 0x0011461B File Offset: 0x0011281B
		public override string TargetVersion
		{
			get
			{
				return "1.17";
			}
		}

		// Token: 0x06001E39 RID: 7737 RVA: 0x00114622 File Offset: 0x00112822
		public override void ConvertProjectXml(XElement projectNode)
		{
			XmlUtils.SetAttributeValue(projectNode, "Version", this.TargetVersion);
		}

		// Token: 0x06001E3A RID: 7738 RVA: 0x00114638 File Offset: 0x00112838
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
