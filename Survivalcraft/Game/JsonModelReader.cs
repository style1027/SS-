using System;
using System.Collections.Generic;
using System.IO;
using Engine;
using SimpleJson;

namespace Game
{
	// Token: 0x02000154 RID: 340
	public class JsonModelReader
	{
		// Token: 0x060006A7 RID: 1703 RVA: 0x00028250 File Offset: 0x00026450
		static JsonModelReader()
		{
			JsonModelReader.FacesDic.Add("north", new List<Vector3>
			{
				Vector3.UnitX,
				Vector3.Zero,
				Vector3.UnitY,
				new Vector3(1f, 1f, 0f)
			});
			JsonModelReader.FacesDic.Add("south", new List<Vector3>
			{
				new Vector3(1f, 0f, 1f),
				Vector3.UnitZ,
				new Vector3(0f, 1f, 1f),
				new Vector3(1f, 1f, 1f)
			});
			JsonModelReader.FacesDic.Add("east", new List<Vector3>
			{
				new Vector3(1f, 0f, 0f),
				new Vector3(1f, 0f, 1f),
				new Vector3(1f, 1f, 1f),
				new Vector3(1f, 1f, 0f)
			});
			JsonModelReader.FacesDic.Add("west", new List<Vector3>
			{
				Vector3.Zero,
				Vector3.UnitZ,
				new Vector3(0f, 1f, 1f),
				Vector3.UnitY
			});
			JsonModelReader.FacesDic.Add("up", new List<Vector3>
			{
				Vector3.UnitY,
				new Vector3(0f, 1f, 1f),
				Vector3.One,
				new Vector3(1f, 1f, 0f)
			});
			JsonModelReader.FacesDic.Add("down", new List<Vector3>
			{
				Vector3.Zero,
				Vector3.UnitZ,
				new Vector3(1f, 0f, 1f),
				new Vector3(1f, 0f, 0f)
			});
			JsonModelReader.NormalDic.Add("north", new Vector3(0f, 0f, -1f));
			JsonModelReader.NormalDic.Add("south", new Vector3(0f, 0f, 1f));
			JsonModelReader.NormalDic.Add("east", new Vector3(1f, 0f, 0f));
			JsonModelReader.NormalDic.Add("west", new Vector3(-1f, 0f, 0f));
			JsonModelReader.NormalDic.Add("up", new Vector3(0f, 1f, 0f));
			JsonModelReader.NormalDic.Add("down", new Vector3(0f, -1f, 0f));
			JsonModelReader.FacedirecDic.Add("north", new List<int>
			{
				0,
				2,
				1,
				0,
				3,
				2
			});
			JsonModelReader.FacedirecDic.Add("west", new List<int>
			{
				0,
				2,
				1,
				0,
				3,
				2
			});
			JsonModelReader.FacedirecDic.Add("up", new List<int>
			{
				0,
				2,
				1,
				0,
				3,
				2
			});
			JsonModelReader.FacedirecDic.Add("south", new List<int>
			{
				0,
				1,
				2,
				0,
				2,
				3
			});
			JsonModelReader.FacedirecDic.Add("east", new List<int>
			{
				0,
				1,
				2,
				0,
				2,
				3
			});
			JsonModelReader.FacedirecDic.Add("down", new List<int>
			{
				0,
				1,
				2,
				0,
				2,
				3
			});
			JsonModelReader.TextureRotate.Add(0f, new List<int>
			{
				0,
				3,
				2,
				3,
				2,
				1,
				0,
				1
			});
			JsonModelReader.TextureRotate.Add(90f, new List<int>
			{
				0,
				1,
				0,
				3,
				2,
				3,
				2,
				1
			});
			JsonModelReader.TextureRotate.Add(180f, new List<int>
			{
				2,
				1,
				0,
				1,
				0,
				3,
				2,
				3
			});
			JsonModelReader.TextureRotate.Add(270f, new List<int>
			{
				2,
				3,
				2,
				1,
				0,
				1,
				0,
				3
			});
		}

		// Token: 0x060006A8 RID: 1704 RVA: 0x00028840 File Offset: 0x00026A40
		public static float ObjConvertFloat(object obj)
		{
			if (obj is double)
			{
				return (float)((double)obj);
			}
			if (obj is long)
			{
				return (float)((long)obj);
			}
			throw new Exception("错误的数据转换，不能将" + obj.GetType().Name + "转换为float");
		}

