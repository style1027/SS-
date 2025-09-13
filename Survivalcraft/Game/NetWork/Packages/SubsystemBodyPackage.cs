using System;
using System.Collections.Generic;
using Engine;

namespace Game.NetWork.Packages
{
	// Token: 0x02000490 RID: 1168
	public class SubsystemBodyPackage : IPackage
	{
		// Token: 0x17000719 RID: 1817
		// (get) Token: 0x06002905 RID: 10501 RVA: 0x00151718 File Offset: 0x0014F918
		public byte ID
		{
			get
			{
				return 6;
			}
		}

		// Token: 0x1700071A RID: 1818
		// (get) Token: 0x06002906 RID: 10502 RVA: 0x0015171B File Offset: 0x0014F91B
		// (set) Token: 0x06002907 RID: 10503 RVA: 0x00151723 File Offset: 0x0014F923
		public Client To { get; set; }

		// Token: 0x1700071B RID: 1819
		// (get) Token: 0x06002908 RID: 10504 RVA: 0x0015172C File Offset: 0x0014F92C
		// (set) Token: 0x06002909 RID: 10505 RVA: 0x00151734 File Offset: 0x0014F934
		public Client Except { get; set; }

		// Token: 0x1700071C RID: 1820
		// (get) Token: 0x0600290A RID: 10506 RVA: 0x0015173D File Offset: 0x0014F93D
		// (set) Token: 0x0600290B RID: 10507 RVA: 0x00151745 File Offset: 0x0014F945
		public Client From { get; set; }

		// Token: 0x1700071D RID: 1821
		// (get) Token: 0x0600290C RID: 10508 RVA: 0x0015174E File Offset: 0x0014F94E
		public ClientState MinNeedState
		{
			get
			{
				return ClientState.Playing;
			}
		}

		// Token: 0x0600290D RID: 10509 RVA: 0x00151751 File Offset: 0x0014F951
		public SubsystemBodyPackage()
		{
		}

		// Token: 0x0600290E RID: 10510 RVA: 0x00151764 File Offset: 0x0014F964
		public SubsystemBodyPackage(List<ComponentBody> bodies)
		{
			this.m_eventType = SubsystemBodyPackage.EventType.BodyUpdate;
			foreach (ComponentBody b in bodies)
			{
				this.AddItem(b);
			}
		}

		// Token: 0x0600290F RID: 10511 RVA: 0x001517CC File Offset: 0x0014F9CC
		public void AddItem(ComponentBody body)
		{
			SubsystemBodyPackage.BodyItem bodyItem = default(SubsystemBodyPackage.BodyItem);
			bodyItem.CreatureId = body.Entity.EntityId;
			if (body.SendPosition != null)
			{
				bodyItem.changeFlag |= SubsystemBodyPackage.ChangeFlag.PositionChange;
				bodyItem.Position = body.SendPosition.Value;
			}
			if (body.SendRotation != null)
			{
				bodyItem.changeFlag |= SubsystemBodyPackage.ChangeFlag.RotationChange;
				bodyItem.Rotation = body.SendRotation.Value;
			}
			if (body.SendVelocity != null)
			{
				bodyItem.changeFlag |= SubsystemBodyPackage.ChangeFlag.VelocityChange;
				bodyItem.Velocity = body.SendVelocity.Value;
			}
			if (body.Locomotion != null)
			{
				if (body.Locomotion.SendLookAngles != null)
				{
					bodyItem.changeFlag |= SubsystemBodyPackage.ChangeFlag.LookAnglesChange;
					bodyItem.LookAngles = body.Locomotion.SendLookAngles.Value;
				}
				if (body.Locomotion.FlyOrderChange)
				{
					bodyItem.changeFlag |= SubsystemBodyPackage.ChangeFlag.FlyOrderChange;
					bodyItem.FlyOrder = body.Locomotion.LastFlyOrder;
				}
			}
			this.m_bodyList.Add(bodyItem);
		}

		// Token: 0x06002910 RID: 10512 RVA: 0x001518E9 File Offset: 0x0014FAE9
		public SubsystemBodyPackage(ComponentBody body, Vector3 vector)
		{
			this.CreatureId = body.Entity.EntityId;
			this.m_eventType = SubsystemBodyPackage.EventType.ApplyImpulse;
			this.m_Impulse = vector;
		}

