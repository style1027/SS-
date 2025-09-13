using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Xml;
using System.Xml.Linq;
using Engine.Graphics;

namespace Engine.Media
{
	// Token: 0x020000FC RID: 252
	public static class Collada
	{
		// Token: 0x060009C5 RID: 2501 RVA: 0x00030A08 File Offset: 0x0002EC08
		public static bool IsColladaStream(Stream stream)
		{
			bool flag = stream == null;
			if (flag)
			{
				throw new ArgumentNullException("stream");
			}
			bool result = false;
			long position = stream.Position;
			try
			{
				XmlReader xmlReader = XmlReader.Create(stream, new XmlReaderSettings
				{
					IgnoreComments = true,
					IgnoreWhitespace = true
				});
				while (xmlReader.Read())
				{
					bool flag2 = xmlReader.NodeType == XmlNodeType.Element;
					if (flag2)
					{
						bool flag3 = xmlReader.LocalName == "COLLADA";
						if (flag3)
						{
							result = true;
						}
						break;
					}
				}
			}
			catch (XmlException)
			{
			}
			stream.Position = position;
			return result;
		}

		// Token: 0x060009C6 RID: 2502 RVA: 0x00030AB4 File Offset: 0x0002ECB4
		public static ModelData Load(Stream stream)
		{
			ModelData modelData = new ModelData();
			Collada.ColladaRoot colladaRoot = new Collada.ColladaRoot(XElement.Load(stream));
			bool flag = colladaRoot.Scene.VisualScene.Nodes.Count > 1;
			if (flag)
			{
				ModelBoneData modelBoneData = new ModelBoneData();
				modelData.Bones.Add(modelBoneData);
				modelBoneData.ParentBoneIndex = -1;
				modelBoneData.Name = string.Empty;
				modelBoneData.Transform = Matrix.Identity;
				foreach (Collada.ColladaNode node in colladaRoot.Scene.VisualScene.Nodes)
				{
					Collada.LoadNode(modelData, modelBoneData, node, Matrix.CreateScale(colladaRoot.Asset.Meter));
				}
			}
			else
			{
				foreach (Collada.ColladaNode node2 in colladaRoot.Scene.VisualScene.Nodes)
				{
					Collada.LoadNode(modelData, null, node2, Matrix.CreateScale(colladaRoot.Asset.Meter));
				}
			}
			foreach (ModelBuffersData buffer in modelData.Buffers)
			{
				Collada.IndexVertices(buffer.VertexDeclaration.VertexStride, buffer.Vertices, out buffer.Vertices, out buffer.Indices);
			}
			return modelData;
		}

		// Token: 0x060009C7 RID: 2503 RVA: 0x00030C68 File Offset: 0x0002EE68
		private static ModelBoneData LoadNode(ModelData data, ModelBoneData parentBoneData, Collada.ColladaNode node, Matrix transform)
		{
			ModelBoneData modelBoneData = new ModelBoneData();
			data.Bones.Add(modelBoneData);
			modelBoneData.ParentBoneIndex = ((parentBoneData != null) ? data.Bones.IndexOf(parentBoneData) : -1);
			modelBoneData.Name = node.Name;
			modelBoneData.Transform = node.Transform * transform;
			foreach (Collada.ColladaNode node2 in node.Nodes)
			{
				Collada.LoadNode(data, modelBoneData, node2, Matrix.Identity);
			}
			foreach (Collada.ColladaGeometry geometry in node.Geometries)
			{
				Collada.LoadGeometry(data, modelBoneData, geometry);
			}
			return modelBoneData;
		}

		// Token: 0x060009C8 RID: 2504 RVA: 0x00030D64 File Offset: 0x0002EF64
		private static ModelMeshData LoadGeometry(ModelData data, ModelBoneData parentBoneData, Collada.ColladaGeometry geometry)
		{
			ModelMeshData modelMeshData = new ModelMeshData();
			data.Meshes.Add(modelMeshData);
			modelMeshData.Name = parentBoneData.Name;
			modelMeshData.ParentBoneIndex = data.Bones.IndexOf(parentBoneData);
			bool flag = false;
			foreach (Collada.ColladaPolygons polygon in geometry.Mesh.Polygons)
			{
				ModelMeshPartData modelMeshPartData = Collada.LoadPolygons(data, polygon);
				modelMeshData.MeshParts.Add(modelMeshPartData);
				modelMeshData.BoundingBox = (flag ? BoundingBox.Union(modelMeshData.BoundingBox, modelMeshPartData.BoundingBox) : modelMeshPartData.BoundingBox);
				flag = true;
			}
			return modelMeshData;
		}

