using System;
using System.Collections.Generic;
using Engine;
using Engine.Graphics;

namespace Game
{
	// Token: 0x02000276 RID: 630
	public abstract class Block
	{
		// Token: 0x0600168A RID: 5770 RVA: 0x000D447F File Offset: 0x000D267F
		public virtual Vector3 GetFirstPersonOffset(int value)
		{
			return this.FirstPersonOffset;
		}

		// Token: 0x0600168B RID: 5771 RVA: 0x000D4487 File Offset: 0x000D2687
		public virtual Vector3 GetFirstPersonRotation(int value)
		{
			return this.FirstPersonRotation;
		}

		// Token: 0x0600168C RID: 5772 RVA: 0x000D448F File Offset: 0x000D268F
		public virtual float GetInHandScale(int value)
		{
			return this.InHandScale;
		}

		// Token: 0x0600168D RID: 5773 RVA: 0x000D4497 File Offset: 0x000D2697
		public virtual Vector3 GetInHandOffset(int value)
		{
			return this.InHandOffset;
		}

		// Token: 0x0600168E RID: 5774 RVA: 0x000D449F File Offset: 0x000D269F
		public virtual Vector3 GetInHandRotation(int value)
		{
			return this.InHandRotation;
		}

		// Token: 0x0600168F RID: 5775 RVA: 0x000D44A7 File Offset: 0x000D26A7
		public virtual float GetDensity(int value)
		{
			return this.Density;
		}

		// Token: 0x06001690 RID: 5776 RVA: 0x000D44AF File Offset: 0x000D26AF
		public virtual float GetFirstPersonScale(int value)
		{
			return this.FirstPersonScale;
		}

		// Token: 0x06001691 RID: 5777 RVA: 0x000D44B7 File Offset: 0x000D26B7
		public virtual void Initialize()
		{
			if (this.Durability < -1 || this.Durability > 65535)
			{
				throw new InvalidOperationException(string.Format(LanguageControl.Get(Block.fName, 1), this.DefaultDisplayName));
			}
		}

		// Token: 0x06001692 RID: 5778 RVA: 0x000D44EC File Offset: 0x000D26EC
		public virtual TerrainVertex SetDiggingCrackingTextureTransform(TerrainVertex vertex)
		{
			byte b = (vertex.Color.R + vertex.Color.G + vertex.Color.B) / 3;
			vertex.Tx = (short)((float)vertex.Tx * 16f);
			vertex.Ty = (short)((float)vertex.Ty * 16f);
			vertex.Color = new Color(b, b, b, 128);
			return vertex;
		}

		// Token: 0x06001693 RID: 5779 RVA: 0x000D4564 File Offset: 0x000D2764
		public virtual Texture2D GetDiggingCrackingTexture(ComponentMiner miner, float digProgress, int value, Texture2D[] defaultCrackTextures)
		{
			int num2 = MathUtils.Clamp((int)(digProgress * 8f), 0, 7);
			return defaultCrackTextures[num2];
		}

		// Token: 0x06001694 RID: 5780 RVA: 0x000D4585 File Offset: 0x000D2785
		public virtual bool GetIsDiggingTransparent(int value)
		{
			return this.IsDiggingTransparent;
		}

		// Token: 0x06001695 RID: 5781 RVA: 0x000D458D File Offset: 0x000D278D
		public virtual float GetObjectShadowStrength(int value)
		{
			return this.ObjectShadowStrength;
		}

		// Token: 0x06001696 RID: 5782 RVA: 0x000D4595 File Offset: 0x000D2795
		public virtual float GetFuelHeatLevel(int value)
		{
			return this.FuelHeatLevel;
		}

		// Token: 0x06001697 RID: 5783 RVA: 0x000D459D File Offset: 0x000D279D
		public virtual float GetExplosionResilience(int value)
		{
			return this.ExplosionResilience;
		}

		// Token: 0x06001698 RID: 5784 RVA: 0x000D45A5 File Offset: 0x000D27A5
		public virtual float GetExplosionPressure(int value)
		{
			return this.DefaultExplosionPressure;
		}

