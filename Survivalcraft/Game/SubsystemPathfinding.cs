using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Engine;
using GameEntitySystem;
using TemplatesDatabase;

namespace Game
{
	// Token: 0x020001EC RID: 492
	public class SubsystemPathfinding : Subsystem
	{
		// Token: 0x06000EAD RID: 3757 RVA: 0x00091580 File Offset: 0x0008F780
		public void QueuePathSearch(Vector3 start, Vector3 end, float minDistance, Vector3 boxSize, bool ignoreDoors, int maxPositionsToCheck, PathfindingResult result)
		{
			Queue<SubsystemPathfinding.Request> requests = this.m_requests;
			lock (requests)
			{
				if (this.m_requests.Count < 10)
				{
					result.IsCompleted = false;
					result.IsInProgress = true;
					this.m_requests.Enqueue(new SubsystemPathfinding.Request
					{
						Start = start,
						End = end,
						MinDistance = minDistance,
						BoxSize = boxSize,
						IgnoreDoors = ignoreDoors,
						MaxPositionsToCheck = maxPositionsToCheck,
						PathfindingResult = result
					});
					Monitor.Pulse(this.m_requests);
				}
				else
				{
					result.IsCompleted = true;
					result.IsInProgress = false;
					result.Path.Clear();
					result.PathCost = 0f;
					result.PositionsChecked = 0;
				}
			}
		}

		// Token: 0x06000EAE RID: 3758 RVA: 0x00091660 File Offset: 0x0008F860
		public override void Load(ValuesDictionary valuesDictionary)
		{
			this.m_subsystemTerrain = base.Project.FindSubsystem<SubsystemTerrain>(true);
			SubsystemPathfinding.World world = new SubsystemPathfinding.World
			{
				SubsystemTerrain = base.Project.FindSubsystem<SubsystemTerrain>(true)
			};
			this.m_astar.OpenStorage = new SubsystemPathfinding.Storage();
			this.m_astar.ClosedStorage = new SubsystemPathfinding.Storage();
			this.m_astar.World = world;
			Task.Run(new Action(this.ThreadFunction));
		}

		// Token: 0x06000EAF RID: 3759 RVA: 0x000916D8 File Offset: 0x0008F8D8
		public override void Dispose()
		{
			Queue<SubsystemPathfinding.Request> requests = this.m_requests;
			lock (requests)
			{
				this.m_requests.Clear();
				this.m_requests.Enqueue(null);
				Monitor.Pulse(this.m_requests);
			}
		}

		// Token: 0x06000EB0 RID: 3760 RVA: 0x00091734 File Offset: 0x0008F934
		public void ThreadFunction()
		{
			for (;;)
			{
				Queue<SubsystemPathfinding.Request> requests = this.m_requests;
				SubsystemPathfinding.Request request;
				lock (requests)
				{
					while (this.m_requests.Count == 0)
					{
						Monitor.Wait(this.m_requests);
					}
					request = this.m_requests.Dequeue();
				}
				if (request == null)
				{
					break;
				}
				this.ProcessRequest(request);
				Task.Delay(250).Wait();
			}
		}

		// Token: 0x06000EB1 RID: 3761 RVA: 0x000917B0 File Offset: 0x0008F9B0
		public void ProcessRequest(SubsystemPathfinding.Request request)
		{
			((SubsystemPathfinding.World)this.m_astar.World).Request = request;
			this.m_astar.Path = request.PathfindingResult.Path;
			double realTime = Time.RealTime;
			this.m_astar.FindPath(request.Start, request.End, request.MinDistance, request.MaxPositionsToCheck);
			double realTime2 = Time.RealTime;
			this.SmoothPath(this.m_astar.Path, request.BoxSize);
			double realTime3 = Time.RealTime;
			request.PathfindingResult.PathCost = this.m_astar.PathCost;
			request.PathfindingResult.PositionsChecked = ((SubsystemPathfinding.Storage)this.m_astar.ClosedStorage).Dictionary.Count;
			request.PathfindingResult.IsInProgress = false;
			request.PathfindingResult.IsCompleted = true;
		}

