using System;
using System.Reflection;
using Engine;

namespace Game
{
	// Token: 0x02000071 RID: 113
	public abstract class FluidBlock : CubeBlock
	{
		// Token: 0x060002A3 RID: 675 RVA: 0x000125E8 File Offset: 0x000107E8
		public FluidBlock(int maxLevel)
		{
			this.MaxLevel = maxLevel;
			for (int i = 0; i < 16; i++)
			{
				float num = 0.875f * MathUtils.Saturate(1f - (float)i / (float)this.MaxLevel);
				this.m_heightByLevel[i] = num;
				this.m_boundingBoxesByLevel[i] = new BoundingBox[]
				{
					new BoundingBox(new Vector3(0f, 0f, 0f), new Vector3(1f, num, 1f))
				};
			}
		}

		// Token: 0x060002A4 RID: 676 RVA: 0x0001268C File Offset: 0x0001088C
		public override void Initialize()
		{
			base.Initialize();
			TypeInfo typeInfo = null;
			TypeInfo typeInfo2 = base.GetType().GetTypeInfo();
			while (typeInfo2 != null)
			{
				if (typeInfo2.BaseType == typeof(FluidBlock))
				{
					typeInfo = typeInfo2;
					break;
				}
				typeInfo2 = typeInfo2.BaseType.GetTypeInfo();
			}
			if (typeInfo == null)
			{
				throw new InvalidOperationException("Fluid type not found.");
			}
			this.m_theSameFluidsByIndex = new bool[BlocksManager.Blocks.Length];
			for (int i = 0; i < BlocksManager.Blocks.Length; i++)
			{
				Block block = BlocksManager.Blocks[i];
				this.m_theSameFluidsByIndex[i] = (block.GetType().GetTypeInfo() == typeInfo || block.GetType().GetTypeInfo().IsSubclassOf(typeInfo.AsType()));
			}
		}

		// Token: 0x060002A5 RID: 677 RVA: 0x00012753 File Offset: 0x00010953
		public override BoundingBox[] GetCustomCollisionBoxes(SubsystemTerrain terrain, int value)
		{
			return this.m_boundingBoxesByLevel[FluidBlock.GetLevel(Terrain.ExtractData(value))];
		}

		// Token: 0x060002A6 RID: 678 RVA: 0x00012767 File Offset: 0x00010967
		public bool IsTheSameFluid(int contents)
		{
			return this.m_theSameFluidsByIndex[contents];
		}

		// Token: 0x060002A7 RID: 679 RVA: 0x00012771 File Offset: 0x00010971
		public float GetLevelHeight(int level)
		{
			return this.m_heightByLevel[level];
		}

		// Token: 0x060002A8 RID: 680 RVA: 0x0001277C File Offset: 0x0001097C
		public void GenerateFluidTerrainVertices(BlockGeometryGenerator generator, int value, int x, int y, int z, Color sideColor, Color topColor, TerrainGeometrySubset[] subset)
		{
			int data = Terrain.ExtractData(value);
			if (FluidBlock.GetIsTop(data))
			{
				Terrain terrain = generator.Terrain;
				int cellValueFast = terrain.GetCellValueFast(x - 1, y, z - 1);
				int cellValueFast2 = terrain.GetCellValueFast(x, y, z - 1);
				int cellValueFast3 = terrain.GetCellValueFast(x + 1, y, z - 1);
				int cellValueFast4 = terrain.GetCellValueFast(x - 1, y, z);
				int cellValueFast5 = terrain.GetCellValueFast(x + 1, y, z);
				int cellValueFast6 = terrain.GetCellValueFast(x - 1, y, z + 1);
				int cellValueFast7 = terrain.GetCellValueFast(x, y, z + 1);
				int cellValueFast8 = terrain.GetCellValueFast(x + 1, y, z + 1);
				float h = this.CalculateNeighborHeight(cellValueFast);
				float num = this.CalculateNeighborHeight(cellValueFast2);
				float h2 = this.CalculateNeighborHeight(cellValueFast3);
				float num2 = this.CalculateNeighborHeight(cellValueFast4);
				float num3 = this.CalculateNeighborHeight(cellValueFast5);
				float h3 = this.CalculateNeighborHeight(cellValueFast6);
				float num4 = this.CalculateNeighborHeight(cellValueFast7);
				float h4 = this.CalculateNeighborHeight(cellValueFast8);
				float levelHeight = this.GetLevelHeight(FluidBlock.GetLevel(data));
				float height = FluidBlock.CalculateFluidVertexHeight(h, num, num2, levelHeight);
				float height2 = FluidBlock.CalculateFluidVertexHeight(num, h2, levelHeight, num3);
				float height3 = FluidBlock.CalculateFluidVertexHeight(levelHeight, num3, num4, h4);
				float height4 = FluidBlock.CalculateFluidVertexHeight(num2, levelHeight, h3, num4);
				float x2 = FluidBlock.ZeroSubst(num3, levelHeight) - FluidBlock.ZeroSubst(num2, levelHeight);
				float x3 = FluidBlock.ZeroSubst(num4, levelHeight) - FluidBlock.ZeroSubst(num, levelHeight);
				int overrideTopTextureSlot = this.DefaultTextureSlot - (int)MathUtils.Sign(x2) - 16 * (int)MathUtils.Sign(x3);
				generator.GenerateCubeVertices(this, value, x, y, z, height, height2, height3, height4, sideColor, topColor, topColor, topColor, topColor, overrideTopTextureSlot, subset);
				return;
			}
			generator.GenerateCubeVertices(this, value, x, y, z, sideColor, subset);
		}

