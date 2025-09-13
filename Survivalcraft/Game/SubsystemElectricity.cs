using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using Engine;
using Game.NetWork;
using Game.NetWork.Packages;
using GameEntitySystem;
using TemplatesDatabase;

namespace Game
{
	// Token: 0x020001CA RID: 458
	public class SubsystemElectricity : Subsystem, IUpdateable
	{
		// Token: 0x1700008F RID: 143
		// (get) Token: 0x06000D25 RID: 3365 RVA: 0x000820A8 File Offset: 0x000802A8
		// (set) Token: 0x06000D26 RID: 3366 RVA: 0x000820B0 File Offset: 0x000802B0
		public SubsystemTime SubsystemTime { get; private set; }

		// Token: 0x17000090 RID: 144
		// (get) Token: 0x06000D27 RID: 3367 RVA: 0x000820B9 File Offset: 0x000802B9
		// (set) Token: 0x06000D28 RID: 3368 RVA: 0x000820C1 File Offset: 0x000802C1
		public SubsystemTerrain SubsystemTerrain { get; private set; }

		// Token: 0x17000091 RID: 145
		// (get) Token: 0x06000D29 RID: 3369 RVA: 0x000820CA File Offset: 0x000802CA
		// (set) Token: 0x06000D2A RID: 3370 RVA: 0x000820D2 File Offset: 0x000802D2
		public SubsystemAudio SubsystemAudio { get; private set; }

		// Token: 0x17000092 RID: 146
		// (get) Token: 0x06000D2B RID: 3371 RVA: 0x000820DB File Offset: 0x000802DB
		// (set) Token: 0x06000D2C RID: 3372 RVA: 0x000820E3 File Offset: 0x000802E3
		public int FrameStartCircuitStep { get; private set; }

		// Token: 0x17000093 RID: 147
		// (get) Token: 0x06000D2D RID: 3373 RVA: 0x000820EC File Offset: 0x000802EC
		// (set) Token: 0x06000D2E RID: 3374 RVA: 0x000820F4 File Offset: 0x000802F4
		public int CircuitStep { get; private set; }

		// Token: 0x17000094 RID: 148
		// (get) Token: 0x06000D2F RID: 3375 RVA: 0x000820FD File Offset: 0x000802FD
		public UpdateOrder UpdateOrder
		{
			get
			{
				return UpdateOrder.Default;
			}
		}

		// Token: 0x06000D30 RID: 3376 RVA: 0x00082100 File Offset: 0x00080300
		public void OnElectricElementBlockGenerated(int x, int y, int z)
		{
			this.m_pointsToUpdate[new Point3(x, y, z)] = false;
		}

		// Token: 0x06000D31 RID: 3377 RVA: 0x00082116 File Offset: 0x00080316
		public void OnElectricElementBlockAdded(int x, int y, int z)
		{
			this.m_pointsToUpdate[new Point3(x, y, z)] = true;
		}

		// Token: 0x06000D32 RID: 3378 RVA: 0x0008212C File Offset: 0x0008032C
		public void OnElectricElementBlockRemoved(int x, int y, int z)
		{
			this.m_pointsToUpdate[new Point3(x, y, z)] = true;
		}

		// Token: 0x06000D33 RID: 3379 RVA: 0x00082142 File Offset: 0x00080342
		public void OnElectricElementBlockModified(int x, int y, int z)
		{
			this.m_pointsToUpdate[new Point3(x, y, z)] = true;
		}

		// Token: 0x06000D34 RID: 3380 RVA: 0x00082158 File Offset: 0x00080358
		public void OnChunkDiscarding(TerrainChunk chunk)
		{
			foreach (CellFace key in this.m_electricElementsByCellFace.Keys)
			{
				if (key.X >= chunk.Origin.X && key.X < chunk.Origin.X + 16 && key.Z >= chunk.Origin.Y && key.Z < chunk.Origin.Y + 16)
				{
					this.m_pointsToUpdate[new Point3(key.X, key.Y, key.Z)] = false;
				}
			}
		}

		// Token: 0x06000D35 RID: 3381 RVA: 0x00082224 File Offset: 0x00080424
		public static ElectricConnectorDirection? GetConnectorDirection(int mountingFace, int rotation, int connectorFace)
		{
			ElectricConnectorDirection? result = SubsystemElectricity.m_connectorDirectionsTable[6 * mountingFace + connectorFace];
			if (result == null)
			{
				return null;
			}
			if (result.Value < ElectricConnectorDirection.In)
			{
				return new ElectricConnectorDirection?((result.Value + rotation) % ElectricConnectorDirection.In);
			}
			return result;
		}

		// Token: 0x06000D36 RID: 3382 RVA: 0x00082270 File Offset: 0x00080470
		public static int GetConnectorFace(int mountingFace, ElectricConnectorDirection connectionDirection)
		{
			return SubsystemElectricity.m_connectorFacesTable[(int)(5 * mountingFace + connectionDirection)];
		}

