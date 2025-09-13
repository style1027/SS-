using System;
using System.IO;
using System.Xml.Linq;
using Engine;
using XmlUtilities;

namespace Game
{
	// Token: 0x0200038C RID: 908
	public class VersionConverter118To119 : VersionConverter
	{
		// Token: 0x17000424 RID: 1060
		// (get) Token: 0x06001E41 RID: 7745 RVA: 0x00114774 File Offset: 0x00112974
		public override string SourceVersion
		{
			get
			{
				return "1.18";
			}
		}

		// Token: 0x17000425 RID: 1061
		// (get) Token: 0x06001E42 RID: 7746 RVA: 0x0011477B File Offset: 0x0011297B
		public override string TargetVersion
		{
			get
			{
				return "1.19";
			}
		}

		// Token: 0x06001E43 RID: 7747 RVA: 0x00114782 File Offset: 0x00112982
		public override void ConvertProjectXml(XElement projectNode)
		{
			XmlUtils.SetAttributeValue(projectNode, "Version", this.TargetVersion);
		}

		// Token: 0x06001E44 RID: 7748 RVA: 0x00114798 File Offset: 0x00112998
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