		// Token: 0x06001699 RID: 5785 RVA: 0x000D45AD File Offset: 0x000D27AD
		public virtual int GetMaxStacking(int value)
		{
			return this.MaxStacking;
		}

		// Token: 0x0600169A RID: 5786 RVA: 0x000D45B5 File Offset: 0x000D27B5
		public virtual float GetFuelFireDuration(int value)
		{
			return this.FuelFireDuration;
		}

		// Token: 0x0600169B RID: 5787 RVA: 0x000D45BD File Offset: 0x000D27BD
		public virtual float GetProjectileResilience(int value)
		{
			return this.ProjectileResilience;
		}

		// Token: 0x0600169C RID: 5788 RVA: 0x000D45C5 File Offset: 0x000D27C5
		public virtual float GetFireDuration(int value)
		{
			return this.FireDuration;
		}

		// Token: 0x0600169D RID: 5789 RVA: 0x000D45CD File Offset: 0x000D27CD
		public virtual float GetProjectileStickProbability(int value)
		{
			return this.ProjectileStickProbability;
		}

		// Token: 0x0600169E RID: 5790 RVA: 0x000D45D5 File Offset: 0x000D27D5
		public virtual bool MatchCrafingId(string CraftId)
		{
			return CraftId == this.CraftingId;
		}

		// Token: 0x0600169F RID: 5791 RVA: 0x000D45E3 File Offset: 0x000D27E3
		public virtual int GetPlayerLevelRequired(int value)
		{
			return this.PlayerLevelRequired;
		}

		// Token: 0x060016A0 RID: 5792 RVA: 0x000D45EB File Offset: 0x000D27EB
		public virtual bool HasCollisionBehavior_(int value)
		{
			return this.HasCollisionBehavior;
		}

		// Token: 0x060016A1 RID: 5793 RVA: 0x000D45F4 File Offset: 0x000D27F4
		public virtual string GetDisplayName(SubsystemTerrain subsystemTerrain, int value)
		{
			int data = Terrain.ExtractData(value);
			string bn = string.Format("{0}:{1}", base.GetType().Name, data);
			string result;
			if (LanguageControl.TryGetBlock(bn, "DisplayName", out result))
			{
				return result;
			}
			return this.DefaultDisplayName;
		}

		// Token: 0x060016A2 RID: 5794 RVA: 0x000D463B File Offset: 0x000D283B
		public virtual int GetTextureSlotCount(int value)
		{
			return 16;
		}

		// Token: 0x060016A3 RID: 5795 RVA: 0x000D463F File Offset: 0x000D283F
		public virtual bool IsEditable_(int value)
		{
			return this.IsEditable;
		}

		// Token: 0x060016A4 RID: 5796 RVA: 0x000D4647 File Offset: 0x000D2847
		public virtual bool IsAimable_(int value)
		{
			return this.IsAimable;
		}

		// Token: 0x060016A5 RID: 5797 RVA: 0x000D464F File Offset: 0x000D284F
		public virtual bool Eat(int value)
		{
			return false;
		}

		// Token: 0x060016A6 RID: 5798 RVA: 0x000D4652 File Offset: 0x000D2852
		public virtual bool CanWear(int value)
		{
			return false;
		}

		// Token: 0x060016A7 RID: 5799 RVA: 0x000D4655 File Offset: 0x000D2855
		public virtual ClothingData GetClothingData(int value)
		{
			return null;
		}

		// Token: 0x060016A8 RID: 5800 RVA: 0x000D4658 File Offset: 0x000D2858
		public virtual int GetToolLevel(int value)
		{
			return this.ToolLevel;
		}

		// Token: 0x060016A9 RID: 5801 RVA: 0x000D4660 File Offset: 0x000D2860
		public virtual bool IsCollidable_(int value)
		{
			return this.IsCollidable;
		}

		// Token: 0x060016AA RID: 5802 RVA: 0x000D4668 File Offset: 0x000D2868
		public virtual bool IsTransparent_(int value)
		{
			return this.IsTransparent;
		}

		// Token: 0x060016AB RID: 5803 RVA: 0x000D4670 File Offset: 0x000D2870
		public virtual bool IsFluidBlocker_(int value)
		{
			return this.IsFluidBlocker;
		}