		// Token: 0x060009C9 RID: 2505 RVA: 0x00030E34 File Offset: 0x0002F034
		private static ModelMeshPartData LoadPolygons(ModelData data, Collada.ColladaPolygons polygons)
		{
			ModelMeshPartData modelMeshPartData = new ModelMeshPartData();
			int num = 0;
			Dictionary<VertexElement, Collada.ColladaInput> dictionary = new Dictionary<VertexElement, Collada.ColladaInput>();
			foreach (Collada.ColladaInput input in polygons.Inputs)
			{
				string str = (input.Set == 0) ? string.Empty : input.Set.ToString(CultureInfo.InvariantCulture);
				bool flag2 = input.Semantic == "POSITION";
				if (flag2)
				{
					dictionary[new VertexElement(num, VertexElementFormat.Vector3, "POSITION" + str)] = input;
					num += 12;
				}
				else
				{
					bool flag3 = input.Semantic == "NORMAL";
					if (flag3)
					{
						dictionary[new VertexElement(num, VertexElementFormat.Vector3, "NORMAL" + str)] = input;
						num += 12;
					}
					else
					{
						bool flag4 = input.Semantic == "TEXCOORD";
						if (flag4)
						{
							dictionary[new VertexElement(num, VertexElementFormat.Vector2, "TEXCOORD" + str)] = input;
							num += 8;
						}
						else
						{
							bool flag5 = input.Semantic == "COLOR";
							if (flag5)
							{
								dictionary[new VertexElement(num, VertexElementFormat.NormalizedByte4, "COLOR" + str)] = input;
								num += 4;
							}
						}
					}
				}
			}
			VertexDeclaration vertexDeclaration = new VertexDeclaration(dictionary.Keys.ToArray<VertexElement>());
			ModelBuffersData modelBuffersData = data.Buffers.FirstOrDefault((ModelBuffersData vd) => vd.VertexDeclaration == vertexDeclaration);
			bool flag6 = modelBuffersData == null;
			if (flag6)
			{
				modelBuffersData = new ModelBuffersData();
				data.Buffers.Add(modelBuffersData);
				modelBuffersData.VertexDeclaration = vertexDeclaration;
			}
			modelMeshPartData.BuffersDataIndex = data.Buffers.IndexOf(modelBuffersData);
			int num2 = polygons.P.Count / polygons.Inputs.Count;
			List<int> list = new List<int>();
			bool flag7 = polygons.VCount.Count == 0;
			if (flag7)
			{
				int num3 = 0;
				for (int i = 0; i < num2 / 3; i++)
				{
					list.Add(num3);
					list.Add(num3 + 2);
					list.Add(num3 + 1);
					num3 += 3;
				}
			}
			else
			{
				int num4 = 0;
				foreach (int num17 in polygons.VCount)
				{
					int num18 = num17;
					if (num18 != 3)
					{
						if (num18 != 4)
						{
							throw new NotSupportedException("Collada polygons with less than 3 or more than 4 vertices are not supported.");
						}
						list.Add(num4);
						list.Add(num4 + 2);
						list.Add(num4 + 1);
						list.Add(num4 + 2);
						list.Add(num4);
						list.Add(num4 + 3);
						num4 += 4;
					}
					else
					{
						list.Add(num4);
						list.Add(num4 + 2);
						list.Add(num4 + 1);
						num4 += 3;
					}
				}
			}
			int vertexStride = modelBuffersData.VertexDeclaration.VertexStride;
			int num5 = modelBuffersData.Vertices.Length;
			modelBuffersData.Vertices = Collada.ExtendArray<byte>(modelBuffersData.Vertices, list.Count * vertexStride);
			using (BinaryWriter binaryWriter = new BinaryWriter(new MemoryStream(modelBuffersData.Vertices, num5, list.Count * vertexStride)))
			{
				bool flag = false;
				foreach (KeyValuePair<VertexElement, Collada.ColladaInput> item in dictionary)
				{
					VertexElement key = item.Key;
					Collada.ColladaInput value = item.Value;
					bool flag8 = key.Semantic.StartsWith("POSITION");
					if (flag8)
					{
						for (int j = 0; j < list.Count; j++)
						{
							float[] array = value.Source.Accessor.Source.Array;
							int offset = value.Source.Accessor.Offset;
							int stride = value.Source.Accessor.Stride;
							int num6 = polygons.P[list[j] * polygons.Inputs.Count + value.Offset];
							binaryWriter.BaseStream.Position = (long)(j * vertexStride + key.Offset);
							float num7 = array[offset + stride * num6];
							float num8 = array[offset + stride * num6 + 1];
							float num9 = array[offset + stride * num6 + 2];
							modelMeshPartData.BoundingBox = (flag ? BoundingBox.Union(modelMeshPartData.BoundingBox, new Vector3(num7, num8, num9)) : new BoundingBox(num7, num8, num9, num7, num8, num9));
							flag = true;
							binaryWriter.Write(num7);
							binaryWriter.Write(num8);
							binaryWriter.Write(num9);
						}
					}
					else
					{
						bool flag9 = key.Semantic.StartsWith("NORMAL");
						if (flag9)
						{
							for (int k = 0; k < list.Count; k++)
							{
								float[] array2 = value.Source.Accessor.Source.Array;
								int offset2 = value.Source.Accessor.Offset;
								int stride2 = value.Source.Accessor.Stride;
								int num10 = polygons.P[list[k] * polygons.Inputs.Count + value.Offset];
								binaryWriter.BaseStream.Position = (long)(k * vertexStride + key.Offset);
								float num11 = array2[offset2 + stride2 * num10];
								float num12 = array2[offset2 + stride2 * num10 + 1];
								float num13 = array2[offset2 + stride2 * num10 + 2];
								float num14 = 1f / MathUtils.Sqrt(num11 * num11 + num12 * num12 + num13 * num13);
								binaryWriter.Write(num14 * num11);
								binaryWriter.Write(num14 * num12);
								binaryWriter.Write(num14 * num13);
							}
						}
						else
						{
							bool flag10 = key.Semantic.StartsWith("TEXCOORD");
							if (flag10)
							{
								for (int l = 0; l < list.Count; l++)
								{
									float[] array3 = value.Source.Accessor.Source.Array;
									int offset3 = value.Source.Accessor.Offset;
									int stride3 = value.Source.Accessor.Stride;
									int num15 = polygons.P[list[l] * polygons.Inputs.Count + value.Offset];
									binaryWriter.BaseStream.Position = (long)(l * vertexStride + key.Offset);
									binaryWriter.Write(array3[offset3 + stride3 * num15]);
									binaryWriter.Write(1f - array3[offset3 + stride3 * num15 + 1]);
								}
							}
							else
							{
								bool flag11 = !key.Semantic.StartsWith("COLOR");
								if (flag11)
								{
									throw new Exception();
								}
								for (int m = 0; m < list.Count; m++)
								{
									float[] array4 = value.Source.Accessor.Source.Array;
									int offset4 = value.Source.Accessor.Offset;
									int stride4 = value.Source.Accessor.Stride;
									int num16 = polygons.P[list[m] * polygons.Inputs.Count + value.Offset];
									binaryWriter.BaseStream.Position = (long)(m * vertexStride + key.Offset);
									Color color = new Color(array4[offset4 + stride4 * num16], array4[offset4 + stride4 * num16 + 1], array4[offset4 + stride4 * num16 + 2], array4[offset4 + stride4 * num16 + 3]);
									binaryWriter.Write(color.PackedValue);
								}
							}
						}
					}
				}
			}
			modelMeshPartData.StartIndex = num5 / vertexStride;
			modelMeshPartData.IndicesCount = list.Count;
			return modelMeshPartData;
		}

