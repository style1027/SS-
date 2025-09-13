using System;
using Engine;
using Game.NetWork;
using Game.NetWork.Packages;
using TemplatesDatabase;

namespace Game
{
	// Token: 0x020001C1 RID: 449
	public class SubsystemCraftingTableBlockBehavior : SubsystemBlockBehavior
	{
		// Token: 0x17000085 RID: 133
		// (get) Token: 0x06000BDC RID: 3036 RVA: 0x000779B5 File Offset: 0x00075BB5
		public override int[] HandledBlocks
		{
			get
			{
				return new int[]
				{
					27
				};
			}
		}

		// Token: 0x06000BDD RID: 3037 RVA: 0x000779C2 File Offset: 0x00075BC2
		public override void OnBlockAdded(int value, int oldValue, int x, int y, int z, ComponentMiner miner)
		{
			this.m_subsystemBlockEntities.CreateBlockEntity("CraftingTable", new Point3(x, y, z), miner);
		}

		// Token: 0x06000BDE RID: 3038 RVA: 0x000779E0 File Offset: 0x00075BE0
		public override void OnBlockRemoved(int value, int newValue, int x, int y, int z)
		{
			ComponentBlockEntity blockEntity = base.SubsystemTerrain.Project.FindSubsystem<SubsystemBlockEntities>(true).GetBlockEntity(x, y, z);
			if (blockEntity != null)
			{
				Vector3 position = new Vector3((float)x, (float)y, (float)z) + new Vector3(0.5f);
				foreach (IInventory item in blockEntity.Entity.FindComponents<IInventory>())
				{
					item.DropAllItems(position);
				}
				base.SubsystemTerrain.Project.RemoveEntity(blockEntity.Entity, true);
			}
		}

		// Token: 0x06000BDF RID: 3039 RVA: 0x00077A90 File Offset: 0x00075C90
		public override bool OnInteract(TerrainRaycastResult raycastResult, ComponentMiner componentMiner)
		{
			if (CommonLib.WorkType == WorkType.Client && CommonLib.MainPlayer == componentMiner.ComponentPlayer)
			{
				IPackage package = new BlockEditPackage(new Point3(raycastResult.CellFace.X, raycastResult.CellFace.Y, raycastResult.CellFace.Z), BlockEditPackage.EventType.OpenInventoryByPoint);
				CommonLib.Net.QueuePackage(package);
				return true;
			}
			ComponentBlockEntity blockEntity = base.SubsystemTerrain.Project.FindSubsystem<SubsystemBlockEntities>(true).GetBlockEntity(raycastResult.CellFace.X, raycastResult.CellFace.Y, raycastResult.CellFace.Z);
			if (blockEntity != null && componentMiner.ComponentPlayer != null)
			{
				if (componentMiner.ComponentPlayer.PlayerData.IsMainPlayer)
				{
					ComponentCraftingTable componentCraftingTable = blockEntity.Entity.FindComponent<ComponentCraftingTable>(true);
					componentMiner.ComponentPlayer.ComponentGui.ModalPanelWidget = new CraftingTableWidget(componentMiner.Inventory, componentCraftingTable);
					AudioManager.PlaySound("Audio/UI/ButtonClick", 1f, 0f, 0f);
				}
				return true;
			}
			return false;
		}

		// Token: 0x06000BE0 RID: 3040 RVA: 0x00077B86 File Offset: 0x00075D86
		public override void Load(ValuesDictionary valuesDictionary)
		{
			base.Load(valuesDictionary);
			this.m_subsystemBlockEntities = base.Project.FindSubsystem<SubsystemBlockEntities>();
		}

		// Token: 0x04000797 RID: 1943
		public SubsystemBlockEntities m_subsystemBlockEntities;
	}
}