		// Token: 0x06000EB2 RID: 3762 RVA: 0x0009188C File Offset: 0x0008FA8C
		public void SmoothPath(DynamicArray<Vector3> path, Vector3 boxSize)
		{
			for (int num = path.Count - 2; num > 0; num--)
			{
				if (this.IsPassable(path.Array[num + 1], path.Array[num - 1], boxSize))
				{
					path.RemoveAt(num);
				}
			}
		}

		// Token: 0x06000EB3 RID: 3763 RVA: 0x000918D8 File Offset: 0x0008FAD8
		public bool IsPassable(Vector3 p1, Vector3 p2, Vector3 boxSize)
		{
			Vector3 vector = new Vector3(p1.X, p1.Y + 0.5f, p1.Z);
			Vector3 vector2 = new Vector3(p2.X, p2.Y + 0.5f, p2.Z);
			Vector3 v = (0.5f * boxSize.X + 0.1f) * Vector3.Normalize(Vector3.Cross(Vector3.UnitY, vector2 - vector));
			return this.m_subsystemTerrain.Raycast(vector, vector2, false, true, new Func<int, float, bool>(SubsystemPathfinding.SmoothingRaycastFunction_Obstacle)) == null && this.m_subsystemTerrain.Raycast(vector - v, vector2 - v, false, true, new Func<int, float, bool>(SubsystemPathfinding.SmoothingRaycastFunction_Obstacle)) == null && this.m_subsystemTerrain.Raycast(vector + v, vector2 + v, false, true, new Func<int, float, bool>(SubsystemPathfinding.SmoothingRaycastFunction_Obstacle)) == null && this.m_subsystemTerrain.Raycast(vector + new Vector3(0f, -1f, 0f), vector2 + new Vector3(0f, -1f, 0f), false, false, new Func<int, float, bool>(SubsystemPathfinding.SmoothingRaycastFunction_Support)) == null && this.m_subsystemTerrain.Raycast(vector + new Vector3(0f, -1f, 0f) - v, vector2 + new Vector3(0f, -1f, 0f) - v, false, false, new Func<int, float, bool>(SubsystemPathfinding.SmoothingRaycastFunction_Support)) == null && this.m_subsystemTerrain.Raycast(vector + new Vector3(0f, -1f, 0f) + v, vector2 + new Vector3(0f, -1f, 0f) + v, false, false, new Func<int, float, bool>(SubsystemPathfinding.SmoothingRaycastFunction_Support)) == null;
		}

		// Token: 0x06000EB4 RID: 3764 RVA: 0x00091B04 File Offset: 0x0008FD04
		public static bool SmoothingRaycastFunction_Obstacle(int value, float distance)
		{
			int num = Terrain.ExtractContents(value);
			Block block = BlocksManager.Blocks[num];
			return block.ShouldAvoid(value) || block.IsCollidable;
		}

		// Token: 0x06000EB5 RID: 3765 RVA: 0x00091B38 File Offset: 0x0008FD38
		public static bool SmoothingRaycastFunction_Support(int value, float distance)
		{
			int num = Terrain.ExtractContents(value);
			Block block = BlocksManager.Blocks[num];
			return block.ShouldAvoid(value) || !block.IsCollidable;
		}

		// Token: 0x040008A2 RID: 2210
		public SubsystemTerrain m_subsystemTerrain;

		// Token: 0x040008A3 RID: 2211
		public Queue<SubsystemPathfinding.Request> m_requests = new Queue<SubsystemPathfinding.Request>();

		// Token: 0x040008A4 RID: 2212
		public AStar<Vector3> m_astar = new AStar<Vector3>();

		// Token: 0x020005E3 RID: 1507
		public class Request
		{
			// Token: 0x04001FDF RID: 8159
			public Vector3 Start;

			// Token: 0x04001FE0 RID: 8160
			public Vector3 End;

			// Token: 0x04001FE1 RID: 8161
			public float MinDistance;

			// Token: 0x04001FE2 RID: 8162
			public bool IgnoreDoors;

			// Token: 0x04001FE3 RID: 8163
			public Vector3 BoxSize;

			// Token: 0x04001FE4 RID: 8164
			public int MaxPositionsToCheck;

			// Token: 0x04001FE5 RID: 8165
			public PathfindingResult PathfindingResult;
		}

