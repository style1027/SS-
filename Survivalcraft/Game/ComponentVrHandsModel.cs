using System;
using Engine;
using Engine.Graphics;
using GameEntitySystem;
using TemplatesDatabase;

namespace Game
{
	// Token: 0x02000263 RID: 611
	public class ComponentVrHandsModel : Component, IDrawable, IUpdateable
	{
		// Token: 0x170002B5 RID: 693
		// (get) Token: 0x0600161A RID: 5658 RVA: 0x000D1D8E File Offset: 0x000CFF8E
		// (set) Token: 0x0600161B RID: 5659 RVA: 0x000D1D96 File Offset: 0x000CFF96
		public Vector3 ItemOffsetOrder { get; set; }

		// Token: 0x170002B6 RID: 694
		// (get) Token: 0x0600161C RID: 5660 RVA: 0x000D1D9F File Offset: 0x000CFF9F
		// (set) Token: 0x0600161D RID: 5661 RVA: 0x000D1DA7 File Offset: 0x000CFFA7
		public Vector3 ItemRotationOrder { get; set; }

		// Token: 0x170002B7 RID: 695
		// (get) Token: 0x0600161E RID: 5662 RVA: 0x000D1DB0 File Offset: 0x000CFFB0
		public int[] DrawOrders
		{
			get
			{
				return ComponentVrHandsModel.m_drawOrders;
			}
		}

		// Token: 0x170002B8 RID: 696
		// (get) Token: 0x0600161F RID: 5663 RVA: 0x000D1DB7 File Offset: 0x000CFFB7
		public UpdateOrder UpdateOrder
		{
			get
			{
				return UpdateOrder.FirstPersonModels;
			}
		}

		// Token: 0x06001620 RID: 5664 RVA: 0x000D1DBC File Offset: 0x000CFFBC
		public void Draw(Camera camera, int drawOrder)
		{
			if (this.m_componentPlayer.ComponentHealth.Health <= 0f || !camera.GameWidget.IsEntityFirstPersonTarget(base.Entity) || !this.m_componentPlayer.ComponentInput.IsControlledByVr)
			{
				return;
			}
			Vector3 eyePosition = this.m_componentPlayer.ComponentCreatureModel.EyePosition;
			int x = Terrain.ToCell(eyePosition.X);
			int num = Terrain.ToCell(eyePosition.Y);
			int z = Terrain.ToCell(eyePosition.Z);
			int activeBlockValue = this.m_componentMiner.ActiveBlockValue;
			if (Time.FrameStartTime >= this.m_nextHandLightTime)
			{
				float? num2 = LightingManager.CalculateSmoothLight(this.m_subsystemTerrain, eyePosition);
				if (num2 != null)
				{
					this.m_nextHandLightTime = Time.FrameStartTime + 0.1;
					this.m_handLight = num2.Value;
				}
			}
			Matrix identity = Matrix.Identity;
			if (this.m_pokeAnimationTime > 0f)
			{
				float num3 = MathUtils.Sin(MathUtils.Sqrt(this.m_pokeAnimationTime) * 3.1415927f);
				if (activeBlockValue != 0)
				{
					identity *= Matrix.CreateRotationX((0f - MathUtils.DegToRad(90f)) * num3);
				}
				else
				{
					identity *= Matrix.CreateRotationX((0f - MathUtils.DegToRad(45f)) * num3);
				}
			}
			if (!VrManager.IsControllerPresent(VrController.Right))
			{
				return;
			}
			Matrix i = VrManager.HmdMatrixInverted * Matrix.CreateWorld(camera.ViewPosition, camera.ViewDirection, camera.ViewUp) * camera.ViewMatrix;
			Matrix controllerMatrix = VrManager.GetControllerMatrix(VrController.Right);
			if (activeBlockValue == 0)
			{
				Display.DepthStencilState = DepthStencilState.Default;
				Display.RasterizerState = RasterizerState.CullCounterClockwiseScissor;
				ComponentVrHandsModel.m_shader.Texture = this.m_componentPlayer.ComponentCreatureModel.TextureOverride;
				ComponentVrHandsModel.m_shader.SamplerState = SamplerState.PointClamp;
				ComponentVrHandsModel.m_shader.MaterialColor = Vector4.One;
				ComponentVrHandsModel.m_shader.AmbientLightColor = new Vector3(this.m_handLight * LightingManager.LightAmbient);
				ComponentVrHandsModel.m_shader.DiffuseLightColor1 = new Vector3(this.m_handLight);
				ComponentVrHandsModel.m_shader.DiffuseLightColor2 = new Vector3(this.m_handLight);
				ComponentVrHandsModel.m_shader.LightDirection1 = -Vector3.TransformNormal(LightingManager.DirectionToLight1, camera.ViewMatrix);
				ComponentVrHandsModel.m_shader.LightDirection2 = -Vector3.TransformNormal(LightingManager.DirectionToLight2, camera.ViewMatrix);
				ComponentVrHandsModel.m_shader.Transforms.View = Matrix.Identity;
				ComponentVrHandsModel.m_shader.Transforms.Projection = camera.ProjectionMatrix;
				ComponentVrHandsModel.m_shader.Transforms.World[0] = Matrix.CreateScale(0.01f) * identity * controllerMatrix * i;
				using (ReadOnlyList<ModelMesh>.Enumerator enumerator = this.m_vrHandModel.Meshes.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						ModelMesh mesh = enumerator.Current;
						foreach (ModelMeshPart meshPart in mesh.MeshParts)
						{
							Display.DrawIndexed(PrimitiveType.TriangleList, ComponentVrHandsModel.m_shader, meshPart.VertexBuffer, meshPart.IndexBuffer, meshPart.StartIndex, meshPart.IndicesCount);
						}
					}
					goto IL_4A2;
				}
			}
			if (num >= 0 && num <= 255)
			{
				TerrainChunk chunkAtCell = this.m_subsystemTerrain.Terrain.GetChunkAtCell(x, z);
				if (chunkAtCell != null && chunkAtCell.State >= TerrainChunkState.InvalidVertices1)
				{
					this.m_itemLight = this.m_subsystemTerrain.Terrain.GetCellLightFast(x, num, z);
				}
			}
			int num4 = Terrain.ExtractContents(activeBlockValue);
			Block block = BlocksManager.Blocks[num4];
			Vector3 vector = block.InHandRotation * 0.017453292f + this.m_itemRotation;
			Matrix matrix = Matrix.CreateFromYawPitchRoll(vector.Y, vector.X, vector.Z) * Matrix.CreateTranslation(block.InHandOffset) * identity * Matrix.CreateTranslation(this.m_itemOffset) * controllerMatrix * i;
			this.m_drawBlockEnvironmentData.SubsystemTerrain = this.m_subsystemTerrain;
			this.m_drawBlockEnvironmentData.InWorldMatrix = matrix;
			this.m_drawBlockEnvironmentData.Light = this.m_itemLight;
			this.m_drawBlockEnvironmentData.Humidity = this.m_subsystemTerrain.Terrain.GetHumidity(x, z);
			this.m_drawBlockEnvironmentData.Temperature = this.m_subsystemTerrain.Terrain.GetTemperature(x, z) + SubsystemWeather.GetTemperatureAdjustmentAtHeight(num);
			block.DrawBlock(this.m_primitivesRenderer, activeBlockValue, Color.White, block.InHandScale, ref matrix, this.m_drawBlockEnvironmentData);
			IL_4A2:
			this.m_primitivesRenderer.Flush(camera.ProjectionMatrix, true, int.MaxValue);
		}

