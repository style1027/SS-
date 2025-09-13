using System;
using Engine;

namespace Game
{
	// Token: 0x0200031C RID: 796
	public class PhotodiodeElectricElement : MountedElectricElement
	{
		// Token: 0x06001A77 RID: 6775 RVA: 0x000F4BA9 File Offset: 0x000F2DA9
		public PhotodiodeElectricElement(SubsystemElectricity subsystemElectricity, CellFace cellFace) : base(subsystemElectricity, cellFace)
		{
			this.m_voltage = this.CalculateVoltage();
		}

		// Token: 0x06001A78 RID: 6776 RVA: 0x000F4BBF File Offset: 0x000F2DBF
		public override float GetOutputVoltage(int face)
		{
			return this.m_voltage;
		}

		// Token: 0x06001A79 RID: 6777 RVA: 0x000F4BC8 File Offset: 0x000F2DC8
		public override bool Simulate()
		{
			float voltage = this.m_voltage;
			this.m_voltage = this.CalculateVoltage();
			base.SubsystemElectricity.QueueElectricElementForSimulation(this, base.SubsystemElectricity.CircuitStep + MathUtils.Max(50, 1));
			return this.m_voltage != voltage;
		}

		// Token: 0x06001A7A RID: 6778 RVA: 0x000F4C14 File Offset: 0x000F2E14
		public float CalculateVoltage()
		{
			CellFace cellFace = base.CellFaces[0];
			Point3 point = CellFace.FaceToPoint3(cellFace.Face);
			int cellLight = base.SubsystemElectricity.SubsystemTerrain.Terrain.GetCellLight(cellFace.X, cellFace.Y, cellFace.Z);
			int cellLight2 = base.SubsystemElectricity.SubsystemTerrain.Terrain.GetCellLight(cellFace.X + point.X, cellFace.Y + point.Y, cellFace.Z + point.Z);
			return (float)MathUtils.Max(cellLight, cellLight2) / 15f;
		}

		// Token: 0x04001220 RID: 4640
		public float m_voltage;
	}
}
