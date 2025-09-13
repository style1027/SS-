using System;
using System.Linq;
using Engine;
using Engine.Graphics;
using GameEntitySystem;
using TemplatesDatabase;

namespace Game
{
	// Token: 0x02000248 RID: 584
	public class ComponentModel : Component
	{
		// Token: 0x17000238 RID: 568
		// (get) Token: 0x06001456 RID: 5206 RVA: 0x000C58EC File Offset: 0x000C3AEC
		// (set) Token: 0x06001457 RID: 5207 RVA: 0x000C58F4 File Offset: 0x000C3AF4
		public float? Opacity { get; set; }

		// Token: 0x17000239 RID: 569
		// (get) Token: 0x06001458 RID: 5208 RVA: 0x000C58FD File Offset: 0x000C3AFD
		// (set) Token: 0x06001459 RID: 5209 RVA: 0x000C5905 File Offset: 0x000C3B05
		public Vector3? DiffuseColor { get; set; }

		// Token: 0x1700023A RID: 570
		// (get) Token: 0x0600145A RID: 5210 RVA: 0x000C590E File Offset: 0x000C3B0E
		// (set) Token: 0x0600145B RID: 5211 RVA: 0x000C5916 File Offset: 0x000C3B16
		public Vector4? EmissionColor { get; set; }

		// Token: 0x1700023B RID: 571
		// (get) Token: 0x0600145C RID: 5212 RVA: 0x000C591F File Offset: 0x000C3B1F
		// (set) Token: 0x0600145D RID: 5213 RVA: 0x000C5927 File Offset: 0x000C3B27
		public Model Model
		{
			get
			{
				return this.m_model;
			}
			set
			{
				this.SetModel(value);
			}
		}

		// Token: 0x1700023C RID: 572
		// (get) Token: 0x0600145E RID: 5214 RVA: 0x000C5930 File Offset: 0x000C3B30
		// (set) Token: 0x0600145F RID: 5215 RVA: 0x000C5938 File Offset: 0x000C3B38
		public Texture2D TextureOverride { get; set; }

		// Token: 0x1700023D RID: 573
		// (get) Token: 0x06001460 RID: 5216 RVA: 0x000C5941 File Offset: 0x000C3B41
		// (set) Token: 0x06001461 RID: 5217 RVA: 0x000C5949 File Offset: 0x000C3B49
		public bool CastsShadow { get; set; }

		// Token: 0x1700023E RID: 574
		// (get) Token: 0x06001462 RID: 5218 RVA: 0x000C5952 File Offset: 0x000C3B52
		// (set) Token: 0x06001463 RID: 5219 RVA: 0x000C595A File Offset: 0x000C3B5A
		public int PrepareOrder { get; set; }

		// Token: 0x1700023F RID: 575
		// (get) Token: 0x06001464 RID: 5220 RVA: 0x000C5963 File Offset: 0x000C3B63
		// (set) Token: 0x06001465 RID: 5221 RVA: 0x000C596B File Offset: 0x000C3B6B
		public virtual ModelRenderingMode RenderingMode { get; set; }

		// Token: 0x17000240 RID: 576
		// (get) Token: 0x06001466 RID: 5222 RVA: 0x000C5974 File Offset: 0x000C3B74
		// (set) Token: 0x06001467 RID: 5223 RVA: 0x000C597C File Offset: 0x000C3B7C
		public int[] MeshDrawOrders { get; set; }

		// Token: 0x17000241 RID: 577
		// (get) Token: 0x06001468 RID: 5224 RVA: 0x000C5985 File Offset: 0x000C3B85
		// (set) Token: 0x06001469 RID: 5225 RVA: 0x000C598D File Offset: 0x000C3B8D
		public bool IsVisibleForCamera { get; set; }

		// Token: 0x17000242 RID: 578
		// (get) Token: 0x0600146A RID: 5226 RVA: 0x000C5996 File Offset: 0x000C3B96
		// (set) Token: 0x0600146B RID: 5227 RVA: 0x000C599E File Offset: 0x000C3B9E
		public Matrix[] AbsoluteBoneTransformsForCamera { get; set; }

		// Token: 0x0600146C RID: 5228 RVA: 0x000C59A7 File Offset: 0x000C3BA7
		public Matrix? GetBoneTransform(int boneIndex)
		{
			return this.m_boneTransforms[boneIndex];
		}

