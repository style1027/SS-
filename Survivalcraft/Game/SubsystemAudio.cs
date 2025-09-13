using System;
using System.Collections.Generic;
using Engine;
using Engine.Audio;
using GameEntitySystem;
using TemplatesDatabase;

namespace Game
{
	// Token: 0x020001AE RID: 430
	public class SubsystemAudio : Subsystem, IUpdateable
	{
		// Token: 0x1700006C RID: 108
		// (get) Token: 0x06000B2C RID: 2860 RVA: 0x00073AA8 File Offset: 0x00071CA8
		public ReadOnlyList<Vector3> ListenerPositions
		{
			get
			{
				return new ReadOnlyList<Vector3>(this.m_listenerPositions);
			}
		}

		// Token: 0x1700006D RID: 109
		// (get) Token: 0x06000B2D RID: 2861 RVA: 0x00073AB5 File Offset: 0x00071CB5
		public UpdateOrder UpdateOrder
		{
			get
			{
				return UpdateOrder.Default;
			}
		}

		// Token: 0x06000B2E RID: 2862 RVA: 0x00073AB8 File Offset: 0x00071CB8
		public float CalculateListenerDistanceSquared(Vector3 p)
		{
			float num = float.MaxValue;
			for (int i = 0; i < this.m_listenerPositions.Count; i++)
			{
				float num2 = Vector3.DistanceSquared(this.m_listenerPositions[i], p);
				if (num2 < num)
				{
					num = num2;
				}
			}
			return num;
		}

		// Token: 0x06000B2F RID: 2863 RVA: 0x00073AFB File Offset: 0x00071CFB
		public float CalculateListenerDistance(Vector3 p)
		{
			return MathUtils.Sqrt(this.CalculateListenerDistanceSquared(p));
		}

		// Token: 0x06000B30 RID: 2864 RVA: 0x00073B0C File Offset: 0x00071D0C
		public void Mute()
		{
			foreach (Sound sound in this.m_sounds)
			{
				if (sound.State == SoundState.Playing)
				{
					this.m_mutedSounds[sound] = true;
					sound.Pause();
				}
			}
		}

		// Token: 0x06000B31 RID: 2865 RVA: 0x00073B74 File Offset: 0x00071D74
		public void Unmute()
		{
			foreach (Sound key in this.m_mutedSounds.Keys)
			{
				key.Play();
			}
			this.m_mutedSounds.Clear();
		}

		// Token: 0x06000B32 RID: 2866 RVA: 0x00073BD8 File Offset: 0x00071DD8
		public void PlaySound(string name, float volume, float pitch, float pan, float delay)
		{
			double num = this.m_subsystemTime.GameTime + (double)delay;
			this.m_nextSoundTime = MathUtils.Min(this.m_nextSoundTime, num);
			this.m_queuedSounds.Add(new SubsystemAudio.SoundInfo
			{
				Time = num,
				Name = name,
				Volume = volume,
				Pitch = pitch,
				Pan = pan
			});
		}

		// Token: 0x06000B33 RID: 2867 RVA: 0x00073C44 File Offset: 0x00071E44
		public void PlaySound(string name, float volume, float pitch, Vector3 position, float minDistance, float delay)
		{
			float num = this.CalculateVolume(this.CalculateListenerDistance(position), minDistance, 2f);
			this.PlaySound(name, volume * num, pitch, 0f, delay);
		}

		// Token: 0x06000B34 RID: 2868 RVA: 0x00073C7C File Offset: 0x00071E7C
		public void PlaySound(string name, float volume, float pitch, Vector3 position, float minDistance, bool autoDelay)
		{
			float num = this.CalculateVolume(this.CalculateListenerDistance(position), minDistance, 2f);
			this.PlaySound(name, volume * num, pitch, 0f, autoDelay ? this.CalculateDelay(position) : 0f);
		}

		// Token: 0x06000B35 RID: 2869 RVA: 0x00073CC4 File Offset: 0x00071EC4
		public void PlayRandomSound(string directory, float volume, float pitch, float pan, float delay)
		{
			ReadOnlyList<ContentInfo> readOnlyList = ContentManager.List(directory);
			if (readOnlyList.Count > 0)
			{
				int index = this.m_random.Int(0, readOnlyList.Count - 1);
				this.PlaySound(readOnlyList[index].ContentPath, volume, pitch, pan, delay);
				return;
			}
			Log.Warning("Sounds directory \"{0}\" not found or empty.", new object[]
			{
				directory
			});
		}

		// Token: 0x06000B36 RID: 2870 RVA: 0x00073D28 File Offset: 0x00071F28
		public void PlayRandomSound(string directory, float volume, float pitch, Vector3 position, float minDistance, float delay)
		{
			float num = this.CalculateVolume(this.CalculateListenerDistance(position), minDistance, 2f);
			this.PlayRandomSound(directory, volume * num, pitch, 0f, delay);
		}

		// Token: 0x06000B37 RID: 2871 RVA: 0x00073D60 File Offset: 0x00071F60
		public void PlayRandomSound(string directory, float volume, float pitch, Vector3 position, float minDistance, bool autoDelay)
		{
			float num = this.CalculateVolume(this.CalculateListenerDistance(position), minDistance, 2f);
			this.PlayRandomSound(directory, volume * num, pitch, 0f, autoDelay ? this.CalculateDelay(position) : 0f);
		}

