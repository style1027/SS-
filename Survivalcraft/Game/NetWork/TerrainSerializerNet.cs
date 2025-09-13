using System;
using Engine;

namespace Game.NetWork
{
	// Token: 0x0200046B RID: 1131
	public class TerrainSerializerNet : TerrainSerializer23
	{
		// Token: 0x060026EA RID: 9962 RVA: 0x00147C60 File Offset: 0x00145E60
		public TerrainSerializerNet()
		{
			if (Storage.DirectoryExists(TerrainSerializerNet.path))
			{
				this.Delete(TerrainSerializerNet.path);
			}
			else
			{
				Storage.CreateDirectory(TerrainSerializerNet.path);
			}
			this.m_storage = new TerrainSerializer23.RegionFileStorage(this);
			this.m_storage.Open(TerrainSerializerNet.path, "");
		}

		// Token: 0x060026EB RID: 9963 RVA: 0x00147CB7 File Offset: 0x00145EB7
		public override void Dispose()
		{
			base.Dispose();
			if (Storage.DirectoryExists(TerrainSerializerNet.path))
			{
				this.Delete(TerrainSerializerNet.path);
			}
		}

		// Token: 0x060026EC RID: 9964 RVA: 0x00147CD8 File Offset: 0x00145ED8
		public void Delete(string path)
		{
			foreach (string d in Storage.ListDirectoryNames(path))
			{
				string dd = Storage.CombinePaths(new string[]
				{
					path,
					d
				});
				this.Delete(dd);
			}
			foreach (string f in Storage.ListFileNames(path))
			{
				string ff = Storage.CombinePaths(new string[]
				{
					path,
					f
				});
				Storage.DeleteFile(ff);
			}
		}

		// Token: 0x040019ED RID: 6637
		private static readonly string path = Storage.CombinePaths(new string[]
		{
			"app:/",
			"NetChunks23"
		});
	}
}
