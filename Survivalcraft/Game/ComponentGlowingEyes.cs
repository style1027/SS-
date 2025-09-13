using System;
using Engine;
using Engine.Graphics;
using GameEntitySystem;
using TemplatesDatabase;

namespace Game
{
	// Token: 0x02000237 RID: 567
	public class ComponentGlowingEyes : Component, IDrawable
	{
		// Token: 0x170001D4 RID: 468
		// (get) Token: 0x060012F5 RID: 4853 RVA: 0x000B7E80 File Offset: 0x000B6080
		// (set) Token: 0x060012F6 RID: 4854 RVA: 0x000B7E88 File Offset: 0x000B6088
		public Vector3 GlowingEyesOffset { get; set; }

		// Token: 0x170001D5 RID: 469
		// (get) Token: 0x060012F7 RID: 4855 RVA: 0x000B7E91 File Offset: 0x000B6091
		// (set) Token: 0x060012F8 RID: 4856 RVA: 0x000B7E99 File Offset: 0x000B6099
		public Color GlowingEyesColor { get; set; }

		// Token: 0x170001D6 RID: 470
		// (get) Token: 0x060012F9 RID: 4857 RVA: 0x000B7EA2 File Offset: 0x000B60A2
		public int[] DrawOrders
		{
			get
			{
				return ComponentGlowingEyes.m_drawOrders;
			}
		}

		// Token: 0x060012FA RID: 4858 RVA: 0x000B7EAC File Offset: 0x000B60AC
		public override void Load(ValuesDictionary valuesDictionary, IdToEntityMap idToEntityMap)
		{
			this.m_subsystemGlow = base.Project.FindSubsystem<SubsystemGlow>(true);
			this.m_subsystemTerrain = base.Project.FindSubsystem<SubsystemTerrain>(true);
			this.m_componentCreatureModel = base.Entity.FindComponent<ComponentCreatureModel>(true);
			this.GlowingEyesOffset = valuesDictionary.GetValue<Vector3>("GlowingEyesOffset");
			this.GlowingEyesColor = valuesDictionary.GetValue<Color>("GlowingEyesColor");
		}

		// Token: 0x060012FB RID: 4859 RVA: 0x000B7F14 File Offset: 0x000B6114
		public override void OnEntityAdded()
		{
			for (int i = 0; i < this.m_eyeGlowPoints.Length; i++)
			{
				this.m_eyeGlowPoints[i] = this.m_subsystemGlow.AddGlowPoint();
			}
		}

		// Token: 0x060012FC RID: 4860 RVA: 0x000B7F48 File Offset: 0x000B6148
		public override void OnEntityRemoved()
		{
			for (int i = 0; i < this.m_eyeGlowPoints.Length; i++)
			{
				this.m_subsystemGlow.RemoveGlowPoint(this.m_eyeGlowPoints[i]);
			}
		}

		// Token: 0x060012FD RID: 4861 RVA: 0x000B7F7C File Offset: 0x000B617C
		public void Draw(Camera camera, int drawOrder)
		{
			if (this.m_eyeGlowPoints[0] == null || !this.m_componentCreatureModel.IsVisibleForCamera)
			{
				return;
			}
			this.m_eyeGlowPoints[0].Color = Color.Transparent;
			this.m_eyeGlowPoints[1].Color = Color.Transparent;
			ModelBone modelBone = this.m_componentCreatureModel.Model.FindBone("Head", false);
			if (modelBone == null)
			{
				return;
			}
			Matrix matrix = this.m_componentCreatureModel.AbsoluteBoneTransformsForCamera[modelBone.Index];
			matrix *= camera.InvertedViewMatrix;
			Vector3 vector = Vector3.Normalize(matrix.Up);
			float num = Vector3.Dot(matrix.Translation - camera.ViewPosition, camera.ViewDirection);
			if (num > 0f)
			{
				Vector3 translation = matrix.Translation;
				int cellLight = this.m_subsystemTerrain.Terrain.GetCellLight(Terrain.ToCell(translation.X), Terrain.ToCell(translation.Y), Terrain.ToCell(translation.Z));
				float num2 = LightingManager.LightIntensityByLightValue[cellLight];
				float num3 = 0f - Vector3.Dot(vector, Vector3.Normalize(matrix.Translation - camera.ViewPosition)) > 0.7f;
				num3 *= MathUtils.Saturate(1f * (num - 1f));
				num3 *= MathUtils.Saturate((1f - num2 - 0.5f) / 0.5f);
				if (num3 > 0.25f)
				{
					Vector3 vector2 = Vector3.Normalize(matrix.Right);
					Vector3 vector3 = -Vector3.Normalize(matrix.Forward);
					Color color = this.GlowingEyesColor * num3;
					this.m_eyeGlowPoints[0].Position = translation + vector2 * this.GlowingEyesOffset.X + vector3 * this.GlowingEyesOffset.Y + vector * this.GlowingEyesOffset.Z;
					this.m_eyeGlowPoints[0].Right = vector2;
					this.m_eyeGlowPoints[0].Up = vector3;
					this.m_eyeGlowPoints[0].Forward = vector;
					this.m_eyeGlowPoints[0].Size = 0.01f;
					this.m_eyeGlowPoints[0].FarSize = 0.06f;
					this.m_eyeGlowPoints[0].FarDistance = 14f;
					this.m_eyeGlowPoints[0].Color = color;
					this.m_eyeGlowPoints[1].Position = translation - vector2 * this.GlowingEyesOffset.X + vector3 * this.GlowingEyesOffset.Y + vector * this.GlowingEyesOffset.Z;
					this.m_eyeGlowPoints[1].Right = vector2;
					this.m_eyeGlowPoints[1].Up = vector3;
					this.m_eyeGlowPoints[1].Forward = vector;
					this.m_eyeGlowPoints[1].Size = 0.01f;
					this.m_eyeGlowPoints[1].FarSize = 0.06f;
					this.m_eyeGlowPoints[1].FarDistance = 14f;
					this.m_eyeGlowPoints[1].Color = color;
				}
			}
		}

		// Token: 0x04000C00 RID: 3072
		public SubsystemGlow m_subsystemGlow;

		// Token: 0x04000C01 RID: 3073
		public SubsystemTerrain m_subsystemTerrain;

		// Token: 0x04000C02 RID: 3074
		public ComponentCreatureModel m_componentCreatureModel;

		// Token: 0x04000C03 RID: 3075
		public GlowPoint[] m_eyeGlowPoints = new GlowPoint[2];

		// Token: 0x04000C04 RID: 3076
		public static int[] m_drawOrders = new int[1];
	}
}
