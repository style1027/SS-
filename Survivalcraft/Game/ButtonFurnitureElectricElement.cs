using System;
using Engine;

namespace Game
{
	// Token: 0x02000288 RID: 648
	public class ButtonFurnitureElectricElement : FurnitureElectricElement
	{
		// Token: 0x06001758 RID: 5976 RVA: 0x000DD43B File Offset: 0x000DB63B
		public ButtonFurnitureElectricElement(SubsystemElectricity subsystemElectricity, Point3 point) : base(subsystemElectricity, point)
		{
		}

		// Token: 0x06001759 RID: 5977 RVA: 0x000DD448 File Offset: 0x000DB648
		public void Press()
		{
			if (!this.m_wasPressed && !ElectricElement.IsSignalHigh(this.m_voltage))
			{
				this.m_wasPressed = true;
				CellFace cellFace = base.CellFaces[0];
				base.SubsystemElectricity.SubsystemAudio.PlaySound("Audio/Click", 1f, 0f, new Vector3((float)cellFace.X, (float)cellFace.Y, (float)cellFace.Z), 2f, true);
				base.SubsystemElectricity.QueueElectricElementForSimulation(this, base.SubsystemElectricity.CircuitStep + 1);
			}
		}

		// Token: 0x0600175A RID: 5978 RVA: 0x000DD4D9 File Offset: 0x000DB6D9
		public override float GetOutputVoltage(int face)
		{
			return this.m_voltage;
		}

		// Token: 0x0600175B RID: 5979 RVA: 0x000DD4E4 File Offset: 0x000DB6E4
		public override bool Simulate()
		{
			float voltage = this.m_voltage;
			if (this.m_wasPressed)
			{
				this.m_wasPressed = false;
				this.m_voltage = 1f;
				base.SubsystemElectricity.QueueElectricElementForSimulation(this, base.SubsystemElectricity.CircuitStep + 10);
			}
			else
			{
				this.m_voltage = 0f;
			}
			return this.m_voltage != voltage;
		}

		// Token: 0x0600175C RID: 5980 RVA: 0x000DD545 File Offset: 0x000DB745
		public override bool OnInteract(TerrainRaycastResult raycastResult, ComponentMiner componentMiner)
		{
			this.Press();
			return true;
		}

		// Token: 0x0600175D RID: 5981 RVA: 0x000DD54E File Offset: 0x000DB74E
		public override void OnHitByProjectile(CellFace cellFace, WorldItem worldItem)
		{
			this.Press();
		}

		// Token: 0x04000F8A RID: 3978
		public float m_voltage;

		// Token: 0x04000F8B RID: 3979
		public bool m_wasPressed;
	}
}
