using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;

namespace Engine
{
	// Token: 0x0200009D RID: 157
	public static class Storage
	{
		// Token: 0x170000F0 RID: 240
		// (get) Token: 0x060006EB RID: 1771 RVA: 0x00026608 File Offset: 0x00024808
		public static long FreeSpace
		{
			get
			{
				string fullPath = Path.GetFullPath(Storage.ProcessPath("data:", false, false));
				bool flag = fullPath.Length > 0;
				if (flag)
				{
					try
					{
						return new DriveInfo(fullPath.Substring(0, 1)).AvailableFreeSpace;
					}
					catch
					{
					}
				}
				return long.MaxValue;
			}
		}

		// Token: 0x060006EC RID: 1772 RVA: 0x00026670 File Offset: 0x00024870
		public static bool FileExists(string path)
		{
			return File.Exists(Storage.ProcessPath(path, false, false));
		}

		// Token: 0x060006ED RID: 1773 RVA: 0x00026690 File Offset: 0x00024890
		public static bool DirectoryExists(string path)
		{
			return Directory.Exists(Storage.ProcessPath(path, false, false));
		}

		// Token: 0x060006EE RID: 1774 RVA: 0x000266B0 File Offset: 0x000248B0
		public static long GetFileSize(string path)
		{
			return new FileInfo(Storage.ProcessPath(path, false, false)).Length;
		}

		// Token: 0x060006EF RID: 1775 RVA: 0x000266D4 File Offset: 0x000248D4
		public static DateTime GetFileLastWriteTime(string path)
		{
			return File.GetLastWriteTimeUtc(Storage.ProcessPath(path, false, false));
		}

		// Token: 0x060006F0 RID: 1776 RVA: 0x000266F4 File Offset: 0x000248F4
		public static Stream OpenFile(string path, OpenFileMode openFileMode)
		{
			bool flag = openFileMode != OpenFileMode.Read && openFileMode != OpenFileMode.ReadWrite && openFileMode != OpenFileMode.Create && openFileMode != OpenFileMode.CreateOrOpen;
			if (flag)
			{
				throw new ArgumentException("openFileMode");
			}
			string path2 = Storage.ProcessPath(path, openFileMode > OpenFileMode.Read, false);
			FileMode mode;
			if (openFileMode != OpenFileMode.Create)
			{
				if (openFileMode != OpenFileMode.CreateOrOpen)
				{
					mode = FileMode.Open;
				}
				else
				{
					mode = FileMode.OpenOrCreate;
				}
			}
			else
			{
				mode = FileMode.Create;
			}
			FileAccess access = (openFileMode == OpenFileMode.Read) ? FileAccess.Read : FileAccess.ReadWrite;
			return File.Open(path2, mode, access, FileShare.ReadWrite);
		}

		// Token: 0x060006F1 RID: 1777 RVA: 0x0002676B File Offset: 0x0002496B
		public static void DeleteFile(string path)
		{
			File.Delete(Storage.ProcessPath(path, true, false));
		}

		// Token: 0x060006F2 RID: 1778 RVA: 0x0002677C File Offset: 0x0002497C
		public static void CopyFile(string sourcePath, string destinationPath)
		{
			using (Stream stream = Storage.OpenFile(sourcePath, OpenFileMode.Read))
			{
				using (Stream destination = Storage.OpenFile(destinationPath, OpenFileMode.Create))
				{
					stream.CopyTo(destination);
				}
			}
		}

		// Token: 0x060006F3 RID: 1779 RVA: 0x000267DC File Offset: 0x000249DC
		public static void MoveFile(string sourcePath, string destinationPath)
		{
			string sourceFileName = Storage.ProcessPath(sourcePath, true, false);
			string text = Storage.ProcessPath(destinationPath, true, false);
			File.Delete(text);
			File.Move(sourceFileName, text);
		}

		// Token: 0x060006F4 RID: 1780 RVA: 0x0002680B File Offset: 0x00024A0B
		public static void CreateDirectory(string path)
		{
			Directory.CreateDirectory(Storage.ProcessPath(path, true, false));
		}

		// Token: 0x060006F5 RID: 1781 RVA: 0x0002681C File Offset: 0x00024A1C
		public static void DeleteDirectory(string path)
		{
			Directory.Delete(Storage.ProcessPath(path, true, false));
		}

