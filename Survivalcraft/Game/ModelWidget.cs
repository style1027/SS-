using System;
using Engine;
using Engine.Graphics;

namespace Game
{
	// Token: 0x020003E9 RID: 1001
	public class ModelWidget : Widget
	{
		// Token: 0x1700050E RID: 1294
		// (get) Token: 0x060021B9 RID: 8633 RVA: 0x0012FC21 File Offset: 0x0012DE21
		// (set) Token: 0x060021BA RID: 8634 RVA: 0x0012FC29 File Offset: 0x0012DE29
		public Vector2 Size { get; set; }

		// Token: 0x1700050F RID: 1295
		// (get) Token: 0x060021BB RID: 8635 RVA: 0x0012FC32 File Offset: 0x0012DE32
		// (set) Token: 0x060021BC RID: 8636 RVA: 0x0012FC3A File Offset: 0x0012DE3A
		public Color Color { get; set; }

		// Token: 0x17000510 RID: 1296
		// (get) Token: 0x060021BD RID: 8637 RVA: 0x0012FC43 File Offset: 0x0012DE43
		// (set) Token: 0x060021BE RID: 8638 RVA: 0x0012FC4B File Offset: 0x0012DE4B
		public bool UseAlphaThreshold { get; set; }

		// Token: 0x17000511 RID: 1297
		// (get) Token: 0x060021BF RID: 8639 RVA: 0x0012FC54 File Offset: 0x0012DE54
		// (set) Token: 0x060021C0 RID: 8640 RVA: 0x0012FC5C File Offset: 0x0012DE5C
		public bool IsPerspective { get; set; }

		// Token: 0x17000512 RID: 1298
		// (get) Token: 0x060021C1 RID: 8641 RVA: 0x0012FC65 File Offset: 0x0012DE65
		// (set) Token: 0x060021C2 RID: 8642 RVA: 0x0012FC6D File Offset: 0x0012DE6D
		public Vector3 OrthographicFrustumSize { get; set; }

		// Token: 0x17000513 RID: 1299
		// (get) Token: 0x060021C3 RID: 8643 RVA: 0x0012FC76 File Offset: 0x0012DE76
		// (set) Token: 0x060021C4 RID: 8644 RVA: 0x0012FC7E File Offset: 0x0012DE7E
		public Vector3 ViewPosition { get; set; }

		// Token: 0x17000514 RID: 1300
		// (get) Token: 0x060021C5 RID: 8645 RVA: 0x0012FC87 File Offset: 0x0012DE87
		// (set) Token: 0x060021C6 RID: 8646 RVA: 0x0012FC8F File Offset: 0x0012DE8F
		public Vector3 ViewTarget { get; set; }

		// Token: 0x17000515 RID: 1301
		// (get) Token: 0x060021C7 RID: 8647 RVA: 0x0012FC98 File Offset: 0x0012DE98
		// (set) Token: 0x060021C8 RID: 8648 RVA: 0x0012FCA0 File Offset: 0x0012DEA0
		public float ViewFov { get; set; }

		// Token: 0x17000516 RID: 1302
		// (get) Token: 0x060021C9 RID: 8649 RVA: 0x0012FCA9 File Offset: 0x0012DEA9
		// (set) Token: 0x060021CA RID: 8650 RVA: 0x0012FCB1 File Offset: 0x0012DEB1
		public Matrix ModelMatrix { get; set; } = Matrix.Identity;

		// Token: 0x17000517 RID: 1303
		// (get) Token: 0x060021CB RID: 8651 RVA: 0x0012FCBA File Offset: 0x0012DEBA
		// (set) Token: 0x060021CC RID: 8652 RVA: 0x0012FCC2 File Offset: 0x0012DEC2
		public Vector3 AutoRotationVector { get; set; }

