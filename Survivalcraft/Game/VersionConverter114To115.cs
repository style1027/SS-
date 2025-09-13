using System;
using System.IO;
using System.Xml.Linq;
using Engine;
using XmlUtilities;

namespace Game
{
	// Token: 0x02000388 RID: 904
	public class VersionConverter114To115 : VersionConverter
	{
		// Token: 0x1700041C RID: 1052
		// (get) Token: 0x06001E2D RID: 7725 RVA: 0x001144B6 File Offset: 0x001126B6
		public override string SourceVersion
		{
			get
			{
				return "1.14";
			}
		}

		// Token: 0x1700041D RID: 1053
		// (get) Token: 0x06001E2E RID: 7726 RVA: 0x001144BD File Offset: 0x001126BD
		public override string TargetVersion
		{
			get
			{
				return "1.15";
			}
		}

		// Token: 0x06001E2F RID: 7727 RVA: 0x001144C4 File Offset: 0x001126C4
		public override void ConvertProjectXml(XElement projectNode)
		{
			XmlUtils.SetAttributeValue(projectNode, "Version", this.TargetVersion);
		}

		// Token: 0x06001E30 RID: 7728 RVA: 0x001144D8 File Offset: 0x001126D8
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