		// Token: 0x06002911 RID: 10513 RVA: 0x0015191C File Offset: 0x0014FB1C
		public SubsystemBodyPackage(ComponentBody from, ComponentBody target, Vector3 velocity)
		{
			this.m_eventType = SubsystemBodyPackage.EventType.HandleAxisCollision;
			this.CreatureId = from.Entity.EntityId;
			this.TargetCreatureId = target.Entity.EntityId;
			this.m_Impulse = velocity;
		}

		// Token: 0x06002912 RID: 10514 RVA: 0x0015196C File Offset: 0x0014FB6C
		private SubsystemBodyPackage.BodyItem ReadItem(PackageStreamReader reader)
		{
			SubsystemBodyPackage.BodyItem bodyItem = new SubsystemBodyPackage.BodyItem
			{
				changeFlag = reader.ReadEnum<SubsystemBodyPackage.ChangeFlag>(),
				CreatureId = reader.ReadUInt16()
			};
			if (bodyItem.changeFlag.HasFlag(SubsystemBodyPackage.ChangeFlag.PositionChange))
			{
				bodyItem.Position = reader.ReadVector3();
			}
			if (bodyItem.changeFlag.HasFlag(SubsystemBodyPackage.ChangeFlag.RotationChange))
			{
				bodyItem.Rotation = reader.ReadQuaternion();
			}
			if (bodyItem.changeFlag.HasFlag(SubsystemBodyPackage.ChangeFlag.VelocityChange))
			{
				bodyItem.Velocity = reader.ReadVector3();
			}
			if (bodyItem.changeFlag.HasFlag(SubsystemBodyPackage.ChangeFlag.LookAnglesChange))
			{
				bodyItem.LookAngles = reader.ReadVector2();
			}
			if (bodyItem.changeFlag.HasFlag(SubsystemBodyPackage.ChangeFlag.FlyOrderChange))
			{
				bodyItem.FlyOrder = reader.ReadVector3Nullable();
			}
			return bodyItem;
		}

		// Token: 0x06002913 RID: 10515 RVA: 0x00151A58 File Offset: 0x0014FC58
		private void WriteItem(PackageStreamWriter writer, SubsystemBodyPackage.BodyItem bodyItem)
		{
			writer.WriteEnum<SubsystemBodyPackage.ChangeFlag>(bodyItem.changeFlag);
			writer.Write(bodyItem.CreatureId);
			if (bodyItem.changeFlag.HasFlag(SubsystemBodyPackage.ChangeFlag.PositionChange))
			{
				writer.Write(bodyItem.Position);
			}
			if (bodyItem.changeFlag.HasFlag(SubsystemBodyPackage.ChangeFlag.RotationChange))
			{
				writer.Write(bodyItem.Rotation);
			}
			if (bodyItem.changeFlag.HasFlag(SubsystemBodyPackage.ChangeFlag.VelocityChange))
			{
				writer.Write(bodyItem.Velocity);
			}
			if (bodyItem.changeFlag.HasFlag(SubsystemBodyPackage.ChangeFlag.LookAnglesChange))
			{
				writer.Write(bodyItem.LookAngles);
			}
			if (bodyItem.changeFlag.HasFlag(SubsystemBodyPackage.ChangeFlag.FlyOrderChange))
			{
				writer.Write(bodyItem.FlyOrder);
			}
		}

		// Token: 0x06002914 RID: 10516 RVA: 0x00151B34 File Offset: 0x0014FD34
		public void ReadData(PackageStreamReader reader)
		{
			this.m_eventType = reader.ReadEnum<SubsystemBodyPackage.EventType>();
			switch (this.m_eventType)
			{
			case SubsystemBodyPackage.EventType.BodyUpdate:
			{
				ushort cnt = reader.ReadUInt16();
				for (ushort i = 0; i < cnt; i += 1)
				{
					this.m_bodyList.Add(this.ReadItem(reader));
				}
				return;
			}
			case SubsystemBodyPackage.EventType.ApplyImpulse:
				this.CreatureId = reader.ReadUInt16();
				this.m_Impulse = reader.ReadVector3();
				return;
			case SubsystemBodyPackage.EventType.HandleAxisCollision:
				this.CreatureId = reader.ReadUInt16();
				this.TargetCreatureId = reader.ReadUInt16();
				this.m_Impulse = reader.ReadVector3();
				return;
			default:
				return;
			}
		}

