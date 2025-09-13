using System;
using System.Collections.Generic;
using System.Linq;
using Engine;
using Engine.Graphics;
using TemplatesDatabase;

namespace Game
{
	// Token: 0x02000064 RID: 100
	public class EggBlock : Block
	{
		// Token: 0x1700000D RID: 13
		// (get) Token: 0x0600022B RID: 555 RVA: 0x0000F703 File Offset: 0x0000D903
		public ReadOnlyList<EggBlock.EggType> EggTypes
		{
			get
			{
				return new ReadOnlyList<EggBlock.EggType>(this.m_eggTypes);
			}
		}

		// Token: 0x0600022C RID: 556 RVA: 0x0000F710 File Offset: 0x0000D910
		public override void Initialize()
		{
			this.m_eggTypes.Clear();
			DatabaseObjectType parameterSetType = DatabaseManager.GameDatabase.ParameterSetType;
			Guid eggParameterSetGuid = new Guid("300ff557-775f-4c7c-a88a-26655369f00b");
			IEnumerable<DatabaseObject> explicitNestingChildren = DatabaseManager.GameDatabase.Database.Root.GetExplicitNestingChildren(parameterSetType, false);
			Func<DatabaseObject, bool> <>9__0;
			Func<DatabaseObject, bool> predicate;
			if ((predicate = <>9__0) == null)
			{
				predicate = (<>9__0 = ((DatabaseObject o) => o.EffectiveInheritanceRoot.Guid == eggParameterSetGuid));
			}
			foreach (DatabaseObject item in explicitNestingChildren.Where(predicate))
			{
				int nestedValue = item.GetNestedValue<int>("EggTypeIndex");
				if (nestedValue >= 0)
				{
					string value = item.GetNestedValue<string>("DisplayName");
					if (value.StartsWith("[") && value.EndsWith("]"))
					{
						string[] lp = value.Substring(1, value.Length - 2).Split(new string[]
						{
							":"
						}, StringSplitOptions.RemoveEmptyEntries);
						value = LanguageControl.GetDatabase("DisplayName", lp[1]);
					}
					if (nestedValue >= this.m_eggTypes.Count)
					{
						this.m_eggTypes.Count = nestedValue + 1;
					}
					this.m_eggTypes[nestedValue] = new EggBlock.EggType
					{
						EggTypeIndex = nestedValue,
						ShowEgg = item.GetNestedValue<bool>("ShowEgg"),
						DisplayName = value,
						TemplateName = item.NestingParent.Name,
						NutritionalValue = item.GetNestedValue<float>("NutritionalValue"),
						Color = item.GetNestedValue<Color>("Color"),
						ScaleUV = item.GetNestedValue<Vector2>("ScaleUV"),
						SwapUV = item.GetNestedValue<bool>("SwapUV"),
						Scale = item.GetNestedValue<float>("Scale"),
						TextureSlot = item.GetNestedValue<int>("TextureSlot")
					};
				}
			}
			Model model = ContentManager.Get<Model>("Models/Egg", null);
			Matrix boneAbsoluteTransform = BlockMesh.GetBoneAbsoluteTransform(model.FindMesh("Egg", true).ParentBone);
			foreach (EggBlock.EggType eggType in this.m_eggTypes)
			{
				if (eggType != null)
				{
					eggType.BlockMesh = new BlockMesh();
					eggType.BlockMesh.AppendModelMeshPart(model.FindMesh("Egg", true).MeshParts[0], boneAbsoluteTransform, false, false, false, false, eggType.Color);
					Matrix identity = Matrix.Identity;
					if (eggType.SwapUV)
					{
						identity.M11 = 0f;
						identity.M12 = 1f;
						identity.M21 = 1f;
						identity.M22 = 0f;
					}
					identity *= Matrix.CreateScale(0.0625f * eggType.ScaleUV.X, 0.0625f * eggType.ScaleUV.Y, 1f);
					identity *= Matrix.CreateTranslation((float)(eggType.TextureSlot % 16) / 16f, (float)(eggType.TextureSlot / 16) / 16f, 0f);
					eggType.BlockMesh.TransformTextureCoordinates(identity, -1);
				}
			}
			base.Initialize();
		}