		// Token: 0x06000D37 RID: 3383 RVA: 0x00082280 File Offset: 0x00080480
		public void GetAllConnectedNeighbors(int x, int y, int z, int mountingFace, DynamicArray<ElectricConnectionPath> list)
		{
			int cellValue = this.SubsystemTerrain.Terrain.GetCellValue(x, y, z);
			IElectricElementBlock electricElementBlock = BlocksManager.Blocks[Terrain.ExtractContents(cellValue)] as IElectricElementBlock;
			if (electricElementBlock == null)
			{
				return;
			}
			for (ElectricConnectorDirection electricConnectorDirection = ElectricConnectorDirection.Top; electricConnectorDirection < (ElectricConnectorDirection)5; electricConnectorDirection++)
			{
				for (int i = 0; i < 4; i++)
				{
					ElectricConnectionPath electricConnectionPath = SubsystemElectricity.m_connectionPathsTable[(int)(20 * mountingFace + ElectricConnectorDirection.In * electricConnectorDirection + i)];
					if (electricConnectionPath == null)
					{
						break;
					}
					ElectricConnectorType? connectorType = electricElementBlock.GetConnectorType(this.SubsystemTerrain, cellValue, mountingFace, electricConnectionPath.ConnectorFace, x, y, z);
					if (connectorType == null)
					{
						break;
					}
					int x2 = x + electricConnectionPath.NeighborOffsetX;
					int y2 = y + electricConnectionPath.NeighborOffsetY;
					int z2 = z + electricConnectionPath.NeighborOffsetZ;
					int cellValue2 = this.SubsystemTerrain.Terrain.GetCellValue(x2, y2, z2);
					IElectricElementBlock electricElementBlock2 = BlocksManager.Blocks[Terrain.ExtractContents(cellValue2)] as IElectricElementBlock;
					if (electricElementBlock2 != null)
					{
						ElectricConnectorType? connectorType2 = electricElementBlock2.GetConnectorType(this.SubsystemTerrain, cellValue2, electricConnectionPath.NeighborFace, electricConnectionPath.NeighborConnectorFace, x2, y2, z2);
						if (connectorType2 != null && ((connectorType.Value != ElectricConnectorType.Input && connectorType2.Value != ElectricConnectorType.Output) || (connectorType.Value != ElectricConnectorType.Output && connectorType2.Value != ElectricConnectorType.Input)))
						{
							int connectionMask = electricElementBlock.GetConnectionMask(cellValue);
							int connectionMask2 = electricElementBlock2.GetConnectionMask(cellValue2);
							if ((connectionMask & connectionMask2) != 0)
							{
								list.Add(electricConnectionPath);
							}
						}
					}
				}
			}
		}

		// Token: 0x06000D38 RID: 3384 RVA: 0x000823E8 File Offset: 0x000805E8
		public ElectricElement GetElectricElement(int x, int y, int z, int mountingFace)
		{
			ElectricElement value;
			this.m_electricElementsByCellFace.TryGetValue(new CellFace(x, y, z, mountingFace), out value);
			return value;
		}

		// Token: 0x06000D39 RID: 3385 RVA: 0x00082410 File Offset: 0x00080610
		public void QueueElectricElementForSimulation(ElectricElement electricElement, int circuitStep)
		{
			if (circuitStep == this.CircuitStep + 1)
			{
				if (this.m_nextStepSimulateList == null && !this.m_futureSimulateLists.TryGetValue(this.CircuitStep + 1, out this.m_nextStepSimulateList))
				{
					this.m_nextStepSimulateList = this.GetListFromCache();
					this.m_futureSimulateLists.Add(this.CircuitStep + 1, this.m_nextStepSimulateList);
				}
				this.m_nextStepSimulateList[electricElement] = true;
				return;
			}
			if (circuitStep > this.CircuitStep + 1)
			{
				Dictionary<ElectricElement, bool> value;
				if (!this.m_futureSimulateLists.TryGetValue(circuitStep, out value))
				{
					value = this.GetListFromCache();
					this.m_futureSimulateLists.Add(circuitStep, value);
				}
				value[electricElement] = true;
			}
		}

		// Token: 0x06000D3A RID: 3386 RVA: 0x000824B8 File Offset: 0x000806B8
		public void QueueElectricElementConnectionsForSimulation(ElectricElement electricElement, int circuitStep)
		{
			foreach (ElectricConnection connection in electricElement.Connections)
			{
				if (connection.ConnectorType != ElectricConnectorType.Input && connection.NeighborConnectorType != ElectricConnectorType.Output)
				{
					this.QueueElectricElementForSimulation(connection.NeighborElectricElement, circuitStep);
				}
			}
		}

		// Token: 0x06000D3B RID: 3387 RVA: 0x00082524 File Offset: 0x00080724
		public float? ReadPersistentVoltage(Point3 point)
		{
			float value;
			if (this.m_persistentElementsVoltages.TryGetValue(point, out value))
			{
				return new float?(value);
			}
			return null;
		}

		// Token: 0x06000D3C RID: 3388 RVA: 0x00082551 File Offset: 0x00080751
		public void WritePersistentVoltage(Point3 point, float voltage)
		{
			if (CommonLib.WorkType != WorkType.Client)
			{
				this.m_persistentElementsVoltages[point] = voltage;
			}
		}

