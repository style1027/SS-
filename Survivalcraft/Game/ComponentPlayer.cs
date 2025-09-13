using System;
using System.Collections.Generic;
using System.Linq;
using Engine;
using Game.NetWork;
using Game.NetWork.Packages;
using GameEntitySystem;
using TemplatesDatabase;

namespace Game
{
	// Token: 0x02000250 RID: 592
	public class ComponentPlayer : ComponentCreature, IUpdateable
	{
		// Token: 0x17000262 RID: 610
		// (get) Token: 0x060014E0 RID: 5344 RVA: 0x000C83E6 File Offset: 0x000C65E6
		// (set) Token: 0x060014E1 RID: 5345 RVA: 0x000C83EE File Offset: 0x000C65EE
		public PlayerData PlayerData { get; set; }

		// Token: 0x17000263 RID: 611
		// (get) Token: 0x060014E2 RID: 5346 RVA: 0x000C83F7 File Offset: 0x000C65F7
		public GameWidget GameWidget
		{
			get
			{
				return this.PlayerData.GameWidget;
			}
		}

		// Token: 0x17000264 RID: 612
		// (get) Token: 0x060014E3 RID: 5347 RVA: 0x000C8404 File Offset: 0x000C6604
		public ContainerWidget GuiWidget
		{
			get
			{
				return this.PlayerData.GameWidget.GuiWidget;
			}
		}

		// Token: 0x17000265 RID: 613
		// (get) Token: 0x060014E4 RID: 5348 RVA: 0x000C8416 File Offset: 0x000C6616
		public ViewWidget ViewWidget
		{
			get
			{
				return this.PlayerData.GameWidget.ViewWidget;
			}
		}

		// Token: 0x17000266 RID: 614
		// (get) Token: 0x060014E5 RID: 5349 RVA: 0x000C8428 File Offset: 0x000C6628
		// (set) Token: 0x060014E6 RID: 5350 RVA: 0x000C8430 File Offset: 0x000C6630
		public ComponentGui ComponentGui { get; set; }

		// Token: 0x17000267 RID: 615
		// (get) Token: 0x060014E7 RID: 5351 RVA: 0x000C8439 File Offset: 0x000C6639
		// (set) Token: 0x060014E8 RID: 5352 RVA: 0x000C8441 File Offset: 0x000C6641
		public ComponentInput ComponentInput { get; set; }

		// Token: 0x17000268 RID: 616
		// (get) Token: 0x060014E9 RID: 5353 RVA: 0x000C844A File Offset: 0x000C664A
		// (set) Token: 0x060014EA RID: 5354 RVA: 0x000C8452 File Offset: 0x000C6652
		public ComponentBlockHighlight ComponentBlockHighlight { get; set; }

		// Token: 0x17000269 RID: 617
		// (get) Token: 0x060014EB RID: 5355 RVA: 0x000C845B File Offset: 0x000C665B
		// (set) Token: 0x060014EC RID: 5356 RVA: 0x000C8463 File Offset: 0x000C6663
		public ComponentScreenOverlays ComponentScreenOverlays { get; set; }

		// Token: 0x1700026A RID: 618
		// (get) Token: 0x060014ED RID: 5357 RVA: 0x000C846C File Offset: 0x000C666C
		// (set) Token: 0x060014EE RID: 5358 RVA: 0x000C8474 File Offset: 0x000C6674
		public ComponentAimingSights ComponentAimingSights { get; set; }

		// Token: 0x1700026B RID: 619
		// (get) Token: 0x060014EF RID: 5359 RVA: 0x000C847D File Offset: 0x000C667D
		// (set) Token: 0x060014F0 RID: 5360 RVA: 0x000C8485 File Offset: 0x000C6685
		public ComponentMiner ComponentMiner { get; set; }

		// Token: 0x1700026C RID: 620
		// (get) Token: 0x060014F1 RID: 5361 RVA: 0x000C848E File Offset: 0x000C668E
		// (set) Token: 0x060014F2 RID: 5362 RVA: 0x000C8496 File Offset: 0x000C6696
		public ComponentRider ComponentRider { get; set; }

		// Token: 0x1700026D RID: 621
		// (get) Token: 0x060014F3 RID: 5363 RVA: 0x000C849F File Offset: 0x000C669F
		// (set) Token: 0x060014F4 RID: 5364 RVA: 0x000C84A7 File Offset: 0x000C66A7
		public ComponentSleep ComponentSleep { get; set; }

		// Token: 0x1700026E RID: 622
		// (get) Token: 0x060014F5 RID: 5365 RVA: 0x000C84B0 File Offset: 0x000C66B0
		// (set) Token: 0x060014F6 RID: 5366 RVA: 0x000C84B8 File Offset: 0x000C66B8
		public ComponentVitalStats ComponentVitalStats { get; set; }

