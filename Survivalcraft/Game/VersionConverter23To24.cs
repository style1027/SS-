using System;
using System.IO;
using System.Linq;
using System.Xml.Linq;
using Engine;
using Newtonsoft.Json.Linq;
using XmlUtilities;

namespace Game
{
	// Token: 0x02000183 RID: 387
	public class VersionConverter23To24 : VersionConverter
	{
		// Token: 0x1700004F RID: 79
		// (get) Token: 0x060009A9 RID: 2473 RVA: 0x00062D1C File Offset: 0x00060F1C
		public override string SourceVersion
		{
			get
			{
				return "2.3";
			}
		}

		// Token: 0x17000050 RID: 80
		// (get) Token: 0x060009AA RID: 2474 RVA: 0x00062D23 File Offset: 0x00060F23
		public override string TargetVersion
		{
			get
			{
				return "2.4";
			}
		}

		// Token: 0x060009AB RID: 2475 RVA: 0x00062D2C File Offset: 0x00060F2C
		public override void ConvertProjectXml(XElement projectNode)
		{
			XmlUtils.SetAttributeValue(projectNode, "Version", this.TargetVersion);
			foreach (XElement item in from e in projectNode.Element("Subsystems").Elements()
			where XmlUtils.GetAttributeValue<string>(e, "Name", string.Empty) == "GameInfo"
			select e)
			{
				XElement xElement = XmlUtils.AddElement(item, "Value");
				xElement.SetAttributeValue("Name", "AreSeasonsChanging");
				xElement.SetAttributeValue("Type", "bool");
				xElement.SetAttributeValue("Value", "false");
				XElement xElement2 = XmlUtils.AddElement(item, "Value");
				xElement2.SetAttributeValue("Name", "TimeOfYear");
				xElement2.SetAttributeValue("Type", "float");
				xElement2.SetAttributeValue("Value", IntervalUtils.Midpoint(SubsystemSeasons.SummerStart, SubsystemSeasons.AutumnStart, 0.5f));
			}
		}

		// Token: 0x060009AC RID: 2476 RVA: 0x00062E68 File Offset: 0x00061068
		public static string ConvertProjectJson(string json)
		{
			JObject jsonObject = JObject.Parse(json);
			JArray versionArray = (JArray)jsonObject["Version"];
			versionArray[1] = "2.4";
			JObject gameInfo = (JObject)jsonObject["Subsystems"]["GameInfo"];
			gameInfo["TimeOfYear"] = new JArray
			{
				"float",
				IntervalUtils.Midpoint(SubsystemSeasons.SummerStart, SubsystemSeasons.AutumnStart, 0.5f)
			};
			gameInfo["AreSeasonsChanging"] = new JArray
			{
				"bool",
				true
			};
			return jsonObject.ToString();
		}

		// Token: 0x060009AD RID: 2477 RVA: 0x00062F2C File Offset: 0x0006112C
		public override void ConvertWorld(string directoryName)
		{
			string path = Storage.GetSystemPath(Storage.CombinePaths(new string[]
			{
				directoryName,
				"Project.json"
			}));
			string json = File.ReadAllText(path);
			string convertedJson = VersionConverter23To24.ConvertProjectJson(json);
			File.WriteAllText(path, convertedJson);
		}
	}
}
