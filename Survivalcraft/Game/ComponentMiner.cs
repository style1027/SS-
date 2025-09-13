using System;
using System.Globalization;
using Engine;
using Game.NetWork;
using Game.NetWork.Packages;
using Game.Server.PlayerEvent;
using GameEntitySystem;
using TemplatesDatabase;

namespace Game
{
	// Token: 0x02000247 RID: 583
	public class ComponentMiner : Component, IUpdateable
	{
		// Token: 0x1700022D RID: 557
		// (get) Token: 0x0600142F RID: 5167 RVA: 0x000C36BE File Offset: 0x000C18BE
		// (set) Token: 0x06001430 RID: 5168 RVA: 0x000C36C6 File Offset: 0x000C18C6
		public ComponentCreature ComponentCreature { get; set; }

		// Token: 0x1700022E RID: 558
		// (get) Token: 0x06001431 RID: 5169 RVA: 0x000C36CF File Offset: 0x000C18CF
		// (set) Token: 0x06001432 RID: 5170 RVA: 0x000C36D7 File Offset: 0x000C18D7
		public ComponentPlayer ComponentPlayer { get; set; }

		// Token: 0x1700022F RID: 559
		// (get) Token: 0x06001433 RID: 5171 RVA: 0x000C36E0 File Offset: 0x000C18E0
		// (set) Token: 0x06001434 RID: 5172 RVA: 0x000C36E8 File Offset: 0x000C18E8
		public float AutoInteractRate { get; set; }

		// Token: 0x17000230 RID: 560
		// (get) Token: 0x06001435 RID: 5173 RVA: 0x000C36F1 File Offset: 0x000C18F1
		// (set) Token: 0x06001436 RID: 5174 RVA: 0x000C36F9 File Offset: 0x000C18F9
		public IInventory Inventory { get; set; }

		// Token: 0x17000231 RID: 561
		// (get) Token: 0x06001437 RID: 5175 RVA: 0x000C3702 File Offset: 0x000C1902
		public int ActiveBlockValue
		{
			get
			{
				if (this.Inventory == null)
				{
					return 0;
				}
				return this.Inventory.GetSlotValue(this.Inventory.ActiveSlotIndex);
			}
		}

		// Token: 0x17000232 RID: 562
		// (get) Token: 0x06001438 RID: 5176 RVA: 0x000C3724 File Offset: 0x000C1924
		// (set) Token: 0x06001439 RID: 5177 RVA: 0x000C3731 File Offset: 0x000C1931
		public float AttackPower
		{
			get
			{
				return this.m_attackPower.Get();
			}
			set
			{
				this.m_attackPower.Set(value);
			}
		}

		// Token: 0x17000233 RID: 563
		// (get) Token: 0x0600143A RID: 5178 RVA: 0x000C373F File Offset: 0x000C193F
		// (set) Token: 0x0600143B RID: 5179 RVA: 0x000C3747 File Offset: 0x000C1947
		public float PokingPhase { get; set; }

		// Token: 0x17000234 RID: 564
		// (get) Token: 0x0600143C RID: 5180 RVA: 0x000C3750 File Offset: 0x000C1950
		// (set) Token: 0x0600143D RID: 5181 RVA: 0x000C3758 File Offset: 0x000C1958
		public CellFace? DigCellFace { get; set; }

		// Token: 0x17000235 RID: 565
		// (get) Token: 0x0600143E RID: 5182 RVA: 0x000C3764 File Offset: 0x000C1964
		public float DigTime
		{
			get
			{
				if (this.DigCellFace == null)
				{
					return 0f;
				}
				return (float)(this.m_subsystemTime.GameTime - this.m_digStartTime);
			}
		}

		// Token: 0x17000236 RID: 566
		// (get) Token: 0x0600143F RID: 5183 RVA: 0x000C379C File Offset: 0x000C199C
		public float DigProgress
		{
			get
			{
				if (this.DigCellFace == null)
				{
					return 0f;
				}
				return this.m_digProgress;
			}
		}

		// Token: 0x17000237 RID: 567
		// (get) Token: 0x06001440 RID: 5184 RVA: 0x000C37C5 File Offset: 0x000C19C5
		public UpdateOrder UpdateOrder
		{
			get
			{
				return UpdateOrder.Default;
			}
		}

		// Token: 0x06001441 RID: 5185 RVA: 0x000C37C8 File Offset: 0x000C19C8
		public void Poke(bool forceRestart)
		{
			if (forceRestart)
			{
				this.PokingPhase = 0.0001f;
				return;
			}
			this.PokingPhase = MathUtils.Max(0.0001f, this.PokingPhase);
		}

