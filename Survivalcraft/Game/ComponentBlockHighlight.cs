using System;
using Engine;
using Engine.Graphics;
using GameEntitySystem;
using TemplatesDatabase;

namespace Game
{
	// Token: 0x02000218 RID: 536
	public class ComponentBlockHighlight : Component, IDrawable, IUpdateable
	{
		// Token: 0x17000146 RID: 326
		// (get) Token: 0x060010D3 RID: 4307 RVA: 0x000A697F File Offset: 0x000A4B7F
		// (set) Token: 0x060010D4 RID: 4308 RVA: 0x000A6987 File Offset: 0x000A4B87
		public Point3? NearbyEditableCell { get; set; }

		// Token: 0x17000147 RID: 327
		// (get) Token: 0x060010D5 RID: 4309 RVA: 0x000A6990 File Offset: 0x000A4B90
		public UpdateOrder UpdateOrder
		{
			get
			{
				return UpdateOrder.BlockHighlight;
			}
		}

		// Token: 0x17000148 RID: 328
		// (get) Token: 0x060010D6 RID: 4310 RVA: 0x000A6997 File Offset: 0x000A4B97
		public int[] DrawOrders
		{
			get
			{
				return ComponentBlockHighlight.m_drawOrders;
			}
		}

		// Token: 0x060010D7 RID: 4311 RVA: 0x000A69A0 File Offset: 0x000A4BA0
		public void Update(float dt)
		{
			Camera activeCamera = this.m_componentPlayer.GameWidget.ActiveCamera;
			Ray3? ray = new Ray3?(new Ray3(activeCamera.ViewPosition, activeCamera.ViewDirection));
			this.NearbyEditableCell = null;
			if (ray != null)
			{
				this.m_highlightRaycastResult = this.m_componentPlayer.ComponentMiner.Raycast(ray.Value, RaycastMode.Digging, true, true, true);
				if (!(this.m_highlightRaycastResult is TerrainRaycastResult))
				{
					return;
				}
				TerrainRaycastResult terrainRaycastResult = (TerrainRaycastResult)this.m_highlightRaycastResult;
				if (terrainRaycastResult.Distance < 3f)
				{
					Point3 point = terrainRaycastResult.CellFace.Point;
					int cellValue = this.m_subsystemTerrain.Terrain.GetCellValue(point.X, point.Y, point.Z);
					Block obj = BlocksManager.Blocks[Terrain.ExtractContents(cellValue)];
					if (obj is CrossBlock)
					{
						terrainRaycastResult.Distance = MathUtils.Max(terrainRaycastResult.Distance, 0.1f);
						this.m_highlightRaycastResult = terrainRaycastResult;
					}
					if (obj.IsEditable_(cellValue))
					{
						this.NearbyEditableCell = new Point3?(terrainRaycastResult.CellFace.Point);
						return;
					}
				}
			}
			else
			{
				this.m_highlightRaycastResult = null;
			}
		}

		// Token: 0x060010D8 RID: 4312 RVA: 0x000A6AD8 File Offset: 0x000A4CD8
		public void Draw(Camera camera, int drawOrder)
		{
			if (camera.GameWidget.PlayerData == this.m_componentPlayer.PlayerData)
			{
				if (drawOrder == ComponentBlockHighlight.m_drawOrders[0])
				{
					this.DrawFillHighlight(camera);
					this.DrawOutlineHighlight(camera);
					this.DrawReticleHighlight(camera);
					return;
				}
				this.DrawRayHighlight(camera);
			}
		}

		// Token: 0x060010D9 RID: 4313 RVA: 0x000A6B24 File Offset: 0x000A4D24
		public override void Load(ValuesDictionary valuesDictionary, IdToEntityMap idToEntityMap)
		{
			this.m_subsystemTerrain = base.Project.FindSubsystem<SubsystemTerrain>(true);
			this.m_subsystemAnimatedTextures = base.Project.FindSubsystem<SubsystemAnimatedTextures>(true);
			this.m_subsystemSky = base.Project.FindSubsystem<SubsystemSky>(true);
			this.m_componentPlayer = base.Entity.FindComponent<ComponentPlayer>(true);
			this.m_shader = new Shader(ModsManager.GetInPakOrStorageFile<string>("Shaders/Highlight", ".vsh"), ModsManager.GetInPakOrStorageFile<string>("Shaders/Highlight", ".psh"), new ShaderMacro[]
			{
				new ShaderMacro("ShadowShader")
			});
		}