		// Token: 0x06000D3D RID: 3389 RVA: 0x00082568 File Offset: 0x00080768
		public void Update(float dt)
		{
			if (CommonLib.WorkType != WorkType.Client)
			{
				this.FrameStartCircuitStep = this.CircuitStep;
				SubsystemElectricity.SimulatedElectricElements = 0;
				this.m_remainingSimulationTime = MathUtils.Min(this.m_remainingSimulationTime + dt, 0.1f);
				bool sendFlag = Time.PeriodicEvent(0.05, 0.0);
				if (sendFlag)
				{
					SubsystemElectricity.NetSimulate netSimulate = new SubsystemElectricity.NetSimulate();
					netSimulate.StartStep = this.CircuitStep;
					foreach (KeyValuePair<Point3, float> c in this.m_persistentElementsVoltages)
					{
						netSimulate.SaveData.Add(c.Key, c.Value);
					}
					this.list.Add(netSimulate);
					CommonLib.Net.QueuePackage(new SubsystemElectricityPackage(this.list));
					this.list.Clear();
				}
				while (this.m_remainingSimulationTime >= 0.01f)
				{
					this.UpdateElectricElements();
					int circuitStep = this.CircuitStep + 1;
					this.CircuitStep = circuitStep;
					this.m_remainingSimulationTime -= 0.01f;
					this.m_nextStepSimulateList = null;
					Dictionary<ElectricElement, bool> value;
					if (this.m_futureSimulateLists.TryGetValue(this.CircuitStep, out value))
					{
						this.m_futureSimulateLists.Remove(this.CircuitStep);
						SubsystemElectricity.SimulatedElectricElements += value.Count;
						foreach (ElectricElement key in value.Keys)
						{
							if (this.m_electricElements.ContainsKey(key))
							{
								this.SimulateElectricElement(key);
							}
						}
						this.ReturnListToCache(value);
					}
				}
				return;
			}
			this.m_remainingSimulationTime = MathUtils.Min(this.m_remainingSimulationTime + dt, 0.1f);
			this.FrameStartCircuitStep = this.CircuitStep;
			while (this.m_remainingSimulationTime >= 0.01f)
			{
				this.UpdateElectricElements();
				this.m_nextStepSimulateList = null;
				if (this.list.Count > 0 && this.CircuitStep <= this.list[0].StartStep)
				{
					if (this.list[0].StartStep == this.CircuitStep)
					{
						foreach (KeyValuePair<Point3, float> iu in this.list[0].SaveData)
						{
							Point3 point = iu.Key;
							this.m_persistentElementsVoltages[point] = iu.Value;
						}
						this.list.RemoveAt(0);
						this.m_remainingSimulationTime -= 0.01f;
					}
					Dictionary<ElectricElement, bool> value2;
					if (this.m_futureSimulateLists.TryGetValue(this.CircuitStep, out value2))
					{
						this.m_futureSimulateLists.Remove(this.CircuitStep);
						SubsystemElectricity.SimulatedElectricElements += value2.Count;
						foreach (ElectricElement key2 in value2.Keys)
						{
							if (this.m_electricElements.ContainsKey(key2))
							{
								this.SimulateElectricElement(key2);
							}
						}
						this.ReturnListToCache(value2);
					}
					int circuitStep = this.CircuitStep + 1;
					this.CircuitStep = circuitStep;
				}
				else
				{
					this.m_remainingSimulationTime -= 0.01f;
				}
			}
			this.list.Clear();
		}

		// Token: 0x06000D3E RID: 3390 RVA: 0x00082914 File Offset: 0x00080B14
		public override void Load(ValuesDictionary valuesDictionary)
		{
			this.SubsystemTerrain = base.Project.FindSubsystem<SubsystemTerrain>(true);
			this.SubsystemTime = base.Project.FindSubsystem<SubsystemTime>(true);
			this.SubsystemAudio = base.Project.FindSubsystem<SubsystemAudio>(true);
			this.CircuitStep = valuesDictionary.GetValue<int>("Step", 0);
			string[] array = valuesDictionary.GetValue<string>("VoltagesByCell").Split(new char[]
			{
				';'
			}, StringSplitOptions.RemoveEmptyEntries);
			for (int num = 0; num < array.Length; num++)
			{
				string[] array2 = array[num].Split(new char[]
				{
					','
				});
				if (array2.Length != 4)
				{
					throw new InvalidOperationException("Invalid number of tokens.");
				}
				int x = int.Parse(array2[0], CultureInfo.InvariantCulture);
				int y = int.Parse(array2[1], CultureInfo.InvariantCulture);
				int z = int.Parse(array2[2], CultureInfo.InvariantCulture);
				float value = float.Parse(array2[3], CultureInfo.InvariantCulture);
				this.m_persistentElementsVoltages[new Point3(x, y, z)] = value;
			}
		}

		// Token: 0x06000D3F RID: 3391 RVA: 0x00082A0C File Offset: 0x00080C0C
		public override void Save(ValuesDictionary valuesDictionary)
		{
			int num = 0;
			StringBuilder stringBuilder = new StringBuilder();
			foreach (KeyValuePair<Point3, float> persistentElementsVoltage in this.m_persistentElementsVoltages)
			{
				if (num > 500)
				{
					break;
				}
				StringBuilder stringBuilder2 = stringBuilder;
				Point3 key = persistentElementsVoltage.Key;
				stringBuilder2.Append(key.X.ToString(CultureInfo.InvariantCulture));
				stringBuilder.Append(',');
				StringBuilder stringBuilder3 = stringBuilder;
				key = persistentElementsVoltage.Key;
				stringBuilder3.Append(key.Y.ToString(CultureInfo.InvariantCulture));
				stringBuilder.Append(',');
				StringBuilder stringBuilder4 = stringBuilder;
				key = persistentElementsVoltage.Key;
				stringBuilder4.Append(key.Z.ToString(CultureInfo.InvariantCulture));
				stringBuilder.Append(',');
				stringBuilder.Append(persistentElementsVoltage.Value.ToString(CultureInfo.InvariantCulture));
				stringBuilder.Append(';');
				num++;
			}
			valuesDictionary.SetValue<string>("VoltagesByCell", stringBuilder.ToString());
			valuesDictionary.SetValue<int>("Step", this.CircuitStep);
		}

		// Token: 0x06000D40 RID: 3392 RVA: 0x00082B3C File Offset: 0x00080D3C
		private static ElectricConnectionPath GetConnectionPath(int mountingFace, ElectricConnectorDirection localConnector, int neighborIndex)
		{
			return SubsystemElectricity.m_connectionPathsTable[(int)(16 * mountingFace + ElectricConnectorDirection.In * localConnector + neighborIndex)];
		}

