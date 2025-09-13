using System;
using System.Collections.Generic;
using System.Linq;
using Engine;
using Game.NetWork;
using TemplatesDatabase;

namespace Game
{
	// Token: 0x020001B9 RID: 441
	public class SubsystemBowBlockBehavior : SubsystemBlockBehavior
	{
		// Token: 0x1700007A RID: 122
		// (get) Token: 0x06000B9B RID: 2971 RVA: 0x000758EA File Offset: 0x00073AEA
		public override int[] HandledBlocks
		{
			get
			{
				return new int[0];
			}
		}

		// Token: 0x06000B9C RID: 2972 RVA: 0x000758F2 File Offset: 0x00073AF2
		public override bool OnEditInventoryItem(IInventory inventory, int slotIndex, ComponentPlayer componentPlayer)
		{
			componentPlayer.ComponentGui.ModalPanelWidget = ((componentPlayer.ComponentGui.ModalPanelWidget == null) ? new BowWidget(inventory, slotIndex) : null);
			return true;
		}

		// Token: 0x06000B9D RID: 2973 RVA: 0x00075918 File Offset: 0x00073B18
		public override bool OnAim(Ray3 aim, ComponentMiner componentMiner, AimState state)
		{
			IInventory inventory = componentMiner.Inventory;
			if (inventory != null)
			{
				int activeSlotIndex = inventory.ActiveSlotIndex;
				if (activeSlotIndex >= 0)
				{
					int slotValue = inventory.GetSlotValue(activeSlotIndex);
					int slotCount = inventory.GetSlotCount(activeSlotIndex);
					int num = Terrain.ExtractContents(slotValue);
					int data = Terrain.ExtractData(slotValue);
					if (num == 191 && slotCount > 0)
					{
						double value;
						if (!this.m_aimStartTimes.TryGetValue(componentMiner, out value))
						{
							value = this.m_subsystemTime.GameTime;
							this.m_aimStartTimes[componentMiner] = value;
						}
						float num2 = (float)(this.m_subsystemTime.GameTime - value);
						float num3 = (float)MathUtils.Remainder(this.m_subsystemTime.GameTime, 1000.0);
						Vector3 v = ((componentMiner.ComponentCreature.ComponentBody.IsSneaking ? 0.02f : 0.04f) + 0.25f * MathUtils.Saturate((num2 - 2.1f) / 5f)) * new Vector3
						{
							X = SimplexNoise.OctavedNoise(num3, 2f, 3, 2f, 0.5f, false),
							Y = SimplexNoise.OctavedNoise(num3 + 100f, 2f, 3, 2f, 0.5f, false),
							Z = SimplexNoise.OctavedNoise(num3 + 200f, 2f, 3, 2f, 0.5f, false)
						};
						aim.Direction = Vector3.Normalize(aim.Direction + v);
						switch (state)
						{
						case AimState.InProgress:
						{
							if (num2 >= 9f)
							{
								componentMiner.ComponentCreature.ComponentCreatureSounds.PlayMoanSound();
								return true;
							}
							ComponentFirstPersonModel componentFirstPersonModel = componentMiner.Entity.FindComponent<ComponentFirstPersonModel>();
							if (componentFirstPersonModel != null)
							{
								ComponentPlayer componentPlayer = componentMiner.ComponentPlayer;
								if (componentPlayer != null)
								{
									componentPlayer.ComponentAimingSights.ShowAimingSights(aim.Position, aim.Direction);
								}
								componentFirstPersonModel.ItemOffsetOrder = new Vector3(-0.1f, 0.15f, 0f);
								componentFirstPersonModel.ItemRotationOrder = new Vector3(0f, -0.7f, 0f);
							}
							componentMiner.ComponentCreature.ComponentCreatureModel.AimHandAngleOrder = 1.2f;
							componentMiner.ComponentCreature.ComponentCreatureModel.InHandItemOffsetOrder = new Vector3(0f, 0f, 0f);
							componentMiner.ComponentCreature.ComponentCreatureModel.InHandItemRotationOrder = new Vector3(0f, -0.2f, 0f);
							if (this.m_subsystemTime.PeriodicGameTimeEvent(0.1, 0.0) && CommonLib.WorkType != WorkType.Client)
							{
								int draw2 = MathUtils.Min(BowBlock.GetDraw(data) + 1, 15);
								inventory.RemoveSlotItems(activeSlotIndex, 1);
								inventory.AddSlotItems(activeSlotIndex, Terrain.MakeBlockValue(num, 0, BowBlock.SetDraw(data, draw2)), 1);
							}
							break;
						}
						case AimState.Cancelled:
							if (CommonLib.WorkType != WorkType.Client)
							{
								inventory.RemoveSlotItems(activeSlotIndex, 1);
								inventory.AddSlotItems(activeSlotIndex, Terrain.MakeBlockValue(num, 0, BowBlock.SetDraw(data, 0)), 1);
							}
							this.m_aimStartTimes.Remove(componentMiner);
							break;
						case AimState.Completed:
						{
							int draw3 = BowBlock.GetDraw(data);
							ArrowBlock.ArrowType? arrowType = BowBlock.GetArrowType(data);
							if (arrowType != null)
							{
								Vector3 vector = componentMiner.ComponentCreature.ComponentCreatureModel.EyePosition + componentMiner.ComponentCreature.ComponentBody.Matrix.Right * 0.3f - componentMiner.ComponentCreature.ComponentBody.Matrix.Up * 0.2f;
								Vector3 vector2 = Vector3.Normalize(vector + aim.Direction * 10f - vector);
								float num4 = MathUtils.Lerp(0f, 28f, MathUtils.Pow((float)draw3 / 15f, 0.75f));
								if (componentMiner.ComponentPlayer != null)
								{
									num4 *= 0.5f * (componentMiner.ComponentPlayer.ComponentLevel.StrengthFactor - 1f) + 1f;
								}
								Vector3 vector3 = Vector3.Zero;
								ArrowBlock.ArrowType? arrowType2 = arrowType;
								ArrowBlock.ArrowType arrowType3 = ArrowBlock.ArrowType.WoodenArrow;
								if (arrowType2.GetValueOrDefault() == arrowType3 & arrowType2 != null)
								{
									vector3 = new Vector3(0.025f, 0.025f, 0.025f);
								}
								if (arrowType.GetValueOrDefault() == ArrowBlock.ArrowType.StoneArrow)
								{
									vector3 = new Vector3(0.01f, 0.01f, 0.01f);
								}
								int value2 = Terrain.MakeBlockValue(192, 0, ArrowBlock.SetArrowType(0, arrowType.Value));
								Vector3 vector4 = Vector3.Normalize(Vector3.Cross(vector2, Vector3.UnitY));
								Vector3 v2 = Vector3.Normalize(Vector3.Cross(vector2, vector4));
								Vector3 v3 = this.m_random.Float(0f - vector3.X, vector3.X) * vector4 + this.m_random.Float(0f - vector3.Y, vector3.Y) * v2 + this.m_random.Float(0f - vector3.Z, vector3.Z) * vector2;
								if (this.m_subsystemProjectiles.FireProjectile(value2, vector, (vector2 + v3) * num4, Vector3.Zero, componentMiner.ComponentCreature) != null)
								{
									data = BowBlock.SetArrowType(data, null);
									this.m_subsystemAudio.PlaySound("Audio/Bow", 1f, this.m_random.Float(-0.1f, 0.1f), vector, 3f, true);
								}
							}
							else
							{
								ComponentPlayer componentPlayer2 = componentMiner.ComponentPlayer;
								if (componentPlayer2 != null)
								{
									componentPlayer2.ComponentGui.DisplaySmallMessage(LanguageControl.Get(SubsystemBowBlockBehavior.fName, 0), Color.White, true, false);
								}
							}
							if (CommonLib.WorkType != WorkType.Client)
							{
								inventory.RemoveSlotItems(activeSlotIndex, 1);
								int value3 = Terrain.MakeBlockValue(num, 0, BowBlock.SetDraw(data, 0));
								inventory.AddSlotItems(activeSlotIndex, value3, 1);
								int damageCount = 0;
								if (draw3 >= 15)
								{
									damageCount = 2;
								}
								else if (draw3 >= 4)
								{
									damageCount = 1;
								}
								componentMiner.DamageActiveTool(damageCount);
							}
							this.m_aimStartTimes.Remove(componentMiner);
							return true;
						}
						}
					}
				}
			}
			return false;
		}

