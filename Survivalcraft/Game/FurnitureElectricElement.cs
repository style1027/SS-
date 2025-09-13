using System;
using System.Collections.Generic;
using Engine;

namespace Game
{
	// Token: 0x020002D1 RID: 721
	public abstract class FurnitureElectricElement : ElectricElement
	{
		// Token: 0x0600190D RID: 6413 RVA: 0x000EA785 File Offset: 0x000E8985
		public FurnitureElectricElement(SubsystemElectricity subsystemElectricity, Point3 point) : base(subsystemElectricity, FurnitureElectricElement.GetMountingCellFaces(subsystemElectricity, point))
		{
		}

		// Token: 0x0600190E RID: 6414 RVA: 0x000EA795 File Offset: 0x000E8995
		public static IEnumerable<CellFace> GetMountingCellFaces(SubsystemElectricity subsystemElectricity, Point3 point)
		{
			FurnitureElectricElement.<GetMountingCellFaces>d__1 <GetMountingCellFaces>d__ = new FurnitureElectricElement.<GetMountingCellFaces>d__1(-2);
			<GetMountingCellFaces>d__.<>3__subsystemElectricity = subsystemElectricity;
			<GetMountingCellFaces>d__.<>3__point = point;
			return <GetMountingCellFaces>d__;
		}
	}
}
