using System;
using Engine;

namespace Game
{
	// Token: 0x0200034F RID: 847
	public class SoundGeneratorElectricElement : RotateableElectricElement
	{
		// Token: 0x06001C67 RID: 7271 RVA: 0x000FF640 File Offset: 0x000FD840
		public SoundGeneratorElectricElement(SubsystemElectricity subsystemElectricity, CellFace cellFace) : base(subsystemElectricity, cellFace)
		{
			this.m_subsystemNoise = subsystemElectricity.Project.FindSubsystem<SubsystemNoise>(true);
			this.m_subsystemParticles = subsystemElectricity.Project.FindSubsystem<SubsystemParticles>(true);
			Vector3 vector = CellFace.FaceToVector3(cellFace.Face);
			Vector3 position = new Vector3(cellFace.Point) + new Vector3(0.5f) - 0.2f * vector;
			this.m_particleSystem = new SoundParticleSystem(subsystemElectricity.SubsystemTerrain, position, vector);
		}

		// Token: 0x06001C68 RID: 7272 RVA: 0x000FF7DC File Offset: 0x000FD9DC
		public override bool Simulate()
		{
			int num = 0;
			int num2 = 15;
			int num3 = 2;
			int num4 = 0;
			int rotation = base.Rotation;
			foreach (ElectricConnection connection in base.Connections)
			{
				if (connection.ConnectorType != ElectricConnectorType.Output && connection.NeighborConnectorType != ElectricConnectorType.Input)
				{
					ElectricConnectorDirection? connectorDirection = SubsystemElectricity.GetConnectorDirection(base.CellFaces[0].Face, rotation, connection.ConnectorFace);
					if (connectorDirection != null)
					{
						if (connectorDirection.Value == ElectricConnectorDirection.In || connectorDirection.Value == ElectricConnectorDirection.Bottom)
						{
							num4 = (int)MathUtils.Round(15f * connection.NeighborElectricElement.GetOutputVoltage(connection.NeighborConnectorFace));
						}
						else if (connectorDirection.Value == ElectricConnectorDirection.Left)
						{
							num = (int)MathUtils.Round(15f * connection.NeighborElectricElement.GetOutputVoltage(connection.NeighborConnectorFace));
						}
						else if (connectorDirection.Value == ElectricConnectorDirection.Right)
						{
							num3 = (int)MathUtils.Round(15f * connection.NeighborElectricElement.GetOutputVoltage(connection.NeighborConnectorFace));
						}
						else if (connectorDirection.Value == ElectricConnectorDirection.Top)
						{
							num2 = (int)MathUtils.Round(15f * connection.NeighborElectricElement.GetOutputVoltage(connection.NeighborConnectorFace));
						}
					}
				}
			}
			if (this.m_lastToneInput == 0 && num4 != 0 && num != 15 && base.SubsystemElectricity.SubsystemTime.GameTime >= this.m_playAllowedTime)
			{
				this.m_playAllowedTime = base.SubsystemElectricity.SubsystemTime.GameTime + 0.07999999821186066;
				string text = this.m_tones[num4];
				float num5 = 0f;
				string text2 = null;
				if (text == "Drums")
				{
					num5 = 1f;
					if (num >= 0 && num < this.m_drums.Length)
					{
						text2 = "Audio/SoundGenerator/Drums" + this.m_drums[num];
					}
				}
				else if (!string.IsNullOrEmpty(text))
				{
					float num6 = 130.8125f * MathUtils.Pow(1.0594631f, (float)(num + 12 * num3));
					int num7 = 0;
					for (int i = 4; i <= this.m_maxOctaves[num4]; i++)
					{
						float num8 = num6 / (523.25f * MathUtils.Pow(2f, (float)(i - 5)));
						if (num7 == 0 || (num8 >= 0.5f && num8 < num5))
						{
							num7 = i;
							num5 = num8;
						}
					}
					text2 = string.Format("Audio/SoundGenerator/{0}C{1}", text, num7);
				}
				if (num5 != 0f && !string.IsNullOrEmpty(text2))
				{
					CellFace cellFace = base.CellFaces[0];
					Vector3 position = new Vector3((float)cellFace.X, (float)cellFace.Y, (float)cellFace.Z);
					float volume = (float)num2 / 15f;
					float pitch = MathUtils.Clamp(MathUtils.Log(num5) / MathUtils.Log(2f), -1f, 1f);
					float minDistance = 0.5f + 5f * (float)num2 / 15f;
					base.SubsystemElectricity.SubsystemAudio.PlaySound(text2, volume, pitch, position, minDistance, true);
					float loudness = (num2 < 8) ? 0.25f : 0.5f;
					float range = MathUtils.Lerp(2f, 20f, (float)num2 / 15f);
					this.m_subsystemNoise.MakeNoise(position, loudness, range);
					if (this.m_particleSystem.SubsystemParticles == null)
					{
						this.m_subsystemParticles.AddParticleSystem(this.m_particleSystem);
					}
					Vector3 hsv = new Vector3(22.5f * (float)num + this.m_random.Float(0f, 22f), 0.5f + (float)num2 / 30f, 1f);
					this.m_particleSystem.AddNote(new Color(Color.HsvToRgb(hsv)));
				}
			}
			this.m_lastToneInput = num4;
			return false;
		}

		// Token: 0x040013CA RID: 5066
		public SubsystemNoise m_subsystemNoise;

		// Token: 0x040013CB RID: 5067
		public SubsystemParticles m_subsystemParticles;

		// Token: 0x040013CC RID: 5068
		public SoundParticleSystem m_particleSystem;

		// Token: 0x040013CD RID: 5069
		public Game.Random m_random = new Game.Random();

		// Token: 0x040013CE RID: 5070
		public int m_lastToneInput;

		// Token: 0x040013CF RID: 5071
		public double m_playAllowedTime;

		// Token: 0x040013D0 RID: 5072
		public string[] m_tones = new string[]
		{
			"",
			"Bell",
			"Organ",
			"Ping",
			"String",
			"Trumpet",
			"Voice",
			"Piano",
			"PianoLong",
			"Drums",
			"Bass",
			"",
			"",
			"",
			"",
			"Piano"
		};

		// Token: 0x040013D1 RID: 5073
		public int[] m_maxOctaves = new int[]
		{
			0,
			6,
			5,
			6,
			6,
			6,
			6,
			6,
			6,
			0,
			6,
			0,
			0,
			0,
			0,
			6
		};

		// Token: 0x040013D2 RID: 5074
		public string[] m_drums = new string[]
		{
			"Snare",
			"BassDrum",
			"ClosedHiHat",
			"PedalHiHat",
			"OpenHiHat",
			"LowTom",
			"HighTom",
			"CrashCymbal",
			"RideCymbal",
			"HandClap"
		};
	}
}
