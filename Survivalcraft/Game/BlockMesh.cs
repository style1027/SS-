using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using Engine;
using Engine.Graphics;
using Engine.Media;

namespace Game
{
	// Token: 0x0200027C RID: 636
	public class BlockMesh
	{
		// Token: 0x0600170F RID: 5903 RVA: 0x000D98F4 File Offset: 0x000D7AF4
		public BoundingBox CalculateBoundingBox()
		{
			return new BoundingBox(from v in this.Vertices
			select v.Position);
		}

		// Token: 0x06001710 RID: 5904 RVA: 0x000D9928 File Offset: 0x000D7B28
		public BoundingBox CalculateBoundingBox(Matrix matrix)
		{
			return new BoundingBox(from v in this.Vertices
			select Vector3.Transform(v.Position, matrix));
		}

		// Token: 0x06001711 RID: 5905 RVA: 0x000D995E File Offset: 0x000D7B5E
		public static Matrix GetBoneAbsoluteTransform(ModelBone modelBone)
		{
			if (modelBone.ParentBone != null)
			{
				return BlockMesh.GetBoneAbsoluteTransform(modelBone.ParentBone) * modelBone.Transform;
			}
			return modelBone.Transform;
		}

		// Token: 0x06001712 RID: 5906 RVA: 0x000D9988 File Offset: 0x000D7B88
		public void AppendImageExtrusion(Image image, Rectangle bounds, Vector3 size, Color color)
		{
			BlockMesh blockMesh = new BlockMesh();
			DynamicArray<BlockMeshVertex> vertices = blockMesh.Vertices;
			DynamicArray<ushort> indices = blockMesh.Indices;
			BlockMeshVertex item = new BlockMeshVertex
			{
				Position = new Vector3((float)bounds.Left, (float)bounds.Top, -1f),
				TextureCoordinates = new Vector2((float)bounds.Left, (float)bounds.Top)
			};
			vertices.Add(item);
			item = new BlockMeshVertex
			{
				Position = new Vector3((float)bounds.Right, (float)bounds.Top, -1f),
				TextureCoordinates = new Vector2((float)bounds.Right, (float)bounds.Top)
			};
			vertices.Add(item);
			item = new BlockMeshVertex
			{
				Position = new Vector3((float)bounds.Left, (float)bounds.Bottom, -1f),
				TextureCoordinates = new Vector2((float)bounds.Left, (float)bounds.Bottom)
			};
			vertices.Add(item);
			item = new BlockMeshVertex
			{
				Position = new Vector3((float)bounds.Right, (float)bounds.Bottom, -1f),
				TextureCoordinates = new Vector2((float)bounds.Right, (float)bounds.Bottom)
			};
			vertices.Add(item);
			indices.Add((ushort)(vertices.Count - 4));
			indices.Add((ushort)(vertices.Count - 1));
			indices.Add((ushort)(vertices.Count - 3));
			indices.Add((ushort)(vertices.Count - 1));
			indices.Add((ushort)(vertices.Count - 4));
			indices.Add((ushort)(vertices.Count - 2));
			item = new BlockMeshVertex
			{
				Position = new Vector3((float)bounds.Left, (float)bounds.Top, 1f),
				TextureCoordinates = new Vector2((float)bounds.Left, (float)bounds.Top)
			};
			vertices.Add(item);
			item = new BlockMeshVertex
			{
				Position = new Vector3((float)bounds.Right, (float)bounds.Top, 1f),
				TextureCoordinates = new Vector2((float)bounds.Right, (float)bounds.Top)
			};
			vertices.Add(item);
			item = new BlockMeshVertex
			{
				Position = new Vector3((float)bounds.Left, (float)bounds.Bottom, 1f),
				TextureCoordinates = new Vector2((float)bounds.Left, (float)bounds.Bottom)
			};
			vertices.Add(item);
			item = new BlockMeshVertex
			{
				Position = new Vector3((float)bounds.Right, (float)bounds.Bottom, 1f),
				TextureCoordinates = new Vector2((float)bounds.Right, (float)bounds.Bottom)
			};
			vertices.Add(item);
			indices.Add((ushort)(vertices.Count - 4));
			indices.Add((ushort)(vertices.Count - 3));
			indices.Add((ushort)(vertices.Count - 1));
			indices.Add((ushort)(vertices.Count - 1));
			indices.Add((ushort)(vertices.Count - 2));
			indices.Add((ushort)(vertices.Count - 4));
			for (int i = bounds.Left - 1; i <= bounds.Right; i++)
			{
				int num = -1;
				for (int j = bounds.Top - 1; j <= bounds.Bottom; j++)
				{
					bool num2 = !bounds.Contains(new Point2(i, j)) || image.GetPixel(i, j) == Color.Transparent;
					bool flag = bounds.Contains(new Point2(i - 1, j)) && image.GetPixel(i - 1, j) != Color.Transparent;
					if (num2 && flag)
					{
						if (num < 0)
						{
							num = j;
						}
					}
					else if (num >= 0)
					{
						item = new BlockMeshVertex
						{
							Position = new Vector3((float)i - 0.01f, (float)num - 0.01f, -1.01f),
							TextureCoordinates = new Vector2((float)(i - 1) + 0.01f, (float)num + 0.01f)
						};
						vertices.Add(item);
						item = new BlockMeshVertex
						{
							Position = new Vector3((float)i - 0.01f, (float)num - 0.01f, 1.01f),
							TextureCoordinates = new Vector2((float)i - 0.01f, (float)num + 0.01f)
						};
						vertices.Add(item);
						item = new BlockMeshVertex
						{
							Position = new Vector3((float)i - 0.01f, (float)j + 0.01f, -1.01f),
							TextureCoordinates = new Vector2((float)(i - 1) + 0.01f, (float)j - 0.01f)
						};
						vertices.Add(item);
						item = new BlockMeshVertex
						{
							Position = new Vector3((float)i - 0.01f, (float)j + 0.01f, 1.01f),
							TextureCoordinates = new Vector2((float)i - 0.01f, (float)j - 0.01f)
						};
						vertices.Add(item);
						indices.Add((ushort)(vertices.Count - 4));
						indices.Add((ushort)(vertices.Count - 1));
						indices.Add((ushort)(vertices.Count - 3));
						indices.Add((ushort)(vertices.Count - 1));
						indices.Add((ushort)(vertices.Count - 4));
						indices.Add((ushort)(vertices.Count - 2));
						num = -1;
					}
				}
			}
			for (int k = bounds.Left - 1; k <= bounds.Right; k++)
			{
				int num3 = -1;
				for (int l = bounds.Top - 1; l <= bounds.Bottom; l++)
				{
					bool num4 = !bounds.Contains(new Point2(k, l)) || image.GetPixel(k, l) == Color.Transparent;
					bool flag2 = bounds.Contains(new Point2(k + 1, l)) && image.GetPixel(k + 1, l) != Color.Transparent;
					if (num4 && flag2)
					{
						if (num3 < 0)
						{
							num3 = l;
						}
					}
					else if (num3 >= 0)
					{
						item = new BlockMeshVertex
						{
							Position = new Vector3((float)(k + 1) + 0.01f, (float)num3 - 0.01f, -1.01f),
							TextureCoordinates = new Vector2((float)(k + 1) + 0.01f, (float)num3 + 0.01f)
						};
						vertices.Add(item);
						item = new BlockMeshVertex
						{
							Position = new Vector3((float)(k + 1) + 0.01f, (float)num3 - 0.01f, 1.01f),
							TextureCoordinates = new Vector2((float)(k + 2) - 0.01f, (float)num3 + 0.01f)
						};
						vertices.Add(item);
						item = new BlockMeshVertex
						{
							Position = new Vector3((float)(k + 1) + 0.01f, (float)l + 0.01f, -1.01f),
							TextureCoordinates = new Vector2((float)(k + 1) + 0.01f, (float)l - 0.01f)
						};
						vertices.Add(item);
						item = new BlockMeshVertex
						{
							Position = new Vector3((float)(k + 1) + 0.01f, (float)l + 0.01f, 1.01f),
							TextureCoordinates = new Vector2((float)(k + 2) - 0.01f, (float)l - 0.01f)
						};
						vertices.Add(item);
						indices.Add((ushort)(vertices.Count - 4));
						indices.Add((ushort)(vertices.Count - 3));
						indices.Add((ushort)(vertices.Count - 1));
						indices.Add((ushort)(vertices.Count - 1));
						indices.Add((ushort)(vertices.Count - 2));
						indices.Add((ushort)(vertices.Count - 4));
						num3 = -1;
					}
				}
			}
			for (int m = bounds.Top - 1; m <= bounds.Bottom; m++)
			{
				int num5 = -1;
				for (int n = bounds.Left - 1; n <= bounds.Right; n++)
				{
					bool num6 = !bounds.Contains(new Point2(n, m)) || image.GetPixel(n, m) == Color.Transparent;
					bool flag3 = bounds.Contains(new Point2(n, m - 1)) && image.GetPixel(n, m - 1) != Color.Transparent;
					if (num6 && flag3)
					{
						if (num5 < 0)
						{
							num5 = n;
						}
					}
					else if (num5 >= 0)
					{
						item = new BlockMeshVertex
						{
							Position = new Vector3((float)num5 - 0.01f, (float)m - 0.01f, -1.01f),
							TextureCoordinates = new Vector2((float)num5 + 0.01f, (float)(m - 1) + 0.01f)
						};
						vertices.Add(item);
						item = new BlockMeshVertex
						{
							Position = new Vector3((float)num5 - 0.01f, (float)m - 0.01f, 1.01f),
							TextureCoordinates = new Vector2((float)num5 + 0.01f, (float)m - 0.01f)
						};
						vertices.Add(item);
						item = new BlockMeshVertex
						{
							Position = new Vector3((float)n + 0.01f, (float)m - 0.01f, -1.01f),
							TextureCoordinates = new Vector2((float)n - 0.01f, (float)(m - 1) + 0.01f)
						};
						vertices.Add(item);
						item = new BlockMeshVertex
						{
							Position = new Vector3((float)n + 0.01f, (float)m - 0.01f, 1.01f),
							TextureCoordinates = new Vector2((float)n - 0.01f, (float)m - 0.01f)
						};
						vertices.Add(item);
						indices.Add((ushort)(vertices.Count - 4));
						indices.Add((ushort)(vertices.Count - 3));
						indices.Add((ushort)(vertices.Count - 1));
						indices.Add((ushort)(vertices.Count - 1));
						indices.Add((ushort)(vertices.Count - 2));
						indices.Add((ushort)(vertices.Count - 4));
						num5 = -1;
					}
				}
			}
			for (int num7 = bounds.Top - 1; num7 <= bounds.Bottom; num7++)
			{
				int num8 = -1;
				for (int num9 = bounds.Left - 1; num9 <= bounds.Right; num9++)
				{
					bool num10 = !bounds.Contains(new Point2(num9, num7)) || image.GetPixel(num9, num7) == Color.Transparent;
					bool flag4 = bounds.Contains(new Point2(num9, num7 + 1)) && image.GetPixel(num9, num7 + 1) != Color.Transparent;
					if (num10 && flag4)
					{
						if (num8 < 0)
						{
							num8 = num9;
						}
					}
					else if (num8 >= 0)
					{
						item = new BlockMeshVertex
						{
							Position = new Vector3((float)num8 - 0.01f, (float)(num7 + 1) + 0.01f, -1.01f),
							TextureCoordinates = new Vector2((float)num8 + 0.01f, (float)(num7 + 1) + 0.01f)
						};
						vertices.Add(item);
						item = new BlockMeshVertex
						{
							Position = new Vector3((float)num8 - 0.01f, (float)(num7 + 1) + 0.01f, 1.01f),
							TextureCoordinates = new Vector2((float)num8 + 0.01f, (float)(num7 + 2) - 0.01f)
						};
						vertices.Add(item);
						item = new BlockMeshVertex
						{
							Position = new Vector3((float)num9 + 0.01f, (float)(num7 + 1) + 0.01f, -1.01f),
							TextureCoordinates = new Vector2((float)num9 - 0.01f, (float)(num7 + 1) + 0.01f)
						};
						vertices.Add(item);
						item = new BlockMeshVertex
						{
							Position = new Vector3((float)num9 + 0.01f, (float)(num7 + 1) + 0.01f, 1.01f),
							TextureCoordinates = new Vector2((float)num9 - 0.01f, (float)(num7 + 2) - 0.01f)
						};
						vertices.Add(item);
						indices.Add((ushort)(vertices.Count - 4));
						indices.Add((ushort)(vertices.Count - 1));
						indices.Add((ushort)(vertices.Count - 3));
						indices.Add((ushort)(vertices.Count - 1));
						indices.Add((ushort)(vertices.Count - 4));
						indices.Add((ushort)(vertices.Count - 2));
						num8 = -1;
					}
				}
			}
			for (int num11 = 0; num11 < vertices.Count; num11++)
			{
				BlockMeshVertex[] array = vertices.Array;
				int num12 = num11;
				array[num12].Position.X = array[num12].Position.X - ((float)bounds.Left + (float)bounds.Width / 2f);
				vertices.Array[num11].Position.Y = (float)bounds.Bottom - vertices.Array[num11].Position.Y - (float)bounds.Height / 2f;
				BlockMeshVertex[] array2 = vertices.Array;
				int num13 = num11;
				array2[num13].Position.X = array2[num13].Position.X * (size.X / (float)bounds.Width);
				BlockMeshVertex[] array3 = vertices.Array;
				int num14 = num11;
				array3[num14].Position.Y = array3[num14].Position.Y * (size.Y / (float)bounds.Height);
				BlockMeshVertex[] array4 = vertices.Array;
				int num15 = num11;
				array4[num15].Position.Z = array4[num15].Position.Z * (size.Z / 2f);
				BlockMeshVertex[] array5 = vertices.Array;
				int num16 = num11;
				array5[num16].TextureCoordinates.X = array5[num16].TextureCoordinates.X / (float)image.Width;
				BlockMeshVertex[] array6 = vertices.Array;
				int num17 = num11;
				array6[num17].TextureCoordinates.Y = array6[num17].TextureCoordinates.Y / (float)image.Height;
				vertices.Array[num11].Color = color;
			}
			this.AppendBlockMesh(blockMesh);
		}

