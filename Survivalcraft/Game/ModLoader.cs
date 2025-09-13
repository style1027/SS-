using System;
using System.Collections.Generic;
using System.Xml.Linq;
using Engine;
using Engine.Graphics;

namespace Game
{
	// Token: 0x02000159 RID: 345
	public abstract class ModLoader
	{
		// Token: 0x060006DE RID: 1758 RVA: 0x0002ADDC File Offset: 0x00028FDC
		public virtual void __ModInitialize()
		{
		}

		// Token: 0x060006DF RID: 1759 RVA: 0x0002ADDE File Offset: 0x00028FDE
		public virtual void ModDispose()
		{
		}

		// Token: 0x060006E0 RID: 1760 RVA: 0x0002ADE0 File Offset: 0x00028FE0
		public virtual void ViewFogColor(float ViewUnderWaterDepth, float ViewUnderMagmaDepth, ref Color viewFogColor)
		{
		}

		// Token: 0x060006E1 RID: 1761 RVA: 0x0002ADE2 File Offset: 0x00028FE2
		public virtual void CalculateLighting(ref float brightness)
		{
		}

		// Token: 0x060006E2 RID: 1762 RVA: 0x0002ADE4 File Offset: 0x00028FE4
		public virtual void OnMinerHit(ComponentMiner miner, ComponentBody componentBody, Vector3 hitPoint, Vector3 hitDirection, ref float attackPower, ref float playerProbability, ref float creatureProbability, out bool Hitted)
		{
			Hitted = false;
		}

		// Token: 0x060006E3 RID: 1763 RVA: 0x0002ADEA File Offset: 0x00028FEA
		public virtual void OnMinerDig(ComponentMiner miner, TerrainRaycastResult raycastResult, ref float DigProgress, out bool Digged)
		{
			Digged = false;
		}

		// Token: 0x060006E4 RID: 1764 RVA: 0x0002ADF0 File Offset: 0x00028FF0
		public virtual void OnMinerPlace(ComponentMiner miner, TerrainRaycastResult raycastResult, int x, int y, int z, int value, out bool Placed)
		{
			Placed = false;
		}

		// Token: 0x060006E5 RID: 1765 RVA: 0x0002ADF6 File Offset: 0x00028FF6
		public virtual bool SetRainAndSnowColor(ref Color rainColor, ref Color snowColor)
		{
			return false;
		}

		// Token: 0x060006E6 RID: 1766 RVA: 0x0002ADF9 File Offset: 0x00028FF9
		public virtual void SetFurnitureDesignColor(FurnitureDesign design, Block block, int value, ref int FaceTextureSlot, ref Color Color)
		{
		}

		// Token: 0x060006E7 RID: 1767 RVA: 0x0002ADFB File Offset: 0x00028FFB
		public virtual void AttackPowerParameter(ComponentBody target, ComponentCreature attacker, Vector3 hitPoint, Vector3 hitDirection, ref float impulseFactor, ref float stunTimeFactor, ref bool recalculate)
		{
		}

		// Token: 0x060006E8 RID: 1768 RVA: 0x0002ADFD File Offset: 0x00028FFD
		public virtual bool ClothingProcessSlotItems(ComponentPlayer componentPlayer, Block block, int slotIndex, int value, int count)
		{
			return false;
		}

		// Token: 0x060006E9 RID: 1769 RVA: 0x0002AE00 File Offset: 0x00029000
		public virtual void OnEatPickable(ComponentEatPickableBehavior eatPickableBehavior, Pickable EatPickable, out bool Dealed)
		{
			Dealed = false;
		}

		// Token: 0x060006EA RID: 1770 RVA: 0x0002AE05 File Offset: 0x00029005
		public virtual bool OnPlayerSpawned(PlayerData.SpawnMode spawnMode, ComponentPlayer componentPlayer, Vector3 position)
		{
			return false;
		}

		// Token: 0x060006EB RID: 1771 RVA: 0x0002AE08 File Offset: 0x00029008
		public virtual void OnPlayerDead(PlayerData playerData)
		{
		}

		// Token: 0x060006EC RID: 1772 RVA: 0x0002AE0A File Offset: 0x0002900A
		public virtual bool AttackBody(ComponentBody target, ComponentCreature attacker, Vector3 hitPoint, Vector3 hitDirection, ref float attackPower, bool isMeleeAttack)
		{
			return false;
		}

		// Token: 0x060006ED RID: 1773 RVA: 0x0002AE0D File Offset: 0x0002900D
		public virtual void OnSetModel(ComponentModel componentModel, Model model, out bool IsSet)
		{
			IsSet = false;
		}