		// Token: 0x06000D41 RID: 3393 RVA: 0x00082B4E File Offset: 0x00080D4E
		private void SimulateElectricElement(ElectricElement electricElement)
		{
			if (electricElement.Simulate())
			{
				this.QueueElectricElementConnectionsForSimulation(electricElement, this.CircuitStep + 1);
			}
		}

		// Token: 0x06000D42 RID: 3394 RVA: 0x00082B68 File Offset: 0x00080D68
		private void AddElectricElement(ElectricElement electricElement)
		{
			this.m_electricElements.Add(electricElement, true);
			foreach (CellFace cellFace2 in electricElement.CellFaces)
			{
				this.m_electricElementsByCellFace.Add(cellFace2, electricElement);
				this.m_tmpConnectionPaths.Clear();
				this.GetAllConnectedNeighbors(cellFace2.X, cellFace2.Y, cellFace2.Z, cellFace2.Face, this.m_tmpConnectionPaths);
				foreach (ElectricConnectionPath tmpConnectionPath in this.m_tmpConnectionPaths)
				{
					CellFace cellFace3 = new CellFace(cellFace2.X + tmpConnectionPath.NeighborOffsetX, cellFace2.Y + tmpConnectionPath.NeighborOffsetY, cellFace2.Z + tmpConnectionPath.NeighborOffsetZ, tmpConnectionPath.NeighborFace);
					ElectricElement value;
					if (this.m_electricElementsByCellFace.TryGetValue(cellFace3, out value) && value != electricElement)
					{
						int cellValue = this.SubsystemTerrain.Terrain.GetCellValue(cellFace2.X, cellFace2.Y, cellFace2.Z);
						int num = Terrain.ExtractContents(cellValue);
						ElectricConnectorType value2 = ((IElectricElementBlock)BlocksManager.Blocks[num]).GetConnectorType(this.SubsystemTerrain, cellValue, cellFace2.Face, tmpConnectionPath.ConnectorFace, cellFace2.X, cellFace2.Y, cellFace2.Z).Value;
						int cellValue2 = this.SubsystemTerrain.Terrain.GetCellValue(cellFace3.X, cellFace3.Y, cellFace3.Z);
						int num2 = Terrain.ExtractContents(cellValue2);
						ElectricConnectorType value3 = ((IElectricElementBlock)BlocksManager.Blocks[num2]).GetConnectorType(this.SubsystemTerrain, cellValue2, cellFace3.Face, tmpConnectionPath.NeighborConnectorFace, cellFace3.X, cellFace3.Y, cellFace3.Z).Value;
						electricElement.Connections.Add(new ElectricConnection
						{
							CellFace = cellFace2,
							ConnectorFace = tmpConnectionPath.ConnectorFace,
							ConnectorType = value2,
							NeighborElectricElement = value,
							NeighborCellFace = cellFace3,
							NeighborConnectorFace = tmpConnectionPath.NeighborConnectorFace,
							NeighborConnectorType = value3
						});
						value.Connections.Add(new ElectricConnection
						{
							CellFace = cellFace3,
							ConnectorFace = tmpConnectionPath.NeighborConnectorFace,
							ConnectorType = value3,
							NeighborElectricElement = electricElement,
							NeighborCellFace = cellFace2,
							NeighborConnectorFace = tmpConnectionPath.ConnectorFace,
							NeighborConnectorType = value2
						});
					}
				}
			}
			this.QueueElectricElementForSimulation(electricElement, this.CircuitStep + 1);
			this.QueueElectricElementConnectionsForSimulation(electricElement, this.CircuitStep + 2);
			electricElement.OnAdded();
		}

		// Token: 0x06000D43 RID: 3395 RVA: 0x00082E64 File Offset: 0x00081064
		private void RemoveElectricElement(ElectricElement electricElement)
		{
			electricElement.OnRemoved();
			this.QueueElectricElementConnectionsForSimulation(electricElement, this.CircuitStep + 1);
			this.m_electricElements.Remove(electricElement);
			foreach (CellFace cellFace in electricElement.CellFaces)
			{
				this.m_electricElementsByCellFace.Remove(cellFace);
			}
			Func<ElectricConnection, bool> <>9__0;
			foreach (ElectricConnection connection in electricElement.Connections)
			{
				IEnumerable<ElectricConnection> connections = connection.NeighborElectricElement.Connections;
				Func<ElectricConnection, bool> predicate;
				if ((predicate = <>9__0) == null)
				{
					predicate = (<>9__0 = ((ElectricConnection c) => c.NeighborElectricElement == electricElement));
				}
				int num = connections.FirstIndex(predicate);
				if (num >= 0)
				{
					connection.NeighborElectricElement.Connections.RemoveAt(num);
				}
			}
		}

