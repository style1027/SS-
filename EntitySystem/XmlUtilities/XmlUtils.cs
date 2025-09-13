using System;
using System.IO;
using System.Linq;
using System.Text;
using System.Xml;
using System.Xml.Linq;
using Engine.Serialization;

namespace XmlUtilities
{
	// Token: 0x02000002 RID: 2
	public static class XmlUtils
	{
		// Token: 0x06000001 RID: 1 RVA: 0x00002050 File Offset: 0x00000250
		public static object GetAttributeValue(XElement node, string attributeName, Type type)
		{
			object attributeValue = XmlUtils.GetAttributeValue(node, attributeName, type, null);
			if (attributeValue != null)
			{
				return attributeValue;
			}
			throw new Exception(string.Format("Required XML attribute \"{0}\" not found in node \"{1}\".", attributeName, node.Name));
		}

		// Token: 0x06000002 RID: 2 RVA: 0x00002084 File Offset: 0x00000284
		public static object GetAttributeValue(XElement node, string attributeName, Type type, object defaultValue)
		{
			XAttribute xAttribute = node.Attribute(attributeName);
			if (xAttribute != null)
			{
				try
				{
					return HumanReadableConverter.ConvertFromString(type, xAttribute.Value);
				}
				catch (Exception)
				{
					return defaultValue;
				}
				return defaultValue;
			}
			return defaultValue;
		}

		// Token: 0x06000003 RID: 3 RVA: 0x000020C8 File Offset: 0x000002C8
		public static T GetAttributeValue<T>(XElement node, string attributeName)
		{
			return (T)((object)XmlUtils.GetAttributeValue(node, attributeName, typeof(T)));
		}

		// Token: 0x06000004 RID: 4 RVA: 0x000020E0 File Offset: 0x000002E0
		public static T GetAttributeValue<T>(XElement node, string attributeName, T defaultValue)
		{
			return (T)((object)XmlUtils.GetAttributeValue(node, attributeName, typeof(T), defaultValue));
		}

		// Token: 0x06000005 RID: 5 RVA: 0x00002100 File Offset: 0x00000300
		public static void SetAttributeValue(XElement node, string attributeName, object value)
		{
			string value2 = HumanReadableConverter.ConvertToString(value);
			XAttribute xAttribute = node.Attribute(attributeName);
			if (xAttribute != null)
			{
				xAttribute.Value = value2;
				return;
			}
			node.Add(new XAttribute(attributeName, value2));
		}

		// Token: 0x06000006 RID: 6 RVA: 0x00002140 File Offset: 0x00000340
		public static XElement FindChildElement(XElement node, string elementName, bool throwIfNotFound)
		{
			XElement xElement = node.Elements(elementName).FirstOrDefault<XElement>();
			if (xElement != null)
			{
				return xElement;
			}
			if (throwIfNotFound)
			{
				throw new Exception(string.Format("Required XML element \"{0}\" not found in node \"{1}\".", elementName, node.Name));
			}
			return null;
		}

		// Token: 0x06000007 RID: 7 RVA: 0x00002180 File Offset: 0x00000380
		public static XElement AddElement(XElement parentNode, string name)
		{
			XElement xElement = new XElement(name);
			parentNode.Add(xElement);
			return xElement;
		}

		// Token: 0x06000008 RID: 8 RVA: 0x000021A4 File Offset: 0x000003A4
		public static XElement LoadXmlFromTextReader(TextReader textReader, bool throwOnError)
		{
			XElement result;
			using (XmlReader reader = XmlReader.Create(textReader, new XmlReaderSettings
			{
				CheckCharacters = false,
				IgnoreComments = true,
				IgnoreProcessingInstructions = true
			}))
			{
				result = XElement.Load(reader, LoadOptions.None);
			}
			return result;
		}

		// Token: 0x06000009 RID: 9 RVA: 0x000021FC File Offset: 0x000003FC
		public static XElement LoadXmlFromStream(Stream stream, Encoding encoding, bool throwOnError)
		{
			XElement result;
			using (StreamReader textReader = (encoding != null) ? new StreamReader(stream, encoding) : new StreamReader(stream, true))
			{
				result = XmlUtils.LoadXmlFromTextReader(textReader, throwOnError);
			}
			return result;
		}

		// Token: 0x0600000A RID: 10 RVA: 0x00002244 File Offset: 0x00000444
		public static XElement LoadXmlFromString(string data, bool throwOnError)
		{
			XElement result;
			using (StringReader textReader = new StringReader(data))
			{
				result = XmlUtils.LoadXmlFromTextReader(textReader, throwOnError);
			}
			return result;
		}

		// Token: 0x0600000B RID: 11 RVA: 0x00002280 File Offset: 0x00000480
		public static void SaveXmlToTextWriter(XElement node, TextWriter textWriter, bool throwOnError)
		{
			using (XmlWriter xmlWriter = XmlWriter.Create(textWriter, new XmlWriterSettings
			{
				OmitXmlDeclaration = true,
				Indent = true,
				Encoding = Encoding.UTF8,
				CloseOutput = true,
				CheckCharacters = true
			}))
			{
				node.Save(xmlWriter);
				xmlWriter.Flush();
			}
		}

		// Token: 0x0600000C RID: 12 RVA: 0x000022EC File Offset: 0x000004EC
		public static void SaveXmlToStream(XElement node, Stream stream, Encoding encoding, bool throwOnError)
		{
			using (TextWriter textWriter = (encoding != null) ? new StreamWriter(stream, encoding) : new StreamWriter(stream))
			{
				XmlUtils.SaveXmlToTextWriter(node, textWriter, throwOnError);
			}
		}

		// Token: 0x0600000D RID: 13 RVA: 0x00002330 File Offset: 0x00000530
		public static string SaveXmlToString(XElement node, bool throwOnError)
		{
			string result;
			using (StringWriter stringWriter = new StringWriter())
			{
				XmlUtils.SaveXmlToTextWriter(node, stringWriter, throwOnError);
				result = stringWriter.ToString();
			}
			return result;
		}
	}
}
