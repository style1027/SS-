using System;
using Engine;
using Game.NetWork;
using Game.NetWork.Packages;
using TemplatesDatabase;

namespace Game
{
	// Token: 0x020001C4 RID: 452
	public class SubsystemDispenserBlockBehavior : SubsystemBlockBehavior
	{
		// Token: 0x1700008A RID: 138
		// (get) Token: 0x06000CF0 RID: 3312 RVA: 0x00080F6D File Offset: 0x0007F16D
		public override int[] HandledBlocks
		{
			get
			{
				return new int[]
				{
					216
				};
			}
		}

		// Token: 0x06000CF1 RID: 3313 RVA: 0x00080F80 File Offset: 0x0007F180
		public override void Load(ValuesDictionary valuesDictionary)
		{
			base.Load(valuesDictionary);
			this.m_subsystemTerrain = base.Project.FindSubsystem<SubsystemTerrain>(true);
			this.m_subsystemBlockEntities = base.Project.FindSubsystem<SubsystemBlockEntities>(true);
			this.m_subsystemGameInfo = base.Project.FindSubsystem<SubsystemGameInfo>(true);
			this.m_subsystemAudio = base.Project.FindSubsystem<SubsystemAudio>(true);
		}

		// Token: 0x06000CF2 RID: 3314 RVA: 0x00080FDC File Offset: 0x0007F1DC
		public override void OnBlockAdded(int value, int oldValue, int x, int y, int z, ComponentMiner miner)
		{
			this.m_subsystemBlockEntities.CreateBlockEntity("Dispenser", new Point3(x, y, z), miner);
		}

		// Token: 0x06000CF3 RID: 3315 RVA: 0x00080FFC File Offset: 0x0007F1FC
		public override void OnBlockRemoved(int value, int newValue, int x, int y, int z)
		{
			ComponentBlockEntity blockEntity = this.m_subsystemBlockEntities.GetBlockEntity(x, y, z);
			if (blockEntity != null)
			{
				Vector3 position = new Vector3((float)x, (float)y, (float)z) + new Vector3(0.5f);
				foreach (IInventory item in blockEntity.Entity.FindComponents<IInventory>())
				{
					item.DropAllItems(position);
				}
				base.Project.RemoveEntity(blockEntity.Entity, true);
			}
		}

		// Token: 0x06000CF4 RID: 3316 RVA: 0x0008109C File Offset: 0x0007F29C
		public override bool OnInteract(TerrainRaycastResult raycastResult, ComponentMiner componentMiner)
		{
			if (CommonLib.WorkType == WorkType.Client && CommonLib.MainPlayer == componentMiner.ComponentPlayer)
			{
				IPackage package = new BlockEditPackage(new Point3(raycastResult.CellFace.X, raycastResult.CellFace.Y, raycastResult.CellFace.Z), BlockEditPackage.EventType.OpenInventoryByPoint);
				CommonLib.Net.QueuePackage(package);
				return true;
			}
			if (this.m_subsystemGameInfo.WorldSettings.GameMode != GameMode.Adventure)
			{
				ComponentBlockEntity blockEntity = this.m_subsystemBlockEntities.GetBlockEntity(raycastResult.CellFace.X, raycastResult.CellFace.Y, raycastResult.CellFace.Z);
				if (blockEntity != null && componentMiner.ComponentPlayer != null)
				{
					if (componentMiner.ComponentPlayer.PlayerData.IsMainPlayer)
					{
						ComponentDispenser componentDispenser = blockEntity.Entity.FindComponent<ComponentDispenser>(true);
						componentMiner.ComponentPlayer.ComponentGui.ModalPanelWidget = new DispenserWidget(componentMiner.Inventory, componentDispenser);
						AudioManager.PlaySound("Audio/UI/ButtonClick", 1f, 0f, 0f);
					}
					return true;
				}
			}
			return false;
		}

		// Token: 0x06000CF5 RID: 3317 RVA: 0x000811A0 File Offset: 0x0007F3A0
		public override void OnHitByProjectile(CellFace cellFace, WorldItem worldItem)
		{
			if (worldItem.ToRemove)
			{
				return;
			}
			ComponentBlockEntity blockEntity = this.m_subsystemBlockEntities.GetBlockEntity(cellFace.X, cellFace.Y, cellFace.Z);
			if (blockEntity != null && DispenserBlock.GetAcceptsDrops(Terrain.ExtractData(this.m_subsystemTerrain.Terrain.GetCellValue(cellFace.X, cellFace.Y, cellFace.Z))))
			{
				ComponentDispenser inventory = blockEntity.Entity.FindComponent<ComponentDispenser>(true);
				Pickable pickable = worldItem as Pickable;
				int num = (pickable != null) ? pickable.Count : 1;
				int num2 = ComponentInventoryBase.AcquireItems(inventory, worldItem.Value, num);
				if (num2 < num)
				{
					this.m_subsystemAudio.PlaySound("Audio/PickableCollected", 1f, 0f, worldItem.Position, 3f, true);
				}
				if (num2 <= 0)
				{
					worldItem.ToRemove = true;
					return;
				}
				if (pickable != null)
				{
					pickable.Count = num2;
				}
			}
		}

		// Token: 0x040007B7 RID: 1975
		public SubsystemTerrain m_subsystemTerrain;

		// Token: 0x040007B8 RID: 1976
		public SubsystemBlockEntities m_subsystemBlockEntities;

		// Token: 0x040007B9 RID: 1977
		public SubsystemGameInfo m_subsystemGameInfo;

		// Token: 0x040007BA RID: 1978
		public SubsystemAudio m_subsystemAudio;
	}
}
