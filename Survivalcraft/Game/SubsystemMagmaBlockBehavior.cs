using System;
using Engine;
using TemplatesDatabase;

namespace Game
{
	// Token: 0x020001E0 RID: 480
	public class SubsystemMagmaBlockBehavior : SubsystemFluidBlockBehavior, IUpdateable
	{
		// Token: 0x170000B9 RID: 185
		// (get) Token: 0x06000E26 RID: 3622 RVA: 0x0008C4FF File Offset: 0x0008A6FF
		public override int[] HandledBlocks
		{
			get
			{
				return new int[]
				{
					92
				};
			}
		}

		// Token: 0x170000BA RID: 186
		// (get) Token: 0x06000E27 RID: 3623 RVA: 0x0008C50C File Offset: 0x0008A70C
		public UpdateOrder UpdateOrder
		{
			get
			{
				return UpdateOrder.Default;
			}
		}

		// Token: 0x06000E28 RID: 3624 RVA: 0x0008C50F File Offset: 0x0008A70F
		public SubsystemMagmaBlockBehavior() : base(BlocksManager.FluidBlocks[92], false)
		{
		}

		// Token: 0x06000E29 RID: 3625 RVA: 0x0008C52C File Offset: 0x0008A72C
		public void Update(float dt)
		{
			if (base.SubsystemTime.PeriodicGameTimeEvent(2.0, 0.0))
			{
				base.SpreadFluid();
			}
			if (base.SubsystemTime.PeriodicGameTimeEvent(1.0, 0.75))
			{
				float num = float.MaxValue;
				foreach (Vector3 listenerPosition in base.SubsystemAudio.ListenerPositions)
				{
					float? num2 = base.CalculateDistanceToFluid(listenerPosition, 8, false);
					if (num2 != null && num2.Value < num)
					{
						num = num2.Value;
					}
				}
				this.m_soundVolume = base.SubsystemAudio.CalculateVolume(num, 2f, 3.5f);
			}
			base.SubsystemAmbientSounds.MagmaSoundVolume = MathUtils.Max(base.SubsystemAmbientSounds.MagmaSoundVolume, this.m_soundVolume);
		}

		// Token: 0x06000E2A RID: 3626 RVA: 0x0008C630 File Offset: 0x0008A830
		public override void OnBlockAdded(int value, int oldValue, int x, int y, int z)
		{
			base.OnBlockAdded(value, oldValue, x, y, z);
			for (int i = -1; i <= 1; i++)
			{
				for (int j = -1; j <= 1; j++)
				{
					for (int k = -1; k <= 1; k++)
					{
						this.ApplyMagmaNeighborhoodEffect(x + i, y + j, z + k);
					}
				}
			}
		}

		// Token: 0x06000E2B RID: 3627 RVA: 0x0008C67F File Offset: 0x0008A87F
		public override void OnNeighborBlockChanged(int x, int y, int z, int neighborX, int neighborY, int neighborZ)
		{
			base.OnNeighborBlockChanged(x, y, z, neighborX, neighborY, neighborZ);
			this.ApplyMagmaNeighborhoodEffect(neighborX, neighborY, neighborZ);
		}

		// Token: 0x06000E2C RID: 3628 RVA: 0x0008C69C File Offset: 0x0008A89C
		public override bool OnFluidInteract(int interactValue, int x, int y, int z, int fluidValue)
		{
			if (BlocksManager.Blocks[Terrain.ExtractContents(interactValue)] is WaterBlock)
			{
				base.SubsystemAudio.PlayRandomSound("Audio/Sizzles", 1f, this.m_random.Float(-0.1f, 0.1f), new Vector3((float)x, (float)y, (float)z), 5f, true);
				base.SubsystemTerrain.DestroyCell(0, x, y, z, 0, false, false, null);
				base.Set(x, y, z, 67);
				return true;
			}
			return base.OnFluidInteract(interactValue, x, y, z, fluidValue);
		}

		// Token: 0x06000E2D RID: 3629 RVA: 0x0008C727 File Offset: 0x0008A927
		public override void Load(ValuesDictionary valuesDictionary)
		{
			base.Load(valuesDictionary);
			this.m_subsystemFireBlockBehavior = base.Project.FindSubsystem<SubsystemFireBlockBehavior>(true);
			this.m_subsystemParticles = base.Project.FindSubsystem<SubsystemParticles>(true);
		}

		// Token: 0x06000E2E RID: 3630 RVA: 0x0008C754 File Offset: 0x0008A954
		public void ApplyMagmaNeighborhoodEffect(int x, int y, int z)
		{
			this.m_subsystemFireBlockBehavior.SetCellOnFire(x, y, z, 1f, null);
			int cellContents = base.SubsystemTerrain.Terrain.GetCellContents(x, y, z);
			if (cellContents != 8)
			{
				if (cellContents - 61 <= 1)
				{
					base.SubsystemTerrain.DestroyCell(0, x, y, z, 0, false, false, null);
					this.m_subsystemParticles.AddParticleSystem(new BurntDebrisParticleSystem(base.SubsystemTerrain, new Vector3((float)x + 0.5f, (float)(y + 1), (float)z + 0.5f)));
					return;
				}
			}
			else
			{
				base.SubsystemTerrain.ChangeCell(x, y, z, 2, true, null);
				this.m_subsystemParticles.AddParticleSystem(new BurntDebrisParticleSystem(base.SubsystemTerrain, new Vector3((float)x + 0.5f, (float)(y + 1), (float)z + 0.5f)));
			}
		}

		// Token: 0x04000850 RID: 2128
		public Game.Random m_random = new Game.Random();

		// Token: 0x04000851 RID: 2129
		public SubsystemFireBlockBehavior m_subsystemFireBlockBehavior;

		// Token: 0x04000852 RID: 2130
		public SubsystemParticles m_subsystemParticles;

		// Token: 0x04000853 RID: 2131
		public float m_soundVolume;
	}
}
