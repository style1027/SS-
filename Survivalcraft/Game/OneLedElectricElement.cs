using System;
using Engine;

namespace Game
{
	// Token: 0x02000311 RID: 785
	public class OneLedElectricElement : MountedElectricElement
	{
		// Token: 0x06001A49 RID: 6729 RVA: 0x000F3200 File Offset: 0x000F1400
		public OneLedElectricElement(SubsystemElectricity subsystemElectricity, CellFace cellFace) : base(subsystemElectricity, cellFace)
		{
			this.m_subsystemGlow = subsystemElectricity.Project.FindSubsystem<SubsystemGlow>(true);
		}

		// Token: 0x06001A4A RID: 6730 RVA: 0x000F321C File Offset: 0x000F141C
		public override void OnAdded()
		{
			CellFace cellFace = base.CellFaces[0];
			int data = Terrain.ExtractData(base.SubsystemElectricity.SubsystemTerrain.Terrain.GetCellValue(cellFace.X, cellFace.Y, cellFace.Z));
			int mountingFace = FourLedBlock.GetMountingFace(data);
			this.m_color = LedBlock.LedColors[FourLedBlock.GetColor(data)];
			Vector3 v = new Vector3((float)cellFace.X + 0.5f, (float)cellFace.Y + 0.5f, (float)cellFace.Z + 0.5f);
			Vector3 vector = CellFace.FaceToVector3(mountingFace);
			Vector3 vector2 = (mountingFace < 4) ? Vector3.UnitY : Vector3.UnitX;
			Vector3 right = Vector3.Cross(vector, vector2);
			this.m_glowPoint = this.m_subsystemGlow.AddGlowPoint();
			this.m_glowPoint.Position = v - 0.4375f * CellFace.FaceToVector3(mountingFace);
			this.m_glowPoint.Forward = vector;
			this.m_glowPoint.Up = vector2;
			this.m_glowPoint.Right = right;
			this.m_glowPoint.Color = Color.Transparent;
			this.m_glowPoint.Size = 0.52f;
			this.m_glowPoint.FarSize = 0.52f;
			this.m_glowPoint.FarDistance = 1f;
			this.m_glowPoint.Type = GlowPointType.Square;
		}

		// Token: 0x06001A4B RID: 6731 RVA: 0x000F337C File Offset: 0x000F157C
		public override void OnRemoved()
		{
			this.m_subsystemGlow.RemoveGlowPoint(this.m_glowPoint);
		}

		// Token: 0x06001A4C RID: 6732 RVA: 0x000F3390 File Offset: 0x000F1590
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

		// Token: 0x040011E2 RID: 4578
		public SubsystemGlow m_subsystemGlow;

		// Token: 0x040011E3 RID: 4579
		public float m_voltage;

		// Token: 0x040011E4 RID: 4580
		public Color m_color;

		// Token: 0x040011E5 RID: 4581
		public GlowPoint m_glowPoint;
	}
}
