using System;
using System.IO;
using System.Xml.Linq;
using Engine;
using XmlUtilities;

namespace Game
{
	// Token: 0x02000385 RID: 901
	public class VersionConverter111To112 : VersionConverter
	{
		// Token: 0x17000416 RID: 1046
		// (get) Token: 0x06001E1A RID: 7706 RVA: 0x00114118 File Offset: 0x00112318
		public override string SourceVersion
		{
			get
			{
				return "1.11";
			}
		}

		// Token: 0x17000417 RID: 1047
		// (get) Token: 0x06001E1B RID: 7707 RVA: 0x0011411F File Offset: 0x0011231F
		public override string TargetVersion
		{
			get
			{
				return "1.12";
			}
		}

		// Token: 0x06001E1C RID: 7708 RVA: 0x00114126 File Offset: 0x00112326
		public override void ConvertProjectXml(XElement projectNode)
		{
			XmlUtils.SetAttributeValue(projectNode, "Version", this.TargetVersion);
		}

		// Token: 0x06001E1D RID: 7709 RVA: 0x0011413C File Offset: 0x0011233C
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
