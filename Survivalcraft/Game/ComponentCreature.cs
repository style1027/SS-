using System;
using Engine;
using Engine.Serialization;
using GameEntitySystem;
using TemplatesDatabase;

namespace Game
{
	// Token: 0x02000222 RID: 546
	public class ComponentCreature : Component
	{
		// Token: 0x17000187 RID: 391
		// (get) Token: 0x060011C4 RID: 4548 RVA: 0x000AF139 File Offset: 0x000AD339
		// (set) Token: 0x060011C5 RID: 4549 RVA: 0x000AF141 File Offset: 0x000AD341
		public ComponentBody ComponentBody { get; set; }

		// Token: 0x17000188 RID: 392
		// (get) Token: 0x060011C6 RID: 4550 RVA: 0x000AF14A File Offset: 0x000AD34A
		// (set) Token: 0x060011C7 RID: 4551 RVA: 0x000AF152 File Offset: 0x000AD352
		public ComponentHealth ComponentHealth { get; set; }

		// Token: 0x17000189 RID: 393
		// (get) Token: 0x060011C8 RID: 4552 RVA: 0x000AF15B File Offset: 0x000AD35B
		// (set) Token: 0x060011C9 RID: 4553 RVA: 0x000AF163 File Offset: 0x000AD363
		public ComponentSpawn ComponentSpawn { get; set; }

		// Token: 0x1700018A RID: 394
		// (get) Token: 0x060011CA RID: 4554 RVA: 0x000AF16C File Offset: 0x000AD36C
		// (set) Token: 0x060011CB RID: 4555 RVA: 0x000AF174 File Offset: 0x000AD374
		public ComponentCreatureModel ComponentCreatureModel { get; set; }

		// Token: 0x1700018B RID: 395
		// (get) Token: 0x060011CC RID: 4556 RVA: 0x000AF17D File Offset: 0x000AD37D
		// (set) Token: 0x060011CD RID: 4557 RVA: 0x000AF185 File Offset: 0x000AD385
		public ComponentCreatureSounds ComponentCreatureSounds { get; set; }

		// Token: 0x1700018C RID: 396
		// (get) Token: 0x060011CE RID: 4558 RVA: 0x000AF18E File Offset: 0x000AD38E
		// (set) Token: 0x060011CF RID: 4559 RVA: 0x000AF196 File Offset: 0x000AD396
		public ComponentLocomotion ComponentLocomotion { get; set; }

		// Token: 0x1700018D RID: 397
		// (get) Token: 0x060011D0 RID: 4560 RVA: 0x000AF1A0 File Offset: 0x000AD3A0
		public PlayerStats PlayerStats
		{
			get
			{
				ComponentPlayer componentPlayer = this as ComponentPlayer;
				if (componentPlayer != null)
				{
					return this.m_subsystemPlayerStats.GetPlayerStats(componentPlayer.PlayerData.PlayerIndex);
				}
				return null;
			}
		}

		// Token: 0x1700018E RID: 398
		// (get) Token: 0x060011D1 RID: 4561 RVA: 0x000AF1CF File Offset: 0x000AD3CF
		// (set) Token: 0x060011D2 RID: 4562 RVA: 0x000AF1D7 File Offset: 0x000AD3D7
		public bool ConstantSpawn { get; set; }

		// Token: 0x1700018F RID: 399
		// (get) Token: 0x060011D3 RID: 4563 RVA: 0x000AF1E0 File Offset: 0x000AD3E0
		// (set) Token: 0x060011D4 RID: 4564 RVA: 0x000AF1E8 File Offset: 0x000AD3E8
		public CreatureCategory Category { get; set; }

		// Token: 0x17000190 RID: 400
		// (get) Token: 0x060011D5 RID: 4565 RVA: 0x000AF1F1 File Offset: 0x000AD3F1
		// (set) Token: 0x060011D6 RID: 4566 RVA: 0x000AF1F9 File Offset: 0x000AD3F9
		public string DisplayName { get; set; }

		// Token: 0x17000191 RID: 401
		// (get) Token: 0x060011D7 RID: 4567 RVA: 0x000AF202 File Offset: 0x000AD402
		public ReadOnlyList<string> KillVerbs
		{
			get
			{
				return new ReadOnlyList<string>(this.m_killVerbs);
			}
		}

		// Token: 0x060011D8 RID: 4568 RVA: 0x000AF210 File Offset: 0x000AD410
		public override void Load(ValuesDictionary valuesDictionary, IdToEntityMap idToEntityMap)
		{
			this.ComponentBody = base.Entity.FindComponent<ComponentBody>(true);
			this.ComponentHealth = base.Entity.FindComponent<ComponentHealth>(true);
			this.ComponentSpawn = base.Entity.FindComponent<ComponentSpawn>(true);
			this.ComponentCreatureSounds = base.Entity.FindComponent<ComponentCreatureSounds>(true);
			this.ComponentCreatureModel = base.Entity.FindComponent<ComponentCreatureModel>(true);
			this.ComponentLocomotion = base.Entity.FindComponent<ComponentLocomotion>(true);
			this.m_subsystemPlayerStats = base.Project.FindSubsystem<SubsystemPlayerStats>(true);
			this.ConstantSpawn = valuesDictionary.GetValue<bool>("ConstantSpawn");
			this.Category = valuesDictionary.GetValue<CreatureCategory>("Category");
			this.DisplayName = valuesDictionary.GetValue<string>("DisplayName");
			if (this.DisplayName.StartsWith("[") && this.DisplayName.EndsWith("]"))
			{
				string[] lp = this.DisplayName.Substring(1, this.DisplayName.Length - 2).Split(new string[]
				{
					":"
				}, StringSplitOptions.RemoveEmptyEntries);
				this.DisplayName = LanguageControl.GetDatabase("DisplayName", lp[1]);
			}
			this.m_killVerbs = HumanReadableConverter.ValuesListFromString<string>(',', valuesDictionary.GetValue<string>("KillVerbs"));
			if (this.m_killVerbs.Length == 0)
			{
				throw new InvalidOperationException("Must have at least one KillVerb");
			}
			if (!MathUtils.IsPowerOf2((long)this.Category))
			{
				throw new InvalidOperationException("A single category must be assigned for creature.");
			}
		}

		// Token: 0x060011D9 RID: 4569 RVA: 0x000AF378 File Offset: 0x000AD578
		public override void Save(ValuesDictionary valuesDictionary, EntityToIdMap entityToIdMap)
		{
			valuesDictionary.SetValue<bool>("ConstantSpawn", this.ConstantSpawn);
		}

		// Token: 0x04000AD1 RID: 2769
		public SubsystemPlayerStats m_subsystemPlayerStats;

		// Token: 0x04000AD2 RID: 2770
		public string[] m_killVerbs;
	}
}