		// Token: 0x0600022D RID: 557 RVA: 0x0000FA90 File Offset: 0x0000DC90
		public override string GetDisplayName(SubsystemTerrain subsystemTerrain, int value)
		{
			EggBlock.EggType eggType = this.GetEggType(Terrain.ExtractData(value));
			int data = Terrain.ExtractData(value);
			bool isCooked = EggBlock.GetIsCooked(data);
			bool isLaid = EggBlock.GetIsLaid(data);
			if (isCooked)
			{
				return LanguageControl.Get(EggBlock.fName, 1) + eggType.DisplayName;
			}
			if (!isLaid)
			{
				return eggType.DisplayName;
			}
			return LanguageControl.Get(EggBlock.fName, 2) + eggType.DisplayName;
		}

		// Token: 0x0600022E RID: 558 RVA: 0x0000FAF9 File Offset: 0x0000DCF9
		public override string GetCategory(int value)
		{
			return "Spawner Eggs";
		}

		// Token: 0x0600022F RID: 559 RVA: 0x0000FB00 File Offset: 0x0000DD00
		public override string GetDescription(int value)
		{
			EggBlock.EggType eggType = this.GetEggType(Terrain.ExtractData(value));
			string displayName = this.m_eggTypes[eggType.EggTypeIndex].DisplayName;
			return LanguageControl.Get(EggBlock.fName, 3) + displayName.Substring(0, displayName.Length - 1);
		}

		// Token: 0x06000230 RID: 560 RVA: 0x0000FB50 File Offset: 0x0000DD50
		public override float GetNutritionalValue(int value)
		{
			EggBlock.EggType eggType = this.GetEggType(Terrain.ExtractData(value));
			if (!EggBlock.GetIsCooked(Terrain.ExtractData(value)))
			{
				return eggType.NutritionalValue;
			}
			return 1.5f * eggType.NutritionalValue;
		}

		// Token: 0x06000231 RID: 561 RVA: 0x0000FB8A File Offset: 0x0000DD8A
		public override float GetSicknessProbability(int value)
		{
			if (!EggBlock.GetIsCooked(Terrain.ExtractData(value)))
			{
				return this.DefaultSicknessProbability;
			}
			return 0f;
		}

		// Token: 0x06000232 RID: 562 RVA: 0x0000FBA5 File Offset: 0x0000DDA5
		public override int GetRotPeriod(int value)
		{
			if (this.GetNutritionalValue(value) > 0f)
			{
				return base.GetRotPeriod(value);
			}
			return 0;
		}

		// Token: 0x06000233 RID: 563 RVA: 0x0000FBBE File Offset: 0x0000DDBE
		public override int GetDamage(int value)
		{
			return Terrain.ExtractData(value) >> 16 & 1;
		}

		// Token: 0x06000234 RID: 564 RVA: 0x0000FBCC File Offset: 0x0000DDCC
		public override int SetDamage(int value, int damage)
		{
			int num = Terrain.ExtractData(value);
			num = ((num & -65537) | (damage & 1) << 16);
			return Terrain.ReplaceData(value, num);
		}

		// Token: 0x06000235 RID: 565 RVA: 0x0000FBF6 File Offset: 0x0000DDF6
		public override int GetDamageDestructionValue(int value)
		{
			return 246;
		}

		// Token: 0x06000236 RID: 566 RVA: 0x0000FBFD File Offset: 0x0000DDFD
		public override IEnumerable<int> GetCreativeValues()
		{
			EggBlock.<GetCreativeValues>d__16 <GetCreativeValues>d__ = new EggBlock.<GetCreativeValues>d__16(-2);
			<GetCreativeValues>d__.<>4__this = this;
			return <GetCreativeValues>d__;
		}

		// Token: 0x06000237 RID: 567 RVA: 0x0000FC0D File Offset: 0x0000DE0D
		public override IEnumerable<CraftingRecipe> GetProceduralCraftingRecipes()
		{
			EggBlock.<GetProceduralCraftingRecipes>d__17 <GetProceduralCraftingRecipes>d__ = new EggBlock.<GetProceduralCraftingRecipes>d__17(-2);
			<GetProceduralCraftingRecipes>d__.<>4__this = this;
			return <GetProceduralCraftingRecipes>d__;
		}

