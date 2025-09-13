using System;
using System.Collections.Generic;
using System.IO;
using Engine;
using Engine.Graphics;

namespace Game
{
	// Token: 0x0200015B RID: 347
	public class ObjModelReader
	{
		// Token: 0x06000719 RID: 1817 RVA: 0x0002AF6C File Offset: 0x0002916C
		static ObjModelReader()
		{
			ObjModelReader.FaceMap.Add(4, new List<int>
			{
				0,
				2,
				1
			});
			ObjModelReader.FaceMap.Add(5, new List<int>
			{
				0,
				2,
				1
			});
			ObjModelReader.FaceMap.Add(2, new List<int>
			{
				0,
				2,
				1
			});
			ObjModelReader.FaceMap.Add(3, new List<int>
			{
				0,
				2,
				1
			});
			ObjModelReader.FaceMap.Add(0, new List<int>
			{
				0,
				2,
				1
			});
			ObjModelReader.FaceMap.Add(1, new List<int>
			{
				0,
				2,
				1
			});
		}

		// Token: 0x0600071A RID: 1818 RVA: 0x0002B064 File Offset: 0x00029264
		public static ObjModel Load(Stream stream)
		{
			Dictionary<string, ObjModelReader.ObjMesh> Meshes = new Dictionary<string, ObjModelReader.ObjMesh>();
			Dictionary<string, string> TexturePaths = new Dictionary<string, string>();
			List<ObjModelReader.ObjPosition> objPositions = new List<ObjModelReader.ObjPosition>();
			List<ObjModelReader.ObjTexCood> objTexCoods = new List<ObjModelReader.ObjTexCood>();
			List<ObjModelReader.ObjNormal> objNormals = new List<ObjModelReader.ObjNormal>();
			try
			{
				StreamReader streamReader = new StreamReader(stream);
				ObjModelReader.ObjMesh objMesh = null;
				string CurrentTkey = null;
				while (!streamReader.EndOfStream)
				{
					string line = streamReader.ReadLine();
					string[] spl = line.Split(new char[]
					{
						'\t',
						' '
					}, StringSplitOptions.None);
					string text = spl[0];
					if (text != null)
					{
						int length = text.Length;
						if (length != 1)
						{
							if (length != 2)
							{
								if (length == 6)
								{
									char c = text[0];
									if (c != 'm')
									{
										if (c == 'u')
										{
											if (text == "usemtl")
											{
												if (TexturePaths.TryGetValue(spl[1], out CurrentTkey))
												{
												}
											}
										}
									}
									else if (text == "mtllib")
									{
										MtllibStruct mtllibStruct = ContentManager.Get<MtllibStruct>(spl[1], null);
										TexturePaths = mtllibStruct.TexturePaths;
									}
								}
							}
							else
							{
								char c = text[1];
								if (c != 'n')
								{
									if (c == 't')
									{
										if (text == "vt")
										{
											objTexCoods.Add(new ObjModelReader.ObjTexCood(spl[1], spl[2]));
										}
									}
								}
								else if (text == "vn")
								{
									objNormals.Add(new ObjModelReader.ObjNormal(spl[1], spl[2], spl[3]));
								}
							}
						}
						else
						{
							char c = text[0];
							if (c != 'f')
							{
								ObjModelReader.ObjMesh mesh;
								if (c != 'o')
								{
									if (c == 'v')
									{
										objPositions.Add(new ObjModelReader.ObjPosition(spl[1], spl[2], spl[3]));
									}
								}
								else if (Meshes.TryGetValue(spl[1], out mesh))
								{
									objMesh = mesh;
								}
								else
								{
									objMesh = new ObjModelReader.ObjMesh(spl[1]);
									Meshes.Add(spl[1], objMesh);
								}
							}
							else
							{
								if (string.IsNullOrEmpty(CurrentTkey))
								{
									CurrentTkey = "Textures/NoneTexture";
								}
								objMesh.TexturePath = CurrentTkey;
								int SideCount = spl.Length - 1;
								if (SideCount != 3)
								{
									throw new Exception("模型必须为三角面");
								}
								int i = 0;
								int startCount = objMesh.Vertices.Count;
								while (++i < spl.Length)
								{
									string[] param = spl[i].Split(new char[]
									{
										'/'
									}, StringSplitOptions.None);
									if (param.Length != 3)
									{
										throw new Exception("面参数错误");
									}
									int pa = int.Parse(param[0]);
									int pb = int.Parse(param[1]);
									int pc = int.Parse(param[2]);
									ObjModelReader.ObjPosition objPosition = objPositions[pa - 1];
									ObjModelReader.ObjTexCood texCood = objTexCoods[pb - 1];
									ObjModelReader.ObjNormal objNormal = objNormals[pc - 1];
									int face = CellFace.Vector3ToFace(new Vector3(objNormal.x, objNormal.y, objNormal.z), 5);
									objMesh.Indices.Add((ushort)(startCount + ObjModelReader.FaceMap[face][i - 1]));
									objMesh.Vertices.Add(new ObjModelReader.ObjVertex
									{
										position = objPosition,
										objNormal = objNormal,
										texCood = texCood
									});
								}
							}
						}
					}
				}
			}
			finally
			{
				if (stream != null)
				{
					((IDisposable)stream).Dispose();
				}
			}
			return ObjModelReader.ObjMeshesToModel<ObjModel>(Meshes);
		}

