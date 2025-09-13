using System;
using Engine;
using Game.Server.PlayerEvent;
using GameEntitySystem;
using TemplatesDatabase;

namespace Game.NetWork.Packages
{
	// Token: 0x0200048A RID: 1162
	public class ComponentPlayerPackage : IPackage
	{
		// Token: 0x170006FB RID: 1787
		// (get) Token: 0x060028A7 RID: 10407 RVA: 0x0014F038 File Offset: 0x0014D238
		public byte ID
		{
			get
			{
				return 13;
			}
		}

		// Token: 0x170006FC RID: 1788
		// (get) Token: 0x060028A8 RID: 10408 RVA: 0x0014F03C File Offset: 0x0014D23C
		// (set) Token: 0x060028A9 RID: 10409 RVA: 0x0014F044 File Offset: 0x0014D244
		public Client To { get; set; }

		// Token: 0x170006FD RID: 1789
		// (get) Token: 0x060028AA RID: 10410 RVA: 0x0014F04D File Offset: 0x0014D24D
		// (set) Token: 0x060028AB RID: 10411 RVA: 0x0014F055 File Offset: 0x0014D255
		public Client Except { get; set; }

		// Token: 0x170006FE RID: 1790
		// (get) Token: 0x060028AC RID: 10412 RVA: 0x0014F05E File Offset: 0x0014D25E
		// (set) Token: 0x060028AD RID: 10413 RVA: 0x0014F066 File Offset: 0x0014D266
		public Client From { get; set; }

		// Token: 0x170006FF RID: 1791
		// (get) Token: 0x060028AE RID: 10414 RVA: 0x0014F06F File Offset: 0x0014D26F
		public ClientState MinNeedState
		{
			get
			{
				return ClientState.ProjectLoaded;
			}
		}

		// Token: 0x060028AF RID: 10415 RVA: 0x0014F072 File Offset: 0x0014D272
		public ComponentPlayerPackage()
		{
		}

		// Token: 0x060028B0 RID: 10416 RVA: 0x0014F084 File Offset: 0x0014D284
		public ComponentPlayerPackage(ComponentPlayer player, ComponentPlayerPackage.PlayerAction type)
		{
			this.m_type = type;
			this.m_playerData = player.PlayerData;
			switch (type)
			{
			case ComponentPlayerPackage.PlayerAction.BodyUpdate:
			{
				ComponentBody body = player.ComponentBody.ParentBody;
				if (body != null)
				{
					this.changFlag |= ComponentPlayerPackage.ChangFlag.ParentBodyChange;
					if (body.Locomotion != null && body.Locomotion.SendLookAngles != null)
					{
						this.changFlag |= ComponentPlayerPackage.ChangFlag.LookAnglesChange;
						this.LookAngles = body.Locomotion.SendLookAngles.Value;
						body.Locomotion.SendLookAngles = null;
					}
					if (player.ComponentLocomotion.SendLookAngles != null)
					{
						this.changFlag |= ComponentPlayerPackage.ChangFlag.ChildLookAnglesChange;
						this.ChildLookAngles = player.ComponentLocomotion.SendLookAngles.Value;
						player.ComponentLocomotion.SendLookAngles = null;
					}
				}
				else
				{
					body = player.ComponentBody;
					if (player.ComponentLocomotion.SendLookAngles != null)
					{
						this.changFlag |= ComponentPlayerPackage.ChangFlag.LookAnglesChange;
						this.LookAngles = player.ComponentLocomotion.SendLookAngles.Value;
						player.ComponentLocomotion.SendLookAngles = null;
					}
					if (player.ComponentLocomotion.LadderValue != null)
					{
						this.changFlag |= ComponentPlayerPackage.ChangFlag.LadderChange;
						this.m_ladderValue = player.ComponentLocomotion.LadderValue.Value;
					}
					if (body.m_crouchFactor != body.m_targetCrouchFactor)
					{
						this.changFlag |= ComponentPlayerPackage.ChangFlag.SneakChange;
						this.m_sneaking = (body.TargetCrouchFactor == 1f);
					}
				}
				if (body.SendPosition != null)
				{
					this.Position = body.SendPosition.Value;
					this.changFlag |= ComponentPlayerPackage.ChangFlag.PositionChange;
					body.SendPosition = null;
				}
				if (body.SendRotation != null)
				{
					this.changFlag |= ComponentPlayerPackage.ChangFlag.RotationChange;
					this.Rotation = body.SendRotation.Value;
					body.SendRotation = null;
				}
				if (body.SendVelocity != null)
				{
					this.changFlag |= ComponentPlayerPackage.ChangFlag.VelocityChange;
					this.Velocity = body.SendVelocity.Value;
					body.SendVelocity = null;
					return;
				}
				break;
			}
			case ComponentPlayerPackage.PlayerAction.InteractEvent:
				this.m_interactEvent = player.interactEvent.interactEvent;
				this.m_netInteractRay = player.interactEvent.NetInteractRay;
				this.m_netInteractRaycast = player.interactEvent.NetPlaceRaycast;
				return;
			case ComponentPlayerPackage.PlayerAction.AimEvent:
				this.m_aimEvent = player.aimEvent.aimEvent;
				this.m_netAimRay = player.aimEvent.NetAim;
				return;
			case ComponentPlayerPackage.PlayerAction.DigEvent:
				this.m_digEvent = player.digEvent.digEvent;
				this.m_netDigRay = player.digEvent.NetDigRay;
				this.m_netDigRaycast = player.digEvent.NetDigRaycast;
				return;
			case ComponentPlayerPackage.PlayerAction.Hit:
			case ComponentPlayerPackage.PlayerAction.IntoPlaying:
			case ComponentPlayerPackage.PlayerAction.Restart:
			case ComponentPlayerPackage.PlayerAction.AddExperience:
			case ComponentPlayerPackage.PlayerAction.Drop:
			case ComponentPlayerPackage.PlayerAction.DragDrop:
				break;
			case ComponentPlayerPackage.PlayerAction.CreativeFlyChange:
				this.m_isCreativeFly = player.ComponentLocomotion.IsCreativeFlyEnabled;
				return;
			case ComponentPlayerPackage.PlayerAction.SyncStat:
				this.m_stat = new ValuesDictionary();
				player.PlayerStats.Save(this.m_stat);
				return;
			case ComponentPlayerPackage.PlayerAction.PositionSet:
				this.Position = player.ComponentBody.Position;
				this.Velocity = player.ComponentBody.Velocity;
				break;
			default:
				return;
			}
		}

