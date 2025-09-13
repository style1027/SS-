using System;
using Engine;

namespace Game
{
	// Token: 0x02000287 RID: 647
	public class ButtonElectricElement : MountedElectricElement
	{
		// Token: 0x06001752 RID: 5970 RVA: 0x000DD2FC File Offset: 0x000DB4FC
		public ButtonElectricElement(SubsystemElectricity subsystemElectricity, CellFace cellFace, int value) : base(subsystemElectricity, cellFace)
		{
			int voltageLevel = ButtonBlock.GetVoltageLevel(Terrain.ExtractData(value));
			this.m_pressedVoltage = (float)voltageLevel / 15f;
		}

		// Token: 0x06001753 RID: 5971 RVA: 0x000DD32C File Offset: 0x000DB52C
		public void Press()
		{
			if (!this.m_wasPressed && this.m_voltage == 0f)
			{
				this.m_wasPressed = true;
				CellFace cellFace = base.CellFaces[0];
				base.SubsystemElectricity.SubsystemAudio.PlaySound("Audio/Click", 1f, 0f, new Vector3((float)cellFace.X, (float)cellFace.Y, (float)cellFace.Z), 2f, true);
				base.SubsystemElectricity.QueueElectricElementForSimulation(this, base.SubsystemElectricity.CircuitStep + 1);
			}
		}

		// Token: 0x06001754 RID: 5972 RVA: 0x000DD3BD File Offset: 0x000DB5BD
		public override float GetOutputVoltage(int face)
		{
			return this.m_voltage;
		}

		// Token: 0x06001755 RID: 5973 RVA: 0x000DD3C8 File Offset: 0x000DB5C8
		public override bool Simulate()
		{
			float voltage = this.m_voltage;
			if (this.m_wasPressed)
			{
				this.m_wasPressed = false;
				this.m_voltage = this.m_pressedVoltage;
				base.SubsystemElectricity.QueueElectricElementForSimulation(this, base.SubsystemElectricity.CircuitStep + 10);
			}
			else
			{
				this.m_voltage = 0f;
			}
			return this.m_voltage != voltage;
		}

		// Token: 0x06001756 RID: 5974 RVA: 0x000DD42A File Offset: 0x000DB62A
		public override bool OnInteract(TerrainRaycastResult raycastResult, ComponentMiner componentMiner)
		{
			this.Press();
			return true;
		}

		// Token: 0x06001757 RID: 5975 RVA: 0x000DD433 File Offset: 0x000DB633
		public override void OnHitByProjectile(CellFace cellFace, WorldItem worldItem)
		{
			this.Press();
		}

		// Token: 0x04000F87 RID: 3975
		public float m_pressedVoltage;

		// Token: 0x04000F88 RID: 3976
		public float m_voltage;

		// Token: 0x04000F89 RID: 3977
		public bool m_wasPressed;
	}
}
