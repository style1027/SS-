using System;
using Engine;

namespace Game
{
	// Token: 0x0200035B RID: 859
	public class SwitchElectricElement : MountedElectricElement
	{
		// Token: 0x06001C95 RID: 7317 RVA: 0x001008D0 File Offset: 0x000FEAD0
		public SwitchElectricElement(SubsystemElectricity subsystemElectricity, CellFace cellFace, int value) : base(subsystemElectricity, cellFace)
		{
			int voltageLevel = SwitchBlock.GetVoltageLevel(Terrain.ExtractData(value));
			this.m_voltage = (SwitchBlock.GetLeverState(value) ? ((float)voltageLevel / 15f) : 0f);
		}

		// Token: 0x06001C96 RID: 7318 RVA: 0x0010090E File Offset: 0x000FEB0E
		public override float GetOutputVoltage(int face)
		{
			return this.m_voltage;
		}

		// Token: 0x06001C97 RID: 7319 RVA: 0x00100918 File Offset: 0x000FEB18
		public override bool OnInteract(TerrainRaycastResult raycastResult, ComponentMiner componentMiner)
		{
			CellFace cellFace = base.CellFaces[0];
			int cellValue = base.SubsystemElectricity.SubsystemTerrain.Terrain.GetCellValue(cellFace.X, cellFace.Y, cellFace.Z);
			int value = SwitchBlock.SetLeverState(cellValue, !SwitchBlock.GetLeverState(cellValue));
			base.SubsystemElectricity.SubsystemTerrain.ChangeCell(cellFace.X, cellFace.Y, cellFace.Z, value, true, null);
			base.SubsystemElectricity.SubsystemAudio.PlaySound("Audio/Click", 1f, 0f, new Vector3((float)cellFace.X, (float)cellFace.Y, (float)cellFace.Z), 2f, true);
			return true;
		}

		// Token: 0x040013F2 RID: 5106
		public float m_voltage;
	}
}
