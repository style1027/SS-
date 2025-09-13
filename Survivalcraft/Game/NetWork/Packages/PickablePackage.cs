using System;
using System.Collections.Generic;
using Engine;

namespace Game.NetWork.Packages
{
	// Token: 0x0200048E RID: 1166
	public class PickablePackage : IPackage
	{
		// Token: 0x1700070F RID: 1807
		// (get) Token: 0x060028E4 RID: 10468 RVA: 0x001505DC File Offset: 0x0014E7DC
		public byte ID
		{
			get
			{
				return 5;
			}
		}

		// Token: 0x17000710 RID: 1808
		// (get) Token: 0x060028E5 RID: 10469 RVA: 0x001505DF File Offset: 0x0014E7DF
		// (set) Token: 0x060028E6 RID: 10470 RVA: 0x001505E7 File Offset: 0x0014E7E7
		public Client To { get; set; }

		// Token: 0x17000711 RID: 1809
		// (get) Token: 0x060028E7 RID: 10471 RVA: 0x001505F0 File Offset: 0x0014E7F0
		// (set) Token: 0x060028E8 RID: 10472 RVA: 0x001505F8 File Offset: 0x0014E7F8
		public Client Except { get; set; }

		// Token: 0x17000712 RID: 1810
		// (get) Token: 0x060028E9 RID: 10473 RVA: 0x00150601 File Offset: 0x0014E801
		// (set) Token: 0x060028EA RID: 10474 RVA: 0x00150609 File Offset: 0x0014E809
		public Client From { get; set; }

		// Token: 0x17000713 RID: 1811
		// (get) Token: 0x060028EB RID: 10475 RVA: 0x00150612 File Offset: 0x0014E812
		public ClientState MinNeedState
		{
			get
			{
				return ClientState.ProjectLoaded;
			}
		}

		// Token: 0x060028EC RID: 10476 RVA: 0x00150615 File Offset: 0x0014E815
		public PickablePackage()
		{
		}

		// Token: 0x060028ED RID: 10477 RVA: 0x00150628 File Offset: 0x0014E828
		public PickablePackage(List<Pickable> pickables, PickablePackage.PickType type = PickablePackage.PickType.Update)
		{
			this.m_type = type;
			this.m_pickables.AddRange(pickables);
		}

		// Token: 0x060028EE RID: 10478 RVA: 0x00150650 File Offset: 0x0014E850
		public PickablePackage(Pickable pickable, PickablePackage.PickType pickType)
		{
			this.m_id = pickable.Id;
			this.m_value = pickable.Value;
			this.m_count = (byte)pickable.Count;
			this.m_position = pickable.Position;
			this.m_velocity = pickable.Velocity;
			this.m_getPlayer = pickable.GetPickPlayer;
			this.stuckMatrix = pickable.StuckMatrix;
			this.m_flyToPosition = pickable.FlyToPosition;
			this.m_type = pickType;
			this.PlaySound = pickable.PlaySound;
		}

		// Token: 0x060028EF RID: 10479 RVA: 0x001506E2 File Offset: 0x0014E8E2
		public PickablePackage(ushort pickId)
		{
			this.m_id = pickId;
			this.m_type = PickablePackage.PickType.Delete;
		}

		// Token: 0x060028F0 RID: 10480 RVA: 0x00150704 File Offset: 0x0014E904
		public void WriteData(PackageStreamWriter writer)
		{
			SubsystemPickables subsystemPickables = GameManager.Project.FindSubsystem<SubsystemPickables>();
			writer.WriteEnum<PickablePackage.PickType>(this.m_type);
			switch (this.m_type)
			{
			case PickablePackage.PickType.Create:
				writer.Write(this.m_id);
				writer.Write(this.m_count);
				writer.Write(this.m_value);
				writer.Write(this.m_position);
				writer.Write(this.m_velocity);
				writer.Write(this.stuckMatrix);
				return;
			case PickablePackage.PickType.Update:
				writer.Write(this.m_pickables.Count);
				for (int i = 0; i < this.m_pickables.Count; i++)
				{
					Pickable t = this.m_pickables[i];
					writer.Write(t.Id);
					writer.Write(t.Position);
				}
				return;
			case PickablePackage.PickType.Delete:
				writer.Write(this.m_id);
				writer.Write(this.PlaySound);
				return;
			case PickablePackage.PickType.RequestSync:
				goto IL_1F7;
			case PickablePackage.PickType.SetFlyToPosition:
				writer.Write(this.m_id);
				writer.Write(this.m_flyToPosition.Value);
				return;
			case PickablePackage.PickType.CreateList:
				writer.Write(this.m_pickables.Count);
				using (List<Pickable>.Enumerator enumerator = this.m_pickables.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						Pickable pickable = enumerator.Current;
						writer.Write(pickable.Id);
						writer.Write(pickable.Count);
						writer.Write(pickable.Value);
						writer.Write(pickable.Position);
						writer.Write(pickable.Velocity);
						writer.Write(pickable.StuckMatrix);
					}
					return;
				}
				break;
			case PickablePackage.PickType.DeleteList:
				break;
			case PickablePackage.PickType.SyncList:
			{
				ReadOnlyList<Pickable> pickables = subsystemPickables.Pickables;
				writer.Write(pickables.Count);
				foreach (Pickable pickable2 in pickables)
				{
					writer.Write(pickable2.Id);
					writer.Write(pickable2.Count);
					writer.Write(pickable2.Value);
					writer.Write(pickable2.Position);
					writer.Write(pickable2.Velocity);
					writer.Write(pickable2.StuckMatrix);
				}
				return;
			}
			default:
				return;
			}
			writer.Write(this.m_pickables.Count);
			using (List<Pickable>.Enumerator enumerator3 = this.m_pickables.GetEnumerator())
			{
				while (enumerator3.MoveNext())
				{
					Pickable pickable3 = enumerator3.Current;
					writer.Write(pickable3.Id);
				}
				return;
			}
			IL_1F7:
			writer.Write(this.m_id);
		}