		// Token: 0x060016AC RID: 5804 RVA: 0x000D4678 File Offset: 0x000D2878
		public virtual bool IsGatherable_(int value)
		{
			return this.IsGatherable;
		}

		// Token: 0x060016AD RID: 5805 RVA: 0x000D4680 File Offset: 0x000D2880
		public virtual bool IsNonDuplicable_(int value)
		{
			return this.IsNonDuplicable;
		}

		// Token: 0x060016AE RID: 5806 RVA: 0x000D4688 File Offset: 0x000D2888
		public virtual bool IsPlaceable_(int value)
		{
			return this.IsPlaceable;
		}

		// Token: 0x060016AF RID: 5807 RVA: 0x000D4690 File Offset: 0x000D2890
		public virtual bool IsPlacementTransparent_(int value)
		{
			return this.IsPlacementTransparent;
		}

		// Token: 0x060016B0 RID: 5808 RVA: 0x000D4698 File Offset: 0x000D2898
		public virtual bool IsStickable_(int value)
		{
			return this.IsStickable;
		}

		// Token: 0x060016B1 RID: 5809 RVA: 0x000D46A0 File Offset: 0x000D28A0
		public virtual float GetProjectileSpeed(int value)
		{
			return this.ProjectileSpeed;
		}

		// Token: 0x060016B2 RID: 5810 RVA: 0x000D46A8 File Offset: 0x000D28A8
		public virtual float GetProjectileDamping(int value)
		{
			return this.ProjectileDamping;
		}

		// Token: 0x060016B3 RID: 5811 RVA: 0x000D46B0 File Offset: 0x000D28B0
		public virtual string GetDescription(int value)
		{
			int data = Terrain.ExtractData(value);
			string bn = string.Format("{0}:{1}", base.GetType().Name, data);
			string r;
			if (LanguageControl.TryGetBlock(bn, "Description", out r))
			{
				return r;
			}
			return this.DefaultDescription;
		}

		// Token: 0x060016B4 RID: 5812 RVA: 0x000D46F7 File Offset: 0x000D28F7
		public virtual FoodType GetFoodType(int value)
		{
			return this.FoodType;
		}

		// Token: 0x060016B5 RID: 5813 RVA: 0x000D46FF File Offset: 0x000D28FF
		public virtual string GetCategory(int value)
		{
			return this.DefaultCategory;
		}

		// Token: 0x060016B6 RID: 5814 RVA: 0x000D4707 File Offset: 0x000D2907
		public virtual float GetDigResilience(int value)
		{
			return this.DigResilience;
		}

		// Token: 0x060016B7 RID: 5815 RVA: 0x000D470F File Offset: 0x000D290F
		public virtual BlockDigMethod GetBlockDigMethod(int value)
		{
			return this.DigMethod;
		}

		// Token: 0x060016B8 RID: 5816 RVA: 0x000D4717 File Offset: 0x000D2917
		public virtual float GetShovelPower(int value)
		{
			return this.ShovelPower;
		}

		// Token: 0x060016B9 RID: 5817 RVA: 0x000D471F File Offset: 0x000D291F
		public virtual float GetQuarryPower(int value)
		{
			return this.QuarryPower;
		}

		// Token: 0x060016BA RID: 5818 RVA: 0x000D4727 File Offset: 0x000D2927
		public virtual float GetHackPower(int value)
		{
			return this.HackPower;
		}

		// Token: 0x060016BB RID: 5819 RVA: 0x000D472F File Offset: 0x000D292F
		public virtual IEnumerable<int> GetCreativeValues()
		{
			Block.<GetCreativeValues>d__132 <GetCreativeValues>d__ = new Block.<GetCreativeValues>d__132(-2);
			<GetCreativeValues>d__.<>4__this = this;
			return <GetCreativeValues>d__;
		}

		// Token: 0x060016BC RID: 5820 RVA: 0x000D473F File Offset: 0x000D293F
		public virtual bool GetAlignToVelocity(int value)
		{
			return this.AlignToVelocity;
		}

