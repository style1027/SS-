using System;
using Engine;

namespace Game
{
	// Token: 0x0200033E RID: 830
	public abstract class RotateableElectricElement : MountedElectricElement
	{
		// Token: 0x1700038D RID: 909
		// (get) Token: 0x06001B60 RID: 7008 RVA: 0x000FC230 File Offset: 0x000FA430
		// (set) Token: 0x06001B61 RID: 7009 RVA: 0x000FC280 File Offset: 0x000FA480
		public int Rotation
		{
			get
			{
				CellFace cellFace = base.CellFaces[0];
				return RotateableMountedElectricElementBlock.GetRotation(Terrain.ExtractData(base.SubsystemElectricity.SubsystemTerrain.Terrain.GetCellValue(cellFace.X, cellFace.Y, cellFace.Z)));
			}
			set
			{
				CellFace cellFace = base.CellFaces[0];
				int cellValue = base.SubsystemElectricity.SubsystemTerrain.Terrain.GetCellValue(cellFace.X, cellFace.Y, cellFace.Z);
				int value2 = Terrain.ReplaceData(cellValue, RotateableMountedElectricElementBlock.SetRotation(Terrain.ExtractData(cellValue), value % 4));
				base.SubsystemElectricity.SubsystemTerrain.ChangeCell(cellFace.X, cellFace.Y, cellFace.Z, value2, true, null);
				base.SubsystemElectricity.SubsystemAudio.PlaySound("Audio/Click", 1f, 0f, new Vector3((float)cellFace.X, (float)cellFace.Y, (float)cellFace.Z), 2f, true);
			}
		}

		// Token: 0x06001B62 RID: 7010 RVA: 0x000FC33E File Offset: 0x000FA53E
		public RotateableElectricElement(SubsystemElectricity subsystemElectricity, CellFace cellFace) : base(subsystemElectricity, cellFace)
		{
		}

		// Token: 0x06001B63 RID: 7011 RVA: 0x000FC348 File Offset: 0x000FA548
		public override bool OnInteract(TerrainRaycastResult raycastResult, ComponentMiner componentMiner)
		{
			int rotation = this.Rotation + 1;
			this.Rotation = rotation;
			return true;
		}
	}
}
