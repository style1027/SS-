using System;
using Game.NetWork;
using Game.NetWork.Packages;
using GameEntitySystem;
using TemplatesDatabase;

namespace Game
{
	// Token: 0x02000224 RID: 548
	public class ComponentCreatureSounds : Component
	{
		// Token: 0x06001206 RID: 4614 RVA: 0x000AFC03 File Offset: 0x000ADE03
		public void PlayIdleSound(bool skipIfRecentlyPlayed)
		{
			if (CommonLib.WorkType == WorkType.Client)
			{
				return;
			}
			this.PlayIdleSoundLogic(skipIfRecentlyPlayed);
		}

		// Token: 0x06001207 RID: 4615 RVA: 0x000AFC18 File Offset: 0x000ADE18
		public void PlayIdleSoundLogic(bool skipIfRecentlyPlayed)
		{
			if (!string.IsNullOrEmpty(this.m_idleSound) && this.m_subsystemTime.GameTime > this.m_lastSoundTime + (double)(skipIfRecentlyPlayed ? 12f : 1f))
			{
				this.m_lastSoundTime = this.m_subsystemTime.GameTime;
				this.m_subsystemAudio.PlayRandomSound(this.m_idleSound, 1f, this.m_random.Float(-0.1f, 0.1f), this.m_componentCreature.ComponentBody.Position, this.m_idleSoundMinDistance, false);
				CommonLib.Net.QueuePackage(new ComponentBehaviorPackage(this, 0, skipIfRecentlyPlayed));
			}
		}

		// Token: 0x06001208 RID: 4616 RVA: 0x000AFCBE File Offset: 0x000ADEBE
		public void PlayPainSound()
		{
			if (CommonLib.WorkType == WorkType.Client)
			{
				return;
			}
			this.PlayPainSoundLogic();
		}

		// Token: 0x06001209 RID: 4617 RVA: 0x000AFCD0 File Offset: 0x000ADED0
		public void PlayPainSoundLogic()
		{
			if (!string.IsNullOrEmpty(this.m_painSound) && this.m_subsystemTime.GameTime > this.m_lastSoundTime + 1.0)
			{
				this.m_lastSoundTime = this.m_subsystemTime.GameTime;
				this.m_subsystemAudio.PlayRandomSound(this.m_painSound, 1f, this.m_random.Float(-0.1f, 0.1f), this.m_componentCreature.ComponentBody.Position, this.m_painSoundMinDistance, false);
				CommonLib.Net.QueuePackage(new ComponentBehaviorPackage(this, 1, false));
			}
		}

		// Token: 0x0600120A RID: 4618 RVA: 0x000AFD6F File Offset: 0x000ADF6F
		public void PlayMoanSound()
		{
			if (CommonLib.WorkType == WorkType.Client)
			{
				return;
			}
			this.PlayMoanSoundLogic();
		}

		// Token: 0x0600120B RID: 4619 RVA: 0x000AFD80 File Offset: 0x000ADF80
		public void PlayMoanSoundLogic()
		{
			if (!string.IsNullOrEmpty(this.m_moanSound) && this.m_subsystemTime.GameTime > this.m_lastSoundTime + 1.0)
			{
				this.m_lastSoundTime = this.m_subsystemTime.GameTime;
				this.m_subsystemAudio.PlayRandomSound(this.m_moanSound, 1f, this.m_random.Float(-0.1f, 0.1f), this.m_componentCreature.ComponentBody.Position, this.m_moanSoundMinDistance, false);
				CommonLib.Net.QueuePackage(new ComponentBehaviorPackage(this, 2, false));
			}
		}

		// Token: 0x0600120C RID: 4620 RVA: 0x000AFE1F File Offset: 0x000AE01F
		public void PlaySneezeSound()
		{
			if (CommonLib.WorkType == WorkType.Client)
			{
				return;
			}
			this.PlaySneezeSoundLogic();
		}