		// Token: 0x060016BD RID: 5821 RVA: 0x000D4747 File Offset: 0x000D2947
		public virtual bool IsInteractive(SubsystemTerrain subsystemTerrain, int value)
		{
			return this.DefaultIsInteractive;
		}

		// Token: 0x060016BE RID: 5822 RVA: 0x000D474F File Offset: 0x000D294F
		public virtual IEnumerable<CraftingRecipe> GetProceduralCraftingRecipes()
		{
			return new Block.<GetProceduralCraftingRecipes>d__135(-2);
		}

		// Token: 0x060016BF RID: 5823 RVA: 0x000D4758 File Offset: 0x000D2958
		public virtual CraftingRecipe GetAdHocCraftingRecipe(SubsystemTerrain subsystemTerrain, string[] ingredients, float heatLevel, ComponentPlayer player)
		{
			return null;
		}

		// Token: 0x060016C0 RID: 5824 RVA: 0x000D475B File Offset: 0x000D295B
		public virtual bool IsFaceTransparent(SubsystemTerrain subsystemTerrain, int face, int value)
		{
			return this.IsTransparent;
		}

		// Token: 0x060016C1 RID: 5825 RVA: 0x000D4764 File Offset: 0x000D2964
		public virtual bool ShouldGenerateFace(SubsystemTerrain subsystemTerrain, int face, int value, int neighborValue)
		{
			int num = Terrain.ExtractContents(neighborValue);
			return BlocksManager.Blocks[num].IsFaceTransparent(subsystemTerrain, CellFace.OppositeFace(face), neighborValue);
		}

		// Token: 0x060016C2 RID: 5826 RVA: 0x000D4790 File Offset: 0x000D2990
		public virtual bool ShouldGenerateFace(SubsystemTerrain subsystemTerrain, int face, int value, int neighborValue, int x, int y, int z)
		{
			int num = Terrain.ExtractContents(neighborValue);
			return BlocksManager.Blocks[num].IsFaceTransparent(subsystemTerrain, CellFace.OppositeFace(face), neighborValue);
		}

		// Token: 0x060016C3 RID: 5827 RVA: 0x000D47BA File Offset: 0x000D29BA
		public virtual int GetShadowStrength(int value)
		{
			return this.DefaultShadowStrength;
		}

		// Token: 0x060016C4 RID: 5828 RVA: 0x000D47C2 File Offset: 0x000D29C2
		public virtual int GetFaceTextureSlot(int face, int value)
		{
			return this.DefaultTextureSlot;
		}

		// Token: 0x060016C5 RID: 5829 RVA: 0x000D47CA File Offset: 0x000D29CA
		public virtual string GetSoundMaterialName(SubsystemTerrain subsystemTerrain, int value)
		{
			return this.DefaultSoundMaterialName;
		}

		// Token: 0x060016C6 RID: 5830
		public abstract void GenerateTerrainVertices(BlockGeometryGenerator generator, TerrainGeometry geometry, int value, int x, int y, int z);

		// Token: 0x060016C7 RID: 5831 RVA: 0x000D47D2 File Offset: 0x000D29D2
		public virtual void GenerateTerrainVertices(BlockGeometryGenerator generator, TerrainGeometrySubset geometry, int value, int x, int y, int z)
		{
		}

		// Token: 0x060016C8 RID: 5832
		public abstract void DrawBlock(PrimitivesRenderer3D primitivesRenderer, int value, Color color, float size, ref Matrix matrix, DrawBlockEnvironmentData environmentData);

		// Token: 0x060016C9 RID: 5833 RVA: 0x000D47D4 File Offset: 0x000D29D4
		public virtual BlockPlacementData GetPlacementValue(SubsystemTerrain subsystemTerrain, ComponentMiner componentMiner, int value, TerrainRaycastResult raycastResult)
		{
			return new BlockPlacementData
			{
				Value = value,
				CellFace = raycastResult.CellFace
			};
		}

		// Token: 0x060016CA RID: 5834 RVA: 0x000D4800 File Offset: 0x000D2A00
		public virtual string GetCraftingId(int value)
		{
			return this.CraftingId;
		}

		// Token: 0x060016CB RID: 5835 RVA: 0x000D4808 File Offset: 0x000D2A08
		public virtual int GetDisplayOrder(int value)
		{
			return this.DisplayOrder;
		}

