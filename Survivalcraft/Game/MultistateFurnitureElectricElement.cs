using System;
using Engine;

namespace Game
{
	// Token: 0x0200030C RID: 780
	public class MultistateFurnitureElectricElement : FurnitureElectricElement
	{
		// Token: 0x06001A36 RID: 6710 RVA: 0x000F2BAC File Offset: 0x000F0DAC
		public MultistateFurnitureElectricElement(SubsystemElectricity subsystemElectricity, Point3 point) : base(subsystemElectricity, point)
		{
		}

		// Token: 0x06001A37 RID: 6711 RVA: 0x000F2BB8 File Offset: 0x000F0DB8
		public override bool Simulate()
		{
			if (base.CalculateHighInputsCount() > 0)
			{
				if (this.m_isActionAllowed)
				{
					if (this.m_lastActionTime != null)
					{
						double? num = base.SubsystemElectricity.SubsystemTime.GameTime - this.m_lastActionTime;
						double num2 = 0.1;
						if (!(num.GetValueOrDefault() > num2 & num != null))
						{
							return false;
						}
					}
					this.m_isActionAllowed = false;
					this.m_lastActionTime = new double?(base.SubsystemElectricity.SubsystemTime.GameTime);
					base.SubsystemElectricity.Project.FindSubsystem<SubsystemFurnitureBlockBehavior>(true).SwitchToNextState(base.CellFaces[0].X, base.CellFaces[0].Y, base.CellFaces[0].Z, false);
				}
			}
			else
			{
				this.m_isActionAllowed = true;
			}
			return false;
		}

		// Token: 0x040011D5 RID: 4565
		public bool m_isActionAllowed;

		// Token: 0x040011D6 RID: 4566
		public double? m_lastActionTime;
	}
}
