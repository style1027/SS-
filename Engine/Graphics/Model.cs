using System;
using System.Collections.Generic;
using System.IO;
using Engine.Media;

namespace Engine.Graphics
{
	// Token: 0x02000126 RID: 294
	public class Model : IDisposable
	{
		// Token: 0x17000153 RID: 339
		// (get) Token: 0x06000B27 RID: 2855 RVA: 0x00038DC1 File Offset: 0x00036FC1
		public ModelBone RootBone
		{
			get
			{
				return this.m_rootBone;
			}
		}

		// Token: 0x17000154 RID: 340
		// (get) Token: 0x06000B28 RID: 2856 RVA: 0x00038DC9 File Offset: 0x00036FC9
		public ReadOnlyList<ModelBone> Bones
		{
			get
			{
				return new ReadOnlyList<ModelBone>(this.m_bones);
			}
		}

		// Token: 0x17000155 RID: 341
		// (get) Token: 0x06000B29 RID: 2857 RVA: 0x00038DD6 File Offset: 0x00036FD6
		public ReadOnlyList<ModelMesh> Meshes
		{
			get
			{
				return new ReadOnlyList<ModelMesh>(this.m_meshes);
			}
		}

		// Token: 0x06000B2A RID: 2858 RVA: 0x00038DE4 File Offset: 0x00036FE4
		public ModelBone FindBone(string name, bool throwIfNotFound = true)
		{
			foreach (ModelBone bone in this.m_bones)
			{
				bool flag = bone.Name == name;
				if (flag)
				{
					return bone;
				}
			}
			if (throwIfNotFound)
			{
				throw new InvalidOperationException("ModelBone not found.");
			}
			return null;
		}

		// Token: 0x06000B2B RID: 2859 RVA: 0x00038E64 File Offset: 0x00037064
		public ModelMesh FindMesh(string name, bool throwIfNotFound = true)
		{
			foreach (ModelMesh mesh in this.m_meshes)
			{
				bool flag = mesh.Name == name;
				if (flag)
				{
					return mesh;
				}
			}
			if (throwIfNotFound)
			{
				throw new InvalidOperationException("ModelMesh not found.");
			}
			return null;
		}

		// Token: 0x06000B2C RID: 2860 RVA: 0x00038EE4 File Offset: 0x000370E4
		public ModelBone NewBone(string name, Matrix transform, ModelBone parentBone)
		{
			bool flag = name == null;
			if (flag)
			{
				throw new ArgumentNullException("name");
			}
			bool flag2 = parentBone == null && this.m_bones.Count > 0;
			if (flag2)
			{
				throw new InvalidOperationException("There can be only one root bone.");
			}
			bool flag3 = parentBone != null && parentBone.Model != this;
			if (flag3)
			{
				throw new InvalidOperationException("Parent bone must belong to the same model.");
			}
			ModelBone modelBone = new ModelBone();
			modelBone.Model = this;
			modelBone.Index = this.m_bones.Count;
			this.m_bones.Add(modelBone);
			modelBone.Name = name;
			modelBone.Transform = transform;
			bool flag4 = parentBone != null;
			if (flag4)
			{
				modelBone.ParentBone = parentBone;
				parentBone.m_childBones.Add(modelBone);
			}
			else
			{
				this.m_rootBone = modelBone;
			}
			return modelBone;
		}

		// Token: 0x06000B2D RID: 2861 RVA: 0x00038FBC File Offset: 0x000371BC
		public void AddMesh(ModelMesh mesh)
		{
			this.m_meshes.Add(mesh);
		}

		// Token: 0x06000B2E RID: 2862 RVA: 0x00038FCC File Offset: 0x000371CC
		public ModelMesh NewMesh(string name, ModelBone parentBone, BoundingBox boundingBox)
		{
			bool flag = name == null;
			if (flag)
			{
				throw new ArgumentNullException("name");
			}
			bool flag2 = parentBone == null;
			if (flag2)
			{
				throw new ArgumentNullException("parentBone");
			}
			bool flag3 = parentBone.Model != this;
			if (flag3)
			{
				throw new InvalidOperationException("Parent bone must belong to the same model.");
			}
			return new ModelMesh
			{
				Name = name,
				ParentBone = parentBone,
				BoundingBox = boundingBox
			};
		}

		// Token: 0x06000B2F RID: 2863 RVA: 0x00039040 File Offset: 0x00037240
		public void CopyAbsoluteBoneTransformsTo(Matrix[] absoluteTransforms)
		{
			bool flag = absoluteTransforms == null;
			if (flag)
			{
				throw new ArgumentNullException("transforms");
			}
			bool flag2 = absoluteTransforms.Length < this.m_bones.Count;
			if (flag2)
			{
				throw new ArgumentOutOfRangeException("transforms");
			}
			for (int i = 0; i < this.m_bones.Count; i++)
			{
				ModelBone modelBone = this.m_bones[i];
				bool flag3 = modelBone.ParentBone == null;
				if (flag3)
				{
					absoluteTransforms[i] = modelBone.Transform;
				}
				else
				{
					Matrix.MultiplyRestricted(ref modelBone.m_transform, ref absoluteTransforms[modelBone.ParentBone.Index], out absoluteTransforms[i]);
				}
			}
		}

