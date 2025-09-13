using System;
using Engine.Graphics;
using GameEntitySystem;
using TemplatesDatabase;

namespace Game
{
	// Token: 0x0200024D RID: 589
	public class ComponentOuterClothingModel : ComponentModel
	{
		// Token: 0x0600149D RID: 5277 RVA: 0x000C6857 File Offset: 0x000C4A57
		public override void Load(ValuesDictionary valuesDictionary, IdToEntityMap idToEntityMap)
		{
			base.Load(valuesDictionary, idToEntityMap);
			this.m_subsystemSky = base.Project.FindSubsystem<SubsystemSky>(true);
			this.m_componentHumanModel = base.Entity.FindComponent<ComponentHumanModel>(true);
			this.m_componentCreature = base.Entity.FindComponent<ComponentCreature>(true);
		}

		// Token: 0x0600149E RID: 5278 RVA: 0x000C6898 File Offset: 0x000C4A98
		public override void Animate()
		{
			base.Opacity = this.m_componentHumanModel.Opacity;
			foreach (ModelBone bone in base.Model.Bones)
			{
				ModelBone modelBone = this.m_componentHumanModel.Model.FindBone(bone.Name, true);
				base.SetBoneTransform(bone.Index, this.m_componentHumanModel.GetBoneTransform(modelBone.Index));
			}
			if (base.Opacity != null && base.Opacity.Value < 1f)
			{
				bool num = this.m_componentCreature.ComponentBody.ImmersionFactor >= 1f;
				bool flag = this.m_subsystemSky.ViewUnderWaterDepth > 0f;
				this.RenderingMode = ((num == flag) ? ModelRenderingMode.TransparentAfterWater : ModelRenderingMode.TransparentBeforeWater);
			}
			else
			{
				this.RenderingMode = ModelRenderingMode.AlphaThreshold;
			}
			base.Animate();
		}

		// Token: 0x0600149F RID: 5279 RVA: 0x000C69A8 File Offset: 0x000C4BA8
		public override void SetModel(Model model)
		{
			base.SetModel(model);
			if (base.MeshDrawOrders.Length != 4)
			{
				throw new InvalidOperationException("Invalid number of meshes in OuterClothing model.");
			}
			base.MeshDrawOrders[0] = model.Meshes.IndexOf(model.FindMesh("Leg1", true));
			base.MeshDrawOrders[1] = model.Meshes.IndexOf(model.FindMesh("Leg2", true));
			base.MeshDrawOrders[2] = model.Meshes.IndexOf(model.FindMesh("Body", true));
			base.MeshDrawOrders[3] = model.Meshes.IndexOf(model.FindMesh("Head", true));
		}

		// Token: 0x04000D5B RID: 3419
		public ComponentHumanModel m_componentHumanModel;

		// Token: 0x04000D5C RID: 3420
		public ComponentCreature m_componentCreature;
	}
}
