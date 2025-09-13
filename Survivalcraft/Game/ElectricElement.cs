using System;
using System.Collections.Generic;
using System.Text;
using Engine;

namespace Game
{
	// Token: 0x020002BA RID: 698
	public abstract class ElectricElement
	{
		// Token: 0x17000307 RID: 775
		// (get) Token: 0x06001870 RID: 6256 RVA: 0x000E4D59 File Offset: 0x000E2F59
		// (set) Token: 0x06001871 RID: 6257 RVA: 0x000E4D61 File Offset: 0x000E2F61
		public SubsystemElectricity SubsystemElectricity { get; set; }

		// Token: 0x17000308 RID: 776
		// (get) Token: 0x06001872 RID: 6258 RVA: 0x000E4D6A File Offset: 0x000E2F6A
		// (set) Token: 0x06001873 RID: 6259 RVA: 0x000E4D72 File Offset: 0x000E2F72
		public ReadOnlyList<CellFace> CellFaces { get; set; }

		// Token: 0x17000309 RID: 777
		// (get) Token: 0x06001874 RID: 6260 RVA: 0x000E4D7B File Offset: 0x000E2F7B
		// (set) Token: 0x06001875 RID: 6261 RVA: 0x000E4D83 File Offset: 0x000E2F83
		public List<ElectricConnection> Connections { get; set; }

		// Token: 0x06001876 RID: 6262 RVA: 0x000E4D8C File Offset: 0x000E2F8C
		public ElectricElement(SubsystemElectricity subsystemElectricity, IEnumerable<CellFace> cellFaces)
		{
			this.SubsystemElectricity = subsystemElectricity;
			this.CellFaces = new ReadOnlyList<CellFace>(new List<CellFace>(cellFaces));
			this.Connections = new List<ElectricConnection>();
		}

		// Token: 0x06001877 RID: 6263 RVA: 0x000E4DB8 File Offset: 0x000E2FB8
		public override int GetHashCode()
		{
			StringBuilder s = new StringBuilder();
			foreach (CellFace cell in this.CellFaces)
			{
				s.Append(cell.ToString());
			}
			return s.ToString().GetHashCode();
		}

		// Token: 0x06001878 RID: 6264 RVA: 0x000E4E2C File Offset: 0x000E302C
		public ElectricElement(SubsystemElectricity subsystemElectricity, CellFace cellFace) : this(subsystemElectricity, new List<CellFace>
		{
			cellFace
		})
		{
		}

		// Token: 0x06001879 RID: 6265 RVA: 0x000E4E41 File Offset: 0x000E3041
		public virtual float GetOutputVoltage(int face)
		{
			return 0f;
		}

		// Token: 0x0600187A RID: 6266 RVA: 0x000E4E48 File Offset: 0x000E3048
		public virtual bool Simulate()
		{
			return false;
		}

		// Token: 0x0600187B RID: 6267 RVA: 0x000E4E4B File Offset: 0x000E304B
		public virtual void OnAdded()
		{
		}

		// Token: 0x0600187C RID: 6268 RVA: 0x000E4E4D File Offset: 0x000E304D
		public virtual void OnRemoved()
		{
		}

		// Token: 0x0600187D RID: 6269 RVA: 0x000E4E4F File Offset: 0x000E304F
		public virtual void OnNeighborBlockChanged(CellFace cellFace, int neighborX, int neighborY, int neighborZ)
		{
		}

		// Token: 0x0600187E RID: 6270 RVA: 0x000E4E51 File Offset: 0x000E3051
		public virtual bool OnInteract(TerrainRaycastResult raycastResult, ComponentMiner componentMiner)
		{
			return false;
		}

		// Token: 0x0600187F RID: 6271 RVA: 0x000E4E54 File Offset: 0x000E3054
		public virtual void OnCollide(CellFace cellFace, float velocity, ComponentBody componentBody)
		{
		}

		// Token: 0x06001880 RID: 6272 RVA: 0x000E4E56 File Offset: 0x000E3056
		public virtual void OnHitByProjectile(CellFace cellFace, WorldItem worldItem)
		{
		}

		// Token: 0x06001881 RID: 6273 RVA: 0x000E4E58 File Offset: 0x000E3058
		public virtual void OnConnectionsChanged()
		{
		}

		// Token: 0x06001882 RID: 6274 RVA: 0x000E4E5A File Offset: 0x000E305A
		public static bool IsSignalHigh(float voltage)
		{
			return voltage >= 0.5f;
		}

		// Token: 0x06001883 RID: 6275 RVA: 0x000E4E68 File Offset: 0x000E3068
		public int CalculateHighInputsCount()
		{
			int num = 0;
			foreach (ElectricConnection connection in this.Connections)
			{
				if (connection.ConnectorType != ElectricConnectorType.Output && connection.NeighborConnectorType != ElectricConnectorType.Input && ElectricElement.IsSignalHigh(connection.NeighborElectricElement.GetOutputVoltage(connection.NeighborConnectorFace)))
				{
					num++;
				}
			}
			return num;
		}
	}
}
