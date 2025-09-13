using System;
using System.IO;
using System.Xml.Linq;
using Engine;
using XmlUtilities;

namespace Game
{
	// Token: 0x0200039C RID: 924
	public class VersionConverter17To18 : VersionConverter
	{
		// Token: 0x17000444 RID: 1092
		// (get) Token: 0x06001E99 RID: 7833 RVA: 0x001167DC File Offset: 0x001149DC
		public override string SourceVersion
		{
			get
			{
				return "1.7";
			}
		}

		// Token: 0x17000445 RID: 1093
		// (get) Token: 0x06001E9A RID: 7834 RVA: 0x001167E3 File Offset: 0x001149E3
		public override string TargetVersion
		{
			get
			{
				return "1.8";
			}
		}

		// Token: 0x06001E9B RID: 7835 RVA: 0x001167EA File Offset: 0x001149EA
		public override void ConvertProjectXml(XElement projectNode)
		{
			XmlUtils.SetAttributeValue(projectNode, "Version", this.TargetVersion);
		}

		// Token: 0x06001E9C RID: 7836 RVA: 0x00116800 File Offset: 0x00114A00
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