		// Token: 0x060016CC RID: 5836 RVA: 0x000D4810 File Offset: 0x000D2A10
		public virtual BlockPlacementData GetDigValue(SubsystemTerrain subsystemTerrain, ComponentMiner componentMiner, int value, int toolValue, TerrainRaycastResult raycastResult)
		{
			return new BlockPlacementData
			{
				Value = 0,
				CellFace = raycastResult.CellFace
			};
		}

		// Token: 0x060016CD RID: 5837 RVA: 0x000D483C File Offset: 0x000D2A3C
		public virtual float GetRequiredToolLevel(int value)
		{
			return (float)this.RequiredToolLevel;
		}

		// Token: 0x060016CE RID: 5838 RVA: 0x000D4848 File Offset: 0x000D2A48
		public virtual void GetDropValues(SubsystemTerrain subsystemTerrain, int oldValue, int newValue, int toolLevel, List<BlockDropValue> dropValues, out bool showDebris)
		{
			showDebris = (this.DestructionDebrisScale > 0f);
			if (toolLevel < this.RequiredToolLevel)
			{
				return;
			}
			if (this.DefaultDropContent != 0)
			{
				int num = (int)this.DefaultDropCount;
				if (this.Random.Bool(this.DefaultDropCount - (float)num))
				{
					num++;
				}
				for (int i = 0; i < num; i++)
				{
					BlockDropValue item = new BlockDropValue
					{
						Value = Terrain.MakeBlockValue(this.DefaultDropContent),
						Count = 1
					};
					dropValues.Add(item);
				}
			}
			int num2 = (int)this.DefaultExperienceCount;
			if (this.Random.Bool(this.DefaultExperienceCount - (float)num2))
			{
				num2++;
			}
			for (int j = 0; j < num2; j++)
			{
				BlockDropValue item = new BlockDropValue
				{
					Value = Terrain.MakeBlockValue(248),
					Count = 1
				};
				dropValues.Add(item);
			}
		}

		// Token: 0x060016CF RID: 5839 RVA: 0x000D4931 File Offset: 0x000D2B31
		public virtual int GetDamage(int value)
		{
			return Terrain.ExtractData(value) >> 4 & 4095;
		}

		// Token: 0x060016D0 RID: 5840 RVA: 0x000D4944 File Offset: 0x000D2B44
		public virtual int SetDamage(int value, int damage)
		{
			int num = Terrain.ExtractData(value);
			num &= 15;
			num |= MathUtils.Clamp(damage, 0, 4095) << 4;
			return Terrain.ReplaceData(value, num);
		}

		// Token: 0x060016D1 RID: 5841 RVA: 0x000D4975 File Offset: 0x000D2B75
		public virtual int GetDamageDestructionValue(int value)
		{
			return 0;
		}

		// Token: 0x060016D2 RID: 5842 RVA: 0x000D4978 File Offset: 0x000D2B78
		public virtual int GetRotPeriod(int value)
		{
			return this.DefaultRotPeriod;
		}

		// Token: 0x060016D3 RID: 5843 RVA: 0x000D4980 File Offset: 0x000D2B80
		public virtual float GetSicknessProbability(int value)
		{
			return this.DefaultSicknessProbability;
		}

		// Token: 0x060016D4 RID: 5844 RVA: 0x000D4988 File Offset: 0x000D2B88
		public virtual float GetMeleePower(int value)
		{
			return this.DefaultMeleePower;
		}

		// Token: 0x060016D5 RID: 5845 RVA: 0x000D4990 File Offset: 0x000D2B90
		public virtual float GetMeleeHitProbability(int value)
		{
			return this.DefaultMeleeHitProbability;
		}

		// Token: 0x060016D6 RID: 5846 RVA: 0x000D4998 File Offset: 0x000D2B98
		public virtual float GetProjectilePower(int value)
		{
			return this.DefaultProjectilePower;
		}

		// Token: 0x060016D7 RID: 5847 RVA: 0x000D49A0 File Offset: 0x000D2BA0
		public virtual float GetHeat(int value)
		{
			return this.DefaultHeat;
		}

