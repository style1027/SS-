using System;
using System.Collections.Generic;
using Engine;
using TemplatesDatabase;

namespace Game
{
	// Token: 0x0200020E RID: 526
	public class SubsystemWhistleBlockBehavior : SubsystemBlockBehavior
	{
		// Token: 0x17000131 RID: 305
		// (get) Token: 0x06001082 RID: 4226 RVA: 0x000A406B File Offset: 0x000A226B
		public override int[] HandledBlocks
		{
			get
			{
				return new int[]
				{
					160
				};
			}
		}

		// Token: 0x06001083 RID: 4227 RVA: 0x000A407C File Offset: 0x000A227C
		public override bool OnUse(Ray3 ray, ComponentMiner componentMiner)
		{
			this.m_subsystemAudio.PlayRandomSound("Audio/Whistle", 1f, this.m_random.Float(-0.2f, 0f), ray.Position, 4f, true);
			this.m_subsystemNoise.MakeNoise(componentMiner.ComponentCreature.ComponentBody, 0.5f, 30f);
			DynamicArray<ComponentBody> dynamicArray = new DynamicArray<ComponentBody>();
			this.m_subsystemBodies.FindBodiesAroundPoint(new Vector2(componentMiner.ComponentCreature.ComponentBody.Position.X, componentMiner.ComponentCreature.ComponentBody.Position.Z), 64f, dynamicArray);
			float num = float.PositiveInfinity;
			List<ComponentBody> list = new List<ComponentBody>();
			foreach (ComponentBody item in dynamicArray)
			{
				ComponentSummonBehavior componentSummonBehavior = item.Entity.FindComponent<ComponentSummonBehavior>();
				if (componentSummonBehavior != null && componentSummonBehavior.IsEnabled)
				{
					float num2 = Vector3.Distance(item.Position, componentMiner.ComponentCreature.ComponentBody.Position);
					if (num2 > 4f && componentSummonBehavior.SummonTarget == null)
					{
						list.Add(item);
						num = MathUtils.Min(num, num2);
					}
					else
					{
						componentSummonBehavior.SummonTarget = componentMiner.ComponentCreature.ComponentBody;
					}
				}
			}
			foreach (ComponentBody item2 in list)
			{
				ComponentSummonBehavior componentSummonBehavior2 = item2.Entity.FindComponent<ComponentSummonBehavior>();
				if (componentSummonBehavior2 != null && Vector3.Distance(item2.Position, componentMiner.ComponentCreature.ComponentBody.Position) < num + 4f)
				{
					componentSummonBehavior2.SummonTarget = componentMiner.ComponentCreature.ComponentBody;
				}
			}
			componentMiner.DamageActiveTool(1);
			return true;
		}

		// Token: 0x06001084 RID: 4228 RVA: 0x000A4268 File Offset: 0x000A2468
		public override void Load(ValuesDictionary valuesDictionary)
		{
			base.Load(valuesDictionary);
			this.m_subsystemBodies = base.Project.FindSubsystem<SubsystemBodies>(true);
			this.m_subsystemAudio = base.Project.FindSubsystem<SubsystemAudio>(true);
			this.m_subsystemNoise = base.Project.FindSubsystem<SubsystemNoise>(true);
		}

		// Token: 0x040009DD RID: 2525
		public SubsystemBodies m_subsystemBodies;

		// Token: 0x040009DE RID: 2526
		public SubsystemAudio m_subsystemAudio;

		// Token: 0x040009DF RID: 2527
		public SubsystemNoise m_subsystemNoise;

		// Token: 0x040009E0 RID: 2528
		public Game.Random m_random = new Game.Random();
	}
}
