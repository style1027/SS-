using System;
using GameEntitySystem;

namespace Game.NetWork.Packages
{
	// Token: 0x0200047A RID: 1146
	public class ComponentBehaviorPackage : IPackage
	{
		// Token: 0x170006AB RID: 1707
		// (get) Token: 0x060027C8 RID: 10184 RVA: 0x0014C6FB File Offset: 0x0014A8FB
		public byte ID
		{
			get
			{
				return 17;
			}
		}

		// Token: 0x170006AC RID: 1708
		// (get) Token: 0x060027C9 RID: 10185 RVA: 0x0014C6FF File Offset: 0x0014A8FF
		// (set) Token: 0x060027CA RID: 10186 RVA: 0x0014C707 File Offset: 0x0014A907
		public Client To { get; set; }

		// Token: 0x170006AD RID: 1709
		// (get) Token: 0x060027CB RID: 10187 RVA: 0x0014C710 File Offset: 0x0014A910
		// (set) Token: 0x060027CC RID: 10188 RVA: 0x0014C718 File Offset: 0x0014A918
		public Client Except { get; set; }

		// Token: 0x170006AE RID: 1710
		// (get) Token: 0x060027CD RID: 10189 RVA: 0x0014C721 File Offset: 0x0014A921
		// (set) Token: 0x060027CE RID: 10190 RVA: 0x0014C729 File Offset: 0x0014A929
		public Client From { get; set; }

		// Token: 0x170006AF RID: 1711
		// (get) Token: 0x060027CF RID: 10191 RVA: 0x0014C732 File Offset: 0x0014A932
		public ClientState MinNeedState
		{
			get
			{
				return ClientState.Playing;
			}
		}

		// Token: 0x060027D0 RID: 10192 RVA: 0x0014C735 File Offset: 0x0014A935
		public ComponentBehaviorPackage()
		{
		}

		// Token: 0x060027D1 RID: 10193 RVA: 0x0014C73D File Offset: 0x0014A93D
		public ComponentBehaviorPackage(ComponentFishOutOfWaterBehavior fishOutOfWaterBehavior, bool isBend)
		{
			this.m_entityId = fishOutOfWaterBehavior.Entity.EntityId;
			this.eventType = ComponentBehaviorPackage.EventType.FishOutOfWater;
			this.m_rowLeft = isBend;
		}

		// Token: 0x060027D2 RID: 10194 RVA: 0x0014C764 File Offset: 0x0014A964
		public ComponentBehaviorPackage(ComponentChaseBehavior behavior, bool isChase)
		{
			this.m_entityId = behavior.Entity.EntityId;
			this.eventType = ComponentBehaviorPackage.EventType.ChaseBehavior;
			this.m_rowLeft = isChase;
		}

		// Token: 0x060027D3 RID: 10195 RVA: 0x0014C78B File Offset: 0x0014A98B
		public ComponentBehaviorPackage(ComponentCreatureSounds creatureSound, byte type, bool skip = false)
		{
			this.m_entityId = creatureSound.Entity.EntityId;
			this.eventType = ComponentBehaviorPackage.EventType.CreatureSound;
			this.m_type = type;
			this.m_rowLeft = skip;
		}

		// Token: 0x060027D4 RID: 10196 RVA: 0x0014C7B9 File Offset: 0x0014A9B9
		public ComponentBehaviorPackage(ComponentRandomPeckBehavior behavior, bool inRange)
		{
			this.m_entityId = behavior.Entity.EntityId;
			this.eventType = ComponentBehaviorPackage.EventType.RandomPeck;
			this.m_rowLeft = inRange;
		}

		// Token: 0x060027D5 RID: 10197 RVA: 0x0014C7E0 File Offset: 0x0014A9E0
		public ComponentBehaviorPackage(ComponentRandomFeedBehavior behavior, bool inRange)
		{
			this.m_entityId = behavior.Entity.EntityId;
			this.eventType = ComponentBehaviorPackage.EventType.RandomFeed;
			this.m_rowLeft = inRange;
		}

		// Token: 0x060027D6 RID: 10198 RVA: 0x0014C807 File Offset: 0x0014AA07
		public ComponentBehaviorPackage(ComponentEatPickableBehavior behavior, bool inRange)
		{
			this.m_entityId = behavior.Entity.EntityId;
			this.eventType = ComponentBehaviorPackage.EventType.EatPickable;
			this.m_rowLeft = inRange;
		}