		// Token: 0x06001713 RID: 5907 RVA: 0x000DA808 File Offset: 0x000D8A08
		public void AppendModelMeshPart(ModelMeshPart meshPart, Matrix matrix, bool makeEmissive, bool flipWindingOrder, bool doubleSided, bool flipNormals, Color color)
		{
			VertexBuffer vertexBuffer = meshPart.VertexBuffer;
			IndexBuffer indexBuffer = meshPart.IndexBuffer;
			ReadOnlyList<VertexElement> vertexElements = vertexBuffer.VertexDeclaration.VertexElements;
			if (vertexElements.Count != 3 || vertexElements[0].Offset != 0 || vertexElements[0].Semantic != VertexElementSemantic.Position.GetSemanticString() || vertexElements[1].Offset != 12 || vertexElements[1].Semantic != VertexElementSemantic.Normal.GetSemanticString() || vertexElements[2].Offset != 24 || vertexElements[2].Semantic != VertexElementSemantic.TextureCoordinate.GetSemanticString())
			{
				throw new InvalidOperationException("Wrong vertex format for a block mesh.");
			}
			BlockMesh.InternalVertex[] vertexData = BlockMesh.GetVertexData<BlockMesh.InternalVertex>(vertexBuffer);
			ushort[] indexData = BlockMesh.GetIndexData<ushort>(indexBuffer);
			Dictionary<ushort, ushort> dictionary = new Dictionary<ushort, ushort>();
			for (int i = meshPart.StartIndex; i < meshPart.StartIndex + meshPart.IndicesCount; i++)
			{
				ushort num = indexData[i];
				if (!dictionary.ContainsKey(num))
				{
					dictionary.Add(num, (ushort)this.Vertices.Count);
					BlockMeshVertex item = default(BlockMeshVertex);
					item.Position = Vector3.Transform(vertexData[(int)num].Position, matrix);
					item.TextureCoordinates = vertexData[(int)num].TextureCoordinate;
					Vector3 vector = Vector3.Normalize(Vector3.TransformNormal(flipNormals ? (-vertexData[(int)num].Normal) : vertexData[(int)num].Normal, matrix));
					if (makeEmissive)
					{
						item.IsEmissive = true;
						item.Color = color;
					}
					else
					{
						item.Color = color * LightingManager.CalculateLighting(vector);
						item.Color.A = color.A;
					}
					item.Face = (byte)CellFace.Vector3ToFace(vector, 5);
					this.Vertices.Add(item);
				}
			}
			for (int j = 0; j < meshPart.IndicesCount / 3; j++)
			{
				if (doubleSided)
				{
					this.Indices.Add(dictionary[indexData[meshPart.StartIndex + 3 * j]]);
					this.Indices.Add(dictionary[indexData[meshPart.StartIndex + 3 * j + 1]]);
					this.Indices.Add(dictionary[indexData[meshPart.StartIndex + 3 * j + 2]]);
					this.Indices.Add(dictionary[indexData[meshPart.StartIndex + 3 * j]]);
					this.Indices.Add(dictionary[indexData[meshPart.StartIndex + 3 * j + 2]]);
					this.Indices.Add(dictionary[indexData[meshPart.StartIndex + 3 * j + 1]]);
				}
				else if (flipWindingOrder)
				{
					this.Indices.Add(dictionary[indexData[meshPart.StartIndex + 3 * j]]);
					this.Indices.Add(dictionary[indexData[meshPart.StartIndex + 3 * j + 2]]);
					this.Indices.Add(dictionary[indexData[meshPart.StartIndex + 3 * j + 1]]);
				}
				else
				{
					this.Indices.Add(dictionary[indexData[meshPart.StartIndex + 3 * j]]);
					this.Indices.Add(dictionary[indexData[meshPart.StartIndex + 3 * j + 1]]);
					this.Indices.Add(dictionary[indexData[meshPart.StartIndex + 3 * j + 2]]);
				}
			}
			this.Trim();
		}

