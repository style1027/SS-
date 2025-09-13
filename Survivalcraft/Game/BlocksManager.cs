using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Engine;
using Engine.Graphics;
using Engine.Media;
using Engine.Serialization;
using GameEntitySystem;

namespace Game
{
	// Token: 0x020003B7 RID: 951
	public static class BlocksManager
	{
		// Token: 0x17000462 RID: 1122
		// (get) Token: 0x06001F59 RID: 8025 RVA: 0x0011D95C File Offset: 0x0011BB5C
		public static Block[] Blocks
		{
			get
			{
				return BlocksManager.m_blocks;
			}
		}

		// Token: 0x17000463 RID: 1123
		// (get) Token: 0x06001F5A RID: 8026 RVA: 0x0011D963 File Offset: 0x0011BB63
		public static FluidBlock[] FluidBlocks
		{
			get
			{
				return BlocksManager.m_fluidBlocks;
			}
		}

		// Token: 0x17000464 RID: 1124
		// (get) Token: 0x06001F5B RID: 8027 RVA: 0x0011D96A File Offset: 0x0011BB6A
		public static ReadOnlyList<string> Categories
		{
			get
			{
				return new ReadOnlyList<string>(BlocksManager.m_categories);
			}
		}

		// Token: 0x06001F5C RID: 8028 RVA: 0x0011D978 File Offset: 0x0011BB78
		public static void Initialize()
		{
			for (int i = 0; i < BlocksManager.m_blocks.Length; i++)
			{
				BlocksManager.m_blocks[i] = null;
			}
			BlocksManager.m_categories.Clear();
			BlocksManager.m_categories.Add("Terrain");
			BlocksManager.m_categories.Add("Minerals");
			BlocksManager.m_categories.Add("Plants");
			BlocksManager.m_categories.Add("Construction");
			BlocksManager.m_categories.Add("Items");
			BlocksManager.m_categories.Add("Tools");
			BlocksManager.m_categories.Add("Weapons");
			BlocksManager.m_categories.Add("Clothes");
			BlocksManager.m_categories.Add("Electrics");
			BlocksManager.m_categories.Add("Food");
			BlocksManager.m_categories.Add("Spawner Eggs");
			BlocksManager.m_categories.Add("Painted");
			BlocksManager.m_categories.Add("Dyed");
			BlocksManager.m_categories.Add("Fireworks");
			BlocksManager.CalculateSlotTexCoordTables();
			foreach (ModEntity entity in ModsManager.ModList)
			{
				for (int j = 0; j < entity.Blocks.Count; j++)
				{
					Block block = entity.Blocks[j];
					BlocksManager.m_blocks[block.BlockIndex] = block;
					if (block is FluidBlock)
					{
						BlocksManager.m_fluidBlocks[block.BlockIndex] = (block as FluidBlock);
					}
				}
			}
			for (int num = 0; num < BlocksManager.m_blocks.Length; num++)
			{
				if (BlocksManager.m_blocks[num] == null)
				{
					BlocksManager.m_blocks[num] = BlocksManager.Blocks[0];
				}
			}
			foreach (ModEntity modEntity in ModsManager.ModList)
			{
				modEntity.LoadBlocksData();
			}
			for (int k = 0; k < BlocksManager.m_blocks.Length; k++)
			{
				Block block2 = BlocksManager.m_blocks[k];
				try
				{
					block2.Initialize();
					if (string.IsNullOrEmpty(block2.CraftingId))
					{
						block2.CraftingId = block2.GetType().Name.ToString();
					}
				}
				catch (Exception e)
				{
					LoadingScreen.Warning("加载方块" + block2.GetType().FullName + "错误:" + e.Message);
				}
				foreach (int value in block2.GetCreativeValues())
				{
					string category = block2.GetCategory(value);
					BlocksManager.AddCategory(category);
				}
			}
			GameManager.ProjectDisposed += delegate(Project <p0>)
			{
				BlocksManager.m_imageExtrusionsCache.Clear();
			};
			ModsManager.HookAction("BlocksInitalized", delegate(ModLoader modLoader)
			{
				modLoader.BlocksInitalized();
				return false;
			});
		}

		// Token: 0x06001F5D RID: 8029 RVA: 0x0011DCA8 File Offset: 0x0011BEA8
		public static void AddCategory(string category)
		{
			if (!BlocksManager.m_categories.Contains(category))
			{
				BlocksManager.m_categories.Add(category);
			}
		}

		// Token: 0x06001F5E RID: 8030 RVA: 0x0011DCC4 File Offset: 0x0011BEC4
		public static Block FindBlockByTypeName(string typeName, bool throwIfNotFound)
		{
			Block block = BlocksManager.Blocks.FirstOrDefault((Block b) => b.GetType().Name == typeName);
			if (block == null && throwIfNotFound)
			{
				throw new InvalidOperationException(string.Format(LanguageControl.Get("BlocksManager", 1), typeName));
			}
			return block;
		}