		// Token: 0x060028F1 RID: 10481 RVA: 0x001509D0 File Offset: 0x0014EBD0
		public void ReadData(PackageStreamReader reader)
		{
			this.m_type = reader.ReadEnum<PickablePackage.PickType>();
			switch (this.m_type)
			{
			case PickablePackage.PickType.Create:
				this.m_id = reader.ReadUInt16();
				this.m_count = reader.ReadByte();
				this.m_value = reader.ReadInt32();
				this.m_position = reader.ReadVector3();
				this.m_velocity = reader.ReadVector3();
				this.stuckMatrix = reader.ReadMatrixNullable();
				return;
			case PickablePackage.PickType.Update:
			{
				int count = reader.ReadInt32();
				for (int i = 0; i < count; i++)
				{
					Pickable pickable = new Pickable();
					pickable.Id = reader.ReadUInt16();
					pickable.Position = reader.ReadVector3();
					this.m_pickables.Add(pickable);
				}
				return;
			}
			case PickablePackage.PickType.Delete:
				this.m_id = reader.ReadUInt16();
				this.PlaySound = reader.ReadBoolean();
				return;
			case PickablePackage.PickType.RequestSync:
				this.m_id = reader.ReadUInt16();
				return;
			case PickablePackage.PickType.SetFlyToPosition:
				this.m_id = reader.ReadUInt16();
				this.m_flyToPosition = new Vector3?(reader.ReadVector3());
				return;
			case PickablePackage.PickType.CreateList:
			{
				int count2 = reader.ReadInt32();
				for (int j = 0; j < count2; j++)
				{
					Pickable pickable2 = new Pickable();
					pickable2.Id = reader.ReadUInt16();
					pickable2.Count = reader.ReadInt32();
					pickable2.Value = reader.ReadInt32();
					pickable2.Position = reader.ReadVector3();
					pickable2.Velocity = reader.ReadVector3();
					pickable2.StuckMatrix = reader.ReadMatrixNullable();
					this.m_pickables.Add(pickable2);
				}
				return;
			}
			case PickablePackage.PickType.DeleteList:
			{
				int count3 = reader.ReadInt32();
				for (int k = 0; k < count3; k++)
				{
					Pickable pickable3 = new Pickable();
					pickable3.Id = reader.ReadUInt16();
					this.m_pickables.Add(pickable3);
				}
				return;
			}
			case PickablePackage.PickType.SyncList:
			{
				int count4 = reader.ReadInt32();
				for (int l = 0; l < count4; l++)
				{
					Pickable pickable4 = new Pickable();
					pickable4.Id = reader.ReadUInt16();
					pickable4.Count = reader.ReadInt32();
					pickable4.Value = reader.ReadInt32();
					pickable4.Position = reader.ReadVector3();
					pickable4.Velocity = reader.ReadVector3();
					pickable4.StuckMatrix = reader.ReadMatrixNullable();
					this.m_pickables.Add(pickable4);
				}
				return;
			}
			default:
				return;
			}
		}