		// Token: 0x06001714 RID: 5908 RVA: 0x000DABB4 File Offset: 0x000D8DB4
		public void AppendBlockMesh(BlockMesh blockMesh)
		{
			int count = this.Vertices.Count;
			for (int i = 0; i < blockMesh.Vertices.Count; i++)
			{
				this.Vertices.Add(blockMesh.Vertices.Array[i]);
			}
			for (int j = 0; j < blockMesh.Indices.Count; j++)
			{
				this.Indices.Add((ushort)((int)blockMesh.Indices.Array[j] + count));
			}
			this.Trim();
		}

		// Token: 0x06001715 RID: 5909 RVA: 0x000DAC38 File Offset: 0x000D8E38
		public void BlendBlockMesh(BlockMesh blockMesh, float factor)
		{
			if (blockMesh.Vertices.Count != this.Vertices.Count)
			{
				throw new InvalidOperationException("Meshes do not match.");
			}
			for (int i = 0; i < this.Vertices.Count; i++)
			{
				Vector3 position = this.Vertices.Array[i].Position;
				Vector3 position2 = blockMesh.Vertices.Array[i].Position;
				this.Vertices.Array[i].Position = Vector3.Lerp(position, position2, factor);
			}
		}

		// Token: 0x06001716 RID: 5910 RVA: 0x000DACCC File Offset: 0x000D8ECC
		public void TransformPositions(Matrix matrix, int facesMask = -1)
		{
			for (int i = 0; i < this.Vertices.Count; i++)
			{
				if ((1 << (int)this.Vertices.Array[i].Face & facesMask) != 0)
				{
					this.Vertices.Array[i].Position = Vector3.Transform(this.Vertices.Array[i].Position, matrix);
				}
			}
		}