		// Token: 0x06001F5F RID: 8031 RVA: 0x0011DD1C File Offset: 0x0011BF1C
		public static Block[] FindBlocksByCraftingId(string craftingId)
		{
			List<Block> blocks = new List<Block>();
			foreach (Block c in BlocksManager.Blocks)
			{
				if (c.MatchCrafingId(craftingId))
				{
					blocks.Add(c);
				}
			}
			return blocks.ToArray();
		}

		// Token: 0x06001F60 RID: 8032 RVA: 0x0011DD60 File Offset: 0x0011BF60
		public static void DrawCubeBlock(PrimitivesRenderer3D primitivesRenderer, int value, Vector3 size, float height, ref Matrix matrix, Color color, Color topColor, DrawBlockEnvironmentData environmentData)
		{
			environmentData = (environmentData ?? BlocksManager.m_defaultEnvironmentData);
			Texture2D texture = (environmentData.SubsystemTerrain != null) ? environmentData.SubsystemTerrain.SubsystemAnimatedTextures.AnimatedBlocksTexture : BlocksTexturesManager.DefaultBlocksTexture;
			TexturedBatch3D texturedBatch3D = primitivesRenderer.TexturedBatch(texture, true, 0, null, RasterizerState.CullCounterClockwiseScissor, BlendState.AlphaBlend, SamplerState.PointClamp);
			float s = LightingManager.LightIntensityByLightValue[environmentData.Light];
			color = Color.MultiplyColorOnlyNotSaturated(color, s);
			topColor = Color.MultiplyColorOnlyNotSaturated(topColor, s);
			Vector3 translation = matrix.Translation;
			Vector3 vector = matrix.Right * size.X;
			Vector3 vector2 = matrix.Up * size.Y * height;
			Vector3 vector3 = matrix.Forward * size.Z;
			Vector3 v = translation + 0.5f * (-vector - vector2 - vector3);
			Vector3 v2 = translation + 0.5f * (vector - vector2 - vector3);
			Vector3 v3 = translation + 0.5f * (-vector + vector2 - vector3);
			Vector3 v4 = translation + 0.5f * (vector + vector2 - vector3);
			Vector3 v5 = translation + 0.5f * (-vector - vector2 + vector3);
			Vector3 v6 = translation + 0.5f * (vector - vector2 + vector3);
			Vector3 v7 = translation + 0.5f * (-vector + vector2 + vector3);
			Vector3 v8 = translation + 0.5f * (vector + vector2 + vector3);
			if (environmentData.ViewProjectionMatrix != null)
			{
				Matrix i = environmentData.ViewProjectionMatrix.Value;
				Vector3.Transform(ref v, ref i, out v);
				Vector3.Transform(ref v2, ref i, out v2);
				Vector3.Transform(ref v3, ref i, out v3);
				Vector3.Transform(ref v4, ref i, out v4);
				Vector3.Transform(ref v5, ref i, out v5);
				Vector3.Transform(ref v6, ref i, out v6);
				Vector3.Transform(ref v7, ref i, out v7);
				Vector3.Transform(ref v8, ref i, out v8);
			}
			int num = Terrain.ExtractContents(value);
			Block block = BlocksManager.Blocks[num];
			Vector4 vector4 = BlocksManager.m_slotTexCoords[block.GetFaceTextureSlot(0, value)];
			vector4.W = MathUtils.Lerp(vector4.Y, vector4.W, height);
			TexturedBatch3D texturedBatch3D2 = texturedBatch3D;
			Color color2 = Color.MultiplyColorOnlyNotSaturated(color, LightingManager.CalculateLighting(-matrix.Forward));
			texturedBatch3D2.QueueQuad(v, v3, v4, v2, new Vector2(vector4.X, vector4.W), new Vector2(vector4.X, vector4.Y), new Vector2(vector4.Z, vector4.Y), new Vector2(vector4.Z, vector4.W), color2);
			vector4 = BlocksManager.m_slotTexCoords[block.GetFaceTextureSlot(2, value)];
			vector4.W = MathUtils.Lerp(vector4.Y, vector4.W, height);
			TexturedBatch3D texturedBatch3D3 = texturedBatch3D;
			color2 = Color.MultiplyColorOnlyNotSaturated(color, LightingManager.CalculateLighting(matrix.Forward));
			texturedBatch3D3.QueueQuad(v5, v6, v8, v7, new Vector2(vector4.Z, vector4.W), new Vector2(vector4.X, vector4.W), new Vector2(vector4.X, vector4.Y), new Vector2(vector4.Z, vector4.Y), color2);
			vector4 = BlocksManager.m_slotTexCoords[block.GetFaceTextureSlot(5, value)];
			TexturedBatch3D texturedBatch3D4 = texturedBatch3D;
			color2 = Color.MultiplyColorOnlyNotSaturated(color, LightingManager.CalculateLighting(-matrix.Up));
			texturedBatch3D4.QueueQuad(v, v2, v6, v5, new Vector2(vector4.X, vector4.Y), new Vector2(vector4.Z, vector4.Y), new Vector2(vector4.Z, vector4.W), new Vector2(vector4.X, vector4.W), color2);
			vector4 = BlocksManager.m_slotTexCoords[block.GetFaceTextureSlot(4, value)];
			TexturedBatch3D texturedBatch3D5 = texturedBatch3D;
			color2 = Color.MultiplyColorOnlyNotSaturated(topColor, LightingManager.CalculateLighting(matrix.Up));
			texturedBatch3D5.QueueQuad(v3, v7, v8, v4, new Vector2(vector4.X, vector4.W), new Vector2(vector4.X, vector4.Y), new Vector2(vector4.Z, vector4.Y), new Vector2(vector4.Z, vector4.W), color2);
			vector4 = BlocksManager.m_slotTexCoords[block.GetFaceTextureSlot(1, value)];
			vector4.W = MathUtils.Lerp(vector4.Y, vector4.W, height);
			TexturedBatch3D texturedBatch3D6 = texturedBatch3D;
			color2 = Color.MultiplyColorOnlyNotSaturated(color, LightingManager.CalculateLighting(-matrix.Right));
			texturedBatch3D6.QueueQuad(v, v5, v7, v3, new Vector2(vector4.Z, vector4.W), new Vector2(vector4.X, vector4.W), new Vector2(vector4.X, vector4.Y), new Vector2(vector4.Z, vector4.Y), color2);
			vector4 = BlocksManager.m_slotTexCoords[block.GetFaceTextureSlot(3, value)];
			vector4.W = MathUtils.Lerp(vector4.Y, vector4.W, height);
			TexturedBatch3D texturedBatch3D7 = texturedBatch3D;
			color2 = Color.MultiplyColorOnlyNotSaturated(color, LightingManager.CalculateLighting(matrix.Right));
			texturedBatch3D7.QueueQuad(v2, v4, v8, v6, new Vector2(vector4.X, vector4.W), new Vector2(vector4.X, vector4.Y), new Vector2(vector4.Z, vector4.Y), new Vector2(vector4.Z, vector4.W), color2);
		}