		// Token: 0x060028B1 RID: 10417 RVA: 0x0014F3F2 File Offset: 0x0014D5F2
		public ComponentPlayerPackage(PlayerData playerData, ComponentPlayerPackage.PlayerAction type)
		{
			this.m_type = type;
			this.m_playerData = playerData;
		}

		// Token: 0x060028B2 RID: 10418 RVA: 0x0014F40F File Offset: 0x0014D60F
		public ComponentPlayerPackage(PlayerData playerData, int count, bool playSound, float level)
		{
			this.m_playerData = playerData;
			this.m_type = ComponentPlayerPackage.PlayerAction.AddExperience;
			this.m_count = count;
			this.m_playSound = playSound;
			this.m_level = level;
		}

		// Token: 0x060028B3 RID: 10419 RVA: 0x0014F442 File Offset: 0x0014D642
		public ComponentPlayerPackage(PlayerData playerData, int inventory_id, int slotIndex, Vector3 postion, int count)
		{
			this.m_playerData = playerData;
			this.m_type = ComponentPlayerPackage.PlayerAction.DragDrop;
			this.m_inventory_id = inventory_id;
			this.m_ActiveSlot = slotIndex;
			this.m_hitPosition = postion;
			this.m_count = count;
		}

		// Token: 0x060028B4 RID: 10420 RVA: 0x0014F480 File Offset: 0x0014D680
		public ComponentPlayerPackage(ComponentPlayer player, ComponentBody body, Vector3 hitPosition, Vector3 hitDirection)
		{
			this.m_playerData = player.PlayerData;
			this.bodyId = body.Entity.EntityId;
			this.m_hitPosition = hitPosition;
			this.m_hitDirection = hitDirection;
			this.m_type = ComponentPlayerPackage.PlayerAction.Hit;
		}