		// Token: 0x06001717 RID: 5911 RVA: 0x000DAD40 File Offset: 0x000D8F40
		public void TransformTextureCoordinates(Matrix matrix, int facesMask = -1)
		{
			for (int i = 0; i < this.Vertices.Count; i++)
			{
				if ((1 << (int)this.Vertices.Array[i].Face & facesMask) != 0)
				{
					this.Vertices.Array[i].TextureCoordinates = Vector2.Transform(this.Vertices.Array[i].TextureCoordinates, matrix);
				}
			}
		}

		// Token: 0x06001718 RID: 5912 RVA: 0x000DADB4 File Offset: 0x000D8FB4
		public void SetColor(Color color, int facesMask = -1)
		{
			for (int i = 0; i < this.Vertices.Count; i++)
			{
				if ((1 << (int)this.Vertices.Array[i].Face & facesMask) != 0)
				{
					this.Vertices.Array[i].Color = color;
				}
			}
		}

		// Token: 0x06001719 RID: 5913 RVA: 0x000DAE10 File Offset: 0x000D9010
		public void ModulateColor(Color color, int facesMask = -1)
		{
			for (int i = 0; i < this.Vertices.Count; i++)
			{
				if ((1 << (int)this.Vertices.Array[i].Face & facesMask) != 0)
				{
					BlockMeshVertex[] array = this.Vertices.Array;
					int num = i;
					array[num].Color = array[num].Color * color;
				}
			}
		}