		// Token: 0x060010DA RID: 4314 RVA: 0x000A6BB8 File Offset: 0x000A4DB8
		public void DrawRayHighlight(Camera camera)
		{
			Ray3 ray = default(Ray3);
			float num;
			if (this.m_highlightRaycastResult is TerrainRaycastResult)
			{
				TerrainRaycastResult obj = (TerrainRaycastResult)this.m_highlightRaycastResult;
				ray = obj.Ray;
				num = MathUtils.Min(obj.Distance, 2f);
			}
			else if (this.m_highlightRaycastResult is BodyRaycastResult)
			{
				BodyRaycastResult obj2 = (BodyRaycastResult)this.m_highlightRaycastResult;
				ray = obj2.Ray;
				num = MathUtils.Min(obj2.Distance, 2f);
			}
			else if (this.m_highlightRaycastResult is MovingBlocksRaycastResult)
			{
				MovingBlocksRaycastResult obj3 = (MovingBlocksRaycastResult)this.m_highlightRaycastResult;
				ray = obj3.Ray;
				num = MathUtils.Min(obj3.Distance, 2f);
			}
			else
			{
				if (!(this.m_highlightRaycastResult is Ray3))
				{
					return;
				}
				ray = (Ray3)this.m_highlightRaycastResult;
				num = 2f;
			}
			Color color = Color.White * 0.5f;
			Color color2 = Color.Lerp(color, Color.Transparent, MathUtils.Saturate(num / 2f));
			FlatBatch3D flatBatch3D = this.m_primitivesRenderer3D.FlatBatch(0, null, null, null);
			flatBatch3D.QueueLine(ray.Position, ray.Position + ray.Direction * num, color, color2);
			flatBatch3D.Flush(camera.ViewProjectionMatrix, true);
		}

		// Token: 0x060010DB RID: 4315 RVA: 0x000A6CFF File Offset: 0x000A4EFF
		public void DrawReticleHighlight(Camera camera)
		{
		}

		// Token: 0x060010DC RID: 4316 RVA: 0x000A6D01 File Offset: 0x000A4F01
		public void DrawFillHighlight(Camera camera)
		{
		}

