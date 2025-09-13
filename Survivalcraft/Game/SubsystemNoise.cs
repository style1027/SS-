using System;
using Engine;
using GameEntitySystem;
using TemplatesDatabase;

namespace Game
{
	// Token: 0x020001E9 RID: 489
	public class SubsystemNoise : Subsystem
	{
		// Token: 0x06000E8D RID: 3725 RVA: 0x00090E07 File Offset: 0x0008F007
		public void MakeNoise(Vector3 position, float loudness, float range)
		{
			this.MakeNoisepublic(null, position, loudness, range);
		}

		// Token: 0x06000E8E RID: 3726 RVA: 0x00090E13 File Offset: 0x0008F013
		public void MakeNoise(ComponentBody sourceBody, float loudness, float range)
		{
			this.MakeNoisepublic(sourceBody, sourceBody.Position, loudness, range);
		}

		// Token: 0x06000E8F RID: 3727 RVA: 0x00090E24 File Offset: 0x0008F024
		public override void Load(ValuesDictionary valuesDictionary)
		{
			this.m_subsystemBodies = base.Project.FindSubsystem<SubsystemBodies>(true);
		}

		// Token: 0x06000E90 RID: 3728 RVA: 0x00090E38 File Offset: 0x0008F038
		public void MakeNoisepublic(ComponentBody sourceBody, Vector3 position, float loudness, float range)
		{
			float num = range * range;
			this.m_componentBodies.Clear();
			this.m_subsystemBodies.FindBodiesAroundPoint(new Vector2(position.X, position.Z), range, this.m_componentBodies);
			for (int i = 0; i < this.m_componentBodies.Count; i++)
			{
				ComponentBody componentBody = this.m_componentBodies.Array[i];
				if (componentBody != sourceBody && Vector3.DistanceSquared(componentBody.Position, position) < num)
				{
					foreach (INoiseListener item in componentBody.Entity.FindComponents<INoiseListener>())
					{
						item.HearNoise(sourceBody, position, loudness);
					}
				}
			}
		}

		// Token: 0x04000894 RID: 2196
		public SubsystemBodies m_subsystemBodies;

		// Token: 0x04000895 RID: 2197
		public DynamicArray<ComponentBody> m_componentBodies = new DynamicArray<ComponentBody>();
	}
}
