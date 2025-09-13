using System;
using Engine;

namespace Game
{
	// Token: 0x0200026E RID: 622
	public class AStar<T>
	{
		// Token: 0x170002C3 RID: 707
		// (get) Token: 0x06001657 RID: 5719 RVA: 0x000D34C8 File Offset: 0x000D16C8
		// (set) Token: 0x06001658 RID: 5720 RVA: 0x000D34D0 File Offset: 0x000D16D0
		public float PathCost { get; set; }

		// Token: 0x170002C4 RID: 708
		// (get) Token: 0x06001659 RID: 5721 RVA: 0x000D34D9 File Offset: 0x000D16D9
		// (set) Token: 0x0600165A RID: 5722 RVA: 0x000D34E1 File Offset: 0x000D16E1
		public DynamicArray<T> Path { get; set; }

		// Token: 0x170002C5 RID: 709
		// (get) Token: 0x0600165B RID: 5723 RVA: 0x000D34EA File Offset: 0x000D16EA
		// (set) Token: 0x0600165C RID: 5724 RVA: 0x000D34F2 File Offset: 0x000D16F2
		public IAStarWorld<T> World { get; set; }

		// Token: 0x170002C6 RID: 710
		// (get) Token: 0x0600165D RID: 5725 RVA: 0x000D34FB File Offset: 0x000D16FB
		// (set) Token: 0x0600165E RID: 5726 RVA: 0x000D3503 File Offset: 0x000D1703
		public IAStarStorage<T> OpenStorage { get; set; }

		// Token: 0x170002C7 RID: 711
		// (get) Token: 0x0600165F RID: 5727 RVA: 0x000D350C File Offset: 0x000D170C
		// (set) Token: 0x06001660 RID: 5728 RVA: 0x000D3514 File Offset: 0x000D1714
		public IAStarStorage<T> ClosedStorage { get; set; }

		// Token: 0x06001661 RID: 5729 RVA: 0x000D3520 File Offset: 0x000D1720
		public void BuildPathFromEndNode(AStar<T>.Node startNode, AStar<T>.Node endNode)
		{
			this.PathCost = endNode.G;
			this.Path.Clear();
			for (AStar<T>.Node node = endNode; node != startNode; node = (AStar<T>.Node)this.ClosedStorage.Get(node.PreviousPosition))
			{
				this.Path.Add(node.Position);
			}
		}

		// Token: 0x06001662 RID: 5730 RVA: 0x000D3574 File Offset: 0x000D1774
		public void FindPath(T start, T end, float minHeuristic, int maxPositionsToCheck)
		{
			if (this.Path == null)
			{
				throw new InvalidOperationException("Path not specified.");
			}
			if (this.World == null)
			{
				throw new InvalidOperationException("AStar World not specified.");
			}
			if (this.OpenStorage == null)
			{
				throw new InvalidOperationException("AStar OpenStorage not specified.");
			}
			if (this.OpenStorage == null)
			{
				throw new InvalidOperationException("AStar ClosedStorage not specified.");
			}
			this.m_nodesCacheIndex = 0;
			this.m_openHeap.Clear();
			this.OpenStorage.Clear();
			this.ClosedStorage.Clear();
			AStar<T>.Node node = this.NewNode(start, default(T), 0f, 0f);
			this.OpenStorage.Set(start, node);
			this.HeapEnqueue(node);
			AStar<T>.Node node2 = null;
			int num = 0;
			AStar<T>.Node node3;
			for (;;)
			{
				node3 = ((this.m_openHeap.Count > 0) ? this.HeapDequeue() : null);
				if (node3 == null || num >= maxPositionsToCheck)
				{
					break;
				}
				if (this.World.IsGoal(node3.Position))
				{
					goto IL_264;
				}
				this.ClosedStorage.Set(node3.Position, node3);
				this.OpenStorage.Set(node3.Position, null);
				num++;
				this.m_neighbors.Clear();
				this.World.Neighbors(node3.Position, this.m_neighbors);
				for (int i = 0; i < this.m_neighbors.Count; i++)
				{
					T val = this.m_neighbors.Array[i];
					if (this.ClosedStorage.Get(val) == null)
					{
						float num2 = this.World.Cost(node3.Position, val);
						if (num2 != float.PositiveInfinity)
						{
							float num3 = node3.G + num2;
							float num4 = this.World.Heuristic(val, end);
							if (node3 != node && (node2 == null || num4 < node2.H))
							{
								node2 = node3;
							}
							AStar<T>.Node node4 = (AStar<T>.Node)this.OpenStorage.Get(val);
							if (node4 != null)
							{
								if (num3 < node4.G)
								{
									node4.G = num3;
									node4.F = num3 + node4.H;
									node4.PreviousPosition = node3.Position;
									this.HeapUpdate(node4);
								}
							}
							else
							{
								node4 = this.NewNode(val, node3.Position, num3, num4);
								this.OpenStorage.Set(val, node4);
								this.HeapEnqueue(node4);
							}
						}
					}
				}
			}
			if (node2 != null)
			{
				this.BuildPathFromEndNode(node, node2);
				return;
			}
			this.Path.Clear();
			this.PathCost = 0f;
			return;
			IL_264:
			this.BuildPathFromEndNode(node, node3);
		}

