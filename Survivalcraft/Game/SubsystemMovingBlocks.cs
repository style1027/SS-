using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using Engine;
using Engine.Graphics;
using Engine.Serialization;
using Game.NetWork;
using Game.NetWork.Packages;
using GameEntitySystem;
using TemplatesDatabase;

namespace Game
{
	// Token: 0x020001E6 RID: 486
	public class SubsystemMovingBlocks : Subsystem, IUpdateable, IDrawable
	{
		// Token: 0x170000C3 RID: 195
		// (get) Token: 0x06000E62 RID: 3682 RVA: 0x0008EA10 File Offset: 0x0008CC10
		public IReadOnlyList<IMovingBlockSet> MovingBlockSets
		{
			get
			{
				return this.m_movingBlockSets;
			}
		}

		// Token: 0x170000C4 RID: 196
		// (get) Token: 0x06000E63 RID: 3683 RVA: 0x0008EA18 File Offset: 0x0008CC18
		public UpdateOrder UpdateOrder
		{
			get
			{
				return UpdateOrder.Default;
			}
		}

		// Token: 0x170000C5 RID: 197
		// (get) Token: 0x06000E64 RID: 3684 RVA: 0x0008EA1B File Offset: 0x0008CC1B
		public int[] DrawOrders
		{
			get
			{
				return SubsystemMovingBlocks.m_drawOrders;
			}
		}

		// Token: 0x14000006 RID: 6
		// (add) Token: 0x06000E65 RID: 3685 RVA: 0x0008EA24 File Offset: 0x0008CC24
		// (remove) Token: 0x06000E66 RID: 3686 RVA: 0x0008EA5C File Offset: 0x0008CC5C
		public event Action<IMovingBlockSet, Point3> CollidedWithTerrain;

		// Token: 0x14000007 RID: 7
		// (add) Token: 0x06000E67 RID: 3687 RVA: 0x0008EA94 File Offset: 0x0008CC94
		// (remove) Token: 0x06000E68 RID: 3688 RVA: 0x0008EACC File Offset: 0x0008CCCC
		public event Action<IMovingBlockSet> Stopped;

		// Token: 0x06000E69 RID: 3689 RVA: 0x0008EB04 File Offset: 0x0008CD04
		public IMovingBlockSet AddMovingBlockSet(Vector3 position, Vector3 targetPosition, float speed, float acceleration, float drag, Vector2 smoothness, IEnumerable<MovingBlock> blocks, string id, object tag, bool testCollision)
		{
			SubsystemMovingBlocks.MovingBlockSet movingBlockSet = new SubsystemMovingBlocks.MovingBlockSet
			{
				Position = position,
				StartPosition = position,
				TargetPosition = targetPosition,
				Speed = speed,
				Acceleration = acceleration,
				Drag = drag,
				Smoothness = smoothness,
				Id = id,
				Tag = tag,
				Blocks = blocks.ToList<MovingBlock>()
			};
			movingBlockSet.UpdateBox();
			if (testCollision)
			{
				this.MovingBlocksCollision(movingBlockSet);
				if (movingBlockSet.Stop)
				{
					return null;
				}
			}
			if (this.m_canGenerateGeometry)
			{
				this.GenerateGeometry(movingBlockSet);
			}
			if (CommonLib.WorkType != WorkType.Client)
			{
				this.m_movingBlockSets.Add(movingBlockSet);
				CommonLib.Net.QueuePackage(new MovingBlockPackage(movingBlockSet));
			}
			return movingBlockSet;
		}

		// Token: 0x06000E6A RID: 3690 RVA: 0x0008EBB7 File Offset: 0x0008CDB7
		public void RemoveMovingBlockSet(IMovingBlockSet movingBlockSet)
		{
			if (CommonLib.WorkType == WorkType.Client)
			{
				return;
			}
			this.RemoveMovingBlockSetLogic(movingBlockSet);
			CommonLib.Net.QueuePackage(new MovingBlockPackage(movingBlockSet, false));
		}

		// Token: 0x06000E6B RID: 3691 RVA: 0x0008EBDC File Offset: 0x0008CDDC
		public void RemoveMovingBlockSetLogic(IMovingBlockSet movingBlockSet)
		{
			SubsystemMovingBlocks.MovingBlockSet movingBlockSet2 = (SubsystemMovingBlocks.MovingBlockSet)movingBlockSet;
			if (this.m_movingBlockSets.Remove(movingBlockSet2))
			{
				this.m_removing.Add(movingBlockSet2);
				movingBlockSet2.RemainCounter = 4;
			}
		}

		// Token: 0x06000E6C RID: 3692 RVA: 0x0008EC14 File Offset: 0x0008CE14
		public void FindMovingBlocks(BoundingBox boundingBox, bool extendToFillCells, DynamicArray<IMovingBlockSet> result)
		{
			foreach (SubsystemMovingBlocks.MovingBlockSet movingBlockSet in this.m_movingBlockSets)
			{
				if (SubsystemMovingBlocks.ExclusiveBoxIntersection(boundingBox, movingBlockSet.BoundingBox(extendToFillCells)))
				{
					result.Add(movingBlockSet);
				}
			}
		}