		// Token: 0x060028B5 RID: 10421 RVA: 0x0014F4D0 File Offset: 0x0014D6D0
		public void WriteData(PackageStreamWriter writer)
		{
			if (this.m_playerData.ClientId != null)
			{
				writer.Write(this.m_playerData.ClientId.Value);
			}
			else
			{
				writer.Write(0);
			}
			writer.WriteEnum<ComponentPlayerPackage.PlayerAction>(this.m_type);
			switch (this.m_type)
			{
			case ComponentPlayerPackage.PlayerAction.BodyUpdate:
				writer.WriteEnum<ComponentPlayerPackage.ChangFlag>(this.changFlag);
				if (this.changFlag.HasFlag(ComponentPlayerPackage.ChangFlag.ParentBodyChange))
				{
					if (this.changFlag.HasFlag(ComponentPlayerPackage.ChangFlag.LookAnglesChange))
					{
						writer.Write(this.LookAngles);
					}
					if (this.changFlag.HasFlag(ComponentPlayerPackage.ChangFlag.ChildLookAnglesChange))
					{
						writer.Write(this.ChildLookAngles);
					}
				}
				else if (this.changFlag.HasFlag(ComponentPlayerPackage.ChangFlag.LookAnglesChange))
				{
					writer.Write(this.LookAngles);
				}
				if (this.changFlag.HasFlag(ComponentPlayerPackage.ChangFlag.PositionChange))
				{
					writer.Write(this.Position);
				}
				if (this.changFlag.HasFlag(ComponentPlayerPackage.ChangFlag.RotationChange))
				{
					writer.Write(this.Rotation);
				}
				if (this.changFlag.HasFlag(ComponentPlayerPackage.ChangFlag.VelocityChange))
				{
					writer.Write(this.Velocity);
				}
				if (this.changFlag.HasFlag(ComponentPlayerPackage.ChangFlag.LadderChange))
				{
					writer.Write(this.m_ladderValue);
				}
				if (this.changFlag.HasFlag(ComponentPlayerPackage.ChangFlag.SneakChange))
				{
					writer.Write(this.m_sneaking);
					return;
				}
				break;
			case ComponentPlayerPackage.PlayerAction.InteractEvent:
				writer.WriteEnum<ComponentPlayer.InteractEvent>(this.m_interactEvent);
				writer.Write(this.m_netInteractRay);
				writer.Write(this.m_netInteractRaycast);
				return;
			case ComponentPlayerPackage.PlayerAction.AimEvent:
				writer.WriteEnum<ComponentPlayer.AimEvent>(this.m_aimEvent);
				writer.Write(this.m_netAimRay);
				return;
			case ComponentPlayerPackage.PlayerAction.DigEvent:
				writer.WriteEnum<ComponentPlayer.DigEvent>(this.m_digEvent);
				writer.Write(this.m_netDigRay);
				writer.Write(this.m_netDigRaycast);
				return;
			case ComponentPlayerPackage.PlayerAction.Hit:
				writer.Write(this.bodyId);
				writer.Write(this.m_hitPosition);
				writer.Write(this.m_hitDirection);
				return;
			case ComponentPlayerPackage.PlayerAction.CreativeFlyChange:
				writer.Write(this.m_isCreativeFly);
				return;
			case ComponentPlayerPackage.PlayerAction.IntoPlaying:
			case ComponentPlayerPackage.PlayerAction.Restart:
			case ComponentPlayerPackage.PlayerAction.Drop:
				break;
			case ComponentPlayerPackage.PlayerAction.AddExperience:
				writer.Write(this.m_count);
				writer.Write(this.m_playSound);
				writer.Write(this.m_level);
				return;
			case ComponentPlayerPackage.PlayerAction.DragDrop:
				writer.Write(this.m_inventory_id);
				writer.Write(this.m_ActiveSlot);
				writer.Write(this.m_hitPosition);
				writer.Write(this.m_count);
				return;
			case ComponentPlayerPackage.PlayerAction.SyncStat:
				writer.WriteBuff(this.m_stat.ToMessagePack());
				return;
			case ComponentPlayerPackage.PlayerAction.PositionSet:
				writer.Write(this.Position);
				writer.Write(this.Velocity);
				break;
			default:
				return;
			}
		}