		// Token: 0x06000B9E RID: 2974 RVA: 0x00075F34 File Offset: 0x00074134
		public override int GetProcessInventoryItemCapacity(IInventory inventory, int slotIndex, int value)
		{
			int num = Terrain.ExtractContents(value);
			ArrowBlock.ArrowType arrowType = ArrowBlock.GetArrowType(Terrain.ExtractData(value));
			if (num != 192 || !this.m_supportedArrowTypes.Contains(arrowType))
			{
				return 0;
			}
			if (BowBlock.GetArrowType(Terrain.ExtractData(inventory.GetSlotValue(slotIndex))) == null)
			{
				return 1;
			}
			return 0;
		}

		// Token: 0x06000B9F RID: 2975 RVA: 0x00075F8C File Offset: 0x0007418C
		public override void ProcessInventoryItem(IInventory inventory, int slotIndex, int value, int count, int processCount, out int processedValue, out int processedCount)
		{
			if (processCount == 1)
			{
				ArrowBlock.ArrowType arrowType = ArrowBlock.GetArrowType(Terrain.ExtractData(value));
				int data = Terrain.ExtractData(inventory.GetSlotValue(slotIndex));
				processedValue = 0;
				processedCount = 0;
				inventory.RemoveSlotItems(slotIndex, 1);
				inventory.AddSlotItems(slotIndex, Terrain.MakeBlockValue(191, 0, BowBlock.SetArrowType(data, new ArrowBlock.ArrowType?(arrowType))), 1);
				return;
			}
			processedValue = value;
			processedCount = count;
		}

