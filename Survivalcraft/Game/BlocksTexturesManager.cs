using System;
using System.Collections.Generic;
using System.IO;
using Engine;
using Engine.Graphics;
using Engine.Media;

namespace Game
{
	// Token: 0x02000280 RID: 640
	public static class BlocksTexturesManager
	{
		// Token: 0x170002D7 RID: 727
		// (get) Token: 0x06001726 RID: 5926 RVA: 0x000DBE7B File Offset: 0x000DA07B
		// (set) Token: 0x06001727 RID: 5927 RVA: 0x000DBE82 File Offset: 0x000DA082
		public static Texture2D DefaultBlocksTexture { get; set; }

		// Token: 0x170002D8 RID: 728
		// (get) Token: 0x06001728 RID: 5928 RVA: 0x000DBE8A File Offset: 0x000DA08A
		public static ReadOnlyList<string> BlockTexturesNames
		{
			get
			{
				return new ReadOnlyList<string>(BlocksTexturesManager.m_blockTextureNames);
			}
		}

		// Token: 0x14000013 RID: 19
		// (add) Token: 0x06001729 RID: 5929 RVA: 0x000DBE98 File Offset: 0x000DA098
		// (remove) Token: 0x0600172A RID: 5930 RVA: 0x000DBECC File Offset: 0x000DA0CC
		public static event Action<string> BlocksTextureDeleted;

		// Token: 0x0600172B RID: 5931 RVA: 0x000DBEFF File Offset: 0x000DA0FF
		public static void Initialize()
		{
			Storage.CreateDirectory("app:/TexturePacks");
			BlocksTexturesManager.DefaultBlocksTexture = ContentManager.Get<Texture2D>("Textures/Blocks", null);
		}

		// Token: 0x0600172C RID: 5932 RVA: 0x000DBF1B File Offset: 0x000DA11B
		public static bool IsBuiltIn(string name)
		{
			return string.IsNullOrEmpty(name);
		}

		// Token: 0x0600172D RID: 5933 RVA: 0x000DBF23 File Offset: 0x000DA123
		public static string GetFileName(string name)
		{
			if (BlocksTexturesManager.IsBuiltIn(name))
			{
				return null;
			}
			return Storage.CombinePaths(new string[]
			{
				"app:/TexturePacks",
				name
			});
		}

		// Token: 0x0600172E RID: 5934 RVA: 0x000DBF46 File Offset: 0x000DA146
		public static string GetDisplayName(string name)
		{
			if (BlocksTexturesManager.IsBuiltIn(name))
			{
				return "Survivalcraft";
			}
			return Storage.GetFileNameWithoutExtension(name);
		}

		// Token: 0x0600172F RID: 5935 RVA: 0x000DBF5C File Offset: 0x000DA15C
		public static DateTime GetCreationDate(string name)
		{
			try
			{
				if (!BlocksTexturesManager.IsBuiltIn(name))
				{
					return Storage.GetFileLastWriteTime(BlocksTexturesManager.GetFileName(name));
				}
			}
			catch
			{
			}
			return new DateTime(2000, 1, 1);
		}

		// Token: 0x06001730 RID: 5936 RVA: 0x000DBFA4 File Offset: 0x000DA1A4
		public static Texture2D LoadTexture(string name)
		{
			Texture2D texture2D = null;
			if (!BlocksTexturesManager.IsBuiltIn(name))
			{
				try
				{
					Image image = Image.Load(BlocksTexturesManager.GetFileName(name));
					BlocksTexturesManager.ValidateBlocksTexture(image);
					texture2D = Texture2D.Load(image, 1);
					texture2D.Tag = image;
				}
				catch (Exception ex)
				{
					Log.Warning(string.Format("Could not load blocks texture \"{0}\". Reason: {1}.", new object[]
					{
						name,
						ex.Message
					}));
				}
			}
			if (texture2D == null)
			{
				texture2D = BlocksTexturesManager.DefaultBlocksTexture;
			}
			return texture2D;
		}

		// Token: 0x06001731 RID: 5937 RVA: 0x000DC020 File Offset: 0x000DA220
		public static void ValidateBlocksTexture(Image image)
		{
			if (image.Width > 8192 || image.Height > 8192)
			{
				throw new InvalidOperationException(string.Format("Blocks texture is larger than 8192x8192 pixels (size={0}x{1})", new object[]
				{
					image.Width,
					image.Height
				}));
			}
			if (!MathUtils.IsPowerOf2((long)image.Width) || !MathUtils.IsPowerOf2((long)image.Height))
			{
				throw new InvalidOperationException(string.Format("Blocks texture does not have power-of-two size (size={0}x{1})", new object[]
				{
					image.Width,
					image.Height
				}));
			}
		}

		// Token: 0x06001732 RID: 5938 RVA: 0x000DC0C8 File Offset: 0x000DA2C8
		public static string ImportBlocksTexture(string name, Stream stream)
		{
			Exception ex = ExternalContentManager.VerifyExternalContentName(name);
			if (ex != null)
			{
				throw ex;
			}
			if (Storage.GetExtension(name) != ".scbtex")
			{
				name += ".scbtex";
			}
			BlocksTexturesManager.ValidateBlocksTexture(stream);
			stream.Position = 0L;
			string result;
			using (Stream destination = Storage.OpenFile(BlocksTexturesManager.GetFileName(name), OpenFileMode.Create))
			{
				stream.CopyTo(destination);
				result = name;
			}
			return result;
		}

		// Token: 0x06001733 RID: 5939 RVA: 0x000DC144 File Offset: 0x000DA344
		public static void DeleteBlocksTexture(string name)
		{
			try
			{
				string fileName = BlocksTexturesManager.GetFileName(name);
				if (!string.IsNullOrEmpty(fileName))
				{
					Storage.DeleteFile(fileName);
					Action<string> blocksTextureDeleted = BlocksTexturesManager.BlocksTextureDeleted;
					if (blocksTextureDeleted != null)
					{
						blocksTextureDeleted(name);
					}
				}
			}
			catch (Exception e)
			{
				ExceptionManager.ReportExceptionToUser("Unable to delete blocks texture \"" + name + "\"", e);
			}
		}

		// Token: 0x06001734 RID: 5940 RVA: 0x000DC1A4 File Offset: 0x000DA3A4
		public static void UpdateBlocksTexturesList()
		{
			BlocksTexturesManager.m_blockTextureNames.Clear();
			BlocksTexturesManager.m_blockTextureNames.Add(string.Empty);
			foreach (string item in Storage.ListFileNames("app:/TexturePacks"))
			{
				BlocksTexturesManager.m_blockTextureNames.Add(item);
			}
		}

		// Token: 0x06001735 RID: 5941 RVA: 0x000DC214 File Offset: 0x000DA414
		public static void ValidateBlocksTexture(Stream stream)
		{
			Image image = Image.Load(stream);
			if (image.Width > 8192 || image.Height > 8192)
			{
				throw new InvalidOperationException(string.Format("Blocks texture is larger than 8192x8192 pixels (size={0}x{1})", image.Width, image.Height));
			}
			if (!MathUtils.IsPowerOf2((long)image.Width) || !MathUtils.IsPowerOf2((long)image.Height))
			{
				throw new InvalidOperationException(string.Format("Blocks texture does not have power-of-two size (size={0}x{1})", image.Width, image.Height));
			}
		}

		// Token: 0x04000F60 RID: 3936
		public static List<string> m_blockTextureNames = new List<string>();
	}
}