		// Token: 0x06001442 RID: 5186 RVA: 0x000C37F0 File Offset: 0x000C19F0
		public bool Dig(TerrainRaycastResult raycastResult, bool isEnd = false)
		{
			Territoriy territoriy;
			if (SubsystemBedrockBlockBehavior.CheckIsInTerritoriy(raycastResult.CellFace.X, raycastResult.CellFace.Z, out territoriy) && !SubsystemBedrockBlockBehavior.AllowPlayerAction(this.ComponentPlayer, territoriy))
			{
				if (Time.PeriodicEvent(1.0, 0.0))
				{
					this.ComponentPlayer.ComponentGui.DisplaySmallMessage("你在这里没有方块挖掘权限", Color.Yellow, false, false);
				}
				return false;
			}
			bool result = false;
			this.m_lastDigFrameIndex = Time.FrameIndex;
			CellFace cellFace = raycastResult.CellFace;
			int cellValue = this.m_subsystemTerrain.Terrain.GetCellValue(cellFace.X, cellFace.Y, cellFace.Z);
			if (cellValue == Terrain.MakeBlockValue(1, 0, 1) && !this.ComponentPlayer.PlayerData.ServerManager && territoriy != null && this.ComponentPlayer.PlayerData.PlayerGUID != territoriy.OwnerGuid)
			{
				this.ComponentPlayer.ComponentGui.DisplaySmallMessage("只有领地拥有者才可挖掘", Color.Yellow, false, true);
				return false;
			}
			int num = Terrain.ExtractContents(cellValue);
			Block block = BlocksManager.Blocks[num];
			int activeBlockValue = this.ActiveBlockValue;
			int num2 = Terrain.ExtractContents(activeBlockValue);
			Block block2 = BlocksManager.Blocks[num2];
			if (this.DigCellFace == null || this.DigCellFace.Value.X != cellFace.X || this.DigCellFace.Value.Y != cellFace.Y || this.DigCellFace.Value.Z != cellFace.Z)
			{
				this.m_digStartTime = this.m_subsystemTime.GameTime;
				this.DigCellFace = new CellFace?(cellFace);
				this.DigFaceChange = true;
			}
			float num3 = this.CalculateDigTime(cellValue, num2);
			this.m_digProgress = ((num3 > 0f) ? MathUtils.Saturate((float)(this.m_subsystemTime.GameTime - this.m_digStartTime) / num3) : 1f);
			if (!this.CanUseTool(activeBlockValue))
			{
				this.m_digProgress = 0f;
				if (this.m_subsystemTime.PeriodicGameTimeEvent(5.0, this.m_digStartTime + 1.0))
				{
					ComponentPlayer componentPlayer = this.ComponentPlayer;
					if (componentPlayer != null)
					{
						componentPlayer.ComponentGui.DisplaySmallMessage(string.Format(LanguageControl.Get(ComponentMiner.fName, 1), block2.PlayerLevelRequired, block2.GetDisplayName(this.m_subsystemTerrain, activeBlockValue)), Color.White, true, true);
					}
				}
			}
			bool flag = this.ComponentPlayer != null && !this.ComponentPlayer.ComponentInput.IsControlledByTouch && this.m_subsystemGameInfo.WorldSettings.GameMode == GameMode.Creative;
			bool flag2 = flag || (this.m_lastPokingPhase <= 0.5f && this.PokingPhase > 0.5f);
			ModsManager.HookAction("OnMinerDig", delegate(ModLoader modLoader)
			{
				bool flag3;
				modLoader.OnMinerDig(this, raycastResult, ref this.m_digProgress, out flag3);
				flag2 = (flag2 || flag3);
				return false;
			});
			if (!this.ComponentPlayer.PlayerData.IsMainPlayer)
			{
				flag2 = isEnd;
				this.m_digProgress += 0.2f;
			}
			if ((this.m_subsystemGameInfo.WorldSettings.GameMode == GameMode.Survival || this.m_subsystemGameInfo.WorldSettings.GameMode == GameMode.Harmless) && this.ComponentPlayer != null && num3 >= 3f && this.m_digProgress > 0.5f && (this.m_lastToolHintTime == 0.0 || Time.FrameStartTime - this.m_lastToolHintTime > 300.0))
			{
				bool flag4 = num3 == this.CalculateDigTime(cellValue, 0);
				int num4 = this.FindBestInventoryToolForDigging(cellValue);
				if (num4 == 0)
				{
					if (num2 != 23 && flag4)
					{
						this.ComponentPlayer.ComponentGui.DisplaySmallMessage(LanguageControl.Get(new string[]
						{
							ComponentMiner.fName,
							"11"
						}), Color.White, true, true);
						this.m_lastToolHintTime = Time.FrameStartTime;
					}
				}
				else if (this.CalculateDigTime(cellValue, Terrain.ExtractContents(num4)) < 0.5f * num3 || flag)
				{
					string displayName = BlocksManager.Blocks[Terrain.ExtractContents(num4)].GetDisplayName(this.m_subsystemTerrain, num4);
					this.ComponentPlayer.ComponentGui.DisplaySmallMessage("使用:" + displayName + "更快挖掘", Color.White, true, true);
					this.m_lastToolHintTime = Time.FrameStartTime;
				}
			}
			if (flag2)
			{
				if (this.m_digProgress >= 1f)
				{
					this.DigCellFace = null;
					if (flag)
					{
						this.Poke(true);
					}
					BlockPlacementData digValue = block.GetDigValue(this.m_subsystemTerrain, this, cellValue, activeBlockValue, raycastResult);
					if (!PlayerBreakAndPlaceBlockEventManager.PlayerBreakEvent(this.ComponentPlayer, new Point3(digValue.CellFace.X, digValue.CellFace.Y, digValue.CellFace.Z), cellValue, block2.ToolLevel))
					{
						return false;
					}
					this.m_subsystemTerrain.DestroyCell(block2.ToolLevel, digValue.CellFace.X, digValue.CellFace.Y, digValue.CellFace.Z, digValue.Value, false, false, this);
					this.m_subsystemSoundMaterials.PlayImpactSound(cellValue, new Vector3((float)cellFace.X, (float)cellFace.Y, (float)cellFace.Z), 2f);
					this.DamageActiveTool(1);
					if (this.ComponentCreature.PlayerStats != null)
					{
						this.ComponentCreature.PlayerStats.BlocksDug += 1L;
					}
					result = true;
					BlockDebrisParticleSystem particleSystem = block.CreateDebrisParticleSystem(this.m_subsystemTerrain, raycastResult.HitPoint(0.1f), cellValue, 0.65f);
					base.Project.FindSubsystem<SubsystemParticles>(true).AddParticleSystem(particleSystem);
				}
				else
				{
					this.m_subsystemSoundMaterials.PlayImpactSound(cellValue, new Vector3((float)cellFace.X, (float)cellFace.Y, (float)cellFace.Z), 1f);
				}
			}
			return result;
		}

