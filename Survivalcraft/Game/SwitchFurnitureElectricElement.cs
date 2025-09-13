using System;
using Engine;

namespace Game
{
	// Token: 0x0200035C RID: 860
	public class SwitchFurnitureElectricElement : FurnitureElectricElement
	{
		// Token: 0x06001C98 RID: 7320 RVA: 0x001009D4 File Offset: 0x000FEBD4
		public SwitchFurnitureElectricElement(SubsystemElectricity subsystemElectricity, Point3 point, int value) : base(subsystemElectricity, point)
		{
			FurnitureDesign design = FurnitureBlock.GetDesign(subsystemElectricity.SubsystemTerrain.SubsystemFurnitureBlockBehavior, value);
			if (design != null && design.LinkedDesign != null)
			{
				this.m_voltage = (design.Index >= design.LinkedDesign.Index);
			}
		}

		// Token: 0x06001C99 RID: 7321 RVA: 0x00100A23 File Offset: 0x000FEC23
		public override float GetOutputVoltage(int face)
		{
			return this.m_voltage;
		}

		// Token: 0x06001C9A RID: 7322 RVA: 0x00100A2C File Offset: 0x000FEC2C
		public override bool OnInteract(TerrainRaycastResult raycastResult, ComponentMiner componentMiner)
		{
			CellFace cellFace = base.CellFaces[0];
			base.SubsystemElectricity.SubsystemTerrain.SubsystemFurnitureBlockBehavior.SwitchToNextState(cellFace.X, cellFace.Y, cellFace.Z, false);
			base.SubsystemElectricity.SubsystemAudio.PlaySound("Audio/Click", 1f, 0f, new Vector3((float)cellFace.X, (float)cellFace.Y, (float)cellFace.Z), 2f, true);
			return true;
		}

		// Token: 0x040013F3 RID: 5107
		public float m_voltage;
	}
}