		// Token: 0x060016D8 RID: 5848 RVA: 0x000D49A8 File Offset: 0x000D2BA8
		public virtual float GetBlockHealth(int value)
		{
			int dur = this.GetDurability(value);
			int dag = this.GetDamage(value);
			if (this.Durability > 0)
			{
				return (float)(dur - dag) / (float)dur;
			}
			return -1f;
		}

		// Token: 0x060016D9 RID: 5849 RVA: 0x000D49DB File Offset: 0x000D2BDB
		public virtual int GetDurability(int value)
		{
			return this.Durability;
		}

		// Token: 0x060016DA RID: 5850 RVA: 0x000D49E3 File Offset: 0x000D2BE3
		public virtual bool GetExplosionIncendiary(int value)
		{
			return this.DefaultExplosionIncendiary;
		}

		// Token: 0x060016DB RID: 5851 RVA: 0x000D49EB File Offset: 0x000D2BEB
		public virtual Vector3 GetIconBlockOffset(int value, DrawBlockEnvironmentData environmentData)
		{
			return this.DefaultIconBlockOffset;
		}

		// Token: 0x060016DC RID: 5852 RVA: 0x000D49F3 File Offset: 0x000D2BF3
		public virtual Vector3 GetIconViewOffset(int value, DrawBlockEnvironmentData environmentData)
		{
			return this.DefaultIconViewOffset;
		}

		// Token: 0x060016DD RID: 5853 RVA: 0x000D49FB File Offset: 0x000D2BFB
		public virtual float GetIconViewScale(int value, DrawBlockEnvironmentData environmentData)
		{
			return this.DefaultIconViewScale;
		}

		// Token: 0x060016DE RID: 5854 RVA: 0x000D4A03 File Offset: 0x000D2C03
		public virtual BlockDebrisParticleSystem CreateDebrisParticleSystem(SubsystemTerrain subsystemTerrain, Vector3 position, int value, float strength)
		{
			return new BlockDebrisParticleSystem(subsystemTerrain, position, strength, this.DestructionDebrisScale, Color.White, this.GetFaceTextureSlot(4, value));
		}

		// Token: 0x060016DF RID: 5855 RVA: 0x000D4A21 File Offset: 0x000D2C21
		public virtual BoundingBox[] GetCustomCollisionBoxes(SubsystemTerrain terrain, int value)
		{
			return Block.m_defaultCollisionBoxes;
		}

		// Token: 0x060016E0 RID: 5856 RVA: 0x000D4A28 File Offset: 0x000D2C28
		public virtual BoundingBox[] GetCustomInteractionBoxes(SubsystemTerrain terrain, int value)
		{
			return this.GetCustomCollisionBoxes(terrain, value);
		}

		// Token: 0x060016E1 RID: 5857 RVA: 0x000D4A32 File Offset: 0x000D2C32
		public virtual int GetEmittedLightAmount(int value)
		{
			return this.DefaultEmittedLightAmount;
		}

		// Token: 0x060016E2 RID: 5858 RVA: 0x000D4A3A File Offset: 0x000D2C3A
		public virtual float GetNutritionalValue(int value)
		{
			return this.DefaultNutritionalValue;
		}

		// Token: 0x060016E3 RID: 5859 RVA: 0x000D4A42 File Offset: 0x000D2C42
		public virtual bool ShouldAvoid(int value)
		{
			return false;
		}

		// Token: 0x060016E4 RID: 5860 RVA: 0x000D4A45 File Offset: 0x000D2C45
		public virtual bool IsSwapAnimationNeeded(int oldValue, int newValue)
		{
			return true;
		}

		// Token: 0x060016E5 RID: 5861 RVA: 0x000D4A48 File Offset: 0x000D2C48
		public virtual bool IsHeatBlocker(int value)
		{
			return this.IsCollidable_(value);
		}

