using System;

namespace Game
{
	// Token: 0x020002A3 RID: 675
	public class DetonatorElectricElement : MountedElectricElement
	{
		// Token: 0x06001806 RID: 6150 RVA: 0x000E1354 File Offset: 0x000DF554
		public DetonatorElectricElement(SubsystemElectricity subsystemElectricity, CellFace cellFace) : base(subsystemElectricity, cellFace)
		{
		}

		// Token: 0x06001807 RID: 6151 RVA: 0x000E1360 File Offset: 0x000DF560
		public void Detonate()
		{
			CellFace cellFace = base.CellFaces[0];
			int value = Terrain.MakeBlockValue(147);
			base.SubsystemElectricity.Project.FindSubsystem<SubsystemExplosions>().TryExplodeBlock(cellFace.X, cellFace.Y, cellFace.Z, value, null);
		}

		// Token: 0x06001808 RID: 6152 RVA: 0x000E13B2 File Offset: 0x000DF5B2
		public override bool Simulate()
		{
			if (base.CalculateHighInputsCount() > 0)
			{
				this.Detonate();
			}
			return false;
		}

		// Token: 0x06001809 RID: 6153 RVA: 0x000E13C4 File Offset: 0x000DF5C4
		public override void OnHitByProjectile(CellFace cellFace, WorldItem worldItem)
		{
			this.Detonate();
		}
	}
}