		// Token: 0x060002A9 RID: 681 RVA: 0x00012934 File Offset: 0x00010B34
		public static float ZeroSubst(float v, float subst)
		{
			if (v != 0f)
			{
				return v;
			}
			return subst;
		}

		// Token: 0x060002AA RID: 682 RVA: 0x00012944 File Offset: 0x00010B44
		public static float CalculateFluidVertexHeight(float h1, float h2, float h3, float h4)
		{
			float num = MathUtils.Max(h1, h2, h3, h4);
			if (num >= 1f)
			{
				return 1f;
			}
			if (h1 == 0.01f || h2 == 0.01f || h3 == 0.01f || h4 == 0.01f)
			{
				return 0f;
			}
			return num;
		}

		// Token: 0x060002AB RID: 683 RVA: 0x00012990 File Offset: 0x00010B90
		public override BlockPlacementData GetPlacementValue(SubsystemTerrain subsystemTerrain, ComponentMiner componentMiner, int value, TerrainRaycastResult raycastResult)
		{
			return new BlockPlacementData
			{
				Value = Terrain.ReplaceData(Terrain.ReplaceContents(0, this.BlockIndex), 0),
				CellFace = raycastResult.CellFace
			};
		}

		// Token: 0x060002AC RID: 684 RVA: 0x000129CD File Offset: 0x00010BCD
		public override int GetFaceTextureSlot(int face, int value)
		{
			if (face >= 4)
			{
				return this.DefaultTextureSlot;
			}
			return this.DefaultTextureSlot + 16;
		}

		// Token: 0x060002AD RID: 685 RVA: 0x000129E4 File Offset: 0x00010BE4
		public override bool ShouldGenerateFace(SubsystemTerrain subsystemTerrain, int face, int value, int neighborValue, int x, int y, int z)
		{
			int contents = Terrain.ExtractContents(neighborValue);
			return !this.IsTheSameFluid(contents) && base.ShouldGenerateFace(subsystemTerrain, face, value, neighborValue, x, y, z);
		}

		// Token: 0x060002AE RID: 686 RVA: 0x00012A18 File Offset: 0x00010C18
		public override bool ShouldGenerateFace(SubsystemTerrain subsystemTerrain, int face, int value, int neighborValue)
		{
			int contents = Terrain.ExtractContents(neighborValue);
			return !this.IsTheSameFluid(contents) && base.ShouldGenerateFace(subsystemTerrain, face, value, neighborValue);
		}

		// Token: 0x060002AF RID: 687 RVA: 0x00012A44 File Offset: 0x00010C44
		public float CalculateNeighborHeight(int value)
		{
			int num = Terrain.ExtractContents(value);
			if (this.IsTheSameFluid(num))
			{
				int data = Terrain.ExtractData(value);
				if (FluidBlock.GetIsTop(data))
				{
					return this.GetLevelHeight(FluidBlock.GetLevel(data));
				}
				return 1f;
			}
			else
			{
				if (num == 0)
				{
					return 0.01f;
				}
				return 0f;
			}
		}

		// Token: 0x060002B0 RID: 688 RVA: 0x00012A91 File Offset: 0x00010C91
		public override bool IsHeatBlocker(int value)
		{
			return true;
		}

		// Token: 0x060002B1 RID: 689 RVA: 0x00012A94 File Offset: 0x00010C94
		public static int GetLevel(int data)
		{
			return data & 15;
		}

		// Token: 0x060002B2 RID: 690 RVA: 0x00012A9A File Offset: 0x00010C9A
		public static int SetLevel(int data, int level)
		{
			return (data & -16) | (level & 15);
		}

		// Token: 0x060002B3 RID: 691 RVA: 0x00012AA5 File Offset: 0x00010CA5
		public static bool GetIsTop(int data)
		{
			return (data & 16) != 0;
		}

		// Token: 0x060002B4 RID: 692 RVA: 0x00012AAE File Offset: 0x00010CAE
		public static int SetIsTop(int data, bool isTop)
		{
			if (!isTop)
			{
				return data & -17;
			}
			return data | 16;
		}

		// Token: 0x04000153 RID: 339
		public float[] m_heightByLevel = new float[16];

		// Token: 0x04000154 RID: 340
		public BoundingBox[][] m_boundingBoxesByLevel = new BoundingBox[16][];

		// Token: 0x04000155 RID: 341
		public bool[] m_theSameFluidsByIndex;

		// Token: 0x04000156 RID: 342
		public int MaxLevel;
	}
}
