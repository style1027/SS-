using System;
using Engine;
using TemplatesDatabase;

namespace Game
{
	// Token: 0x020001C8 RID: 456
	public class SubsystemEggBlockBehavior : SubsystemBlockBehavior
	{
		// Token: 0x1700008D RID: 141
		// (get) Token: 0x06000D15 RID: 3349 RVA: 0x00081DA4 File Offset: 0x0007FFA4
		public override int[] HandledBlocks
		{
			get
			{
				return new int[0];
			}
		}

		// Token: 0x06000D16 RID: 3350 RVA: 0x00081DAC File Offset: 0x0007FFAC
		public override bool OnHitAsProjectile(CellFace? cellFace, ComponentBody componentBody, WorldItem worldItem)
		{
			int data = Terrain.ExtractData(worldItem.Value);
			bool isCooked = EggBlock.GetIsCooked(data);
			bool isLaid = EggBlock.GetIsLaid(data);
			if (!isCooked && (this.m_subsystemGameInfo.WorldSettings.GameMode == GameMode.Creative || this.m_random.Float(0f, 1f) <= (isLaid ? 0.15f : 1f)))
			{
				int maxCount = 35000;
				if (this.m_subsystemCreatureSpawn.Creatures.Count < maxCount)
				{
					EggBlock.EggType eggType = this.m_eggBlock.GetEggType(data);
					this.m_subsystemCreatureSpawn.CreateEntity(eggType.TemplateName, worldItem.Position, null, null);
				}
				else
				{
					Projectile projectile = worldItem as Projectile;
					ComponentPlayer componentPlayer = ((projectile != null) ? projectile.Owner : null) as ComponentPlayer;
					if (componentPlayer != null)
					{
						componentPlayer.ComponentGui.DisplaySmallMessage("太多生物了", Color.White, true, false);
					}
				}
			}
			return true;
		}

		// Token: 0x06000D17 RID: 3351 RVA: 0x00081E88 File Offset: 0x00080088
		public override void Load(ValuesDictionary valuesDictionary)
		{
			base.Load(valuesDictionary);
			this.m_subsystemGameInfo = base.Project.FindSubsystem<SubsystemGameInfo>(true);
			this.m_subsystemCreatureSpawn = base.Project.FindSubsystem<SubsystemCreatureSpawn>(true);
		}

		// Token: 0x040007C3 RID: 1987
		public SubsystemGameInfo m_subsystemGameInfo;

		// Token: 0x040007C4 RID: 1988
		public SubsystemCreatureSpawn m_subsystemCreatureSpawn;

		// Token: 0x040007C5 RID: 1989
		public EggBlock m_eggBlock = (EggBlock)BlocksManager.Blocks[118];

		// Token: 0x040007C6 RID: 1990
		public Game.Random m_random = new Game.Random();
	}
}