		// Token: 0x06001F61 RID: 8033 RVA: 0x0011E36B File Offset: 0x0011C56B
		public static void DrawCubeBlock(PrimitivesRenderer3D primitivesRenderer, int value, Vector3 size, ref Matrix matrix, Color color, Color topColor, DrawBlockEnvironmentData environmentData)
		{
			BlocksManager.DrawCubeBlock(primitivesRenderer, value, size, ref matrix, color, topColor, environmentData, (environmentData.SubsystemTerrain != null) ? environmentData.SubsystemTerrain.SubsystemAnimatedTextures.AnimatedBlocksTexture : BlocksTexturesManager.DefaultBlocksTexture);
		}

		// Token: 0x06001F62 RID: 8034 RVA: 0x0011E3A0 File Offset: 0x0011C5A0
		public static void DrawCubeBlock(PrimitivesRenderer3D primitivesRenderer, int value, Vector3 size, ref Matrix matrix, Color color, Color topColor, DrawBlockEnvironmentData environmentData, Texture2D texture)
		{
			environmentData = (environmentData ?? BlocksManager.m_defaultEnvironmentData);
			TexturedBatch3D texturedBatch3D = primitivesRenderer.TexturedBatch(texture, true, 0, null, RasterizerState.CullCounterClockwiseScissor, null, SamplerState.PointClamp);
			float s = LightingManager.LightIntensityByLightValue[environmentData.Light];
			color = Color.MultiplyColorOnly(color, s);
			topColor = Color.MultiplyColorOnly(topColor, s);
			Vector3 translation = matrix.Translation;
			Vector3 vector = matrix.Right * size.X;
			Vector3 v = matrix.Up * size.Y;
			Vector3 v2 = matrix.Forward * size.Z;
			Vector3 v3 = translation + 0.5f * (-vector - v - v2);
			Vector3 v4 = translation + 0.5f * (vector - v - v2);
			Vector3 v5 = translation + 0.5f * (-vector + v - v2);
			Vector3 v6 = translation + 0.5f * (vector + v - v2);
			Vector3 v7 = translation + 0.5f * (-vector - v + v2);
			Vector3 v8 = translation + 0.5f * (vector - v + v2);
			Vector3 v9 = translation + 0.5f * (-vector + v + v2);
			Vector3 v10 = translation + 0.5f * (vector + v + v2);
			if (environmentData.ViewProjectionMatrix != null)
			{
				Matrix i = environmentData.ViewProjectionMatrix.Value;
				Vector3.Transform(ref v3, ref i, out v3);
				Vector3.Transform(ref v4, ref i, out v4);
				Vector3.Transform(ref v5, ref i, out v5);
				Vector3.Transform(ref v6, ref i, out v6);
				Vector3.Transform(ref v7, ref i, out v7);
				Vector3.Transform(ref v8, ref i, out v8);
				Vector3.Transform(ref v9, ref i, out v9);
				Vector3.Transform(ref v10, ref i, out v10);
			}
			int num = Terrain.ExtractContents(value);
			Block block = BlocksManager.Blocks[num];
			Vector4 vector2 = Vector4.Zero;
			int textureSlotCount = block.GetTextureSlotCount(value);
			int textureSlot = block.GetFaceTextureSlot(0, value);
			vector2.X = (float)(textureSlot % textureSlotCount) / (float)textureSlotCount;
			vector2.Y = (float)(textureSlot / textureSlotCount) / (float)textureSlotCount;
			vector2.W = vector2.Y + 1f / (float)textureSlotCount;
			vector2.Z = vector2.X + 1f / (float)textureSlotCount;
			TexturedBatch3D texturedBatch3D2 = texturedBatch3D;
			Color color2 = Color.MultiplyColorOnly(color, LightingManager.CalculateLighting(-matrix.Forward));
			texturedBatch3D2.QueueQuad(v3, v5, v6, v4, new Vector2(vector2.X, vector2.W), new Vector2(vector2.X, vector2.Y), new Vector2(vector2.Z, vector2.Y), new Vector2(vector2.Z, vector2.W), color2);
			textureSlot = block.GetFaceTextureSlot(2, value);
			vector2.X = (float)(textureSlot % textureSlotCount) / (float)textureSlotCount;
			vector2.Y = (float)(textureSlot / textureSlotCount) / (float)textureSlotCount;
			vector2.W = vector2.Y + 1f / (float)textureSlotCount;
			vector2.Z = vector2.X + 1f / (float)textureSlotCount;
			TexturedBatch3D texturedBatch3D3 = texturedBatch3D;
			color2 = Color.MultiplyColorOnly(color, LightingManager.CalculateLighting(matrix.Forward));
			texturedBatch3D3.QueueQuad(v7, v8, v10, v9, new Vector2(vector2.Z, vector2.W), new Vector2(vector2.X, vector2.W), new Vector2(vector2.X, vector2.Y), new Vector2(vector2.Z, vector2.Y), color2);
			textureSlot = block.GetFaceTextureSlot(5, value);
			vector2.X = (float)(textureSlot % textureSlotCount) / (float)textureSlotCount;
			vector2.Y = (float)(textureSlot / textureSlotCount) / (float)textureSlotCount;
			vector2.W = vector2.Y + 1f / (float)textureSlotCount;
			vector2.Z = vector2.X + 1f / (float)textureSlotCount;
			TexturedBatch3D texturedBatch3D4 = texturedBatch3D;
			color2 = Color.MultiplyColorOnly(color, LightingManager.CalculateLighting(-matrix.Up));
			texturedBatch3D4.QueueQuad(v3, v4, v8, v7, new Vector2(vector2.X, vector2.Y), new Vector2(vector2.Z, vector2.Y), new Vector2(vector2.Z, vector2.W), new Vector2(vector2.X, vector2.W), color2);
			textureSlot = block.GetFaceTextureSlot(4, value);
			vector2.X = (float)(textureSlot % textureSlotCount) / (float)textureSlotCount;
			vector2.Y = (float)(textureSlot / textureSlotCount) / (float)textureSlotCount;
			vector2.W = vector2.Y + 1f / (float)textureSlotCount;
			vector2.Z = vector2.X + 1f / (float)textureSlotCount;
			TexturedBatch3D texturedBatch3D5 = texturedBatch3D;
			color2 = Color.MultiplyColorOnly(topColor, LightingManager.CalculateLighting(matrix.Up));
			texturedBatch3D5.QueueQuad(v5, v9, v10, v6, new Vector2(vector2.X, vector2.W), new Vector2(vector2.X, vector2.Y), new Vector2(vector2.Z, vector2.Y), new Vector2(vector2.Z, vector2.W), color2);
			textureSlot = block.GetFaceTextureSlot(1, value);
			vector2.X = (float)(textureSlot % textureSlotCount) / (float)textureSlotCount;
			vector2.Y = (float)(textureSlot / textureSlotCount) / (float)textureSlotCount;
			vector2.W = vector2.Y + 1f / (float)textureSlotCount;
			vector2.Z = vector2.X + 1f / (float)textureSlotCount;
			TexturedBatch3D texturedBatch3D6 = texturedBatch3D;
			color2 = Color.MultiplyColorOnly(color, LightingManager.CalculateLighting(-matrix.Right));
			texturedBatch3D6.QueueQuad(v3, v7, v9, v5, new Vector2(vector2.Z, vector2.W), new Vector2(vector2.X, vector2.W), new Vector2(vector2.X, vector2.Y), new Vector2(vector2.Z, vector2.Y), color2);
			textureSlot = block.GetFaceTextureSlot(3, value);
			vector2.X = (float)(textureSlot % textureSlotCount) / (float)textureSlotCount;
			vector2.Y = (float)(textureSlot / textureSlotCount) / (float)textureSlotCount;
			vector2.W = vector2.Y + 1f / (float)textureSlotCount;
			vector2.Z = vector2.X + 1f / (float)textureSlotCount;
			TexturedBatch3D texturedBatch3D7 = texturedBatch3D;
			color2 = Color.MultiplyColorOnly(color, LightingManager.CalculateLighting(matrix.Right));
			texturedBatch3D7.QueueQuad(v4, v6, v10, v8, new Vector2(vector2.X, vector2.W), new Vector2(vector2.X, vector2.Y), new Vector2(vector2.Z, vector2.Y), new Vector2(vector2.Z, vector2.W), color2);
		}

