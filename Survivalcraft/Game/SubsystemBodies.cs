using System;
using System.Collections.Generic;
using Engine;
using Game.NetWork;
using Game.NetWork.Packages;
using GameEntitySystem;
using TemplatesDatabase;

namespace Game
{
	// Token: 0x020001B6 RID: 438
	public class SubsystemBodies : Subsystem, IUpdateable
	{
		// Token: 0x17000075 RID: 117
		// (get) Token: 0x06000B7E RID: 2942 RVA: 0x00074AB0 File Offset: 0x00072CB0
		public Dictionary<ComponentBody, Point2>.KeyCollection Bodies
		{
			get
			{
				return this.m_areaByComponentBody.Keys;
			}
		}

		// Token: 0x17000076 RID: 118
		// (get) Token: 0x06000B7F RID: 2943 RVA: 0x00074ABD File Offset: 0x00072CBD
		public UpdateOrder UpdateOrder
		{
			get
			{
				return UpdateOrder.Default;
			}
		}

		// Token: 0x06000B80 RID: 2944 RVA: 0x00074AC0 File Offset: 0x00072CC0
		public void FindBodiesAroundPoint(Vector2 point, float radius, DynamicArray<ComponentBody> result)
		{
			int num = (int)MathUtils.Floor((point.X - radius) / 8f);
			int num2 = (int)MathUtils.Floor((point.Y - radius) / 8f);
			int num3 = (int)MathUtils.Floor((point.X + radius) / 8f);
			int num4 = (int)MathUtils.Floor((point.Y + radius) / 8f);
			for (int i = num; i <= num3; i++)
			{
				for (int j = num2; j <= num4; j++)
				{
					DynamicArray<ComponentBody> value;
					if (this.m_componentBodiesByArea.TryGetValue(new Point2(i, j), out value))
					{
						for (int k = 0; k < value.Count; k++)
						{
							result.Add(value.Array[k]);
						}
					}
				}
			}
		}

		// Token: 0x06000B81 RID: 2945 RVA: 0x00074B80 File Offset: 0x00072D80
		public void FindBodiesInArea(Vector2 corner1, Vector2 corner2, DynamicArray<ComponentBody> result)
		{
			Point2 point = new Point2((int)MathUtils.Floor(corner1.X / 8f), (int)MathUtils.Floor(corner1.Y / 8f));
			Point2 point2 = new Point2((int)MathUtils.Floor(corner2.X / 8f), (int)MathUtils.Floor(corner2.Y / 8f));
			int num = MathUtils.Min(point.X, point2.X) - 1;
			int num2 = MathUtils.Min(point.Y, point2.Y) - 1;
			int num3 = MathUtils.Max(point.X, point2.X) + 1;
			int num4 = MathUtils.Max(point.Y, point2.Y) + 1;
			for (int i = num; i <= num3; i++)
			{
				for (int j = num2; j <= num4; j++)
				{
					DynamicArray<ComponentBody> value;
					if (this.m_componentBodiesByArea.TryGetValue(new Point2(i, j), out value))
					{
						for (int k = 0; k < value.Count; k++)
						{
							result.Add(value.Array[k]);
						}
					}
				}
			}
		}

		// Token: 0x06000B82 RID: 2946 RVA: 0x00074C98 File Offset: 0x00072E98
		public BodyRaycastResult? Raycast(Vector3 start, Vector3 end, float inflateAmount, Func<ComponentBody, float, bool> action)
		{
			float num = Vector3.Distance(start, end);
			Ray3 ray = new Ray3(start, (num > 0f) ? ((end - start) / num) : Vector3.UnitX);
			Vector2 corner = new Vector2(start.X, start.Z);
			Vector2 corner2 = new Vector2(end.X, end.Z);
			BodyRaycastResult value = new BodyRaycastResult
			{
				Ray = ray,
				Distance = float.MaxValue
			};
			this.m_componentBodies.Clear();
			this.FindBodiesInArea(corner, corner2, this.m_componentBodies);
			for (int i = 0; i < this.m_componentBodies.Count; i++)
			{
				ComponentBody componentBody = this.m_componentBodies.Array[i];
				if (componentBody != null)
				{
					float? num2;
					if (inflateAmount > 0f)
					{
						BoundingBox boundingBox = componentBody.BoundingBox;
						boundingBox.Min -= new Vector3(inflateAmount);
						boundingBox.Max += new Vector3(inflateAmount);
						num2 = ray.Intersection(boundingBox);
					}
					else
					{
						num2 = ray.Intersection(componentBody.BoundingBox);
					}
					if (num2 != null && num2.Value <= num && num2.Value < value.Distance && action(componentBody, num2.Value))
					{
						value.Distance = num2.Value;
						value.ComponentBody = componentBody;
					}
				}
			}
			if (value.ComponentBody == null)
			{
				return null;
			}
			return new BodyRaycastResult?(value);
		}

