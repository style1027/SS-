using System;
using Engine;

namespace Game
{
	// Token: 0x020002F6 RID: 758
	public class LedElectricElement : MountedElectricElement
	{
		// Token: 0x060019C5 RID: 6597 RVA: 0x000EF1FB File Offset: 0x000ED3FB
		public LedElectricElement(SubsystemElectricity subsystemElectricity, CellFace cellFace) : base(subsystemElectricity, cellFace)
		{
			this.m_subsystemGlow = subsystemElectricity.Project.FindSubsystem<SubsystemGlow>(true);
		}

		// Token: 0x060019C6 RID: 6598 RVA: 0x000EF218 File Offset: 0x000ED418
		public override void OnAdded()
		{
			this.m_glowPoint = this.m_subsystemGlow.AddGlowPoint();
			CellFace cellFace = base.CellFaces[0];
			int data = Terrain.ExtractData(base.SubsystemElectricity.SubsystemTerrain.Terrain.GetCellValue(cellFace.X, cellFace.Y, cellFace.Z));
			int mountingFace = LedBlock.GetMountingFace(data);
			this.m_color = LedBlock.LedColors[LedBlock.GetColor(data)];
			Vector3 v = new Vector3((float)cellFace.X + 0.5f, (float)cellFace.Y + 0.5f, (float)cellFace.Z + 0.5f);
			this.m_glowPoint.Position = v - 0.4375f * CellFace.FaceToVector3(mountingFace);
			this.m_glowPoint.Forward = CellFace.FaceToVector3(mountingFace);
			this.m_glowPoint.Up = ((mountingFace < 4) ? Vector3.UnitY : Vector3.UnitX);
			this.m_glowPoint.Right = Vector3.Cross(this.m_glowPoint.Forward, this.m_glowPoint.Up);
			this.m_glowPoint.Color = Color.Transparent;
			this.m_glowPoint.Size = 0.0324f;
			this.m_glowPoint.FarSize = 0.0324f;
			this.m_glowPoint.FarDistance = 0f;
			this.m_glowPoint.Type = GlowPointType.Square;
		}

		// Token: 0x060019C7 RID: 6599 RVA: 0x000EF37E File Offset: 0x000ED57E
		public override void OnRemoved()
		{
			this.m_subsystemGlow.RemoveGlowPoint(this.m_glowPoint);
		}

		// Token: 0x060019C8 RID: 6600 RVA: 0x000EF394 File Offset: 0x000ED594
		public override bool Simulate()
		{
			float voltage = this.m_voltage;
			this.m_voltage = this.CalculateVoltage();
			if (ElectricElement.IsSignalHigh(this.m_voltage) != ElectricElement.IsSignalHigh(voltage))
			{
				this.m_glowPoint.Color = (ElectricElement.IsSignalHigh(this.m_voltage) ? this.m_color : Color.Transparent);
			}
			return false;
		}

		// Token: 0x060019C9 RID: 6601 RVA: 0x000EF3ED File Offset: 0x000ED5ED
		public float CalculateVoltage()
		{
			return base.CalculateHighInputsCount() > 0;
		}

		// Token: 0x0400115F RID: 4447
		public SubsystemGlow m_subsystemGlow;

		// Token: 0x04001160 RID: 4448
		public float m_voltage;

		// Token: 0x04001161 RID: 4449
		public GlowPoint m_glowPoint;

		// Token: 0x04001162 RID: 4450
		public Color m_color;
	}
}
