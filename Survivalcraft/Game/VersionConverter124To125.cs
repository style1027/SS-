using System;
using System.IO;
using System.Xml.Linq;
using Engine;
using XmlUtilities;

namespace Game
{
	// Token: 0x02000392 RID: 914
	public class VersionConverter124To125 : VersionConverter
	{
		// Token: 0x17000430 RID: 1072
		// (get) Token: 0x06001E5F RID: 7775 RVA: 0x00114F9C File Offset: 0x0011319C
		public override string SourceVersion
		{
			get
			{
				return "1.24";
			}
		}

		// Token: 0x17000431 RID: 1073
		// (get) Token: 0x06001E60 RID: 7776 RVA: 0x00114FA3 File Offset: 0x001131A3
		public override string TargetVersion
		{
			get
			{
				return "1.25";
			}
		}

		// Token: 0x06001E61 RID: 7777 RVA: 0x00114FAA File Offset: 0x001131AA
		public override void ConvertProjectXml(XElement projectNode)
		{
			XmlUtils.SetAttributeValue(projectNode, "Version", this.TargetVersion);
		}

		// Token: 0x06001E62 RID: 7778 RVA: 0x00114FC0 File Offset: 0x001131C0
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
