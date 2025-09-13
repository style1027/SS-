using System;
using System.Collections.Generic;
using Engine;
using Engine.Graphics;

namespace Game
{
	// Token: 0x020000FB RID: 251
	public abstract class SlabBlock : Block, IPaintableBlock
	{
		// Token: 0x0600051B RID: 1307 RVA: 0x0001DB20 File Offset: 0x0001BD20
		public SlabBlock(int coloredTextureSlot, int fullBlockIndex)
		{
			this.m_coloredTextureSlot = coloredTextureSlot;
			this.m_fullBlockIndex = fullBlockIndex;
		}

		// Token: 0x0600051C RID: 1308 RVA: 0x0001DB7C File Offset: 0x0001BD7C
		public override void Initialize()
		{
			Model model = ContentManager.Get<Model>("Models/Slab", null);
			ModelMeshPart meshPart = model.FindMesh("Slab", true).MeshParts[0];
			Matrix boneAbsoluteTransform = BlockMesh.GetBoneAbsoluteTransform(model.FindMesh("Slab", true).ParentBone);
			for (int i = 0; i < 2; i++)
			{
				Matrix matrix = boneAbsoluteTransform * Matrix.CreateTranslation(0.5f, (i == 0) ? 0f : 0.5f, 0.5f);
				this.m_uncoloredBlockMeshes[i] = new BlockMesh();
				this.m_uncoloredBlockMeshes[i].AppendModelMeshPart(meshPart, matrix, false, false, false, false, Color.White);
				this.m_uncoloredBlockMeshes[i].TransformTextureCoordinates(Matrix.CreateTranslation((float)(this.DefaultTextureSlot % 16) / 16f, (float)(this.DefaultTextureSlot / 16) / 16f, 0f), -1);
				this.m_uncoloredBlockMeshes[i].GenerateSidesData();
				this.m_coloredBlockMeshes[i] = new BlockMesh();
				this.m_coloredBlockMeshes[i].AppendModelMeshPart(meshPart, matrix, false, false, false, false, Color.White);
				this.m_coloredBlockMeshes[i].TransformTextureCoordinates(Matrix.CreateTranslation((float)(this.m_coloredTextureSlot % 16) / 16f, (float)(this.m_coloredTextureSlot / 16) / 16f, 0f), -1);
				this.m_coloredBlockMeshes[i].GenerateSidesData();
			}
			this.m_standaloneUncoloredBlockMesh.AppendModelMeshPart(meshPart, boneAbsoluteTransform * Matrix.CreateTranslation(0f, -0.5f, 0f), false, false, false, false, Color.White);
			this.m_standaloneUncoloredBlockMesh.TransformTextureCoordinates(Matrix.CreateTranslation((float)(this.DefaultTextureSlot % 16) / 16f, (float)(this.DefaultTextureSlot / 16) / 16f, 0f), -1);
			this.m_standaloneColoredBlockMesh.AppendModelMeshPart(meshPart, boneAbsoluteTransform * Matrix.CreateTranslation(0f, -0.5f, 0f), false, false, false, false, Color.White);
			this.m_standaloneColoredBlockMesh.TransformTextureCoordinates(Matrix.CreateTranslation((float)(this.m_coloredTextureSlot % 16) / 16f, (float)(this.m_coloredTextureSlot / 16) / 16f, 0f), -1);
			this.m_collisionBoxes[0] = new BoundingBox[]
			{
				new BoundingBox(new Vector3(0f, 0f, 0f), new Vector3(1f, 0.5f, 1f))
			};
			this.m_collisionBoxes[1] = new BoundingBox[]
			{
				new BoundingBox(new Vector3(0f, 0.5f, 0f), new Vector3(1f, 1f, 1f))
			};
			base.Initialize();
		}

		// Token: 0x0600051D RID: 1309 RVA: 0x0001DE36 File Offset: 0x0001C036
		public override bool IsFaceTransparent(SubsystemTerrain subsystemTerrain, int face, int value)
		{
			if (SlabBlock.GetIsTop(Terrain.ExtractData(value)))
			{
				return face != 4;
			}
			return face != 5;
		}