		// Token: 0x06000D44 RID: 3396 RVA: 0x00082F94 File Offset: 0x00081194
		private void UpdateElectricElements()
		{
			foreach (KeyValuePair<Point3, bool> item in this.m_pointsToUpdate)
			{
				Point3 key = item.Key;
				int cellValue = this.SubsystemTerrain.Terrain.GetCellValue(key.X, key.Y, key.Z);
				for (int i = 0; i < 6; i++)
				{
					ElectricElement electricElement = this.GetElectricElement(key.X, key.Y, key.Z, i);
					if (electricElement != null)
					{
						if (electricElement is WireDomainElectricElement)
						{
							this.m_wiresToUpdate[key] = true;
						}
						else
						{
							this.m_electricElementsToRemove[electricElement] = true;
						}
					}
				}
				if (item.Value)
				{
					this.m_persistentElementsVoltages.Remove(key);
				}
				int num = Terrain.ExtractContents(cellValue);
				if (BlocksManager.Blocks[num] is IElectricWireElementBlock)
				{
					this.m_wiresToUpdate[key] = true;
				}
				else
				{
					IElectricElementBlock electricElementBlock = BlocksManager.Blocks[num] as IElectricElementBlock;
					if (electricElementBlock != null)
					{
						ElectricElement electricElement2 = electricElementBlock.CreateElectricElement(this, cellValue, key.X, key.Y, key.Z);
						if (electricElement2 != null)
						{
							this.m_electricElementsToAdd[key] = electricElement2;
						}
					}
				}
			}
			this.RemoveWireDomains();
			foreach (KeyValuePair<ElectricElement, bool> item2 in this.m_electricElementsToRemove)
			{
				this.RemoveElectricElement(item2.Key);
			}
			this.AddWireDomains();
			foreach (ElectricElement value in this.m_electricElementsToAdd.Values)
			{
				this.AddElectricElement(value);
			}
			this.m_pointsToUpdate.Clear();
			this.m_wiresToUpdate.Clear();
			this.m_electricElementsToAdd.Clear();
			this.m_electricElementsToRemove.Clear();
		}

		// Token: 0x06000D45 RID: 3397 RVA: 0x000831D8 File Offset: 0x000813D8
		private void AddWireDomains()
		{
			this.m_tmpVisited.Clear();
			foreach (Point3 key in this.m_wiresToUpdate.Keys)
			{
				for (int i = key.X - 1; i <= key.X + 1; i++)
				{
					for (int j = key.Y - 1; j <= key.Y + 1; j++)
					{
						for (int k = key.Z - 1; k <= key.Z + 1; k++)
						{
							for (int l = 0; l < 6; l++)
							{
								this.m_tmpResult.Clear();
								this.ScanWireDomain(new CellFace(i, j, k, l), this.m_tmpVisited, this.m_tmpResult);
								if (this.m_tmpResult.Count > 0)
								{
									WireDomainElectricElement electricElement = new WireDomainElectricElement(this, this.m_tmpResult.Keys);
									this.AddElectricElement(electricElement);
								}
							}
						}
					}
				}
			}
		}

		// Token: 0x06000D46 RID: 3398 RVA: 0x000832FC File Offset: 0x000814FC
		private void RemoveWireDomains()
		{
			foreach (Point3 key in this.m_wiresToUpdate.Keys)
			{
				for (int i = key.X - 1; i <= key.X + 1; i++)
				{
					for (int j = key.Y - 1; j <= key.Y + 1; j++)
					{
						for (int k = key.Z - 1; k <= key.Z + 1; k++)
						{
							for (int l = 0; l < 6; l++)
							{
								ElectricElement value;
								if (this.m_electricElementsByCellFace.TryGetValue(new CellFace(i, j, k, l), out value) && value is WireDomainElectricElement)
								{
									this.RemoveElectricElement(value);
								}
							}
						}
					}
				}
			}
		}

		// Token: 0x06000D47 RID: 3399 RVA: 0x000833E4 File Offset: 0x000815E4
		private void ScanWireDomain(CellFace startCellFace, Dictionary<CellFace, bool> visited, Dictionary<CellFace, bool> result)
		{
			DynamicArray<CellFace> dynamicArray = new DynamicArray<CellFace>();
			dynamicArray.Add(startCellFace);
			while (dynamicArray.Count > 0)
			{
				CellFace[] array = dynamicArray.Array;
				DynamicArray<CellFace> dynamicArray2 = dynamicArray;
				int num2 = dynamicArray2.Count - 1;
				dynamicArray2.Count = num2;
				CellFace key = array[num2];
				if (!visited.ContainsKey(key))
				{
					TerrainChunk chunkAtCell = this.SubsystemTerrain.Terrain.GetChunkAtCell(key.X, key.Z);
					if (chunkAtCell != null && chunkAtCell.AreBehaviorsNotified)
					{
						int cellValue = this.SubsystemTerrain.Terrain.GetCellValue(key.X, key.Y, key.Z);
						int num = Terrain.ExtractContents(cellValue);
						IElectricWireElementBlock electricWireElementBlock = BlocksManager.Blocks[num] as IElectricWireElementBlock;
						if (electricWireElementBlock != null)
						{
							int connectedWireFacesMask = electricWireElementBlock.GetConnectedWireFacesMask(cellValue, key.Face);
							if (connectedWireFacesMask != 0)
							{
								for (int i = 0; i < 6; i++)
								{
									if ((connectedWireFacesMask & 1 << i) != 0)
									{
										CellFace key2 = new CellFace(key.X, key.Y, key.Z, i);
										visited.Add(key2, true);
										result.Add(key2, true);
										this.m_tmpConnectionPaths.Clear();
										this.GetAllConnectedNeighbors(key2.X, key2.Y, key2.Z, key2.Face, this.m_tmpConnectionPaths);
										foreach (ElectricConnectionPath tmpConnectionPath in this.m_tmpConnectionPaths)
										{
											int x = key2.X + tmpConnectionPath.NeighborOffsetX;
											int y = key2.Y + tmpConnectionPath.NeighborOffsetY;
											int z = key2.Z + tmpConnectionPath.NeighborOffsetZ;
											dynamicArray.Add(new CellFace(x, y, z, tmpConnectionPath.NeighborFace));
										}
									}
								}
							}
						}
					}
				}
			}
		}

		// Token: 0x06000D48 RID: 3400 RVA: 0x000835D4 File Offset: 0x000817D4
		private Dictionary<ElectricElement, bool> GetListFromCache()
		{
			if (this.m_listsCache.Count > 0)
			{
				Dictionary<ElectricElement, bool> result = this.m_listsCache[this.m_listsCache.Count - 1];
				this.m_listsCache.RemoveAt(this.m_listsCache.Count - 1);
				return result;
			}
			return new Dictionary<ElectricElement, bool>();
		}