		// Token: 0x060010DD RID: 4317 RVA: 0x000A6D04 File Offset: 0x000A4F04
		public void DrawOutlineHighlight(Camera camera)
		{
			if (camera.UsesMovementControls || this.m_componentPlayer.ComponentHealth.Health <= 0f || !this.m_componentPlayer.ComponentGui.ControlsContainerWidget.IsVisible)
			{
				return;
			}
			if (this.m_componentPlayer.ComponentMiner.DigCellFace != null)
			{
				CellFace value = this.m_componentPlayer.ComponentMiner.DigCellFace.Value;
				BoundingBox cellFaceBoundingBox = this.GetCellFaceBoundingBox(value.Point);
				float num = this.m_subsystemSky.CalculateFog(camera.ViewPosition, cellFaceBoundingBox.Center());
				Color color = Color.MultiplyNotSaturated(Color.Black, 1f - num);
				ComponentBlockHighlight.DrawBoundingBoxFace(this.m_primitivesRenderer3D.FlatBatch(0, DepthStencilState.None, null, null), value.Face, cellFaceBoundingBox.Min, cellFaceBoundingBox.Max, color);
			}
			else
			{
				if (!this.m_componentPlayer.ComponentAimingSights.IsSightsVisible && (SettingsManager.LookControlMode == LookControlMode.SplitTouch || !this.m_componentPlayer.ComponentInput.IsControlledByTouch) && this.m_highlightRaycastResult is TerrainRaycastResult)
				{
					CellFace cellFace = ((TerrainRaycastResult)this.m_highlightRaycastResult).CellFace;
					BoundingBox cellFaceBoundingBox2 = this.GetCellFaceBoundingBox(cellFace.Point);
					float num2 = this.m_subsystemSky.CalculateFog(camera.ViewPosition, cellFaceBoundingBox2.Center());
					Color color2 = Color.MultiplyNotSaturated(Color.Black, 1f - num2);
					ComponentBlockHighlight.DrawBoundingBoxFace(this.m_primitivesRenderer3D.FlatBatch(0, DepthStencilState.None, null, null), cellFace.Face, cellFaceBoundingBox2.Min, cellFaceBoundingBox2.Max, color2);
				}
				if (this.NearbyEditableCell != null)
				{
					BoundingBox cellFaceBoundingBox3 = this.GetCellFaceBoundingBox(this.NearbyEditableCell.Value);
					float num3 = this.m_subsystemSky.CalculateFog(camera.ViewPosition, cellFaceBoundingBox3.Center());
					Color color3 = Color.MultiplyNotSaturated(Color.Black, 1f - num3);
					this.m_primitivesRenderer3D.FlatBatch(0, DepthStencilState.None, null, null).QueueBoundingBox(cellFaceBoundingBox3, color3);
				}
			}
			this.m_primitivesRenderer3D.Flush(camera.ViewProjectionMatrix, true, int.MaxValue);
		}

		// Token: 0x060010DE RID: 4318 RVA: 0x000A6F34 File Offset: 0x000A5134
		public static void DrawBoundingBoxFace(FlatBatch3D batch, int face, Vector3 c1, Vector3 c2, Color color)
		{
			switch (face)
			{
			case 0:
				batch.QueueLine(new Vector3(c1.X, c1.Y, c2.Z), new Vector3(c2.X, c1.Y, c2.Z), color);
				batch.QueueLine(new Vector3(c2.X, c2.Y, c2.Z), new Vector3(c1.X, c2.Y, c2.Z), color);
				batch.QueueLine(new Vector3(c2.X, c1.Y, c2.Z), new Vector3(c2.X, c2.Y, c2.Z), color);
				batch.QueueLine(new Vector3(c1.X, c2.Y, c2.Z), new Vector3(c1.X, c1.Y, c2.Z), color);
				return;
			case 1:
				batch.QueueLine(new Vector3(c2.X, c1.Y, c2.Z), new Vector3(c2.X, c2.Y, c2.Z), color);
				batch.QueueLine(new Vector3(c2.X, c1.Y, c1.Z), new Vector3(c2.X, c2.Y, c1.Z), color);
				batch.QueueLine(new Vector3(c2.X, c2.Y, c1.Z), new Vector3(c2.X, c2.Y, c2.Z), color);
				batch.QueueLine(new Vector3(c2.X, c1.Y, c1.Z), new Vector3(c2.X, c1.Y, c2.Z), color);
				return;
			case 2:
				batch.QueueLine(new Vector3(c1.X, c1.Y, c1.Z), new Vector3(c2.X, c1.Y, c1.Z), color);
				batch.QueueLine(new Vector3(c2.X, c1.Y, c1.Z), new Vector3(c2.X, c2.Y, c1.Z), color);
				batch.QueueLine(new Vector3(c2.X, c2.Y, c1.Z), new Vector3(c1.X, c2.Y, c1.Z), color);
				batch.QueueLine(new Vector3(c1.X, c2.Y, c1.Z), new Vector3(c1.X, c1.Y, c1.Z), color);
				return;
			case 3:
				batch.QueueLine(new Vector3(c1.X, c2.Y, c2.Z), new Vector3(c1.X, c1.Y, c2.Z), color);
				batch.QueueLine(new Vector3(c1.X, c2.Y, c1.Z), new Vector3(c1.X, c1.Y, c1.Z), color);
				batch.QueueLine(new Vector3(c1.X, c1.Y, c1.Z), new Vector3(c1.X, c1.Y, c2.Z), color);
				batch.QueueLine(new Vector3(c1.X, c2.Y, c1.Z), new Vector3(c1.X, c2.Y, c2.Z), color);
				return;
			case 4:
				batch.QueueLine(new Vector3(c2.X, c2.Y, c2.Z), new Vector3(c1.X, c2.Y, c2.Z), color);
				batch.QueueLine(new Vector3(c2.X, c2.Y, c1.Z), new Vector3(c1.X, c2.Y, c1.Z), color);
				batch.QueueLine(new Vector3(c1.X, c2.Y, c1.Z), new Vector3(c1.X, c2.Y, c2.Z), color);
				batch.QueueLine(new Vector3(c2.X, c2.Y, c1.Z), new Vector3(c2.X, c2.Y, c2.Z), color);
				return;
			case 5:
				batch.QueueLine(new Vector3(c1.X, c1.Y, c2.Z), new Vector3(c2.X, c1.Y, c2.Z), color);
				batch.QueueLine(new Vector3(c1.X, c1.Y, c1.Z), new Vector3(c2.X, c1.Y, c1.Z), color);
				batch.QueueLine(new Vector3(c1.X, c1.Y, c1.Z), new Vector3(c1.X, c1.Y, c2.Z), color);
				batch.QueueLine(new Vector3(c2.X, c1.Y, c1.Z), new Vector3(c2.X, c1.Y, c2.Z), color);
				return;
			default:
				return;
			}
		}

