using System;
using System.IO;
using System.Xml.Linq;
using Engine;
using XmlUtilities;

namespace Game
{
	// Token: 0x0200039D RID: 925
	public class VersionConverter18To19 : VersionConverter
	{
		// Token: 0x17000446 RID: 1094
		// (get) Token: 0x06001E9E RID: 7838 RVA: 0x0011688C File Offset: 0x00114A8C
		public override string SourceVersion
		{
			get
			{
				return "1.8";
			}
		}

		// Token: 0x17000447 RID: 1095
		// (get) Token: 0x06001E9F RID: 7839 RVA: 0x00116893 File Offset: 0x00114A93
		public override string TargetVersion
		{
			get
			{
				return "1.9";
			}
		}

		// Token: 0x06001EA0 RID: 7840 RVA: 0x0011689A File Offset: 0x00114A9A
		public override void ConvertProjectXml(XElement projectNode)
		{
			XmlUtils.SetAttributeValue(projectNode, "Version", this.TargetVersion);
		}

		// Token: 0x06001EA1 RID: 7841 RVA: 0x001168B0 File Offset: 0x00114AB0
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