		// Token: 0x06002915 RID: 10517 RVA: 0x00151BCC File Offset: 0x0014FDCC
		public void WriteData(PackageStreamWriter writer)
		{
			writer.WriteEnum<SubsystemBodyPackage.EventType>(this.m_eventType);
			switch (this.m_eventType)
			{
			case SubsystemBodyPackage.EventType.BodyUpdate:
				writer.Write((ushort)this.m_bodyList.Count);
				using (List<SubsystemBodyPackage.BodyItem>.Enumerator enumerator = this.m_bodyList.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						SubsystemBodyPackage.BodyItem i = enumerator.Current;
						this.WriteItem(writer, i);
					}
					return;
				}
				break;
			case SubsystemBodyPackage.EventType.ApplyImpulse:
				writer.Write(this.CreatureId);
				writer.Write(this.m_Impulse);
				return;
			case SubsystemBodyPackage.EventType.HandleAxisCollision:
				break;
			default:
				return;
			}
			writer.Write(this.CreatureId);
			writer.Write(this.TargetCreatureId);
			writer.Write(this.m_Impulse);
		}

		// Token: 0x06002916 RID: 10518 RVA: 0x00151C98 File Offset: 0x0014FE98
		public void Handle(ProjectNet projectNet, NetNode netNode, bool isServer)
		{
			SubsystemBodyPackage.<>c__DisplayClass34_0 CS$<>8__locals1 = new SubsystemBodyPackage.<>c__DisplayClass34_0();
			CS$<>8__locals1.projectNet = projectNet;
			CS$<>8__locals1.<>4__this = this;
			switch (this.m_eventType)
			{
			case SubsystemBodyPackage.EventType.BodyUpdate:
			{
				SubsystemBodies bodies = CS$<>8__locals1.projectNet.FindSubsystem<SubsystemBodies>();
				List<ushort> ml = new List<ushort>();
				List<ComponentBody> rl = new List<ComponentBody>();
				using (List<SubsystemBodyPackage.BodyItem>.Enumerator enumerator = this.m_bodyList.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						SubsystemBodyPackage.BodyItem item = enumerator.Current;
						bodies.FindBodyByCreatureID(item.CreatureId, delegate(ComponentBody body)
						{
							if (item.changeFlag.HasFlag(SubsystemBodyPackage.ChangeFlag.PositionChange))
							{
								body.netPosition.SetNext(item.Position);
							}
							if (item.changeFlag.HasFlag(SubsystemBodyPackage.ChangeFlag.RotationChange))
							{
								body.netRotation.SetNext(item.Rotation);
							}
							if (item.changeFlag.HasFlag(SubsystemBodyPackage.ChangeFlag.VelocityChange))
							{
								body.netVelocity.SetNext(item.Velocity);
							}
							if (body.Locomotion != null)
							{
								if (item.changeFlag.HasFlag(SubsystemBodyPackage.ChangeFlag.LookAnglesChange))
								{
									body.Locomotion.NetLookAngles.SetNext(item.LookAngles);
								}
								if (item.changeFlag.HasFlag(SubsystemBodyPackage.ChangeFlag.FlyOrderChange))
								{
									body.Locomotion.LastFlyOrder = item.FlyOrder;
								}
							}
						}, delegate
						{
							ml.Add(item.CreatureId);
						});
					}
				}
				using (Dictionary<ComponentBody, Point2>.KeyCollection.Enumerator enumerator2 = bodies.Bodies.GetEnumerator())
				{
					while (enumerator2.MoveNext())
					{
						ComponentBody item2 = enumerator2.Current;
						SubsystemBodyPackage.BodyItem? i = new SubsystemBodyPackage.BodyItem?(this.m_bodyList.Find((SubsystemBodyPackage.BodyItem x) => x.CreatureId == item2.Entity.EntityId));
						if (i == null)
						{
							rl.Add(item2);
						}
					}
				}
				if (ml.Count > 0)
				{
					netNode.QueuePackage(new EntityPackage(ml));
				}
				if (rl.Count <= 0)
				{
					return;
				}
				using (List<ComponentBody>.Enumerator enumerator3 = rl.GetEnumerator())
				{
					while (enumerator3.MoveNext())
					{
						ComponentBody b = enumerator3.Current;
						CS$<>8__locals1.projectNet.RemoveEntity(b.Entity, true);
					}
					return;
				}
				break;
			}
			case SubsystemBodyPackage.EventType.ApplyImpulse:
				CS$<>8__locals1.projectNet.FindSubsystem<SubsystemBodies>().FindBodyByCreatureID(this.CreatureId, delegate(ComponentBody body)
				{
					body.ApplyImpulseNet(CS$<>8__locals1.<>4__this.m_Impulse);
				}, null);
				return;
			case SubsystemBodyPackage.EventType.HandleAxisCollision:
				break;
			default:
				return;
			}
			CS$<>8__locals1.projectNet.FindSubsystem<SubsystemBodies>().FindBodyByCreatureID(this.CreatureId, delegate(ComponentBody from)
			{
				CS$<>8__locals1.projectNet.FindSubsystem<SubsystemBodies>().FindBodyByCreatureID(CS$<>8__locals1.<>4__this.TargetCreatureId, delegate(ComponentBody target)
				{
					target.Velocity = CS$<>8__locals1.<>4__this.m_Impulse;
					target.netVelocity.SetNext(CS$<>8__locals1.<>4__this.m_Impulse);
					Action<ComponentBody> collidedWithBody = from.CollidedWithBody;
					if (collidedWithBody != null)
					{
						collidedWithBody(target);
					}
					Action<ComponentBody> collidedWithBody2 = target.CollidedWithBody;
					if (collidedWithBody2 == null)
					{
						return;
					}
					collidedWithBody2(from);
				}, null);
			}, null);
		}

		// Token: 0x04001B3B RID: 6971
		public ushort CreatureId;

		// Token: 0x04001B3C RID: 6972
		public ushort TargetCreatureId;

		// Token: 0x04001B3D RID: 6973
		public Vector3 m_Impulse;

		// Token: 0x04001B3E RID: 6974
		public SubsystemBodyPackage.EventType m_eventType;

		// Token: 0x04001B3F RID: 6975
		public ComponentModel CreatureModel;

		// Token: 0x04001B40 RID: 6976
		private List<SubsystemBodyPackage.BodyItem> m_bodyList = new List<SubsystemBodyPackage.BodyItem>();

		// Token: 0x020007A4 RID: 1956
		public enum EventType
		{
			// Token: 0x0400259C RID: 9628
			BodyUpdate,
			// Token: 0x0400259D RID: 9629
			ApplyImpulse,
			// Token: 0x0400259E RID: 9630
			HandleAxisCollision
		}

		// Token: 0x020007A5 RID: 1957
		private struct BodyItem
		{
			// Token: 0x0400259F RID: 9631
			public ushort CreatureId;

			// Token: 0x040025A0 RID: 9632
			public Vector3 Position;

			// Token: 0x040025A1 RID: 9633
			public Vector3 Velocity;

			// Token: 0x040025A2 RID: 9634
			public Quaternion Rotation;

			// Token: 0x040025A3 RID: 9635
			public Vector2 LookAngles;

			// Token: 0x040025A4 RID: 9636
			public Vector3? FlyOrder;

			// Token: 0x040025A5 RID: 9637
			public SubsystemBodyPackage.ChangeFlag changeFlag;
		}

		// Token: 0x020007A6 RID: 1958
		public enum ChangeFlag : byte
		{
			// Token: 0x040025A7 RID: 9639
			None,
			// Token: 0x040025A8 RID: 9640
			LookAnglesChange,
			// Token: 0x040025A9 RID: 9641
			FlyOrderChange,
			// Token: 0x040025AA RID: 9642
			PositionChange = 4,
			// Token: 0x040025AB RID: 9643
			RotationChange = 8,
			// Token: 0x040025AC RID: 9644
			VelocityChange = 16
		}
	}
}
