using System;
using Engine;
using GameEntitySystem;
using TemplatesDatabase;

namespace Game
{
	// Token: 0x020001B0 RID: 432
	public abstract class SubsystemBlockBehavior : Subsystem
	{
		// Token: 0x1700006F RID: 111
		// (get) Token: 0x06000B45 RID: 2885
		public abstract int[] HandledBlocks { get; }

		// Token: 0x17000070 RID: 112
		// (get) Token: 0x06000B46 RID: 2886 RVA: 0x000740D0 File Offset: 0x000722D0
		// (set) Token: 0x06000B47 RID: 2887 RVA: 0x000740D8 File Offset: 0x000722D8
		public SubsystemTerrain SubsystemTerrain { get; private set; }

		// Token: 0x06000B48 RID: 2888 RVA: 0x000740E1 File Offset: 0x000722E1
		public virtual void OnChunkInitialized(TerrainChunk chunk)
		{
		}

		// Token: 0x06000B49 RID: 2889 RVA: 0x000740E3 File Offset: 0x000722E3
		public virtual void OnChunkDiscarding(TerrainChunk chunk)
		{
		}

		// Token: 0x06000B4A RID: 2890 RVA: 0x000740E5 File Offset: 0x000722E5
		public virtual void OnBlockGenerated(int value, int x, int y, int z, bool isLoaded)
		{
		}

		// Token: 0x06000B4B RID: 2891 RVA: 0x000740E7 File Offset: 0x000722E7
		public virtual void OnBlockAdded(int value, int oldValue, int x, int y, int z)
		{
		}

		// Token: 0x06000B4C RID: 2892 RVA: 0x000740E9 File Offset: 0x000722E9
		public virtual void OnBlockAdded(int value, int oldValue, int x, int y, int z, ComponentMiner miner)
		{
		}

		// Token: 0x06000B4D RID: 2893 RVA: 0x000740EB File Offset: 0x000722EB
		public virtual void OnBlockRemoved(int value, int newValue, int x, int y, int z)
		{
		}

		// Token: 0x06000B4E RID: 2894 RVA: 0x000740ED File Offset: 0x000722ED
		public virtual void OnBlockModified(int value, int oldValue, int x, int y, int z)
		{
		}

		// Token: 0x06000B4F RID: 2895 RVA: 0x000740EF File Offset: 0x000722EF
		public virtual void OnNeighborBlockChanged(int x, int y, int z, int neighborX, int neighborY, int neighborZ)
		{
		}

		// Token: 0x06000B50 RID: 2896 RVA: 0x000740F1 File Offset: 0x000722F1
		public virtual bool OnUse(Ray3 ray, ComponentMiner componentMiner)
		{
			return false;
		}

		// Token: 0x06000B51 RID: 2897 RVA: 0x000740F4 File Offset: 0x000722F4
		public virtual bool OnInteract(TerrainRaycastResult raycastResult, ComponentMiner componentMiner)
		{
			return false;
		}

		// Token: 0x06000B52 RID: 2898 RVA: 0x000740F7 File Offset: 0x000722F7
		public virtual bool OnAim(Ray3 aim, ComponentMiner componentMiner, AimState state)
		{
			return false;
		}

		// Token: 0x06000B53 RID: 2899 RVA: 0x000740FA File Offset: 0x000722FA
		public virtual bool OnEditBlock(int x, int y, int z, int value, ComponentPlayer componentPlayer)
		{
			return false;
		}

		// Token: 0x06000B54 RID: 2900 RVA: 0x000740FD File Offset: 0x000722FD
		public virtual bool OnEditInventoryItem(IInventory inventory, int slotIndex, ComponentPlayer componentPlayer)
		{
			return false;
		}

		// Token: 0x06000B55 RID: 2901 RVA: 0x00074100 File Offset: 0x00072300
		public virtual void OnBlockPlaced(ComponentMiner miner, int x, int y, int z, ref BlockPlacementData placementData, int value)
		{
		}

		// Token: 0x06000B56 RID: 2902 RVA: 0x00074102 File Offset: 0x00072302
		public virtual void OnItemHarvested(int x, int y, int z, int blockValue, ref BlockDropValue dropValue, ref int newBlockValue)
		{
		}

		// Token: 0x06000B57 RID: 2903 RVA: 0x00074104 File Offset: 0x00072304
		public virtual void OnCollide(CellFace cellFace, float velocity, ComponentBody componentBody)
		{
		}

		// Token: 0x06000B58 RID: 2904 RVA: 0x00074106 File Offset: 0x00072306
		public virtual void OnExplosion(int value, int x, int y, int z, float damage)
		{
		}

		// Token: 0x06000B59 RID: 2905 RVA: 0x00074108 File Offset: 0x00072308
		public virtual void OnFiredAsProjectile(Projectile projectile)
		{
		}

		// Token: 0x06000B5A RID: 2906 RVA: 0x0007410A File Offset: 0x0007230A
		public virtual bool OnHitAsProjectile(CellFace? cellFace, ComponentBody componentBody, WorldItem worldItem)
		{
			return false;
		}

		// Token: 0x06000B5B RID: 2907 RVA: 0x0007410D File Offset: 0x0007230D
		public virtual void OnHitByProjectile(CellFace cellFace, WorldItem worldItem)
		{
		}

		// Token: 0x06000B5C RID: 2908 RVA: 0x0007410F File Offset: 0x0007230F
		public virtual int GetProcessInventoryItemCapacity(IInventory inventory, int slotIndex, int value)
		{
			return 0;
		}

		// Token: 0x06000B5D RID: 2909 RVA: 0x00074112 File Offset: 0x00072312
		public virtual void ProcessInventoryItem(IInventory inventory, int slotIndex, int value, int count, int processCount, out int processedValue, out int processedCount)
		{
			throw new InvalidOperationException("Cannot process items.");
		}

		// Token: 0x06000B5E RID: 2910 RVA: 0x0007411E File Offset: 0x0007231E
		public override void Load(ValuesDictionary valuesDictionary)
		{
			this.SubsystemTerrain = base.Project.FindSubsystem<SubsystemTerrain>(true);
		}
	}
}