		// Token: 0x06001621 RID: 5665 RVA: 0x000D22A0 File Offset: 0x000D04A0
		public void Update(float dt)
		{
			this.m_pokeAnimationTime = this.m_componentMiner.PokingPhase;
			this.m_itemOffset = Vector3.Lerp(this.m_itemOffset, this.ItemOffsetOrder, MathUtils.Saturate(10f * dt));
			this.m_itemRotation = Vector3.Lerp(this.m_itemRotation, this.ItemRotationOrder, MathUtils.Saturate(10f * dt));
			this.ItemOffsetOrder = Vector3.Zero;
			this.ItemRotationOrder = Vector3.Zero;
		}

		// Token: 0x06001622 RID: 5666 RVA: 0x000D231C File Offset: 0x000D051C
		public override void Load(ValuesDictionary valuesDictionary, IdToEntityMap idToEntityMap)
		{
			this.m_subsystemTerrain = base.Project.FindSubsystem<SubsystemTerrain>(true);
			this.m_componentPlayer = base.Entity.FindComponent<ComponentPlayer>(true);
			this.m_componentMiner = base.Entity.FindComponent<ComponentMiner>(true);
			this.m_vrHandModel = ContentManager.Get<Model>(valuesDictionary.GetValue<string>("VrHandModelName"), null);
		}

		// Token: 0x04000E93 RID: 3731
		public SubsystemTerrain m_subsystemTerrain;

		// Token: 0x04000E94 RID: 3732
		public ComponentPlayer m_componentPlayer;

		// Token: 0x04000E95 RID: 3733
		public ComponentMiner m_componentMiner;

		// Token: 0x04000E96 RID: 3734
		public Model m_vrHandModel;

		// Token: 0x04000E97 RID: 3735
		public Vector3 m_itemOffset;

		// Token: 0x04000E98 RID: 3736
		public Vector3 m_itemRotation;

		// Token: 0x04000E99 RID: 3737
		public float m_pokeAnimationTime;

		// Token: 0x04000E9A RID: 3738
		public double m_nextHandLightTime;

		// Token: 0x04000E9B RID: 3739
		public float m_handLight;

		// Token: 0x04000E9C RID: 3740
		public int m_itemLight;

		// Token: 0x04000E9D RID: 3741
		public DrawBlockEnvironmentData m_drawBlockEnvironmentData = new DrawBlockEnvironmentData();

		// Token: 0x04000E9E RID: 3742
		public PrimitivesRenderer3D m_primitivesRenderer = new PrimitivesRenderer3D();

		// Token: 0x04000E9F RID: 3743
		public static LitShader m_shader = new LitShader(2, false, false, true, false, false, 1);

		// Token: 0x04000EA0 RID: 3744
		public static int[] m_drawOrders = new int[]
		{
			1
		};
	}
}