		// Token: 0x1700026F RID: 623
		// (get) Token: 0x060014F7 RID: 5367 RVA: 0x000C84C1 File Offset: 0x000C66C1
		// (set) Token: 0x060014F8 RID: 5368 RVA: 0x000C84C9 File Offset: 0x000C66C9
		public ComponentSickness ComponentSickness { get; set; }

		// Token: 0x17000270 RID: 624
		// (get) Token: 0x060014F9 RID: 5369 RVA: 0x000C84D2 File Offset: 0x000C66D2
		// (set) Token: 0x060014FA RID: 5370 RVA: 0x000C84DA File Offset: 0x000C66DA
		public ComponentFlu ComponentFlu { get; set; }

		// Token: 0x17000271 RID: 625
		// (get) Token: 0x060014FB RID: 5371 RVA: 0x000C84E3 File Offset: 0x000C66E3
		// (set) Token: 0x060014FC RID: 5372 RVA: 0x000C84EB File Offset: 0x000C66EB
		public ComponentLevel ComponentLevel { get; set; }

		// Token: 0x17000272 RID: 626
		// (get) Token: 0x060014FD RID: 5373 RVA: 0x000C84F4 File Offset: 0x000C66F4
		// (set) Token: 0x060014FE RID: 5374 RVA: 0x000C84FC File Offset: 0x000C66FC
		public ComponentClothing ComponentClothing { get; set; }

		// Token: 0x17000273 RID: 627
		// (get) Token: 0x060014FF RID: 5375 RVA: 0x000C8505 File Offset: 0x000C6705
		// (set) Token: 0x06001500 RID: 5376 RVA: 0x000C850D File Offset: 0x000C670D
		public ComponentOuterClothingModel ComponentOuterClothingModel { get; set; }

		// Token: 0x17000274 RID: 628
		// (get) Token: 0x06001501 RID: 5377 RVA: 0x000C8516 File Offset: 0x000C6716
		public UpdateOrder UpdateOrder
		{
			get
			{
				return UpdateOrder.Default;
			}
		}

		// Token: 0x17000275 RID: 629
		// (get) Token: 0x06001502 RID: 5378 RVA: 0x000C8519 File Offset: 0x000C6719
		public DragHostWidget DragHostWidget
		{
			get
			{
				if (this.m_dragHostWidget == null)
				{
					this.m_dragHostWidget = ((this.GameWidget != null) ? this.GameWidget.Children.Find<DragHostWidget>(false) : null);
				}
				return this.m_dragHostWidget;
			}
		}

		// Token: 0x06001503 RID: 5379 RVA: 0x000C854C File Offset: 0x000C674C
		public void AddDigEvent(ComponentPlayer.DigEvent digEvent, Ray3? digRay, TerrainRaycastResult? raycastResult)
		{
			this.digEvents.Add(new ComponentPlayer.DigEventItem
			{
				digEvent = digEvent,
				NetDigRay = digRay,
				NetDigRaycast = raycastResult
			});
		}

		// Token: 0x06001504 RID: 5380 RVA: 0x000C8588 File Offset: 0x000C6788
		public void AddAimEvent(ComponentPlayer.AimEvent aimEvent, Ray3? aimRay)
		{
			this.aimEvents.Add(new ComponentPlayer.AimEventItem
			{
				aimEvent = aimEvent,
				NetAim = aimRay
			});
		}

		// Token: 0x06001505 RID: 5381 RVA: 0x000C85BC File Offset: 0x000C67BC
		public void AddInteractEvent(ComponentPlayer.InteractEvent interactEvent, Ray3 digRay, TerrainRaycastResult? raycastResult)
		{
			this.interactEvents.Add(new ComponentPlayer.InteractEventItem
			{
				interactEvent = interactEvent,
				NetInteractRay = digRay,
				NetPlaceRaycast = raycastResult
			});
		}

		// Token: 0x06001506 RID: 5382 RVA: 0x000C85F8 File Offset: 0x000C67F8
		public void DoDrop()
		{
			IInventory inventory = this.ComponentMiner.Inventory;
			int slotValue = inventory.GetSlotValue(inventory.ActiveSlotIndex);
			IInventory inventory2 = inventory;
			int slotCount = inventory.GetSlotCount(inventory.ActiveSlotIndex);
			int num3 = inventory2.RemoveSlotItems(inventory.ActiveSlotIndex, slotCount);
			Vector3 value2 = 8f * Matrix.CreateFromQuaternion(base.ComponentCreatureModel.EyeRotation).Forward;
			if (slotValue != 0 && num3 != 0)
			{
				Vector3 position = base.ComponentBody.Position + new Vector3(0f, base.ComponentBody.BoxSize.Y * 0.66f, 0f) + 0.25f * base.ComponentBody.Matrix.Forward;
				this.m_subsystemPickables.AddPickable(slotValue, num3, position, new Vector3?(value2), null);
			}
		}