		// Token: 0x06000238 RID: 568 RVA: 0x0000FC1D File Offset: 0x0000DE1D
		public override void GenerateTerrainVertices(BlockGeometryGenerator generator, TerrainGeometry geometry, int value, int x, int y, int z)
		{
		}

		// Token: 0x06000239 RID: 569 RVA: 0x0000FC20 File Offset: 0x0000DE20
		public override void DrawBlock(PrimitivesRenderer3D primitivesRenderer, int value, Color color, float size, ref Matrix matrix, DrawBlockEnvironmentData environmentData)
		{
			int data = Terrain.ExtractData(value);
			EggBlock.EggType eggType = this.GetEggType(data);
			BlocksManager.DrawMeshBlock(primitivesRenderer, eggType.BlockMesh, color, eggType.Scale * size, ref matrix, environmentData);
		}

		// Token: 0x0600023A RID: 570 RVA: 0x0000FC58 File Offset: 0x0000DE58
		public EggBlock.EggType GetEggType(int data)
		{
			int index = data >> 4 & 4095;
			return this.m_eggTypes[index];
		}

		// Token: 0x0600023B RID: 571 RVA: 0x0000FC7C File Offset: 0x0000DE7C
		public EggBlock.EggType GetEggTypeByCreatureTemplateName(string templateName)
		{
			return this.m_eggTypes.FirstOrDefault((EggBlock.EggType e) => e.TemplateName == templateName);
		}

		// Token: 0x0600023C RID: 572 RVA: 0x0000FCAD File Offset: 0x0000DEAD
		public static bool GetIsCooked(int data)
		{
			return (data & 1) != 0;
		}

		// Token: 0x0600023D RID: 573 RVA: 0x0000FCB5 File Offset: 0x0000DEB5
		public static int SetIsCooked(int data, bool isCooked)
		{
			if (!isCooked)
			{
				return data & -2;
			}
			return data | 1;
		}

		// Token: 0x0600023E RID: 574 RVA: 0x0000FCC2 File Offset: 0x0000DEC2
		public static bool GetIsLaid(int data)
		{
			return (data & 2) != 0;
		}

		// Token: 0x0600023F RID: 575 RVA: 0x0000FCCA File Offset: 0x0000DECA
		public static int SetIsLaid(int data, bool isLaid)
		{
			if (!isLaid)
			{
				return data & -3;
			}
			return data | 2;
		}

		// Token: 0x06000240 RID: 576 RVA: 0x0000FCD7 File Offset: 0x0000DED7
		public static int SetEggType(int data, int eggTypeIndex)
		{
			data &= -65521;
			data |= (eggTypeIndex & 4095) << 4;
			return data;
		}

		// Token: 0x04000129 RID: 297
		public new static string fName = "EggBlock";

		// Token: 0x0400012A RID: 298
		public const int Index = 118;

		// Token: 0x0400012B RID: 299
		public DynamicArray<EggBlock.EggType> m_eggTypes = new DynamicArray<EggBlock.EggType>();

		// Token: 0x020004E9 RID: 1257
		public class EggType
		{
			// Token: 0x04001C72 RID: 7282
			public int EggTypeIndex;

			// Token: 0x04001C73 RID: 7283
			public bool ShowEgg;

			// Token: 0x04001C74 RID: 7284
			public string DisplayName;

			// Token: 0x04001C75 RID: 7285
			public string TemplateName;

			// Token: 0x04001C76 RID: 7286
			public float NutritionalValue;

			// Token: 0x04001C77 RID: 7287
			public int TextureSlot;

			// Token: 0x04001C78 RID: 7288
			public Color Color;

			// Token: 0x04001C79 RID: 7289
			public Vector2 ScaleUV;

			// Token: 0x04001C7A RID: 7290
			public bool SwapUV;

			// Token: 0x04001C7B RID: 7291
			public float Scale;

			// Token: 0x04001C7C RID: 7292
			public BlockMesh BlockMesh;
		}
	}
}
