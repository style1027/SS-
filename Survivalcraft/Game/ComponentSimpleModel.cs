using System;
using Engine;
using GameEntitySystem;
using TemplatesDatabase;

namespace Game
{
	// Token: 0x02000258 RID: 600
	public class ComponentSimpleModel : ComponentModel
	{
		// Token: 0x0600157F RID: 5503 RVA: 0x000CD220 File Offset: 0x000CB420
		public override void Animate()
		{
			if (this.m_componentSpawn != null)
			{
				base.Opacity = new float?((this.m_componentSpawn.SpawnDuration > 0f) ? ((float)MathUtils.Saturate((this.m_subsystemGameInfo.TotalElapsedGameTime - this.m_componentSpawn.SpawnTime) / (double)this.m_componentSpawn.SpawnDuration)) : 1f);
				if (this.m_componentSpawn.DespawnTime != null)
				{
					base.Opacity = new float?(MathUtils.Min(base.Opacity.Value, (float)MathUtils.Saturate(1.0 - (this.m_subsystemGameInfo.TotalElapsedGameTime - this.m_componentSpawn.DespawnTime.Value) / (double)this.m_componentSpawn.DespawnDuration)));
				}
			}
			base.SetBoneTransform(base.Model.RootBone.Index, new Matrix?(this.m_componentFrame.Matrix));
			base.Animate();
		}

		// Token: 0x06001580 RID: 5504 RVA: 0x000CD321 File Offset: 0x000CB521
		public override void Load(ValuesDictionary valuesDictionary, IdToEntityMap idToEntityMap)
		{
			this.m_subsystemGameInfo = base.Project.FindSubsystem<SubsystemGameInfo>(true);
			this.m_componentSpawn = base.Entity.FindComponent<ComponentSpawn>();
			base.Load(valuesDictionary, idToEntityMap);
		}

		// Token: 0x04000E16 RID: 3606
		public SubsystemGameInfo m_subsystemGameInfo;

		// Token: 0x04000E17 RID: 3607
		public ComponentSpawn m_componentSpawn;
	}
}
