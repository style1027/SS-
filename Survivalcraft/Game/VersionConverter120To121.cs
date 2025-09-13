using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Xml.Linq;
using Engine;
using XmlUtilities;

namespace Game
{
	// Token: 0x0200038E RID: 910
	public class VersionConverter120To121 : VersionConverter
	{
		// Token: 0x17000428 RID: 1064
		// (get) Token: 0x06001E4B RID: 7755 RVA: 0x001148D4 File Offset: 0x00112AD4
		public override string SourceVersion
		{
			get
			{
				return "1.20";
			}
		}

		// Token: 0x17000429 RID: 1065
		// (get) Token: 0x06001E4C RID: 7756 RVA: 0x001148DB File Offset: 0x00112ADB
		public override string TargetVersion
		{
			get
			{
				return "1.21";
			}
		}

		// Token: 0x06001E4D RID: 7757 RVA: 0x001148E4 File Offset: 0x00112AE4
		public override void ConvertProjectXml(XElement projectNode)
		{
			XmlUtils.SetAttributeValue(projectNode, "Version", this.TargetVersion);
			foreach (XElement item in projectNode.Element("Entities").Elements())
			{
				foreach (XElement item2 in from e in item.Elements("Values")
				where XmlUtils.GetAttributeValue<string>(e, "Name", string.Empty) == "Body" || XmlUtils.GetAttributeValue<string>(e, "Name", string.Empty) == "Frame"
				select e)
				{
					using (IEnumerator<XElement> enumerator3 = item2.Elements("Value").Where((XElement e) => XmlUtils.GetAttributeValue<string>(e, "Name", string.Empty) == "LocalMatrix").GetEnumerator())
					{
						if (enumerator3.MoveNext())
						{
							XElement current2 = enumerator3.Current;
							Vector3 vector;
							Quaternion rotation;
							Vector3 translation;
							XmlUtils.GetAttributeValue<Matrix>(current2, "Value").Decompose(out vector, out rotation, out translation);
							XElement xElement = new XElement("Value");
							XElement xElement2 = new XElement("Value");
							XmlUtils.SetAttributeValue(xElement, "Name", "Position");
							XmlUtils.SetAttributeValue(xElement, "Type", "Microsoft.Xna.Framework.Vector3");
							XmlUtils.SetAttributeValue(xElement, "Value", translation);
							XmlUtils.SetAttributeValue(xElement2, "Name", "Rotation");
							XmlUtils.SetAttributeValue(xElement2, "Type", "Microsoft.Xna.Framework.Quaternion");
							XmlUtils.SetAttributeValue(xElement2, "Value", rotation);
							item2.Add(xElement);
							item2.Add(xElement2);
							current2.Remove();
						}
					}
				}
			}
		}

		// Token: 0x06001E4E RID: 7758 RVA: 0x00114B08 File Offset: 0x00112D08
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