		// Token: 0x06001443 RID: 5187 RVA: 0x000C3E18 File Offset: 0x000C2018
		public bool Place(TerrainRaycastResult raycastResult)
		{
			Territoriy territoriy;
			if (SubsystemBedrockBlockBehavior.CheckIsInTerritoriy(raycastResult.CellFace.X, raycastResult.CellFace.Z, out territoriy) && !SubsystemBedrockBlockBehavior.AllowPlayerAction(this.ComponentPlayer, territoriy))
			{
				if (Time.PeriodicEvent(1.0, 0.0))
				{
					this.ComponentPlayer.ComponentGui.DisplaySmallMessage("你在这里没有方块放置权限", Color.Yellow, false, false);
				}
				return false;
			}
			if (SubsystemBedrockBlockBehavior.Territories.ContainsKey(this.ComponentPlayer.PlayerGuid) && this.ActiveBlockValue == Terrain.MakeBlockValue(1, 0, 1))
			{
				this.ComponentPlayer.ComponentGui.DisplaySmallMessage("你需要挖掉原来的领地石才能放置新的", Color.Red, false, true);
				return false;
			}
			if (this.Place(raycastResult, this.ActiveBlockValue))
			{
				if (this.Inventory != null && CommonLib.WorkType != WorkType.Client)
				{
					this.Inventory.RemoveSlotItems(this.Inventory.ActiveSlotIndex, 1);
				}
				return true;
			}
			return false;
		}

		// Token: 0x06001444 RID: 5188 RVA: 0x000C3F08 File Offset: 0x000C2108
		public bool Place(TerrainRaycastResult raycastResult, int value)
		{
			int num = Terrain.ExtractContents(value);
			if (this.m_subsystemGameInfo.WorldSettings.IsBlockDiable(value))
			{
				this.ComponentPlayer.ComponentGui.DisplaySmallMessage("此物品已被禁用", Color.Red, false, true);
				return false;
			}
			if (BlocksManager.Blocks[num].IsPlaceable)
			{
				Block block = BlocksManager.Blocks[num];
				BlockPlacementData placementData = block.GetPlacementValue(this.m_subsystemTerrain, this, value, raycastResult);
				if (placementData.Value != 0)
				{
					Point3 point = CellFace.FaceToPoint3(placementData.CellFace.Face);
					int num2 = placementData.CellFace.X + point.X;
					int num3 = placementData.CellFace.Y + point.Y;
					int num4 = placementData.CellFace.Z + point.Z;
					bool placed = false;
					ModsManager.HookAction("OnMinerPlace", delegate(ModLoader modLoader)
					{
						bool Placed;
						modLoader.OnMinerPlace(this, raycastResult, num2, num3, num4, value, out Placed);
						placed = (placed || Placed);
						return false;
					});
					if (placed)
					{
						return true;
					}
					int oldBlockId = this.m_subsystemTerrain.Terrain.GetCellContents(num2, num3, num4);
					if (oldBlockId == 1)
					{
						return false;
					}
					if ((oldBlockId == 233 || oldBlockId == 232 || oldBlockId == 229 || oldBlockId == 226) && num == 1)
					{
						return false;
					}
					if (num3 > 0 && num3 < 255 && (ComponentMiner.IsBlockPlacingAllowed(this.ComponentCreature.ComponentBody) || this.m_subsystemGameInfo.WorldSettings.GameMode <= GameMode.Survival))
					{
						bool flag = false;
						if (block.IsCollidable)
						{
							BoundingBox boundingBox = this.ComponentCreature.ComponentBody.BoundingBox;
							boundingBox.Min += new Vector3(0.2f);
							boundingBox.Max -= new Vector3(0.2f);
							foreach (BoundingBox box in block.GetCustomCollisionBoxes(this.m_subsystemTerrain, placementData.Value))
							{
								box.Min += new Vector3((float)num2, (float)num3, (float)num4);
								box.Max += new Vector3((float)num2, (float)num3, (float)num4);
								if (boundingBox.Intersection(box))
								{
									flag = true;
									break;
								}
							}
						}
						if (!flag)
						{
							if (!PlayerBreakAndPlaceBlockEventManager.PlayerPlaceEvent(this.ComponentPlayer, new Point3(num2, num3, num4), placementData.Value))
							{
								return false;
							}
							SubsystemBlockBehavior[] blockBehaviors = this.m_subsystemBlockBehaviors.GetBlockBehaviors(Terrain.ExtractContents(placementData.Value), this, new Point3?(new Point3(num2, num3, num4)));
							for (int j = 0; j < blockBehaviors.Length; j++)
							{
								blockBehaviors[j].OnBlockPlaced(this, num2, num3, num4, ref placementData, value);
							}
							this.m_subsystemTerrain.DestroyCell(0, num2, num3, num4, placementData.Value, false, false, this);
							this.m_subsystemAudio.PlaySound("Audio/BlockPlaced", 1f, 0f, new Vector3((float)placementData.CellFace.X, (float)placementData.CellFace.Y, (float)placementData.CellFace.Z), 5f, false);
							this.Poke(false);
							if (this.ComponentCreature.PlayerStats != null)
							{
								this.ComponentCreature.PlayerStats.BlocksPlaced += 1L;
							}
							return true;
						}
					}
				}
			}
			return false;
		}

