using System;
using System.Collections.Generic;
using Engine;
using Game.NetWork;
using GameEntitySystem;
using TemplatesDatabase;

namespace Game
{
	// Token: 0x02000200 RID: 512
	public class SubsystemSpikesBlockBehavior : SubsystemBlockBehavior, IUpdateable
	{
		// Token: 0x170000F7 RID: 247
		// (get) Token: 0x06000FC6 RID: 4038 RVA: 0x0009E954 File Offset: 0x0009CB54
		public override int[] HandledBlocks
		{
			get
			{
				return new int[]
				{
					86
				};
			}
		}

		// Token: 0x170000F8 RID: 248
		// (get) Token: 0x06000FC7 RID: 4039 RVA: 0x0009E961 File Offset: 0x0009CB61
		public UpdateOrder UpdateOrder
		{
			get
			{
				return UpdateOrder.Default;
			}
		}

		// Token: 0x06000FC8 RID: 4040 RVA: 0x0009E964 File Offset: 0x0009CB64
		public void Update(float dt)
		{
			if (this.m_closestSoundToPlay != null)
			{
				this.m_subsystemAudio.PlaySound("Audio/Spikes", 0.7f, SubsystemSpikesBlockBehavior.m_random.Float(-0.1f, 0.1f), this.m_closestSoundToPlay.Value, 4f, true);
				this.m_closestSoundToPlay = null;
			}
		}

		// Token: 0x06000FC9 RID: 4041 RVA: 0x0009E9C4 File Offset: 0x0009CBC4
		public bool RetractExtendSpikes(int x, int y, int z, bool extend)
		{
			int cellValue = base.SubsystemTerrain.Terrain.GetCellValue(x, y, z);
			int num = Terrain.ExtractContents(cellValue);
			if (BlocksManager.Blocks[num] is SpikedPlankBlock)
			{
				int data = SpikedPlankBlock.SetSpikesState(Terrain.ExtractData(cellValue), extend);
				int value = Terrain.ReplaceData(cellValue, data);
				base.SubsystemTerrain.ChangeCell(x, y, z, value, true, null);
				Vector3 vector = new Vector3((float)x, (float)y, (float)z);
				float num2 = this.m_subsystemAudio.CalculateListenerDistance(vector);
				if (this.m_closestSoundToPlay == null || num2 < this.m_subsystemAudio.CalculateListenerDistance(this.m_closestSoundToPlay.Value))
				{
					this.m_closestSoundToPlay = new Vector3?(vector);
				}
				return true;
			}
			return false;
		}

		// Token: 0x06000FCA RID: 4042 RVA: 0x0009EA74 File Offset: 0x0009CC74
		public override void OnCollide(CellFace cellFace, float velocity, ComponentBody componentBody)
		{
			int data = Terrain.ExtractData(base.SubsystemTerrain.Terrain.GetCellValue(cellFace.X, cellFace.Y, cellFace.Z));
			if (!SpikedPlankBlock.GetSpikesState(data))
			{
				return;
			}
			int mountingFace = SpikedPlankBlock.GetMountingFace(data);
			if (cellFace.Face != mountingFace)
			{
				return;
			}
			ComponentCreature componentCreature = componentBody.Entity.FindComponent<ComponentCreature>();
			if (componentCreature != null)
			{
				double value;
				this.m_lastInjuryTimes.TryGetValue(componentCreature, out value);
				if (this.m_subsystemTime.GameTime - value > 1.0)
				{
					this.m_lastInjuryTimes[componentCreature] = this.m_subsystemTime.GameTime;
					if (CommonLib.WorkType != WorkType.Client)
					{
						componentCreature.ComponentHealth.Injure(0.1f, null, false, LanguageControl.Get(base.GetType().Name, 0));
					}
				}
			}
		}

		// Token: 0x06000FCB RID: 4043 RVA: 0x0009EB3B File Offset: 0x0009CD3B
		public override void Load(ValuesDictionary valuesDictionary)
		{
			base.Load(valuesDictionary);
			this.m_subsystemAudio = base.Project.FindSubsystem<SubsystemAudio>(true);
			this.m_subsystemTime = base.Project.FindSubsystem<SubsystemTime>(true);
		}

		// Token: 0x06000FCC RID: 4044 RVA: 0x0009EB68 File Offset: 0x0009CD68
		public override void OnEntityRemoved(Entity entity)
		{
			ComponentCreature componentCreature = entity.FindComponent<ComponentCreature>();
			if (componentCreature != null)
			{
				this.m_lastInjuryTimes.Remove(componentCreature);
			}
		}

		// Token: 0x04000975 RID: 2421
		public static Game.Random m_random = new Game.Random();

		// Token: 0x04000976 RID: 2422
		public SubsystemAudio m_subsystemAudio;

		// Token: 0x04000977 RID: 2423
		public SubsystemTime m_subsystemTime;

		// Token: 0x04000978 RID: 2424
		public Vector3? m_closestSoundToPlay;

		// Token: 0x04000979 RID: 2425
		public Dictionary<ComponentCreature, double> m_lastInjuryTimes = new Dictionary<ComponentCreature, double>();
	}
}