		// Token: 0x06000D49 RID: 3401 RVA: 0x00083627 File Offset: 0x00081827
		private void ReturnListToCache(Dictionary<ElectricElement, bool> list)
		{
			list.Clear();
			this.m_listsCache.Add(list);
		}

		// Token: 0x06000D4A RID: 3402 RVA: 0x0008363B File Offset: 0x0008183B
		private void DebugDraw()
		{
		}

		// Token: 0x06000D4C RID: 3404 RVA: 0x000836E4 File Offset: 0x000818E4
		// Note: this type is marked as 'beforefieldinit'.
		static SubsystemElectricity()
		{
			ElectricConnectionPath[] array = new ElectricConnectionPath[120];
			array[0] = new ElectricConnectionPath(0, 1, -1, 4, 4, 0);
			array[1] = new ElectricConnectionPath(0, 1, 0, 0, 4, 5);
			array[2] = new ElectricConnectionPath(0, 1, -1, 2, 4, 5);
			array[3] = new ElectricConnectionPath(0, 0, 0, 5, 4, 2);
			array[4] = new ElectricConnectionPath(-1, 0, -1, 3, 3, 0);
			array[5] = new ElectricConnectionPath(-1, 0, 0, 0, 3, 1);
			array[6] = new ElectricConnectionPath(-1, 0, -1, 2, 3, 1);
			array[7] = new ElectricConnectionPath(0, 0, 0, 1, 3, 2);
			array[8] = new ElectricConnectionPath(0, -1, -1, 5, 5, 0);
			array[9] = new ElectricConnectionPath(0, -1, 0, 0, 5, 4);
			array[10] = new ElectricConnectionPath(0, -1, -1, 2, 5, 4);
			array[11] = new ElectricConnectionPath(0, 0, 0, 4, 5, 2);
			array[12] = new ElectricConnectionPath(1, 0, -1, 1, 1, 0);
			array[13] = new ElectricConnectionPath(1, 0, 0, 0, 1, 3);
			array[14] = new ElectricConnectionPath(1, 0, -1, 2, 1, 3);
			array[15] = new ElectricConnectionPath(0, 0, 0, 3, 1, 2);
			array[16] = new ElectricConnectionPath(0, 0, -1, 2, 2, 0);
			array[20] = new ElectricConnectionPath(-1, 1, 0, 4, 4, 1);
			array[21] = new ElectricConnectionPath(0, 1, 0, 1, 4, 5);
			array[22] = new ElectricConnectionPath(-1, 1, 0, 3, 4, 5);
			array[23] = new ElectricConnectionPath(0, 0, 0, 5, 4, 3);
			array[24] = new ElectricConnectionPath(-1, 0, 1, 0, 0, 1);
			array[25] = new ElectricConnectionPath(0, 0, 1, 1, 0, 2);
			array[26] = new ElectricConnectionPath(-1, 0, 1, 3, 0, 2);
			array[27] = new ElectricConnectionPath(0, 0, 0, 2, 0, 3);
			array[28] = new ElectricConnectionPath(-1, -1, 0, 5, 5, 1);
			array[29] = new ElectricConnectionPath(0, -1, 0, 1, 5, 4);
			array[30] = new ElectricConnectionPath(-1, -1, 0, 3, 5, 4);
			array[31] = new ElectricConnectionPath(0, 0, 0, 4, 5, 3);
			array[32] = new ElectricConnectionPath(-1, 0, -1, 2, 2, 1);
			array[33] = new ElectricConnectionPath(0, 0, -1, 1, 2, 0);
			array[34] = new ElectricConnectionPath(-1, 0, -1, 3, 2, 0);
			array[35] = new ElectricConnectionPath(0, 0, 0, 0, 2, 3);
			array[36] = new ElectricConnectionPath(-1, 0, 0, 3, 3, 1);
			array[40] = new ElectricConnectionPath(0, 1, 1, 4, 4, 2);
			array[41] = new ElectricConnectionPath(0, 1, 0, 2, 4, 5);
			array[42] = new ElectricConnectionPath(0, 1, 1, 0, 4, 5);
			array[43] = new ElectricConnectionPath(0, 0, 0, 5, 4, 0);
			array[44] = new ElectricConnectionPath(1, 0, 1, 1, 1, 2);
			array[45] = new ElectricConnectionPath(1, 0, 0, 2, 1, 3);
			array[46] = new ElectricConnectionPath(1, 0, 1, 0, 1, 3);
			array[47] = new ElectricConnectionPath(0, 0, 0, 3, 1, 0);
			array[48] = new ElectricConnectionPath(0, -1, 1, 5, 5, 2);
			array[49] = new ElectricConnectionPath(0, -1, 0, 2, 5, 4);
			array[50] = new ElectricConnectionPath(0, -1, 1, 0, 5, 4);
			array[51] = new ElectricConnectionPath(0, 0, 0, 4, 5, 0);
			array[52] = new ElectricConnectionPath(-1, 0, 1, 3, 3, 2);
			array[53] = new ElectricConnectionPath(-1, 0, 0, 2, 3, 1);
			array[54] = new ElectricConnectionPath(-1, 0, 1, 0, 3, 1);
			array[55] = new ElectricConnectionPath(0, 0, 0, 1, 3, 0);
			array[56] = new ElectricConnectionPath(0, 0, 1, 0, 0, 2);
			array[60] = new ElectricConnectionPath(1, 1, 0, 4, 4, 3);
			array[61] = new ElectricConnectionPath(0, 1, 0, 3, 4, 5);
			array[62] = new ElectricConnectionPath(1, 1, 0, 1, 4, 5);
			array[63] = new ElectricConnectionPath(0, 0, 0, 5, 4, 1);
			array[64] = new ElectricConnectionPath(1, 0, -1, 2, 2, 3);
			array[65] = new ElectricConnectionPath(0, 0, -1, 3, 2, 0);
			array[66] = new ElectricConnectionPath(1, 0, -1, 1, 2, 0);
			array[67] = new ElectricConnectionPath(0, 0, 0, 0, 2, 1);
			array[68] = new ElectricConnectionPath(1, -1, 0, 5, 5, 3);
			array[69] = new ElectricConnectionPath(0, -1, 0, 3, 5, 4);
			array[70] = new ElectricConnectionPath(1, -1, 0, 1, 5, 4);
			array[71] = new ElectricConnectionPath(0, 0, 0, 4, 5, 1);
			array[72] = new ElectricConnectionPath(1, 0, 1, 0, 0, 3);
			array[73] = new ElectricConnectionPath(0, 0, 1, 3, 0, 2);
			array[74] = new ElectricConnectionPath(1, 0, 1, 1, 0, 2);
			array[75] = new ElectricConnectionPath(0, 0, 0, 2, 0, 1);
			array[76] = new ElectricConnectionPath(1, 0, 0, 1, 1, 3);
			array[80] = new ElectricConnectionPath(0, -1, -1, 2, 2, 4);
			array[81] = new ElectricConnectionPath(0, 0, -1, 4, 2, 0);
			array[82] = new ElectricConnectionPath(0, -1, -1, 5, 2, 0);
			array[83] = new ElectricConnectionPath(0, 0, 0, 0, 2, 5);
			array[84] = new ElectricConnectionPath(-1, -1, 0, 3, 3, 4);
			array[85] = new ElectricConnectionPath(-1, 0, 0, 4, 3, 1);
			array[86] = new ElectricConnectionPath(-1, -1, 0, 5, 3, 1);
			array[87] = new ElectricConnectionPath(0, 0, 0, 1, 3, 5);
			array[88] = new ElectricConnectionPath(0, -1, 1, 0, 0, 4);
			array[89] = new ElectricConnectionPath(0, 0, 1, 4, 0, 2);
			array[90] = new ElectricConnectionPath(0, -1, 1, 5, 0, 2);
			array[91] = new ElectricConnectionPath(0, 0, 0, 2, 0, 5);
			array[92] = new ElectricConnectionPath(1, -1, 0, 1, 1, 4);
			array[93] = new ElectricConnectionPath(1, 0, 0, 4, 1, 3);
			array[94] = new ElectricConnectionPath(1, -1, 0, 5, 1, 3);
			array[95] = new ElectricConnectionPath(0, 0, 0, 3, 1, 5);
			array[96] = new ElectricConnectionPath(0, -1, 0, 5, 5, 4);
			array[100] = new ElectricConnectionPath(0, 1, -1, 2, 2, 5);
			array[101] = new ElectricConnectionPath(0, 0, -1, 5, 2, 0);
			array[102] = new ElectricConnectionPath(0, 1, -1, 4, 2, 0);
			array[103] = new ElectricConnectionPath(0, 0, 0, 0, 2, 4);
			array[104] = new ElectricConnectionPath(1, 1, 0, 1, 1, 5);
			array[105] = new ElectricConnectionPath(1, 0, 0, 5, 1, 3);
			array[106] = new ElectricConnectionPath(1, 1, 0, 4, 1, 3);
			array[107] = new ElectricConnectionPath(0, 0, 0, 3, 1, 4);
			array[108] = new ElectricConnectionPath(0, 1, 1, 0, 0, 5);
			array[109] = new ElectricConnectionPath(0, 0, 1, 5, 0, 2);
			array[110] = new ElectricConnectionPath(0, 1, 1, 4, 0, 2);
			array[111] = new ElectricConnectionPath(0, 0, 0, 2, 0, 4);
			array[112] = new ElectricConnectionPath(-1, 1, 0, 3, 3, 5);
			array[113] = new ElectricConnectionPath(-1, 0, 0, 5, 3, 1);
			array[114] = new ElectricConnectionPath(-1, 1, 0, 4, 3, 1);
			array[115] = new ElectricConnectionPath(0, 0, 0, 1, 3, 4);
			array[116] = new ElectricConnectionPath(0, 1, 0, 4, 4, 5);
			SubsystemElectricity.m_connectionPathsTable = array;
			ElectricConnectorDirection?[] array2 = new ElectricConnectorDirection?[36];
			array2[1] = new ElectricConnectorDirection?(ElectricConnectorDirection.Right);
			array2[2] = new ElectricConnectorDirection?(ElectricConnectorDirection.In);
			array2[3] = new ElectricConnectorDirection?(ElectricConnectorDirection.Left);
			array2[4] = new ElectricConnectorDirection?(ElectricConnectorDirection.Top);
			array2[5] = new ElectricConnectorDirection?(ElectricConnectorDirection.Bottom);
			array2[6] = new ElectricConnectorDirection?(ElectricConnectorDirection.Left);
			array2[8] = new ElectricConnectorDirection?(ElectricConnectorDirection.Right);
			array2[9] = new ElectricConnectorDirection?(ElectricConnectorDirection.In);
			array2[10] = new ElectricConnectorDirection?(ElectricConnectorDirection.Top);
			array2[11] = new ElectricConnectorDirection?(ElectricConnectorDirection.Bottom);
			array2[12] = new ElectricConnectorDirection?(ElectricConnectorDirection.In);
			array2[13] = new ElectricConnectorDirection?(ElectricConnectorDirection.Left);
			array2[15] = new ElectricConnectorDirection?(ElectricConnectorDirection.Right);
			array2[16] = new ElectricConnectorDirection?(ElectricConnectorDirection.Top);
			array2[17] = new ElectricConnectorDirection?(ElectricConnectorDirection.Bottom);
			array2[18] = new ElectricConnectorDirection?(ElectricConnectorDirection.Right);
			array2[19] = new ElectricConnectorDirection?(ElectricConnectorDirection.In);
			array2[20] = new ElectricConnectorDirection?(ElectricConnectorDirection.Left);
			array2[22] = new ElectricConnectorDirection?(ElectricConnectorDirection.Top);
			array2[23] = new ElectricConnectorDirection?(ElectricConnectorDirection.Bottom);
			array2[24] = new ElectricConnectorDirection?(ElectricConnectorDirection.Bottom);
			array2[25] = new ElectricConnectorDirection?(ElectricConnectorDirection.Right);
			array2[26] = new ElectricConnectorDirection?(ElectricConnectorDirection.Top);
			array2[27] = new ElectricConnectorDirection?(ElectricConnectorDirection.Left);
			array2[29] = new ElectricConnectorDirection?(ElectricConnectorDirection.In);
			array2[30] = new ElectricConnectorDirection?(ElectricConnectorDirection.Top);
			array2[31] = new ElectricConnectorDirection?(ElectricConnectorDirection.Right);
			array2[32] = new ElectricConnectorDirection?(ElectricConnectorDirection.Bottom);
			array2[33] = new ElectricConnectorDirection?(ElectricConnectorDirection.Left);
			array2[34] = new ElectricConnectorDirection?(ElectricConnectorDirection.In);
			SubsystemElectricity.m_connectorDirectionsTable = array2;
			SubsystemElectricity.m_connectorFacesTable = new int[]
			{
				4,
				3,
				5,
				1,
				2,
				4,
				0,
				5,
				2,
				3,
				4,
				1,
				5,
				3,
				0,
				4,
				2,
				5,
				0,
				1,
				2,
				1,
				0,
				3,
				5,
				0,
				1,
				2,
				3,
				4
			};
			SubsystemElectricity.DebugDrawElectrics = false;
		}