		// Token: 0x06001445 RID: 5189 RVA: 0x000C4304 File Offset: 0x000C2504
		public bool Use(Ray3 ray)
		{
			object obj = this.Raycast(ray, RaycastMode.Digging, true, true, true);
			if (obj is TerrainRaycastResult)
			{
				CellFace cellFace = ((TerrainRaycastResult)obj).CellFace;
				Territoriy territoriy;
				if (SubsystemBedrockBlockBehavior.CheckIsInTerritoriy(cellFace.X, cellFace.Z, out territoriy) && !SubsystemBedrockBlockBehavior.AllowPlayerAction(this.ComponentPlayer, territoriy))
				{
					ComponentPlayer componentPlayer = this.ComponentPlayer;
					if (componentPlayer != null)
					{
						componentPlayer.ComponentGui.DisplaySmallMessage("你在这里没有方块使用权限", Color.Yellow, false, false);
					}
					return false;
				}
			}
			int num = Terrain.ExtractContents(this.ActiveBlockValue);
			Block block = BlocksManager.Blocks[num];
			if (this.ComponentPlayer != null && !PlayerInteractEventManager.Use(this.ComponentPlayer, obj, this.ActiveBlockValue))
			{
				return false;
			}
			if (!this.CanUseTool(this.ActiveBlockValue))
			{
				ComponentPlayer componentPlayer2 = this.ComponentPlayer;
				if (componentPlayer2 != null)
				{
					componentPlayer2.ComponentGui.DisplaySmallMessage(string.Format(LanguageControl.Get(ComponentMiner.fName, 1), block.PlayerLevelRequired, block.GetDisplayName(this.m_subsystemTerrain, this.ActiveBlockValue)), Color.White, true, true);
				}
				this.Poke(false);
				return false;
			}
			SubsystemBlockBehavior[] blockBehaviors = this.m_subsystemBlockBehaviors.GetBlockBehaviors(num, this, new Point3?(Terrain.ToCell(ray.Position)));
			for (int i = 0; i < blockBehaviors.Length; i++)
			{
				if (blockBehaviors[i].OnUse(ray, this))
				{
					this.Poke(false);
					return true;
				}
			}
			return false;
		}

		// Token: 0x06001446 RID: 5190 RVA: 0x000C4458 File Offset: 0x000C2658
		public bool Interact(TerrainRaycastResult raycastResult)
		{
			Territoriy territoriy;
			if (SubsystemBedrockBlockBehavior.CheckIsInTerritoriy(raycastResult.CellFace.X, raycastResult.CellFace.Z, out territoriy) && !SubsystemBedrockBlockBehavior.AllowPlayerAction(this.ComponentPlayer, territoriy))
			{
				ComponentPlayer componentPlayer = this.ComponentPlayer;
				if (componentPlayer != null)
				{
					componentPlayer.ComponentGui.DisplaySmallMessage("你在这里没有方块交互权限", Color.Yellow, false, false);
				}
				return false;
			}
			if (this.ComponentPlayer != null && !PlayerInteractEventManager.Interact(this.ComponentPlayer, raycastResult.CellFace))
			{
				return false;
			}
			int cellContents = this.m_subsystemTerrain.Terrain.GetCellContents(raycastResult.CellFace.X, raycastResult.CellFace.Y, raycastResult.CellFace.Z);
			SubsystemBlockBehavior[] blockBehaviors = this.m_subsystemBlockBehaviors.GetBlockBehaviors(cellContents, this, new Point3?(raycastResult.CellFace.Point));
			for (int i = 0; i < blockBehaviors.Length; i++)
			{
				if (blockBehaviors[i].OnInteract(raycastResult, this))
				{
					if (this.ComponentCreature.PlayerStats != null)
					{
						this.ComponentCreature.PlayerStats.BlocksInteracted += 1L;
					}
					this.Poke(false);
					return true;
				}
			}
			return false;
		}

		// Token: 0x06001447 RID: 5191 RVA: 0x000C4570 File Offset: 0x000C2770
		public void Hit(ComponentBody componentBody, Vector3 hitPoint, Vector3 hitDirection)
		{
			if (this.m_subsystemTime.GameTime - this.m_lastHitTime <= 0.6600000262260437)
			{
				return;
			}
			this.m_lastHitTime = this.m_subsystemTime.GameTime;
			Block block = BlocksManager.Blocks[Terrain.ExtractContents(this.ActiveBlockValue)];
			if (!this.CanUseTool(this.ActiveBlockValue))
			{
				ComponentPlayer componentPlayer = this.ComponentPlayer;
				if (componentPlayer != null)
				{
					componentPlayer.ComponentGui.DisplaySmallMessage(string.Format(LanguageControl.Get(ComponentMiner.fName, 1), block.PlayerLevelRequired, block.GetDisplayName(this.m_subsystemTerrain, this.ActiveBlockValue)), Color.White, true, true);
				}
				this.Poke(false);
				return;
			}
			float num = 0f;
			float num2 = 1f;
			float num3 = 1f;
			if (this.ActiveBlockValue != 0)
			{
				num = block.GetMeleePower(this.ActiveBlockValue) * this.AttackPower * this.m_random.Float(0.8f, 1.2f);
				num2 = block.GetMeleeHitProbability(this.ActiveBlockValue);
			}
			else
			{
				num = this.AttackPower * this.m_random.Float(0.8f, 1.2f);
				num2 = 0.66f;
			}
			ModsManager.HookAction("OnMinerHit", delegate(ModLoader modLoader)
			{
				bool Hitted;
				modLoader.OnMinerHit(this, componentBody, hitPoint, hitDirection, ref num, ref num2, ref num3, out Hitted);
				return Hitted;
			});
			if (this.ComponentPlayer != null && !PlayerInteractEventManager.Hit(this.ComponentPlayer, componentBody, hitPoint, hitDirection))
			{
				return;
			}
			bool flag;
			if (this.ComponentPlayer != null)
			{
				this.m_subsystemAudio.PlaySound("Audio/Swoosh", 1f, this.m_random.Float(-0.2f, 0.2f), componentBody.Position, 3f, false);
				flag = this.m_random.Bool(num2);
				num *= this.ComponentPlayer.ComponentLevel.StrengthFactor;
			}
			else
			{
				flag = this.m_random.Bool(num3);
			}
			if (flag)
			{
				ComponentMiner.AttackBody(componentBody, this.ComponentCreature, hitPoint, hitDirection, num, true);
				this.DamageActiveTool(1);
			}
			else if (this.ComponentCreature is ComponentPlayer)
			{
				Vector3 position = hitPoint + 0.75f * hitDirection;
				Vector3 velocity = 1f * hitDirection + this.ComponentCreature.ComponentBody.Velocity;
				string text = LanguageControl.Get(ComponentMiner.fName, 2);
				if (CommonLib.WorkType != WorkType.Client)
				{
					CommonLib.Net.QueuePackage(new ComponentHealthPackage(position, velocity, Color.White, text));
					HitValueParticleSystem particleSystem = new HitValueParticleSystem(position, velocity, Color.White, text);
					ModsManager.HookAction("SetHitValueParticleSystem", delegate(ModLoader modLoader)
					{
						modLoader.SetHitValueParticleSystem(particleSystem, false);
						return false;
					});
					base.Project.FindSubsystem<SubsystemParticles>(true).AddParticleSystem(particleSystem);
				}
			}
			if (this.ComponentCreature.PlayerStats != null)
			{
				this.ComponentCreature.PlayerStats.MeleeAttacks += 1L;
				if (flag)
				{
					this.ComponentCreature.PlayerStats.MeleeHits += 1L;
				}
			}
			this.Poke(false);
		}