		// Token: 0x0600071B RID: 1819 RVA: 0x0002B3D8 File Offset: 0x000295D8
		public static void AppendMesh(Model model, ModelBone rootBone, string texturepath, ObjModelReader.ObjMesh objMesh)
		{
			ModelBone modelBone = model.NewBone(objMesh.MeshName, (objMesh.MeshMatrix != null) ? objMesh.MeshMatrix.Value : Matrix.Identity, rootBone);
			if (objMesh.Vertices.Count > 0)
			{
				ModelMesh mesh = model.NewMesh(objMesh.MeshName, modelBone, objMesh.CalculateBoundingBox());
				VertexBuffer vertexBuffer = new VertexBuffer(new VertexDeclaration(new VertexElement[]
				{
					new VertexElement(0, VertexElementFormat.Vector3, VertexElementSemantic.Position),
					new VertexElement(12, VertexElementFormat.Vector3, VertexElementSemantic.Normal),
					new VertexElement(24, VertexElementFormat.Vector2, VertexElementSemantic.TextureCoordinate)
				}), objMesh.Vertices.Count);
				MemoryStream stream = new MemoryStream();
				MemoryStream stream2 = new MemoryStream();
				BinaryWriter binaryWriter = new BinaryWriter(stream);
				BinaryWriter binaryWriter2 = new BinaryWriter(stream2);
				for (int i = 0; i < objMesh.Vertices.Count; i++)
				{
					ObjModelReader.ObjVertex objVertex = objMesh.Vertices[i];
					binaryWriter.Write(objVertex.position.x);
					binaryWriter.Write(objVertex.position.y);
					binaryWriter.Write(objVertex.position.z);
					binaryWriter.Write(objVertex.objNormal.x);
					binaryWriter.Write(objVertex.objNormal.y);
					binaryWriter.Write(objVertex.objNormal.z);
					binaryWriter.Write(objVertex.texCood.tx);
					binaryWriter.Write(objVertex.texCood.ty);
				}
				for (int j = 0; j < objMesh.Indices.Count; j++)
				{
					binaryWriter2.Write(objMesh.Indices[j]);
				}
				byte[] vs = stream.ToArray();
				byte[] ins = stream2.ToArray();
				stream.Close();
				stream2.Close();
				vertexBuffer.SetData<ObjModelReader.ObjVertex>(objMesh.Vertices.Array, 0, objMesh.Vertices.Count, 0);
				vertexBuffer.Tag = vs;
				IndexBuffer indexBuffer = new IndexBuffer(IndexFormat.SixteenBits, objMesh.Indices.Count);
				indexBuffer.SetData<ushort>(objMesh.Indices.Array, 0, objMesh.Indices.Count, 0);
				indexBuffer.Tag = ins;
				ModelMeshPart modelMeshPart = mesh.NewMeshPart(vertexBuffer, indexBuffer, 0, objMesh.Indices.Count, objMesh.CalculateBoundingBox());
				modelMeshPart.TexturePath = objMesh.TexturePath;
				model.AddMesh(mesh);
			}
			foreach (ObjModelReader.ObjMesh objMesh2 in objMesh.ChildMeshes)
			{
				ObjModelReader.AppendMesh(model, modelBone, objMesh2.TexturePath, objMesh2);
			}
		}

		// Token: 0x0600071C RID: 1820 RVA: 0x0002B68C File Offset: 0x0002988C
		public static T ObjMeshesToModel<T>(Dictionary<string, ObjModelReader.ObjMesh> Meshes) where T : class
		{
			Type ctype = typeof(T);
			if (!ctype.IsSubclassOf(typeof(Model)))
			{
				throw new Exception("不能将" + ctype.Name + "转换为Model类型");
			}
			object iobj = Activator.CreateInstance(ctype);
			Model Model = iobj as Model;
			ModelBone rootBone = Model.NewBone("Object", Matrix.Identity, null);
			foreach (KeyValuePair<string, ObjModelReader.ObjMesh> c in Meshes)
			{
				ObjModelReader.AppendMesh(Model, rootBone, c.Key, c.Value);
			}
			return iobj as T;
		}