		// Token: 0x06001F63 RID: 8035 RVA: 0x0011EAC4 File Offset: 0x0011CCC4
		public static void DrawFlatOrImageExtrusionBlock(PrimitivesRenderer3D primitivesRenderer, int value, float size, ref Matrix matrix, Texture2D texture, Color color, bool isEmissive, DrawBlockEnvironmentData environmentData)
		{
			environmentData = (environmentData ?? BlocksManager.m_defaultEnvironmentData);
			if (BlocksManager.DrawImageExtrusionEnabled && texture == null && !isEmissive && (environmentData.DrawBlockMode == DrawBlockMode.FirstPerson || environmentData.DrawBlockMode == DrawBlockMode.ThirdPerson))
			{
				BlocksManager.DrawImageExtrusionBlock(primitivesRenderer, value, size, ref matrix, color, environmentData);
				return;
			}
			BlocksManager.DrawFlatBlock(primitivesRenderer, value, size, ref matrix, texture, color, isEmissive, environmentData);
		}

		// Token: 0x06001F64 RID: 8036 RVA: 0x0011EB20 File Offset: 0x0011CD20
		public static void DrawFlatBlock(PrimitivesRenderer3D primitivesRenderer, int value, float size, ref Matrix matrix, Texture2D texture, Color color, bool isEmissive, DrawBlockEnvironmentData environmentData)
		{
			environmentData = (environmentData ?? BlocksManager.m_defaultEnvironmentData);
			int num = Terrain.ExtractContents(value);
			Block block = BlocksManager.Blocks[num];
			Vector4 vector = Vector4.Zero;
			int textureSlotCount = block.GetTextureSlotCount(value);
			int textureSlot = block.GetFaceTextureSlot(-1, value);
			vector.X = (float)(textureSlot % textureSlotCount) / (float)textureSlotCount;
			vector.Y = (float)(textureSlot / textureSlotCount) / (float)textureSlotCount;
			vector.W = vector.Y + 1f / (float)textureSlotCount;
			vector.Z = vector.X + 1f / (float)textureSlotCount;
			if (texture == null)
			{
				texture = ((environmentData.SubsystemTerrain != null) ? environmentData.SubsystemTerrain.SubsystemAnimatedTextures.AnimatedBlocksTexture : BlocksTexturesManager.DefaultBlocksTexture);
			}
			if (!isEmissive)
			{
				float s = LightingManager.LightIntensityByLightValue[environmentData.Light];
				color = Color.MultiplyColorOnly(color, s);
			}
			Vector3 translation = matrix.Translation;
			Vector3 vector2;
			Vector3 vector3;
			if (environmentData.BillboardDirection != null)
			{
				vector2 = Vector3.Normalize(Vector3.Cross(environmentData.BillboardDirection.Value, Vector3.UnitY));
				vector3 = -Vector3.Normalize(Vector3.Cross(environmentData.BillboardDirection.Value, vector2));
			}
			else
			{
				vector2 = matrix.Right;
				vector3 = matrix.Up;
			}
			Vector3 v = translation + 0.85f * size * (-vector2 - vector3);
			Vector3 v2 = translation + 0.85f * size * (vector2 - vector3);
			Vector3 v3 = translation + 0.85f * size * (-vector2 + vector3);
			Vector3 v4 = translation + 0.85f * size * (vector2 + vector3);
			if (environmentData.ViewProjectionMatrix != null)
			{
				Matrix i = environmentData.ViewProjectionMatrix.Value;
				Vector3.Transform(ref v, ref i, out v);
				Vector3.Transform(ref v2, ref i, out v2);
				Vector3.Transform(ref v3, ref i, out v3);
				Vector3.Transform(ref v4, ref i, out v4);
			}
			TexturedBatch3D texturedBatch3D = primitivesRenderer.TexturedBatch(texture, true, 0, null, RasterizerState.CullCounterClockwiseScissor, BlendState.AlphaBlend, SamplerState.PointClamp);
			texturedBatch3D.QueueQuad(v, v3, v4, v2, new Vector2(vector.X, vector.W), new Vector2(vector.X, vector.Y), new Vector2(vector.Z, vector.Y), new Vector2(vector.Z, vector.W), color);
			if (environmentData.BillboardDirection == null)
			{
				texturedBatch3D.QueueQuad(v, v2, v4, v3, new Vector2(vector.X, vector.W), new Vector2(vector.Z, vector.W), new Vector2(vector.Z, vector.Y), new Vector2(vector.X, vector.Y), color);
			}
		}

