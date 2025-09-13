using System;
using Engine;
using GameEntitySystem;
using TemplatesDatabase;

namespace Game
{
	// Token: 0x02000217 RID: 535
	public class ComponentBlockEntity : Component
	{
		// Token: 0x17000143 RID: 323
		// (get) Token: 0x060010CA RID: 4298 RVA: 0x000A68A5 File Offset: 0x000A4AA5
		// (set) Token: 0x060010CB RID: 4299 RVA: 0x000A68AD File Offset: 0x000A4AAD
		public Point3 Coordinates { get; set; }

		// Token: 0x17000144 RID: 324
		// (get) Token: 0x060010CC RID: 4300 RVA: 0x000A68B6 File Offset: 0x000A4AB6
		// (set) Token: 0x060010CD RID: 4301 RVA: 0x000A68BE File Offset: 0x000A4ABE
		public Guid Owner { get; set; }

		// Token: 0x17000145 RID: 325
		// (get) Token: 0x060010CE RID: 4302 RVA: 0x000A68C8 File Offset: 0x000A4AC8
		public PlayerData OwnPlayerData
		{
			get
			{
				return this.SubPlayers.PlayersData.Find((PlayerData x) => x.PlayerGUID == this.Owner);
			}
		}

		// Token: 0x060010CF RID: 4303 RVA: 0x000A68F4 File Offset: 0x000A4AF4
		public override void Load(ValuesDictionary valuesDictionary, IdToEntityMap idToEntityMap)
		{
			this.SubPlayers = base.Project.FindSubsystem<SubsystemPlayers>();
			this.Coordinates = valuesDictionary.GetValue<Point3>("Coordinates", this.Coordinates);
			this.Owner = valuesDictionary.GetValue<Guid>("Owner", this.Owner);
		}

		// Token: 0x060010D0 RID: 4304 RVA: 0x000A6940 File Offset: 0x000A4B40
		public override void Save(ValuesDictionary valuesDictionary, EntityToIdMap entityToIdMap)
		{
			valuesDictionary.SetValue<Point3>("Coordinates", this.Coordinates);
			valuesDictionary.SetValue<Guid>("Owner", this.Owner);
		}

		// Token: 0x04000A23 RID: 2595
		private SubsystemPlayers SubPlayers;
	}
}