		// Token: 0x060009CA RID: 2506 RVA: 0x00031728 File Offset: 0x0002F928
		private static T[] ExtendArray<T>(T[] array, int extensionLength)
		{
			T[] array2 = new T[array.Length + extensionLength];
			Array.Copy(array, array2, array.Length);
			return array2;
		}

		// Token: 0x060009CB RID: 2507 RVA: 0x00031754 File Offset: 0x0002F954
		private static void IndexVertices(int vertexStride, byte[] vertices, out byte[] resultVertices, out byte[] resultIndices)
		{
			int num = vertices.Length / vertexStride;
			Dictionary<Collada.Vertex, ushort> dictionary = new Dictionary<Collada.Vertex, ushort>();
			resultIndices = new byte[2 * num];
			for (int i = 0; i < num; i++)
			{
				Collada.Vertex key = new Collada.Vertex(vertices, i * vertexStride, vertexStride);
				ushort value;
				bool flag = !dictionary.TryGetValue(key, out value);
				if (flag)
				{
					value = (ushort)dictionary.Count;
					dictionary.Add(key, value);
				}
				resultIndices[i * 2] = (byte)value;
				resultIndices[i * 2 + 1] = (byte)(value >> 8);
			}
			resultVertices = new byte[dictionary.Count * vertexStride];
			foreach (KeyValuePair<Collada.Vertex, ushort> item in dictionary)
			{
				Collada.Vertex key2 = item.Key;
				ushort value2 = item.Value;
				Array.Copy(key2.Data, key2.Start, resultVertices, (int)value2 * vertexStride, key2.Count);
			}
		}

