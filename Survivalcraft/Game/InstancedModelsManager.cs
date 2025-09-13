using System;
using System.Collections.Generic;
using Engine;
using Engine.Graphics;

namespace Game
{
	// Token: 0x020002ED RID: 749
	public static class InstancedModelsManager
	{
		// Token: 0x0600199F RID: 6559 RVA: 0x000EE971 File Offset: 0x000ECB71
		static InstancedModelsManager()
		{
			Display.DeviceReset += delegate()
			{
				foreach (InstancedModelData value in InstancedModelsManager.m_cache.Values)
				{
					value.VertexBuffer.Dispose();
					value.IndexBuffer.Dispose();
				}
				InstancedModelsManager.m_cache.Clear();
			};
		}

		// Token: 0x060019A0 RID: 6560 RVA: 0x000EE994 File Offset: 0x000ECB94
		public static InstancedModelData GetInstancedModelData(Model model, int[] meshDrawOrders)
		{
			InstancedModelData value;
			if (!InstancedModelsManager.m_cache.TryGetValue(model, out value))
			{
				value = InstancedModelsManager.CreateInstancedModelData(model, meshDrawOrders);
				InstancedModelsManager.m_cache.Add(model, value);
			}
			return value;
		}

		// Token: 0x060019A1 RID: 6561 RVA: 0x000EE9C8 File Offset: 0x000ECBC8
		public static InstancedModelData CreateInstancedModelData(Model model, int[] meshDrawOrders)
		{
			DynamicArray<InstancedModelsManager.InstancedVertex> dynamicArray = new DynamicArray<InstancedModelsManager.InstancedVertex>();
			DynamicArray<ushort> dynamicArray2 = new DynamicArray<ushort>();
			for (int i = 0; i < meshDrawOrders.Length; i++)
			{
				ModelMesh modelMesh = model.Meshes[meshDrawOrders[i]];
				foreach (ModelMeshPart meshPart in modelMesh.MeshParts)
				{
					int count = dynamicArray.Count;
					VertexBuffer vertexBuffer = meshPart.VertexBuffer;
					IndexBuffer indexBuffer = meshPart.IndexBuffer;
					ReadOnlyList<VertexElement> vertexElements = vertexBuffer.VertexDeclaration.VertexElements;
					ushort[] indexData = BlockMesh.GetIndexData<ushort>(indexBuffer);
					Dictionary<ushort, ushort> dictionary = new Dictionary<ushort, ushort>();
					if (vertexElements.Count != 3 || vertexElements[0].Offset != 0 || !(vertexElements[0].Semantic == VertexElementSemantic.Position.GetSemanticString()) || vertexElements[1].Offset != 12 || !(vertexElements[1].Semantic == VertexElementSemantic.Normal.GetSemanticString()) || vertexElements[2].Offset != 24 || !(vertexElements[2].Semantic == VertexElementSemantic.TextureCoordinate.GetSemanticString()))
					{
						throw new InvalidOperationException("Unsupported vertex format.");
					}
					InstancedModelsManager.SourceModelVertex[] vertexData = BlockMesh.GetVertexData<InstancedModelsManager.SourceModelVertex>(vertexBuffer);
					for (int j = meshPart.StartIndex; j < meshPart.StartIndex + meshPart.IndicesCount; j++)
					{
						ushort num = indexData[j];
						if (!dictionary.ContainsKey(num))
						{
							dictionary.Add(num, (ushort)dynamicArray.Count);
							InstancedModelsManager.InstancedVertex item = default(InstancedModelsManager.InstancedVertex);
							InstancedModelsManager.SourceModelVertex sourceModelVertex = vertexData[(int)num];
							item.X = sourceModelVertex.X;
							item.Y = sourceModelVertex.Y;
							item.Z = sourceModelVertex.Z;
							item.Nx = sourceModelVertex.Nx;
							item.Ny = sourceModelVertex.Ny;
							item.Nz = sourceModelVertex.Nz;
							item.Tx = sourceModelVertex.Tx;
							item.Ty = sourceModelVertex.Ty;
							item.Instance = (float)modelMesh.ParentBone.Index;
							dynamicArray.Add(item);
						}
					}
					for (int k = 0; k < meshPart.IndicesCount / 3; k++)
					{
						dynamicArray2.Add(dictionary[indexData[meshPart.StartIndex + 3 * k]]);
						dynamicArray2.Add(dictionary[indexData[meshPart.StartIndex + 3 * k + 1]]);
						dynamicArray2.Add(dictionary[indexData[meshPart.StartIndex + 3 * k + 2]]);
					}
				}
			}
			InstancedModelData instancedModelData = new InstancedModelData
			{
				VertexBuffer = new VertexBuffer(InstancedModelData.VertexDeclaration, dynamicArray.Count),
				IndexBuffer = new IndexBuffer(IndexFormat.SixteenBits, dynamicArray2.Count)
			};
			instancedModelData.VertexBuffer.SetData<InstancedModelsManager.InstancedVertex>(dynamicArray.Array, 0, dynamicArray.Count, 0);
			instancedModelData.IndexBuffer.SetData<ushort>(dynamicArray2.Array, 0, dynamicArray2.Count, 0);
			return instancedModelData;
		}

		// Token: 0x04001151 RID: 4433
		public static Dictionary<Model, InstancedModelData> m_cache = new Dictionary<Model, InstancedModelData>();

		// Token: 0x0200068B RID: 1675
		public struct SourceModelVertex
		{
			// Token: 0x040021F9 RID: 8697
			public float X;

			// Token: 0x040021FA RID: 8698
			public float Y;

			// Token: 0x040021FB RID: 8699
			public float Z;

			// Token: 0x040021FC RID: 8700
			public float Nx;

			// Token: 0x040021FD RID: 8701
			public float Ny;

			// Token: 0x040021FE RID: 8702
			public float Nz;

			// Token: 0x040021FF RID: 8703
			public float Tx;

			// Token: 0x04002200 RID: 8704
			public float Ty;
		}

		// Token: 0x0200068C RID: 1676
		public struct InstancedVertex
		{
			// Token: 0x04002201 RID: 8705
			public float X;

			// Token: 0x04002202 RID: 8706
			public float Y;

			// Token: 0x04002203 RID: 8707
			public float Z;

			// Token: 0x04002204 RID: 8708
			public float Nx;

			// Token: 0x04002205 RID: 8709
			public float Ny;

			// Token: 0x04002206 RID: 8710
			public float Nz;

			// Token: 0x04002207 RID: 8711
			public float Tx;

			// Token: 0x04002208 RID: 8712
			public float Ty;

			// Token: 0x04002209 RID: 8713
			public float Instance;
		}
	}
}