		// Token: 0x17000518 RID: 1304
		// (get) Token: 0x060021CD RID: 8653 RVA: 0x0012FCCB File Offset: 0x0012DECB
		// (set) Token: 0x060021CE RID: 8654 RVA: 0x0012FCD4 File Offset: 0x0012DED4
		public Model Model
		{
			get
			{
				return this.m_model;
			}
			set
			{
				if (value != this.m_model)
				{
					this.m_model = value;
					if (this.m_model != null)
					{
						this.m_boneTransforms = new Matrix?[this.m_model.Bones.Count];
						this.m_absoluteBoneTransforms = new Matrix[this.m_model.Bones.Count];
						return;
					}
					this.m_boneTransforms = null;
					this.m_absoluteBoneTransforms = null;
				}
			}
		}

		// Token: 0x17000519 RID: 1305
		// (get) Token: 0x060021CF RID: 8655 RVA: 0x0012FD44 File Offset: 0x0012DF44
		// (set) Token: 0x060021D0 RID: 8656 RVA: 0x0012FD4C File Offset: 0x0012DF4C
		public Texture2D TextureOverride { get; set; }

		// Token: 0x060021D1 RID: 8657 RVA: 0x0012FD58 File Offset: 0x0012DF58
		public ModelWidget()
		{
			this.Size = new Vector2(float.PositiveInfinity);
			this.IsHitTestVisible = false;
			this.Color = Color.White;
			this.UseAlphaThreshold = false;
			this.IsPerspective = true;
			this.ViewPosition = new Vector3(0f, 0f, -5f);
			this.ViewTarget = new Vector3(0f, 0f, 0f);
			this.ViewFov = 1f;
			this.OrthographicFrustumSize = new Vector3(0f, 10f, 10f);
		}

		// Token: 0x060021D2 RID: 8658 RVA: 0x0012FDFF File Offset: 0x0012DFFF
		public Matrix? GetBoneTransform(int boneIndex)
		{
			return this.m_boneTransforms[boneIndex];
		}

		// Token: 0x060021D3 RID: 8659 RVA: 0x0012FE0D File Offset: 0x0012E00D
		public void SetBoneTransform(int boneIndex, Matrix? transformation)
		{
			this.m_boneTransforms[boneIndex] = transformation;
		}