		// Token: 0x020005E4 RID: 1508
		public class Storage : IAStarStorage<Vector3>
		{
			// Token: 0x06002E04 RID: 11780 RVA: 0x00160C79 File Offset: 0x0015EE79
			public void Clear()
			{
				this.Dictionary.Clear();
			}

			// Token: 0x06002E05 RID: 11781 RVA: 0x00160C88 File Offset: 0x0015EE88
			public object Get(Vector3 p)
			{
				object value;
				this.Dictionary.TryGetValue(p, out value);
				return value;
			}

			// Token: 0x06002E06 RID: 11782 RVA: 0x00160CA5 File Offset: 0x0015EEA5
			public void Set(Vector3 p, object data)
			{
				this.Dictionary[p] = data;
			}

			// Token: 0x04001FE6 RID: 8166
			public Dictionary<Vector3, object> Dictionary = new Dictionary<Vector3, object>();
		}

		// Token: 0x020005E5 RID: 1509
		public class World : IAStarWorld<Vector3>
		{
			// Token: 0x06002E08 RID: 11784 RVA: 0x00160CC7 File Offset: 0x0015EEC7
			public float Cost(Vector3 p1, Vector3 p2)
			{
				return 0.999f - 0.1f * Vector3.Dot(Vector3.Normalize(p2 - p1), Vector3.Normalize(this.Request.End - p1));
			}

			// Token: 0x06002E09 RID: 11785 RVA: 0x00160CFC File Offset: 0x0015EEFC
			public void Neighbors(Vector3 p, DynamicArray<Vector3> neighbors)
			{
				neighbors.Count = 0;
				this.AddNeighbor(neighbors, p, 1, 0);
				this.AddNeighbor(neighbors, p, -1, 0);
				this.AddNeighbor(neighbors, p, 0, -1);
				this.AddNeighbor(neighbors, p, 0, 1);
				this.AddNeighbor(neighbors, p, -1, -1);
				this.AddNeighbor(neighbors, p, 1, -1);
				this.AddNeighbor(neighbors, p, 1, 1);
				this.AddNeighbor(neighbors, p, -1, 1);
			}

			// Token: 0x06002E0A RID: 11786 RVA: 0x00160D60 File Offset: 0x0015EF60
			public float Heuristic(Vector3 p1, Vector3 p2)
			{
				float num = MathUtils.Abs(p1.X - p2.X);
				float num2 = MathUtils.Abs(p1.Z - p2.Z);
				if (num > num2)
				{
					return 1.41f * num2 + 1f * (num - num2);
				}
				return 1.41f * num + 1f * (num2 - num);
			}

			// Token: 0x06002E0B RID: 11787 RVA: 0x00160DBA File Offset: 0x0015EFBA
			public bool IsGoal(Vector3 p)
			{
				return Vector3.DistanceSquared(p, this.Request.End) <= this.Request.MinDistance * this.Request.MinDistance;
			}

