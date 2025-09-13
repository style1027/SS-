using System;
using System.IO;
using System.Xml.Linq;
using Engine;
using XmlUtilities;

namespace Game
{
	// Token: 0x02000399 RID: 921
	public class VersionConverter14To15 : VersionConverter
	{
		// Token: 0x1700043E RID: 1086
		// (get) Token: 0x06001E8A RID: 7818 RVA: 0x001165CC File Offset: 0x001147CC
		public override string SourceVersion
		{
			get
			{
				return "1.4";
			}
		}

		// Token: 0x1700043F RID: 1087
		// (get) Token: 0x06001E8B RID: 7819 RVA: 0x001165D3 File Offset: 0x001147D3
		public override string TargetVersion
		{
			get
			{
				return "1.5";
			}
		}

		// Token: 0x06001E8C RID: 7820 RVA: 0x001165DA File Offset: 0x001147DA
		public override void ConvertProjectXml(XElement projectNode)
		{
			XmlUtils.SetAttributeValue(projectNode, "Version", this.TargetVersion);
		}

		// Token: 0x06001E8D RID: 7821 RVA: 0x001165F0 File Offset: 0x001147F0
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