		// Token: 0x06001448 RID: 5192 RVA: 0x000C48E8 File Offset: 0x000C2AE8
		public bool Aim(Ray3 aim, AimState state)
		{
			int num = Terrain.ExtractContents(this.ActiveBlockValue);
			Block block = BlocksManager.Blocks[num];
			if (this.ComponentPlayer != null && !PlayerInteractEventManager.Aim(this.ComponentPlayer, this.ActiveBlockValue, aim, state))
			{
				return false;
			}
			if (block.IsAimable)
			{
				if (!this.CanUseTool(this.ActiveBlockValue))
				{
					ComponentPlayer componentPlayer = this.ComponentPlayer;
					if (componentPlayer != null)
					{
						componentPlayer.ComponentGui.DisplaySmallMessage(string.Format(LanguageControl.Get(ComponentMiner.fName, 1), block.PlayerLevelRequired, block.GetDisplayName(this.m_subsystemTerrain, this.ActiveBlockValue)), Color.White, true, true);
					}
					this.Poke(false);
					return true;
				}
				SubsystemBlockBehavior[] blockBehaviors = this.m_subsystemBlockBehaviors.GetBlockBehaviors(num, this, new Point3?(Terrain.ToCell(aim.Position)));
				for (int i = 0; i < blockBehaviors.Length; i++)
				{
					if (blockBehaviors[i].OnAim(aim, this, state))
					{
						return true;
					}
				}
			}
			return false;
		}

		// Token: 0x06001449 RID: 5193 RVA: 0x000C49D0 File Offset: 0x000C2BD0
		public object Raycast(Ray3 ray, RaycastMode mode, bool raycastTerrain = true, bool raycastBodies = true, bool raycastMovingBlocks = true)
		{
			float reach = (this.m_subsystemGameInfo.WorldSettings.GameMode == GameMode.Creative) ? SettingsManager.CreativeReach : 5f;
			Vector3 creaturePosition = this.ComponentCreature.ComponentCreatureModel.EyePosition;
			Vector3 start = ray.Position;
			Vector3 direction = Vector3.Normalize(ray.Direction);
			Vector3 end = ray.Position + direction * 15f;
			Point3 startCell = Terrain.ToCell(start);
			BodyRaycastResult? bodyRaycastResult = this.m_subsystemBodies.Raycast(start, end, 0.35f, (ComponentBody body, float distance) => Vector3.DistanceSquared(start + distance * direction, creaturePosition) <= reach * reach && body.Entity != this.Entity && !body.IsChildOfBody(this.ComponentCreature.ComponentBody) && !this.ComponentCreature.ComponentBody.IsChildOfBody(body) && Vector3.Dot(Vector3.Normalize(body.BoundingBox.Center() - start), direction) > 0.7f);
			MovingBlocksRaycastResult? movingBlocksRaycastResult = this.m_subsystemMovingBlocks.Raycast(start, end, true);
			TerrainRaycastResult? terrainRaycastResult = this.m_subsystemTerrain.Raycast(start, end, true, true, delegate(int value, float distance)
			{
				if (Vector3.DistanceSquared(start + distance * direction, creaturePosition) <= reach * reach)
				{
					Block block = BlocksManager.Blocks[Terrain.ExtractContents(value)];
					if (distance == 0f && block is CrossBlock && Vector3.Dot(direction, new Vector3(startCell) + new Vector3(0.5f) - start) < 0f)
					{
						return false;
					}
					if (mode == RaycastMode.Digging)
					{
						return !block.IsDiggingTransparent;
					}
					if (mode == RaycastMode.Interaction)
					{
						return !block.IsPlacementTransparent || block.IsInteractive(this.m_subsystemTerrain, value);
					}
					if (mode == RaycastMode.Gathering)
					{
						return block.IsGatherable;
					}
				}
				return false;
			});
			float num = (bodyRaycastResult != null) ? bodyRaycastResult.Value.Distance : float.PositiveInfinity;
			float num2 = (movingBlocksRaycastResult != null) ? movingBlocksRaycastResult.Value.Distance : float.PositiveInfinity;
			float num3 = (terrainRaycastResult != null) ? terrainRaycastResult.Value.Distance : float.PositiveInfinity;
			if (num < num2 && num < num3)
			{
				return bodyRaycastResult.Value;
			}
			if (num2 < num && num2 < num3)
			{
				return movingBlocksRaycastResult.Value;
			}
			if (num3 < num && num3 < num2)
			{
				return terrainRaycastResult.Value;
			}
			return new Ray3(start, direction);
		}

		// Token: 0x0600144A RID: 5194 RVA: 0x000C4B8C File Offset: 0x000C2D8C
		public T? Raycast<T>(Ray3 ray, RaycastMode mode, bool raycastTerrain = true, bool raycastBodies = true, bool raycastMovingBlocks = true) where T : struct
		{
			object obj = this.Raycast(ray, mode, raycastTerrain, raycastBodies, raycastMovingBlocks);
			if (!(obj is T))
			{
				return null;
			}
			return new T?((T)((object)obj));
		}

		// Token: 0x0600144B RID: 5195 RVA: 0x000C4BC4 File Offset: 0x000C2DC4
		public void RemoveActiveTool(int removeCount)
		{
			if (this.Inventory != null && CommonLib.WorkType != WorkType.Client)
			{
				this.Inventory.RemoveSlotItems(this.Inventory.ActiveSlotIndex, removeCount);
			}
		}