		// Token: 0x06001507 RID: 5383 RVA: 0x000C86E0 File Offset: 0x000C68E0
		public void Update(float dt)
		{
			if (this.PlayerData.IsMainPlayer && (int)this.LastActiveSlot != this.ComponentMiner.Inventory.ActiveSlotIndex)
			{
				this.LastActiveSlot = (byte)this.ComponentMiner.Inventory.ActiveSlotIndex;
				CommonLib.Net.QueuePackage(new ComponentInventoryPackage(this.ComponentMiner.Inventory, this.ComponentMiner.Inventory.ActiveSlotIndex));
			}
			PlayerInput playerInput = this.ComponentInput.PlayerInput;
			if (this.ComponentInput.IsControlledByTouch && this.m_aim != null)
			{
				playerInput.Look = Vector2.Zero;
			}
			if (this.ComponentMiner.Inventory != null)
			{
				this.ComponentMiner.Inventory.ActiveSlotIndex += playerInput.ScrollInventory;
				if (playerInput.SelectInventorySlot != null)
				{
					this.ComponentMiner.Inventory.ActiveSlotIndex = MathUtils.Clamp(playerInput.SelectInventorySlot.Value, 0, 9);
				}
			}
			ComponentSteedBehavior componentSteedBehavior = null;
			ComponentBoat componentBoat = null;
			ComponentMount mount = this.ComponentRider.Mount;
			if (mount != null)
			{
				componentSteedBehavior = mount.Entity.FindComponent<ComponentSteedBehavior>();
				componentBoat = mount.Entity.FindComponent<ComponentBoat>();
			}
			if (componentSteedBehavior != null)
			{
				if (playerInput.Move.Z > 0.5f && !this.m_speedOrderBlocked)
				{
					if (this.PlayerData.PlayerClass == PlayerClass.Male)
					{
						this.m_subsystemAudio.PlayRandomSound("Audio/Creatures/MaleYellFast", 0.75f, 0f, base.ComponentBody.Position, 2f, false);
					}
					else
					{
						this.m_subsystemAudio.PlayRandomSound("Audio/Creatures/FemaleYellFast", 0.75f, 0f, base.ComponentBody.Position, 2f, false);
					}
					componentSteedBehavior.SpeedOrder = 1;
					this.m_speedOrderBlocked = true;
				}
				else if (playerInput.Move.Z < -0.5f && !this.m_speedOrderBlocked)
				{
					if (this.PlayerData.PlayerClass == PlayerClass.Male)
					{
						this.m_subsystemAudio.PlayRandomSound("Audio/Creatures/MaleYellSlow", 0.75f, 0f, base.ComponentBody.Position, 2f, false);
					}
					else
					{
						this.m_subsystemAudio.PlayRandomSound("Audio/Creatures/FemaleYellSlow", 0.75f, 0f, base.ComponentBody.Position, 2f, false);
					}
					componentSteedBehavior.SpeedOrder = -1;
					this.m_speedOrderBlocked = true;
				}
				else if (MathUtils.Abs(playerInput.Move.Z) <= 0.25f)
				{
					this.m_speedOrderBlocked = false;
				}
				componentSteedBehavior.TurnOrder = playerInput.Move.X;
				componentSteedBehavior.JumpOrder = (playerInput.Jump > false);
				base.ComponentLocomotion.LookOrder = new Vector2(playerInput.Look.X, 0f);
			}
			else if (componentBoat != null)
			{
				componentBoat.TurnOrder = playerInput.Move.X;
				componentBoat.MoveOrder = playerInput.Move.Z;
				base.ComponentLocomotion.LookOrder = new Vector2(playerInput.Look.X, 0f);
				base.ComponentCreatureModel.RowLeftOrder = (playerInput.Move.X < -0.2f || playerInput.Move.Z > 0.2f);
				base.ComponentCreatureModel.RowRightOrder = (playerInput.Move.X > 0.2f || playerInput.Move.Z > 0.2f);
			}
			else
			{
				base.ComponentLocomotion.WalkOrder = new Vector2?(base.ComponentBody.IsSneaking ? (0.66f * new Vector2(playerInput.SneakMove.X, playerInput.SneakMove.Z)) : new Vector2(playerInput.Move.X, playerInput.Move.Z));
				base.ComponentLocomotion.FlyOrder = new Vector3?(new Vector3(0f, playerInput.Move.Y, 0f));
				base.ComponentLocomotion.TurnOrder = playerInput.Look * new Vector2(1f, 0f);
				base.ComponentLocomotion.JumpOrder = MathUtils.Max(playerInput.Jump > false, base.ComponentLocomotion.JumpOrder);
			}
			base.ComponentLocomotion.LookOrder += playerInput.Look * (SettingsManager.FlipVerticalAxis ? new Vector2(0f, -1f) : new Vector2(0f, 1f));
			int num = Terrain.ExtractContents(this.ComponentMiner.ActiveBlockValue);
			Block block = BlocksManager.Blocks[num];
			if (Time.PeriodicEvent(0.10000000149011612, 0.0))
			{
				if (CommonLib.WorkType != WorkType.Client)
				{
					CommonLib.Net.QueuePackage(new ComponentPlayerPackage(this, ComponentPlayerPackage.PlayerAction.BodyUpdate)
					{
						Except = this.PlayerData.Client
					});
				}
				else if (this.PlayerData.IsMainPlayer)
				{
					CommonLib.Net.QueuePackage(new ComponentPlayerPackage(this, ComponentPlayerPackage.PlayerAction.BodyUpdate));
				}
			}
			if (CommonLib.WorkType != WorkType.Local && !this.PlayerData.IsMainPlayer)
			{
				if (this.digEvents.Count > 0)
				{
					this.digEvent = this.digEvents[0];
					this.digEvents.RemoveAt(0);
				}
				if (this.digEvent.digEvent == ComponentPlayer.DigEvent.Start)
				{
					if (this.digEvent.NetDigRay != null && this.digEvent.NetDigRaycast != null)
					{
						this.ComponentMiner.Dig(this.digEvent.NetDigRaycast.Value, false);
					}
				}
				else if (this.digEvent.digEvent == ComponentPlayer.DigEvent.Cancel)
				{
					this.digEvent = default(ComponentPlayer.DigEventItem);
					this.digEvent.NetDigRaycast = null;
					this.digEvent.NetDigRay = null;
					this.ComponentMiner.DigCellFace = null;
					this.ComponentMiner.m_digProgress = 0f;
				}
				else if (this.digEvent.digEvent == ComponentPlayer.DigEvent.End)
				{
					if (this.digEvent.NetDigRay != null)
					{
						this.ComponentMiner.m_digProgress = 1f;
						if (this.digEvent.NetDigRaycast != null)
						{
							this.ComponentMiner.Dig(this.digEvent.NetDigRaycast.Value, true);
						}
					}
					this.digEvent = default(ComponentPlayer.DigEventItem);
					this.digEvent.NetDigRaycast = null;
					this.digEvent.NetDigRay = null;
					this.ComponentMiner.DigCellFace = null;
				}
				if (this.aimEvents.Count > 0)
				{
					this.aimEvent = this.aimEvents[0];
					this.aimEvents.RemoveAt(0);
				}
				if (this.aimEvent.aimEvent == ComponentPlayer.AimEvent.InProgress)
				{
					if (this.aimEvent.NetAim != null)
					{
						this.ComponentMiner.Aim(this.aimEvent.NetAim.Value, AimState.InProgress);
					}
				}
				else if (this.aimEvent.aimEvent == ComponentPlayer.AimEvent.Cancel)
				{
					if (this.aimEvent.NetAim != null)
					{
						this.ComponentMiner.Aim(this.aimEvent.NetAim.Value, AimState.Cancelled);
					}
					this.aimEvent.NetAim = null;
					this.aimEvent = default(ComponentPlayer.AimEventItem);
				}
				else if (this.aimEvent.aimEvent == ComponentPlayer.AimEvent.Complete)
				{
					if (this.aimEvent.NetAim != null)
					{
						this.ComponentMiner.Aim(this.aimEvent.NetAim.Value, AimState.Completed);
					}
					this.m_isAimBlocked = false;
					this.aimEvent.NetAim = null;
					this.aimEvent = default(ComponentPlayer.AimEventItem);
				}
				if (this.interactEvents.Count > 0)
				{
					this.interactEvent = this.interactEvents[0];
					this.interactEvents.RemoveAt(0);
				}
				if (this.interactEvent.interactEvent == ComponentPlayer.InteractEvent.Start)
				{
					if (!this.ComponentMiner.Use(this.interactEvent.NetInteractRay) && this.interactEvent.NetPlaceRaycast != null)
					{
						this.ComponentMiner.Interact(this.interactEvent.NetPlaceRaycast.Value);
					}
					this.interactEvent = default(ComponentPlayer.InteractEventItem);
				}
				else if (this.interactEvent.interactEvent == ComponentPlayer.InteractEvent.Place)
				{
					if (this.interactEvent.NetPlaceRaycast != null)
					{
						this.ComponentMiner.Place(this.interactEvent.NetPlaceRaycast.Value);
					}
					this.interactEvent = default(ComponentPlayer.InteractEventItem);
				}
			}
			if (CommonLib.WorkType == WorkType.Local || (CommonLib.WorkType != WorkType.Local && this.PlayerData.IsMainPlayer))
			{
				this.digEvent = default(ComponentPlayer.DigEventItem);
				this.interactEvent = default(ComponentPlayer.InteractEventItem);
				this.aimEvent = default(ComponentPlayer.AimEventItem);
				bool flag = false;
				if (playerInput.Interact != null && !flag && this.m_subsystemTime.GameTime - this.m_lastActionTime > 0.33000001311302185)
				{
					this.interactEvent.interactEvent = ComponentPlayer.InteractEvent.Start;
					this.interactEvent.NetInteractRay = playerInput.Interact.Value;
					if (!this.ComponentMiner.Use(this.interactEvent.NetInteractRay))
					{
						TerrainRaycastResult? terrainRaycastResult = this.ComponentMiner.Raycast<TerrainRaycastResult>(playerInput.Interact.Value, RaycastMode.Interaction, true, true, true);
						if (terrainRaycastResult != null)
						{
							this.interactEvent.NetPlaceRaycast = new TerrainRaycastResult?(terrainRaycastResult.Value);
							if (!this.ComponentMiner.Interact(terrainRaycastResult.Value))
							{
								this.interactEvent.interactEvent = ComponentPlayer.InteractEvent.Place;
								if (this.ComponentMiner.Place(terrainRaycastResult.Value))
								{
									this.m_subsystemTerrain.TerrainUpdater.RequestSynchronousUpdate();
									flag = true;
									this.m_isAimBlocked = true;
								}
							}
							else
							{
								this.m_subsystemTerrain.TerrainUpdater.RequestSynchronousUpdate();
								flag = true;
								this.m_isAimBlocked = true;
							}
						}
					}
					else
					{
						this.m_subsystemTerrain.TerrainUpdater.RequestSynchronousUpdate();
						flag = true;
						this.m_isAimBlocked = true;
					}
				}
				float num2 = (this.m_subsystemGameInfo.WorldSettings.GameMode == GameMode.Creative) ? 0.1f : 1.4f;
				if (playerInput.Aim != null && block.IsAimable && this.m_subsystemTime.GameTime - this.m_lastActionTime > (double)num2)
				{
					if (!this.m_isAimBlocked)
					{
						Ray3 value = playerInput.Aim.Value;
						Vector3 vector = this.GameWidget.ActiveCamera.WorldToScreen(value.Position + value.Direction, Matrix.Identity);
						Point2 size = Window.Size;
						if (this.ComponentInput.IsControlledByVr || (vector.X >= (float)size.X * 0.02f && vector.X < (float)size.X * 0.98f && vector.Y >= (float)size.Y * 0.02f && vector.Y < (float)size.Y * 0.98f))
						{
							this.m_aim = new Ray3?(value);
							this.aimEvent.aimEvent = ComponentPlayer.AimEvent.InProgress;
							this.aimEvent.NetAim = new Ray3?(value);
							if (this.ComponentMiner.Aim(value, AimState.InProgress))
							{
								this.aimEvent.aimEvent = ComponentPlayer.AimEvent.Cancel;
								this.ComponentMiner.Aim(this.m_aim.Value, AimState.Cancelled);
								this.m_aim = null;
								this.m_isAimBlocked = true;
							}
							else if (!this.m_aimHintIssued && Time.PeriodicEvent(1.0, 0.0))
							{
								Time.QueueTimeDelayedExecution(Time.RealTime + 3.0, delegate
								{
									if (!this.m_aimHintIssued && this.m_aim != null && !base.ComponentBody.IsSneaking)
									{
										this.m_aimHintIssued = true;
										this.ComponentGui.DisplaySmallMessage(LanguageControl.Get(ComponentPlayer.fName, 1), Color.White, true, true);
									}
								});
							}
						}
						else if (this.m_aim != null)
						{
							this.aimEvent.NetAim = this.m_aim;
							this.aimEvent.aimEvent = ComponentPlayer.AimEvent.Cancel;
							this.ComponentMiner.Aim(this.m_aim.Value, AimState.Cancelled);
							this.m_aim = null;
							this.m_isAimBlocked = true;
						}
					}
				}
				else
				{
					this.m_isAimBlocked = false;
					if (this.m_aim != null)
					{
						this.aimEvent.NetAim = this.m_aim;
						this.aimEvent.aimEvent = ComponentPlayer.AimEvent.Complete;
						this.ComponentMiner.Aim(this.m_aim.Value, AimState.Completed);
						this.m_aim = null;
						this.m_lastActionTime = this.m_subsystemTime.GameTime;
					}
				}
				flag |= (this.m_aim != null);
				if (playerInput.Dig != null && !flag && !this.m_isDigBlocked && this.m_subsystemTime.GameTime - this.m_lastActionTime > 0.33000001311302185)
				{
					TerrainRaycastResult? terrainRaycastResult2 = this.ComponentMiner.Raycast<TerrainRaycastResult>(playerInput.Dig.Value, RaycastMode.Digging, true, true, true);
					this.digEvent.digEvent = ComponentPlayer.DigEvent.Start;
					this.digEvent.NetDigRay = playerInput.Dig;
					this.digEvent.NetDigRaycast = terrainRaycastResult2;
					if (terrainRaycastResult2 != null && this.ComponentMiner.Dig(terrainRaycastResult2.Value, false))
					{
						this.digEvent.digEvent = ComponentPlayer.DigEvent.End;
						this.m_lastActionTime = this.m_subsystemTime.GameTime;
						this.m_subsystemTerrain.TerrainUpdater.RequestSynchronousUpdate();
					}
				}
				if (this.last_digEvent.digEvent == ComponentPlayer.DigEvent.Start && this.digEvent.digEvent == ComponentPlayer.DigEvent.None)
				{
					this.digEvent.digEvent = ComponentPlayer.DigEvent.Cancel;
				}
				if (playerInput.Hit != null && !flag && this.m_subsystemTime.GameTime - this.m_lastActionTime > 0.33000001311302185)
				{
					BodyRaycastResult? bodyRaycastResult = this.ComponentMiner.Raycast<BodyRaycastResult>(playerInput.Hit.Value, RaycastMode.Interaction, true, true, true);
					if (bodyRaycastResult != null)
					{
						flag = true;
						this.m_isDigBlocked = true;
						if (Vector3.Distance(bodyRaycastResult.Value.HitPoint(), base.ComponentCreatureModel.EyePosition) <= 2f)
						{
							Vector3 hitPosition = bodyRaycastResult.Value.HitPoint();
							Vector3 hitDirection = playerInput.Hit.Value.Direction;
							this.ComponentMiner.Hit(bodyRaycastResult.Value.ComponentBody, hitPosition, hitDirection);
							if (CommonLib.WorkType == WorkType.Client)
							{
								CommonLib.Net.QueuePackage(new ComponentPlayerPackage(this, bodyRaycastResult.Value.ComponentBody, hitPosition, hitDirection));
							}
						}
					}
				}
				if (playerInput.Dig == null)
				{
					this.m_isDigBlocked = false;
				}
				if (playerInput.Drop && this.ComponentMiner.Inventory != null)
				{
					if (CommonLib.WorkType != WorkType.Client)
					{
						this.DoDrop();
					}
					else
					{
						CommonLib.Net.QueuePackage(new ComponentPlayerPackage(this, ComponentPlayerPackage.PlayerAction.Drop));
					}
				}
				if (this.last_digEvent.digEvent != this.digEvent.digEvent || this.ComponentMiner.DigFaceChange)
				{
					this.ComponentMiner.DigFaceChange = false;
					this.last_digEvent = this.digEvent;
					CommonLib.Net.QueuePackage(new ComponentPlayerPackage(this, ComponentPlayerPackage.PlayerAction.DigEvent));
				}
				if (this.last_interactEvent.interactEvent != this.interactEvent.interactEvent)
				{
					this.last_interactEvent = this.interactEvent;
					CommonLib.Net.QueuePackage(new ComponentPlayerPackage(this, ComponentPlayerPackage.PlayerAction.InteractEvent));
				}
				if (this.last_aimEvent.aimEvent != this.aimEvent.aimEvent)
				{
					this.last_aimEvent = this.aimEvent;
					CommonLib.Net.QueuePackage(new ComponentPlayerPackage(this, ComponentPlayerPackage.PlayerAction.AimEvent));
				}
				if (playerInput.PickBlockType == null || flag)
				{
					return;
				}
				ComponentCreativeInventory componentCreativeInventory = this.ComponentMiner.Inventory as ComponentCreativeInventory;
				if (componentCreativeInventory == null)
				{
					return;
				}
				TerrainRaycastResult? terrainRaycastResult3 = this.ComponentMiner.Raycast<TerrainRaycastResult>(playerInput.PickBlockType.Value, RaycastMode.Digging, true, false, false);
				if (terrainRaycastResult3 == null)
				{
					return;
				}
				int value2 = terrainRaycastResult3.Value.Value;
				value2 = Terrain.ReplaceLight(value2, 0);
				int num3 = Terrain.ExtractContents(value2);
				Block block2 = BlocksManager.Blocks[num3];
				int num4 = 0;
				IEnumerable<int> creativeValues = block2.GetCreativeValues();
				if (block2.GetCreativeValues().Contains(value2))
				{
					num4 = value2;
				}
				if (num4 == 0 && !block2.IsNonDuplicable)
				{
					List<BlockDropValue> list = new List<BlockDropValue>();
					bool flag2;
					block2.GetDropValues(this.m_subsystemTerrain, value2, 0, int.MaxValue, list, out flag2);
					if (list.Count > 0 && list[0].Count > 0)
					{
						num4 = list[0].Value;
					}
				}
				if (num4 == 0)
				{
					num4 = creativeValues.FirstOrDefault<int>();
				}
				if (num4 == 0)
				{
					return;
				}
				int num5 = -1;
				for (int i = 0; i < 10; i++)
				{
					if (componentCreativeInventory.GetSlotCapacity(i, num4) > 0 && componentCreativeInventory.GetSlotCount(i) > 0 && componentCreativeInventory.GetSlotValue(i) == num4)
					{
						num5 = i;
						break;
					}
				}
				if (num5 < 0)
				{
					for (int j = 0; j < 10; j++)
					{
						if (componentCreativeInventory.GetSlotCapacity(j, num4) > 0 && (componentCreativeInventory.GetSlotCount(j) == 0 || componentCreativeInventory.GetSlotValue(j) == 0))
						{
							num5 = j;
							break;
						}
					}
				}
				if (num5 < 0)
				{
					num5 = componentCreativeInventory.ActiveSlotIndex;
				}
				componentCreativeInventory.RemoveSlotItems(num5, int.MaxValue);
				componentCreativeInventory.AddSlotItems(num5, num4, 1);
				componentCreativeInventory.ActiveSlotIndex = num5;
				this.ComponentGui.DisplaySmallMessage(block2.GetDisplayName(this.m_subsystemTerrain, value2), Color.White, false, false);
				this.m_subsystemAudio.PlaySound("Audio/UI/ButtonClick", 1f, 0f, 0f, 0f);
			}
		}