		// Token: 0x060016E6 RID: 5862 RVA: 0x000D4A54 File Offset: 0x000D2C54
		public float? Raycast(Ray3 ray, SubsystemTerrain subsystemTerrain, int value, bool useInteractionBoxes, out int nearestBoxIndex, out BoundingBox nearestBox)
		{
			float? result = null;
			nearestBoxIndex = 0;
			nearestBox = default(BoundingBox);
			BoundingBox[] array = useInteractionBoxes ? this.GetCustomInteractionBoxes(subsystemTerrain, value) : this.GetCustomCollisionBoxes(subsystemTerrain, value);
			for (int i = 0; i < array.Length; i++)
			{
				float? num = ray.Intersection(array[i]);
				if (num != null && (result == null || num.Value < result.Value))
				{
					nearestBoxIndex = i;
					result = num;
				}
			}
			nearestBox = array[nearestBoxIndex];
			return result;
		}

		// Token: 0x04000EE2 RID: 3810
		public int BlockIndex;

		// Token: 0x04000EE3 RID: 3811
		public string DefaultDisplayName = string.Empty;

		// Token: 0x04000EE4 RID: 3812
		public string DefaultDescription = string.Empty;

		// Token: 0x04000EE5 RID: 3813
		public string DefaultCategory = string.Empty;

		// Token: 0x04000EE6 RID: 3814
		public int DisplayOrder;

		// Token: 0x04000EE7 RID: 3815
		public Vector3 DefaultIconBlockOffset = Vector3.Zero;

		// Token: 0x04000EE8 RID: 3816
		public Vector3 DefaultIconViewOffset = new Vector3(1f);

		// Token: 0x04000EE9 RID: 3817
		public float DefaultIconViewScale = 1f;

		// Token: 0x04000EEA RID: 3818
		public float FirstPersonScale = 1f;

		// Token: 0x04000EEB RID: 3819
		public Vector3 FirstPersonOffset = Vector3.Zero;

		// Token: 0x04000EEC RID: 3820
		public Vector3 FirstPersonRotation = Vector3.Zero;

		// Token: 0x04000EED RID: 3821
		public float InHandScale = 1f;

		// Token: 0x04000EEE RID: 3822
		public Vector3 InHandOffset = Vector3.Zero;

		// Token: 0x04000EEF RID: 3823
		public Vector3 InHandRotation = Vector3.Zero;

		// Token: 0x04000EF0 RID: 3824
		public string Behaviors = string.Empty;

		// Token: 0x04000EF1 RID: 3825
		public string CraftingId = string.Empty;

		// Token: 0x04000EF2 RID: 3826
		public int DefaultCreativeData;

		// Token: 0x04000EF3 RID: 3827
		public bool IsCollidable = true;

		// Token: 0x04000EF4 RID: 3828
		public bool IsPlaceable = true;

		// Token: 0x04000EF5 RID: 3829
		public bool IsDiggingTransparent;

		// Token: 0x04000EF6 RID: 3830
		public bool IsPlacementTransparent;

		// Token: 0x04000EF7 RID: 3831
		public bool DefaultIsInteractive;

		// Token: 0x04000EF8 RID: 3832
		public bool IsEditable;

		// Token: 0x04000EF9 RID: 3833
		public bool IsNonDuplicable;

		// Token: 0x04000EFA RID: 3834
		public bool IsGatherable;

		// Token: 0x04000EFB RID: 3835
		public bool HasCollisionBehavior;

		// Token: 0x04000EFC RID: 3836
		public bool KillsWhenStuck;

		// Token: 0x04000EFD RID: 3837
		public bool IsFluidBlocker = true;

		// Token: 0x04000EFE RID: 3838
		public bool IsTransparent;

		// Token: 0x04000EFF RID: 3839
		public bool GenerateFacesForSameNeighbors;

		// Token: 0x04000F00 RID: 3840
		public int DefaultShadowStrength;

		// Token: 0x04000F01 RID: 3841
		public int LightAttenuation;

		// Token: 0x04000F02 RID: 3842
		public int DefaultEmittedLightAmount;

		// Token: 0x04000F03 RID: 3843
		public float ObjectShadowStrength;

		// Token: 0x04000F04 RID: 3844
		public int DefaultDropContent;

		// Token: 0x04000F05 RID: 3845
		public float DefaultDropCount = 1f;

		// Token: 0x04000F06 RID: 3846
		public float DefaultExperienceCount;

		// Token: 0x04000F07 RID: 3847
		public int RequiredToolLevel;