		// Token: 0x02000197 RID: 407
		private struct Vertex : IEquatable<Collada.Vertex>
		{
			// Token: 0x06000D8E RID: 3470 RVA: 0x00042040 File Offset: 0x00040240
			public Vertex(byte[] data, int start, int count)
			{
				this.Data = data;
				this.Start = start;
				this.Count = count;
				this.m_hashCode = 0;
				for (int i = 0; i < this.Count; i++)
				{
					this.m_hashCode += (7919 * i + 977) * (int)this.Data[i + this.Start];
				}
			}

			// Token: 0x06000D8F RID: 3471 RVA: 0x000420AC File Offset: 0x000402AC
			public bool Equals(Collada.Vertex other)
			{
				bool flag = this.m_hashCode != other.m_hashCode || this.Data.Length != other.Data.Length;
				bool result;
				if (flag)
				{
					result = false;
				}
				else
				{
					for (int i = 0; i < this.Count; i++)
					{
						bool flag2 = this.Data[i + this.Start] != other.Data[i + other.Start];
						if (flag2)
						{
							return false;
						}
					}
					result = true;
				}
				return result;
			}

			// Token: 0x06000D90 RID: 3472 RVA: 0x00042134 File Offset: 0x00040334
			public override bool Equals(object obj)
			{
				bool flag = !(obj is Color);
				return !flag && this.Equals((Color)obj);
			}

			// Token: 0x06000D91 RID: 3473 RVA: 0x00042174 File Offset: 0x00040374
			public override int GetHashCode()
			{
				return this.m_hashCode;
			}

			// Token: 0x040006E7 RID: 1767
			public byte[] Data;

			// Token: 0x040006E8 RID: 1768
			public int Start;

			// Token: 0x040006E9 RID: 1769
			public int Count;

			// Token: 0x040006EA RID: 1770
			private int m_hashCode;
		}

		// Token: 0x02000198 RID: 408
		private class Asset
		{
			// Token: 0x06000D92 RID: 3474 RVA: 0x0004218C File Offset: 0x0004038C
			public Asset(XElement node)
			{
				XElement xElement = node.Element(Collada.ColladaRoot.Namespace + "unit");
				bool flag = xElement != null;
				if (flag)
				{
					XAttribute xAttribute = xElement.Attribute("meter");
					bool flag2 = xAttribute != null;
					if (flag2)
					{
						this.Meter = float.Parse(xAttribute.Value, CultureInfo.InvariantCulture);
					}
				}
			}

			// Token: 0x040006EB RID: 1771
			public readonly float Meter = 1f;
		}