		// Token: 0x060027D7 RID: 10199 RVA: 0x0014C82E File Offset: 0x0014AA2E
		public ComponentBehaviorPackage(ComponentDigInMudBehavior behavior, bool IsDigIn)
		{
			this.m_entityId = behavior.Entity.EntityId;
			this.eventType = ComponentBehaviorPackage.EventType.DigInMud;
			this.m_rowLeft = IsDigIn;
		}

		// Token: 0x060027D8 RID: 10200 RVA: 0x0014C855 File Offset: 0x0014AA55
		public ComponentBehaviorPackage(ComponentHumanModel componentModel)
		{
			this.eventType = ComponentBehaviorPackage.EventType.HumanRow;
			this.m_entityId = componentModel.Entity.EntityId;
			this.m_rowLeft = componentModel.m_rowLeft;
			this.m_rowRight = componentModel.m_rowRight;
		}

		// Token: 0x060027D9 RID: 10201 RVA: 0x0014C890 File Offset: 0x0014AA90
		public void WriteData(PackageStreamWriter writer)
		{
			writer.WriteEnum<ComponentBehaviorPackage.EventType>(this.eventType);
			writer.Write(this.m_entityId);
			switch (this.eventType)
			{
			case ComponentBehaviorPackage.EventType.ChaseBehavior:
			case ComponentBehaviorPackage.EventType.RandomPeck:
			case ComponentBehaviorPackage.EventType.RandomFeed:
			case ComponentBehaviorPackage.EventType.EatPickable:
			case ComponentBehaviorPackage.EventType.DigInMud:
			case ComponentBehaviorPackage.EventType.FishOutOfWater:
				writer.Write(this.m_rowLeft);
				return;
			case ComponentBehaviorPackage.EventType.HumanRow:
				writer.Write(this.m_rowLeft);
				writer.Write(this.m_rowRight);
				return;
			case ComponentBehaviorPackage.EventType.CreatureSound:
				writer.Write(this.m_type);
				writer.Write(this.m_rowLeft);
				return;
			default:
				return;
			}
		}

		// Token: 0x060027DA RID: 10202 RVA: 0x0014C924 File Offset: 0x0014AB24
		public void ReadData(PackageStreamReader reader)
		{
			this.eventType = reader.ReadEnum<ComponentBehaviorPackage.EventType>();
			this.m_entityId = reader.ReadUInt16();
			switch (this.eventType)
			{
			case ComponentBehaviorPackage.EventType.ChaseBehavior:
			case ComponentBehaviorPackage.EventType.RandomPeck:
			case ComponentBehaviorPackage.EventType.RandomFeed:
			case ComponentBehaviorPackage.EventType.EatPickable:
			case ComponentBehaviorPackage.EventType.DigInMud:
			case ComponentBehaviorPackage.EventType.FishOutOfWater:
				this.m_rowLeft = reader.ReadBoolean();
				return;
			case ComponentBehaviorPackage.EventType.HumanRow:
				this.m_rowLeft = reader.ReadBoolean();
				this.m_rowRight = reader.ReadBoolean();
				return;
			case ComponentBehaviorPackage.EventType.CreatureSound:
				this.m_type = reader.ReadByte();
				this.m_rowLeft = reader.ReadBoolean();
				return;
			default:
				return;
			}
		}