		// Token: 0x0600120D RID: 4621 RVA: 0x000AFE30 File Offset: 0x000AE030
		public void PlaySneezeSoundLogic()
		{
			if (!string.IsNullOrEmpty(this.m_sneezeSound) && this.m_subsystemTime.GameTime > this.m_lastSoundTime + 1.0)
			{
				this.m_lastSoundTime = this.m_subsystemTime.GameTime;
				this.m_subsystemAudio.PlayRandomSound(this.m_sneezeSound, 1f, this.m_random.Float(-0.1f, 0.1f), this.m_componentCreature.ComponentBody.Position, this.m_sneezeSoundMinDistance, false);
				CommonLib.Net.QueuePackage(new ComponentBehaviorPackage(this, 3, false));
			}
		}

		// Token: 0x0600120E RID: 4622 RVA: 0x000AFECF File Offset: 0x000AE0CF
		public void PlayCoughSound()
		{
			if (CommonLib.WorkType == WorkType.Client)
			{
				return;
			}
			this.PlayCoughSoundLogic();
		}

		// Token: 0x0600120F RID: 4623 RVA: 0x000AFEE0 File Offset: 0x000AE0E0
		public void PlayCoughSoundLogic()
		{
			if (!string.IsNullOrEmpty(this.m_coughSound) && this.m_subsystemTime.GameTime > this.m_lastCoughingSoundTime + 1.0)
			{
				this.m_lastCoughingSoundTime = this.m_subsystemTime.GameTime;
				this.m_subsystemAudio.PlayRandomSound(this.m_coughSound, 1f, this.m_random.Float(-0.1f, 0.1f), this.m_componentCreature.ComponentBody.Position, this.m_coughSoundMinDistance, false);
				CommonLib.Net.QueuePackage(new ComponentBehaviorPackage(this, 4, false));
			}
		}

		// Token: 0x06001210 RID: 4624 RVA: 0x000AFF7F File Offset: 0x000AE17F
		public void PlayPukeSound()
		{
			if (CommonLib.WorkType == WorkType.Client)
			{
				return;
			}
			this.PlayPukeSoundLogic();
		}

		// Token: 0x06001211 RID: 4625 RVA: 0x000AFF90 File Offset: 0x000AE190
		public void PlayPukeSoundLogic()
		{
			if (!string.IsNullOrEmpty(this.m_pukeSound) && this.m_subsystemTime.GameTime > this.m_lastPukeSoundTime + 1.0)
			{
				this.m_lastPukeSoundTime = this.m_subsystemTime.GameTime;
				this.m_subsystemAudio.PlayRandomSound(this.m_pukeSound, 1f, this.m_random.Float(-0.1f, 0.1f), this.m_componentCreature.ComponentBody.Position, this.m_pukeSoundMinDistance, false);
				CommonLib.Net.QueuePackage(new ComponentBehaviorPackage(this, 5, false));
			}
		}

		// Token: 0x06001212 RID: 4626 RVA: 0x000B002F File Offset: 0x000AE22F
		public void PlayAttackSound()
		{
			if (CommonLib.WorkType == WorkType.Client)
			{
				return;
			}
			this.PlayAttackSoundLogic();
		}

		// Token: 0x06001213 RID: 4627 RVA: 0x000B0040 File Offset: 0x000AE240
		public void PlayAttackSoundLogic()
		{
			if (!string.IsNullOrEmpty(this.m_attackSound) && this.m_subsystemTime.GameTime > this.m_lastSoundTime + 1.0)
			{
				this.m_lastSoundTime = this.m_subsystemTime.GameTime;
				this.m_subsystemAudio.PlayRandomSound(this.m_attackSound, 1f, this.m_random.Float(-0.1f, 0.1f), this.m_componentCreature.ComponentBody.Position, this.m_attackSoundMinDistance, false);
				CommonLib.Net.QueuePackage(new ComponentBehaviorPackage(this, 6, false));
			}
		}

		// Token: 0x06001214 RID: 4628 RVA: 0x000B00DF File Offset: 0x000AE2DF
		public bool PlayFootstepSound(float loudnessMultiplier)
		{
			return this.m_subsystemSoundMaterials.PlayFootstepSound(this.m_componentCreature, loudnessMultiplier);
		}