		// Token: 0x06001508 RID: 5384 RVA: 0x000C98BC File Offset: 0x000C7ABC
		public override void Load(ValuesDictionary valuesDictionary, IdToEntityMap idToEntityMap)
		{
			base.Load(valuesDictionary, idToEntityMap);
			this.m_subsystemGameInfo = base.Project.FindSubsystem<SubsystemGameInfo>(true);
			this.m_subsystemTime = base.Project.FindSubsystem<SubsystemTime>(true);
			this.m_subsystemAudio = base.Project.FindSubsystem<SubsystemAudio>(true);
			this.m_subsystemPickables = base.Project.FindSubsystem<SubsystemPickables>(true);
			this.m_subsystemTerrain = base.Project.FindSubsystem<SubsystemTerrain>(true);
			this.ComponentGui = base.Entity.FindComponent<ComponentGui>(true);
			this.ComponentInput = base.Entity.FindComponent<ComponentInput>(true);
			this.ComponentScreenOverlays = base.Entity.FindComponent<ComponentScreenOverlays>(true);
			this.ComponentBlockHighlight = base.Entity.FindComponent<ComponentBlockHighlight>(true);
			this.ComponentAimingSights = base.Entity.FindComponent<ComponentAimingSights>(true);
			this.ComponentMiner = base.Entity.FindComponent<ComponentMiner>(true);
			this.ComponentRider = base.Entity.FindComponent<ComponentRider>(true);
			this.ComponentSleep = base.Entity.FindComponent<ComponentSleep>(true);
			this.ComponentVitalStats = base.Entity.FindComponent<ComponentVitalStats>(true);
			this.ComponentSickness = base.Entity.FindComponent<ComponentSickness>(true);
			this.ComponentFlu = base.Entity.FindComponent<ComponentFlu>(true);
			this.ComponentLevel = base.Entity.FindComponent<ComponentLevel>(true);
			this.ComponentClothing = base.Entity.FindComponent<ComponentClothing>(true);
			this.ComponentOuterClothingModel = base.Entity.FindComponent<ComponentOuterClothingModel>(true);
			int playerIndex = valuesDictionary.GetValue<int>("PlayerIndex");
			this.PlayerGuid = valuesDictionary.GetValue<Guid>("PlayerGuid", CommonLib.Net.Self.GUID);
			SubsystemPlayers subsystemPlayers = base.Project.FindSubsystem<SubsystemPlayers>();
			this.PlayerData = subsystemPlayers.PlayersData.Find((PlayerData d) => d.PlayerGUID == this.PlayerGuid);
			if (this.PlayerData == null)
			{
				throw new Exception(string.Format("Player data not found for guid {0}", this.PlayerGuid));
			}
		}

