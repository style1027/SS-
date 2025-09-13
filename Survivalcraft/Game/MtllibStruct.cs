using System;
using System.Collections.Generic;
using System.IO;

namespace Game
{
	// Token: 0x0200015A RID: 346
	public class MtllibStruct
	{
		// Token: 0x06000717 RID: 1815 RVA: 0x0002AEA0 File Offset: 0x000290A0
		public static MtllibStruct Load(Stream stream)
		{
			MtllibStruct mtllibStruct = new MtllibStruct();
			try
			{
				StreamReader streamReader = new StreamReader(stream);
				string Tkey = null;
				while (!streamReader.EndOfStream)
				{
					string line = streamReader.ReadLine();
					string[] spl = line.Split(new char[]
					{
						'\t',
						' '
					}, StringSplitOptions.None);
					string a = spl[0];
					if (!(a == "newmtl"))
					{
						if (a == "map_Kd")
						{
							if (string.IsNullOrEmpty(Tkey))
							{
								throw new Exception("请先newmtl");
							}
							mtllibStruct.TexturePaths.Add(Tkey, spl[1]);
						}
					}
					else
					{
						Tkey = spl[1];
					}
				}
			}
			finally
			{
				if (stream != null)
				{
					((IDisposable)stream).Dispose();
				}
			}
			return mtllibStruct;
		}

		// Token: 0x0400035A RID: 858
		public Dictionary<string, string> TexturePaths = new Dictionary<string, string>();
	}
}