		// Token: 0x06000BA0 RID: 2976 RVA: 0x00075FF1 File Offset: 0x000741F1
		public override void Load(ValuesDictionary valuesDictionary)
		{
			this.m_subsystemTime = base.Project.FindSubsystem<SubsystemTime>(true);
			this.m_subsystemProjectiles = base.Project.FindSubsystem<SubsystemProjectiles>(true);
			this.m_subsystemAudio = base.Project.FindSubsystem<SubsystemAudio>(true);
			base.Load(valuesDictionary);
		}

		// Token: 0x04000773 RID: 1907
		public SubsystemTime m_subsystemTime;

		// Token: 0x04000774 RID: 1908
		public SubsystemProjectiles m_subsystemProjectiles;

		// Token: 0x04000775 RID: 1909
		public SubsystemAudio m_subsystemAudio;

		// Token: 0x04000776 RID: 1910
		public static string fName = "SubsystemBowBlockBehavior";

		// Token: 0x04000777 RID: 1911
		public Game.Random m_random = new Game.Random();

		// Token: 0x04000778 RID: 1912
		public Dictionary<ComponentMiner, double> m_aimStartTimes = new Dictionary<ComponentMiner, double>();

		// Token: 0x04000779 RID: 1913
		public ArrowBlock.ArrowType[] m_supportedArrowTypes = new ArrowBlock.ArrowType[]
		{
			ArrowBlock.ArrowType.WoodenArrow,
			ArrowBlock.ArrowType.StoneArrow,
			ArrowBlock.ArrowType.CopperArrow,
			ArrowBlock.ArrowType.IronArrow,
			ArrowBlock.ArrowType.DiamondArrow,
			ArrowBlock.ArrowType.FireArrow
		};
	}
}