		// Token: 0x06000E6D RID: 3693 RVA: 0x0008EC78 File Offset: 0x0008CE78
		public IMovingBlockSet FindMovingBlocks(string id, object tag)
		{
			foreach (SubsystemMovingBlocks.MovingBlockSet movingBlockSet in this.m_movingBlockSets)
			{
				if (movingBlockSet.Id == id && object.Equals(movingBlockSet.Tag, tag))
				{
					return movingBlockSet;
				}
			}
			return null;
		}

		// Token: 0x06000E6E RID: 3694 RVA: 0x0008ECE8 File Offset: 0x0008CEE8
		public MovingBlocksRaycastResult? Raycast(Vector3 start, Vector3 end, bool extendToFillCells)
		{
			Ray3 ray = new Ray3(start, Vector3.Normalize(end - start));
			BoundingBox boundingBox = new BoundingBox(Vector3.Min(start, end), Vector3.Max(start, end));
			this.m_result.Clear();
			this.FindMovingBlocks(boundingBox, extendToFillCells, this.m_result);
			float num = float.MaxValue;
			SubsystemMovingBlocks.MovingBlockSet movingBlockSet = null;
			foreach (IMovingBlockSet movingBlockSet2 in this.m_result)
			{
				SubsystemMovingBlocks.MovingBlockSet item = (SubsystemMovingBlocks.MovingBlockSet)movingBlockSet2;
				BoundingBox box = item.BoundingBox(extendToFillCells);
				float? num2 = ray.Intersection(box);
				if (num2 != null && num2.Value < num)
				{
					num = num2.Value;
					movingBlockSet = item;
				}
			}
			if (movingBlockSet != null)
			{
				return new MovingBlocksRaycastResult?(new MovingBlocksRaycastResult
				{
					Ray = ray,
					Distance = num,
					MovingBlockSet = movingBlockSet
				});
			}
			return null;
		}

		// Token: 0x06000E6F RID: 3695 RVA: 0x0008EDF0 File Offset: 0x0008CFF0
		public void Update(float dt)
		{
			this.m_canGenerateGeometry = true;
			foreach (SubsystemMovingBlocks.MovingBlockSet movingBlockSet in this.m_movingBlockSets)
			{
				TerrainChunk chunkAtCell = this.m_subsystemTerrain.Terrain.GetChunkAtCell(Terrain.ToCell(movingBlockSet.Position.X), Terrain.ToCell(movingBlockSet.Position.Z));
				if (chunkAtCell != null && chunkAtCell.State > TerrainChunkState.InvalidContents4)
				{
					movingBlockSet.Speed += movingBlockSet.Acceleration * this.m_subsystemTime.GameTimeDelta;
					if (movingBlockSet.Drag != 0f)
					{
						movingBlockSet.Speed *= MathUtils.Pow(1f - movingBlockSet.Drag, this.m_subsystemTime.GameTimeDelta);
					}
					float x = Vector3.Distance(movingBlockSet.StartPosition, movingBlockSet.Position);
					float num = Vector3.Distance(movingBlockSet.TargetPosition, movingBlockSet.Position);
					float num2 = (movingBlockSet.Smoothness.X > 0f) ? MathUtils.Saturate((MathUtils.Sqrt(x) + 0.05f) / movingBlockSet.Smoothness.X) : 1f;
					float num3 = (movingBlockSet.Smoothness.Y > 0f) ? MathUtils.Saturate((num + 0.05f) / movingBlockSet.Smoothness.Y) : 1f;
					float num4 = num2 * num3;
					bool flag = false;
					Vector3 vector = (num > 0f) ? ((movingBlockSet.TargetPosition - movingBlockSet.Position) / num) : Vector3.Zero;
					float x2 = (this.m_subsystemTime.GameTimeDelta > 0f) ? (0.95f / this.m_subsystemTime.GameTimeDelta) : 0f;
					float num5 = MathUtils.Min(movingBlockSet.Speed * num4, x2);
					if (num5 * this.m_subsystemTime.GameTimeDelta >= num)
					{
						movingBlockSet.Position = movingBlockSet.TargetPosition;
						movingBlockSet.CurrentVelocity = Vector3.Zero;
						flag = true;
					}
					else
					{
						movingBlockSet.CurrentVelocity = num5 / num * (movingBlockSet.TargetPosition - movingBlockSet.Position);
						movingBlockSet.Position += movingBlockSet.CurrentVelocity * this.m_subsystemTime.GameTimeDelta;
					}
					movingBlockSet.Stop = false;
					this.MovingBlocksCollision(movingBlockSet);
					this.TerrainCollision(movingBlockSet);
					if (movingBlockSet.Stop)
					{
						if (vector.X < 0f)
						{
							movingBlockSet.Position.X = MathUtils.Ceiling(movingBlockSet.Position.X);
						}
						else if (vector.X > 0f)
						{
							movingBlockSet.Position.X = MathUtils.Floor(movingBlockSet.Position.X);
						}
						if (vector.Y < 0f)
						{
							movingBlockSet.Position.Y = MathUtils.Ceiling(movingBlockSet.Position.Y);
						}
						else if (vector.Y > 0f)
						{
							movingBlockSet.Position.Y = MathUtils.Floor(movingBlockSet.Position.Y);
						}
						if (vector.Z < 0f)
						{
							movingBlockSet.Position.Z = MathUtils.Ceiling(movingBlockSet.Position.Z);
						}
						else if (vector.Z > 0f)
						{
							movingBlockSet.Position.Z = MathUtils.Floor(movingBlockSet.Position.Z);
						}
					}
					if (movingBlockSet.Stop || flag)
					{
						this.m_stopped.Add(movingBlockSet);
					}
				}
			}
			if (CommonLib.WorkType != WorkType.Client)
			{
				foreach (SubsystemMovingBlocks.MovingBlockSet item in this.m_stopped)
				{
					this.DoStop(item);
					CommonLib.Net.QueuePackage(new MovingBlockPackage(item, true));
				}
			}
			this.m_stopped.Clear();
		}