		// Token: 0x06001215 RID: 4629 RVA: 0x000B00F4 File Offset: 0x000AE2F4
		public override void Load(ValuesDictionary valuesDictionary, IdToEntityMap idToEntityMap)
		{
			this.m_subsystemTime = base.Project.FindSubsystem<SubsystemTime>(true);
			this.m_subsystemAudio = base.Project.FindSubsystem<SubsystemAudio>(true);
			this.m_subsystemSoundMaterials = base.Project.FindSubsystem<SubsystemSoundMaterials>(true);
			this.m_componentCreature = base.Entity.FindComponent<ComponentCreature>(true);
			this.m_idleSound = valuesDictionary.GetValue<string>("IdleSound");
			this.m_painSound = valuesDictionary.GetValue<string>("PainSound");
			this.m_moanSound = valuesDictionary.GetValue<string>("MoanSound");
			this.m_sneezeSound = valuesDictionary.GetValue<string>("SneezeSound");
			this.m_coughSound = valuesDictionary.GetValue<string>("CoughSound");
			this.m_pukeSound = valuesDictionary.GetValue<string>("PukeSound");
			this.m_attackSound = valuesDictionary.GetValue<string>("AttackSound");
			this.m_idleSoundMinDistance = valuesDictionary.GetValue<float>("IdleSoundMinDistance");
			this.m_painSoundMinDistance = valuesDictionary.GetValue<float>("PainSoundMinDistance");
			this.m_moanSoundMinDistance = valuesDictionary.GetValue<float>("MoanSoundMinDistance");
			this.m_sneezeSoundMinDistance = valuesDictionary.GetValue<float>("SneezeSoundMinDistance");
			this.m_coughSoundMinDistance = valuesDictionary.GetValue<float>("CoughSoundMinDistance");
			this.m_pukeSoundMinDistance = valuesDictionary.GetValue<float>("PukeSoundMinDistance");
			this.m_attackSoundMinDistance = valuesDictionary.GetValue<float>("AttackSoundMinDistance");
		}

		// Token: 0x04000AF5 RID: 2805
		public SubsystemTime m_subsystemTime;

		// Token: 0x04000AF6 RID: 2806
		public SubsystemAudio m_subsystemAudio;

		// Token: 0x04000AF7 RID: 2807
		public SubsystemSoundMaterials m_subsystemSoundMaterials;

		// Token: 0x04000AF8 RID: 2808
		public ComponentCreature m_componentCreature;

		// Token: 0x04000AF9 RID: 2809
		public Random m_random = new Random();

		// Token: 0x04000AFA RID: 2810
		public string m_idleSound;

		// Token: 0x04000AFB RID: 2811
		public string m_painSound;

		// Token: 0x04000AFC RID: 2812
		public string m_moanSound;

		// Token: 0x04000AFD RID: 2813
		public string m_sneezeSound;

		// Token: 0x04000AFE RID: 2814
		public string m_coughSound;

		// Token: 0x04000AFF RID: 2815
		public string m_pukeSound;

		// Token: 0x04000B00 RID: 2816
		public string m_attackSound;

		// Token: 0x04000B01 RID: 2817
		public float m_idleSoundMinDistance;

		// Token: 0x04000B02 RID: 2818
		public float m_painSoundMinDistance;

		// Token: 0x04000B03 RID: 2819
		public float m_moanSoundMinDistance;

		// Token: 0x04000B04 RID: 2820
		public float m_sneezeSoundMinDistance;

		// Token: 0x04000B05 RID: 2821
		public float m_coughSoundMinDistance;

		// Token: 0x04000B06 RID: 2822
		public float m_pukeSoundMinDistance;

		// Token: 0x04000B07 RID: 2823
		public float m_attackSoundMinDistance;

		// Token: 0x04000B08 RID: 2824
		public double m_lastSoundTime = -1000.0;

		// Token: 0x04000B09 RID: 2825
		public double m_lastCoughingSoundTime = -1000.0;

		// Token: 0x04000B0A RID: 2826
		public double m_lastPukeSoundTime = -1000.0;
	}
}