		// Token: 0x060027DB RID: 10203 RVA: 0x0014C9B8 File Offset: 0x0014ABB8
		public void Handle(ProjectNet projectNet, NetNode netNode, bool isServer)
		{
			projectNet.FindEntityById(this.m_entityId, delegate(Entity entity)
			{
				switch (this.eventType)
				{
				case ComponentBehaviorPackage.EventType.ChaseBehavior:
				{
					ComponentChaseBehavior chaseBehavior = entity.FindComponent<ComponentChaseBehavior>();
					if (chaseBehavior != null)
					{
						chaseBehavior.IsAttack = this.m_rowLeft;
						return;
					}
					break;
				}
				case ComponentBehaviorPackage.EventType.RandomPeck:
				{
					ComponentRandomPeckBehavior peck = entity.FindComponent<ComponentRandomPeckBehavior>();
					if (peck != null)
					{
						peck.IsFeed = this.m_rowLeft;
						return;
					}
					break;
				}
				case ComponentBehaviorPackage.EventType.RandomFeed:
				{
					ComponentRandomFeedBehavior randomFeedBehavior = entity.FindComponent<ComponentRandomFeedBehavior>();
					if (randomFeedBehavior != null)
					{
						randomFeedBehavior.IsFeed = this.m_rowLeft;
						return;
					}
					break;
				}
				case ComponentBehaviorPackage.EventType.EatPickable:
				{
					ComponentEatPickableBehavior eatPickableBehavior = entity.FindComponent<ComponentEatPickableBehavior>();
					if (eatPickableBehavior != null)
					{
						eatPickableBehavior.IsFeed = this.m_rowLeft;
						return;
					}
					break;
				}
				case ComponentBehaviorPackage.EventType.HumanRow:
				{
					ComponentHumanModel humanModel = entity.FindComponent<ComponentHumanModel>();
					if (humanModel != null)
					{
						humanModel.hasData = true;
						humanModel.m_rowLeft = this.m_rowLeft;
						humanModel.m_rowRight = this.m_rowRight;
						Random m_random = new Random();
						projectNet.FindSubsystem<SubsystemAudio>().PlayRandomSound("Audio/Rowing", m_random.Float(0.4f, 0.6f), m_random.Float(-0.3f, 0.2f), humanModel.m_componentCreature.ComponentBody.Position, 3f, true);
						if (isServer)
						{
							this.Except = this.From;
							netNode.QueuePackage(this);
							return;
						}
					}
					break;
				}
				case ComponentBehaviorPackage.EventType.CreatureSound:
				{
					ComponentCreatureSounds creatureSound = entity.FindComponent<ComponentCreatureSounds>();
					if (creatureSound != null)
					{
						switch (this.m_type)
						{
						case 0:
							creatureSound.PlayIdleSoundLogic(this.m_rowLeft);
							return;
						case 1:
							creatureSound.PlayPainSoundLogic();
							return;
						case 2:
							creatureSound.PlayMoanSoundLogic();
							return;
						case 3:
							creatureSound.PlaySneezeSoundLogic();
							return;
						case 4:
							creatureSound.PlayCoughSoundLogic();
							return;
						case 5:
							creatureSound.PlayPukeSoundLogic();
							return;
						case 6:
							creatureSound.PlayAttackSoundLogic();
							break;
						default:
							return;
						}
					}
					break;
				}
				case ComponentBehaviorPackage.EventType.DigInMud:
				{
					ComponentDigInMudBehavior digInMudBehavior = entity.FindComponent<ComponentDigInMudBehavior>();
					if (digInMudBehavior != null)
					{
						digInMudBehavior.IsDigIn = this.m_rowLeft;
						return;
					}
					break;
				}
				case ComponentBehaviorPackage.EventType.FishOutOfWater:
				{
					ComponentFishOutOfWaterBehavior fishOutOfWaterBehavior = entity.FindComponent<ComponentFishOutOfWaterBehavior>();
					if (fishOutOfWaterBehavior != null)
					{
						fishOutOfWaterBehavior.IsBend = this.m_rowLeft;
						return;
					}
					break;
				}
				default:
					return;
				}
			});
		}

		// Token: 0x04001A64 RID: 6756
		public ushort m_entityId;

		// Token: 0x04001A65 RID: 6757
		public ComponentBehaviorPackage.EventType eventType;

		// Token: 0x04001A66 RID: 6758
		public float? m_bend;

		// Token: 0x04001A67 RID: 6759
		public float m_digin;

		// Token: 0x04001A68 RID: 6760
		public bool m_rowLeft;

		// Token: 0x04001A69 RID: 6761
		public bool m_rowRight;

		// Token: 0x04001A6A RID: 6762
		public byte m_type;

		// Token: 0x0200077A RID: 1914
		public enum EventType
		{
			// Token: 0x040024F5 RID: 9461
			ChaseBehavior,
			// Token: 0x040024F6 RID: 9462
			RandomPeck,
			// Token: 0x040024F7 RID: 9463
			RandomFeed,
			// Token: 0x040024F8 RID: 9464
			EatPickable,
			// Token: 0x040024F9 RID: 9465
			HumanRow,
			// Token: 0x040024FA RID: 9466
			CreatureSound,
			// Token: 0x040024FB RID: 9467
			DigInMud,
			// Token: 0x040024FC RID: 9468
			FishOutOfWater
		}
	}
}