		// Token: 0x06000E70 RID: 3696 RVA: 0x0008F210 File Offset: 0x0008D410
		public void DoStop(SubsystemMovingBlocks.MovingBlockSet item)
		{
			Action<IMovingBlockSet> stopped = this.Stopped;
			if (stopped == null)
			{
				return;
			}
			stopped(item);
		}

		// Token: 0x06000E71 RID: 3697 RVA: 0x0008F224 File Offset: 0x0008D424
		public void Draw(Camera camera, int drawOrder)
		{
			this.m_vertices.Clear();
			this.m_indices.Clear();
			foreach (SubsystemMovingBlocks.MovingBlockSet movingBlockSet2 in this.m_movingBlockSets)
			{
				this.DrawMovingBlockSet(camera, movingBlockSet2);
			}
			int num = 0;
			while (num < this.m_removing.Count)
			{
				SubsystemMovingBlocks.MovingBlockSet movingBlockSet3 = this.m_removing[num];
				SubsystemMovingBlocks.MovingBlockSet movingBlockSet4 = movingBlockSet3;
				int remainCounter = movingBlockSet4.RemainCounter;
				movingBlockSet4.RemainCounter = remainCounter - 1;
				if (remainCounter > 0)
				{
					this.DrawMovingBlockSet(camera, movingBlockSet3);
					num++;
				}
				else
				{
					this.m_removing.RemoveAt(num);
				}
			}
			if (this.m_vertices.Count > 0)
			{
				Vector3 viewPosition = camera.ViewPosition;
				Vector3 v = new Vector3(MathUtils.Floor(viewPosition.X), 0f, MathUtils.Floor(viewPosition.Z));
				Matrix value = Matrix.CreateTranslation(v - viewPosition) * camera.ViewMatrix.OrientationMatrix * camera.ProjectionMatrix;
				Display.BlendState = BlendState.AlphaBlend;
				Display.DepthStencilState = DepthStencilState.Default;
				Display.RasterizerState = RasterizerState.CullCounterClockwiseScissor;
				this.m_shader.GetParameter("u_origin", false).SetValue(v.XZ);
				this.m_shader.GetParameter("u_viewProjectionMatrix", false).SetValue(value);
				this.m_shader.GetParameter("u_viewPosition", false).SetValue(camera.ViewPosition);
				this.m_shader.GetParameter("u_texture", false).SetValue(this.m_subsystemAnimatedTextures.AnimatedBlocksTexture);
				this.m_shader.GetParameter("u_samplerState", false).SetValue(SamplerState.PointClamp);
				this.m_shader.GetParameter("u_fogColor", false).SetValue(new Vector3(this.m_subsystemSky.ViewFogColor));
				this.m_shader.GetParameter("u_fogBottomTopDensity", false).SetValue(new Vector3(this.m_subsystemSky.ViewFogBottom, this.m_subsystemSky.ViewFogTop, this.m_subsystemSky.ViewFogDensity));
				this.m_shader.GetParameter("u_hazeStartDensity", false).SetValue(new Vector2(this.m_subsystemSky.ViewHazeStart, this.m_subsystemSky.ViewHazeDensity));
				this.m_shader.GetParameter("u_alphaThreshold", false).SetValue(0.5f);
				VertexBuffer vertexBuffer = new VertexBuffer(TerrainVertex.VertexDeclaration, this.m_vertices.Count);
				IndexBuffer indexBuffer = new IndexBuffer(IndexFormat.ThirtyTwoBits, this.m_indices.Count);
				vertexBuffer.SetData<TerrainVertex>(this.m_vertices.Array, 0, this.m_vertices.Count, 0);
				indexBuffer.SetData<int>(this.m_indices.Array, 0, this.m_indices.Count, 0);
				Display.DrawIndexed(PrimitiveType.TriangleList, this.m_shader, vertexBuffer, indexBuffer, 0, indexBuffer.IndicesCount);
				vertexBuffer.Dispose();
				indexBuffer.Dispose();
			}
		}

