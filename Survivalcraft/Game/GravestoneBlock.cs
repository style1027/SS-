using System;
using System.Collections.Generic;
using System.Globalization;
using Engine;
using Engine.Graphics;

namespace Game
{
	// Token: 0x02000080 RID: 128
	public class GravestoneBlock : Block
	{
		// Token: 0x0600030A RID: 778 RVA: 0x000147D0 File Offset: 0x000129D0
		public override void Initialize()
		{
			Model model = ContentManager.Get<Model>("Models/Graves", null);
			for (int i = 0; i < 16; i++)
			{
				int variant = GravestoneBlock.GetVariant(i);
				float radians = (GravestoneBlock.GetRotation(i) == 0) ? 0f : 1.5707964f;
				string name = "Grave" + (variant % 4 + 1).ToString(CultureInfo.InvariantCulture);
				bool num = variant >= 4;
				Matrix boneAbsoluteTransform = BlockMesh.GetBoneAbsoluteTransform(model.FindMesh(name, true).ParentBone);
				this.m_blockMeshes[i] = new BlockMesh();
				this.m_blockMeshes[i].AppendModelMeshPart(model.FindMesh(name, true).MeshParts[0], boneAbsoluteTransform * Matrix.CreateRotationY(radians) * Matrix.CreateTranslation(0.5f, 0f, 0.5f), false, false, false, false, Color.White);
				this.m_standaloneBlockMeshes[i] = new BlockMesh();
				this.m_standaloneBlockMeshes[i].AppendModelMeshPart(model.FindMesh(name, true).MeshParts[0], boneAbsoluteTransform * Matrix.CreateTranslation(0f, -0.5f, 0f), false, false, false, false, Color.White);
				if (num)
				{
					Matrix boneAbsoluteTransform2 = BlockMesh.GetBoneAbsoluteTransform(model.FindMesh("Plinth", true).ParentBone);
					this.m_blockMeshes[i].AppendModelMeshPart(model.FindMesh("Plinth", true).MeshParts[0], boneAbsoluteTransform2 * Matrix.CreateRotationY(radians) * Matrix.CreateTranslation(0.5f, 0f, 0.5f), false, false, false, false, Color.White);
					this.m_standaloneBlockMeshes[i].AppendModelMeshPart(model.FindMesh("Plinth", true).MeshParts[0], boneAbsoluteTransform2 * Matrix.CreateTranslation(0f, -0.5f, 0f), false, false, false, false, Color.White);
				}
				this.m_collisionBoxes[i] = new BoundingBox[]
				{
					this.m_blockMeshes[i].CalculateBoundingBox()
				};
			}
			base.Initialize();
		}

		// Token: 0x0600030B RID: 779 RVA: 0x000149F8 File Offset: 0x00012BF8
		public override void GenerateTerrainVertices(BlockGeometryGenerator generator, TerrainGeometry geometry, int value, int x, int y, int z)
		{
			int num = Terrain.ExtractData(value);
			if (num < this.m_blockMeshes.Length)
			{
				int num2value = (y > 0) ? generator.Terrain.GetCellValueFast(x, y - 1, z) : 0;
				int num2 = Terrain.ExtractContents(num2value);
				bool num3 = BlocksManager.Blocks[num2].GetBlockDigMethod(num2value) != BlockDigMethod.Shovel;
				bool flag = num2 == 7 || num2 == 4 || num2 == 52;
				int num4 = (int)(MathUtils.Hash((uint)(x + 172 * y + 18271 * z)) & 65535U);
				Matrix value2 = Matrix.Identity;
				if (!num3)
				{
					float radians = 0.2f * ((float)(num4 % 16) / 7.5f - 1f);
					float radians2 = 0.1f * ((float)((num4 >> 4) % 16) / 7.5f - 1f);
					value2 = ((GravestoneBlock.GetRotation(num) != 0) ? (Matrix.CreateTranslation(-0.5f, 0f, -0.5f) * Matrix.CreateRotationZ(radians) * Matrix.CreateRotationY(radians2) * Matrix.CreateTranslation(0.5f, 0f, 0.5f)) : (Matrix.CreateTranslation(-0.5f, 0f, -0.5f) * Matrix.CreateRotationX(radians) * Matrix.CreateRotationY(radians2) * Matrix.CreateTranslation(0.5f, 0f, 0.5f)));
				}
				float f = num3 ? 0f : MathUtils.Sqr((float)((num4 >> 8) % 16) / 15f);
				Color color = (!flag) ? Color.Lerp(Color.White, new Color(255, 233, 199), f) : Color.Lerp(new Color(217, 206, 123), new Color(229, 206, 123), f);
				generator.GenerateMeshVertices(this, x, y, z, this.m_blockMeshes[num], color, new Matrix?(value2), geometry.SubsetOpaque);
			}
		}

