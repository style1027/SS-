using System;
using System.IO;
using System.Xml.Linq;
using Engine;
using XmlUtilities;

namespace Game
{
	// Token: 0x02000398 RID: 920
	public class VersionConverter130To20 : VersionConverter
	{
		// Token: 0x1700043C RID: 1084
		// (get) Token: 0x06001E85 RID: 7813 RVA: 0x0011651C File Offset: 0x0011471C
		public override string SourceVersion
		{
			get
			{
				return "1.30";
			}
		}

		// Token: 0x1700043D RID: 1085
		// (get) Token: 0x06001E86 RID: 7814 RVA: 0x00116523 File Offset: 0x00114723
		public override string TargetVersion
		{
			get
			{
				return "2.0";
			}
		}

		// Token: 0x06001E87 RID: 7815 RVA: 0x0011652A File Offset: 0x0011472A
		public override void ConvertProjectXml(XElement projectNode)
		{
			XmlUtils.SetAttributeValue(projectNode, "Version", this.TargetVersion);
		}

		// Token: 0x06001E88 RID: 7816 RVA: 0x00116540 File Offset: 0x00114740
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