		// Token: 0x06001509 RID: 5385 RVA: 0x000C9AA2 File Offset: 0x000C7CA2
		public override void Save(ValuesDictionary valuesDictionary, EntityToIdMap entityToIdMap)
		{
			base.Save(valuesDictionary, entityToIdMap);
			valuesDictionary.SetValue<int>("PlayerIndex", this.PlayerData.PlayerIndex);
			valuesDictionary.SetValue<Guid>("PlayerGuid", this.PlayerData.PlayerGUID);
		}

		// Token: 0x04000D92 RID: 3474
		public SubsystemGameInfo m_subsystemGameInfo;

		// Token: 0x04000D93 RID: 3475
		public SubsystemTime m_subsystemTime;

		// Token: 0x04000D94 RID: 3476
		public SubsystemAudio m_subsystemAudio;

		// Token: 0x04000D95 RID: 3477
		public SubsystemPickables m_subsystemPickables;

		// Token: 0x04000D96 RID: 3478
		public SubsystemTerrain m_subsystemTerrain;

		// Token: 0x04000D97 RID: 3479
		public bool m_aimHintIssued;

		// Token: 0x04000D98 RID: 3480
		public static string fName = "ComponentPlayer";

		// Token: 0x04000D99 RID: 3481
		public double m_lastActionTime;

