using System;
using Engine;

namespace Game
{
	// Token: 0x0200030B RID: 779
	public class MulticoloredLedElectricElement : MountedElectricElement
	{
		// Token: 0x06001A32 RID: 6706 RVA: 0x000F2957 File Offset: 0x000F0B57
		public MulticoloredLedElectricElement(SubsystemElectricity subsystemElectricity, CellFace cellFace) : base(subsystemElectricity, cellFace)
		{
			this.m_subsystemGlow = subsystemElectricity.Project.FindSubsystem<SubsystemGlow>(true);
		}

		// Token: 0x06001A33 RID: 6707 RVA: 0x000F2974 File Offset: 0x000F0B74
		public override void OnAdded()
		{
			this.m_glowPoint = this.m_subsystemGlow.AddGlowPoint();
			CellFace cellFace = base.CellFaces[0];
			int mountingFace = MulticoloredLedBlock.GetMountingFace(Terrain.ExtractData(base.SubsystemElectricity.SubsystemTerrain.Terrain.GetCellValue(cellFace.X, cellFace.Y, cellFace.Z)));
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

		// Token: 0x06001A34 RID: 6708 RVA: 0x000F2AC1 File Offset: 0x000F0CC1
		public override void OnRemoved()
		{
			this.m_subsystemGlow.RemoveGlowPoint(this.m_glowPoint);
		}

		// Token: 0x06001A35 RID: 6709 RVA: 0x000F2AD4 File Offset: 0x000F0CD4
		public override bool Simulate()
		{
			float voltage = this.m_voltage;
			this.m_voltage = 0f;
			foreach (ElectricConnection connection in base.Connections)
			{
				if (connection.ConnectorType != ElectricConnectorType.Output && connection.NeighborConnectorType != ElectricConnectorType.Input)
				{
					this.m_voltage = MathUtils.Max(this.m_voltage, connection.NeighborElectricElement.GetOutputVoltage(connection.NeighborConnectorFace));
				}
			}
			if (this.m_voltage != voltage)
			{
				int num = (int)MathUtils.Round(this.m_voltage * 15f);
				this.m_glowPoint.Color = ((num >= 8) ? LedBlock.LedColors[MathUtils.Clamp(num - 8, 0, 7)] : Color.Transparent);
			}
			return false;
		}

		// Token: 0x040011D2 RID: 4562
		public SubsystemGlow m_subsystemGlow;

		// Token: 0x040011D3 RID: 4563
		public float m_voltage;

		// Token: 0x040011D4 RID: 4564
		public GlowPoint m_glowPoint;
	}
}