		// Token: 0x06001663 RID: 5731 RVA: 0x000D37ED File Offset: 0x000D19ED
		public void HeapEnqueue(AStar<T>.Node node)
		{
			this.m_openHeap.Add(node);
			this.HeapifyFromPosToStart(this.m_openHeap.Count - 1);
		}

		// Token: 0x06001664 RID: 5732 RVA: 0x000D3810 File Offset: 0x000D1A10
		public AStar<T>.Node HeapDequeue()
		{
			AStar<T>.Node result = this.m_openHeap.Array[0];
			if (this.m_openHeap.Count <= 1)
			{
				this.m_openHeap.Clear();
				return result;
			}
			this.m_openHeap.Array[0] = this.m_openHeap.Array[this.m_openHeap.Count - 1];
			DynamicArray<AStar<T>.Node> openHeap = this.m_openHeap;
			int count = openHeap.Count - 1;
			openHeap.Count = count;
			this.HeapifyFromPosToEnd(0);
			return result;
		}

		// Token: 0x06001665 RID: 5733 RVA: 0x000D388C File Offset: 0x000D1A8C
		public void HeapUpdate(AStar<T>.Node node)
		{
			int pos = -1;
			for (int i = 0; i < this.m_openHeap.Count; i++)
			{
				if (this.m_openHeap.Array[i] == node)
				{
					pos = i;
					break;
				}
			}
			this.HeapifyFromPosToStart(pos);
		}

		// Token: 0x06001666 RID: 5734 RVA: 0x000D38CC File Offset: 0x000D1ACC
		public void HeapifyFromPosToEnd(int pos)
		{
			for (;;)
			{
				int num = pos;
				int num2 = 2 * pos + 1;
				int num3 = 2 * pos + 2;
				if (num2 < this.m_openHeap.Count && this.m_openHeap.Array[num2].F < this.m_openHeap.Array[num].F)
				{
					num = num2;
				}
				if (num3 < this.m_openHeap.Count && this.m_openHeap.Array[num3].F < this.m_openHeap.Array[num].F)
				{
					num = num3;
				}
				if (num == pos)
				{
					break;
				}
				AStar<T>.Node node = this.m_openHeap.Array[num];
				this.m_openHeap.Array[num] = this.m_openHeap.Array[pos];
				this.m_openHeap.Array[pos] = node;
				pos = num;
			}
		}

		// Token: 0x06001667 RID: 5735 RVA: 0x000D3998 File Offset: 0x000D1B98
		public void HeapifyFromPosToStart(int pos)
		{
			int num2;
			for (int num = pos; num > 0; num = num2)
			{
				num2 = (num - 1) / 2;
				AStar<T>.Node node = this.m_openHeap.Array[num2];
				AStar<T>.Node node2 = this.m_openHeap.Array[num];
				if (node.F <= node2.F)
				{
					break;
				}
				this.m_openHeap.Array[num2] = node2;
				this.m_openHeap.Array[num] = node;
			}
		}

		// Token: 0x06001668 RID: 5736 RVA: 0x000D39FC File Offset: 0x000D1BFC
		public AStar<T>.Node NewNode(T position, T previousPosition, float g, float h)
		{
			while (this.m_nodesCacheIndex >= this.m_nodesCache.Count)
			{
				this.m_nodesCache.Add(new AStar<T>.Node());
			}
			AStar<T>.Node[] array = this.m_nodesCache.Array;
			int nodesCacheIndex = this.m_nodesCacheIndex;
			this.m_nodesCacheIndex = nodesCacheIndex + 1;
			AStar<T>.Node obj = array[nodesCacheIndex];
			obj.Position = position;
			obj.PreviousPosition = previousPosition;
			obj.F = g + h;
			obj.G = g;
			obj.H = h;
			return obj;
		}

		// Token: 0x04000EB9 RID: 3769
		public int m_nodesCacheIndex;

		// Token: 0x04000EBA RID: 3770
		public DynamicArray<AStar<T>.Node> m_nodesCache = new DynamicArray<AStar<T>.Node>();

		// Token: 0x04000EBB RID: 3771
		public DynamicArray<AStar<T>.Node> m_openHeap = new DynamicArray<AStar<T>.Node>();

		// Token: 0x04000EBC RID: 3772
		public DynamicArray<T> m_neighbors = new DynamicArray<T>();

		// Token: 0x02000641 RID: 1601
		public class Node
		{
			// Token: 0x0400210C RID: 8460
			public T Position;

			// Token: 0x0400210D RID: 8461
			public T PreviousPosition;

			// Token: 0x0400210E RID: 8462
			public float F;

			// Token: 0x0400210F RID: 8463
			public float G;

			// Token: 0x04002110 RID: 8464
			public float H;
		}
	}
}