		// Token: 0x0600051E RID: 1310 RVA: 0x0001DE54 File Offset: 0x0001C054
		public override void GenerateTerrainVertices(BlockGeometryGenerator generator, TerrainGeometry geometry, int value, int x, int y, int z)
		{
			int data = Terrain.ExtractData(value);
			int num = (SlabBlock.GetIsTop(data) > false) ? 1 : 0;
			int? color = SlabBlock.GetColor(data);
			if (color != null)
			{
				generator.GenerateShadedMeshVertices(this, x, y, z, this.m_coloredBlockMeshes[num], SubsystemPalette.GetColor(generator, color), null, null, geometry.SubsetOpaque);
				return;
			}
			generator.GenerateShadedMeshVertices(this, x, y, z, this.m_uncoloredBlockMeshes[num], Color.White, null, null, geometry.SubsetOpaque);
		}

		// Token: 0x0600051F RID: 1311 RVA: 0x0001DEDC File Offset: 0x0001C0DC
		public override BlockPlacementData GetPlacementValue(SubsystemTerrain subsystemTerrain, ComponentMiner componentMiner, int value, TerrainRaycastResult raycastResult)
		{
			int num = Terrain.ExtractContents(value);
			int data = Terrain.ExtractData(value);
			int num2 = Terrain.ExtractContents(raycastResult.Value);
			int data2 = Terrain.ExtractData(raycastResult.Value);
			if (num2 == num && ((SlabBlock.GetIsTop(data2) && raycastResult.CellFace.Face == 5) || (!SlabBlock.GetIsTop(data2) && raycastResult.CellFace.Face == 4)))
			{
				int value2 = Terrain.MakeBlockValue(this.m_fullBlockIndex, 0, 0);
				IPaintableBlock paintableBlock = BlocksManager.Blocks[this.m_fullBlockIndex] as IPaintableBlock;
				if (paintableBlock != null)
				{
					int? color = SlabBlock.GetColor(data);
					value2 = paintableBlock.Paint(subsystemTerrain, value2, color);
				}
				CellFace cellFace = raycastResult.CellFace;
				cellFace.Point -= CellFace.FaceToPoint3(cellFace.Face);
				return new BlockPlacementData
				{
					Value = value2,
					CellFace = cellFace
				};
			}
			bool isTop = (raycastResult.CellFace.Face >= 4) ? (raycastResult.CellFace.Face == 5) : (raycastResult.HitPoint(0f).Y - (float)raycastResult.CellFace.Y > 0.5f);
			return new BlockPlacementData
			{
				Value = Terrain.MakeBlockValue(this.BlockIndex, 0, SlabBlock.SetIsTop(data, isTop)),
				CellFace = raycastResult.CellFace
			};
		}

		// Token: 0x06000520 RID: 1312 RVA: 0x0001E048 File Offset: 0x0001C248
		public override BoundingBox[] GetCustomCollisionBoxes(SubsystemTerrain terrain, int value)
		{
			int num = (SlabBlock.GetIsTop(Terrain.ExtractData(value)) > false) ? 1 : 0;
			return this.m_collisionBoxes[num];
		}

		// Token: 0x06000521 RID: 1313 RVA: 0x0001E06C File Offset: 0x0001C26C
		public override void GetDropValues(SubsystemTerrain subsystemTerrain, int oldValue, int newValue, int toolLevel, List<BlockDropValue> dropValues, out bool showDebris)
		{
			if (Terrain.ExtractContents(newValue) != this.m_fullBlockIndex)
			{
				int data = Terrain.ExtractData(oldValue);
				int data2 = SlabBlock.SetColor(0, SlabBlock.GetColor(data));
				int value = Terrain.MakeBlockValue(this.BlockIndex, 0, data2);
				dropValues.Add(new BlockDropValue
				{
					Value = value,
					Count = 1
				});
				showDebris = true;
				return;
			}
			showDebris = false;
		}

		// Token: 0x06000522 RID: 1314 RVA: 0x0001E0D4 File Offset: 0x0001C2D4
		public override BlockDebrisParticleSystem CreateDebrisParticleSystem(SubsystemTerrain subsystemTerrain, Vector3 position, int value, float strength)
		{
			int? color = SlabBlock.GetColor(Terrain.ExtractData(value));
			if (color != null)
			{
				return new BlockDebrisParticleSystem(subsystemTerrain, position, strength, this.DestructionDebrisScale, SubsystemPalette.GetColor(subsystemTerrain, color), this.m_coloredTextureSlot);
			}
			return new BlockDebrisParticleSystem(subsystemTerrain, position, strength, this.DestructionDebrisScale, Color.White, this.GetFaceTextureSlot(0, value));
		}

