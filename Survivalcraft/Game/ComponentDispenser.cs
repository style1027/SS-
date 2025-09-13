using System;
using Engine;
using Game.NetWork;
using GameEntitySystem;
using TemplatesDatabase;

namespace Game
{
	// Token: 0x02000228 RID: 552
	public class ComponentDispenser : ComponentInventoryBase
	{
		// Token: 0x06001233 RID: 4659 RVA: 0x000B0F70 File Offset: 0x000AF170
		public void Dispense()
		{
			Point3 coordinates = this.m_componentBlockEntity.Coordinates;
			int data = Terrain.ExtractData(this.m_subsystemTerrain.Terrain.GetCellValue(coordinates.X, coordinates.Y, coordinates.Z));
			int direction = DispenserBlock.GetDirection(data);
			DispenserBlock.Mode mode = DispenserBlock.GetMode(data);
			int num = 0;
			while (num < this.SlotsCount)
			{
				int slotValue = this.GetSlotValue(num);
				int slotCount = this.GetSlotCount(num);
				if (slotValue == 0 || slotCount <= 0)
				{
					num++;
				}
				else
				{
					if (CommonLib.WorkType == WorkType.Client)
					{
						int num2 = (this.GetSlotCount(num) > 0) ? 1 : 0;
						for (int i = 0; i < num2; i++)
						{
							this.DispenseItem(coordinates, direction, slotValue, mode);
						}
						return;
					}
					int num3 = this.RemoveSlotItems(num, 1);
					for (int j = 0; j < num3; j++)
					{
						this.DispenseItem(coordinates, direction, slotValue, mode);
					}
					return;
				}
			}
		}

		// Token: 0x06001234 RID: 4660 RVA: 0x000B104C File Offset: 0x000AF24C
		public override void Load(ValuesDictionary valuesDictionary, IdToEntityMap idToEntityMap)
		{
			base.Load(valuesDictionary, idToEntityMap);
			this.m_subsystemTerrain = base.Project.FindSubsystem<SubsystemTerrain>(true);
			this.m_subsystemAudio = base.Project.FindSubsystem<SubsystemAudio>(true);
			this.m_subsystemPickables = base.Project.FindSubsystem<SubsystemPickables>(true);
			this.m_subsystemProjectiles = base.Project.FindSubsystem<SubsystemProjectiles>(true);
			this.m_componentBlockEntity = base.Entity.FindComponent<ComponentBlockEntity>(true);
		}

		// Token: 0x06001235 RID: 4661 RVA: 0x000B10BC File Offset: 0x000AF2BC
		public void DispenseItem(Point3 point, int face, int value, DispenserBlock.Mode mode)
		{
			Vector3 vector = CellFace.FaceToVector3(face);
			Vector3 position = new Vector3((float)point.X + 0.5f, (float)point.Y + 0.5f, (float)point.Z + 0.5f) + 0.6f * vector;
			if (mode == DispenserBlock.Mode.Dispense)
			{
				float s = 1.8f;
				this.m_subsystemPickables.AddPickable(value, 1, position, new Vector3?(s * (vector + this.m_random.Vector3(0.2f))), null);
				this.m_subsystemAudio.PlaySound("Audio/DispenserDispense", 1f, 0f, new Vector3(position.X, position.Y, position.Z), 3f, true);
				return;
			}
			float s2 = this.m_random.Float(39f, 41f);
			if (this.m_subsystemProjectiles.FireProjectile(value, position, s2 * (vector + this.m_random.Vector3(0.025f) + new Vector3(0f, 0.05f, 0f)), Vector3.Zero, (this.m_componentBlockEntity.OwnPlayerData == null) ? null : this.m_componentBlockEntity.OwnPlayerData.ComponentPlayer) != null)
			{
				this.m_subsystemAudio.PlaySound("Audio/DispenserShoot", 1f, 0f, new Vector3(position.X, position.Y, position.Z), 4f, true);
				return;
			}
			this.DispenseItem(point, face, value, DispenserBlock.Mode.Dispense);
		}

		// Token: 0x04000B39 RID: 2873
		public SubsystemTerrain m_subsystemTerrain;

		// Token: 0x04000B3A RID: 2874
		public SubsystemAudio m_subsystemAudio;

		// Token: 0x04000B3B RID: 2875
		public SubsystemPickables m_subsystemPickables;

		// Token: 0x04000B3C RID: 2876
		public SubsystemProjectiles m_subsystemProjectiles;

		// Token: 0x04000B3D RID: 2877
		public ComponentBlockEntity m_componentBlockEntity;
	}
}
