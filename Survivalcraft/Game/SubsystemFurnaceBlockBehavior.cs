using System;
using System.Collections.Generic;
using Engine;
using Game.NetWork;
using Game.NetWork.Packages;
using TemplatesDatabase;

namespace Game
{
	// Token: 0x020001D3 RID: 467
	public class SubsystemFurnaceBlockBehavior : SubsystemBlockBehavior, IUpdateable
	{
		// Token: 0x170000A2 RID: 162
		// (get) Token: 0x06000DAC RID: 3500 RVA: 0x00088D48 File Offset: 0x00086F48
		public override int[] HandledBlocks
		{
			get
			{
				return new int[]
				{
					64,
					65
				};
			}
		}

		// Token: 0x170000A3 RID: 163
		// (get) Token: 0x06000DAD RID: 3501 RVA: 0x00088D5A File Offset: 0x00086F5A
		public UpdateOrder UpdateOrder
		{
			get
			{
				return UpdateOrder.Default;
			}
		}

		// Token: 0x06000DAE RID: 3502 RVA: 0x00088D60 File Offset: 0x00086F60
		public override void OnBlockAdded(int value, int oldValue, int x, int y, int z, ComponentMiner miner)
		{
			if (Terrain.ExtractContents(oldValue) != 64 && Terrain.ExtractContents(oldValue) != 65)
			{
				this.m_subsystemBlockEntities.CreateBlockEntity("Furnace", new Point3(x, y, z), miner);
			}
			int content = Terrain.ExtractContents(value);
			if (content == 65)
			{
				this.AddFire(value, x, y, z);
			}
		}

		// Token: 0x06000DAF RID: 3503 RVA: 0x00088DB5 File Offset: 0x00086FB5
		public override void OnBlockAdded(int value, int oldValue, int x, int y, int z)
		{
			if (Terrain.ExtractContents(value) == 65)
			{
				this.AddFire(value, x, y, z);
			}
		}

		// Token: 0x06000DB0 RID: 3504 RVA: 0x00088DD0 File Offset: 0x00086FD0
		public override void OnBlockRemoved(int value, int newValue, int x, int y, int z)
		{
			if (Terrain.ExtractContents(value) == 65)
			{
				this.RemoveFire(x, y, z);
			}
			if (CommonLib.WorkType == WorkType.Client)
			{
				return;
			}
			if (Terrain.ExtractContents(newValue) != 64 && Terrain.ExtractContents(newValue) != 65)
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
		}

		// Token: 0x06000DB1 RID: 3505 RVA: 0x00088EB8 File Offset: 0x000870B8
		public override void OnBlockGenerated(int value, int x, int y, int z, bool isLoaded)
		{
			if (Terrain.ExtractContents(value) == 65)
			{
				this.AddFire(value, x, y, z);
			}
		}

		// Token: 0x06000DB2 RID: 3506 RVA: 0x00088ED0 File Offset: 0x000870D0
		public override void OnChunkDiscarding(TerrainChunk chunk)
		{
			List<Point3> list = new List<Point3>();
			foreach (Point3 key in this.m_particleSystemsByCell.Keys)
			{
				if (key.X >= chunk.Origin.X && key.X < chunk.Origin.X + 16 && key.Z >= chunk.Origin.Y && key.Z < chunk.Origin.Y + 16)
				{
					list.Add(key);
				}
			}
			foreach (Point3 item in list)
			{
				this.RemoveFire(item.X, item.Y, item.Z);
			}
		}

		// Token: 0x06000DB3 RID: 3507 RVA: 0x00088FD4 File Offset: 0x000871D4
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
					ComponentFurnace componentFurnace = blockEntity.Entity.FindComponent<ComponentFurnace>(true);
					componentMiner.ComponentPlayer.ComponentGui.ModalPanelWidget = new FurnaceWidget(componentMiner.Inventory, componentFurnace);
					AudioManager.PlaySound("Audio/UI/ButtonClick", 1f, 0f, 0f);
				}
				return true;
			}
			return false;
		}

		// Token: 0x06000DB4 RID: 3508 RVA: 0x000890CA File Offset: 0x000872CA
		public override void OnNeighborBlockChanged(int x, int y, int z, int neighborX, int neighborY, int neighborZ)
		{
			base.OnNeighborBlockChanged(x, y, z, neighborX, neighborY, neighborZ);
		}

		// Token: 0x06000DB5 RID: 3509 RVA: 0x000890DB File Offset: 0x000872DB
		public override void Load(ValuesDictionary valuesDictionary)
		{
			base.Load(valuesDictionary);
			this.m_subsystemParticles = base.Project.FindSubsystem<SubsystemParticles>(true);
			this.m_subsystemBlockEntities = base.Project.FindSubsystem<SubsystemBlockEntities>();
		}

		// Token: 0x06000DB6 RID: 3510 RVA: 0x00089108 File Offset: 0x00087308
		public void AddFire(int value, int x, int y, int z)
		{
			Vector3 v = new Vector3(0.5f, 0.2f, 0.5f);
			float size = 0.15f;
			FireParticleSystem fireParticleSystem = new FireParticleSystem(new Vector3((float)x, (float)y, (float)z) + v, size, 16f);
			this.m_subsystemParticles.AddParticleSystem(fireParticleSystem);
			this.m_particleSystemsByCell[new Point3(x, y, z)] = fireParticleSystem;
		}

		// Token: 0x06000DB7 RID: 3511 RVA: 0x00089170 File Offset: 0x00087370
		public void RemoveFire(int x, int y, int z)
		{
			Point3 key = new Point3(x, y, z);
			FireParticleSystem particleSystem = this.m_particleSystemsByCell[key];
			this.m_subsystemParticles.RemoveParticleSystem(particleSystem);
			this.m_particleSystemsByCell.Remove(key);
		}

		// Token: 0x06000DB8 RID: 3512 RVA: 0x000891B0 File Offset: 0x000873B0
		public void Update(float dt)
		{
			if (Time.PeriodicEvent(0.1, 0.0) && CommonLib.WorkType == WorkType.Server)
			{
				List<ComponentFurnace> componentFurnaces = new List<ComponentFurnace>();
				SubsystemBlockEntities subsystemBlockEntities = base.Project.FindSubsystem<SubsystemBlockEntities>();
				foreach (KeyValuePair<Point3, ComponentBlockEntity> pair in subsystemBlockEntities.m_blockEntities)
				{
					ComponentFurnace furnace = pair.Value.Entity.FindComponent<ComponentFurnace>();
					if (furnace != null)
					{
						componentFurnaces.Add(furnace);
					}
				}
				if (componentFurnaces.Count > 0)
				{
					CommonLib.Net.QueuePackage(new ComponentFurnacePackage(componentFurnaces));
				}
			}
		}

		// Token: 0x04000826 RID: 2086
		public SubsystemParticles m_subsystemParticles;

		// Token: 0x04000827 RID: 2087
		public SubsystemBlockEntities m_subsystemBlockEntities;

		// Token: 0x04000828 RID: 2088
		public Dictionary<Point3, FireParticleSystem> m_particleSystemsByCell = new Dictionary<Point3, FireParticleSystem>();
	}
}