		// Token: 0x060006EE RID: 1774 RVA: 0x0002AE12 File Offset: 0x00029012
		public virtual void OnModelAnimate(ComponentCreatureModel componentCreatureModel, out bool Skip)
		{
			Skip = false;
		}

		// Token: 0x060006EF RID: 1775 RVA: 0x0002AE17 File Offset: 0x00029017
		public virtual float ApplyArmorProtection(ComponentClothing componentClothing, float attackPower, out bool Applied)
		{
			Applied = false;
			return attackPower;
		}

		// Token: 0x060006F0 RID: 1776 RVA: 0x0002AE1D File Offset: 0x0002901D
		public virtual void OnLevelUpdate(ComponentLevel level)
		{
		}

		// Token: 0x060006F1 RID: 1777 RVA: 0x0002AE1F File Offset: 0x0002901F
		public virtual void GuiUpdate(ComponentGui componentGui)
		{
		}

		// Token: 0x060006F2 RID: 1778 RVA: 0x0002AE21 File Offset: 0x00029021
		public virtual void GuiDraw(ComponentGui componentGui, Camera camera, int drawOrder)
		{
		}

		// Token: 0x060006F3 RID: 1779 RVA: 0x0002AE23 File Offset: 0x00029023
		public virtual void UpdateInput(ComponentInput componentInput, WidgetInput widgetInput)
		{
		}

		// Token: 0x060006F4 RID: 1780 RVA: 0x0002AE25 File Offset: 0x00029025
		public virtual void DrawToScreen(ViewWidget viewWidget, Widget.DrawContext dc)
		{
		}

		// Token: 0x060006F5 RID: 1781 RVA: 0x0002AE27 File Offset: 0x00029027
		public virtual void ClothingWidgetOpen(ComponentGui componentGui, ClothingWidget clothingWidget)
		{
		}

		// Token: 0x060006F6 RID: 1782 RVA: 0x0002AE29 File Offset: 0x00029029
		public virtual void OnBlockExploded(SubsystemTerrain subsystemTerrain, int x, int y, int z, int value)
		{
		}

		// Token: 0x060006F7 RID: 1783 RVA: 0x0002AE2B File Offset: 0x0002902B
		public virtual void InitializeCreatureTypes(SubsystemCreatureSpawn spawn, List<SubsystemCreatureSpawn.CreatureType> creatureTypes)
		{
		}

		// Token: 0x060006F8 RID: 1784 RVA: 0x0002AE2D File Offset: 0x0002902D
		public virtual void DeadBeforeDrops(ComponentHealth componentHealth, out bool Skip)
		{
			Skip = false;
		}

		// Token: 0x060006F9 RID: 1785 RVA: 0x0002AE32 File Offset: 0x00029032
		public virtual void TerrainChangeCell(SubsystemTerrain subsystemTerrain, int x, int y, int z, int value, out bool Skip)
		{
			Skip = false;
		}

		// Token: 0x060006FA RID: 1786 RVA: 0x0002AE38 File Offset: 0x00029038
		public virtual void OnCreatureInjure(ComponentHealth componentHealth, float amount, ComponentCreature attacker, bool ignoreInvulnerability, string cause, out bool Skip)
		{
			Skip = false;
		}

		// Token: 0x060006FB RID: 1787 RVA: 0x0002AE3E File Offset: 0x0002903E
		public virtual Color ChangeSkyColor(Color oldColor, Vector3 direction, float timeOfDay, float precipitationIntensity, int temperature)
		{
			return oldColor;
		}

		// Token: 0x060006FC RID: 1788 RVA: 0x0002AE41 File Offset: 0x00029041
		public virtual void SetShaderParameter(Shader shader, Camera camera)
		{
		}

		// Token: 0x060006FD RID: 1789 RVA: 0x0002AE43 File Offset: 0x00029043
		public virtual void ModelShaderParameter(Shader shader, Camera camera, List<SubsystemModelsRenderer.ModelData> modelsData, float? alphaThreshold)
		{
		}

		// Token: 0x060006FE RID: 1790 RVA: 0x0002AE45 File Offset: 0x00029045
		public virtual void SkyDrawExtra(SubsystemSky subsystemSky, Camera camera)
		{
		}

		// Token: 0x060006FF RID: 1791 RVA: 0x0002AE47 File Offset: 0x00029047
		public virtual int GetMaxInstancesCount()
		{
			return 7;
		}

		// Token: 0x06000700 RID: 1792 RVA: 0x0002AE4A File Offset: 0x0002904A
		public virtual void OnModelRendererDrawExtra(SubsystemModelsRenderer modelsRenderer, ComponentModel componentModel, Camera camera, float? alphaThreshold)
		{
		}