		// Token: 0x06001F65 RID: 8037 RVA: 0x0011EDF4 File Offset: 0x0011CFF4
		public static void DrawImageExtrusionBlock(PrimitivesRenderer3D primitivesRenderer, int value, float size, ref Matrix matrix, Color color, DrawBlockEnvironmentData environmentData)
		{
			environmentData = (environmentData ?? BlocksManager.m_defaultEnvironmentData);
			int num = Terrain.ExtractContents(value);
			Block block = BlocksManager.Blocks[num];
			try
			{
				Image image;
				if (environmentData.SubsystemTerrain != null)
				{
					image = (Image)environmentData.SubsystemTerrain.SubsystemAnimatedTextures.AnimatedBlocksTexture.Tag;
				}
				else
				{
					image = (Image)BlocksTexturesManager.DefaultBlocksTexture.Tag;
				}
				BlockMesh imageExtrusionBlockMesh = BlocksManager.GetImageExtrusionBlockMesh(image, block.GetFaceTextureSlot(-1, value));
				BlocksManager.DrawMeshBlock(primitivesRenderer, imageExtrusionBlockMesh, color, 1.7f * size, ref matrix, environmentData);
			}
			catch (Exception)
			{
			}
		}

		// Token: 0x06001F66 RID: 8038 RVA: 0x0011EE8C File Offset: 0x0011D08C
		public static BlockMesh GetImageExtrusionBlockMesh(Image image, int slot)
		{
			BlocksManager.ImageExtrusionKey key = new BlocksManager.ImageExtrusionKey
			{
				Image = image,
				Slot = slot
			};
			BlockMesh value;
			if (!BlocksManager.m_imageExtrusionsCache.TryGetValue(key, out value))
			{
				value = new BlockMesh();
				int num = (int)MathUtils.Round(BlocksManager.m_slotTexCoords[slot].X * (float)image.Width);
				int num2 = (int)MathUtils.Round(BlocksManager.m_slotTexCoords[slot].Y * (float)image.Height);
				int num3 = (int)MathUtils.Round(BlocksManager.m_slotTexCoords[slot].Z * (float)image.Width);
				int num4 = (int)MathUtils.Round(BlocksManager.m_slotTexCoords[slot].W * (float)image.Height);
				int num5 = MathUtils.Max(num3 - num, num4 - num2);
				value.AppendImageExtrusion(image, new Rectangle(num, num2, num3 - num, num4 - num2), new Vector3(1f / (float)num5, 1f / (float)num5, 0.083333336f), Color.White, 0);
				BlocksManager.m_imageExtrusionsCache.Add(key, value);
			}
			return value;
		}