		// Token: 0x060028F2 RID: 10482 RVA: 0x00150C14 File Offset: 0x0014EE14
		public void Handle(ProjectNet projectNet, NetNode netNode, bool isServer)
		{
			SubsystemPickables subsystemPickable = projectNet.FindSubsystem<SubsystemPickables>();
			switch (this.m_type)
			{
			case PickablePackage.PickType.Create:
			{
				Pickable tmp = subsystemPickable.Pickables.Find((Pickable p) => p.Id == this.m_id);
				if (tmp != null)
				{
					tmp.Value = this.m_value;
					tmp.Count = (int)this.m_count;
					tmp.Velocity = this.m_velocity;
					tmp.StuckMatrix = this.stuckMatrix;
					return;
				}
				subsystemPickable.CreatePickable(new ushort?(this.m_id), this.m_value, (int)this.m_count, this.m_position, new Vector3?(this.m_velocity), this.stuckMatrix);
				return;
			}
			case PickablePackage.PickType.Update:
				using (List<Pickable>.Enumerator enumerator = this.m_pickables.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						Pickable c = enumerator.Current;
						subsystemPickable.PickableAction(c.Id, delegate(Pickable pick)
						{
							pick.Position = c.Position;
						}, true);
					}
				}
				using (ReadOnlyList<Pickable>.Enumerator enumerator2 = subsystemPickable.Pickables.GetEnumerator())
				{
					while (enumerator2.MoveNext())
					{
						Pickable c = enumerator2.Current;
						if (this.m_pickables.Find((Pickable x) => x.Id == c.Id) == null)
						{
							subsystemPickable.m_pickablesToRemove.Add(c);
						}
					}
					return;
				}
				break;
			case PickablePackage.PickType.Delete:
				break;
			case PickablePackage.PickType.RequestSync:
				if (!subsystemPickable.PickableAction(this.m_id, delegate(Pickable pick)
				{
					netNode.QueuePackage(new PickablePackage(pick, PickablePackage.PickType.Create)
					{
						To = this.From
					});
				}, true))
				{
					netNode.QueuePackage(new PickablePackage(this.m_id)
					{
						To = this.From
					});
					return;
				}
				return;
			case PickablePackage.PickType.SetFlyToPosition:
				subsystemPickable.PickableAction(this.m_id, delegate(Pickable pick)
				{
					pick.FlyToPosition = this.m_flyToPosition;
				}, true);
				return;
			case PickablePackage.PickType.CreateList:
			case PickablePackage.PickType.SyncList:
				if (!isServer)
				{
					using (List<Pickable>.Enumerator enumerator3 = this.m_pickables.GetEnumerator())
					{
						while (enumerator3.MoveNext())
						{
							Pickable pickable = enumerator3.Current;
							subsystemPickable.CreatePickable(new ushort?(pickable.Id), pickable.Value, pickable.Count, pickable.Position, new Vector3?(pickable.Velocity), pickable.StuckMatrix);
						}
						return;
					}
					goto IL_2BC;
				}
				return;
			case PickablePackage.PickType.DeleteList:
				goto IL_2BC;
			default:
				return;
			}
			bool flag = subsystemPickable.PickableAction(this.m_id, delegate(Pickable pick)
			{
				if (this.PlaySound)
				{
					subsystemPickable.PlayPickableCollectedSound(pick);
				}
				subsystemPickable.m_pickables.Remove(pick);
			}, false);
			return;
			IL_2BC:
			if (!isServer)
			{
				Action<Pickable> <>9__6;
				foreach (Pickable pickable2 in this.m_pickables)
				{
					SubsystemPickables subsystemPickable2 = subsystemPickable;
					ushort id = pickable2.Id;
					Action<Pickable> action;
					if ((action = <>9__6) == null)
					{
						action = (<>9__6 = delegate(Pickable pick)
						{
							subsystemPickable.m_pickables.Remove(pick);
						});
					}
					flag = subsystemPickable2.PickableAction(id, action, false);
				}
			}
		}

		// Token: 0x04001B1C RID: 6940
		public PickablePackage.PickType m_type;

		// Token: 0x04001B1D RID: 6941
		public ushort m_id;

		// Token: 0x04001B1E RID: 6942
		public int m_value;

		// Token: 0x04001B1F RID: 6943
		public byte m_count;

		// Token: 0x04001B20 RID: 6944
		public Vector3 m_position;

		// Token: 0x04001B21 RID: 6945
		public Vector3 m_velocity;

		// Token: 0x04001B22 RID: 6946
		public Vector3? m_flyToPosition;

		// Token: 0x04001B23 RID: 6947
		public byte? m_getPlayer;

		// Token: 0x04001B24 RID: 6948
		public Vector3 m_positionFix;

		// Token: 0x04001B25 RID: 6949
		public float m_distance;

		// Token: 0x04001B26 RID: 6950
		public Matrix? stuckMatrix;

		// Token: 0x04001B27 RID: 6951
		public bool PlaySound;

		// Token: 0x04001B28 RID: 6952
		public List<Pickable> m_pickables = new List<Pickable>();

		// Token: 0x0200079D RID: 1949
		public enum PickType
		{
			// Token: 0x0400257D RID: 9597
			Create,
			// Token: 0x0400257E RID: 9598
			Update,
			// Token: 0x0400257F RID: 9599
			Delete,
			// Token: 0x04002580 RID: 9600
			RequestSync,
			// Token: 0x04002581 RID: 9601
			SetFlyToPosition,
			// Token: 0x04002582 RID: 9602
			CreateList,
			// Token: 0x04002583 RID: 9603
			DeleteList,
			// Token: 0x04002584 RID: 9604
			SyncList
		}
	}
}