		// Token: 0x06000B38 RID: 2872 RVA: 0x00073DA8 File Offset: 0x00071FA8
		public Sound CreateSound(string name)
		{
			Sound sound = new Sound(ContentManager.Get<SoundBuffer>(name, null), 1f, 1f, 0f, false, false);
			this.m_sounds.Add(sound);
			return sound;
		}

		// Token: 0x06000B39 RID: 2873 RVA: 0x00073DE0 File Offset: 0x00071FE0
		public float CalculateVolume(float distance, float minDistance, float rolloffFactor = 2f)
		{
			if (distance > minDistance)
			{
				return minDistance / (minDistance + MathUtils.Max(rolloffFactor * (distance - minDistance), 0f));
			}
			return 1f;
		}

		// Token: 0x06000B3A RID: 2874 RVA: 0x00073DFF File Offset: 0x00071FFF
		public float CalculateDelay(Vector3 position)
		{
			return this.CalculateDelay(this.CalculateListenerDistance(position));
		}

		// Token: 0x06000B3B RID: 2875 RVA: 0x00073E0E File Offset: 0x0007200E
		public float CalculateDelay(float distance)
		{
			return MathUtils.Min(distance / 100f, 5f);
		}

		// Token: 0x06000B3C RID: 2876 RVA: 0x00073E21 File Offset: 0x00072021
		public void Update(float dt)
		{
		}

		// Token: 0x06000B3D RID: 2877 RVA: 0x00073E23 File Offset: 0x00072023
		public override void Load(ValuesDictionary valuesDictionary)
		{
			this.m_subsystemTime = base.Project.FindSubsystem<SubsystemTime>(true);
			this.m_subsystemViews = base.Project.FindSubsystem<SubsystemGameWidgets>(true);
		}

		// Token: 0x06000B3E RID: 2878 RVA: 0x00073E4C File Offset: 0x0007204C
		public override void Dispose()
		{
			foreach (Sound sound in this.m_sounds)
			{
				sound.Dispose();
			}
		}

		// Token: 0x06000B3F RID: 2879 RVA: 0x00073EA0 File Offset: 0x000720A0
		public bool UpdateCongestion(string name, float volume)
		{
			SubsystemAudio.Congestion value;
			if (!this.m_congestions.TryGetValue(name, out value))
			{
				value = new SubsystemAudio.Congestion();
				this.m_congestions.Add(name, value);
			}
			double realTime = Time.RealTime;
			double lastUpdateTime = value.LastUpdateTime;
			double lastPlayedTime = value.LastPlayedTime;
			float num = (lastUpdateTime > 0.0) ? ((float)(realTime - lastUpdateTime)) : 0f;
			value.Value = MathUtils.Max(value.Value - 10f * num, 0f);
			value.LastUpdateTime = realTime;
			if (value.Value <= 6f && (lastPlayedTime == 0.0 || volume > value.LastPlayedVolume || realTime - lastPlayedTime >= 0.0))
			{
				value.LastPlayedTime = realTime;
				value.LastPlayedVolume = volume;
				value.Value += 1f;
				return true;
			}
			return false;
		}

		// Token: 0x04000748 RID: 1864
		public SubsystemTime m_subsystemTime;

		// Token: 0x04000749 RID: 1865
		public SubsystemGameWidgets m_subsystemViews;

		// Token: 0x0400074A RID: 1866
		public Game.Random m_random = new Game.Random();

		// Token: 0x0400074B RID: 1867
		public List<Vector3> m_listenerPositions = new List<Vector3>();

		// Token: 0x0400074C RID: 1868
		public Dictionary<string, SubsystemAudio.Congestion> m_congestions = new Dictionary<string, SubsystemAudio.Congestion>();

		// Token: 0x0400074D RID: 1869
		public double m_nextSoundTime;

		// Token: 0x0400074E RID: 1870
		public List<SubsystemAudio.SoundInfo> m_queuedSounds = new List<SubsystemAudio.SoundInfo>();

		// Token: 0x0400074F RID: 1871
		public List<Sound> m_sounds = new List<Sound>();

		// Token: 0x04000750 RID: 1872
		public Dictionary<Sound, bool> m_mutedSounds = new Dictionary<Sound, bool>();

		// Token: 0x020005BB RID: 1467
		public class Congestion
		{
			// Token: 0x04001F3C RID: 7996
			public double LastUpdateTime;

			// Token: 0x04001F3D RID: 7997
			public double LastPlayedTime;

			// Token: 0x04001F3E RID: 7998
			public float LastPlayedVolume;

			// Token: 0x04001F3F RID: 7999
			public float Value;
		}

		// Token: 0x020005BC RID: 1468
		public struct SoundInfo
		{
			// Token: 0x04001F40 RID: 8000
			public double Time;

			// Token: 0x04001F41 RID: 8001
			public string Name;

			// Token: 0x04001F42 RID: 8002
			public float Volume;

			// Token: 0x04001F43 RID: 8003
			public float Pitch;

			// Token: 0x04001F44 RID: 8004
			public float Pan;
		}
	}
}