		// Token: 0x06000E72 RID: 3698 RVA: 0x0008F534 File Offset: 0x0008D734
		public override void Load(ValuesDictionary valuesDictionary)
		{
			this.m_subsystemTime = base.Project.FindSubsystem<SubsystemTime>(true);
			this.m_subsystemTerrain = base.Project.FindSubsystem<SubsystemTerrain>(true);
			this.m_subsystemSky = base.Project.FindSubsystem<SubsystemSky>(true);
			this.m_subsystemAnimatedTextures = base.Project.FindSubsystem<SubsystemAnimatedTextures>(true);
			this.m_shader = ContentManager.Get<Shader>("Shaders/AlphaTested", null);
			foreach (object obj in valuesDictionary.GetValue<ValuesDictionary>("MovingBlockSets").Values)
			{
				ValuesDictionary value9 = (ValuesDictionary)obj;
				this.LoadAndAddMovingItem(value9);
			}
		}

		// Token: 0x06000E73 RID: 3699 RVA: 0x0008F5EC File Offset: 0x0008D7EC
		public override void Save(ValuesDictionary valuesDictionary)
		{
			ValuesDictionary valuesDictionary2 = new ValuesDictionary();
			valuesDictionary.SetValue<ValuesDictionary>("MovingBlockSets", valuesDictionary2);
			int num = 0;
			foreach (SubsystemMovingBlocks.MovingBlockSet movingBlockSet in this.m_movingBlockSets)
			{
				valuesDictionary2.SetValue<ValuesDictionary>(num++.ToString(CultureInfo.InvariantCulture), SubsystemMovingBlocks.SaveMovingItem(movingBlockSet));
			}
		}

		// Token: 0x06000E74 RID: 3700 RVA: 0x0008F66C File Offset: 0x0008D86C
		public IMovingBlockSet LoadAndAddMovingItem(ValuesDictionary value9)
		{
			Vector3 value10 = value9.GetValue<Vector3>("Position");
			Vector3 value11 = value9.GetValue<Vector3>("TargetPosition");
			float value12 = value9.GetValue<float>("Speed");
			float value13 = value9.GetValue<float>("Acceleration");
			float value14 = value9.GetValue<float>("Drag");
			Vector2 value15 = value9.GetValue<Vector2>("Smoothness", Vector2.Zero);
			string value16 = value9.GetValue<string>("Id", null);
			object value17 = value9.GetValue<object>("Tag", null);
			List<MovingBlock> list = new List<MovingBlock>();
			string[] array = value9.GetValue<string>("Blocks").Split(new char[]
			{
				';'
			}, StringSplitOptions.RemoveEmptyEntries);
			foreach (string obj2 in array)
			{
				MovingBlock item = default(MovingBlock);
				string[] array2 = obj2.Split(new char[]
				{
					','
				}, StringSplitOptions.RemoveEmptyEntries);
				item.Value = HumanReadableConverter.ConvertFromString<int>(array2[0]);
				item.Offset.X = HumanReadableConverter.ConvertFromString<int>(array2[1]);
				item.Offset.Y = HumanReadableConverter.ConvertFromString<int>(array2[2]);
				item.Offset.Z = HumanReadableConverter.ConvertFromString<int>(array2[3]);
				list.Add(item);
			}
			return this.AddMovingBlockSet(value10, value11, value12, value13, value14, value15, list, value16, value17, false);
		}