		// Token: 0x0600171A RID: 5914 RVA: 0x000DAE7C File Offset: 0x000D907C
		public void GenerateSidesData()
		{
			this.Sides = new DynamicArray<sbyte>();
			this.Sides.Count = this.Indices.Count / 3;
			for (int i = 0; i < this.Sides.Count; i++)
			{
				int num = (int)this.Indices.Array[3 * i];
				int num2 = (int)this.Indices.Array[3 * i + 1];
				int num3 = (int)this.Indices.Array[3 * i + 2];
				Vector3 position = this.Vertices.Array[num].Position;
				Vector3 position2 = this.Vertices.Array[num2].Position;
				Vector3 position3 = this.Vertices.Array[num3].Position;
				if (BlockMesh.IsNear(position.Z, position2.Z, position3.Z, 1f))
				{
					this.Sides.Array[i] = 0;
				}
				else if (BlockMesh.IsNear(position.X, position2.X, position3.X, 1f))
				{
					this.Sides.Array[i] = 1;
				}
				else if (BlockMesh.IsNear(position.Z, position2.Z, position3.Z, 0f))
				{
					this.Sides.Array[i] = 2;
				}
				else if (BlockMesh.IsNear(position.X, position2.X, position3.X, 0f))
				{
					this.Sides.Array[i] = 3;
				}
				else if (BlockMesh.IsNear(position.Y, position2.Y, position3.Y, 1f))
				{
					this.Sides.Array[i] = 4;
				}
				else
				{
					this.Sides.Array[i] = (BlockMesh.IsNear(position.Y, position2.Y, position3.Y, 0f) ? 5 : -1);
				}
			}
		}