		// Token: 0x02000199 RID: 409
		private class ColladaRoot
		{
			// Token: 0x06000D93 RID: 3475 RVA: 0x00042200 File Offset: 0x00040400
			public ColladaRoot(XElement node)
			{
				this.Asset = new Collada.Asset(node.Element(Collada.ColladaRoot.Namespace + "asset"));
				foreach (XElement item in node.Elements(Collada.ColladaRoot.Namespace + "library_geometries"))
				{
					this.LibraryGeometries.Add(new Collada.ColladaLibraryGeometries(this, item));
				}
				foreach (XElement item2 in node.Elements(Collada.ColladaRoot.Namespace + "library_visual_scenes"))
				{
					this.LibraryVisualScenes.Add(new Collada.ColladaLibraryVisualScenes(this, item2));
				}
				this.Scene = new Collada.ColladaScene(this, node.Element(Collada.ColladaRoot.Namespace + "scene"));
			}

			// Token: 0x040006EC RID: 1772
			public static readonly XNamespace Namespace = "http://www.collada.org/2005/11/COLLADASchema";

			// Token: 0x040006ED RID: 1773
			public readonly Dictionary<string, Collada.ColladaNameId> ObjectsById = new Dictionary<string, Collada.ColladaNameId>();

			// Token: 0x040006EE RID: 1774
			public readonly Collada.Asset Asset;

			// Token: 0x040006EF RID: 1775
			public readonly List<Collada.ColladaLibraryGeometries> LibraryGeometries = new List<Collada.ColladaLibraryGeometries>();

			// Token: 0x040006F0 RID: 1776
			public readonly List<Collada.ColladaLibraryVisualScenes> LibraryVisualScenes = new List<Collada.ColladaLibraryVisualScenes>();

			// Token: 0x040006F1 RID: 1777
			public readonly Collada.ColladaScene Scene;
		}

		// Token: 0x0200019A RID: 410
		private class ColladaNameId
		{
			// Token: 0x06000D95 RID: 3477 RVA: 0x00042348 File Offset: 0x00040548
			public ColladaNameId(Collada.ColladaRoot collada, XElement node, string idPostfix = "")
			{
				XAttribute xAttribute = node.Attribute("id");
				bool flag = xAttribute != null;
				if (flag)
				{
					this.Id = xAttribute.Value + idPostfix;
					collada.ObjectsById.Add(this.Id, this);
				}
				XAttribute xAttribute2 = node.Attribute("name");
				bool flag2 = xAttribute2 != null;
				if (flag2)
				{
					this.Name = xAttribute2.Value;
				}
			}

			// Token: 0x040006F2 RID: 1778
			public string Id;

			// Token: 0x040006F3 RID: 1779
			public string Name;
		}

		// Token: 0x0200019B RID: 411
		private class ColladaLibraryVisualScenes
		{
			// Token: 0x06000D96 RID: 3478 RVA: 0x000423C4 File Offset: 0x000405C4
			public ColladaLibraryVisualScenes(Collada.ColladaRoot collada, XElement node)
			{
				foreach (XElement item in node.Elements(Collada.ColladaRoot.Namespace + "visual_scene"))
				{
					this.VisualScenes.Add(new Collada.ColladaVisualScene(collada, item));
				}
			}

			// Token: 0x040006F4 RID: 1780
			public List<Collada.ColladaVisualScene> VisualScenes = new List<Collada.ColladaVisualScene>();
		}

		// Token: 0x0200019C RID: 412
		private class ColladaLibraryGeometries
		{
			// Token: 0x06000D97 RID: 3479 RVA: 0x00042444 File Offset: 0x00040644
			public ColladaLibraryGeometries(Collada.ColladaRoot collada, XElement node)
			{
				foreach (XElement item in node.Elements(Collada.ColladaRoot.Namespace + "geometry"))
				{
					this.Geometries.Add(new Collada.ColladaGeometry(collada, item));
				}
			}

			// Token: 0x040006F5 RID: 1781
			public List<Collada.ColladaGeometry> Geometries = new List<Collada.ColladaGeometry>();
		}

		// Token: 0x0200019D RID: 413
		private class ColladaScene
		{
			// Token: 0x06000D98 RID: 3480 RVA: 0x000424C4 File Offset: 0x000406C4
			public ColladaScene(Collada.ColladaRoot collada, XElement node)
			{
				XElement xElement = node.Element(Collada.ColladaRoot.Namespace + "instance_visual_scene");
				this.VisualScene = (Collada.ColladaVisualScene)collada.ObjectsById[xElement.Attribute("url").Value.Substring(1) + "-ColladaVisualScene"];
			}