		// Token: 0x06000B30 RID: 2864 RVA: 0x000390F4 File Offset: 0x000372F4
		public BoundingBox CalculateAbsoluteBoundingBox(Matrix[] absoluteTransforms)
		{
			bool flag2 = absoluteTransforms == null;
			if (flag2)
			{
				throw new ArgumentNullException("transforms");
			}
			bool flag3 = absoluteTransforms.Length < this.m_bones.Count;
			if (flag3)
			{
				throw new ArgumentOutOfRangeException("transforms");
			}
			BoundingBox result = default(BoundingBox);
			bool flag = false;
			foreach (ModelMesh mesh in this.Meshes)
			{
				bool flag4 = flag;
				if (flag4)
				{
					BoundingBox result2;
					BoundingBox.Transform(ref mesh.m_boundingBox, ref absoluteTransforms[mesh.ParentBone.Index], out result2);
					result = BoundingBox.Union(result, result2);
				}
				else
				{
					BoundingBox.Transform(ref mesh.m_boundingBox, ref absoluteTransforms[mesh.ParentBone.Index], out result);
					flag = true;
				}
			}
			return result;
		}

		// Token: 0x06000B31 RID: 2865 RVA: 0x000391EC File Offset: 0x000373EC
		public void CopyAbsoluteBoneTransformsTo(Matrix[] absoluteTransforms, Matrix matrix)
		{
			bool flag = absoluteTransforms == null;
			if (flag)
			{
				throw new ArgumentNullException("transforms");
			}
			bool flag2 = absoluteTransforms.Length < this.m_bones.Count;
			if (flag2)
			{
				throw new ArgumentOutOfRangeException("transforms");
			}
			for (int i = 0; i < this.m_bones.Count; i++)
			{
				ModelBone modelBone = this.m_bones[i];
				bool flag3 = modelBone.ParentBone == null;
				if (flag3)
				{
					Matrix.MultiplyRestricted(ref modelBone.m_transform, ref matrix, out absoluteTransforms[i]);
				}
				else
				{
					Matrix.MultiplyRestricted(ref modelBone.m_transform, ref absoluteTransforms[modelBone.ParentBone.Index], out absoluteTransforms[i]);
				}
			}
		}

		// Token: 0x06000B32 RID: 2866 RVA: 0x000392A7 File Offset: 0x000374A7
		public void Dispose()
		{
			this.InternalDispose();
		}

		// Token: 0x06000B33 RID: 2867 RVA: 0x000392B4 File Offset: 0x000374B4
		public static Model Load(ModelData modelData, bool keepSourceVertexDataInTags = false)
		{
			Model model = new Model();
			model.Initialize(modelData, keepSourceVertexDataInTags);
			return model;
		}

		// Token: 0x06000B34 RID: 2868 RVA: 0x000392D8 File Offset: 0x000374D8
		public static Model Load(Stream stream, bool keepSourceVertexDataInTags = false)
		{
			return Model.Load(ModelData.Load(stream), keepSourceVertexDataInTags);
		}

		// Token: 0x06000B35 RID: 2869 RVA: 0x000392F8 File Offset: 0x000374F8
		public static Model Load(string fileName, bool keepSourceVertexDataInTags = false)
		{
			return Model.Load(ModelData.Load(fileName), keepSourceVertexDataInTags);
		}

		// Token: 0x06000B36 RID: 2870 RVA: 0x00039318 File Offset: 0x00037518
		public void Initialize(ModelData modelData, bool keepSourceVertexDataInTags)
		{
			bool flag = modelData == null;
			if (flag)
			{
				throw new ArgumentNullException("modelData");
			}
			this.InternalDispose();
			VertexBuffer[] array = new VertexBuffer[modelData.Buffers.Count];
			IndexBuffer[] array2 = new IndexBuffer[modelData.Buffers.Count];
			for (int i = 0; i < modelData.Buffers.Count; i++)
			{
				ModelBuffersData modelBuffersData = modelData.Buffers[i];
				array[i] = new VertexBuffer(modelBuffersData.VertexDeclaration, modelBuffersData.Vertices.Length / modelBuffersData.VertexDeclaration.VertexStride);
				array[i].SetData<byte>(modelBuffersData.Vertices, 0, modelBuffersData.Vertices.Length, 0);
				array2[i] = new IndexBuffer(IndexFormat.SixteenBits, modelBuffersData.Indices.Length / 2);
				array2[i].SetData<byte>(modelBuffersData.Indices, 0, modelBuffersData.Indices.Length, 0);
				if (keepSourceVertexDataInTags)
				{
					array[i].Tag = modelBuffersData.Vertices;
					array2[i].Tag = modelBuffersData.Indices;
				}
			}
			foreach (ModelBoneData bone in modelData.Bones)
			{
				this.NewBone(bone.Name, bone.Transform, (bone.ParentBoneIndex >= 0) ? this.m_bones[bone.ParentBoneIndex] : null);
			}
			foreach (ModelMeshData mesh in modelData.Meshes)
			{
				ModelMesh modelMesh = this.NewMesh(mesh.Name, this.m_bones[mesh.ParentBoneIndex], mesh.BoundingBox);
				this.m_meshes.Add(modelMesh);
				foreach (ModelMeshPartData meshPart in mesh.MeshParts)
				{
					modelMesh.NewMeshPart(array[meshPart.BuffersDataIndex], array2[meshPart.BuffersDataIndex], meshPart.StartIndex, meshPart.IndicesCount, meshPart.BoundingBox);
				}
			}
		}

		// Token: 0x06000B37 RID: 2871 RVA: 0x00039594 File Offset: 0x00037794
		private void InternalDispose()
		{
			this.m_rootBone = null;
			this.m_bones.Clear();
			Utilities.DisposeCollection<ModelMesh>(this.m_meshes);
		}

		// Token: 0x040004D2 RID: 1234
		public ModelBone m_rootBone;

		// Token: 0x040004D3 RID: 1235
		public List<ModelBone> m_bones = new List<ModelBone>();

		// Token: 0x040004D4 RID: 1236
		public List<ModelMesh> m_meshes = new List<ModelMesh>();
	}
}
