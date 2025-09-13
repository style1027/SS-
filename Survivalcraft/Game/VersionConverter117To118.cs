using System;
using System.IO;
using System.Xml.Linq;
using Engine;
using XmlUtilities;

namespace Game
{
	// Token: 0x0200038B RID: 907
	public class VersionConverter117To118 : VersionConverter
	{
		// Token: 0x17000422 RID: 1058
		// (get) Token: 0x06001E3C RID: 7740 RVA: 0x001146C4 File Offset: 0x001128C4
		public override string SourceVersion
		{
			get
			{
				return "1.17";
			}
		}

		// Token: 0x17000423 RID: 1059
		// (get) Token: 0x06001E3D RID: 7741 RVA: 0x001146CB File Offset: 0x001128CB
		public override string TargetVersion
		{
			get
			{
				return "1.18";
			}
		}

		// Token: 0x06001E3E RID: 7742 RVA: 0x001146D2 File Offset: 0x001128D2
		public override void ConvertProjectXml(XElement projectNode)
		{
			XmlUtils.SetAttributeValue(projectNode, "Version", this.TargetVersion);
		}

		// Token: 0x06001E3F RID: 7743 RVA: 0x001146E8 File Offset: 0x001128E8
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