			// Token: 0x040006F6 RID: 1782
			public Collada.ColladaVisualScene VisualScene;
		}

		// Token: 0x0200019E RID: 414
		private class ColladaVisualScene : Collada.ColladaNameId
		{
			// Token: 0x06000D99 RID: 3481 RVA: 0x0004252C File Offset: 0x0004072C
			public ColladaVisualScene(Collada.ColladaRoot collada, XElement node) : base(collada, node, "-ColladaVisualScene")
			{
				foreach (XElement item in node.Elements(Collada.ColladaRoot.Namespace + "node"))
				{
					this.Nodes.Add(new Collada.ColladaNode(collada, item));
				}
			}

			// Token: 0x040006F7 RID: 1783
			public List<Collada.ColladaNode> Nodes = new List<Collada.ColladaNode>();
		}

		// Token: 0x0200019F RID: 415
		private class ColladaNode : Collada.ColladaNameId
		{
			// Token: 0x06000D9A RID: 3482 RVA: 0x000425B4 File Offset: 0x000407B4
			public ColladaNode(Collada.ColladaRoot collada, XElement node) : base(collada, node, "")
			{
				foreach (XElement item in node.Elements())
				{
					bool flag = item.Name == Collada.ColladaRoot.Namespace + "matrix";
					if (flag)
					{
						float[] array = (from s in item.Value.Split(null, StringSplitOptions.RemoveEmptyEntries)
						select float.Parse(s, CultureInfo.InvariantCulture)).ToArray<float>();
						this.Transform = Matrix.Transpose(new Matrix(array[0], array[1], array[2], array[3], array[4], array[5], array[6], array[7], array[8], array[9], array[10], array[11], array[12], array[13], array[14], array[15])) * this.Transform;
					}
					else
					{
						bool flag2 = item.Name == Collada.ColladaRoot.Namespace + "translate";
						if (flag2)
						{
							float[] array2 = (from s in item.Value.Split(null, StringSplitOptions.RemoveEmptyEntries)
							select float.Parse(s, CultureInfo.InvariantCulture)).ToArray<float>();
							this.Transform = Matrix.CreateTranslation(array2[0], array2[1], array2[2]) * this.Transform;
						}
						else
						{
							bool flag3 = item.Name == Collada.ColladaRoot.Namespace + "rotate";
							if (flag3)
							{
								float[] array3 = (from s in item.Value.Split(null, StringSplitOptions.RemoveEmptyEntries)
								select float.Parse(s, CultureInfo.InvariantCulture)).ToArray<float>();
								this.Transform = Matrix.CreateFromAxisAngle(new Vector3(array3[0], array3[1], array3[2]), MathUtils.DegToRad(array3[3])) * this.Transform;
							}
							else
							{
								bool flag4 = item.Name == Collada.ColladaRoot.Namespace + "scale";
								if (flag4)
								{
									float[] array4 = (from s in item.Value.Split(null, StringSplitOptions.RemoveEmptyEntries)
									select float.Parse(s, CultureInfo.InvariantCulture)).ToArray<float>();
									this.Transform = Matrix.CreateScale(array4[0], array4[1], array4[2]) * this.Transform;
								}
							}
						}
					}
				}
				foreach (XElement item2 in node.Elements(Collada.ColladaRoot.Namespace + "node"))
				{
					this.Nodes.Add(new Collada.ColladaNode(collada, item2));
				}
				foreach (XElement item3 in node.Elements(Collada.ColladaRoot.Namespace + "instance_geometry"))
				{
					this.Geometries.Add((Collada.ColladaGeometry)collada.ObjectsById[item3.Attribute("url").Value.Substring(1)]);
				}
			}

			// Token: 0x040006F8 RID: 1784
			public Matrix Transform = Matrix.Identity;

			// Token: 0x040006F9 RID: 1785
			public List<Collada.ColladaNode> Nodes = new List<Collada.ColladaNode>();

			// Token: 0x040006FA RID: 1786
			public List<Collada.ColladaGeometry> Geometries = new List<Collada.ColladaGeometry>();
		}