		// Token: 0x0600144C RID: 5196 RVA: 0x000C4BF0 File Offset: 0x000C2DF0
		public void DamageActiveTool(int damageCount)
		{
			if (this.m_subsystemGameInfo.WorldSettings.GameMode == GameMode.Creative || this.Inventory == null || CommonLib.WorkType == WorkType.Client)
			{
				return;
			}
			int num = BlocksManager.DamageItem(this.ActiveBlockValue, damageCount);
			if (num != 0)
			{
				int slotCount = this.Inventory.GetSlotCount(this.Inventory.ActiveSlotIndex);
				this.Inventory.RemoveSlotItems(this.Inventory.ActiveSlotIndex, slotCount);
				if (this.Inventory.GetSlotCount(this.Inventory.ActiveSlotIndex) == 0)
				{
					this.Inventory.AddSlotItems(this.Inventory.ActiveSlotIndex, num, slotCount);
					return;
				}
			}
			else
			{
				this.Inventory.RemoveSlotItems(this.Inventory.ActiveSlotIndex, 1);
			}
		}

		// Token: 0x0600144D RID: 5197 RVA: 0x000C4CA8 File Offset: 0x000C2EA8
		public static void AttackBody(ComponentBody target, ComponentCreature attacker, Vector3 hitPoint, Vector3 hitDirection, float attackPower, bool isMeleeAttack)
		{
			if (attacker != null && attacker is ComponentPlayer && target.Player != null && !target.Project.FindSubsystem<SubsystemGameInfo>(true).WorldSettings.IsFriendlyFireEnabled)
			{
				attacker.Entity.FindComponent<ComponentGui>(true).DisplaySmallMessage(LanguageControl.Get(ComponentMiner.fName, 3), Color.White, true, true);
				return;
			}
			ModsManager.HookAction("AttackBody", (ModLoader modloader) => modloader.AttackBody(target, attacker, hitPoint, hitDirection, ref attackPower, isMeleeAttack));
			if (attackPower > 0f)
			{
				ComponentClothing componentClothing = target.Entity.FindComponent<ComponentClothing>();
				if (componentClothing != null)
				{
					attackPower = componentClothing.ApplyArmorProtection(attackPower);
				}
				ComponentLevel componentLevel = target.Entity.FindComponent<ComponentLevel>();
				if (componentLevel != null)
				{
					attackPower /= componentLevel.ResilienceFactor;
				}
				ComponentHealth componentHealth = target.Entity.FindComponent<ComponentHealth>();
				if (componentHealth != null)
				{
					float num = attackPower / componentHealth.AttackResilience;
					string cause;
					if (attacker != null)
					{
						string str = attacker.KillVerbs[ComponentMiner.s_random.Int(0, attacker.KillVerbs.Count - 1)];
						string attackerName = attacker.DisplayName;
						cause = string.Format(LanguageControl.Get(ComponentMiner.fName, 4), attackerName, LanguageControl.Get(new string[]
						{
							ComponentMiner.fName,
							str
						}));
					}
					else
					{
						switch (ComponentMiner.s_random.Int(0, 5))
						{
						case 0:
							cause = LanguageControl.Get(ComponentMiner.fName, 5);
							break;
						case 1:
							cause = LanguageControl.Get(ComponentMiner.fName, 6);
							break;
						case 2:
							cause = LanguageControl.Get(ComponentMiner.fName, 7);
							break;
						case 3:
							cause = LanguageControl.Get(ComponentMiner.fName, 8);
							break;
						case 4:
							cause = LanguageControl.Get(ComponentMiner.fName, 9);
							break;
						default:
							cause = LanguageControl.Get(ComponentMiner.fName, 10);
							break;
						}
					}
					float health = componentHealth.Health;
					componentHealth.Injure(num, attacker, false, cause);
					if (num > 0f)
					{
						target.Project.FindSubsystem<SubsystemAudio>(true).PlayRandomSound("Audio/Impacts/Body", 1f, ComponentMiner.s_random.Float(-0.3f, 0.3f), target.Position, 4f, false);
						float num2 = (health - componentHealth.Health) * componentHealth.AttackResilience;
						if (attacker is ComponentPlayer && num2 > 0f)
						{
							string text2 = (0f - num2).ToString("0", CultureInfo.InvariantCulture);
							Vector3 position = hitPoint + 0.75f * hitDirection;
							Vector3 velocity = 1f * hitDirection + attacker.ComponentBody.Velocity;
							if (CommonLib.WorkType != WorkType.Client)
							{
								CommonLib.Net.QueuePackage(new ComponentHealthPackage(position, velocity, Color.White, text2));
								HitValueParticleSystem particleSystem = new HitValueParticleSystem(position, velocity, Color.White, text2);
								ModsManager.HookAction("SetHitValueParticleSystem", delegate(ModLoader modLoader)
								{
									modLoader.SetHitValueParticleSystem(particleSystem, true);
									return false;
								});
								target.Project.FindSubsystem<SubsystemParticles>(true).AddParticleSystem(particleSystem);
							}
						}
					}
				}
				ComponentDamage componentDamage = target.Entity.FindComponent<ComponentDamage>();
				if (componentDamage != null)
				{
					float num3 = attackPower / componentDamage.AttackResilience;
					componentDamage.Damage(num3);
					if (num3 > 0f)
					{
						target.Project.FindSubsystem<SubsystemAudio>(true).PlayRandomSound(componentDamage.DamageSoundName, 1f, ComponentMiner.s_random.Float(-0.3f, 0.3f), target.Position, 4f, false);
					}
				}
			}
			float num4 = 0f;
			float x = 0f;
			bool recalculate = false;
			if (isMeleeAttack && attacker != null)
			{
				float num6 = (attackPower >= 2f) ? 1.25f : 1f;
				float num5 = MathUtils.Pow(attacker.ComponentBody.Mass / target.Mass, 0.5f);
				float x2 = num6 * num5;
				num4 = 5.5f * MathUtils.Saturate(x2);
				x = 0.25f * MathUtils.Saturate(x2);
			}
			else if (attackPower > 0f)
			{
				num4 = 2f;
				x = 0.2f;
			}
			ModsManager.HookAction("AttackPowerParameter", delegate(ModLoader modloader)
			{
				modloader.AttackPowerParameter(target, attacker, hitPoint, hitDirection, ref num4, ref x, ref recalculate);
				return false;
			});
			if (num4 > 0f)
			{
				Vector3 impulse = num4 * Vector3.Normalize(hitDirection + ComponentMiner.s_random.Vector3(0.1f) + 0.2f * Vector3.UnitY);
				target.ApplyImpulse(impulse);
				ComponentLocomotion componentLocomotion = target.Entity.FindComponent<ComponentLocomotion>();
				if (componentLocomotion != null)
				{
					if (!recalculate)
					{
						componentLocomotion.StunTime = MathUtils.Max(componentLocomotion.StunTime, x);
						return;
					}
					componentLocomotion.StunTime += x;
				}
			}
		}