		// Token: 0x06000B83 RID: 2947 RVA: 0x00074E2C File Offset: 0x0007302C
		public override void OnEntityAdded(Entity entity)
		{
			foreach (ComponentBody item in entity.FindComponents<ComponentBody>())
			{
				this.AddBody(item);
			}
		}

		// Token: 0x06000B84 RID: 2948 RVA: 0x00074E84 File Offset: 0x00073084
		public void FindBodyByCreatureID(ushort CreatureId, Action<ComponentBody> action = null, Action fail = null)
		{
			base.Project.FindEntityById(CreatureId, delegate(Entity e)
			{
				ComponentBody body = e.FindComponent<ComponentBody>();
				if (body != null)
				{
					Action<ComponentBody> action2 = action;
					if (action2 == null)
					{
						return;
					}
					action2(body);
					return;
				}
				else
				{
					Action fail2 = fail;
					if (fail2 == null)
					{
						return;
					}
					fail2();
					return;
				}
			});
		}

		// Token: 0x06000B85 RID: 2949 RVA: 0x00074EC0 File Offset: 0x000730C0
		public override void OnEntityRemoved(Entity entity)
		{
			foreach (ComponentBody item in entity.FindComponents<ComponentBody>())
			{
				this.RemoveBody(item);
			}
		}

		// Token: 0x06000B86 RID: 2950 RVA: 0x00074F18 File Offset: 0x00073118
		public static bool IsBodyInRange(Vector2 position, TerrainUpdater.UpdateLocation location)
		{
			float distance = Vector2.DistanceSquared(location.Center, position);
			float content = MathUtils.Sqr(location.ContentDistance);
			return distance <= content;
		}

		// Token: 0x06000B87 RID: 2951 RVA: 0x00074F48 File Offset: 0x00073148
		public void Update(float dt)
		{
			if (CommonLib.WorkType != WorkType.Client)
			{
				bool flag = Time.PeriodicEvent(0.1, 0.0);
				this.ToSendList.Clear();
				foreach (ComponentBody body in this.Bodies)
				{
					this.UpdateBody(body);
					if (flag)
					{
						foreach (PlayerData playerData in this.m_subsystemPlayers.PlayersData)
						{
							if (!playerData.IsMainPlayer && playerData.Client != null && playerData.ComponentPlayer != null && this.m_subsystemTerrain.TerrainUpdater.UpdateLocations.ContainsKey(playerData.PlayerIndex) && SubsystemBodies.IsBodyInRange(body.Position.XZ, this.m_subsystemTerrain.TerrainUpdater.UpdateLocations[playerData.PlayerIndex]))
							{
								List<ComponentBody> list;
								if (!this.ToSendList.TryGetValue(playerData.Client, out list))
								{
									list = new List<ComponentBody>();
									this.ToSendList.Add(playerData.Client, list);
								}
								if (body.Player == null && body.ChildBodies.Count == 0 && flag)
								{
									list.Add(body);
								}
							}
						}
					}
				}
				if (this.ToSendList.Count <= 0)
				{
					return;
				}
				foreach (KeyValuePair<Client, List<ComponentBody>> item in this.ToSendList)
				{
					if (item.Value.Count > 0)
					{
						CommonLib.Net.QueuePackage(new SubsystemBodyPackage(item.Value)
						{
							To = item.Key
						});
					}
				}
				using (Dictionary<Client, List<ComponentBody>>.Enumerator enumerator4 = this.ToSendList.GetEnumerator())
				{
					while (enumerator4.MoveNext())
					{
						KeyValuePair<Client, List<ComponentBody>> item2 = enumerator4.Current;
						foreach (ComponentBody body2 in item2.Value)
						{
							body2.SendPosition = null;
							body2.SendRotation = null;
							body2.SendVelocity = null;
							if (body2.Locomotion != null)
							{
								body2.Locomotion.SendLookAngles = null;
								body2.Locomotion.FlyOrderChange = false;
							}
						}
					}
					return;
				}
			}
			foreach (ComponentBody body3 in this.Bodies)
			{
				this.UpdateBody(body3);
			}
		}