		// Token: 0x060006A9 RID: 1705 RVA: 0x0002888C File Offset: 0x00026A8C
		public static JsonModel Load(Stream stream)
		{
			Dictionary<string, ObjModelReader.ObjMesh> Meshes = new Dictionary<string, ObjModelReader.ObjMesh>();
			Vector3 FirstPersonOffset = Vector3.One;
			Vector3 FirstPersonRotation = Vector3.Zero;
			Vector3 FirstPersonScale = Vector3.One;
			Vector3 InHandOffset = Vector3.One;
			Vector3 InHandRotation = Vector3.Zero;
			Vector3 InHandScale = Vector3.One;
			string parent = string.Empty;
			try
			{
				object obj = SimpleJson.DeserializeObject(new StreamReader(stream).ReadToEnd());
				if (obj is JsonObject)
				{
					JsonObject jsonObj = obj as JsonObject;
					Vector2 textureSize = Vector2.Zero;
					Dictionary<string, string> texturemap = new Dictionary<string, string>();
					object obj2;
					if (jsonObj.TryGetValue("display", out obj2))
					{
						object obj3;
						if ((obj2 as JsonObject).TryGetValue("thirdperson_righthand", out obj3))
						{
							JsonObject jobj = obj3 as JsonObject;
							object obj4;
							if (jobj.TryGetValue("rotation", out obj4))
							{
								JsonArray jsonArray = obj4 as JsonArray;
								InHandRotation = new Vector3(JsonModelReader.ObjConvertFloat(jsonArray[0]), JsonModelReader.ObjConvertFloat(jsonArray[1]), JsonModelReader.ObjConvertFloat(jsonArray[2]));
							}
							object obj5;
							if (jobj.TryGetValue("translation", out obj5))
							{
								JsonArray jsonArray2 = obj5 as JsonArray;
								InHandOffset = new Vector3(JsonModelReader.ObjConvertFloat(jsonArray2[0]), JsonModelReader.ObjConvertFloat(jsonArray2[1]), JsonModelReader.ObjConvertFloat(jsonArray2[2]));
							}
							object obj6;
							if (jobj.TryGetValue("scale", out obj6))
							{
								JsonArray jsonArray3 = obj6 as JsonArray;
								InHandScale = new Vector3(JsonModelReader.ObjConvertFloat(jsonArray3[0]), JsonModelReader.ObjConvertFloat(jsonArray3[1]), JsonModelReader.ObjConvertFloat(jsonArray3[2]));
							}
						}
						object obj7;
						if ((obj2 as JsonObject).TryGetValue("firstperson_righthand", out obj7))
						{
							JsonObject jobj2 = obj7 as JsonObject;
							object obj8;
							if (jobj2.TryGetValue("rotation", out obj8))
							{
								JsonArray jsonArray4 = obj8 as JsonArray;
								FirstPersonRotation = new Vector3(JsonModelReader.ObjConvertFloat(jsonArray4[0]), JsonModelReader.ObjConvertFloat(jsonArray4[1]), JsonModelReader.ObjConvertFloat(jsonArray4[2]));
							}
							object obj9;
							if (jobj2.TryGetValue("translation", out obj9))
							{
								JsonArray jsonArray5 = obj9 as JsonArray;
								FirstPersonOffset = new Vector3(JsonModelReader.ObjConvertFloat(jsonArray5[0]), JsonModelReader.ObjConvertFloat(jsonArray5[1]), JsonModelReader.ObjConvertFloat(jsonArray5[2]));
							}
							object obj10;
							if (jobj2.TryGetValue("scale", out obj10))
							{
								JsonArray jsonArray6 = obj10 as JsonArray;
								FirstPersonScale = new Vector3(JsonModelReader.ObjConvertFloat(jsonArray6[0]), JsonModelReader.ObjConvertFloat(jsonArray6[1]), JsonModelReader.ObjConvertFloat(jsonArray6[2]));
							}
						}
					}
					object obj11;
					if (jsonObj.TryGetValue("parent", out obj11))
					{
						parent = (obj11 as string);
					}
					object obj12;
					if (jsonObj.TryGetValue("textures", out obj12))
					{
						JsonObject jobj3 = obj12 as JsonObject;
						foreach (KeyValuePair<string, object> item in jobj3)
						{
							texturemap.Add(item.Key, (string)item.Value);
						}
					}
					object obj13;
					if (jsonObj.TryGetValue("texture_size", out obj13))
					{
						JsonArray array = obj13 as JsonArray;
						textureSize = new Vector2(JsonModelReader.ObjConvertFloat(array[0]), JsonModelReader.ObjConvertFloat(array[1]));
					}
					object jarr;
					if (jsonObj.TryGetValue("elements", out jarr))
					{
						JsonArray array2 = jarr as JsonArray;
						for (int i = 0; i < array2.Count; i++)
						{
							JsonObject jobj4 = array2[i] as JsonObject;
							JsonArray from = jobj4["from"] as JsonArray;
							JsonArray to = jobj4["to"] as JsonArray;
							string name = "undefined";
							object obj14;
							if (jobj4.TryGetValue("name", out obj14))
							{
								name = (obj14 as string);
							}
							ObjModelReader.ObjMesh objMesh;
							if (!Meshes.TryGetValue(name, out objMesh))
							{
								objMesh = new ObjModelReader.ObjMesh(name);
								objMesh.ElementIndex = i;
								Meshes.Add(name, objMesh);
							}
							object jobj5;
							if (jobj4.TryGetValue("rotation", out jobj5))
							{
								JsonObject jobj6 = jobj5 as JsonObject;
								JsonArray ori = jobj6["origin"] as JsonArray;
								float ang = JsonModelReader.ObjConvertFloat(jobj6["angle"]);
							}
							Vector3 start = new Vector3(JsonModelReader.ObjConvertFloat(from[0]), JsonModelReader.ObjConvertFloat(from[1]), JsonModelReader.ObjConvertFloat(from[2]));
							Vector3 end = new Vector3(JsonModelReader.ObjConvertFloat(to[0]), JsonModelReader.ObjConvertFloat(to[1]), JsonModelReader.ObjConvertFloat(to[2]));
							Matrix transform = Matrix.CreateScale(end.X - start.X, end.Y - start.Y, end.Z - start.Z) * Matrix.CreateTranslation(start.X, start.Y, start.Z) * Matrix.CreateScale(0.0625f);
							object obj15;
							if (jobj4.TryGetValue("faces", out obj15))
							{
								JsonObject jsonobj2 = obj15 as JsonObject;
								foreach (KeyValuePair<string, object> jobj7 in jsonobj2)
								{
									ObjModelReader.ObjMesh childMesh = new ObjModelReader.ObjMesh(jobj7.Key);
									List<Vector3> vectors = JsonModelReader.FacesDic[jobj7.Key];
									JsonObject jobj8 = jobj7.Value as JsonObject;
									float rotate = 0f;
									string facename = jobj7.Key;
									float[] uvs = new float[4];
									List<Vector2> TexCoords = new List<Vector2>();
									object obj16;
									if (jobj8.TryGetValue("rotation", out obj16))
									{
										rotate = JsonModelReader.ObjConvertFloat(obj16);
									}
									object obj17;
									if (jobj8.TryGetValue("uv", out obj17))
									{
										JsonArray uvarr = obj17 as JsonArray;
										for (int j = 0; j < uvarr.Count; j++)
										{
											uvs[j] = JsonModelReader.ObjConvertFloat(uvarr[j]) / 16f;
										}
										Vector2 center = new Vector2(uvs[2] - uvs[0], uvs[3] - uvs[1]) / 2f + new Vector2(uvs[0], uvs[1]);
										TexCoords.Add(new Vector2(uvs[JsonModelReader.TextureRotate[rotate][0]], uvs[JsonModelReader.TextureRotate[rotate][1]]));
										TexCoords.Add(new Vector2(uvs[JsonModelReader.TextureRotate[rotate][2]], uvs[JsonModelReader.TextureRotate[rotate][3]]));
										TexCoords.Add(new Vector2(uvs[JsonModelReader.TextureRotate[rotate][4]], uvs[JsonModelReader.TextureRotate[rotate][5]]));
										TexCoords.Add(new Vector2(uvs[JsonModelReader.TextureRotate[rotate][6]], uvs[JsonModelReader.TextureRotate[rotate][7]]));
									}
									object obj18;
									if (jobj8.TryGetValue("texture", out obj18))
									{
										string tkey = obj18 as string;
										string path;
										if (texturemap.TryGetValue(tkey.Substring(1), out path))
										{
											childMesh.TexturePath = path;
										}
									}
									ObjModelReader.ObjPosition[] ops = new ObjModelReader.ObjPosition[3];
									ObjModelReader.ObjTexCood[] ots = new ObjModelReader.ObjTexCood[3];
									ObjModelReader.ObjNormal[] ons = new ObjModelReader.ObjNormal[3];
									int c = JsonModelReader.FacedirecDic[facename][0];
									int c2 = JsonModelReader.FacedirecDic[facename][1];
									int c3 = JsonModelReader.FacedirecDic[facename][2];
									Vector3 p = Vector3.Transform(vectors[c], transform);
									Vector3 p2 = Vector3.Transform(vectors[c2], transform);
									Vector3 p3 = Vector3.Transform(vectors[c3], transform);
									ops[0] = new ObjModelReader.ObjPosition(p.X, p.Y, p.Z);
									ops[1] = new ObjModelReader.ObjPosition(p2.X, p2.Y, p2.Z);
									ops[2] = new ObjModelReader.ObjPosition(p3.X, p3.Y, p3.Z);
									Vector2 t = TexCoords[c];
									Vector2 t2 = TexCoords[c2];
									Vector2 t3 = TexCoords[c3];
									ots[0] = new ObjModelReader.ObjTexCood(t.X, t.Y);
									ots[1] = new ObjModelReader.ObjTexCood(t2.X, t2.Y);
									ots[2] = new ObjModelReader.ObjTexCood(t3.X, t3.Y);
									int startcount = childMesh.Vertices.Count;
									childMesh.Indices.Add((ushort)startcount++);
									childMesh.Indices.Add((ushort)startcount++);
									childMesh.Indices.Add((ushort)startcount++);
									childMesh.Vertices.Add(new ObjModelReader.ObjVertex
									{
										position = ops[0],
										objNormal = new ObjModelReader.ObjNormal(0f, 0f, 0f),
										texCood = ots[0]
									});
									childMesh.Vertices.Add(new ObjModelReader.ObjVertex
									{
										position = ops[1],
										objNormal = new ObjModelReader.ObjNormal(0f, 0f, 0f),
										texCood = ots[1]
									});
									childMesh.Vertices.Add(new ObjModelReader.ObjVertex
									{
										position = ops[2],
										objNormal = new ObjModelReader.ObjNormal(0f, 0f, 0f),
										texCood = ots[2]
									});
									c = JsonModelReader.FacedirecDic[facename][3];
									c2 = JsonModelReader.FacedirecDic[facename][4];
									c3 = JsonModelReader.FacedirecDic[facename][5];
									p = Vector3.Transform(vectors[c], transform);
									p2 = Vector3.Transform(vectors[c2], transform);
									p3 = Vector3.Transform(vectors[c3], transform);
									ops[0] = new ObjModelReader.ObjPosition(p.X, p.Y, p.Z);
									ops[1] = new ObjModelReader.ObjPosition(p2.X, p2.Y, p2.Z);
									ops[2] = new ObjModelReader.ObjPosition(p3.X, p3.Y, p3.Z);
									t = TexCoords[c];
									t2 = TexCoords[c2];
									t3 = TexCoords[c3];
									ots[0] = new ObjModelReader.ObjTexCood(t.X, t.Y);
									ots[1] = new ObjModelReader.ObjTexCood(t2.X, t2.Y);
									ots[2] = new ObjModelReader.ObjTexCood(t3.X, t3.Y);
									childMesh.Indices.Add((ushort)startcount++);
									childMesh.Indices.Add((ushort)startcount++);
									childMesh.Indices.Add((ushort)startcount++);
									childMesh.Vertices.Add(new ObjModelReader.ObjVertex
									{
										position = ops[0],
										objNormal = new ObjModelReader.ObjNormal(0f, 0f, 0f),
										texCood = ots[0]
									});
									childMesh.Vertices.Add(new ObjModelReader.ObjVertex
									{
										position = ops[1],
										objNormal = new ObjModelReader.ObjNormal(0f, 0f, 0f),
										texCood = ots[1]
									});
									childMesh.Vertices.Add(new ObjModelReader.ObjVertex
									{
										position = ops[2],
										objNormal = new ObjModelReader.ObjNormal(0f, 0f, 0f),
										texCood = ots[2]
									});
									objMesh.ChildMeshes.Add(childMesh);
								}
							}
						}
					}
					List<ObjModelReader.ObjMesh> objMeshes = new List<ObjModelReader.ObjMesh>();
					foreach (KeyValuePair<string, ObjModelReader.ObjMesh> c4 in Meshes)
					{
						objMeshes.Add(c4.Value);
					}
					object jobj9;
					if (jsonObj.TryGetValue("groups", out jobj9))
					{
						Dictionary<string, ObjModelReader.ObjMesh> Meshes2 = new Dictionary<string, ObjModelReader.ObjMesh>();
						JsonArray jsonArray7 = jobj9 as JsonArray;
						for (int k = 0; k < jsonArray7.Count; k++)
						{
							JsonObject jobj10 = jsonArray7[k] as JsonObject;
							string jobj10name = k.ToString();
							object jobj10name_;
							if (jobj10.TryGetValue("name", out jobj10name_))
							{
								jobj10name = (string)jobj10name_;
							}
							ObjModelReader.ObjMesh mesh = new ObjModelReader.ObjMesh(jobj10name);
							object jobj11;
							if (jobj10.TryGetValue("oringin", out jobj11))
							{
								JsonArray jarr2 = jobj11 as JsonArray;
								Vector3 start2 = new Vector3(JsonModelReader.ObjConvertFloat(jarr2[0]), JsonModelReader.ObjConvertFloat(jarr2[1]), JsonModelReader.ObjConvertFloat(jarr2[2])) / 16f;
								mesh.MeshMatrix = new Matrix?(Matrix.CreateTranslation(start2.X, start2.Y, start2.Z));
							}
							object jobj12;
							if (jobj10.TryGetValue("children", out jobj12))
							{
								JsonArray jarr3 = jobj12 as JsonArray;
								for (int l = 0; l < jarr3.Count; l++)
								{
									int eleindex = (int)JsonModelReader.ObjConvertFloat(jarr3[l]);
									mesh.ChildMeshes.Add(objMeshes.Find((ObjModelReader.ObjMesh xp) => xp.ElementIndex == eleindex));
								}
							}
							Meshes2.Add(jobj10name, mesh);
						}
						JsonModel jsonModel = ObjModelReader.ObjMeshesToModel<JsonModel>(Meshes2);
						if (!string.IsNullOrEmpty(parent))
						{
							try
							{
								jsonModel.ParentModel = ContentManager.Get<JsonModel>(parent, null);
							}
							catch
							{
							}
						}
						jsonModel.InHandScale = InHandScale;
						jsonModel.InHandOffset = InHandOffset;
						jsonModel.InHandRotation = InHandRotation;
						jsonModel.FirstPersonOffset = FirstPersonOffset;
						jsonModel.FirstPersonScale = FirstPersonScale;
						jsonModel.FirstPersonRotation = FirstPersonRotation;
						return jsonModel;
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
			JsonModel jsonModel2 = ObjModelReader.ObjMeshesToModel<JsonModel>(Meshes);
			if (!string.IsNullOrEmpty(parent))
			{
				try
				{
					jsonModel2.ParentModel = ContentManager.Get<JsonModel>(parent, null);
				}
				catch
				{
				}
			}
			jsonModel2.InHandScale = InHandScale;
			jsonModel2.InHandOffset = InHandOffset;
			jsonModel2.InHandRotation = InHandRotation;
			jsonModel2.FirstPersonOffset = FirstPersonOffset;
			jsonModel2.FirstPersonScale = FirstPersonScale;
			jsonModel2.FirstPersonRotation = FirstPersonRotation;
			return jsonModel2;
		}

		// Token: 0x04000325 RID: 805
		public static Dictionary<string, List<Vector3>> FacesDic = new Dictionary<string, List<Vector3>>();

		// Token: 0x04000326 RID: 806
		public static Dictionary<string, Vector3> NormalDic = new Dictionary<string, Vector3>();

		// Token: 0x04000327 RID: 807
		public static Dictionary<string, List<int>> FacedirecDic = new Dictionary<string, List<int>>();

		// Token: 0x04000328 RID: 808
		public static Dictionary<float, List<int>> TextureRotate = new Dictionary<float, List<int>>();
	}
}
