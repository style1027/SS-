using System;
using System.Collections.Generic;
using Engine;
using Engine.Graphics;

namespace Game
{
	// Token: 0x02000019 RID: 25
	public abstract class BasePumpkinBlock : Block
	{
		// Token: 0x060000F3 RID: 243 RVA: 0x0000A595 File Offset: 0x00008795
		public BasePumpkinBlock(bool isRotten)
		{
			this.m_isRotten = isRotten;
		}

		// Token: 0x060000F4 RID: 244 RVA: 0x0000A5C8 File Offset: 0x000087C8
		public override void Initialize()
		{
			Model model = ContentManager.Get<Model>("Models/Pumpkins", null);
			Matrix boneAbsoluteTransform = BlockMesh.GetBoneAbsoluteTransform(model.FindMesh("Pumpkin", true).ParentBone);
			for (int i = 0; i < 8; i++)
			{
				float num = MathUtils.Lerp(0.2f, 1f, (float)i / 7f);
				float num2 = MathUtils.Min(0.3f * num, 0.7f * (1f - num));
				Color color;
				if (this.m_isRotten)
				{
					color = Color.White;
				}
				else
				{
					color = Color.Lerp(new Color(0, 128, 128), new Color(80, 255, 255), (float)i / 7f);
					if (i == 7)
					{
						color.R = byte.MaxValue;
					}
				}
				this.m_blockMeshesBySize[i] = new BlockMesh();
				if (i >= 1)
				{
					this.m_blockMeshesBySize[i].AppendModelMeshPart(model.FindMesh("Pumpkin", true).MeshParts[0], boneAbsoluteTransform * Matrix.CreateScale(num) * Matrix.CreateTranslation(0.5f + num2, 0f, 0.5f + num2), false, false, false, false, color);
				}
				if (this.m_isRotten)
				{
					this.m_blockMeshesBySize[i].TransformTextureCoordinates(Matrix.CreateTranslation(-0.375f, 0.25f, 0f), -1);
				}
				this.m_standaloneBlockMeshesBySize[i] = new BlockMesh();
				this.m_standaloneBlockMeshesBySize[i].AppendModelMeshPart(model.FindMesh("Pumpkin", true).MeshParts[0], boneAbsoluteTransform * Matrix.CreateScale(num) * Matrix.CreateTranslation(0f, -0.23f, 0f), false, false, false, false, color);
				if (this.m_isRotten)
				{
					this.m_standaloneBlockMeshesBySize[i].TransformTextureCoordinates(Matrix.CreateTranslation(-0.375f, 0.25f, 0f), -1);
				}
			}
			for (int j = 0; j < 8; j++)
			{
				BoundingBox boundingBox = (this.m_blockMeshesBySize[j].Vertices.Count > 0) ? this.m_blockMeshesBySize[j].CalculateBoundingBox() : new BoundingBox(new Vector3(0.5f, 0f, 0.5f), new Vector3(0.5f, 0f, 0.5f));
				float num3 = boundingBox.Max.X - boundingBox.Min.X;
				if (num3 < 0.8f)
				{
					float num4 = (0.8f - num3) / 2f;
					Vector3 min = boundingBox.Min;
					Vector3 max = boundingBox.Max;
					min.X -= num4;
					min.Z -= num4;
					max.X += num4;
					max.Y = 0.4f;
					max.Z += num4;
					boundingBox.Min = min;
					boundingBox.Max = max;
				}
				this.m_collisionBoxesBySize[j] = new BoundingBox[]
				{
					boundingBox
				};
			}
			base.Initialize();
		}

		// Token: 0x060000F5 RID: 245 RVA: 0x0000A8D0 File Offset: 0x00008AD0
		public override BoundingBox[] GetCustomCollisionBoxes(SubsystemTerrain terrain, int value)
		{
			int size = BasePumpkinBlock.GetSize(Terrain.ExtractData(value));
			return this.m_collisionBoxesBySize[size];
		}