		// Token: 0x06000701 RID: 1793 RVA: 0x0002AE4C File Offset: 0x0002904C
		public virtual void SetHitValueParticleSystem(HitValueParticleSystem hitValueParticleSystem, bool Hit)
		{
		}

		// Token: 0x06000702 RID: 1794 RVA: 0x0002AE4E File Offset: 0x0002904E
		public virtual void OnTerrainContentsGenerated(TerrainChunk chunk)
		{
		}

		// Token: 0x06000703 RID: 1795 RVA: 0x0002AE50 File Offset: 0x00029050
		public virtual void SubsystemUpdate(float dt)
		{
		}

		// Token: 0x06000704 RID: 1796 RVA: 0x0002AE52 File Offset: 0x00029052
		public virtual void BlocksInitalized()
		{
		}

		// Token: 0x06000705 RID: 1797 RVA: 0x0002AE54 File Offset: 0x00029054
		public virtual object BeforeGameLoading(PlayScreen playScreen, object item)
		{
			return item;
		}

		// Token: 0x06000706 RID: 1798 RVA: 0x0002AE57 File Offset: 0x00029057
		public virtual void OnLoadingStart(List<Action> actions)
		{
		}

		// Token: 0x06000707 RID: 1799 RVA: 0x0002AE59 File Offset: 0x00029059
		public virtual void OnLoadingFinished(List<Action> actions)
		{
		}

		// Token: 0x06000708 RID: 1800 RVA: 0x0002AE5B File Offset: 0x0002905B
		public virtual void SaveSettings(XElement xElement)
		{
		}

		// Token: 0x06000709 RID: 1801 RVA: 0x0002AE5D File Offset: 0x0002905D
		public virtual void LoadSettings(XElement xElement)
		{
		}

		// Token: 0x0600070A RID: 1802 RVA: 0x0002AE5F File Offset: 0x0002905F
		public virtual void OnXdbLoad(XElement xElement)
		{
		}

		// Token: 0x0600070B RID: 1803 RVA: 0x0002AE61 File Offset: 0x00029061
		public virtual void OnCraftingRecipeDecode(List<CraftingRecipe> m_recipes, XElement element, out bool Decoded)
		{
			Decoded = false;
		}

		// Token: 0x0600070C RID: 1804 RVA: 0x0002AE66 File Offset: 0x00029066
		public virtual bool MatchRecipe(string[] requiredIngredients, string[] actualIngredient, out bool Matched)
		{
			Matched = false;
			return false;
		}

		// Token: 0x0600070D RID: 1805 RVA: 0x0002AE6C File Offset: 0x0002906C
		public virtual int DecodeResult(string result, out bool Decoded)
		{
			Decoded = false;
			return 0;
		}

		// Token: 0x0600070E RID: 1806 RVA: 0x0002AE72 File Offset: 0x00029072
		public virtual void DecodeIngredient(string ingredient, out string craftingId, out int? data, out bool Decoded)
		{
			Decoded = false;
			craftingId = string.Empty;
			data = null;
		}

		// Token: 0x0600070F RID: 1807 RVA: 0x0002AE86 File Offset: 0x00029086
		public virtual void OnCameraChange(ComponentPlayer m_componentPlayer, ComponentGui componentGui)
		{
		}

		// Token: 0x06000710 RID: 1808 RVA: 0x0002AE88 File Offset: 0x00029088
		public virtual void OnCapture()
		{
		}

		// Token: 0x06000711 RID: 1809 RVA: 0x0002AE8A File Offset: 0x0002908A
		public virtual void CallNearbyCreaturesHelp(ComponentHerdBehavior herdBehavior, ComponentCreature target, float maxRange, float maxChaseTime, bool isPersistent)
		{
		}

		// Token: 0x06000712 RID: 1810 RVA: 0x0002AE8C File Offset: 0x0002908C
		public virtual void OnTreasureGenerate(SubsystemTerrain subsystemTerrain, int x, int y, int z, int neighborX, int neighborY, int neighborZ, ref int BlockValue, ref int Count, out bool IsGenerate)
		{
			IsGenerate = false;
		}

		// Token: 0x06000713 RID: 1811 RVA: 0x0002AE92 File Offset: 0x00029092
		public virtual void OnWidgetConstruct(ref Widget widget)
		{
		}

		// Token: 0x06000714 RID: 1812 RVA: 0x0002AE94 File Offset: 0x00029094
		public virtual void OnModalPanelWidgetSet(ComponentGui gui, Widget Old, Widget New)
		{
		}

		// Token: 0x06000715 RID: 1813 RVA: 0x0002AE96 File Offset: 0x00029096
		public virtual void GenerateChunkVertices(TerrainChunk chunk, bool even)
		{
		}

		// Token: 0x04000359 RID: 857
		public ModEntity Entity;
	}
}
