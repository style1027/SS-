using System;
using TemplatesDatabase;

namespace Game
{
	// Token: 0x020001C9 RID: 457
	public class SubsystemElectricBlockBehavior : SubsystemBlockBehavior
	{
		// Token: 0x1700008E RID: 142
		// (get) Token: 0x06000D19 RID: 3353 RVA: 0x00081EDB File Offset: 0x000800DB
		public override int[] HandledBlocks
		{
			get
			{
				return new int[]
				{
					133,
					140,
					137,
					143,
					156,
					134,
					135,
					145,
					224,
					146,
					157,
					180,
					181,
					183,
					138,
					139,
					141,
					142,
					184,
					187,
					186,
					188,
					144,
					151,
					179,
					152,
					254,
					253,
					182,
					185,
					56,
					57,
					58,
					83,
					84,
					166,
					194,
					86,
					63,
					97,
					98,
					210,
					211,
					105,
					106,
					107,
					234,
					235,
					236,
					147,
					153,
					154,
					223,
					155,
					243,
					120,
					121,
					199,
					216,
					227,
					237
				};
			}
		}

		// Token: 0x06000D1A RID: 3354 RVA: 0x00081EEF File Offset: 0x000800EF
		public override void OnBlockGenerated(int value, int x, int y, int z, bool isLoaded)
		{
			this.m_subsystemElectricity.OnElectricElementBlockGenerated(x, y, z);
		}

		// Token: 0x06000D1B RID: 3355 RVA: 0x00081F00 File Offset: 0x00080100
		public override void OnBlockAdded(int value, int oldValue, int x, int y, int z)
		{
			this.m_subsystemElectricity.OnElectricElementBlockAdded(x, y, z);
		}

		// Token: 0x06000D1C RID: 3356 RVA: 0x00081F12 File Offset: 0x00080112
		public override void OnBlockRemoved(int value, int newValue, int x, int y, int z)
		{
			this.m_subsystemElectricity.OnElectricElementBlockRemoved(x, y, z);
		}

		// Token: 0x06000D1D RID: 3357 RVA: 0x00081F24 File Offset: 0x00080124
		public override void OnBlockModified(int value, int oldValue, int x, int y, int z)
		{
			this.m_subsystemElectricity.OnElectricElementBlockModified(x, y, z);
		}

		// Token: 0x06000D1E RID: 3358 RVA: 0x00081F36 File Offset: 0x00080136
		public override void OnChunkDiscarding(TerrainChunk chunk)
		{
			this.m_subsystemElectricity.OnChunkDiscarding(chunk);
		}

		// Token: 0x06000D1F RID: 3359 RVA: 0x00081F44 File Offset: 0x00080144
		public override void OnNeighborBlockChanged(int x, int y, int z, int neighborX, int neighborY, int neighborZ)
		{
			for (int i = 0; i < 6; i++)
			{
				ElectricElement electricElement = this.m_subsystemElectricity.GetElectricElement(x, y, z, i);
				if (electricElement != null)
				{
					electricElement.OnNeighborBlockChanged(new CellFace(x, y, z, i), neighborX, neighborY, neighborZ);
				}
			}
		}

		// Token: 0x06000D20 RID: 3360 RVA: 0x00081F88 File Offset: 0x00080188
		public override bool OnInteract(TerrainRaycastResult raycastResult, ComponentMiner componentMiner)
		{
			int x = raycastResult.CellFace.X;
			int y = raycastResult.CellFace.Y;
			int z = raycastResult.CellFace.Z;
			for (int i = 0; i < 6; i++)
			{
				ElectricElement electricElement = this.m_subsystemElectricity.GetElectricElement(x, y, z, i);
				if (electricElement != null)
				{
					return electricElement.OnInteract(raycastResult, componentMiner);
				}
			}
			return false;
		}

		// Token: 0x06000D21 RID: 3361 RVA: 0x00081FE8 File Offset: 0x000801E8
		public override void OnCollide(CellFace cellFace, float velocity, ComponentBody componentBody)
		{
			int x = cellFace.X;
			int y = cellFace.Y;
			int z = cellFace.Z;
			for (int num = 0; num < 6; num++)
			{
				ElectricElement electricElement = this.m_subsystemElectricity.GetElectricElement(x, y, z, num);
				if (electricElement != null)
				{
					electricElement.OnCollide(cellFace, velocity, componentBody);
					return;
				}
			}
		}

		// Token: 0x06000D22 RID: 3362 RVA: 0x00082038 File Offset: 0x00080238
		public override void OnHitByProjectile(CellFace cellFace, WorldItem worldItem)
		{
			int x = cellFace.X;
			int y = cellFace.Y;
			int z = cellFace.Z;
			for (int num = 0; num < 6; num++)
			{
				ElectricElement electricElement = this.m_subsystemElectricity.GetElectricElement(x, y, z, num);
				if (electricElement != null)
				{
					electricElement.OnHitByProjectile(cellFace, worldItem);
					return;
				}
			}
		}

		// Token: 0x06000D23 RID: 3363 RVA: 0x00082085 File Offset: 0x00080285
		public override void Load(ValuesDictionary valuesDictionary)
		{
			base.Load(valuesDictionary);
			this.m_subsystemElectricity = base.Project.FindSubsystem<SubsystemElectricity>(true);
		}

		// Token: 0x040007C7 RID: 1991
		public SubsystemElectricity m_subsystemElectricity;
	}
}
