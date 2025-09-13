using System;
using System.IO;
using System.Xml.Linq;
using Engine;
using XmlUtilities;

namespace Game
{
	// Token: 0x02000395 RID: 917
	public class VersionConverter127To128 : VersionConverter
	{
		// Token: 0x17000436 RID: 1078
		// (get) Token: 0x06001E72 RID: 7794 RVA: 0x001154E6 File Offset: 0x001136E6
		public override string SourceVersion
		{
			get
			{
				return "1.27";
			}
		}

		// Token: 0x17000437 RID: 1079
		// (get) Token: 0x06001E73 RID: 7795 RVA: 0x001154ED File Offset: 0x001136ED
		public override string TargetVersion
		{
			get
			{
				return "1.28";
			}
		}

		// Token: 0x06001E74 RID: 7796 RVA: 0x001154F4 File Offset: 0x001136F4
		public override void ConvertProjectXml(XElement projectNode)
		{
			XmlUtils.SetAttributeValue(projectNode, "Version", this.TargetVersion);
		}

		// Token: 0x06001E75 RID: 7797 RVA: 0x00115508 File Offset: 0x00113708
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