		// Token: 0x020001A0 RID: 416
		private class ColladaGeometry : Collada.ColladaNameId
		{
			// Token: 0x06000D9B RID: 3483 RVA: 0x0004297C File Offset: 0x00040B7C
			public ColladaGeometry(Collada.ColladaRoot collada, XElement node) : base(collada, node, "")
			{
				XElement xElement = node.Element(Collada.ColladaRoot.Namespace + "mesh");
				bool flag = xElement != null;
				if (flag)
				{
					this.Mesh = new Collada.ColladaMesh(collada, xElement);
				}
			}

			// Token: 0x040006FB RID: 1787
			public Collada.ColladaMesh Mesh;
		}

		// Token: 0x020001A1 RID: 417
		private class ColladaMesh
		{
			// Token: 0x06000D9C RID: 3484 RVA: 0x000429C8 File Offset: 0x00040BC8
			public ColladaMesh(Collada.ColladaRoot collada, XElement node)
			{
				foreach (XElement item in node.Elements(Collada.ColladaRoot.Namespace + "source"))
				{
					this.Sources.Add(new Collada.ColladaSource(collada, item));
				}
				XElement node2 = node.Element(Collada.ColladaRoot.Namespace + "vertices");
				this.Vertices = new Collada.ColladaVertices(collada, node2);
				foreach (XElement item2 in node.Elements(Collada.ColladaRoot.Namespace + "polygons").Concat(node.Elements(Collada.ColladaRoot.Namespace + "polylist")).Concat(node.Elements(Collada.ColladaRoot.Namespace + "triangles")))
				{
					this.Polygons.Add(new Collada.ColladaPolygons(collada, item2));
				}
			}

			// Token: 0x040006FC RID: 1788
			public List<Collada.ColladaSource> Sources = new List<Collada.ColladaSource>();

			// Token: 0x040006FD RID: 1789
			public Collada.ColladaVertices Vertices;

			// Token: 0x040006FE RID: 1790
			public List<Collada.ColladaPolygons> Polygons = new List<Collada.ColladaPolygons>();
		}

		// Token: 0x020001A2 RID: 418
		private class ColladaSource : Collada.ColladaNameId
		{
			// Token: 0x06000D9D RID: 3485 RVA: 0x00042B08 File Offset: 0x00040D08
			public ColladaSource(Collada.ColladaRoot collada, XElement node) : base(collada, node, "")
			{
				XElement xElement = node.Element(Collada.ColladaRoot.Namespace + "float_array");
				bool flag = xElement != null;
				if (flag)
				{
					this.FloatArray = new Collada.ColladaFloatArray(collada, xElement);
				}
				XElement xElement2 = node.Element(Collada.ColladaRoot.Namespace + "technique_common");
				bool flag2 = xElement2 != null;
				if (flag2)
				{
					XElement xElement3 = xElement2.Element(Collada.ColladaRoot.Namespace + "accessor");
					bool flag3 = xElement3 != null;
					if (flag3)
					{
						this.Accessor = new Collada.ColladaAccessor(collada, xElement3);
					}
				}
			}

			// Token: 0x040006FF RID: 1791
			public Collada.ColladaFloatArray FloatArray;

			// Token: 0x04000700 RID: 1792
			public Collada.ColladaAccessor Accessor;
		}

		// Token: 0x020001A3 RID: 419
		private class ColladaFloatArray : Collada.ColladaNameId
		{
			// Token: 0x06000D9E RID: 3486 RVA: 0x00042BA4 File Offset: 0x00040DA4
			public ColladaFloatArray(Collada.ColladaRoot collada, XElement node) : base(collada, node, "")
			{
				this.Array = (from s in node.Value.Split(null, StringSplitOptions.RemoveEmptyEntries)
				select float.Parse(s, CultureInfo.InvariantCulture)).ToArray<float>();
			}

			// Token: 0x04000701 RID: 1793
			public float[] Array;
		}

		// Token: 0x020001A4 RID: 420
		private class ColladaAccessor
		{
			// Token: 0x06000D9F RID: 3487 RVA: 0x00042BFC File Offset: 0x00040DFC
			public ColladaAccessor(Collada.ColladaRoot collada, XElement node)
			{
				this.Source = (Collada.ColladaFloatArray)collada.ObjectsById[node.Attribute("source").Value.Substring(1)];
				XAttribute xAttribute = node.Attribute("offset");
				bool flag = xAttribute != null;
				if (flag)
				{
					this.Offset = int.Parse(xAttribute.Value, CultureInfo.InvariantCulture);
				}
				XAttribute xAttribute2 = node.Attribute("stride");
				bool flag2 = xAttribute2 != null;
				if (flag2)
				{
					this.Stride = int.Parse(xAttribute2.Value, CultureInfo.InvariantCulture);
				}
			}