		// Token: 0x060006F6 RID: 1782 RVA: 0x00026830 File Offset: 0x00024A30
		public static IEnumerable<string> ListFileNames(string path)
		{
			return from s in Directory.EnumerateFiles(Storage.ProcessPath(path, false, false))
			select Path.GetFileName(s);
		}

		// Token: 0x060006F7 RID: 1783 RVA: 0x00026874 File Offset: 0x00024A74
		public static IEnumerable<string> ListDirectoryNames(string path)
		{
			return from s in Directory.EnumerateDirectories(Storage.ProcessPath(path, false, false))
			select Path.GetFileName(s);
		}

		// Token: 0x060006F8 RID: 1784 RVA: 0x000268B8 File Offset: 0x00024AB8
		public static string ReadAllText(string path)
		{
			return Storage.ReadAllText(path, Encoding.UTF8);
		}

		// Token: 0x060006F9 RID: 1785 RVA: 0x000268D8 File Offset: 0x00024AD8
		public static string ReadAllText(string path, Encoding encoding)
		{
			string result;
			using (StreamReader streamReader = new StreamReader(Storage.OpenFile(path, OpenFileMode.Read), encoding))
			{
				result = streamReader.ReadToEnd();
			}
			return result;
		}

		// Token: 0x060006FA RID: 1786 RVA: 0x0002691C File Offset: 0x00024B1C
		public static void WriteAllText(string path, string text)
		{
			Storage.WriteAllText(path, text, Encoding.UTF8);
		}

		// Token: 0x060006FB RID: 1787 RVA: 0x0002692C File Offset: 0x00024B2C
		public static void WriteAllText(string path, string text, Encoding encoding)
		{
			using (StreamWriter streamWriter = new StreamWriter(Storage.OpenFile(path, OpenFileMode.Create), encoding))
			{
				streamWriter.Write(text);
			}
		}

		// Token: 0x060006FC RID: 1788 RVA: 0x00026970 File Offset: 0x00024B70
		public static byte[] ReadAllBytes(string path)
		{
			byte[] result;
			using (BinaryReader binaryReader = new BinaryReader(Storage.OpenFile(path, OpenFileMode.Read)))
			{
				result = binaryReader.ReadBytes((int)binaryReader.BaseStream.Length);
			}
			return result;
		}

		// Token: 0x060006FD RID: 1789 RVA: 0x000269C0 File Offset: 0x00024BC0
		public static void WriteAllBytes(string path, byte[] bytes)
		{
			using (BinaryWriter binaryWriter = new BinaryWriter(Storage.OpenFile(path, OpenFileMode.Create)))
			{
				binaryWriter.Write(bytes);
			}
		}

		// Token: 0x060006FE RID: 1790 RVA: 0x00026A04 File Offset: 0x00024C04
		public static string GetSystemPath(string path)
		{
			return Storage.ProcessPath(path, false, false);
		}

		// Token: 0x060006FF RID: 1791 RVA: 0x00026A20 File Offset: 0x00024C20
		public static string GetExtension(string path)
		{
			int num = path.LastIndexOf('.');
			bool flag = num >= 0;
			string result;
			if (flag)
			{
				result = path.Substring(num);
			}
			else
			{
				result = string.Empty;
			}
			return result;
		}

		// Token: 0x06000700 RID: 1792 RVA: 0x00026A58 File Offset: 0x00024C58
		public static string GetFileName(string path)
		{
			int num = path.LastIndexOf('/');
			bool flag = num >= 0;
			string result;
			if (flag)
			{
				result = path.Substring(num + 1);
			}
			else
			{
				result = path;
			}
			return result;
		}

		// Token: 0x06000701 RID: 1793 RVA: 0x00026A8C File Offset: 0x00024C8C
		public static string GetFileNameWithoutExtension(string path)
		{
			string fileName = Storage.GetFileName(path);
			int num = fileName.LastIndexOf('.');
			bool flag = num >= 0;
			string result;
			if (flag)
			{
				result = fileName.Substring(0, num);
			}
			else
			{
				result = fileName;
			}
			return result;
		}

		// Token: 0x06000702 RID: 1794 RVA: 0x00026AC8 File Offset: 0x00024CC8
		public static string GetDirectoryName(string path)
		{
			int num = path.LastIndexOf('/');
			bool flag = num >= 0;
			string result;
			if (flag)
			{
				result = path.Substring(0, num).TrimEnd(new char[]
				{
					'/'
				});
			}
			else
			{
				result = string.Empty;
			}
			return result;
		}