		// Token: 0x06000E75 RID: 3701 RVA: 0x0008F7B8 File Offset: 0x0008D9B8
		public static ValuesDictionary SaveMovingItem(SubsystemMovingBlocks.MovingBlockSet movingBlockSet)
		{
			ValuesDictionary valuesDictionary3 = new ValuesDictionary();
			valuesDictionary3.SetValue<Vector3>("Position", movingBlockSet.Position);
			valuesDictionary3.SetValue<Vector3>("TargetPosition", movingBlockSet.TargetPosition);
			valuesDictionary3.SetValue<float>("Speed", movingBlockSet.Speed);
			valuesDictionary3.SetValue<float>("Acceleration", movingBlockSet.Acceleration);
			valuesDictionary3.SetValue<float>("Drag", movingBlockSet.Drag);
			if (movingBlockSet.Smoothness != Vector2.Zero)
			{
				valuesDictionary3.SetValue<Vector2>("Smoothness", movingBlockSet.Smoothness);
			}
			if (movingBlockSet.Id != null)
			{
				valuesDictionary3.SetValue<string>("Id", movingBlockSet.Id);
			}
			if (movingBlockSet.Tag != null)
			{
				valuesDictionary3.SetValue<object>("Tag", movingBlockSet.Tag);
			}
			StringBuilder stringBuilder = new StringBuilder();
			foreach (MovingBlock block in movingBlockSet.Blocks)
			{
				stringBuilder.Append(HumanReadableConverter.ConvertToString(block.Value));
				stringBuilder.Append(',');
				stringBuilder.Append(HumanReadableConverter.ConvertToString(block.Offset.X));
				stringBuilder.Append(',');
				stringBuilder.Append(HumanReadableConverter.ConvertToString(block.Offset.Y));
				stringBuilder.Append(',');
				stringBuilder.Append(HumanReadableConverter.ConvertToString(block.Offset.Z));
				stringBuilder.Append(';');
			}
			valuesDictionary3.SetValue<string>("Blocks", stringBuilder.ToString());
			return valuesDictionary3;
		}

		// Token: 0x06000E76 RID: 3702 RVA: 0x0008F964 File Offset: 0x0008DB64
		public override void Dispose()
		{
			if (this.m_blockGeometryGenerator != null && this.m_blockGeometryGenerator.Terrain != null)
			{
				this.m_blockGeometryGenerator.Terrain.Dispose();
			}
		}

		// Token: 0x06000E77 RID: 3703 RVA: 0x0008F98C File Offset: 0x0008DB8C
		public void MovingBlocksCollision(SubsystemMovingBlocks.MovingBlockSet movingBlockSet)
		{
			BoundingBox boundingBox = movingBlockSet.BoundingBox(true);
			this.m_result.Clear();
			this.FindMovingBlocks(boundingBox, true, this.m_result);
			for (int num = 0; num < this.m_result.Count; num++)
			{
				if (this.m_result.Array[num] != movingBlockSet)
				{
					movingBlockSet.Stop = true;
					return;
				}
			}
		}

		// Token: 0x06000E78 RID: 3704 RVA: 0x0008F9E8 File Offset: 0x0008DBE8
		public void TerrainCollision(SubsystemMovingBlocks.MovingBlockSet movingBlockSet)
		{
			Point3 point = default(Point3);
			point.X = (int)MathUtils.Floor((float)movingBlockSet.Box.Left + movingBlockSet.Position.X);
			point.Y = (int)MathUtils.Floor((float)movingBlockSet.Box.Top + movingBlockSet.Position.Y);
			point.Z = (int)MathUtils.Floor((float)movingBlockSet.Box.Near + movingBlockSet.Position.Z);
			Point3 point2 = default(Point3);
			point2.X = (int)MathUtils.Ceiling((float)movingBlockSet.Box.Right + movingBlockSet.Position.X);
			point2.Y = (int)MathUtils.Ceiling((float)movingBlockSet.Box.Bottom + movingBlockSet.Position.Y);
			point2.Z = (int)MathUtils.Ceiling((float)movingBlockSet.Box.Far + movingBlockSet.Position.Z);
			for (int i = point.X; i < point2.X; i++)
			{
				for (int j = point.Z; j < point2.Z; j++)
				{
					for (int k = point.Y; k < point2.Y; k++)
					{
						Territoriy territoriy;
						if (Terrain.ExtractContents(this.m_subsystemTerrain.Terrain.GetCellValue(i, k, j)) != 0)
						{
							Action<IMovingBlockSet, Point3> collidedWithTerrain = this.CollidedWithTerrain;
							if (collidedWithTerrain != null)
							{
								collidedWithTerrain(movingBlockSet, new Point3(i, k, j));
							}
						}
						else if (SubsystemBedrockBlockBehavior.CheckIsInTerritoriyBorder(i, j, out territoriy) && territoriy.IsVisible)
						{
							movingBlockSet.Stop = true;
						}
					}
				}
			}
		}

