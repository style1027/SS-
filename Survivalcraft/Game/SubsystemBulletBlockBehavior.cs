using System;
using Engine;
using TemplatesDatabase;

namespace Game
{
	// Token: 0x020001BB RID: 443
	public class SubsystemBulletBlockBehavior : SubsystemBlockBehavior
	{
		// Token: 0x1700007C RID: 124
		// (get) Token: 0x06000BA7 RID: 2983 RVA: 0x000765A5 File Offset: 0x000747A5
		public override int[] HandledBlocks
		{
			get
			{
				return new int[0];
			}
		}

		// Token: 0x06000BA8 RID: 2984 RVA: 0x000765B0 File Offset: 0x000747B0
		public override bool OnHitAsProjectile(CellFace? cellFace, ComponentBody componentBody, WorldItem worldItem)
		{
			BulletBlock.BulletType bulletType = BulletBlock.GetBulletType(Terrain.ExtractData(worldItem.Value));
			bool result = true;
			if (cellFace != null)
			{
				int cellValue = this.m_subsystemTerrain.Terrain.GetCellValue(cellFace.Value.X, cellFace.Value.Y, cellFace.Value.Z);
				int num = Terrain.ExtractContents(cellValue);
				Block obj = BlocksManager.Blocks[num];
				if (worldItem.Velocity.Length() > 30f)
				{
					ComponentPlayer player = null;
					Projectile proj = worldItem as Projectile;
					if (proj != null)
					{
						player = proj.Owner.Entity.FindComponent<ComponentPlayer>();
					}
					this.m_subsystemExplosions.TryExplodeBlock(cellFace.Value.X, cellFace.Value.Y, cellFace.Value.Z, cellValue, player.PlayerData);
				}
				if (obj.Density >= 1.5f && worldItem.Velocity.Length() > 30f)
				{
					float num2 = 1f;
					float minDistance = 8f;
					if (bulletType == BulletBlock.BulletType.BuckshotBall)
					{
						num2 = 0.25f;
						minDistance = 4f;
					}
					if (this.m_random.Float(0f, 1f) < num2)
					{
						this.m_subsystemAudio.PlayRandomSound("Audio/Ricochets", 1f, this.m_random.Float(-0.2f, 0.2f), new Vector3((float)cellFace.Value.X, (float)cellFace.Value.Y, (float)cellFace.Value.Z), minDistance, true);
						result = false;
					}
				}
			}
			return result;
		}

		// Token: 0x06000BA9 RID: 2985 RVA: 0x00076748 File Offset: 0x00074948
		public override void Load(ValuesDictionary valuesDictionary)
		{
			base.Load(valuesDictionary);
			this.m_subsystemTerrain = base.Project.FindSubsystem<SubsystemTerrain>(true);
			this.m_subsystemAudio = base.Project.FindSubsystem<SubsystemAudio>(true);
			this.m_subsystemExplosions = base.Project.FindSubsystem<SubsystemExplosions>(true);
		}

		// Token: 0x0400077D RID: 1917
		public SubsystemTerrain m_subsystemTerrain;

		// Token: 0x0400077E RID: 1918
		public SubsystemExplosions m_subsystemExplosions;

		// Token: 0x0400077F RID: 1919
		public SubsystemAudio m_subsystemAudio;

		// Token: 0x04000780 RID: 1920
		public Game.Random m_random = new Game.Random();
	}
}
