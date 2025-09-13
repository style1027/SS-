using System;
using System.IO;
using System.Xml.Linq;
using Engine;
using XmlUtilities;

namespace Game
{
	// Token: 0x02000397 RID: 919
	public class VersionConverter129To130 : VersionConverter
	{
		// Token: 0x1700043A RID: 1082
		// (get) Token: 0x06001E80 RID: 7808 RVA: 0x0011646E File Offset: 0x0011466E
		public override string SourceVersion
		{
			get
			{
				return "1.29";
			}
		}

		// Token: 0x1700043B RID: 1083
		// (get) Token: 0x06001E81 RID: 7809 RVA: 0x00116475 File Offset: 0x00114675
		public override string TargetVersion
		{
			get
			{
				return "1.30";
			}
		}

		// Token: 0x06001E82 RID: 7810 RVA: 0x0011647C File Offset: 0x0011467C
		public override void ConvertProjectXml(XElement projectNode)
		{
			XmlUtils.SetAttributeValue(projectNode, "Version", this.TargetVersion);
		}

		// Token: 0x06001E83 RID: 7811 RVA: 0x00116490 File Offset: 0x00114690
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
