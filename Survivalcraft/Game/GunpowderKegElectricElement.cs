using System;

namespace Game
{
	// Token: 0x020002E0 RID: 736
	public class GunpowderKegElectricElement : ElectricElement
	{
		// Token: 0x06001965 RID: 6501 RVA: 0x000EE190 File Offset: 0x000EC390
		public GunpowderKegElectricElement(SubsystemElectricity subsystemElectricity, CellFace cellFace) : base(subsystemElectricity, cellFace)
		{
		}

		// Token: 0x06001966 RID: 6502 RVA: 0x000EE19C File Offset: 0x000EC39C
		public override bool Simulate()
		{
			if (base.CalculateHighInputsCount() > 0)
			{
				CellFace cellFace = base.CellFaces[0];
				base.SubsystemElectricity.Project.FindSubsystem<SubsystemExplosivesBlockBehavior>(true).IgniteFuse(cellFace.X, cellFace.Y, cellFace.Z, null);
			}
			return false;
		}
	}
}