		// Token: 0x04000D9A RID: 3482
		public bool m_speedOrderBlocked;

		// Token: 0x04000D9B RID: 3483
		public Ray3? m_aim;

		// Token: 0x04000D9C RID: 3484
		public bool m_isAimBlocked;

		// Token: 0x04000D9D RID: 3485
		public bool m_isDigBlocked;

		// Token: 0x04000DAD RID: 3501
		public Guid PlayerGuid;

		// Token: 0x04000DAE RID: 3502
		public ComponentPlayer.InteractEventItem interactEvent;

		// Token: 0x04000DAF RID: 3503
		public ComponentPlayer.AimEventItem aimEvent;

		// Token: 0x04000DB0 RID: 3504
		public ComponentPlayer.DigEventItem digEvent;

		// Token: 0x04000DB1 RID: 3505
		public ComponentPlayer.InteractEventItem last_interactEvent;

		// Token: 0x04000DB2 RID: 3506
		public ComponentPlayer.AimEventItem last_aimEvent;

		// Token: 0x04000DB3 RID: 3507
		public ComponentPlayer.DigEventItem last_digEvent;

		// Token: 0x04000DB4 RID: 3508
		public DragHostWidget m_dragHostWidget;

		// Token: 0x04000DB5 RID: 3509
		public List<ComponentPlayer.AimEventItem> aimEvents = new List<ComponentPlayer.AimEventItem>();

