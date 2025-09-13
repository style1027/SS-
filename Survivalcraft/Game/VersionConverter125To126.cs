using System;
using System.IO;
using System.Xml.Linq;
using Engine;
using XmlUtilities;

namespace Game
{
	// Token: 0x02000393 RID: 915
	public class VersionConverter125To126 : VersionConverter
	{
		// Token: 0x17000432 RID: 1074
		// (get) Token: 0x06001E64 RID: 7780 RVA: 0x0011504C File Offset: 0x0011324C
		public override string SourceVersion
		{
			get
			{
				return "1.25";
			}
		}

		// Token: 0x17000433 RID: 1075
		// (get) Token: 0x06001E65 RID: 7781 RVA: 0x00115053 File Offset: 0x00113253
		public override string TargetVersion
		{
			get
			{
				return "1.26";
			}
		}

		// Token: 0x06001E66 RID: 7782 RVA: 0x0011505A File Offset: 0x0011325A
		public override void ConvertProjectXml(XElement projectNode)
		{
			XmlUtils.SetAttributeValue(projectNode, "Version", this.TargetVersion);
		}

		// Token: 0x06001E67 RID: 7783 RVA: 0x00115070 File Offset: 0x00113270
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