		// Token: 0x0600144E RID: 5198 RVA: 0x000C5258 File Offset: 0x000C3458
		public void Update(float dt)
		{
			float num = (this.m_subsystemGameInfo.WorldSettings.GameMode == GameMode.Creative) ? (0.5f / SettingsManager.CreativeDigTime) : 4f;
			this.m_lastPokingPhase = this.PokingPhase;
			if (this.DigCellFace != null || this.PokingPhase > 0f)
			{
				this.PokingPhase += num * this.m_subsystemTime.GameTimeDelta;
				if (this.PokingPhase > 1f)
				{
					if (this.DigCellFace != null)
					{
						this.PokingPhase = MathUtils.Remainder(this.PokingPhase, 1f);
					}
					else
					{
						this.PokingPhase = 0f;
					}
				}
			}
			if (this.DigCellFace != null && Time.FrameIndex - this.m_lastDigFrameIndex > 1)
			{
				this.DigCellFace = null;
			}
			if ((this.m_componentHealth != null && this.m_componentHealth.Health <= 0f) || this.AutoInteractRate <= 0f || !this.m_random.Bool(this.AutoInteractRate) || !this.m_subsystemTime.PeriodicGameTimeEvent(1.0, (double)((float)(this.GetHashCode() % 100) / 100f)))
			{
				return;
			}
			ComponentCreatureModel componentCreatureModel = this.ComponentCreature.ComponentCreatureModel;
			Vector3 eyePosition = componentCreatureModel.EyePosition;
			Vector3 forwardVector = componentCreatureModel.EyeRotation.GetForwardVector();
			for (int i = 0; i < 10; i++)
			{
				TerrainRaycastResult? terrainRaycastResult = this.Raycast<TerrainRaycastResult>(new Ray3(eyePosition, forwardVector + this.m_random.Vector3(0.75f)), RaycastMode.Interaction, true, true, true);
				if (terrainRaycastResult != null && terrainRaycastResult.Value.Distance < 1.5f && Terrain.ExtractContents(terrainRaycastResult.Value.Value) != 57 && this.Interact(terrainRaycastResult.Value))
				{
					break;
				}
			}
		}

		// Token: 0x0600144F RID: 5199 RVA: 0x000C5440 File Offset: 0x000C3640
		public override void Load(ValuesDictionary valuesDictionary, IdToEntityMap idToEntityMap)
		{
			this.m_subsystemTerrain = base.Project.FindSubsystem<SubsystemTerrain>(true);
			this.m_subsystemBodies = base.Project.FindSubsystem<SubsystemBodies>(true);
			this.m_subsystemMovingBlocks = base.Project.FindSubsystem<SubsystemMovingBlocks>(true);
			this.m_subsystemGameInfo = base.Project.FindSubsystem<SubsystemGameInfo>(true);
			this.m_subsystemTime = base.Project.FindSubsystem<SubsystemTime>(true);
			this.m_subsystemAudio = base.Project.FindSubsystem<SubsystemAudio>(true);
			this.m_subsystemSoundMaterials = base.Project.FindSubsystem<SubsystemSoundMaterials>(true);
			this.m_subsystemBlockBehaviors = base.Project.FindSubsystem<SubsystemBlockBehaviors>(true);
			this.ComponentCreature = base.Entity.FindComponent<ComponentCreature>(true);
			this.m_componentHealth = base.Entity.FindComponent<ComponentHealth>();
			this.ComponentPlayer = base.Entity.FindComponent<ComponentPlayer>();
			if (this.m_subsystemGameInfo.WorldSettings.GameMode == GameMode.Creative && this.ComponentPlayer != null)
			{
				this.Inventory = base.Entity.FindComponent<ComponentCreativeInventory>();
			}
			else
			{
				this.Inventory = base.Entity.FindComponent<ComponentInventory>();
			}
			this.AttackPower = valuesDictionary.GetValue<float>("AttackPower");
			this.AutoInteractRate = valuesDictionary.GetValue<float>("AutoInteractRate");
			if (string.CompareOrdinal(this.m_subsystemGameInfo.WorldSettings.OriginalSerializationVersion, "2.4") < 0 || this.m_subsystemGameInfo.WorldSettings.GameMode == GameMode.Harmless || this.m_subsystemGameInfo.WorldSettings.GameMode == GameMode.Survival)
			{
				this.AutoInteractRate = 0f;
			}
		}

