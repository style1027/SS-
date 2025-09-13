using System;
using Engine;
using GameEntitySystem;
using TemplatesDatabase;

namespace Game
{
	// Token: 0x0200023F RID: 575
	public class ComponentIntroShip : Component, IUpdateable
	{
		// Token: 0x170001FF RID: 511
		// (get) Token: 0x06001393 RID: 5011 RVA: 0x000BF404 File Offset: 0x000BD604
		// (set) Token: 0x06001394 RID: 5012 RVA: 0x000BF40C File Offset: 0x000BD60C
		public float Heading { get; set; }

		// Token: 0x17000200 RID: 512
		// (get) Token: 0x06001395 RID: 5013 RVA: 0x000BF415 File Offset: 0x000BD615
		public UpdateOrder UpdateOrder
		{
			get
			{
				return UpdateOrder.Default;
			}
		}

		// Token: 0x06001396 RID: 5014 RVA: 0x000BF418 File Offset: 0x000BD618
		public void Update(float dt)
		{
			float s = 3.5f * MathUtils.Saturate(0.07f * ((float)this.m_subsystemGameInfo.TotalElapsedGameTime - 6f));
			Matrix matrix = this.m_componentFrame.Matrix;
			Vector3 vector = Quaternion.CreateFromRotationMatrix(matrix).ToYawPitchRoll();
			vector.X = this.Heading;
			vector.Y = 0.05f * MathUtils.Sin((float)MathUtils.NormalizeAngle(0.77 * this.m_subsystemTime.GameTime + 1.0));
			vector.Z = 0.12f * MathUtils.Sin((float)MathUtils.NormalizeAngle(1.12 * this.m_subsystemTime.GameTime + 2.0));
			matrix = Matrix.CreateFromYawPitchRoll(vector.X, vector.Y, vector.Z) * Matrix.CreateTranslation(matrix.Translation);
			matrix.Translation += s * matrix.Forward * new Vector3(1f, 0f, 1f) * dt;
			this.m_componentFrame.Position = matrix.Translation;
			this.m_componentFrame.Rotation = Quaternion.CreateFromRotationMatrix(matrix);
			this.m_componentModel.SetBoneTransform(this.m_componentModel.Model.RootBone.Index, new Matrix?(matrix));
			if (this.m_subsystemTime.GameTime - this.m_creationTime > 10.0 && this.m_subsystemViews.CalculateDistanceFromNearestView(matrix.Translation) > this.m_subsystemSky.VisibilityRange + 30f)
			{
				base.Project.RemoveEntity(base.Entity, true);
			}
		}

		// Token: 0x06001397 RID: 5015 RVA: 0x000BF5E4 File Offset: 0x000BD7E4
		public override void Load(ValuesDictionary valuesDictionary, IdToEntityMap idToEntityMap)
		{
			this.m_subsystemTime = base.Project.FindSubsystem<SubsystemTime>(true);
			this.m_subsystemViews = base.Project.FindSubsystem<SubsystemGameWidgets>(true);
			this.m_subsystemGameInfo = base.Project.FindSubsystem<SubsystemGameInfo>(true);
			this.m_subsystemSky = base.Project.FindSubsystem<SubsystemSky>(true);
			this.m_componentFrame = base.Entity.FindComponent<ComponentFrame>(true);
			this.m_componentModel = base.Entity.FindComponent<ComponentModel>(true);
			this.m_creationTime = this.m_subsystemTime.GameTime;
			this.Heading = valuesDictionary.GetValue<float>("Heading");
		}

		// Token: 0x06001398 RID: 5016 RVA: 0x000BF67F File Offset: 0x000BD87F
		public override void Save(ValuesDictionary valuesDictionary, EntityToIdMap entityToIdMap)
		{
			valuesDictionary.SetValue<float>("Heading", this.Heading);
		}

		// Token: 0x04000CAD RID: 3245
		public SubsystemTime m_subsystemTime;

		// Token: 0x04000CAE RID: 3246
		public SubsystemGameWidgets m_subsystemViews;

		// Token: 0x04000CAF RID: 3247
		public SubsystemGameInfo m_subsystemGameInfo;

		// Token: 0x04000CB0 RID: 3248
		public SubsystemSky m_subsystemSky;

		// Token: 0x04000CB1 RID: 3249
		public ComponentFrame m_componentFrame;

		// Token: 0x04000CB2 RID: 3250
		public ComponentModel m_componentModel;

		// Token: 0x04000CB3 RID: 3251
		public double m_creationTime;
	}
}