		// Token: 0x06000E79 RID: 3705 RVA: 0x0008FB84 File Offset: 0x0008DD84
		public void GenerateGeometry(SubsystemMovingBlocks.MovingBlockSet movingBlockSet)
		{
			Point3 point = default(Point3);
			point.X = ((movingBlockSet.CurrentVelocity.X > 0f) ? ((int)MathUtils.Floor(movingBlockSet.Position.X)) : (point.X = (int)MathUtils.Ceiling(movingBlockSet.Position.X)));
			point.Y = ((movingBlockSet.CurrentVelocity.Y > 0f) ? ((int)MathUtils.Floor(movingBlockSet.Position.Y)) : (point.Y = (int)MathUtils.Ceiling(movingBlockSet.Position.Y)));
			point.Z = ((movingBlockSet.CurrentVelocity.Z > 0f) ? ((int)MathUtils.Floor(movingBlockSet.Position.Z)) : (point.Z = (int)MathUtils.Ceiling(movingBlockSet.Position.Z)));
			if (!(point != movingBlockSet.GeometryGenerationPosition))
			{
				return;
			}
			Point3 p = new Point3(movingBlockSet.Box.Left, movingBlockSet.Box.Top, movingBlockSet.Box.Near);
			Point3 point2 = new Point3(movingBlockSet.Box.Width, movingBlockSet.Box.Height, movingBlockSet.Box.Depth);
			point2.Y = MathUtils.Min(point2.Y, 254);
			if (this.m_blockGeometryGenerator == null)
			{
				int x = 2;
				x = (int)MathUtils.NextPowerOf2((uint)x);
				this.m_blockGeometryGenerator = new BlockGeometryGenerator(new Terrain(), this.m_subsystemTerrain, null, base.Project.FindSubsystem<SubsystemFurnitureBlockBehavior>(true), null, base.Project.FindSubsystem<SubsystemPalette>(true));
				for (int i = 0; i < x; i++)
				{
					for (int j = 0; j < x; j++)
					{
						this.m_blockGeometryGenerator.Terrain.AllocateChunk(i, j);
					}
				}
			}
			Terrain terrain = this.m_subsystemTerrain.Terrain;
			for (int k = 0; k < point2.X + 2; k++)
			{
				for (int l = 0; l < point2.Z + 2; l++)
				{
					int x2 = k + p.X + point.X - 1;
					int z = l + p.Z + point.Z - 1;
					int shaftValue = terrain.GetShaftValue(x2, z);
					this.m_blockGeometryGenerator.Terrain.SetTemperature(k, l, Terrain.ExtractTemperature(shaftValue));
					this.m_blockGeometryGenerator.Terrain.SetHumidity(k, l, Terrain.ExtractHumidity(shaftValue));
					for (int m = 0; m < point2.Y + 2; m++)
					{
						int y = m + p.Y + point.Y - 1;
						int light = Terrain.ExtractLight(terrain.GetCellValue(x2, y, z));
						this.m_blockGeometryGenerator.Terrain.SetCellValueFast(k, m, l, Terrain.MakeBlockValue(0, light, 0));
					}
				}
			}
			this.m_blockGeometryGenerator.Terrain.SeasonTemperature = terrain.SeasonTemperature;
			this.m_blockGeometryGenerator.Terrain.SeasonHumidity = terrain.SeasonHumidity;
			foreach (MovingBlock block in movingBlockSet.Blocks)
			{
				int x3 = block.Offset.X - p.X + 1;
				int y2 = block.Offset.Y - p.Y + 1;
				int z2 = block.Offset.Z - p.Z + 1;
				int cellLightFast = this.m_blockGeometryGenerator.Terrain.GetCellLightFast(x3, y2, z2);
				int value = Terrain.ReplaceLight(block.Value, cellLightFast);
				this.m_blockGeometryGenerator.Terrain.SetCellValueFast(x3, y2, z2, value);
			}
			this.m_blockGeometryGenerator.ResetCache();
			movingBlockSet.Vertices.Clear();
			movingBlockSet.Indices.Clear();
			for (int n = 1; n < point2.X + 1; n++)
			{
				for (int num = 1; num < point2.Y + 1; num++)
				{
					for (int num2 = 1; num2 < point2.Z + 1; num2++)
					{
						int cellValueFast = this.m_blockGeometryGenerator.Terrain.GetCellValueFast(n, num, num2);
						int num3 = Terrain.ExtractContents(cellValueFast);
						if (num3 != 0)
						{
							BlocksManager.Blocks[num3].GenerateTerrainVertices(this.m_blockGeometryGenerator, movingBlockSet.Geometry, cellValueFast, n, num, num2);
						}
					}
				}
			}
			movingBlockSet.GeometryOffset = new Vector3(p) - new Vector3(1f);
			movingBlockSet.GeometryGenerationPosition = point;
		}

		// Token: 0x06000E7A RID: 3706 RVA: 0x0009003C File Offset: 0x0008E23C
		public void DrawMovingBlockSet(Camera camera, SubsystemMovingBlocks.MovingBlockSet movingBlockSet)
		{
			if (this.m_vertices.Count <= 20000 && camera.ViewFrustum.Intersection(movingBlockSet.BoundingBox(false)))
			{
				this.GenerateGeometry(movingBlockSet);
				int count = this.m_vertices.Count;
				int[] array = movingBlockSet.Indices.Array;
				int count3 = movingBlockSet.Indices.Count;
				Vector3 vector = movingBlockSet.Position + movingBlockSet.GeometryOffset;
				TerrainVertex[] array2 = movingBlockSet.Vertices.Array;
				int count2 = movingBlockSet.Vertices.Count;
				for (int i = 0; i < count2; i++)
				{
					TerrainVertex item = array2[i];
					item.X += vector.X;
					item.Y += vector.Y;
					item.Z += vector.Z;
					this.m_vertices.Add(item);
				}
				for (int j = 0; j < movingBlockSet.Indices.Count; j++)
				{
					this.m_indices.Add(array[j] + count);
				}
			}
		}

