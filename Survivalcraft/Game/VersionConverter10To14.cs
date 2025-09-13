using System;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Xml.Linq;
using Engine;
using XmlUtilities;

namespace Game
{
	// Token: 0x02000383 RID: 899
	public class VersionConverter10To14 : VersionConverter
	{
		// Token: 0x17000412 RID: 1042
		// (get) Token: 0x06001E10 RID: 7696 RVA: 0x00113D18 File Offset: 0x00111F18
		public override string SourceVersion
		{
			get
			{
				return "1.0";
			}
		}

		// Token: 0x17000413 RID: 1043
		// (get) Token: 0x06001E11 RID: 7697 RVA: 0x00113D1F File Offset: 0x00111F1F
		public override string TargetVersion
		{
			get
			{
				return "1.4";
			}
		}

		// Token: 0x06001E12 RID: 7698 RVA: 0x00113D26 File Offset: 0x00111F26
		public override void ConvertProjectXml(XElement projectNode)
		{
			XmlUtils.SetAttributeValue(projectNode, "Version", this.TargetVersion);
		}

		// Token: 0x06001E13 RID: 7699 RVA: 0x00113D3C File Offset: 0x00111F3C
		public override void ConvertWorld(string directoryName)
		{
			string[] array = Storage.ListFileNames(Storage.CombinePaths(new string[]
			{
				directoryName,
				"Chunks"
			})).ToArray<string>();
			string[] array2;
			using (Stream stream = Storage.OpenFile(Storage.CombinePaths(new string[]
			{
				directoryName,
				"Chunks.dat"
			}), OpenFileMode.Create))
			{
				for (int i = 0; i < 65537; i++)
				{
					TerrainSerializer14.WriteTOCEntry(stream, 0, 0, 0);
				}
				int num = 0;
				array2 = array;
				foreach (string text in array2)
				{
					try
					{
						if (num >= 65536)
						{
							throw new InvalidOperationException("Too many chunks.");
						}
						string[] array3 = Storage.GetFileNameWithoutExtension(text).Split(new char[]
						{
							'_'
						});
						int cx = int.Parse(array3[1], CultureInfo.InvariantCulture);
						int cz = int.Parse(array3[2], CultureInfo.InvariantCulture);
						using (Stream stream2 = Storage.OpenFile(Storage.CombinePaths(new string[]
						{
							directoryName,
							Storage.CombinePaths(new string[]
							{
								"Chunks",
								text
							})
						}), OpenFileMode.Read))
						{
							byte[] array4 = new byte[stream2.Length];
							stream2.Read(array4, 0, array4.Length);
							int num2 = (int)stream.Length;
							stream.Position = (long)num2;
							TerrainSerializer14.WriteChunkHeader(stream, cx, cz);
							stream.Write(array4, 0, array4.Length);
							stream.Position = (long)(num * 4 * 3);
							TerrainSerializer14.WriteTOCEntry(stream, cx, cz, num2);
							num++;
						}
					}
					catch (Exception ex)
					{
						Log.Error("Error converting chunk file \"" + text + "\". Skipping chunk. Reason: " + ex.Message);
					}
				}
				stream.Flush();
				Log.Information(string.Format("Converted {0} chunk(s).", num));
			}
			string path = Storage.CombinePaths(new string[]
			{
				directoryName,
				"Project.xml"
			});
			XElement xElement;
			using (Stream stream3 = Storage.OpenFile(path, OpenFileMode.Read))
			{
				xElement = XmlUtils.LoadXmlFromStream(stream3, null, true);
			}
			this.ConvertProjectXml(xElement);
			using (Stream stream4 = Storage.OpenFile(path, OpenFileMode.Create))
			{
				XmlUtils.SaveXmlToStream(xElement, stream4, null, true);
			}
			array2 = array;
			foreach (string text2 in array2)
			{
				Storage.DeleteFile(Storage.CombinePaths(new string[]
				{
					directoryName,
					Storage.CombinePaths(new string[]
					{
						"Chunks",
						text2
					})
				}));
			}
			Storage.DeleteDirectory(Storage.CombinePaths(new string[]
			{
				directoryName,
				"Chunks"
			}));
		}
	}
}