		// Token: 0x0600146D RID: 5229 RVA: 0x000C59B5 File Offset: 0x000C3BB5
		public void SetBoneTransform(int boneIndex, Matrix? transformation)
		{
			this.m_boneTransforms[boneIndex] = transformation;
		}

		// Token: 0x0600146E RID: 5230 RVA: 0x000C59C4 File Offset: 0x000C3BC4
		public void CalculateAbsoluteBonesTransforms(Camera camera)
		{
			this.ProcessBoneHierarchy(this.Model.RootBone, camera.ViewMatrix, this.AbsoluteBoneTransformsForCamera);
		}

		// Token: 0x0600146F RID: 5231 RVA: 0x000C59E4 File Offset: 0x000C3BE4
		public virtual void CalculateIsVisible(Camera camera)
		{
			if (camera.GameWidget.IsEntityFirstPersonTarget(base.Entity))
			{
				this.IsVisibleForCamera = false;
				return;
			}
			float num = MathUtils.Sqr(this.m_subsystemSky.VisibilityRange);
			Vector3 vector = this.m_componentFrame.Position - camera.ViewPosition;
			vector.Y *= this.m_subsystemSky.VisibilityRangeYMultiplier;
			if (vector.LengthSquared() < num)
			{
				BoundingSphere sphere = new BoundingSphere(this.m_componentFrame.Position, this.m_boundingSphereRadius);
				this.IsVisibleForCamera = camera.ViewFrustum.Intersection(sphere);
				return;
			}
			this.IsVisibleForCamera = false;
		}

		// Token: 0x06001470 RID: 5232 RVA: 0x000C5A86 File Offset: 0x000C3C86
		public virtual void Animate()
		{
		}

		// Token: 0x06001471 RID: 5233 RVA: 0x000C5A88 File Offset: 0x000C3C88
		public virtual void DrawExtras(Camera camera)
		{
		}

		// Token: 0x06001472 RID: 5234 RVA: 0x000C5A8C File Offset: 0x000C3C8C
		public override void Load(ValuesDictionary valuesDictionary, IdToEntityMap idToEntityMap)
		{
			this.m_subsystemSky = base.Project.FindSubsystem<SubsystemSky>(true);
			this.m_componentFrame = base.Entity.FindComponent<ComponentFrame>(true);
			string value = valuesDictionary.GetValue<string>("ModelName");
			this.Model = ContentManager.Get<Model>(value, null);
			this.CastsShadow = valuesDictionary.GetValue<bool>("CastsShadow");
			string value2 = valuesDictionary.GetValue<string>("TextureOverride");
			this.TextureOverride = (string.IsNullOrEmpty(value2) ? null : ContentManager.Get<Texture2D>(value2, null));
			this.PrepareOrder = valuesDictionary.GetValue<int>("PrepareOrder");
			this.m_boundingSphereRadius = valuesDictionary.GetValue<float>("BoundingSphereRadius");
		}

		// Token: 0x06001473 RID: 5235 RVA: 0x000C5B30 File Offset: 0x000C3D30
		public virtual void SetModel(Model model)
		{
			this.IsSet = false;
			ModsManager.HookAction("OnSetModel", delegate(ModLoader modLoader)
			{
				modLoader.OnSetModel(this, model, out this.IsSet);
				return this.IsSet;
			});
			if (this.IsSet)
			{
				return;
			}
			this.m_model = model;
			if (this.m_model != null)
			{
				this.m_boneTransforms = new Matrix?[this.m_model.Bones.Count];
				this.AbsoluteBoneTransformsForCamera = new Matrix[this.m_model.Bones.Count];
				this.MeshDrawOrders = Enumerable.Range(0, this.m_model.Meshes.Count).ToArray<int>();
				return;
			}
			this.m_boneTransforms = null;
			this.AbsoluteBoneTransformsForCamera = null;
			this.MeshDrawOrders = null;
		}

		// Token: 0x06001474 RID: 5236 RVA: 0x000C5C04 File Offset: 0x000C3E04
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

		// Token: 0x04000D33 RID: 3379
		public SubsystemSky m_subsystemSky;

		// Token: 0x04000D34 RID: 3380
		public ComponentFrame m_componentFrame;

		// Token: 0x04000D35 RID: 3381
		public Model m_model;

		// Token: 0x04000D36 RID: 3382
		public Matrix?[] m_boneTransforms;

		// Token: 0x04000D37 RID: 3383
		public float m_boundingSphereRadius;

		// Token: 0x04000D42 RID: 3394
		private bool IsSet;
	}
}