		// Token: 0x060010DF RID: 4319 RVA: 0x000A7478 File Offset: 0x000A5678
		public BoundingBox GetCellFaceBoundingBox(Point3 point)
		{
			int cellValue = this.m_subsystemTerrain.Terrain.GetCellValue(point.X, point.Y, point.Z);
			BoundingBox[] customCollisionBoxes = BlocksManager.Blocks[Terrain.ExtractContents(cellValue)].GetCustomCollisionBoxes(this.m_subsystemTerrain, cellValue);
			Vector3 vector = new Vector3((float)point.X, (float)point.Y, (float)point.Z);
			if (customCollisionBoxes.Length != 0)
			{
				BoundingBox? boundingBox = null;
				for (int i = 0; i < customCollisionBoxes.Length; i++)
				{
					if (customCollisionBoxes[i] != default(BoundingBox))
					{
						boundingBox = new BoundingBox?((boundingBox != null) ? BoundingBox.Union(boundingBox.Value, customCollisionBoxes[i]) : customCollisionBoxes[i]);
					}
				}
				if (boundingBox == null)
				{
					boundingBox = new BoundingBox?(new BoundingBox(Vector3.Zero, Vector3.One));
				}
				return new BoundingBox(boundingBox.Value.Min + vector, boundingBox.Value.Max + vector);
			}
			return new BoundingBox(vector, vector + Vector3.One);
		}

		// Token: 0x04000A24 RID: 2596
		public SubsystemTerrain m_subsystemTerrain;

		// Token: 0x04000A25 RID: 2597
		public SubsystemAnimatedTextures m_subsystemAnimatedTextures;

		// Token: 0x04000A26 RID: 2598
		public SubsystemSky m_subsystemSky;

		// Token: 0x04000A27 RID: 2599
		public ComponentPlayer m_componentPlayer;

		// Token: 0x04000A28 RID: 2600
		public PrimitivesRenderer3D m_primitivesRenderer3D = new PrimitivesRenderer3D();

		// Token: 0x04000A29 RID: 2601
		public Shader m_shader;

		// Token: 0x04000A2A RID: 2602
		public CellFace m_cellFace;

		// Token: 0x04000A2B RID: 2603
		public int m_value;

		// Token: 0x04000A2C RID: 2604
		public object m_highlightRaycastResult;

		// Token: 0x04000A2D RID: 2605
		public static int[] m_drawOrders = new int[]
		{
			1,
			2000
		};
	}
}
