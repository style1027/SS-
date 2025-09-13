using System;
using System.Collections.Generic;
using System.Linq;
using Engine;
using TemplatesDatabase;

namespace Game
{
	// Token: 0x020001B7 RID: 439
	public class SubsystemBombBlockBehavior : SubsystemBlockBehavior, IUpdateable
	{
		// Token: 0x17000077 RID: 119
		// (get) Token: 0x06000B8E RID: 2958 RVA: 0x000754C4 File Offset: 0x000736C4
		public override int[] HandledBlocks
		{
			get
			{
				return new int[0];
			}
		}

		// Token: 0x17000078 RID: 120
		// (get) Token: 0x06000B8F RID: 2959 RVA: 0x000754CC File Offset: 0x000736CC
		public UpdateOrder UpdateOrder
		{
			get
			{
				return UpdateOrder.Default;
			}
		}

		// Token: 0x06000B90 RID: 2960 RVA: 0x000754D0 File Offset: 0x000736D0
		public override void Load(ValuesDictionary valuesDictionary)
		{
			base.Load(valuesDictionary);
			this.m_subsystemGameInfo = base.Project.FindSubsystem<SubsystemGameInfo>(true);
			this.m_subsystemTime = base.Project.FindSubsystem<SubsystemTime>(true);
			this.m_subsystemExplosions = base.Project.FindSubsystem<SubsystemExplosions>(true);
			this.m_subsystemProjectiles = base.Project.FindSubsystem<SubsystemProjectiles>(true);
			this.m_subsystemBlockBehaviors = base.Project.FindSubsystem<SubsystemBlockBehaviors>(true);
			foreach (Projectile projectile2 in this.m_subsystemProjectiles.Projectiles)
			{
				this.ScanProjectile(projectile2);
			}
			this.m_subsystemProjectiles.ProjectileAdded += delegate(Projectile projectile)
			{
				this.ScanProjectile(projectile);
			};
			this.m_subsystemProjectiles.ProjectileRemoved += delegate(Projectile projectile)
			{
				this.m_projectiles.Remove(projectile);
			};
		}

		// Token: 0x06000B91 RID: 2961 RVA: 0x000755BC File Offset: 0x000737BC
		public void ScanProjectile(Projectile projectile)
		{
			if (!this.m_projectiles.ContainsKey(projectile))
			{
				int num = Terrain.ExtractContents(projectile.Value);
				if (this.m_subsystemBlockBehaviors.GetBlockBehaviors(num, null, null).Contains(this))
				{
					this.m_projectiles.Add(projectile, true);
					projectile.ProjectileStoppedAction = ProjectileStoppedAction.DoNothing;
					Color color = (num == 228) ? new Color(255, 140, 192) : Color.White;
					this.m_subsystemProjectiles.AddTrail(projectile, new Vector3(0f, 0.25f, 0.1f), new SmokeTrailParticleSystem(20, 0.33f, float.MaxValue, color));
				}
			}
		}

		// Token: 0x06000B92 RID: 2962 RVA: 0x00075670 File Offset: 0x00073870
		public void Update(float dt)
		{
			if (this.m_subsystemTime.PeriodicGameTimeEvent(0.1, 0.0))
			{
				foreach (Projectile key in this.m_projectiles.Keys)
				{
					if (this.m_subsystemGameInfo.TotalElapsedGameTime - key.CreationTime > 5.0)
					{
						ComponentPlayer player = null;
						if (key.Owner != null)
						{
							player = key.Owner.Entity.FindComponent<ComponentPlayer>();
						}
						this.m_subsystemExplosions.TryExplodeBlock(Terrain.ToCell(key.Position.X), Terrain.ToCell(key.Position.Y), Terrain.ToCell(key.Position.Z), key.Value, (player == null) ? null : player.PlayerData);
						key.ToRemove = true;
					}
				}
			}
		}

		// Token: 0x0400076D RID: 1901
		public SubsystemGameInfo m_subsystemGameInfo;

		// Token: 0x0400076E RID: 1902
		public SubsystemTime m_subsystemTime;

		// Token: 0x0400076F RID: 1903
		public SubsystemBlockBehaviors m_subsystemBlockBehaviors;

		// Token: 0x04000770 RID: 1904
		public SubsystemExplosions m_subsystemExplosions;

		// Token: 0x04000771 RID: 1905
		public SubsystemProjectiles m_subsystemProjectiles;

		// Token: 0x04000772 RID: 1906
		public Dictionary<Projectile, bool> m_projectiles = new Dictionary<Projectile, bool>();
	}
}