		// Token: 0x04000F08 RID: 3848
		public int MaxStacking = 40;

		// Token: 0x04000F09 RID: 3849
		public float SleepSuitability;

		// Token: 0x04000F0A RID: 3850
		public float FrictionFactor = 1f;

		// Token: 0x04000F0B RID: 3851
		public float Density = 4f;

		// Token: 0x04000F0C RID: 3852
		public bool NoAutoJump;

		// Token: 0x04000F0D RID: 3853
		public bool NoSmoothRise;

		// Token: 0x04000F0E RID: 3854
		public int DefaultTextureSlot;

		// Token: 0x04000F0F RID: 3855
		public float DestructionDebrisScale = 1f;

		// Token: 0x04000F10 RID: 3856
		public float FuelHeatLevel;

		// Token: 0x04000F11 RID: 3857
		public float FuelFireDuration;

		// Token: 0x04000F12 RID: 3858
		public string DefaultSoundMaterialName;

		// Token: 0x04000F13 RID: 3859
		public float ShovelPower = 1f;

		// Token: 0x04000F14 RID: 3860
		public float QuarryPower = 1f;

		// Token: 0x04000F15 RID: 3861
		public float HackPower = 1f;

		// Token: 0x04000F16 RID: 3862
		public float DefaultMeleePower = 1f;

		// Token: 0x04000F17 RID: 3863
		public float DefaultMeleeHitProbability = 0.66f;

		// Token: 0x04000F18 RID: 3864
		public float DefaultProjectilePower = 1f;

		// Token: 0x04000F19 RID: 3865
		public int ToolLevel;

		// Token: 0x04000F1A RID: 3866
		public int PlayerLevelRequired = 1;

		// Token: 0x04000F1B RID: 3867
		public int Durability = -1;

		// Token: 0x04000F1C RID: 3868
		public BlockDigMethod DigMethod;

		// Token: 0x04000F1D RID: 3869
		public float DigResilience = 1f;

		// Token: 0x04000F1E RID: 3870
		public float ProjectileResilience = 1f;

		// Token: 0x04000F1F RID: 3871
		public bool IsAimable;

		// Token: 0x04000F20 RID: 3872
		public bool IsStickable;

		// Token: 0x04000F21 RID: 3873
		public bool AlignToVelocity;

		// Token: 0x04000F22 RID: 3874
		public float ProjectileSpeed = 15f;

		// Token: 0x04000F23 RID: 3875
		public float ProjectileDamping = 0.8f;

		// Token: 0x04000F24 RID: 3876
		public float ProjectileTipOffset;

		// Token: 0x04000F25 RID: 3877
		public bool DisintegratesOnHit;

		// Token: 0x04000F26 RID: 3878
		public float ProjectileStickProbability;

		// Token: 0x04000F27 RID: 3879
		public float DefaultHeat;

		// Token: 0x04000F28 RID: 3880
		public float FireDuration;

		// Token: 0x04000F29 RID: 3881
		public float ExplosionResilience;

		// Token: 0x04000F2A RID: 3882
		public float DefaultExplosionPressure;

		// Token: 0x04000F2B RID: 3883
		public bool DefaultExplosionIncendiary;

		// Token: 0x04000F2C RID: 3884
		public bool IsExplosionTransparent;

		// Token: 0x04000F2D RID: 3885
		public bool ExplosionKeepsPickables;

		// Token: 0x04000F2E RID: 3886
		public float DefaultNutritionalValue;

		// Token: 0x04000F2F RID: 3887
		public FoodType FoodType;

		// Token: 0x04000F30 RID: 3888
		public int DefaultRotPeriod;

		// Token: 0x04000F31 RID: 3889
		public float DefaultSicknessProbability;

		// Token: 0x04000F32 RID: 3890
		public static string fName = "Block";

		// Token: 0x04000F33 RID: 3891
		public Game.Random Random = new Game.Random();

		// Token: 0x04000F34 RID: 3892
		public static BoundingBox[] m_defaultCollisionBoxes = new BoundingBox[]
		{
			new BoundingBox(Vector3.Zero, Vector3.One)
		};
	}
}