		// Token: 0x060000F6 RID: 246 RVA: 0x0000A8F4 File Offset: 0x00008AF4
		public override void GenerateTerrainVertices(BlockGeometryGenerator generator, TerrainGeometry geometry, int value, int x, int y, int z)
		{
			int data = Terrain.ExtractData(value);
			int size = BasePumpkinBlock.GetSize(data);
			bool isDead = BasePumpkinBlock.GetIsDead(data);
			if (size >= 1)
			{
				generator.GenerateMeshVertices(this, x, y, z, this.m_blockMeshesBySize[size], Color.White, null, geometry.SubsetOpaque);
			}
			if (size == 0)
			{
				generator.GenerateCrossfaceVertices(this, value, x, y, z, new Color(160, 160, 160), 11, geometry.SubsetAlphaTest);
				return;
			}
			if (size < 7 && !isDead)
			{
				generator.GenerateCrossfaceVertices(this, value, x, y, z, Color.White, 28, geometry.SubsetAlphaTest);
			}
		}

		// Token: 0x060000F7 RID: 247 RVA: 0x0000A994 File Offset: 0x00008B94
		public override void DrawBlock(PrimitivesRenderer3D primitivesRenderer, int value, Color color, float size, ref Matrix matrix, DrawBlockEnvironmentData environmentData)
		{
			int size2 = BasePumpkinBlock.GetSize(Terrain.ExtractData(value));
			BlocksManager.DrawMeshBlock(primitivesRenderer, this.m_standaloneBlockMeshesBySize[size2], color, 2f * size, ref matrix, environmentData);
		}

		// Token: 0x060000F8 RID: 248 RVA: 0x0000A9C8 File Offset: 0x00008BC8
		public override int GetShadowStrength(int value)
		{
			return BasePumpkinBlock.GetSize(Terrain.ExtractData(value));
		}

		// Token: 0x060000F9 RID: 249 RVA: 0x0000A9D5 File Offset: 0x00008BD5
		public override float GetNutritionalValue(int value)
		{
			if (BasePumpkinBlock.GetSize(Terrain.ExtractData(value)) != 7)
			{
				return 0f;
			}
			return base.GetNutritionalValue(value);
		}

		// Token: 0x060000FA RID: 250 RVA: 0x0000A9F4 File Offset: 0x00008BF4
		public override void GetDropValues(SubsystemTerrain subsystemTerrain, int oldValue, int newValue, int toolLevel, List<BlockDropValue> dropValues, out bool showDebris)
		{
			int size = BasePumpkinBlock.GetSize(Terrain.ExtractData(oldValue));
			if (size >= 1)
			{
				int value = this.SetDamage(Terrain.MakeBlockValue(this.BlockIndex, 0, BasePumpkinBlock.SetSize(BasePumpkinBlock.SetIsDead(0, true), size)), this.GetDamage(oldValue));
				dropValues.Add(new BlockDropValue
				{
					Value = value,
					Count = 1
				});
			}
			showDebris = true;
		}

		// Token: 0x060000FB RID: 251 RVA: 0x0000AA5C File Offset: 0x00008C5C
		public override BlockDebrisParticleSystem CreateDebrisParticleSystem(SubsystemTerrain subsystemTerrain, Vector3 position, int value, float strength)
		{
			int size = BasePumpkinBlock.GetSize(Terrain.ExtractData(value));
			float num = MathUtils.Lerp(0.2f, 1f, (float)size / 7f);
			Color color = (size == 7) ? Color.White : new Color(0, 128, 128);
			return new BlockDebrisParticleSystem(subsystemTerrain, position, 1.5f * strength, this.DestructionDebrisScale * num, color, this.DefaultTextureSlot);
		}