		// Token: 0x0600171B RID: 5915 RVA: 0x000DB074 File Offset: 0x000D9274
		public void Trim()
		{
			this.Vertices.Capacity = this.Vertices.Count;
			this.Indices.Capacity = this.Indices.Count;
			if (this.Sides != null)
			{
				this.Sides.Capacity = this.Sides.Count;
			}
		}

		// Token: 0x0600171C RID: 5916 RVA: 0x000DB0CC File Offset: 0x000D92CC
		public static T[] GetVertexData<T>(VertexBuffer vertexBuffer)
		{
			byte[] array = vertexBuffer.Tag as byte[];
			if (array == null)
			{
				throw new InvalidOperationException("VertexBuffer does not contain source data in Tag.");
			}
			if (array.Length % Utilities.SizeOf<T>() != 0)
			{
				throw new InvalidOperationException("VertexBuffer data size is not a whole multiply of target type size.");
			}
			T[] array2 = new T[array.Length / Utilities.SizeOf<T>()];
			GCHandle gCHandle = GCHandle.Alloc(array2, GCHandleType.Pinned);
			T[] result;
			try
			{
				Marshal.Copy(array, 0, gCHandle.AddrOfPinnedObject(), Utilities.SizeOf<T>() * array2.Length);
				result = array2;
			}
			finally
			{
				gCHandle.Free();
			}
			return result;
		}

		// Token: 0x0600171D RID: 5917 RVA: 0x000DB154 File Offset: 0x000D9354
		public static T[] GetIndexData<T>(IndexBuffer indexBuffer)
		{
			byte[] array = indexBuffer.Tag as byte[];
			if (array == null)
			{
				throw new InvalidOperationException("IndexBuffer does not contain source data in Tag.");
			}
			if (array.Length % Utilities.SizeOf<T>() != 0)
			{
				throw new InvalidOperationException("IndexBuffer data size is not a whole multiply of target type size.");
			}
			T[] array2 = new T[array.Length / Utilities.SizeOf<T>()];
			GCHandle gCHandle = GCHandle.Alloc(array2, GCHandleType.Pinned);
			T[] result;
			try
			{
				Marshal.Copy(array, 0, gCHandle.AddrOfPinnedObject(), Utilities.SizeOf<T>() * array2.Length);
				result = array2;
			}
			finally
			{
				gCHandle.Free();
			}
			return result;
		}

		// Token: 0x0600171E RID: 5918 RVA: 0x000DB1DC File Offset: 0x000D93DC
		public static bool IsNear(float v1, float v2, float v3, float t)
		{
			return v1 - t >= -0.001f && v1 - t <= 0.001f && v2 - t >= -0.001f && v2 - t <= 0.001f && v3 - t >= -0.001f && v3 - t <= 0.001f;
		}