		// Token: 0x060021D4 RID: 8660 RVA: 0x0012FE1C File Offset: 0x0012E01C
		public override void Draw(Widget.DrawContext dc)
		{
			if (this.Model == null)
			{
				return;
			}
			LitShader litShader = this.UseAlphaThreshold ? ModelWidget.m_shaderAlpha : ModelWidget.m_shader;
			litShader.Texture = this.TextureOverride;
			litShader.SamplerState = SamplerState.PointClamp;
			litShader.MaterialColor = new Vector4(this.Color * base.GlobalColorTransform);
			litShader.AmbientLightColor = new Vector3(0.66f, 0.66f, 0.66f);
			litShader.DiffuseLightColor1 = new Vector3(1f, 1f, 1f);
			litShader.LightDirection1 = Vector3.Normalize(new Vector3(1f, 1f, 1f));
			if (this.UseAlphaThreshold)
			{
				litShader.AlphaThreshold = 0f;
			}
			litShader.Transforms.View = Matrix.CreateLookAt(this.ViewPosition, this.ViewTarget, Vector3.UnitY);
			Viewport viewport = Display.Viewport;
			float num = base.ActualSize.X / base.ActualSize.Y;
			if (this.IsPerspective)
			{
				litShader.Transforms.Projection = Matrix.CreatePerspectiveFieldOfView(this.ViewFov, num, 0.1f, 100f) * MatrixUtils.CreateScaleTranslation(0.5f * base.ActualSize.X, -0.5f * base.ActualSize.Y, base.ActualSize.X / 2f, base.ActualSize.Y / 2f) * base.GlobalTransform * MatrixUtils.CreateScaleTranslation(2f / (float)viewport.Width, -2f / (float)viewport.Height, -1f, 1f);
			}
			else
			{
				Vector3 orthographicFrustumSize = this.OrthographicFrustumSize;
				if (orthographicFrustumSize.X < 0f)
				{
					orthographicFrustumSize.X = orthographicFrustumSize.Y / num;
				}
				else if (orthographicFrustumSize.Y < 0f)
				{
					orthographicFrustumSize.Y = orthographicFrustumSize.X * num;
				}
				litShader.Transforms.Projection = Matrix.CreateOrthographic(orthographicFrustumSize.X, orthographicFrustumSize.Y, 0f, this.OrthographicFrustumSize.Z) * MatrixUtils.CreateScaleTranslation(0.5f * base.ActualSize.X, -0.5f * base.ActualSize.Y, base.ActualSize.X / 2f, base.ActualSize.Y / 2f) * base.GlobalTransform * MatrixUtils.CreateScaleTranslation(2f / (float)viewport.Width, -2f / (float)viewport.Height, -1f, 1f);
			}
			Display.DepthStencilState = DepthStencilState.Default;
			Display.BlendState = BlendState.AlphaBlend;
			Display.RasterizerState = RasterizerState.CullNoneScissor;
			this.ProcessBoneHierarchy(this.Model.RootBone, Matrix.Identity, this.m_absoluteBoneTransforms);
			float num2 = (float)Time.RealTime + (float)(this.GetHashCode() % 1000) / 100f;
			Matrix i = (this.AutoRotationVector.LengthSquared() > 0f) ? Matrix.CreateFromAxisAngle(Vector3.Normalize(this.AutoRotationVector), this.AutoRotationVector.Length() * num2) : Matrix.Identity;
			foreach (ModelMesh mesh in this.Model.Meshes)
			{
				litShader.Transforms.World[0] = this.m_absoluteBoneTransforms[mesh.ParentBone.Index] * this.ModelMatrix * i;
				foreach (ModelMeshPart meshPart in mesh.MeshParts)
				{
					if (meshPart.IndicesCount > 0)
					{
						Display.DrawIndexed(PrimitiveType.TriangleList, litShader, meshPart.VertexBuffer, meshPart.IndexBuffer, meshPart.StartIndex, meshPart.IndicesCount);
					}
				}
			}
		}

		// Token: 0x060021D5 RID: 8661 RVA: 0x00130260 File Offset: 0x0012E460
		public override void MeasureOverride(Vector2 parentAvailableSize)
		{
			base.IsDrawRequired = (this.Model != null);
			base.DesiredSize = this.Size;
		}

		// Token: 0x060021D6 RID: 8662 RVA: 0x00130280 File Offset: 0x0012E480
		public void ProcessBoneHierarchy(ModelBone modelBone, Matrix currentTransform, Matrix[] transforms)
		{
			Matrix i = modelBone.Transform;
			if (this.m_boneTransforms[modelBone.Index] != null)
			{
				Vector3 translation = i.Translation;
				i.Translation = Vector3.Zero;
				i *= this.m_boneTransforms[modelBone.Index].Value;
				i.Translation += translation;
				Matrix.MultiplyRestricted(ref i, ref currentTransform, out transforms[modelBone.Index]);
			}
			else
			{
				Matrix.MultiplyRestricted(ref i, ref currentTransform, out transforms[modelBone.Index]);
			}
			foreach (ModelBone childBone in modelBone.ChildBones)
			{
				this.ProcessBoneHierarchy(childBone, transforms[modelBone.Index], transforms);
			}
		}

		// Token: 0x04001754 RID: 5972
		public static LitShader m_shader = new LitShader(1, false, false, true, false, false, 1);

		// Token: 0x04001755 RID: 5973
		public static LitShader m_shaderAlpha = new LitShader(1, false, false, true, false, true, 1);

		// Token: 0x04001756 RID: 5974
		public Model m_model;

		// Token: 0x04001757 RID: 5975
		public Matrix?[] m_boneTransforms;

		// Token: 0x04001758 RID: 5976
		public Matrix[] m_absoluteBoneTransforms;
	}
}