		// Token: 0x040007C8 RID: 1992
		private static ElectricConnectionPath[] m_connectionPathsTable;

		// Token: 0x040007C9 RID: 1993
		private static ElectricConnectorDirection?[] m_connectorDirectionsTable;

		// Token: 0x040007CA RID: 1994
		private static int[] m_connectorFacesTable;

		// Token: 0x040007CB RID: 1995
		private float m_remainingSimulationTime;

		// Token: 0x040007CC RID: 1996
		private Dictionary<Point3, float> m_persistentElementsVoltages = new Dictionary<Point3, float>();

		// Token: 0x040007CD RID: 1997
		private Dictionary<ElectricElement, bool> m_electricElements = new Dictionary<ElectricElement, bool>();

		// Token: 0x040007CE RID: 1998
		private Dictionary<CellFace, ElectricElement> m_electricElementsByCellFace = new Dictionary<CellFace, ElectricElement>();

		// Token: 0x040007CF RID: 1999
		private Dictionary<Point3, bool> m_pointsToUpdate = new Dictionary<Point3, bool>();

		// Token: 0x040007D0 RID: 2000
		private Dictionary<Point3, ElectricElement> m_electricElementsToAdd = new Dictionary<Point3, ElectricElement>();

		// Token: 0x040007D1 RID: 2001
		private Dictionary<ElectricElement, bool> m_electricElementsToRemove = new Dictionary<ElectricElement, bool>();