		// Token: 0x0600171F RID: 5919 RVA: 0x000DB22C File Offset: 0x000D942C
		public void AppendImageExtrusion(Image image, Rectangle bounds, Vector3 scale, Color color, int alphaThreshold)
		{
			int count = this.Vertices.Count;
			this.AppendImageExtrusionSlice(image, bounds, new Vector3(1f, 0f, 0f), new Vector3(0f, 1f, 0f), new Vector3(0f, 0f, 1f), new Vector3(0f, 0f, 0f), color, alphaThreshold);
			this.AppendImageExtrusionSlice(image, bounds, new Vector3(1f, 0f, 0f), new Vector3(0f, 1f, 0f), new Vector3(0f, 0f, -1f), new Vector3(0f, 0f, 1f), color, alphaThreshold);
			for (int i = bounds.Left; i < bounds.Right; i++)
			{
				Image image2 = new Image(1, bounds.Height);
				for (int j = bounds.Top; j < bounds.Bottom; j++)
				{
					if (i == bounds.Left || (int)image.Pixels[i - 1 + j * image.Width].A <= alphaThreshold)
					{
						image2.Pixels[j - bounds.Top] = image.Pixels[i + j * image.Width];
					}
				}
				this.AppendImageExtrusionSlice(image2, new Rectangle(0, 0, image2.Width, image2.Height), new Vector3(0f, 0f, 1f), new Vector3(0f, 1f, 0f), new Vector3(1f, 0f, 0f), new Vector3((float)i, (float)bounds.Top, 0f), color, alphaThreshold);
			}
			for (int k = bounds.Left; k < bounds.Right; k++)
			{
				Image image3 = new Image(1, bounds.Height);
				for (int l = bounds.Top; l < bounds.Bottom; l++)
				{
					if (k == bounds.Right - 1 || (int)image.Pixels[k + 1 + l * image.Width].A <= alphaThreshold)
					{
						image3.Pixels[l - bounds.Top] = image.Pixels[k + l * image.Width];
					}
				}
				this.AppendImageExtrusionSlice(image3, new Rectangle(0, 0, image3.Width, image3.Height), new Vector3(0f, 0f, 1f), new Vector3(0f, 1f, 0f), new Vector3(-1f, 0f, 0f), new Vector3((float)(k + 1), (float)bounds.Top, 0f), color, alphaThreshold);
			}
			for (int m = bounds.Top; m < bounds.Bottom; m++)
			{
				Image image4 = new Image(bounds.Width, 1);
				for (int n = bounds.Left; n < bounds.Right; n++)
				{
					if (m == bounds.Top || (int)image.Pixels[n + (m - 1) * image.Width].A <= alphaThreshold)
					{
						image4.Pixels[n - bounds.Left] = image.Pixels[n + m * image.Width];
					}
				}
				this.AppendImageExtrusionSlice(image4, new Rectangle(0, 0, image4.Width, image4.Height), new Vector3(1f, 0f, 0f), new Vector3(0f, 0f, 1f), new Vector3(0f, 1f, 0f), new Vector3((float)bounds.Left, (float)m, 0f), color, alphaThreshold);
			}
			for (int num = bounds.Top; num < bounds.Bottom; num++)
			{
				Image image5 = new Image(bounds.Width, 1);
				for (int num2 = bounds.Left; num2 < bounds.Right; num2++)
				{
					if (num == bounds.Bottom - 1 || (int)image.Pixels[num2 + (num + 1) * image.Width].A <= alphaThreshold)
					{
						image5.Pixels[num2 - bounds.Left] = image.Pixels[num2 + num * image.Width];
					}
				}
				this.AppendImageExtrusionSlice(image5, new Rectangle(0, 0, image5.Width, image5.Height), new Vector3(1f, 0f, 0f), new Vector3(0f, 0f, 1f), new Vector3(0f, -1f, 0f), new Vector3((float)bounds.Left, (float)(num + 1), 0f), color, alphaThreshold);
			}
			for (int num3 = count; num3 < this.Vertices.Count; num3++)
			{
				BlockMeshVertex[] array = this.Vertices.Array;
				int num4 = num3;
				array[num4].Position.X = array[num4].Position.X - (float)(bounds.Left + bounds.Right) / 2f;
				BlockMeshVertex[] array2 = this.Vertices.Array;
				int num5 = num3;
				array2[num5].Position.Y = array2[num5].Position.Y - (float)(bounds.Top + bounds.Bottom) / 2f;
				BlockMeshVertex[] array3 = this.Vertices.Array;
				int num6 = num3;
				array3[num6].Position.Z = array3[num6].Position.Z - 0.5f;
				BlockMeshVertex[] array4 = this.Vertices.Array;
				int num7 = num3;
				array4[num7].Position.X = array4[num7].Position.X * scale.X;
				BlockMeshVertex[] array5 = this.Vertices.Array;
				int num8 = num3;
				array5[num8].Position.Y = array5[num8].Position.Y * (0f - scale.Y);
				BlockMeshVertex[] array6 = this.Vertices.Array;
				int num9 = num3;
				array6[num9].Position.Z = array6[num9].Position.Z * scale.Z;
				BlockMeshVertex[] array7 = this.Vertices.Array;
				int num10 = num3;
				array7[num10].TextureCoordinates.X = array7[num10].TextureCoordinates.X / (float)image.Width;
				BlockMeshVertex[] array8 = this.Vertices.Array;
				int num11 = num3;
				array8[num11].TextureCoordinates.Y = array8[num11].TextureCoordinates.Y / (float)image.Height;
				BlockMeshVertex[] array9 = this.Vertices.Array;
				int num12 = num3;
				array9[num12].Color = array9[num12].Color * color;
			}
		}