		// Token: 0x060028B6 RID: 10422 RVA: 0x0014F7C8 File Offset: 0x0014D9C8
		public void ReadData(PackageStreamReader reader)
		{
			this.m_fromPlayerId = reader.ReadByte();
			this.m_type = reader.ReadEnum<ComponentPlayerPackage.PlayerAction>();
			switch (this.m_type)
			{
			case ComponentPlayerPackage.PlayerAction.BodyUpdate:
				this.changFlag = reader.ReadEnum<ComponentPlayerPackage.ChangFlag>();
				if (this.changFlag.HasFlag(ComponentPlayerPackage.ChangFlag.ParentBodyChange))
				{
					if (this.changFlag.HasFlag(ComponentPlayerPackage.ChangFlag.LookAnglesChange))
					{
						this.LookAngles = reader.ReadVector2();
					}
					if (this.changFlag.HasFlag(ComponentPlayerPackage.ChangFlag.ChildLookAnglesChange))
					{
						this.ChildLookAngles = reader.ReadVector2();
					}
				}
				else if (this.changFlag.HasFlag(ComponentPlayerPackage.ChangFlag.LookAnglesChange))
				{
					this.LookAngles = reader.ReadVector2();
				}
				if (this.changFlag.HasFlag(ComponentPlayerPackage.ChangFlag.PositionChange))
				{
					this.Position = reader.ReadVector3();
				}
				if (this.changFlag.HasFlag(ComponentPlayerPackage.ChangFlag.RotationChange))
				{
					this.Rotation = reader.ReadQuaternion();
				}
				if (this.changFlag.HasFlag(ComponentPlayerPackage.ChangFlag.VelocityChange))
				{
					this.Velocity = reader.ReadVector3();
				}
				if (this.changFlag.HasFlag(ComponentPlayerPackage.ChangFlag.LadderChange))
				{
					this.m_ladderValue = reader.ReadInt32();
				}
				if (this.changFlag.HasFlag(ComponentPlayerPackage.ChangFlag.SneakChange))
				{
					this.m_sneaking = reader.ReadBoolean();
					return;
				}
				break;
			case ComponentPlayerPackage.PlayerAction.InteractEvent:
				this.m_interactEvent = reader.ReadEnum<ComponentPlayer.InteractEvent>();
				this.m_netInteractRay = reader.ReadRay3();
				this.m_netInteractRaycast = reader.ReadTerrainRaycastResultNullable();
				return;
			case ComponentPlayerPackage.PlayerAction.AimEvent:
				this.m_aimEvent = reader.ReadEnum<ComponentPlayer.AimEvent>();
				this.m_netAimRay = reader.ReadRay3Nullable();
				return;
			case ComponentPlayerPackage.PlayerAction.DigEvent:
				this.m_digEvent = reader.ReadEnum<ComponentPlayer.DigEvent>();
				this.m_netDigRay = reader.ReadRay3Nullable();
				this.m_netDigRaycast = reader.ReadTerrainRaycastResultNullable();
				return;
			case ComponentPlayerPackage.PlayerAction.Hit:
				this.bodyId = reader.ReadUInt16();
				this.m_hitPosition = reader.ReadVector3();
				this.m_hitDirection = reader.ReadVector3();
				return;
			case ComponentPlayerPackage.PlayerAction.CreativeFlyChange:
				this.m_isCreativeFly = reader.ReadBoolean();
				return;
			case ComponentPlayerPackage.PlayerAction.IntoPlaying:
			case ComponentPlayerPackage.PlayerAction.Restart:
			case ComponentPlayerPackage.PlayerAction.Drop:
				break;
			case ComponentPlayerPackage.PlayerAction.AddExperience:
				this.m_count = reader.ReadInt32();
				this.m_playSound = reader.ReadBoolean();
				this.m_level = reader.ReadSingle();
				return;
			case ComponentPlayerPackage.PlayerAction.DragDrop:
				this.m_inventory_id = reader.ReadInt32();
				this.m_ActiveSlot = reader.ReadInt32();
				this.m_hitPosition = reader.ReadVector3();
				this.m_count = reader.ReadInt32();
				return;
			case ComponentPlayerPackage.PlayerAction.SyncStat:
			{
				byte[] messagePack = reader.ReadBuff();
				this.m_stat = new ValuesDictionary();
				this.m_stat.ApplyOverridesUseMessagePack(messagePack);
				return;
			}
			case ComponentPlayerPackage.PlayerAction.PositionSet:
				this.Position = reader.ReadVector3();
				this.Velocity = reader.ReadVector3();
				break;
			default:
				return;
			}
		}