		// Token: 0x04000DB6 RID: 3510
		public List<ComponentPlayer.DigEventItem> digEvents = new List<ComponentPlayer.DigEventItem>();

		// Token: 0x04000DB7 RID: 3511
		public List<ComponentPlayer.InteractEventItem> interactEvents = new List<ComponentPlayer.InteractEventItem>();

		// Token: 0x04000DB8 RID: 3512
		public byte LastActiveSlot;

		// Token: 0x02000630 RID: 1584
		public enum InteractEvent
		{
			// Token: 0x040020DF RID: 8415
			None,
			// Token: 0x040020E0 RID: 8416
			Start,
			// Token: 0x040020E1 RID: 8417
			Place
		}

		// Token: 0x02000631 RID: 1585
		public enum AimEvent
		{
			// Token: 0x040020E3 RID: 8419
			None,
			// Token: 0x040020E4 RID: 8420
			InProgress,
			// Token: 0x040020E5 RID: 8421
			Cancel,
			// Token: 0x040020E6 RID: 8422
			Complete
		}

		// Token: 0x02000632 RID: 1586
		public enum DigEvent
		{
			// Token: 0x040020E8 RID: 8424
			None,
			// Token: 0x040020E9 RID: 8425
			Start,
			// Token: 0x040020EA RID: 8426
			Cancel,
			// Token: 0x040020EB RID: 8427
			End
		}

		// Token: 0x02000633 RID: 1587
		public struct DigEventItem
		{
			// Token: 0x040020EC RID: 8428
			public ComponentPlayer.DigEvent digEvent;

			// Token: 0x040020ED RID: 8429
			public Ray3? NetDigRay;

			// Token: 0x040020EE RID: 8430
			public TerrainRaycastResult? NetDigRaycast;
		}

		// Token: 0x02000634 RID: 1588
		public struct AimEventItem
		{
			// Token: 0x040020EF RID: 8431
			public ComponentPlayer.AimEvent aimEvent;

			// Token: 0x040020F0 RID: 8432
			public Ray3? NetAim;
		}

		// Token: 0x02000635 RID: 1589
		public struct InteractEventItem
		{
			// Token: 0x040020F1 RID: 8433
			public ComponentPlayer.InteractEvent interactEvent;

			// Token: 0x040020F2 RID: 8434
			public Ray3 NetInteractRay;

			// Token: 0x040020F3 RID: 8435
			public TerrainRaycastResult? NetPlaceRaycast;
		}
	}
}