		// Token: 0x06000E7B RID: 3707 RVA: 0x00090154 File Offset: 0x0008E354
		public static bool ExclusiveBoxIntersection(BoundingBox b1, BoundingBox b2)
		{
			return b1.Max.X > b2.Min.X && b1.Min.X < b2.Max.X && b1.Max.Y > b2.Min.Y && b1.Min.Y < b2.Max.Y && b1.Max.Z > b2.Min.Z && b1.Min.Z < b2.Max.Z;
		}

		// Token: 0x0400087A RID: 2170
		public SubsystemTime m_subsystemTime;

		// Token: 0x0400087B RID: 2171
		public SubsystemTerrain m_subsystemTerrain;

		// Token: 0x0400087C RID: 2172
		public SubsystemSky m_subsystemSky;

		// Token: 0x0400087D RID: 2173
		public SubsystemAnimatedTextures m_subsystemAnimatedTextures;

		// Token: 0x0400087E RID: 2174
		public List<SubsystemMovingBlocks.MovingBlockSet> m_movingBlockSets = new List<SubsystemMovingBlocks.MovingBlockSet>();

		// Token: 0x0400087F RID: 2175
		public List<SubsystemMovingBlocks.MovingBlockSet> m_stopped = new List<SubsystemMovingBlocks.MovingBlockSet>();

		// Token: 0x04000880 RID: 2176
		public List<SubsystemMovingBlocks.MovingBlockSet> m_removing = new List<SubsystemMovingBlocks.MovingBlockSet>();

		// Token: 0x04000881 RID: 2177
		public DynamicArray<TerrainVertex> m_vertices = new DynamicArray<TerrainVertex>();

		// Token: 0x04000882 RID: 2178
		public DynamicArray<int> m_indices = new DynamicArray<int>();

		// Token: 0x04000883 RID: 2179
		public DynamicArray<IMovingBlockSet> m_result = new DynamicArray<IMovingBlockSet>();

		// Token: 0x04000884 RID: 2180
		public Shader m_shader;

		// Token: 0x04000885 RID: 2181
		public BlockGeometryGenerator m_blockGeometryGenerator;

		// Token: 0x04000886 RID: 2182
		public bool m_canGenerateGeometry;

		// Token: 0x04000887 RID: 2183
		public static int[] m_drawOrders = new int[]
		{
			150
		};

		// Token: 0x020005E2 RID: 1506
		public class MovingBlockSet : IMovingBlockSet
		{
			// Token: 0x170007D9 RID: 2009
			// (get) Token: 0x06002DF9 RID: 11769 RVA: 0x00160861 File Offset: 0x0015EA61
			Vector3 IMovingBlockSet.Position
			{
				get
				{
					return this.Position;
				}
			}

			// Token: 0x170007DA RID: 2010
			// (get) Token: 0x06002DFA RID: 11770 RVA: 0x00160869 File Offset: 0x0015EA69
			string IMovingBlockSet.Id
			{
				get
				{
					return this.Id;
				}
			}

			// Token: 0x170007DB RID: 2011
			// (get) Token: 0x06002DFB RID: 11771 RVA: 0x00160871 File Offset: 0x0015EA71
			object IMovingBlockSet.Tag
			{
				get
				{
					return this.Tag;
				}
			}

			// Token: 0x170007DC RID: 2012
			// (get) Token: 0x06002DFC RID: 11772 RVA: 0x00160879 File Offset: 0x0015EA79
			Vector3 IMovingBlockSet.CurrentVelocity
			{
				get
				{
					return this.CurrentVelocity;
				}
			}

			// Token: 0x170007DD RID: 2013
			// (get) Token: 0x06002DFD RID: 11773 RVA: 0x00160881 File Offset: 0x0015EA81
			ReadOnlyList<MovingBlock> IMovingBlockSet.Blocks
			{
				get
				{
					return new ReadOnlyList<MovingBlock>(this.Blocks);
				}
			}

			// Token: 0x06002DFE RID: 11774 RVA: 0x00160890 File Offset: 0x0015EA90
			public MovingBlockSet()
			{
				TerrainGeometrySubset terrainGeometrySubset = new TerrainGeometrySubset(this.Vertices, this.Indices);
				this.Geometry = new TerrainGeometry();
				this.Geometry.SubsetOpaque = terrainGeometrySubset;
				this.Geometry.SubsetAlphaTest = terrainGeometrySubset;
				this.Geometry.SubsetTransparent = terrainGeometrySubset;
				this.Geometry.OpaqueSubsetsByFace = new TerrainGeometrySubset[]
				{
					terrainGeometrySubset,
					terrainGeometrySubset,
					terrainGeometrySubset,
					terrainGeometrySubset,
					terrainGeometrySubset,
					terrainGeometrySubset
				};
				this.Geometry.AlphaTestSubsetsByFace = new TerrainGeometrySubset[]
				{
					terrainGeometrySubset,
					terrainGeometrySubset,
					terrainGeometrySubset,
					terrainGeometrySubset,
					terrainGeometrySubset,
					terrainGeometrySubset
				};
				this.Geometry.TransparentSubsetsByFace = new TerrainGeometrySubset[]
				{
					terrainGeometrySubset,
					terrainGeometrySubset,
					terrainGeometrySubset,
					terrainGeometrySubset,
					terrainGeometrySubset,
					terrainGeometrySubset
				};
			}

