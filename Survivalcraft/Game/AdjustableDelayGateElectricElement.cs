using System;

namespace Game
{
	// Token: 0x02000267 RID: 615
	public class AdjustableDelayGateElectricElement : BaseDelayGateElectricElement
	{
		// Token: 0x170002C1 RID: 705
		// (get) Token: 0x06001647 RID: 5703 RVA: 0x000D2FCC File Offset: 0x000D11CC
		public override int DelaySteps
		{
			get
			{
				return this.m_delaySteps;
			}
		}

		// Token: 0x06001648 RID: 5704 RVA: 0x000D2FD4 File Offset: 0x000D11D4
		public AdjustableDelayGateElectricElement(SubsystemElectricity subsystemElectricity, CellFace cellFace) : base(subsystemElectricity, cellFace)
		{
			int data = Terrain.ExtractData(subsystemElectricity.SubsystemTerrain.Terrain.GetCellValue(cellFace.X, cellFace.Y, cellFace.Z));
			this.m_delaySteps = AdjustableDelayGateBlock.GetDelay(data);
		}

		// Token: 0x04000EB0 RID: 3760
		public int m_delaySteps;
	}
}