			// Token: 0x06002E0C RID: 11788 RVA: 0x00160DEC File Offset: 0x0015EFEC
			public void AddNeighbor(DynamicArray<Vector3> neighbors, Vector3 p, int dx, int dz)
			{
				float y = p.Y;
				float num = p.Y;
				int num2 = Terrain.ToCell(p.X) + dx;
				int num3 = Terrain.ToCell(p.Y);
				int num4 = Terrain.ToCell(p.Z) + dz;
				int cellValue = this.SubsystemTerrain.Terrain.GetCellValue(num2, num3, num4);
				int num5 = Terrain.ExtractContents(cellValue);
				Block block = BlocksManager.Blocks[num5];
				if (block.ShouldAvoid(cellValue))
				{
					return;
				}
				if (block.IsCollidable)
				{
					float blockWalkingHeight = this.GetBlockWalkingHeight(block, cellValue);
					if (blockWalkingHeight > 0.5f && (block.NoAutoJump || block.NoSmoothRise))
					{
						return;
					}
					y = (float)num3 + blockWalkingHeight;
					num = (float)num3 + blockWalkingHeight;
				}
				else
				{
					bool flag = false;
					for (int num6 = -1; num6 >= -4; num6--)
					{
						int cellValue2 = this.SubsystemTerrain.Terrain.GetCellValue(num2, num3 + num6, num4);
						int num7 = Terrain.ExtractContents(cellValue2);
						Block block2 = BlocksManager.Blocks[num7];
						if (block2.ShouldAvoid(cellValue2))
						{
							return;
						}
						if (block2.IsCollidable)
						{
							y = (float)(num3 + num6 + 1);
							flag = true;
							break;
						}
					}
					if (!flag)
					{
						return;
					}
				}
				int num8 = (dx == 0 || dz == 0) ? 2 : 3;
				Vector3 vector = new Vector3(p.X, num + 0.01f, p.Z);
				Vector3 v = new Vector3((float)num2 + 0.5f, num + 0.01f, (float)num4 + 0.5f);
				Vector3 v2 = 1f / (float)num8 * (v - vector);
				for (int i = 1; i <= num8; i++)
				{
					Vector3 v3 = vector + (float)i * v2;
					BoundingBox box = new BoundingBox(v3 - new Vector3(this.Request.BoxSize.X / 2f + 0.01f, 0f, this.Request.BoxSize.Z / 2f + 0.01f), v3 + new Vector3(this.Request.BoxSize.X / 2f - 0.01f, this.Request.BoxSize.Y, this.Request.BoxSize.Z / 2f - 0.01f));
					if (this.IsBlocked(box))
					{
						return;
					}
				}
				neighbors.Add(new Vector3((float)num2 + 0.5f, y, (float)num4 + 0.5f));
			}

			// Token: 0x06002E0D RID: 11789 RVA: 0x00161064 File Offset: 0x0015F264
			public float GetBlockWalkingHeight(Block block, int value)
			{
				if (block is DoorBlock || block is FenceGateBlock)
				{
					return 0f;
				}
				float num = 0f;
				foreach (BoundingBox boundingBox in block.GetCustomCollisionBoxes(this.SubsystemTerrain, value))
				{
					num = MathUtils.Max(num, boundingBox.Max.Y);
				}
				return num;
			}

			// Token: 0x06002E0E RID: 11790 RVA: 0x001610C8 File Offset: 0x0015F2C8
			public bool IsBlocked(BoundingBox box)
			{
				int num = Terrain.ToCell(box.Min.X);
				int num2 = MathUtils.Max(Terrain.ToCell(box.Min.Y), 0);
				int num3 = Terrain.ToCell(box.Min.Z);
				int num4 = Terrain.ToCell(box.Max.X);
				int num5 = MathUtils.Min(Terrain.ToCell(box.Max.Y), 255);
				int num6 = Terrain.ToCell(box.Max.Z);
				for (int i = num; i <= num4; i++)
				{
					for (int j = num3; j <= num6; j++)
					{
						TerrainChunk chunkAtCell = this.SubsystemTerrain.Terrain.GetChunkAtCell(i, j);
						if (chunkAtCell != null)
						{
							int num7 = TerrainChunk.CalculateCellIndex(i & 15, num2, j & 15);
							int num8 = num2;
							while (num8 <= num5)
							{
								int cellValueFast = chunkAtCell.GetCellValueFast(num7);
								int num9 = Terrain.ExtractContents(cellValueFast);
								if (num9 != 0)
								{
									Block block = BlocksManager.Blocks[num9];
									if (block.ShouldAvoid(cellValueFast))
									{
										return true;
									}
									if (block.IsCollidable && (!this.Request.IgnoreDoors || (!(block is DoorBlock) && !(block is TrapdoorBlock))))
									{
										Vector3 v = new Vector3((float)i, (float)num8, (float)j);
										foreach (BoundingBox boundingBox in block.GetCustomCollisionBoxes(this.SubsystemTerrain, cellValueFast))
										{
											if (box.Intersection(new BoundingBox(v + boundingBox.Min, v + boundingBox.Max)))
											{
												return true;
											}
										}
									}
								}
								num8++;
								num7++;
							}
						}
					}
				}
				return false;
			}

			// Token: 0x04001FE7 RID: 8167
			public SubsystemTerrain SubsystemTerrain;

			// Token: 0x04001FE8 RID: 8168
			public SubsystemPathfinding.Request Request;
		}
	}
}