		// Token: 0x06001F67 RID: 8039 RVA: 0x0011EFA4 File Offset: 0x0011D1A4
		public static void DrawMeshBlock(PrimitivesRenderer3D primitivesRenderer, BlockMesh blockMesh, float size, ref Matrix matrix, DrawBlockEnvironmentData environmentData)
		{
			environmentData = (environmentData ?? BlocksManager.m_defaultEnvironmentData);
			Texture2D texture = (environmentData.SubsystemTerrain != null) ? environmentData.SubsystemTerrain.SubsystemAnimatedTextures.AnimatedBlocksTexture : BlocksTexturesManager.DefaultBlocksTexture;
			BlocksManager.DrawMeshBlock(primitivesRenderer, blockMesh, texture, Color.White, size, ref matrix, environmentData);
		}

		// Token: 0x06001F68 RID: 8040 RVA: 0x0011EFF4 File Offset: 0x0011D1F4
		public static void DrawMeshBlock(PrimitivesRenderer3D primitivesRenderer, BlockMesh blockMesh, Color color, float size, ref Matrix matrix, DrawBlockEnvironmentData environmentData)
		{
			environmentData = (environmentData ?? BlocksManager.m_defaultEnvironmentData);
			Texture2D texture = (environmentData.SubsystemTerrain != null) ? environmentData.SubsystemTerrain.SubsystemAnimatedTextures.AnimatedBlocksTexture : BlocksTexturesManager.DefaultBlocksTexture;
			BlocksManager.DrawMeshBlock(primitivesRenderer, blockMesh, texture, color, size, ref matrix, environmentData);
		}

