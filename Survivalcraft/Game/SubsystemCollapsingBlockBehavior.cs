using System;
using System.Collections.Generic;
using System.Linq;
using Engine;
using Game.NetWork;
using TemplatesDatabase;

namespace Game
{
	// Token: 0x020001C0 RID: 448
	public class SubsystemCollapsingBlockBehavior : SubsystemBlockBehavior
	{
		// Token: 0x17000084 RID: 132
		// (get) Token: 0x06000BD1 RID: 3025 RVA: 0x0007750A File Offset: 0x0007570A
		public override int[] HandledBlocks
		{
			get
			{
				return SubsystemCollapsingBlockBehavior.m_handledBlocks;
			}
		}

		// Token: 0x06000BD2 RID: 3026 RVA: 0x00077511 File Offset: 0x00075711
		public override void OnNeighborBlockChanged(int x, int y, int z, int neighborX, int neighborY, int neighborZ)
		{
			if (this.m_subsystemGameInfo.WorldSettings.EnvironmentBehaviorMode == EnvironmentBehaviorMode.Living)
			{
				this.TryCollapseColumn(new Point3(x, y, z));
			}
		}

		// Token: 0x06000BD3 RID: 3027 RVA: 0x00077534 File Offset: 0x00075734
		public override void Load(ValuesDictionary valuesDictionary)
		{
			base.Load(valuesDictionary);
			this.m_subsystemGameInfo = base.Project.FindSubsystem<SubsystemGameInfo>(true);
			this.m_subsystemSoundMaterials = base.Project.FindSubsystem<SubsystemSoundMaterials>(true);
			this.m_subsystemMovingBlocks = base.Project.FindSubsystem<SubsystemMovingBlocks>(true);
			this.m_subsystemMovingBlocks.Stopped += this.MovingBlocksStopped;
			this.m_subsystemMovingBlocks.CollidedWithTerrain += this.MovingBlocksCollidedWithTerrain;
		}

		// Token: 0x06000BD4 RID: 3028 RVA: 0x000775AC File Offset: 0x000757AC
		public void MovingBlocksCollidedWithTerrain(IMovingBlockSet movingBlockSet, Point3 p)
		{
			if (movingBlockSet.Id == "CollapsingBlock")
			{
				int cellValue = base.SubsystemTerrain.Terrain.GetCellValue(p.X, p.Y, p.Z);
				if (this.IsCollapseSupportBlock(cellValue))
				{
					movingBlockSet.Stop();
					return;
				}
				if (SubsystemCollapsingBlockBehavior.IsCollapseDestructibleBlock(cellValue))
				{
					base.SubsystemTerrain.DestroyCell(0, p.X, p.Y, p.Z, 0, false, false, null);
				}
			}
		}

		// Token: 0x06000BD5 RID: 3029 RVA: 0x00077628 File Offset: 0x00075828
		public void MovingBlocksStopped(IMovingBlockSet movingBlockSet)
		{
			if (movingBlockSet.Id == "CollapsingBlock")
			{
				Point3 p = Terrain.ToCell(MathUtils.Round(movingBlockSet.Position.X), MathUtils.Round(movingBlockSet.Position.Y), MathUtils.Round(movingBlockSet.Position.Z));
				foreach (MovingBlock block in movingBlockSet.Blocks)
				{
					Point3 point = p + block.Offset;
					base.SubsystemTerrain.DestroyCell(0, point.X, point.Y, point.Z, block.Value, false, false, null);
				}
				this.m_subsystemMovingBlocks.RemoveMovingBlockSet(movingBlockSet);
				if (movingBlockSet.Blocks.Count > 0)
				{
					this.m_subsystemSoundMaterials.PlayImpactSound(movingBlockSet.Blocks[0].Value, movingBlockSet.Position, 1f);
				}
			}
		}

		// Token: 0x06000BD6 RID: 3030 RVA: 0x00077744 File Offset: 0x00075944
		public void TryCollapseColumn(Point3 p)
		{
			if (CommonLib.WorkType == WorkType.Client)
			{
				return;
			}
			if (p.Y <= 0)
			{
				return;
			}
			int cellValue = base.SubsystemTerrain.Terrain.GetCellValue(p.X, p.Y - 1, p.Z);
			if (this.IsCollapseSupportBlock(cellValue))
			{
				return;
			}
			List<MovingBlock> list = new List<MovingBlock>();
			for (int i = p.Y; i < 256; i++)
			{
				int cellValue2 = base.SubsystemTerrain.Terrain.GetCellValue(p.X, i, p.Z);
				if (!SubsystemCollapsingBlockBehavior.IsCollapsibleBlock(cellValue2))
				{
					break;
				}
				list.Add(new MovingBlock
				{
					Value = cellValue2,
					Offset = new Point3(0, i - p.Y, 0)
				});
			}
			if (list.Count != 0 && this.m_subsystemMovingBlocks.AddMovingBlockSet(new Vector3(p), new Vector3((float)p.X, (float)(-(float)list.Count - 1), (float)p.Z), 0f, 10f, 0.7f, new Vector2(0f), list, "CollapsingBlock", null, true) != null)
			{
				foreach (MovingBlock item in list)
				{
					Point3 point = p + item.Offset;
					base.SubsystemTerrain.ChangeCell(point.X, point.Y, point.Z, 0, true, null);
				}
			}
		}

		// Token: 0x06000BD7 RID: 3031 RVA: 0x000778CC File Offset: 0x00075ACC
		public static bool IsCollapsibleBlock(int value)
		{
			return SubsystemCollapsingBlockBehavior.m_handledBlocks.Contains(Terrain.ExtractContents(value));
		}

		// Token: 0x06000BD8 RID: 3032 RVA: 0x000778E0 File Offset: 0x00075AE0
		public bool IsCollapseSupportBlock(int value)
		{
			int num = Terrain.ExtractContents(value);
			if (num == 0)
			{
				return false;
			}
			int data = Terrain.ExtractData(value);
			Block block = BlocksManager.Blocks[num];
			if (block is TrapdoorBlock)
			{
				return TrapdoorBlock.GetUpsideDown(data) && !TrapdoorBlock.GetOpen(data);
			}
			return block.BlockIndex == 238 || !block.IsFaceTransparent(base.SubsystemTerrain, 4, value) || block is SoilBlock;
		}

		// Token: 0x06000BD9 RID: 3033 RVA: 0x00077950 File Offset: 0x00075B50
		public static bool IsCollapseDestructibleBlock(int value)
		{
			int num = Terrain.ExtractContents(value);
			Block block = BlocksManager.Blocks[num];
			if (block is TrapdoorBlock)
			{
				int data = Terrain.ExtractData(value);
				if (TrapdoorBlock.GetUpsideDown(data) && TrapdoorBlock.GetOpen(data))
				{
					return false;
				}
			}
			else if (block is FluidBlock)
			{
				return false;
			}
			return true;
		}

		// Token: 0x04000792 RID: 1938
		public const string IdString = "CollapsingBlock";

		// Token: 0x04000793 RID: 1939
		public SubsystemGameInfo m_subsystemGameInfo;

		// Token: 0x04000794 RID: 1940
		public SubsystemSoundMaterials m_subsystemSoundMaterials;

		// Token: 0x04000795 RID: 1941
		public SubsystemMovingBlocks m_subsystemMovingBlocks;

		// Token: 0x04000796 RID: 1942
		public static int[] m_handledBlocks = new int[]
		{
			7,
			6
		};
	}
}