		// Token: 0x06001720 RID: 5920 RVA: 0x000DB8E0 File Offset: 0x000D9AE0
		public void AppendImageExtrusionSlice(Image slice, Rectangle bounds, Vector3 right, Vector3 up, Vector3 forward, Vector3 position, Color color, int alphaThreshold)
		{
			int num = int.MaxValue;
			int num2 = int.MaxValue;
			int num3 = int.MinValue;
			int num4 = int.MinValue;
			for (int i = bounds.Top; i < bounds.Bottom; i++)
			{
				for (int j = bounds.Left; j < bounds.Right; j++)
				{
					if ((int)slice.Pixels[j + i * slice.Width].A > alphaThreshold)
					{
						num = MathUtils.Min(num, j);
						num2 = MathUtils.Min(num2, i);
						num3 = MathUtils.Max(num3, j);
						num4 = MathUtils.Max(num4, i);
					}
				}
			}
			if (num != 2147483647)
			{
				Matrix k = new Matrix(right.X, right.Y, right.Z, 0f, up.X, up.Y, up.Z, 0f, forward.X, forward.Y, forward.Z, 0f, position.X, position.Y, position.Z, 1f);
				bool flip = k.Determinant() > 0f;
				float s = LightingManager.CalculateLighting(-forward);
				Vector3 p = Vector3.Transform(new Vector3((float)num, (float)num2, 0f), k);
				Vector3 p2 = Vector3.Transform(new Vector3((float)(num3 + 1), (float)num2, 0f), k);
				Vector3 p3 = Vector3.Transform(new Vector3((float)num, (float)(num4 + 1), 0f), k);
				Vector3 p4 = Vector3.Transform(new Vector3((float)(num3 + 1), (float)(num4 + 1), 0f), k);
				this.AppendImageExtrusionRectangle(p, p2, p3, p4, forward, flip, Color.MultiplyColorOnly(color, s));
			}
		}

		// Token: 0x06001721 RID: 5921 RVA: 0x000DBA94 File Offset: 0x000D9C94
		public void AppendImageExtrusionRectangle(Vector3 p11, Vector3 p21, Vector3 p12, Vector3 p22, Vector3 forward, bool flip, Color color)
		{
			int count = this.Vertices.Count;
			this.Vertices.Count += 4;
			DynamicArray<BlockMeshVertex> vertices = this.Vertices;
			int index = this.Vertices.Count - 4;
			BlockMeshVertex value = new BlockMeshVertex
			{
				Position = p11,
				TextureCoordinates = p11.XY + forward.XY / 2f,
				Color = color
			};
			vertices[index] = value;
			DynamicArray<BlockMeshVertex> vertices2 = this.Vertices;
			int index2 = this.Vertices.Count - 3;
			value = new BlockMeshVertex
			{
				Position = p21,
				TextureCoordinates = p21.XY + forward.XY / 2f,
				Color = color
			};
			vertices2[index2] = value;
			DynamicArray<BlockMeshVertex> vertices3 = this.Vertices;
			int index3 = this.Vertices.Count - 2;
			value = new BlockMeshVertex
			{
				Position = p12,
				TextureCoordinates = p12.XY + forward.XY / 2f,
				Color = color
			};
			vertices3[index3] = value;
			DynamicArray<BlockMeshVertex> vertices4 = this.Vertices;
			int index4 = this.Vertices.Count - 1;
			value = new BlockMeshVertex
			{
				Position = p22,
				TextureCoordinates = p22.XY + forward.XY / 2f,
				Color = color
			};
			vertices4[index4] = value;
			this.Indices.Count += 6;
			if (flip)
			{
				this.Indices[this.Indices.Count - 6] = (ushort)count;
				this.Indices[this.Indices.Count - 5] = (ushort)(count + 2);
				this.Indices[this.Indices.Count - 4] = (ushort)(count + 1);
				this.Indices[this.Indices.Count - 3] = (ushort)(count + 2);
				this.Indices[this.Indices.Count - 2] = (ushort)(count + 3);
				this.Indices[this.Indices.Count - 1] = (ushort)(count + 1);
				return;
			}
			this.Indices[this.Indices.Count - 6] = (ushort)count;
			this.Indices[this.Indices.Count - 5] = (ushort)(count + 1);
			this.Indices[this.Indices.Count - 4] = (ushort)(count + 2);
			this.Indices[this.Indices.Count - 3] = (ushort)(count + 2);
			this.Indices[this.Indices.Count - 2] = (ushort)(count + 1);
			this.Indices[this.Indices.Count - 1] = (ushort)(count + 3);
		}

		// Token: 0x04000F55 RID: 3925
		public DynamicArray<BlockMeshVertex> Vertices = new DynamicArray<BlockMeshVertex>();

		// Token: 0x04000F56 RID: 3926
		public DynamicArray<ushort> Indices = new DynamicArray<ushort>();

		// Token: 0x04000F57 RID: 3927
		public DynamicArray<sbyte> Sides;

		// Token: 0x02000647 RID: 1607
		public struct InternalVertex
		{
			// Token: 0x04002124 RID: 8484
			public Vector3 Position;

			// Token: 0x04002125 RID: 8485
			public Vector3 Normal;

			// Token: 0x04002126 RID: 8486
			public Vector2 TextureCoordinate;
		}
	}
}