		// Token: 0x060028B7 RID: 10423 RVA: 0x0014FAA2 File Offset: 0x0014DCA2
		public void PlayerEvent(Action<ComponentPlayer> action, Action fail = null)
		{
			if (this.m_playerData != null && this.m_playerData.ComponentPlayer != null)
			{
				if (action != null)
				{
					action(this.m_playerData.ComponentPlayer);
					return;
				}
			}
			else if (fail != null)
			{
				fail();
			}
		}

		// Token: 0x060028B8 RID: 10424 RVA: 0x0014FAD8 File Offset: 0x0014DCD8
		public void Handle(ProjectNet projectNet, NetNode netNode, bool isServer)
		{
			this.m_playerData = projectNet.FindSubsystem<SubsystemPlayers>().FindPlayerData((PlayerData playerData) => playerData.ClientId != null && playerData.ClientId.Value == this.m_fromPlayerId);
			if (!this.NeedHandleMainPlayer && this.m_playerData.IsMainPlayer && this.m_type != ComponentPlayerPackage.PlayerAction.AddExperience)
			{
				return;
			}
			switch (this.m_type)
			{
			case ComponentPlayerPackage.PlayerAction.BodyUpdate:
				this.PlayerEvent(delegate(ComponentPlayer player)
				{
					ComponentBody body;
					if (this.changFlag.HasFlag(ComponentPlayerPackage.ChangFlag.ParentBodyChange))
					{
						if (player.ComponentBody.ParentBody != null)
						{
							body = player.ComponentBody.ParentBody;
							if (this.changFlag.HasFlag(ComponentPlayerPackage.ChangFlag.LookAnglesChange))
							{
								ComponentLocomotion loco = body.Locomotion;
								loco.NetLookAngles.SetNext(this.LookAngles);
							}
							if (this.changFlag.HasFlag(ComponentPlayerPackage.ChangFlag.ChildLookAnglesChange))
							{
								player.ComponentBody.Locomotion.NetLookAngles.SetNext(this.ChildLookAngles);
							}
						}
						else
						{
							body = player.ComponentBody;
						}
					}
					else
					{
						body = player.ComponentBody;
						if (this.changFlag.HasFlag(ComponentPlayerPackage.ChangFlag.LookAnglesChange))
						{
							player.ComponentLocomotion.NetLookAngles.SetNext(this.LookAngles);
						}
					}
					if (this.changFlag.HasFlag(ComponentPlayerPackage.ChangFlag.VelocityChange))
					{
						body.netVelocity.SetNext(this.Velocity);
					}
					if (body.Locomotion != null)
					{
						if (this.changFlag.HasFlag(ComponentPlayerPackage.ChangFlag.LadderChange))
						{
							body.Locomotion.LadderValue = new int?(this.m_ladderValue);
						}
						else
						{
							body.Locomotion.LadderValue = null;
						}
					}
					if (this.changFlag.HasFlag(ComponentPlayerPackage.ChangFlag.PositionChange))
					{
						if (!PlayerMoveEventManager.PlayerMoveEvent(player, this.Position))
						{
							player.ComponentBody.Velocity = Vector3.Zero;
							CommonLib.Net.QueuePackage(new ComponentPlayerPackage(player, ComponentPlayerPackage.PlayerAction.PositionSet));
							return;
						}
						body.netPosition.SetNext(this.Position);
					}
					if (this.changFlag.HasFlag(ComponentPlayerPackage.ChangFlag.RotationChange))
					{
						body.netRotation.SetNext(this.Rotation);
					}
					if (this.changFlag.HasFlag(ComponentPlayerPackage.ChangFlag.SneakChange))
					{
						body.IsSneaking = this.m_sneaking;
					}
				}, null);
				return;
			case ComponentPlayerPackage.PlayerAction.InteractEvent:
				this.PlayerEvent(delegate(ComponentPlayer player)
				{
					player.AddInteractEvent(this.m_interactEvent, this.m_netInteractRay, this.m_netInteractRaycast);
					if (isServer)
					{
						this.Except = this.From;
						netNode.QueuePackage(this);
					}
				}, null);
				return;
			case ComponentPlayerPackage.PlayerAction.AimEvent:
				this.PlayerEvent(delegate(ComponentPlayer player)
				{
					player.AddAimEvent(this.m_aimEvent, this.m_netAimRay);
					if (isServer)
					{
						this.Except = this.From;
						netNode.QueuePackage(this);
					}
				}, null);
				return;
			case ComponentPlayerPackage.PlayerAction.DigEvent:
				this.PlayerEvent(delegate(ComponentPlayer player)
				{
					player.AddDigEvent(this.m_digEvent, this.m_netDigRay, this.m_netDigRaycast);
					if (isServer)
					{
						this.Except = this.From;
						netNode.QueuePackage(this);
					}
				}, null);
				return;
			case ComponentPlayerPackage.PlayerAction.Hit:
				this.PlayerEvent(delegate(ComponentPlayer player)
				{
					projectNet.FindEntityById(this.bodyId, delegate(Entity entity)
					{
						ComponentBody body = entity.FindComponent<ComponentBody>();
						player.ComponentMiner.Hit(body, this.m_hitPosition, this.m_hitDirection);
						if (isServer)
						{
							this.Except = this.From;
							netNode.QueuePackage(this);
						}
					});
				}, null);
				return;
			case ComponentPlayerPackage.PlayerAction.CreativeFlyChange:
				this.PlayerEvent(delegate(ComponentPlayer player)
				{
					player.ComponentLocomotion.IsCreativeFlyEnabled = this.m_isCreativeFly;
					if (isServer)
					{
						this.Except = this.From;
						netNode.QueuePackage(this);
					}
				}, null);
				return;
			case ComponentPlayerPackage.PlayerAction.IntoPlaying:
				this.PlayerEvent(delegate(ComponentPlayer player)
				{
					player.ComponentHealth.IsInvulnerable = false;
					PlayerIntoPlayingEventManager.PlayerIntoPlayingEvent(player);
				}, null);
				return;
			case ComponentPlayerPackage.PlayerAction.Restart:
				this.PlayerEvent(delegate(ComponentPlayer player)
				{
					player.PlayerData.readyToRestart = true;
				}, null);
				return;
			case ComponentPlayerPackage.PlayerAction.AddExperience:
				this.PlayerEvent(delegate(ComponentPlayer player)
				{
					player.ComponentLevel.NetAddExperience(this.m_count, this.m_playSound);
					player.PlayerData.Level = this.m_level;
				}, null);
				return;
			case ComponentPlayerPackage.PlayerAction.Drop:
				this.PlayerEvent(delegate(ComponentPlayer player)
				{
					if (!PlayerInventoryEventManager.PlayerDrop(player))
					{
						return;
					}
					player.DoDrop();
				}, null);
				return;
			case ComponentPlayerPackage.PlayerAction.DragDrop:
				this.PlayerEvent(delegate(ComponentPlayer player)
				{
					projectNet.FindSubsystem<SubsystemInventories>().FindInventoryById(this.m_inventory_id, delegate(IInventory inventory)
					{
						if (!PlayerInventoryEventManager.PlayerDrapDrop(player, this.m_hitPosition, new InventoryDragData
						{
							Inventory = inventory,
							SlotIndex = this.m_ActiveSlot
						}, this.m_count))
						{
							return;
						}
						player.ViewWidget.NetDragDrop(this.m_hitPosition, new InventoryDragData
						{
							Inventory = inventory,
							SlotIndex = this.m_ActiveSlot
						}, this.m_count);
					});
				}, null);
				return;
			case ComponentPlayerPackage.PlayerAction.SyncStat:
				this.PlayerEvent(delegate(ComponentPlayer player)
				{
					player.PlayerStats.Load(this.m_stat);
				}, null);
				return;
			case ComponentPlayerPackage.PlayerAction.PositionSet:
				this.PlayerEvent(delegate(ComponentPlayer player)
				{
					player.ComponentBody.Position = this.Position;
					player.ComponentBody.Velocity = this.Velocity;
					if (isServer)
					{
						Log.Information(string.Format("玩家 {0} ,IP: {1} 有开挂的嫌疑，原因：要求服务器改变其位置", player.PlayerData.Name, this.From.Peer.EndPoint.Address));
					}
				}, null);
				return;
			default:
				return;
			}
		}

