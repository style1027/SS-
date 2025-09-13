using System;
using System.IO;
using System.Xml.Linq;
using Engine;
using XmlUtilities;

namespace Game
{
	// Token: 0x02000384 RID: 900
	public class VersionConverter110To111 : VersionConverter
	{
		// Token: 0x17000414 RID: 1044
		// (get) Token: 0x06001E15 RID: 7701 RVA: 0x00114068 File Offset: 0x00112268
		public override string SourceVersion
		{
			get
			{
				return "1.10";
			}
		}

		// Token: 0x17000415 RID: 1045
		// (get) Token: 0x06001E16 RID: 7702 RVA: 0x0011406F File Offset: 0x0011226F
		public override string TargetVersion
		{
			get
			{
				return "1.11";
			}
		}

		// Token: 0x06001E17 RID: 7703 RVA: 0x00114076 File Offset: 0x00112276
		public override void ConvertProjectXml(XElement projectNode)
		{
			XmlUtils.SetAttributeValue(projectNode, "Version", this.TargetVersion);
		}

		// Token: 0x06001E18 RID: 7704 RVA: 0x0011408C File Offset: 0x0011228C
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
