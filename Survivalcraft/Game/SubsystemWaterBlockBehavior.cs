using System;
using Engine;

namespace Game
{
	// Token: 0x0200020B RID: 523
	public class SubsystemWaterBlockBehavior : SubsystemFluidBlockBehavior, IUpdateable
	{
		// Token: 0x17000121 RID: 289
		// (get) Token: 0x0600104C RID: 4172 RVA: 0x000A279D File Offset: 0x000A099D
		public override int[] HandledBlocks
		{
			get
			{
				return new int[]
				{
					18
				};
			}
		}

		// Token: 0x17000122 RID: 290
		// (get) Token: 0x0600104D RID: 4173 RVA: 0x000A27AA File Offset: 0x000A09AA
		public UpdateOrder UpdateOrder
		{
			get
			{
				return UpdateOrder.Default;
			}
		}

		// Token: 0x0600104E RID: 4174 RVA: 0x000A27AD File Offset: 0x000A09AD
		public SubsystemWaterBlockBehavior() : base(BlocksManager.FluidBlocks[18], true)
		{
		}

		// Token: 0x0600104F RID: 4175 RVA: 0x000A27CC File Offset: 0x000A09CC
		public void Update(float dt)
		{
			if (base.SubsystemTime.PeriodicGameTimeEvent(0.25, 0.0))
			{
				base.SpreadFluid();
			}
			if (base.SubsystemTime.PeriodicGameTimeEvent(1.0, 0.25))
			{
				float num = float.MaxValue;
				foreach (Vector3 listenerPosition in base.SubsystemAudio.ListenerPositions)
				{
					float? num2 = base.CalculateDistanceToFluid(listenerPosition, 8, true);
					if (num2 != null && num2.Value < num)
					{
						num = num2.Value;
					}
				}
				this.m_soundVolume = 0.5f * base.SubsystemAudio.CalculateVolume(num, 2f, 3.5f);
			}
			base.SubsystemAmbientSounds.WaterSoundVolume = MathUtils.Max(base.SubsystemAmbientSounds.WaterSoundVolume, this.m_soundVolume);
		}

		// Token: 0x06001050 RID: 4176 RVA: 0x000A28D8 File Offset: 0x000A0AD8
		public override bool OnFluidInteract(int interactValue, int x, int y, int z, int fluidValue)
		{
			if (BlocksManager.Blocks[Terrain.ExtractContents(interactValue)] is MagmaBlock)
			{
				base.SubsystemAudio.PlayRandomSound("Audio/Sizzles", 1f, this.m_random.Float(-0.1f, 0.1f), new Vector3((float)x, (float)y, (float)z), 5f, true);
				base.SubsystemTerrain.DestroyCell(0, x, y, z, 0, false, false, null);
				base.Set(x, y, z, 3);
				return true;
			}
			return base.OnFluidInteract(interactValue, x, y, z, fluidValue);
		}

		// Token: 0x06001051 RID: 4177 RVA: 0x000A2962 File Offset: 0x000A0B62
		public override void OnItemHarvested(int x, int y, int z, int blockValue, ref BlockDropValue dropValue, ref int newBlockValue)
		{
			if (y > 80 && SubsystemWeather.IsPlaceFrozen(base.SubsystemTerrain.Terrain.GetSeasonalTemperature(x, z), y))
			{
				dropValue.Value = Terrain.MakeBlockValue(62);
				return;
			}
			base.OnItemHarvested(x, y, z, blockValue, ref dropValue, ref newBlockValue);
		}

		// Token: 0x040009BA RID: 2490
		public Game.Random m_random = new Game.Random();

		// Token: 0x040009BB RID: 2491
		public float m_soundVolume;
	}
}
