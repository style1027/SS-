using System;
using System.IO;
using System.Xml.Linq;
using Engine;
using XmlUtilities;

namespace Game
{
	// Token: 0x02000389 RID: 905
	public class VersionConverter115To116 : VersionConverter
	{
		// Token: 0x1700041E RID: 1054
		// (get) Token: 0x06001E32 RID: 7730 RVA: 0x00114564 File Offset: 0x00112764
		public override string SourceVersion
		{
			get
			{
				return "1.15";
			}
		}

		// Token: 0x1700041F RID: 1055
		// (get) Token: 0x06001E33 RID: 7731 RVA: 0x0011456B File Offset: 0x0011276B
		public override string TargetVersion
		{
			get
			{
				return "1.16";
			}
		}

		// Token: 0x06001E34 RID: 7732 RVA: 0x00114572 File Offset: 0x00112772
		public override void ConvertProjectXml(XElement projectNode)
		{
			XmlUtils.SetAttributeValue(projectNode, "Version", this.TargetVersion);
		}

		// Token: 0x06001E35 RID: 7733 RVA: 0x00114588 File Offset: 0x00112788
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