			// Token: 0x06002DFF RID: 11775 RVA: 0x00160988 File Offset: 0x0015EB88
			public void UpdateBox()
			{
				Point3? point = null;
				Point3? point2 = null;
				foreach (MovingBlock block in this.Blocks)
				{
					point = new Point3?((point != null) ? Point3.Min(point.Value, block.Offset) : block.Offset);
					point2 = new Point3?((point2 != null) ? Point3.Max(point2.Value, block.Offset) : block.Offset);
				}
				if (point != null)
				{
					this.Box = new Box(point.Value.X, point.Value.Y, point.Value.Z, point2.Value.X - point.Value.X + 1, point2.Value.Y - point.Value.Y + 1, point2.Value.Z - point.Value.Z + 1);
					return;
				}
				this.Box = default(Box);
			}

			// Token: 0x06002E00 RID: 11776 RVA: 0x00160AD0 File Offset: 0x0015ECD0
			public BoundingBox BoundingBox(bool extendToFillCells)
			{
				Vector3 min = new Vector3(this.Position.X + (float)this.Box.Left, this.Position.Y + (float)this.Box.Top, this.Position.Z + (float)this.Box.Near);
				Vector3 max = new Vector3(this.Position.X + (float)this.Box.Right, this.Position.Y + (float)this.Box.Bottom, this.Position.Z + (float)this.Box.Far);
				if (extendToFillCells)
				{
					min.X = MathUtils.Floor(min.X);
					min.Y = MathUtils.Floor(min.Y);
					min.Z = MathUtils.Floor(min.Z);
					max.X = MathUtils.Ceiling(max.X);
					max.Y = MathUtils.Ceiling(max.Y);
					max.Z = MathUtils.Ceiling(max.Z);
				}
				return new BoundingBox(min, max);
			}

			// Token: 0x06002E01 RID: 11777 RVA: 0x00160BF4 File Offset: 0x0015EDF4
			void IMovingBlockSet.SetBlock(Point3 offset, int value)
			{
				this.Blocks.RemoveAll((MovingBlock b) => b.Offset == offset);
				if (value != 0)
				{
					this.Blocks.Add(new MovingBlock
					{
						Offset = offset,
						Value = value
					});
				}
				this.UpdateBox();
				this.GeometryGenerationPosition = new Point3(int.MaxValue);
			}

			// Token: 0x06002E02 RID: 11778 RVA: 0x00160C68 File Offset: 0x0015EE68
			void IMovingBlockSet.Stop()
			{
				this.Stop = true;
			}

			// Token: 0x04001FCC RID: 8140
			public string Id;

			// Token: 0x04001FCD RID: 8141
			public object Tag;

			// Token: 0x04001FCE RID: 8142
			public bool Stop;

			// Token: 0x04001FCF RID: 8143
			public int RemainCounter;

			// Token: 0x04001FD0 RID: 8144
			public Vector3 Position;

			// Token: 0x04001FD1 RID: 8145
			public Vector3 StartPosition;

			// Token: 0x04001FD2 RID: 8146
			public Vector3 TargetPosition;

			// Token: 0x04001FD3 RID: 8147
			public float Speed;

			// Token: 0x04001FD4 RID: 8148
			public float Acceleration;

			// Token: 0x04001FD5 RID: 8149
			public float Drag;

			// Token: 0x04001FD6 RID: 8150
			public Vector2 Smoothness;

			// Token: 0x04001FD7 RID: 8151
			public List<MovingBlock> Blocks;

			// Token: 0x04001FD8 RID: 8152
			public Box Box;

			// Token: 0x04001FD9 RID: 8153
			public Vector3 CurrentVelocity;

			// Token: 0x04001FDA RID: 8154
			public TerrainGeometry Geometry;

			// Token: 0x04001FDB RID: 8155
			public DynamicArray<TerrainVertex> Vertices = new DynamicArray<TerrainVertex>();

			// Token: 0x04001FDC RID: 8156
			public DynamicArray<int> Indices = new DynamicArray<int>();

			// Token: 0x04001FDD RID: 8157
			public Vector3 GeometryOffset;

			// Token: 0x04001FDE RID: 8158
			public Point3 GeometryGenerationPosition = new Point3(int.MaxValue);
		}
	}
}