		// Token: 0x0400035B RID: 859
		public static Dictionary<int, List<int>> FaceMap = new Dictionary<int, List<int>>();

		// Token: 0x02000521 RID: 1313
		public struct ObjPosition
		{
			// Token: 0x06002BB5 RID: 11189 RVA: 0x00158FFB File Offset: 0x001571FB
			public ObjPosition(string x_, string y_, string z_)
			{
				this.x = float.Parse(x_);
				this.y = float.Parse(y_);
				this.z = float.Parse(z_);
			}

			// Token: 0x06002BB6 RID: 11190 RVA: 0x00159021 File Offset: 0x00157221
			public ObjPosition(float x_, float y_, float z_)
			{
				this.x = x_;
				this.y = y_;
				this.z = z_;
			}

			// Token: 0x04001D5C RID: 7516
			public float x;

			// Token: 0x04001D5D RID: 7517
			public float y;

			// Token: 0x04001D5E RID: 7518
			public float z;
		}

		// Token: 0x02000522 RID: 1314
		public struct ObjVertex
		{
			// Token: 0x04001D5F RID: 7519
			public ObjModelReader.ObjPosition position;

			// Token: 0x04001D60 RID: 7520
			public ObjModelReader.ObjNormal objNormal;

			// Token: 0x04001D61 RID: 7521
			public ObjModelReader.ObjTexCood texCood;
		}

		// Token: 0x02000523 RID: 1315
		public struct ObjNormal
		{
			// Token: 0x06002BB7 RID: 11191 RVA: 0x00159038 File Offset: 0x00157238
			public ObjNormal(string x_, string y_, string z_)
			{
				this.x = float.Parse(x_);
				this.y = float.Parse(y_);
				this.z = float.Parse(z_);
			}

			// Token: 0x06002BB8 RID: 11192 RVA: 0x0015905E File Offset: 0x0015725E
			public ObjNormal(float x_, float y_, float z_)
			{
				this.x = x_;
				this.y = y_;
				this.z = z_;
			}

			// Token: 0x04001D62 RID: 7522
			public float x;

			// Token: 0x04001D63 RID: 7523
			public float y;

			// Token: 0x04001D64 RID: 7524
			public float z;
		}

		// Token: 0x02000524 RID: 1316
		public struct ObjTexCood
		{
			// Token: 0x06002BB9 RID: 11193 RVA: 0x00159075 File Offset: 0x00157275
			public ObjTexCood(string tx_, string ty_)
			{
				this.tx = float.Parse(tx_);
				this.ty = float.Parse(ty_);
			}

			// Token: 0x06002BBA RID: 11194 RVA: 0x0015908F File Offset: 0x0015728F
			public ObjTexCood(float tx_, float ty_)
			{
				this.tx = tx_;
				this.ty = ty_;
			}

			// Token: 0x04001D65 RID: 7525
			public float tx;

			// Token: 0x04001D66 RID: 7526
			public float ty;
		}

		// Token: 0x02000525 RID: 1317
		public class ObjMesh
		{
			// Token: 0x06002BBB RID: 11195 RVA: 0x0015909F File Offset: 0x0015729F
			public ObjMesh(string meshname)
			{
				this.MeshName = meshname;
			}

			// Token: 0x06002BBC RID: 11196 RVA: 0x001590DC File Offset: 0x001572DC
			public BoundingBox CalculateBoundingBox()
			{
				List<Vector3> vectors = new List<Vector3>();
				for (int i = 0; i < this.Vertices.Count; i++)
				{
					vectors.Add(new Vector3(this.Vertices[i].position.x, this.Vertices[i].position.y, this.Vertices[i].position.z));
				}
				return new BoundingBox(vectors);
			}

			// Token: 0x04001D67 RID: 7527
			public int ElementIndex;

			// Token: 0x04001D68 RID: 7528
			public DynamicArray<ObjModelReader.ObjVertex> Vertices = new DynamicArray<ObjModelReader.ObjVertex>();

			// Token: 0x04001D69 RID: 7529
			public DynamicArray<ushort> Indices = new DynamicArray<ushort>();

			// Token: 0x04001D6A RID: 7530
			public string TexturePath = "Textures/NoneTexture";

			// Token: 0x04001D6B RID: 7531
			public string MeshName;

			// Token: 0x04001D6C RID: 7532
			public Matrix? MeshMatrix;

			// Token: 0x04001D6D RID: 7533
			public List<ObjModelReader.ObjMesh> ChildMeshes = new List<ObjModelReader.ObjMesh>();
		}
	}
}