		// Token: 0x04001AD7 RID: 6871
		public bool NeedHandleMainPlayer = true;

		// Token: 0x04001ADB RID: 6875
		public PlayerData m_playerData;

		// Token: 0x04001ADC RID: 6876
		public ComponentPlayerPackage.PlayerAction m_type;

		// Token: 0x04001ADD RID: 6877
		public int m_ActiveSlot;

		// Token: 0x04001ADE RID: 6878
		public Vector3 Position;

		// Token: 0x04001ADF RID: 6879
		public Vector3 Velocity;

		// Token: 0x04001AE0 RID: 6880
		public Quaternion Rotation;

		// Token: 0x04001AE1 RID: 6881
		public Vector2 LookOrder;

		// Token: 0x04001AE2 RID: 6882
		public Vector2 LookAngles;

		// Token: 0x04001AE3 RID: 6883
		public Vector2 ChildLookAngles;

		// Token: 0x04001AE4 RID: 6884
		public int m_inventory_id;

		// Token: 0x04001AE5 RID: 6885
		public ComponentPlayerPackage.ChangFlag changFlag;

		// Token: 0x04001AE6 RID: 6886
		public byte m_fromPlayerId;

		// Token: 0x04001AE7 RID: 6887
		public ushort bodyId;

		// Token: 0x04001AE8 RID: 6888
		public Vector3 m_hitPosition;

