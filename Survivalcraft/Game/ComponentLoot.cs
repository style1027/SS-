using System;
using System.Collections.Generic;
using System.Globalization;
using Engine;
using Game.NetWork;
using GameEntitySystem;
using TemplatesDatabase;

namespace Game
{
	// Token: 0x02000246 RID: 582
	public class ComponentLoot : Component, IUpdateable
	{
		// Token: 0x1700022C RID: 556
		// (get) Token: 0x06001428 RID: 5160 RVA: 0x000C3353 File Offset: 0x000C1553
		public UpdateOrder UpdateOrder
		{
			get
			{
				return UpdateOrder.Default;
			}
		}

		// Token: 0x06001429 RID: 5161 RVA: 0x000C3358 File Offset: 0x000C1558
		public static List<ComponentLoot.Loot> ParseLootList(ValuesDictionary lootVd)
		{
			List<ComponentLoot.Loot> list = new List<ComponentLoot.Loot>();
			foreach (object obj in lootVd.Values)
			{
				string value = (string)obj;
				list.Add(ComponentLoot.ParseLoot(value));
			}
			list.Sort((ComponentLoot.Loot l1, ComponentLoot.Loot l2) => l1.Value - l2.Value);
			return list;
		}

		// Token: 0x0600142A RID: 5162 RVA: 0x000C33DC File Offset: 0x000C15DC
		public void Update(float dt)
		{
			if (!this.m_lootDropped && this.m_componentCreature.ComponentHealth.DeathTime != null && this.m_subsystemGameInfo.TotalElapsedGameTime >= this.m_componentCreature.ComponentHealth.DeathTime.Value + (double)this.m_componentCreature.ComponentHealth.CorpseDuration)
			{
				ComponentOnFire componentOnFire = this.m_componentCreature.Entity.FindComponent<ComponentOnFire>();
				bool num = componentOnFire != null && componentOnFire.IsOnFire;
				this.m_lootDropped = true;
				if (CommonLib.WorkType != WorkType.Client)
				{
					foreach (ComponentLoot.Loot item in (num ? this.m_lootOnFireList : this.m_lootList))
					{
						if (this.m_random.Float(0f, 1f) < item.Probability)
						{
							int num2 = this.m_random.Int(item.MinCount, item.MaxCount);
							for (int i = 0; i < num2; i++)
							{
								Vector3 position = (this.m_componentCreature.ComponentBody.BoundingBox.Min + this.m_componentCreature.ComponentBody.BoundingBox.Max) / 2f;
								this.m_subsystemPickables.AddPickable(item.Value, 1, position, null, null);
							}
						}
					}
				}
			}
		}

		// Token: 0x0600142B RID: 5163 RVA: 0x000C3580 File Offset: 0x000C1780
		public override void Load(ValuesDictionary valuesDictionary, IdToEntityMap idToEntityMap)
		{
			this.m_subsystemGameInfo = base.Project.FindSubsystem<SubsystemGameInfo>(true);
			this.m_subsystemPickables = base.Project.FindSubsystem<SubsystemPickables>(true);
			this.m_componentCreature = base.Entity.FindComponent<ComponentCreature>(true);
			this.m_lootDropped = valuesDictionary.GetValue<bool>("LootDropped");
			this.m_lootList = ComponentLoot.ParseLootList(valuesDictionary.GetValue<ValuesDictionary>("Loot"));
			this.m_lootOnFireList = ComponentLoot.ParseLootList(valuesDictionary.GetValue<ValuesDictionary>("LootOnFire"));
		}

		// Token: 0x0600142C RID: 5164 RVA: 0x000C3600 File Offset: 0x000C1800
		public override void Save(ValuesDictionary valuesDictionary, EntityToIdMap entityToIdMap)
		{
			valuesDictionary.SetValue<bool>("LootDropped", this.m_lootDropped);
		}

		// Token: 0x0600142D RID: 5165 RVA: 0x000C3614 File Offset: 0x000C1814
		public static ComponentLoot.Loot ParseLoot(string lootString)
		{
			string[] array = lootString.Split(new string[]
			{
				";"
			}, StringSplitOptions.None);
			if (array.Length >= 3)
			{
				int v = CraftingRecipesManager.DecodeResult(array[0]);
				return new ComponentLoot.Loot
				{
					Value = v,
					MinCount = int.Parse(array[1], CultureInfo.InvariantCulture),
					MaxCount = int.Parse(array[2], CultureInfo.InvariantCulture),
					Probability = ((array.Length >= 4) ? float.Parse(array[3], CultureInfo.InvariantCulture) : 1f)
				};
			}
			throw new InvalidOperationException("Invalid loot string.");
		}

		// Token: 0x04000D12 RID: 3346
		public SubsystemGameInfo m_subsystemGameInfo;

		// Token: 0x04000D13 RID: 3347
		public SubsystemPickables m_subsystemPickables;

		// Token: 0x04000D14 RID: 3348
		public ComponentCreature m_componentCreature;

		// Token: 0x04000D15 RID: 3349
		public List<ComponentLoot.Loot> m_lootList;

		// Token: 0x04000D16 RID: 3350
		public List<ComponentLoot.Loot> m_lootOnFireList;

		// Token: 0x04000D17 RID: 3351
		public Game.Random m_random = new Game.Random();

		// Token: 0x04000D18 RID: 3352
		public bool m_lootDropped;

		// Token: 0x02000625 RID: 1573
		public struct Loot
		{
			// Token: 0x040020B1 RID: 8369
			public int Value;

			// Token: 0x040020B2 RID: 8370
			public int MinCount;

			// Token: 0x040020B3 RID: 8371
			public int MaxCount;

			// Token: 0x040020B4 RID: 8372
			public float Probability;
		}
	}
}