		// Token: 0x06001450 RID: 5200 RVA: 0x000C55C0 File Offset: 0x000C37C0
		public static bool IsBlockPlacingAllowed(ComponentBody componentBody)
		{
			if (componentBody.StandingOnBody != null || componentBody.StandingOnValue != null)
			{
				return true;
			}
			if (componentBody.ImmersionFactor > 0.01f)
			{
				return true;
			}
			if (componentBody.ParentBody != null && ComponentMiner.IsBlockPlacingAllowed(componentBody.ParentBody))
			{
				return true;
			}
			ComponentLocomotion componentLocomotion = componentBody.Entity.FindComponent<ComponentLocomotion>();
			return componentLocomotion != null && componentLocomotion.LadderValue != null;
		}

		// Token: 0x06001451 RID: 5201 RVA: 0x000C5630 File Offset: 0x000C3830
		public float CalculateDigTime(int digValue, int toolContents)
		{
			Block block = BlocksManager.Blocks[toolContents];
			Block block2 = BlocksManager.Blocks[Terrain.ExtractContents(digValue)];
			BlockDigMethod digMethod = block2.GetBlockDigMethod(digValue);
			float digResilience = block2.GetDigResilience(digValue);
			if (this.ComponentPlayer != null && this.m_subsystemGameInfo.WorldSettings.GameMode == GameMode.Creative)
			{
				if (digResilience < float.PositiveInfinity)
				{
					return 0f;
				}
				return float.PositiveInfinity;
			}
			else if (this.ComponentPlayer != null && this.m_subsystemGameInfo.WorldSettings.GameMode == GameMode.Adventure)
			{
				float num = 0f;
				if (digMethod == BlockDigMethod.Shovel && block.ShovelPower >= 2f)
				{
					num = block.ShovelPower;
				}
				else if (digMethod == BlockDigMethod.Quarry && block.QuarryPower >= 2f)
				{
					num = block.QuarryPower;
				}
				else if (digMethod == BlockDigMethod.Hack && block.HackPower >= 2f)
				{
					num = block.HackPower;
				}
				num *= this.ComponentPlayer.ComponentLevel.StrengthFactor;
				if (num <= 0f)
				{
					return float.PositiveInfinity;
				}
				return MathUtils.Max(digResilience / num, 0f);
			}
			else
			{
				float num2 = 0f;
				if (digMethod == BlockDigMethod.Shovel)
				{
					num2 = block.ShovelPower;
				}
				else if (digMethod == BlockDigMethod.Quarry)
				{
					num2 = block.QuarryPower;
				}
				else if (digMethod == BlockDigMethod.Hack)
				{
					num2 = block.HackPower;
				}
				if (this.ComponentPlayer != null)
				{
					num2 *= this.ComponentPlayer.ComponentLevel.StrengthFactor;
				}
				if (num2 <= 0f)
				{
					return float.PositiveInfinity;
				}
				return MathUtils.Max(digResilience / num2, 0f);
			}
		}

		// Token: 0x06001452 RID: 5202 RVA: 0x000C57A4 File Offset: 0x000C39A4
		public bool CanUseTool(int toolValue)
		{
			if (this.m_subsystemGameInfo.WorldSettings.GameMode != GameMode.Creative && this.m_subsystemGameInfo.WorldSettings.AreAdventureSurvivalMechanicsEnabled)
			{
				Block block = BlocksManager.Blocks[Terrain.ExtractContents(toolValue)];
				if (this.ComponentPlayer != null && this.ComponentPlayer.PlayerData.Level < (float)block.PlayerLevelRequired)
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x06001453 RID: 5203 RVA: 0x000C5808 File Offset: 0x000C3A08
		private int FindBestInventoryToolForDigging(int digValue)
		{
			int result = 0;
			float num = this.CalculateDigTime(digValue, 0);
			foreach (IInventory item in base.Entity.FindComponents<IInventory>())
			{
				if (!(item is ComponentCreativeInventory))
				{
					for (int i = 0; i < item.SlotsCount; i++)
					{
						int slotValue = item.GetSlotValue(i);
						if (this.CanUseTool(slotValue))
						{
							float num2 = this.CalculateDigTime(digValue, Terrain.ExtractContents(slotValue));
							if (num2 < num)
							{
								num = num2;
								result = slotValue;
							}
						}
					}
				}
			}
			return result;
		}

		// Token: 0x04000D19 RID: 3353
		public SubsystemTerrain m_subsystemTerrain;

		// Token: 0x04000D1A RID: 3354
		public SubsystemBodies m_subsystemBodies;

		// Token: 0x04000D1B RID: 3355
		public SubsystemMovingBlocks m_subsystemMovingBlocks;

		// Token: 0x04000D1C RID: 3356
		public SubsystemGameInfo m_subsystemGameInfo;

		// Token: 0x04000D1D RID: 3357
		public SubsystemTime m_subsystemTime;

		// Token: 0x04000D1E RID: 3358
		public SubsystemAudio m_subsystemAudio;

		// Token: 0x04000D1F RID: 3359
		public SubsystemSoundMaterials m_subsystemSoundMaterials;

		// Token: 0x04000D20 RID: 3360
		public SubsystemBlockBehaviors m_subsystemBlockBehaviors;

		// Token: 0x04000D21 RID: 3361
		private ComponentHealth m_componentHealth;

		// Token: 0x04000D22 RID: 3362
		public Game.Random m_random = new Game.Random();

		// Token: 0x04000D23 RID: 3363
		public static Game.Random s_random = new Game.Random();

		// Token: 0x04000D24 RID: 3364
		public double m_digStartTime;

		// Token: 0x04000D25 RID: 3365
		public float m_digProgress;

		// Token: 0x04000D26 RID: 3366
		public double m_lastHitTime;

		// Token: 0x04000D27 RID: 3367
		private double m_lastToolHintTime;

		// Token: 0x04000D28 RID: 3368
		public static string fName = "ComponentMiner";

		// Token: 0x04000D29 RID: 3369
		public int m_lastDigFrameIndex;

		// Token: 0x04000D2A RID: 3370
		public float m_lastPokingPhase;

		// Token: 0x04000D2F RID: 3375
		private SafeFloat m_attackPower = new SafeFloat();

		// Token: 0x04000D32 RID: 3378
		public bool DigFaceChange;
	}
}