		// Token: 0x06000703 RID: 1795 RVA: 0x00026B10 File Offset: 0x00024D10
		public static string CombinePaths(params string[] paths)
		{
			StringBuilder stringBuilder = new StringBuilder();
			for (int i = 0; i < paths.Length; i++)
			{
				bool flag = paths[i].Length > 0;
				if (flag)
				{
					stringBuilder.Append(paths[i]);
					bool flag2 = i < paths.Length - 1 && (stringBuilder.Length == 0 || stringBuilder[stringBuilder.Length - 1] != '/');
					if (flag2)
					{
						stringBuilder.Append('/');
					}
				}
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06000704 RID: 1796 RVA: 0x00026B9C File Offset: 0x00024D9C
		public static string ChangeExtension(string path, string extension)
		{
			return Storage.CombinePaths(new string[]
			{
				Storage.GetDirectoryName(path),
				Storage.GetFileNameWithoutExtension(path)
			}) + extension;
		}

		// Token: 0x06000705 RID: 1797 RVA: 0x00026BD4 File Offset: 0x00024DD4
		private static string GetAppDirectory(bool failIfApp)
		{
			if (failIfApp)
			{
				throw new InvalidOperationException("Access denied.");
			}
			return Path.GetDirectoryName(Assembly.GetEntryAssembly().Location);
		}

		// Token: 0x06000706 RID: 1798 RVA: 0x00026C08 File Offset: 0x00024E08
		private static string GetDataDirectory(bool writeAccess)
		{
			string text = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), Assembly.GetEntryAssembly().GetName().Name);
			if (writeAccess)
			{
				object dataDirectoryCreationLock = Storage.m_dataDirectoryCreationLock;
				lock (dataDirectoryCreationLock)
				{
					bool dataDirectoryCreated = Storage.m_dataDirectoryCreated;
					if (dataDirectoryCreated)
					{
						return text;
					}
					Directory.CreateDirectory(text);
					Storage.m_dataDirectoryCreated = true;
					return text;
				}
			}
			return text;
		}

		// Token: 0x06000707 RID: 1799 RVA: 0x00026C90 File Offset: 0x00024E90
		private static string ProcessPath(string path, bool writeAccess, bool failIfApp)
		{
			bool flag = path == null;
			if (flag)
			{
				throw new ArgumentNullException("path");
			}
			bool flag2 = Path.DirectorySeparatorChar != '/';
			if (flag2)
			{
				path = path.Replace('/', Path.DirectorySeparatorChar);
			}
			bool flag3 = Path.DirectorySeparatorChar != '\\';
			if (flag3)
			{
				path = path.Replace('\\', Path.DirectorySeparatorChar);
			}
			bool flag4 = path.StartsWith("app:");
			string text;
			if (flag4)
			{
				text = Storage.GetAppDirectory(failIfApp);
				path = path.Substring(4).TrimStart(new char[]
				{
					Path.DirectorySeparatorChar
				});
			}
			else
			{
				bool flag5 = path.StartsWith("data:");
				if (flag5)
				{
					text = Storage.GetDataDirectory(writeAccess);
					path = path.Substring(5).TrimStart(new char[]
					{
						Path.DirectorySeparatorChar
					});
				}
				else
				{
					bool flag6 = !path.StartsWith("system:");
					if (flag6)
					{
						throw new InvalidOperationException("Invalid path.");
					}
					text = string.Empty;
					path = path.Substring(7);
				}
			}
			bool flag7 = !string.IsNullOrEmpty(text);
			string result;
			if (flag7)
			{
				result = Path.Combine(text, path);
			}
			else
			{
				result = path;
			}
			return result;
		}

		// Token: 0x06000708 RID: 1800 RVA: 0x00026DB7 File Offset: 0x00024FB7
		public static void MoveDirectory(string path, string newPath)
		{
			Directory.Move(Storage.ProcessPath(path, true, false), Storage.ProcessPath(newPath, true, false));
		}

		// Token: 0x06000709 RID: 1801 RVA: 0x00026DD0 File Offset: 0x00024FD0
		public static void DeleteDirectoryRecursive(string path)
		{
			Directory.Delete(Storage.ProcessPath(path, true, false));
		}

		// Token: 0x04000379 RID: 889
		private static bool m_dataDirectoryCreated;

		// Token: 0x0400037A RID: 890
		private static object m_dataDirectoryCreationLock = new object();
	}
}