		// Token: 0x040007D2 RID: 2002
		private Dictionary<Point3, bool> m_wiresToUpdate = new Dictionary<Point3, bool>();

		// Token: 0x040007D3 RID: 2003
		private List<Dictionary<ElectricElement, bool>> m_listsCache = new List<Dictionary<ElectricElement, bool>>();

		// Token: 0x040007D4 RID: 2004
		private Dictionary<int, Dictionary<ElectricElement, bool>> m_futureSimulateLists = new Dictionary<int, Dictionary<ElectricElement, bool>>();

		// Token: 0x040007D5 RID: 2005
		private Dictionary<ElectricElement, bool> m_nextStepSimulateList;

		// Token: 0x040007D6 RID: 2006
		private DynamicArray<ElectricConnectionPath> m_tmpConnectionPaths = new DynamicArray<ElectricConnectionPath>();

		// Token: 0x040007D7 RID: 2007
		private Dictionary<CellFace, bool> m_tmpVisited = new Dictionary<CellFace, bool>();

		// Token: 0x040007D8 RID: 2008
		private Dictionary<CellFace, bool> m_tmpResult = new Dictionary<CellFace, bool>();

		// Token: 0x040007D9 RID: 2009
		public static bool DebugDrawElectrics;

		// Token: 0x040007DA RID: 2010
		public static int SimulatedElectricElements;

		// Token: 0x040007DB RID: 2011
		public const float CircuitStepDuration = 0.01f;

		// Token: 0x040007DC RID: 2012
		public List<SubsystemElectricity.NetSimulate> list = new List<SubsystemElectricity.NetSimulate>();

		// Token: 0x020005C6 RID: 1478
		public class NetSimulate
		{
			// Token: 0x04001F60 RID: 8032
			public int StartStep;

			// Token: 0x04001F61 RID: 8033
			public Dictionary<Point3, float> SaveData = new Dictionary<Point3, float>();
		}
	}
}