		// Token: 0x04001AE9 RID: 6889
		public Vector3 m_hitDirection;

		// Token: 0x04001AEA RID: 6890
		public int m_count;

		// Token: 0x04001AEB RID: 6891
		public ComponentPlayer.InteractEvent m_interactEvent;

		// Token: 0x04001AEC RID: 6892
		public ComponentPlayer.AimEvent m_aimEvent;

		// Token: 0x04001AED RID: 6893
		public ComponentPlayer.DigEvent m_digEvent;

		// Token: 0x04001AEE RID: 6894
		public TerrainRaycastResult? m_netInteractRaycast;

		// Token: 0x04001AEF RID: 6895
		public Ray3 m_netInteractRay;

		// Token: 0x04001AF0 RID: 6896
		public Ray3? m_netAimRay;

		// Token: 0x04001AF1 RID: 6897
		public TerrainRaycastResult? m_netDigRaycast;

		// Token: 0x04001AF2 RID: 6898
		public Ray3? m_netDigRay;

		// Token: 0x04001AF3 RID: 6899
		public int m_ladderValue;

		// Token: 0x04001AF4 RID: 6900
		public bool m_sneaking;

		// Token: 0x04001AF5 RID: 6901
		public float m_level;

		// Token: 0x04001AF6 RID: 6902
		public bool m_isCreativeFly;

		// Token: 0x04001AF7 RID: 6903
		public bool m_playSound;

		// Token: 0x04001AF8 RID: 6904
		public ValuesDictionary m_stat;

		// Token: 0x02000791 RID: 1937
		public enum PlayerAction
		{
			// Token: 0x04002547 RID: 9543
			BodyUpdate,
			// Token: 0x04002548 RID: 9544
			InteractEvent,
			// Token: 0x04002549 RID: 9545
			AimEvent,
			// Token: 0x0400254A RID: 9546
			DigEvent,
			// Token: 0x0400254B RID: 9547
			Hit,
			// Token: 0x0400254C RID: 9548
			CreativeFlyChange,
			// Token: 0x0400254D RID: 9549
			IntoPlaying,
			// Token: 0x0400254E RID: 9550
			Restart,
			// Token: 0x0400254F RID: 9551
			AddExperience,
			// Token: 0x04002550 RID: 9552
			Drop,
			// Token: 0x04002551 RID: 9553
			DragDrop,
			// Token: 0x04002552 RID: 9554
			SyncStat,
			// Token: 0x04002553 RID: 9555
			PositionSet
		}

		// Token: 0x02000792 RID: 1938
		public enum ChangFlag : byte
		{
			// Token: 0x04002555 RID: 9557
			None,
			// Token: 0x04002556 RID: 9558
			ParentBodyChange,
			// Token: 0x04002557 RID: 9559
			LookAnglesChange,
			// Token: 0x04002558 RID: 9560
			LadderChange = 4,
			// Token: 0x04002559 RID: 9561
			PositionChange = 8,
			// Token: 0x0400255A RID: 9562
			RotationChange = 16,
			// Token: 0x0400255B RID: 9563
			VelocityChange = 32,
			// Token: 0x0400255C RID: 9564
			ChildLookAnglesChange = 64,
			// Token: 0x0400255D RID: 9565
			SneakChange = 128
		}
	}
}
