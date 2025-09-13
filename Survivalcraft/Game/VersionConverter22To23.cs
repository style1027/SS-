using System;
using System.IO;
using System.Linq;
using System.Xml.Linq;
using Engine;
using XmlUtilities;

namespace Game
{
	// Token: 0x02000182 RID: 386
	public class VersionConverter22To23 : VersionConverter
	{
		// Token: 0x1700004D RID: 77
		// (get) Token: 0x060009A2 RID: 2466 RVA: 0x00062635 File Offset: 0x00060835
		public override string SourceVersion
		{
			get
			{
				return "2.2";
			}
		}

		// Token: 0x1700004E RID: 78
		// (get) Token: 0x060009A3 RID: 2467 RVA: 0x0006263C File Offset: 0x0006083C
		public override string TargetVersion
		{
			get
			{
				return "2.3";
			}
		}

		// Token: 0x060009A4 RID: 2468 RVA: 0x00062643 File Offset: 0x00060843
		public override void ConvertProjectXml(XElement projectNode)
		{
			XmlUtils.SetAttributeValue(projectNode, "Version", this.TargetVersion);
		}

		// Token: 0x060009A5 RID: 2469 RVA: 0x00062658 File Offset: 0x00060858
		public override void ConvertWorld(string directoryName)
		{
			try
			{
				this.ConvertChunks(directoryName);
				this.ConvertProject(directoryName);
				foreach (string item in from f in Storage.ListFileNames(directoryName)
				where Storage.GetExtension(f) == ".new"
				select f)
				{
					string sourcePath = Storage.CombinePaths(new string[]
					{
						directoryName,
						item
					});
					string destinationPath = Storage.CombinePaths(new string[]
					{
						directoryName,
						Storage.GetFileNameWithoutExtension(item)
					});
					Storage.MoveFile(sourcePath, destinationPath);
				}
				foreach (string item2 in from f in Storage.ListDirectoryNames(directoryName)
				where Storage.GetExtension(f) == ".new"
				select f)
				{
					string sourcePath2 = Storage.CombinePaths(new string[]
					{
						directoryName,
						item2
					});
					string destinationPath2 = Storage.CombinePaths(new string[]
					{
						directoryName,
						Storage.GetFileNameWithoutExtension(item2)
					});
					Storage.MoveDirectory(sourcePath2, destinationPath2);
				}
				foreach (string item3 in from f in Storage.ListFileNames(directoryName)
				where Storage.GetExtension(f) == ".old"
				select f)
				{
					Storage.DeleteFile(Storage.CombinePaths(new string[]
					{
						directoryName,
						item3
					}));
				}
				foreach (string item4 in from f in Storage.ListDirectoryNames(directoryName)
				where Storage.GetExtension(f) == ".old"
				select f)
				{
					Storage.DeleteDirectoryRecursive(Storage.CombinePaths(new string[]
					{
						directoryName,
						item4
					}));
				}
			}
			catch (Exception ex)
			{
				foreach (string item5 in from f in Storage.ListFileNames(directoryName)
				where Storage.GetExtension(f) == ".old"
				select f)
				{
					string sourcePath3 = Storage.CombinePaths(new string[]
					{
						directoryName,
						item5
					});
					string destinationPath3 = Storage.CombinePaths(new string[]
					{
						directoryName,
						Storage.GetFileNameWithoutExtension(item5)
					});
					Storage.MoveFile(sourcePath3, destinationPath3);
				}
				foreach (string item6 in from f in Storage.ListDirectoryNames(directoryName)
				where Storage.GetExtension(f) == ".old"
				select f)
				{
					string sourcePath4 = Storage.CombinePaths(new string[]
					{
						directoryName,
						item6
					});
					string destinationPath4 = Storage.CombinePaths(new string[]
					{
						directoryName,
						Storage.GetFileNameWithoutExtension(item6)
					});
					Storage.MoveDirectory(sourcePath4, destinationPath4);
				}
				foreach (string item7 in from f in Storage.ListFileNames(directoryName)
				where Storage.GetExtension(f) == ".new"
				select f)
				{
					Storage.DeleteFile(Storage.CombinePaths(new string[]
					{
						directoryName,
						item7
					}));
				}
				foreach (string item8 in from f in Storage.ListDirectoryNames(directoryName)
				where Storage.GetExtension(f) == ".new"
				select f)
				{
					Storage.DeleteDirectoryRecursive(Storage.CombinePaths(new string[]
					{
						directoryName,
						item8
					}));
				}
				throw ex;
			}
		}

		// Token: 0x060009A6 RID: 2470 RVA: 0x00062B34 File Offset: 0x00060D34
		private void ConvertProject(string directoryName)
		{
			string path = Storage.CombinePaths(new string[]
			{
				directoryName,
				"Project.xml"
			});
			string path2 = Storage.CombinePaths(new string[]
			{
				directoryName,
				"Project.xml.new"
			});
			XElement xElement;
			using (Stream stream = Storage.OpenFile(path, OpenFileMode.Read))
			{
				xElement = XmlUtils.LoadXmlFromStream(stream, null, true);
			}
			this.ConvertProjectXml(xElement);
			using (Stream stream2 = Storage.OpenFile(path2, OpenFileMode.Create))
			{
				XmlUtils.SaveXmlToStream(xElement, stream2, null, true);
			}
		}

		// Token: 0x060009A7 RID: 2471 RVA: 0x00062BD4 File Offset: 0x00060DD4
		private void ConvertChunks(string directoryName)
		{
			long num = Storage.GetFileSize(Storage.CombinePaths(new string[]
			{
				directoryName,
				"Chunks32h.dat"
			})) / 10L + 52428800L;
			if (Storage.FreeSpace < num)
			{
				throw new InvalidOperationException(string.Format("Not enough free space to convert world. {0}MB required.", num / 1024L / 1024L));
			}
			using (TerrainSerializer22 terrainSerializer = new TerrainSerializer22(null, directoryName))
			{
				using (TerrainSerializer23 terrainSerializer2 = new TerrainSerializer23(directoryName, ".new"))
				{
					foreach (Point2 chunk2 in terrainSerializer.m_chunkOffsets.Keys)
					{
						TerrainChunk chunk3 = new TerrainChunk(null, chunk2.X, chunk2.Y);
						terrainSerializer.LoadChunk(chunk3);
						terrainSerializer2.SaveChunkData(chunk3);
					}
				}
			}
			Storage.MoveFile(Storage.CombinePaths(new string[]
			{
				directoryName,
				"Chunks32h.dat"
			}), Storage.CombinePaths(new string[]
			{
				directoryName,
				"Chunks32h.dat.old"
			}));
		}
	}
}
