using System;
using System.IO;
using System.Xml.Linq;
using Engine;
using XmlUtilities;

namespace Game
{
	// Token: 0x02000391 RID: 913
	public class VersionConverter123To124 : VersionConverter
	{
		// Token: 0x1700042E RID: 1070
		// (get) Token: 0x06001E5A RID: 7770 RVA: 0x00114EEC File Offset: 0x001130EC
		public override string SourceVersion
		{
			get
			{
				return "1.23";
			}
		}

		// Token: 0x1700042F RID: 1071
		// (get) Token: 0x06001E5B RID: 7771 RVA: 0x00114EF3 File Offset: 0x001130F3
		public override string TargetVersion
		{
			get
			{
				return "1.24";
			}
		}

		// Token: 0x06001E5C RID: 7772 RVA: 0x00114EFA File Offset: 0x001130FA
		public override void ConvertProjectXml(XElement projectNode)
		{
			XmlUtils.SetAttributeValue(projectNode, "Version", this.TargetVersion);
		}

		// Token: 0x06001E5D RID: 7773 RVA: 0x00114F10 File Offset: 0x00113110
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