		// Token: 0x0600030C RID: 780 RVA: 0x00014BF4 File Offset: 0x00012DF4
		public override void DrawBlock(PrimitivesRenderer3D primitivesRenderer, int value, Color color, float size, ref Matrix matrix, DrawBlockEnvironmentData environmentData)
		{
			int num = Terrain.ExtractData(value);
			if (num < this.m_blockMeshes.Length)
			{
				BlocksManager.DrawMeshBlock(primitivesRenderer, this.m_standaloneBlockMeshes[num], color, size, ref matrix, environmentData);
			}
		}

		// Token: 0x0600030D RID: 781 RVA: 0x00014C28 File Offset: 0x00012E28
		public override BoundingBox[] GetCustomCollisionBoxes(SubsystemTerrain terrain, int value)
		{
			int num = Terrain.ExtractData(value);
			if (num < this.m_collisionBoxes.Length)
			{
				return this.m_collisionBoxes[num];
			}
			return base.GetCustomCollisionBoxes(terrain, value);
		}

		// Token: 0x0600030E RID: 782 RVA: 0x00014C58 File Offset: 0x00012E58
		public override BlockPlacementData GetPlacementValue(SubsystemTerrain subsystemTerrain, ComponentMiner componentMiner, int value, TerrainRaycastResult raycastResult)
		{
			int data = Terrain.ExtractData(value);
			Vector3 forward = Matrix.CreateFromQuaternion(componentMiner.ComponentCreature.ComponentCreatureModel.EyeRotation).Forward;
			float num = MathUtils.Abs(Vector3.Dot(forward, Vector3.UnitX));
			if (MathUtils.Abs(Vector3.Dot(forward, Vector3.UnitZ)) > num)
			{
				return new BlockPlacementData
				{
					Value = Terrain.MakeBlockValue(189, 0, GravestoneBlock.SetRotation(data, 0)),
					CellFace = raycastResult.CellFace
				};
			}
			return new BlockPlacementData
			{
				Value = Terrain.MakeBlockValue(189, 0, GravestoneBlock.SetRotation(data, 1)),
				CellFace = raycastResult.CellFace
			};
		}

		// Token: 0x0600030F RID: 783 RVA: 0x00014D10 File Offset: 0x00012F10
		public override IEnumerable<int> GetCreativeValues()
		{
			return new GravestoneBlock.<GetCreativeValues>d__9(-2);
		}

		// Token: 0x06000310 RID: 784 RVA: 0x00014D1C File Offset: 0x00012F1C
		public override void GetDropValues(SubsystemTerrain subsystemTerrain, int oldValue, int newValue, int toolLevel, List<BlockDropValue> dropValues, out bool showDebris)
		{
			showDebris = true;
			dropValues.Add(new BlockDropValue
			{
				Value = Terrain.MakeBlockValue(189, 0, Terrain.ExtractData(oldValue)),
				Count = 1
			});
		}

		// Token: 0x06000311 RID: 785 RVA: 0x00014D5D File Offset: 0x00012F5D
		public static int GetRotation(int data)
		{
			return (data & 8) >> 3;
		}

		// Token: 0x06000312 RID: 786 RVA: 0x00014D64 File Offset: 0x00012F64
		public static int SetRotation(int data, int rotation)
		{
			return (data & -9) | (rotation << 3 & 8);
		}

		// Token: 0x06000313 RID: 787 RVA: 0x00014D70 File Offset: 0x00012F70
		public static int GetVariant(int data)
		{
			return data & 7;
		}

		// Token: 0x06000314 RID: 788 RVA: 0x00014D75 File Offset: 0x00012F75
		public static int SetVariant(int data, int variant)
		{
			return (data & -8) | (variant & 7);
		}

		// Token: 0x04000176 RID: 374
		public const int Index = 189;

		// Token: 0x04000177 RID: 375
		public BlockMesh[] m_standaloneBlockMeshes = new BlockMesh[16];

		// Token: 0x04000178 RID: 376
		public BlockMesh[] m_blockMeshes = new BlockMesh[16];

		// Token: 0x04000179 RID: 377
		public BoundingBox[][] m_collisionBoxes = new BoundingBox[16][];
	}
}
