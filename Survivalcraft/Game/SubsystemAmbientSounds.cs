using System;
using Engine;
using Engine.Audio;
using GameEntitySystem;
using TemplatesDatabase;

namespace Game
{
	// Token: 0x020001AB RID: 427
	public class SubsystemAmbientSounds : Subsystem, IUpdateable
	{
		// Token: 0x17000064 RID: 100
		// (get) Token: 0x06000B10 RID: 2832 RVA: 0x000726E0 File Offset: 0x000708E0
		// (set) Token: 0x06000B11 RID: 2833 RVA: 0x000726E8 File Offset: 0x000708E8
		public SubsystemAudio SubsystemAudio { get; set; }

		// Token: 0x17000065 RID: 101
		// (get) Token: 0x06000B12 RID: 2834 RVA: 0x000726F1 File Offset: 0x000708F1
		// (set) Token: 0x06000B13 RID: 2835 RVA: 0x000726F9 File Offset: 0x000708F9
		public float FireSoundVolume { get; set; }

		// Token: 0x17000066 RID: 102
		// (get) Token: 0x06000B14 RID: 2836 RVA: 0x00072702 File Offset: 0x00070902
		// (set) Token: 0x06000B15 RID: 2837 RVA: 0x0007270A File Offset: 0x0007090A
		public float WaterSoundVolume { get; set; }

		// Token: 0x17000067 RID: 103
		// (get) Token: 0x06000B16 RID: 2838 RVA: 0x00072713 File Offset: 0x00070913
		// (set) Token: 0x06000B17 RID: 2839 RVA: 0x0007271B File Offset: 0x0007091B
		public float MagmaSoundVolume { get; set; }

		// Token: 0x17000068 RID: 104
		// (get) Token: 0x06000B18 RID: 2840 RVA: 0x00072724 File Offset: 0x00070924
		public UpdateOrder UpdateOrder
		{
			get
			{
				return UpdateOrder.Default;
			}
		}

		// Token: 0x06000B19 RID: 2841 RVA: 0x00072728 File Offset: 0x00070928
		public void Update(float dt)
		{
			this.m_fireSound.Volume = MathUtils.Lerp(this.m_fireSound.Volume, SettingsManager.SoundsVolume * this.FireSoundVolume, MathUtils.Saturate(3f * Time.FrameDuration));
			if (this.m_fireSound.Volume > 0.5f * AudioManager.MinAudibleVolume)
			{
				this.m_fireSound.Play();
			}
			else
			{
				this.m_fireSound.Pause();
			}
			this.m_waterSound.Volume = MathUtils.Lerp(this.m_waterSound.Volume, SettingsManager.SoundsVolume * this.WaterSoundVolume, MathUtils.Saturate(3f * Time.FrameDuration));
			if (this.m_waterSound.Volume > 0.5f * AudioManager.MinAudibleVolume)
			{
				this.m_waterSound.Play();
			}
			else
			{
				this.m_waterSound.Pause();
			}
			this.m_magmaSound.Volume = MathUtils.Lerp(this.m_magmaSound.Volume, SettingsManager.SoundsVolume * this.MagmaSoundVolume, MathUtils.Saturate(3f * Time.FrameDuration));
			if (this.m_magmaSound.Volume > 0.5f * AudioManager.MinAudibleVolume)
			{
				this.m_magmaSound.Play();
			}
			else
			{
				this.m_magmaSound.Pause();
			}
			if (this.m_magmaSound.State == SoundState.Playing && this.m_random.Bool(0.2f * dt))
			{
				this.SubsystemAudio.PlayRandomSound("Audio/Sizzles", this.m_magmaSound.Volume, this.m_random.Float(-0.2f, 0.2f), 0f, 0f);
			}
			this.FireSoundVolume = 0f;
			this.WaterSoundVolume = 0f;
			this.MagmaSoundVolume = 0f;
		}

		// Token: 0x06000B1A RID: 2842 RVA: 0x000728E8 File Offset: 0x00070AE8
		public override void Load(ValuesDictionary valuesDictionary)
		{
			this.SubsystemAudio = base.Project.FindSubsystem<SubsystemAudio>(true);
			this.m_fireSound = this.SubsystemAudio.CreateSound("Audio/Fire");
			this.m_fireSound.IsLooped = true;
			this.m_fireSound.Volume = 0f;
			this.m_waterSound = this.SubsystemAudio.CreateSound("Audio/Water");
			this.m_waterSound.IsLooped = true;
			this.m_waterSound.Volume = 0f;
			this.m_magmaSound = this.SubsystemAudio.CreateSound("Audio/Magma");
			this.m_magmaSound.IsLooped = true;
			this.m_magmaSound.Volume = 0f;
		}

		// Token: 0x0400072F RID: 1839
		public Sound m_fireSound;

		// Token: 0x04000730 RID: 1840
		public Sound m_waterSound;

		// Token: 0x04000731 RID: 1841
		public Sound m_magmaSound;

		// Token: 0x04000732 RID: 1842
		public Game.Random m_random = new Game.Random();
	}
}