		// Token: 0x06000B88 RID: 2952 RVA: 0x000752D4 File Offset: 0x000734D4
		public override void Load(ValuesDictionary valuesDictionary)
		{
			base.Load(valuesDictionary);
			this.m_subsystemTerrain = base.Project.FindSubsystem<SubsystemTerrain>();
			this.m_subsystemPlayers = base.Project.FindSubsystem<SubsystemPlayers>();
		}

		// Token: 0x06000B89 RID: 2953 RVA: 0x00075300 File Offset: 0x00073500
		public void AddBody(ComponentBody componentBody)
		{
			Vector3 position = componentBody.Position;
			Point2 point = new Point2((int)MathUtils.Floor(position.X / 8f), (int)MathUtils.Floor(position.Z / 8f));
			this.m_areaByComponentBody.Add(componentBody, point);
			DynamicArray<ComponentBody> value;
			if (!this.m_componentBodiesByArea.TryGetValue(point, out value))
			{
				value = new DynamicArray<ComponentBody>();
				this.m_componentBodiesByArea.Add(point, value);
			}
			value.Add(componentBody);
			componentBody.PositionChanged += this.ComponentBody_PositionChanged;
		}

		// Token: 0x06000B8A RID: 2954 RVA: 0x00075388 File Offset: 0x00073588
		public void RemoveBody(ComponentBody componentBody)
		{
			Point2 key;
			if (this.m_areaByComponentBody.TryGetValue(componentBody, out key))
			{
				this.m_areaByComponentBody.Remove(componentBody);
				this.m_componentBodiesByArea[key].Remove(componentBody);
			}
			componentBody.PositionChanged -= this.ComponentBody_PositionChanged;
		}

		// Token: 0x06000B8B RID: 2955 RVA: 0x000753D8 File Offset: 0x000735D8
		public void UpdateBody(ComponentBody componentBody)
		{
			Vector3 position = componentBody.Position;
			Point2 point = new Point2((int)MathUtils.Floor(position.X / 8f), (int)MathUtils.Floor(position.Z / 8f));
			Point2 point2 = this.m_areaByComponentBody[componentBody];
			if (point != point2)
			{
				this.m_areaByComponentBody[componentBody] = point;
				this.m_componentBodiesByArea[point2].Remove(componentBody);
				DynamicArray<ComponentBody> value;
				if (!this.m_componentBodiesByArea.TryGetValue(point, out value))
				{
					value = new DynamicArray<ComponentBody>();
					this.m_componentBodiesByArea.Add(point, value);
				}
				value.Add(componentBody);
			}
		}

		// Token: 0x06000B8C RID: 2956 RVA: 0x00075477 File Offset: 0x00073677
		public void ComponentBody_PositionChanged(ComponentFrame componentFrame)
		{
			this.UpdateBody((ComponentBody)componentFrame);
		}

		// Token: 0x04000765 RID: 1893
		public const float m_areaSize = 8f;

		// Token: 0x04000766 RID: 1894
		public DynamicArray<ComponentBody> m_componentBodies = new DynamicArray<ComponentBody>();

		// Token: 0x04000767 RID: 1895
		public Dictionary<ComponentBody, Point2> m_areaByComponentBody = new Dictionary<ComponentBody, Point2>();

		// Token: 0x04000768 RID: 1896
		public Dictionary<Point2, DynamicArray<ComponentBody>> m_componentBodiesByArea = new Dictionary<Point2, DynamicArray<ComponentBody>>();

		// Token: 0x04000769 RID: 1897
		private Dictionary<ushort, ComponentBody> IdBodies = new Dictionary<ushort, ComponentBody>();

		// Token: 0x0400076A RID: 1898
		private Dictionary<Client, List<ComponentBody>> ToSendList = new Dictionary<Client, List<ComponentBody>>();

		// Token: 0x0400076B RID: 1899
		public SubsystemPlayers m_subsystemPlayers;

		// Token: 0x0400076C RID: 1900
		public SubsystemTerrain m_subsystemTerrain;
	}
}