		// Token: 0x06001F69 RID: 8041 RVA: 0x0011F040 File Offset: 0x0011D240
		public static void DrawMeshBlock(PrimitivesRenderer3D primitivesRenderer, BlockMesh blockMesh, Texture2D texture, Color color, float size, ref Matrix matrix, DrawBlockEnvironmentData environmentData)
		{
			environmentData = (environmentData ?? BlocksManager.m_defaultEnvironmentData);
			float num = LightingManager.LightIntensityByLightValue[environmentData.Light];
			Vector4 v = new Vector4(color);
			v.X *= num;
			v.Y *= num;
			v.Z *= num;
			bool flag = v == Vector4.One;
			TexturedBatch3D texturedBatch3D = primitivesRenderer.TexturedBatch(texture, true, 0, null, RasterizerState.CullCounterClockwiseScissor, null, SamplerState.PointClamp);
			bool flag2 = false;
			Matrix i = (environmentData.ViewProjectionMatrix == null) ? matrix : (matrix * environmentData.ViewProjectionMatrix.Value);
			if (size != 1f)
			{
				i = Matrix.CreateScale(size) * i;
			}
			if (i.M14 != 0f || i.M24 != 0f || i.M34 != 0f || i.M44 != 1f)
			{
				flag2 = true;
			}
			int count = blockMesh.Vertices.Count;
			BlockMeshVertex[] array = blockMesh.Vertices.Array;
			int count2 = blockMesh.Indices.Count;
			ushort[] array2 = blockMesh.Indices.Array;
			DynamicArray<VertexPositionColorTexture> triangleVertices = texturedBatch3D.TriangleVertices;
			int count3 = triangleVertices.Count;
			int count4 = triangleVertices.Count;
			triangleVertices.Count += count;
			for (int j = 0; j < count; j++)
			{
				BlockMeshVertex blockMeshVertex = array[j];
				if (flag2)
				{
					Vector4 v2 = new Vector4(blockMeshVertex.Position, 1f);
					Vector4.Transform(ref v2, ref i, out v2);
					float num2 = 1f / v2.W;
					blockMeshVertex.Position = new Vector3(v2.X * num2, v2.Y * num2, v2.Z * num2);
				}
				else
				{
					Vector3.Transform(ref blockMeshVertex.Position, ref i, out blockMeshVertex.Position);
				}
				if (flag || blockMeshVertex.IsEmissive)
				{
					triangleVertices.Array[count4++] = new VertexPositionColorTexture(blockMeshVertex.Position, blockMeshVertex.Color, blockMeshVertex.TextureCoordinates);
				}
				else
				{
					Color color2 = new Color((byte)((float)blockMeshVertex.Color.R * v.X), (byte)((float)blockMeshVertex.Color.G * v.Y), (byte)((float)blockMeshVertex.Color.B * v.Z), (byte)((float)blockMeshVertex.Color.A * v.W));
					triangleVertices.Array[count4++] = new VertexPositionColorTexture(blockMeshVertex.Position, color2, blockMeshVertex.TextureCoordinates);
				}
			}
			DynamicArray<int> triangleIndices = texturedBatch3D.TriangleIndices;
			int count5 = triangleIndices.Count;
			triangleIndices.Count += count2;
			for (int k = 0; k < count2; k++)
			{
				triangleIndices.Array[count5++] = (int)((ushort)(count3 + (int)array2[k]));
			}
		}

		// Token: 0x06001F6A RID: 8042 RVA: 0x0011F33C File Offset: 0x0011D53C
		public static int DamageItem(int value, int damageCount)
		{
			int num = Terrain.ExtractContents(value);
			Block block = BlocksManager.Blocks[num];
			if (block.Durability < 0)
			{
				return value;
			}
			int num2 = block.GetDamage(value) + damageCount;
			if (num2 <= block.Durability)
			{
				return block.SetDamage(value, num2);
			}
			return block.GetDamageDestructionValue(value);
		}

		// Token: 0x06001F6B RID: 8043 RVA: 0x0011F388 File Offset: 0x0011D588
		public static void LoadBlocksData(string data)
		{
			Dictionary<Block, bool> dictionary = new Dictionary<Block, bool>();
			data = data.Replace("\r", string.Empty);
			string[] array = data.Split(new char[]
			{
				'\n'
			}, StringSplitOptions.RemoveEmptyEntries);
			string[] array2 = null;
			for (int i = 0; i < array.Length; i++)
			{
				if (!string.IsNullOrEmpty(array[i]))
				{
					string[] array3 = array[i].Split(new char[]
					{
						';'
					});
					if (i == 0)
					{
						array2 = new string[array3.Length - 1];
						Array.Copy(array3, 1, array2, 0, array3.Length - 1);
					}
					else
					{
						if (array3.Length != array2.Length + 1)
						{
							throw new InvalidOperationException(string.Format(LanguageControl.Get("BlocksManager", 2), (array3.Length != 0) ? array3[0] : LanguageControl.Unknown));
						}
						string typeName = array3[0];
						if (!string.IsNullOrEmpty(typeName))
						{
							Block block = BlocksManager.m_blocks.FirstOrDefault((Block v) => v.GetType().Name == typeName);
							if (block == null)
							{
								throw new InvalidOperationException(string.Format(LanguageControl.Get("BlocksManager", 3), typeName));
							}
							dictionary.Add(block, true);
							Dictionary<string, FieldInfo> dictionary2 = new Dictionary<string, FieldInfo>();
							foreach (FieldInfo runtimeField in block.GetType().GetRuntimeFields())
							{
								if (runtimeField.IsPublic && !runtimeField.IsStatic)
								{
									dictionary2.Add(runtimeField.Name, runtimeField);
								}
							}
							for (int j = 1; j < array3.Length; j++)
							{
								string text = array2[j - 1];
								string text2 = array3[j];
								if (!string.IsNullOrEmpty(text2))
								{
									FieldInfo value;
									if (!dictionary2.TryGetValue(text, out value))
									{
										throw new InvalidOperationException(string.Format(LanguageControl.Get("BlocksManager", 5), text));
									}
									object obj;
									if (text2.StartsWith("#"))
									{
										string refTypeName = text2.Substring(1);
										object obj2;
										if (string.IsNullOrEmpty(refTypeName))
										{
											obj2 = block.BlockIndex;
										}
										else
										{
											Block block2 = BlocksManager.m_blocks.FirstOrDefault((Block v) => v.GetType().Name == refTypeName);
											if (block2 == null)
											{
												throw new InvalidOperationException(string.Format(LanguageControl.Get("BlocksManager", 6), refTypeName));
											}
											obj2 = block2.BlockIndex;
										}
										obj = obj2;
									}
									else
									{
										obj = HumanReadableConverter.ConvertFromString(value.FieldType, text2);
									}
									value.SetValue(block, obj);
								}
							}
						}
					}
				}
			}
		}