		// Token: 0x06000523 RID: 1315 RVA: 0x0001E130 File Offset: 0x0001C330
		public override void DrawBlock(PrimitivesRenderer3D primitivesRenderer, int value, Color color, float size, ref Matrix matrix, DrawBlockEnvironmentData environmentData)
		{
			int? color2 = SlabBlock.GetColor(Terrain.ExtractData(value));
			if (color2 != null)
			{
				BlocksManager.DrawMeshBlock(primitivesRenderer, this.m_standaloneColoredBlockMesh, color * SubsystemPalette.GetColor(environmentData, color2), size, ref matrix, environmentData);
				return;
			}
			BlocksManager.DrawMeshBlock(primitivesRenderer, this.m_standaloneUncoloredBlockMesh, color, size, ref matrix, environmentData);
		}

		// Token: 0x06000524 RID: 1316 RVA: 0x0001E188 File Offset: 0x0001C388
		public override string GetDisplayName(SubsystemTerrain subsystemTerrain, int value)
		{
			int? color = SlabBlock.GetColor(Terrain.ExtractData(value));
			return SubsystemPalette.GetName(subsystemTerrain, color, base.GetDisplayName(subsystemTerrain, value));
		}

		// Token: 0x06000525 RID: 1317 RVA: 0x0001E1B0 File Offset: 0x0001C3B0
		public override string GetCategory(int value)
		{
			if (SlabBlock.GetColor(Terrain.ExtractData(value)) == null)
			{
				return base.GetCategory(value);
			}
			return "Painted";
		}

		// Token: 0x06000526 RID: 1318 RVA: 0x0001E1DF File Offset: 0x0001C3DF
		public override IEnumerable<int> GetCreativeValues()
		{
			SlabBlock.<GetCreativeValues>d__18 <GetCreativeValues>d__ = new SlabBlock.<GetCreativeValues>d__18(-2);
			<GetCreativeValues>d__.<>4__this = this;
			return <GetCreativeValues>d__;
		}

		// Token: 0x06000527 RID: 1319 RVA: 0x0001E1EF File Offset: 0x0001C3EF
		public virtual int? GetPaintColor(int value)
		{
			return SlabBlock.GetColor(Terrain.ExtractData(value));
		}

		// Token: 0x06000528 RID: 1320 RVA: 0x0001E1FC File Offset: 0x0001C3FC
		public virtual int Paint(SubsystemTerrain terrain, int value, int? color)
		{
			int data = Terrain.ExtractData(value);
			return Terrain.MakeBlockValue(this.BlockIndex, 0, SlabBlock.SetColor(data, color));
		}

		// Token: 0x06000529 RID: 1321 RVA: 0x0001E223 File Offset: 0x0001C423
		public static bool GetIsTop(int data)
		{
			return (data & 1) != 0;
		}

		// Token: 0x0600052A RID: 1322 RVA: 0x0001E22B File Offset: 0x0001C42B
		public static int SetIsTop(int data, bool isTop)
		{
			return (data & -2) | ((isTop > false) ? 1 : 0);
		}

		// Token: 0x0600052B RID: 1323 RVA: 0x0001E238 File Offset: 0x0001C438
		public static int? GetColor(int data)
		{
			if ((data & 2) != 0)
			{
				return new int?(data >> 2 & 15);
			}
			return null;
		}

		// Token: 0x0600052C RID: 1324 RVA: 0x0001E25F File Offset: 0x0001C45F
		public static int SetColor(int data, int? color)
		{
			if (color != null)
			{
				return (data & -63) | 2 | (color.Value & 15) << 2;
			}
			return data & -63;
		}

		// Token: 0x0400025A RID: 602
		public int m_coloredTextureSlot;

		// Token: 0x0400025B RID: 603
		public int m_fullBlockIndex;

		// Token: 0x0400025C RID: 604
		public BlockMesh m_standaloneColoredBlockMesh = new BlockMesh();

		// Token: 0x0400025D RID: 605
		public BlockMesh m_standaloneUncoloredBlockMesh = new BlockMesh();

		// Token: 0x0400025E RID: 606
		public BlockMesh[] m_coloredBlockMeshes = new BlockMesh[2];

		// Token: 0x0400025F RID: 607
		public BlockMesh[] m_uncoloredBlockMeshes = new BlockMesh[2];

		// Token: 0x04000260 RID: 608
		public BoundingBox[][] m_collisionBoxes = new BoundingBox[2][];
	}
}