			// Token: 0x04000702 RID: 1794
			public Collada.ColladaFloatArray Source;

			// Token: 0x04000703 RID: 1795
			public int Offset;

			// Token: 0x04000704 RID: 1796
			public int Stride = 1;
		}

		// Token: 0x020001A5 RID: 421
		private class ColladaVertices : Collada.ColladaNameId
		{
			// Token: 0x06000DA0 RID: 3488 RVA: 0x00042CAC File Offset: 0x00040EAC
			public ColladaVertices(Collada.ColladaRoot collada, XElement node) : base(collada, node, "")
			{
				XElement xElement = node.Element(Collada.ColladaRoot.Namespace + "input");
				this.Semantic = xElement.Attribute("semantic").Value;
				this.Source = (Collada.ColladaSource)collada.ObjectsById[xElement.Attribute("source").Value.Substring(1)];
			}

			// Token: 0x04000705 RID: 1797
			public string Semantic;

			// Token: 0x04000706 RID: 1798
			public Collada.ColladaSource Source;
		}

		// Token: 0x020001A6 RID: 422
		private class ColladaPolygons
		{
			// Token: 0x06000DA1 RID: 3489 RVA: 0x00042D2C File Offset: 0x00040F2C
			public ColladaPolygons(Collada.ColladaRoot collada, XElement node)
			{
				foreach (XElement item in node.Elements(Collada.ColladaRoot.Namespace + "input"))
				{
					this.Inputs.Add(new Collada.ColladaInput(collada, item));
				}
				foreach (XElement item2 in node.Elements(Collada.ColladaRoot.Namespace + "vcount"))
				{
					this.VCount.AddRange(from s in item2.Value.Split(null, StringSplitOptions.RemoveEmptyEntries)
					select int.Parse(s, CultureInfo.InvariantCulture));
				}
				foreach (XElement item3 in node.Elements(Collada.ColladaRoot.Namespace + "p"))
				{
					this.P.AddRange(from s in item3.Value.Split(null, StringSplitOptions.RemoveEmptyEntries)
					select int.Parse(s, CultureInfo.InvariantCulture));
				}
			}

			// Token: 0x04000707 RID: 1799
			public List<Collada.ColladaInput> Inputs = new List<Collada.ColladaInput>();

			// Token: 0x04000708 RID: 1800
			public List<int> VCount = new List<int>();

			// Token: 0x04000709 RID: 1801
			public List<int> P = new List<int>();
		}

		// Token: 0x020001A7 RID: 423
		private class ColladaInput
		{
			// Token: 0x06000DA2 RID: 3490 RVA: 0x00042ED4 File Offset: 0x000410D4
			public ColladaInput(Collada.ColladaRoot collada, XElement node)
			{
				this.Offset = int.Parse(node.Attribute("offset").Value, CultureInfo.InvariantCulture);
				this.Semantic = node.Attribute("semantic").Value;
				XAttribute xAttribute = node.Attribute("set");
				bool flag = xAttribute != null;
				if (flag)
				{
					this.Set = int.Parse(xAttribute.Value, CultureInfo.InvariantCulture);
				}
				Collada.ColladaNameId colladaNameId = collada.ObjectsById[node.Attribute("source").Value.Substring(1)];
				bool flag2 = colladaNameId is Collada.ColladaVertices;
				if (flag2)
				{
					Collada.ColladaVertices colladaVertices = (Collada.ColladaVertices)colladaNameId;
					this.Source = colladaVertices.Source;
					this.Semantic = colladaVertices.Semantic;
				}
				else
				{
					this.Source = (Collada.ColladaSource)colladaNameId;
				}
			}

			// Token: 0x0400070A RID: 1802
			public int Offset;

			// Token: 0x0400070B RID: 1803
			public string Semantic;

			// Token: 0x0400070C RID: 1804
			public int Set;

			// Token: 0x0400070D RID: 1805
			public Collada.ColladaSource Source;
		}
	}
}