		// Token: 0x06001F6C RID: 8044 RVA: 0x0011F620 File Offset: 0x0011D820
		public static void CalculateSlotTexCoordTables()
		{
			for (int i = 0; i < 256; i++)
			{
				BlocksManager.m_slotTexCoords[i] = BlocksManager.TextureSlotToTextureCoords(i);
			}
		}

		// Token: 0x06001F6D RID: 8045 RVA: 0x0011F650 File Offset: 0x0011D850
		public static Vector4 TextureSlotToTextureCoords(int slot)
		{
			int num = slot % 16;
			int num2 = slot / 16;
			float x = ((float)num + 0.001f) / 16f;
			float y = ((float)num2 + 0.001f) / 16f;
			float z = ((float)(num + 1) - 0.001f) / 16f;
			float w = ((float)(num2 + 1) - 0.001f) / 16f;
			return new Vector4(x, y, z, w);
		}

		// Token: 0x06001F6E RID: 8046 RVA: 0x0011F6B4 File Offset: 0x0011D8B4
		public static Vector4[] GetslotTexCoords(int textureSlotCount)
		{
			int totalCount = textureSlotCount * textureSlotCount;
			Vector4[] slotTexCoords = new Vector4[totalCount];
			for (int i = 0; i < totalCount; i++)
			{
				int num = i % textureSlotCount;
				int num2 = i / textureSlotCount;
				float x = ((float)num + 0.001f) / (float)textureSlotCount;
				float y = ((float)num2 + 0.001f) / (float)textureSlotCount;
				float z = ((float)(num + 1) - 0.001f) / (float)textureSlotCount;
				float w = ((float)(num2 + 1) - 0.001f) / (float)textureSlotCount;
				slotTexCoords[i] = new Vector4(x, y, z, w);
			}
			return slotTexCoords;
		}

		// Token: 0x06001F6F RID: 8047 RVA: 0x0011F730 File Offset: 0x0011D930
		public static Block GetBlock(string ModSpace, string TypeFullName)
		{
			ModEntity modEntity;
			if (ModsManager.GetModEntity(ModSpace, out modEntity))
			{
				Block block = modEntity.Blocks.Find((Block p) => p.GetType().Name == TypeFullName);
				if (block != null)
				{
					return block;
				}
			}
			return null;
		}

		// Token: 0x040015F4 RID: 5620
		public static Block[] m_blocks = new Block[1024];

		// Token: 0x040015F5 RID: 5621
		public static FluidBlock[] m_fluidBlocks = new FluidBlock[1024];

		// Token: 0x040015F6 RID: 5622
		public static List<string> m_categories = new List<string>();

		// Token: 0x040015F7 RID: 5623
		public static DrawBlockEnvironmentData m_defaultEnvironmentData = new DrawBlockEnvironmentData();

		// Token: 0x040015F8 RID: 5624
		public static Vector4[] m_slotTexCoords = new Vector4[256];

		// Token: 0x040015F9 RID: 5625
		public static Dictionary<BlocksManager.ImageExtrusionKey, BlockMesh> m_imageExtrusionsCache = new Dictionary<BlocksManager.ImageExtrusionKey, BlockMesh>();

		// Token: 0x040015FA RID: 5626
		public static bool DrawImageExtrusionEnabled = true;

		// Token: 0x02000705 RID: 1797
		public struct ImageExtrusionKey
		{
			// Token: 0x06003131 RID: 12593 RVA: 0x00168BD5 File Offset: 0x00166DD5
			public override int GetHashCode()
			{
				return this.Image.GetHashCode() ^ this.Slot.GetHashCode();
			}

			// Token: 0x06003132 RID: 12594 RVA: 0x00168BF0 File Offset: 0x00166DF0
			public override bool Equals(object obj)
			{
				if (obj != null)
				{
					BlocksManager.ImageExtrusionKey imageExtrusionKey = (BlocksManager.ImageExtrusionKey)obj;
					return imageExtrusionKey.Image == this.Image && imageExtrusionKey.Slot == this.Slot;
				}
				return false;
			}

			// Token: 0x0400238F RID: 9103
			public Image Image;

			// Token: 0x04002390 RID: 9104
			public int Slot;
		}
	}
}
