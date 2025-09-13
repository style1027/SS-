using System;
using Engine;
using Game.NetWork;
using Game.NetWork.Packages;
using TemplatesDatabase;

namespace Game
{
	// Token: 0x020001BF RID: 447
	public class SubsystemChestBlockBehavior : SubsystemBlockBehavior
	{
		// Token: 0x17000083 RID: 131
		// (get) Token: 0x06000BCA RID: 3018 RVA: 0x00077273 File Offset: 0x00075473
		public override int[] HandledBlocks
		{
			get
			{
				return new int[]
				{
					45
				};
			}
		}

		// Token: 0x06000BCB RID: 3019 RVA: 0x00077280 File Offset: 0x00075480
		public override void Load(ValuesDictionary valuesDictionary)
		{
			base.Load(valuesDictionary);
			this.m_subsystemBlockEntities = base.Project.FindSubsystem<SubsystemBlockEntities>(true);
			this.m_subsystemAudio = base.Project.FindSubsystem<SubsystemAudio>(true);
		}

		// Token: 0x06000BCC RID: 3020 RVA: 0x000772AD File Offset: 0x000754AD
		public override void OnBlockAdded(int value, int oldValue, int x, int y, int z, ComponentMiner miner)
		{
			this.m_subsystemBlockEntities.CreateBlockEntity("Chest", new Point3(x, y, z), miner);
		}

		// Token: 0x06000BCD RID: 3021 RVA: 0x000772CC File Offset: 0x000754CC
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

		// Token: 0x06000BCE RID: 3022 RVA: 0x0007736C File Offset: 0x0007556C
		public override bool OnInteract(TerrainRaycastResult raycastResult, ComponentMiner componentMiner)
		{
			if (CommonLib.WorkType == WorkType.Client && CommonLib.MainPlayer == componentMiner.ComponentPlayer)
			{
				IPackage package = new BlockEditPackage(new Point3(raycastResult.CellFace.X, raycastResult.CellFace.Y, raycastResult.CellFace.Z), BlockEditPackage.EventType.OpenInventoryByPoint);
				CommonLib.Net.QueuePackage(package);
				return true;
			}
			ComponentBlockEntity blockEntity = this.m_subsystemBlockEntities.GetBlockEntity(raycastResult.CellFace.X, raycastResult.CellFace.Y, raycastResult.CellFace.Z);
			if (blockEntity != null && componentMiner.ComponentPlayer != null)
			{
				if (componentMiner.ComponentPlayer.PlayerData.IsMainPlayer)
				{
					ComponentChest componentChest = blockEntity.Entity.FindComponent<ComponentChest>(true);
					componentMiner.ComponentPlayer.ComponentGui.ModalPanelWidget = new ChestWidget(componentMiner.Inventory, componentChest);
					AudioManager.PlaySound("Audio/UI/ButtonClick", 1f, 0f, 0f);
				}
				return true;
			}
			return false;
		}

		// Token: 0x06000BCF RID: 3023 RVA: 0x00077458 File Offset: 0x00075658
		public override void OnHitByProjectile(CellFace cellFace, WorldItem worldItem)
		{
			if (worldItem.ToRemove)
			{
				return;
			}
			ComponentBlockEntity blockEntity = this.m_subsystemBlockEntities.GetBlockEntity(cellFace.X, cellFace.Y, cellFace.Z);
			if (blockEntity != null)
			{
				ComponentChest inventory = blockEntity.Entity.FindComponent<ComponentChest>(true);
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

		// Token: 0x04000790 RID: 1936
		public SubsystemBlockEntities m_subsystemBlockEntities;

		// Token: 0x04000791 RID: 1937
		public SubsystemAudio m_subsystemAudio;
	}
}
