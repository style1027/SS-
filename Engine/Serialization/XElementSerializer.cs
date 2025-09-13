using System;
using System.Linq;
using System.Xml.Linq;

namespace Engine.Serialization
{
	// Token: 0x020000F7 RID: 247
	internal class XElementSerializer : ISerializer<XElement>
	{
		// Token: 0x06000969 RID: 2409 RVA: 0x0002E920 File Offset: 0x0002CB20
		public void Serialize(InputArchive archive, ref XElement value)
		{
			XmlInputArchive xmlInputArchive = archive as XmlInputArchive;
			bool flag = xmlInputArchive != null;
			if (flag)
			{
				value = xmlInputArchive.Node.Elements().First<XElement>();
			}
			else
			{
				string value2 = null;
				archive.Serialize(null, ref value2);
				value = XElement.Parse(value2);
			}
		}

		// Token: 0x0600096A RID: 2410 RVA: 0x0002E968 File Offset: 0x0002CB68
		public void Serialize(OutputArchive archive, XElement value)
		{
			XmlOutputArchive xmlOutputArchive = archive as XmlOutputArchive;
			bool flag = xmlOutputArchive != null;
			if (flag)
			{
				xmlOutputArchive.Node.Add(value);
			}
			else
			{
				archive.Serialize(null, value.ToString());
			}
		}
	}
}