		// Token: 0x060000FC RID: 252 RVA: 0x0000AAC8 File Offset: 0x00008CC8
		public override string GetDisplayName(SubsystemTerrain subsystemTerrain, int value)
		{
			int size = BasePumpkinBlock.GetSize(Terrain.ExtractData(value));
			if (this.m_isRotten)
			{
				if (size >= 7)
				{
					return string.Format(LanguageControl.Get("BasePumpkinBlock", 2), LanguageControl.Get("BasePumpkinBlock", 4));
				}
				return string.Format(LanguageControl.Get("BasePumpkinBlock", 3), LanguageControl.Get("BasePumpkinBlock", 4), LanguageControl.Get("BasePumpkinBlock", 5));
			}
			else
			{
				if (size >= 7)
				{
					return LanguageControl.Get("BasePumpkinBlock", 1);
				}
				return string.Format(LanguageControl.Get("BasePumpkinBlock", 2), LanguageControl.Get("BasePumpkinBlock", 5));
			}
		}

		// Token: 0x060000FD RID: 253 RVA: 0x0000AB5B File Offset: 0x00008D5B
		public override IEnumerable<int> GetCreativeValues()
		{
			BasePumpkinBlock.<GetCreativeValues>d__14 <GetCreativeValues>d__ = new BasePumpkinBlock.<GetCreativeValues>d__14(-2);
			<GetCreativeValues>d__.<>4__this = this;
			return <GetCreativeValues>d__;
		}

		// Token: 0x060000FE RID: 254 RVA: 0x0000AB6B File Offset: 0x00008D6B
		public static int GetSize(int data)
		{
			return 7 - (data & 7);
		}

		// Token: 0x060000FF RID: 255 RVA: 0x0000AB72 File Offset: 0x00008D72
		public static int SetSize(int data, int size)
		{
			return (data & -8) | 7 - (size & 7);
		}

		// Token: 0x06000100 RID: 256 RVA: 0x0000AB7E File Offset: 0x00008D7E
		public static bool GetIsDead(int data)
		{
			return (data & 8) != 0;
		}

		// Token: 0x06000101 RID: 257 RVA: 0x0000AB86 File Offset: 0x00008D86
		public static int SetIsDead(int data, bool isDead)
		{
			if (!isDead)
			{
				return data & -9;
			}
			return data | 8;
		}

		// Token: 0x06000102 RID: 258 RVA: 0x0000AB93 File Offset: 0x00008D93
		public override int GetDamage(int value)
		{
			return (Terrain.ExtractData(value) & 16) >> 4;
		}

		// Token: 0x06000103 RID: 259 RVA: 0x0000ABA0 File Offset: 0x00008DA0
		public override int SetDamage(int value, int damage)
		{
			int num = Terrain.ExtractData(value);
			return Terrain.ReplaceData(value, (num & -17) | (damage & 1) << 4);
		}

		// Token: 0x06000104 RID: 260 RVA: 0x0000ABC4 File Offset: 0x00008DC4
		public override int GetDamageDestructionValue(int value)
		{
			if (this.m_isRotten)
			{
				return 0;
			}
			int data = Terrain.ExtractData(value);
			return this.SetDamage(Terrain.MakeBlockValue(244, 0, data), 0);
		}

		// Token: 0x06000105 RID: 261 RVA: 0x0000ABF5 File Offset: 0x00008DF5
		public override int GetRotPeriod(int value)
		{
			if (!BasePumpkinBlock.GetIsDead(Terrain.ExtractData(value)))
			{
				return 0;
			}
			return this.DefaultRotPeriod;
		}

		// Token: 0x0400009B RID: 155
		public BlockMesh[] m_blockMeshesBySize = new BlockMesh[8];

		// Token: 0x0400009C RID: 156
		public BlockMesh[] m_standaloneBlockMeshesBySize = new BlockMesh[8];

		// Token: 0x0400009D RID: 157
		public BoundingBox[][] m_collisionBoxesBySize = new BoundingBox[8][];

		// Token: 0x0400009E RID: 158
		public bool m_isRotten;
	}
}
