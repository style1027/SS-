using System;
using System.Collections.Generic;
using Engine;
using GameEntitySystem;
using TemplatesDatabase;

namespace Game
{
	// Token: 0x020001B1 RID: 433
	public class SubsystemBlockBehaviors : Subsystem
	{
		// Token: 0x17000071 RID: 113
		// (get) Token: 0x06000B60 RID: 2912 RVA: 0x0007413A File Offset: 0x0007233A
		public ReadOnlyList<SubsystemBlockBehavior> BlockBehaviors
		{
			get
			{
				return new ReadOnlyList<SubsystemBlockBehavior>(this.m_blockBehaviors);
			}
		}

		// Token: 0x06000B61 RID: 2913 RVA: 0x00074148 File Offset: 0x00072348
		public SubsystemBlockBehavior[] GetBlockBehaviors(int contents, ComponentMiner miner = null, Point3? point = null)
		{
			Territoriy territoriy;
			if (point != null && SubsystemBedrockBlockBehavior.CheckIsInTerritoriy(point.Value.X, point.Value.Z, out territoriy) && (miner == null || !SubsystemBedrockBlockBehavior.AllowPlayerAction(miner.ComponentPlayer, territoriy)) && !territoriy.AllowBlockBehavior)
			{
				if (miner != null)
				{
					miner.ComponentPlayer.ComponentGui.DisplaySmallMessage("你在这里没有方块行为权限", Color.Yellow, false, true);
				}
				return new SubsystemBlockBehavior[0];
			}
			return this.m_blockBehaviorsByContents[contents];
		}

		// Token: 0x06000B62 RID: 2914 RVA: 0x000741C8 File Offset: 0x000723C8
		public override void Load(ValuesDictionary valuesDictionary)
		{
			this.m_blockBehaviorsByContents = new SubsystemBlockBehavior[BlocksManager.Blocks.Length][];
			Dictionary<int, List<SubsystemBlockBehavior>> dictionary = new Dictionary<int, List<SubsystemBlockBehavior>>();
			for (int i = 0; i < this.m_blockBehaviorsByContents.Length; i++)
			{
				dictionary[i] = new List<SubsystemBlockBehavior>();
				string[] array = BlocksManager.Blocks[i].Behaviors.Split(new char[]
				{
					','
				}, StringSplitOptions.RemoveEmptyEntries);
				foreach (string text in array)
				{
					SubsystemBlockBehavior item = base.Project.FindSubsystem<SubsystemBlockBehavior>(text.Trim(), true);
					dictionary[i].Add(item);
				}
			}
			foreach (SubsystemBlockBehavior item2 in base.Project.FindSubsystems<SubsystemBlockBehavior>())
			{
				this.m_blockBehaviors.Add(item2);
				int[] handledBlocks = item2.HandledBlocks;
				foreach (int key in handledBlocks)
				{
					dictionary[key].Add(item2);
				}
			}
			for (int j = 0; j < this.m_blockBehaviorsByContents.Length; j++)
			{
				this.m_blockBehaviorsByContents[j] = dictionary[j].ToArray();
			}
		}

		// Token: 0x04000752 RID: 1874
		public SubsystemBlockBehavior[][] m_blockBehaviorsByContents;

		// Token: 0x04000753 RID: 1875
		public List<SubsystemBlockBehavior> m_blockBehaviors = new List<SubsystemBlockBehavior>();
	}
}
