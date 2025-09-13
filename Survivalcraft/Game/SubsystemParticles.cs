using System;
using System.Collections.Generic;
using Engine;
using Engine.Graphics;
using GameEntitySystem;
using TemplatesDatabase;

namespace Game
{
	// Token: 0x020001EB RID: 491
	public class SubsystemParticles : Subsystem, IDrawable, IUpdateable
	{
		// Token: 0x170000C7 RID: 199
		// (get) Token: 0x06000EA0 RID: 3744 RVA: 0x0009117C File Offset: 0x0008F37C
		public UpdateOrder UpdateOrder
		{
			get
			{
				return UpdateOrder.Default;
			}
		}

		// Token: 0x170000C8 RID: 200
		// (get) Token: 0x06000EA1 RID: 3745 RVA: 0x0009117F File Offset: 0x0008F37F
		// (set) Token: 0x06000EA2 RID: 3746 RVA: 0x00091187 File Offset: 0x0008F387
		public SubsystemSky SubsystemSky { get; private set; }

		// Token: 0x170000C9 RID: 201
		// (get) Token: 0x06000EA3 RID: 3747 RVA: 0x00091190 File Offset: 0x0008F390
		public int[] DrawOrders
		{
			get
			{
				return this.m_drawOrders;
			}
		}

		// Token: 0x06000EA4 RID: 3748 RVA: 0x00091198 File Offset: 0x0008F398
		public void AddParticleSystem(ParticleSystemBase particleSystem)
		{
			this.AddNetParticleSystem(particleSystem);
		}

		// Token: 0x06000EA5 RID: 3749 RVA: 0x000911A1 File Offset: 0x0008F3A1
		public void AddNetParticleSystem(ParticleSystemBase particleSystem)
		{
			if (particleSystem.SubsystemParticles == null)
			{
				this.m_particleSystems.Add(particleSystem, true);
				particleSystem.SubsystemParticles = this;
				particleSystem.OnAdded();
				return;
			}
			throw new InvalidOperationException("Particle system is already added.");
		}

		// Token: 0x06000EA6 RID: 3750 RVA: 0x000911D0 File Offset: 0x0008F3D0
		public void RemoveParticleSystem(ParticleSystemBase particleSystem)
		{
			this.RemoveNetParticleSystem(particleSystem);
		}

		// Token: 0x06000EA7 RID: 3751 RVA: 0x000911D9 File Offset: 0x0008F3D9
		public void RemoveNetParticleSystem(ParticleSystemBase particleSystem)
		{
			if (particleSystem.SubsystemParticles == this)
			{
				particleSystem.OnRemoved();
				this.m_particleSystems.Remove(particleSystem);
				particleSystem.SubsystemParticles = null;
				return;
			}
			throw new InvalidOperationException("Particle system is not added.");
		}

		// Token: 0x06000EA8 RID: 3752 RVA: 0x00091209 File Offset: 0x0008F409
		public bool ContainsParticleSystem(ParticleSystemBase particleSystem)
		{
			return particleSystem.SubsystemParticles == this;
		}

		// Token: 0x06000EA9 RID: 3753 RVA: 0x00091214 File Offset: 0x0008F414
		public override void Load(ValuesDictionary valuesDictionary)
		{
			this.m_subsystemTime = base.Project.FindSubsystem<SubsystemTime>(true);
			this.SubsystemSky = base.Project.FindSubsystem<SubsystemSky>(true);
		}

		// Token: 0x06000EAA RID: 3754 RVA: 0x0009123C File Offset: 0x0008F43C
		public void Update(float dt)
		{
			if (this.ParticleSystemsSimulate)
			{
				this.m_endedParticleSystems.Clear();
				foreach (ParticleSystemBase key in this.m_particleSystems.Keys)
				{
					if (key.Simulate(this.m_subsystemTime.GameTimeDelta))
					{
						this.m_endedParticleSystems.Add(key);
					}
				}
				foreach (ParticleSystemBase endedParticleSystem in this.m_endedParticleSystems)
				{
					this.RemoveParticleSystem(endedParticleSystem);
				}
			}
		}

		// Token: 0x06000EAB RID: 3755 RVA: 0x00091304 File Offset: 0x0008F504
		public void Draw(Camera camera, int drawOrder)
		{
			if (this.ParticleSystemsDraw)
			{
				foreach (ParticleSystemBase key in this.m_particleSystems.Keys)
				{
					key.Draw(camera);
				}
				Shader shader = ContentManager.Get<Shader>("Shaders/AlphaTested", null);
				shader.GetParameter("u_origin", false).SetValue(Vector2.Zero);
				shader.GetParameter("u_viewProjectionMatrix", false).SetValue(camera.ViewProjectionMatrix);
				shader.GetParameter("u_viewPosition", false).SetValue(camera.ViewPosition);
				shader.GetParameter("u_fogYMultiplier", false).SetValue(this.SubsystemSky.VisibilityRangeYMultiplier);
				shader.GetParameter("u_fogColor", false).SetValue(new Vector3(this.SubsystemSky.ViewFogColor));
				shader.GetParameter("u_hazeStartDensity", false).SetValue(new Vector2(this.SubsystemSky.ViewHazeStart, this.SubsystemSky.ViewHazeDensity));
				shader.GetParameter("u_fogBottomTopDensity", false).SetValue(new Vector3(this.SubsystemSky.ViewFogBottom, this.SubsystemSky.ViewFogTop, this.SubsystemSky.ViewFogDensity));
				shader.GetParameter("u_alphaThreshold", false).SetValue(0f);
				ShaderParameter parameter = shader.GetParameter("u_texture", false);
				ShaderParameter parameter2 = shader.GetParameter("u_samplerState", false);
				foreach (TexturedBatch3D texturedBatch in this.PrimitivesRenderer.TexturedBatches)
				{
					Display.DepthStencilState = texturedBatch.DepthStencilState;
					Display.RasterizerState = texturedBatch.RasterizerState;
					Display.BlendState = texturedBatch.BlendState;
					parameter.SetValue(texturedBatch.Texture);
					parameter2.SetValue(texturedBatch.SamplerState);
					texturedBatch.FlushWithDeviceState(shader, true);
				}
				this.PrimitivesRenderer.Flush(camera.ViewProjectionMatrix, true, int.MaxValue);
			}
		}

		// Token: 0x0400089A RID: 2202
		public SubsystemTime m_subsystemTime;

		// Token: 0x0400089B RID: 2203
		public Dictionary<ParticleSystemBase, bool> m_particleSystems = new Dictionary<ParticleSystemBase, bool>();

		// Token: 0x0400089C RID: 2204
		public PrimitivesRenderer3D PrimitivesRenderer = new PrimitivesRenderer3D();

		// Token: 0x0400089D RID: 2205
		public bool ParticleSystemsDraw = true;

		// Token: 0x0400089E RID: 2206
		public bool ParticleSystemsSimulate = true;

		// Token: 0x0400089F RID: 2207
		public int[] m_drawOrders = new int[]
		{
			300
		};

		// Token: 0x040008A0 RID: 2208
		public List<ParticleSystemBase> m_endedParticleSystems = new List<ParticleSystemBase>();
	}
}
