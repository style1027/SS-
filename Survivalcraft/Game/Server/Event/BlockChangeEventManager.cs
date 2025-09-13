using System;
using System.Collections.Generic;
using Engine;

namespace Game.Server.Event
{
	// Token: 0x02000428 RID: 1064
	public static class BlockChangeEventManager
	{
		// Token: 0x060024A7 RID: 9383 RVA: 0x0013F194 File Offset: 0x0013D394
		public static void AddObject(IBlockChangeEventHandle handleObject)
		{
			if (!BlockChangeEventManager.HandleList.Contains(handleObject))
			{
				BlockChangeEventManager.HandleList.Add(handleObject);
			}
		}

		// Token: 0x060024A8 RID: 9384 RVA: 0x0013F1AE File Offset: 0x0013D3AE
		public static void RemoveObject(IBlockChangeEventHandle handleObject)
		{
			if (BlockChangeEventManager.HandleList.Contains(handleObject))
			{
				BlockChangeEventManager.HandleList.Remove(handleObject);
			}
		}

		// Token: 0x060024A9 RID: 9385 RVA: 0x0013F1CC File Offset: 0x0013D3CC
		public static bool ChangeCell(int x, int y, int z, int oldValue, int newValue, ComponentMiner componentMiner = null)
		{
			bool pass = true;
			foreach (IBlockChangeEventHandle handler in BlockChangeEventManager.HandleList)
			{
				try
				{
					pass &= handler.ChangeCell(x, y, z, oldValue, newValue, componentMiner);
				}
				catch (Exception e)
				{
					Log.Warning("BlockChangeEventManager.ChangeCell:" + e.Message);
				}
			}
			return pass;
		}

		// Token: 0x060024AA RID: 9386 RVA: 0x0013F254 File Offset: 0x0013D454
		public static void OnTerrainContentsGenerated(TerrainUpdater terrainUpdater, TerrainChunk chunk)
		{
			foreach (IBlockChangeEventHandle handler in BlockChangeEventManager.HandleList)
			{
				try
				{
					handler.OnTerrainContentsGenerated(terrainUpdater, chunk);
				}
				catch (Exception e)
				{
					Log.Warning("BlockChangeEventManager.OnTerrainContentsGenerated:" + e.Message);
				}
			}
		}

		// Token: 0x040018D8 RID: 6360
		private static List<IBlockChangeEventHandle> HandleList = new List<IBlockChangeEventHandle>();
	}
}
