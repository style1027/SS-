using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Engine;
using Game.NetWork;
using Game.NetWork.Packages;
using Game.Server.Event;

namespace Game
{
	// Token: 0x0200036F RID: 879
	public class TerrainUpdater
	{
		// Token: 0x1400001D RID: 29
		// (add) Token: 0x06001DA6 RID: 7590 RVA: 0x0011061C File Offset: 0x0010E81C
		// (remove) Token: 0x06001DA7 RID: 7591 RVA: 0x00110654 File Offset: 0x0010E854
		public event Action<TerrainChunk> OnChunkInit;

		// Token: 0x1400001E RID: 30
		// (add) Token: 0x06001DA8 RID: 7592 RVA: 0x0011068C File Offset: 0x0010E88C
		// (remove) Token: 0x06001DA9 RID: 7593 RVA: 0x001106C4 File Offset: 0x0010E8C4
		public event Action<TerrainChunk> OnChunkDiscard;

		// Token: 0x17000403 RID: 1027
		// (get) Token: 0x06001DAA RID: 7594 RVA: 0x001106F9 File Offset: 0x0010E8F9
		public Dictionary<int, TerrainUpdater.UpdateLocation> UpdateLocations
		{
			get
			{
				return this.m_updateParameters.Locations;
			}
		}

		// Token: 0x17000404 RID: 1028
		// (get) Token: 0x06001DAB RID: 7595 RVA: 0x00110706 File Offset: 0x0010E906
		public AutoResetEvent UpdateEvent
		{
			get
			{
				return this.m_updateEvent;
			}
		}

		// Token: 0x1400001F RID: 31
		// (add) Token: 0x06001DAC RID: 7596 RVA: 0x00110710 File Offset: 0x0010E910
		// (remove) Token: 0x06001DAD RID: 7597 RVA: 0x00110748 File Offset: 0x0010E948
		public event Action<TerrainChunk> ChunkInitialized;

		// Token: 0x06001DAE RID: 7598 RVA: 0x00110780 File Offset: 0x0010E980
		public TerrainUpdater(SubsystemTerrain subsystemTerrain)
		{
			this.m_subsystemTerrain = subsystemTerrain;
			this.m_subsystemGameInfo = this.m_subsystemTerrain.Project.FindSubsystem<SubsystemGameInfo>(true);
			this.m_subsystemSeasons = this.m_subsystemTerrain.Project.FindSubsystem<SubsystemSeasons>(true);
			this.m_subsystemSky = this.m_subsystemTerrain.Project.FindSubsystem<SubsystemSky>(true);
			this.m_subsystemBlockBehaviors = this.m_subsystemTerrain.Project.FindSubsystem<SubsystemBlockBehaviors>(true);
			this.m_subsystemAnimatedTextures = this.m_subsystemTerrain.Project.FindSubsystem<SubsystemAnimatedTextures>(true);
			this.m_terrain = subsystemTerrain.Terrain;
			this.m_updateParameters.Chunks = new TerrainChunk[0];
			this.m_updateParameters.Locations = new Dictionary<int, TerrainUpdater.UpdateLocation>();
			this.m_threadUpdateParameters.Chunks = new TerrainChunk[0];
			this.m_threadUpdateParameters.Locations = new Dictionary<int, TerrainUpdater.UpdateLocation>();
			SettingsManager.SettingChanged += this.SettingsManager_SettingChanged;
			this.SetUpdateLocation(-1, Vector2.Zero, 4f, 4f);
		}

		// Token: 0x06001DAF RID: 7599 RVA: 0x00110A40 File Offset: 0x0010EC40
		public void Dispose()
		{
			SettingsManager.SettingChanged -= this.SettingsManager_SettingChanged;
			this.m_quitUpdateThread = true;
			this.UnpauseUpdateThread();
			this.m_updateEvent.Set();
			if (this.m_task != null)
			{
				this.m_task.Wait();
				this.m_task = null;
			}
			this.m_pauseEvent.Dispose();
			this.m_updateEvent.Dispose();
		}

		// Token: 0x06001DB0 RID: 7600 RVA: 0x00110AA9 File Offset: 0x0010ECA9
		public void RequestSynchronousUpdate()
		{
			this.m_synchronousUpdateFrame = Time.FrameIndex;
		}

		// Token: 0x06001DB1 RID: 7601 RVA: 0x00110AB8 File Offset: 0x0010ECB8
		public void SetLastChunksUpdateCenter(int locationIndex, Vector2? v)
		{
			TerrainUpdater.UpdateLocation value;
			if (this.m_updateParameters.Locations.TryGetValue(locationIndex, out value))
			{
				value.LastChunksUpdateCenter = v;
				this.m_pendingLocations[locationIndex] = new TerrainUpdater.UpdateLocation?(value);
			}
		}

		// Token: 0x06001DB2 RID: 7602 RVA: 0x00110AF4 File Offset: 0x0010ECF4
		public void SetUpdateLocation(int locationIndex, Vector2 center, float visibilityDistance, float contentDistance)
		{
			contentDistance = MathUtils.Max(contentDistance, visibilityDistance);
			TerrainUpdater.UpdateLocation value;
			this.m_updateParameters.Locations.TryGetValue(locationIndex, out value);
			if (contentDistance != value.ContentDistance || visibilityDistance != value.VisibilityDistance || value.LastChunksUpdateCenter == null || Vector2.DistanceSquared(center, value.LastChunksUpdateCenter.Value) > 64f)
			{
				value.Center = center;
				value.VisibilityDistance = visibilityDistance;
				value.ContentDistance = contentDistance;
				value.LastChunksUpdateCenter = new Vector2?(center);
				this.m_pendingLocations[locationIndex] = new TerrainUpdater.UpdateLocation?(value);
				if (CommonLib.WorkType == WorkType.Client)
				{
					CommonLib.Net.QueuePackage(new PlayerDataPackage(value));
				}
			}
		}

		// Token: 0x06001DB3 RID: 7603 RVA: 0x00110BA9 File Offset: 0x0010EDA9
		public void RemoveUpdateLocation(int locationIndex)
		{
			this.m_updateParameters.Locations.Remove(locationIndex);
		}

		// Token: 0x14000020 RID: 32
		// (add) Token: 0x06001DB4 RID: 7604 RVA: 0x00110BC0 File Offset: 0x0010EDC0
		// (remove) Token: 0x06001DB5 RID: 7605 RVA: 0x00110BF8 File Offset: 0x0010EDF8
		public event Action UpdateProgressFinished;

		// Token: 0x06001DB6 RID: 7606 RVA: 0x00110C30 File Offset: 0x0010EE30
		public float GetUpdateProgress(int locationIndex, float visibilityDistance, float contentDistance)
		{
			int num = 0;
			int num2 = 0;
			TerrainUpdater.UpdateLocation value;
			if (!this.m_updateParameters.Locations.TryGetValue(locationIndex, out value))
			{
				return 0f;
			}
			visibilityDistance = MathUtils.Max(MathUtils.Min(visibilityDistance, value.VisibilityDistance) - 8f - 0.1f, 0f);
			contentDistance = MathUtils.Max(MathUtils.Min(contentDistance, value.ContentDistance) - 8f - 0.1f, 0f);
			float num3 = MathUtils.Sqr(visibilityDistance);
			float num4 = MathUtils.Sqr(contentDistance);
			float v = MathUtils.Max(visibilityDistance, contentDistance);
			Point2 point = Terrain.ToChunk(value.Center - new Vector2(v));
			Point2 point2 = Terrain.ToChunk(value.Center + new Vector2(v));
			for (int i = point.X; i <= point2.X; i++)
			{
				for (int j = point.Y; j <= point2.Y; j++)
				{
					TerrainChunk chunkAtCoords = this.m_terrain.GetChunkAtCoords(i, j);
					Vector2 v2 = new Vector2(((float)i + 0.5f) * 16f, ((float)j + 0.5f) * 16f);
					float num5 = Vector2.DistanceSquared(value.Center, v2);
					if (num5 <= num3)
					{
						if (chunkAtCoords == null || chunkAtCoords.State < TerrainChunkState.Valid)
						{
							num2++;
						}
						else
						{
							num++;
						}
					}
					else if (num5 <= num4)
					{
						if (chunkAtCoords == null || chunkAtCoords.State < TerrainChunkState.InvalidLight)
						{
							num2++;
						}
						else
						{
							num++;
						}
					}
				}
			}
			if (num2 <= 0)
			{
				Action updateProgressFinished = this.UpdateProgressFinished;
				if (updateProgressFinished != null)
				{
					updateProgressFinished();
				}
				return 1f;
			}
			return (float)num / (float)(num2 + num);
		}

		// Token: 0x06001DB7 RID: 7607 RVA: 0x00110DDC File Offset: 0x0010EFDC
		public void Update()
		{
			if (this.m_subsystemSky.SkyLightValue != this.m_lastSkylightValue)
			{
				this.m_lastSkylightValue = this.m_subsystemSky.SkyLightValue;
				this.DowngradeAllChunksState(TerrainChunkState.InvalidLight, false);
			}
			if (Time.PeriodicEvent(1.0, 0.0))
			{
				int num = (int)MathUtils.Round(this.TemperatureCurve.Sample(this.m_subsystemGameInfo.WorldSettings.TimeOfYear));
				int num2 = (int)MathUtils.Round(this.HumidityCurve.Sample(this.m_subsystemGameInfo.WorldSettings.TimeOfYear));
				if (num != this.m_terrain.SeasonTemperature || num2 != this.m_terrain.SeasonHumidity)
				{
					this.m_terrain.SeasonTemperature = num;
					this.m_terrain.SeasonHumidity = num2;
					this.DowngradeAllChunksState(TerrainChunkState.InvalidVertices1, false);
				}
			}
			if (!SettingsManager.MultithreadedTerrainUpdate)
			{
				if (this.m_task != null)
				{
					this.m_quitUpdateThread = true;
					this.UnpauseUpdateThread();
					this.m_updateEvent.Set();
					this.m_task.Wait();
					this.m_task = null;
				}
				double realTime = Time.RealTime;
				while (!this.SynchronousUpdateFunction())
				{
					if (Time.RealTime - realTime >= 0.009999999776482582)
					{
						break;
					}
				}
			}
			else if (this.m_task == null)
			{
				this.m_quitUpdateThread = false;
				this.m_task = Task.Run(new Action(this.ThreadUpdateFunction));
				this.UnpauseUpdateThread();
				this.m_updateEvent.Set();
			}
			if (this.m_pendingLocations.Count > 0)
			{
				this.m_pauseEvent.Reset();
				if (!this.m_updateEvent.WaitOne())
				{
					goto IL_299;
				}
				this.m_pauseEvent.Set();
				try
				{
					foreach (KeyValuePair<int, TerrainUpdater.UpdateLocation?> pendingLocation in this.m_pendingLocations)
					{
						if (pendingLocation.Value != null)
						{
							this.m_updateParameters.Locations[pendingLocation.Key] = pendingLocation.Value.Value;
						}
						else
						{
							this.m_updateParameters.Locations.Remove(pendingLocation.Key);
						}
					}
					if (this.AllocateAndFreeChunks(this.m_updateParameters.Locations.Values.ToArray<TerrainUpdater.UpdateLocation>()))
					{
						this.m_updateParameters.Chunks = this.m_terrain.AllocatedChunks;
					}
					this.m_pendingLocations.Clear();
					goto IL_299;
				}
				finally
				{
					this.m_updateEvent.Set();
				}
			}
			object updateParametersLock = this.m_updateParametersLock;
			lock (updateParametersLock)
			{
				if (this.SendReceiveChunkStates())
				{
					this.UnpauseUpdateThread();
				}
			}
			IL_299:
			foreach (TerrainChunk terrainChunk in this.m_terrain.AllocatedChunks)
			{
				if (CommonLib.WorkType == WorkType.Client && terrainChunk.ThreadState == TerrainChunkState.NotLoaded && !terrainChunk.IsRequested)
				{
					terrainChunk.IsRequested = true;
					List<Point2> requestSyncChunkList = this.RequestSyncChunkList;
					lock (requestSyncChunkList)
					{
						this.RequestSyncChunkList.Add(terrainChunk.Coords);
					}
				}
				if (terrainChunk.State >= TerrainChunkState.InvalidVertices1 && !terrainChunk.AreBehaviorsNotified)
				{
					terrainChunk.AreBehaviorsNotified = true;
					this.NotifyBlockBehaviors(terrainChunk);
				}
			}
			List<Point2> requestSyncChunkList2 = this.RequestSyncChunkList;
			lock (requestSyncChunkList2)
			{
				if (this.RequestSyncChunkList.Count > 0 && Time.PeriodicEvent(0.5, 0.0))
				{
					CommonLib.Net.QueuePackage(new SubsystemTerrainPackage(this.RequestSyncChunkList));
					this.RequestSyncChunkList.Clear();
				}
			}
			foreach (KeyValuePair<Client, List<Point2>> item in this.waitChunkList)
			{
				List<Point2> toRemove = new List<Point2>();
				List<Point2> toDeal = new List<Point2>();
				List<Point2> result = new List<Point2>();
				if (Time.PeriodicEvent(1.0, 0.6))
				{
					List<TerrainChunk> toSendList = new List<TerrainChunk>();
					int sc = Math.Min(item.Value.Count, SettingsManager.Server_ChunkCountSendPer);
					for (int i = 0; i < sc; i++)
					{
						Point2 coord = item.Value[i];
						TerrainChunk chunk = this.m_subsystemTerrain.Terrain.GetChunkAtCoords(coord.X, coord.Y);
						if (chunk != null)
						{
							if (chunk.ThreadState > TerrainChunkState.InvalidContents4)
							{
								toSendList.Add(chunk);
								toRemove.Add(coord);
							}
							else
							{
								result.Add(new Point2(coord.X, coord.Y));
								toRemove.Add(coord);
							}
						}
						else
						{
							result.Add(new Point2(coord.X, coord.Y));
							toRemove.Add(coord);
						}
					}
					if (toSendList.Count > 0)
					{
						CommonLib.Net.QueuePackage(new SubsystemTerrainPackage(toSendList)
						{
							To = item.Key
						});
					}
					if (result.Count > 0)
					{
						CommonLib.Net.QueuePackage(new SubsystemTerrainPackage(result, 0)
						{
							To = item.Key
						});
					}
				}
				foreach (Point2 item2 in toRemove)
				{
					item.Value.Remove(item2);
				}
				if (item.Value.Count == 0)
				{
					this.waitChunkList_toRemove.Add(item.Key);
				}
			}
			foreach (Client item3 in this.waitChunkList_toRemove)
			{
				this.waitChunkList.Remove(item3);
			}
			this.waitChunkList_toRemove.Clear();
		}

		// Token: 0x06001DB8 RID: 7608 RVA: 0x00111484 File Offset: 0x0010F684
		public void PrepareForDrawing(Camera camera)
		{
			this.SetUpdateLocation(camera.GameWidget.PlayerData.PlayerIndex, camera.ViewPosition.XZ, (float)SettingsManager.VisibilityRange, 64f);
			if (this.m_synchronousUpdateFrame == Time.FrameIndex)
			{
				List<TerrainChunk> list = this.DetermineSynchronousUpdateChunks(camera.ViewPosition, camera.ViewDirection);
				if (list.Count > 0)
				{
					this.m_updateEvent.WaitOne();
					try
					{
						this.SendReceiveChunkStates();
						this.SendReceiveChunkStatesThread();
						using (List<TerrainChunk>.Enumerator enumerator = list.GetEnumerator())
						{
							while (enumerator.MoveNext())
							{
								TerrainChunk item = enumerator.Current;
								if (CommonLib.WorkType != WorkType.Client)
								{
									while (item.ThreadState < TerrainChunkState.Valid)
									{
										this.UpdateChunkSingleStep(item, this.m_subsystemSky.SkyLightValue);
									}
								}
								else
								{
									Task.Run(delegate()
									{
										while (item.ThreadState < TerrainChunkState.Valid)
										{
											this.UpdateChunkSingleStep(item, this.m_subsystemSky.SkyLightValue);
										}
									});
								}
							}
						}
						this.SendReceiveChunkStatesThread();
						this.SendReceiveChunkStates();
					}
					finally
					{
						this.m_updateEvent.Set();
					}
				}
			}
		}

		// Token: 0x06001DB9 RID: 7609 RVA: 0x001115C0 File Offset: 0x0010F7C0
		public void DowngradeChunkNeighborhoodState(Point2 coordinates, int radius, TerrainChunkState state, bool forceGeometryRegeneration)
		{
			for (int i = -radius; i <= radius; i++)
			{
				for (int j = -radius; j <= radius; j++)
				{
					TerrainChunk chunkAtCoords = this.m_terrain.GetChunkAtCoords(coordinates.X + i, coordinates.Y + j);
					if (chunkAtCoords != null)
					{
						if (chunkAtCoords.State > state)
						{
							chunkAtCoords.State = state;
							if (forceGeometryRegeneration)
							{
								chunkAtCoords.InvalidateSliceContentsHashes();
							}
						}
						chunkAtCoords.WasDowngraded = true;
					}
				}
			}
		}

		// Token: 0x06001DBA RID: 7610 RVA: 0x00111628 File Offset: 0x0010F828
		public void DowngradeAllChunksState(TerrainChunkState state, bool forceGeometryRegeneration)
		{
			TerrainChunk[] allocatedChunks = this.m_terrain.AllocatedChunks;
			foreach (TerrainChunk terrainChunk in allocatedChunks)
			{
				if (terrainChunk.State > state)
				{
					terrainChunk.State = state;
					if (forceGeometryRegeneration)
					{
						terrainChunk.InvalidateSliceContentsHashes();
					}
				}
				terrainChunk.WasDowngraded = true;
			}
		}

		// Token: 0x06001DBB RID: 7611 RVA: 0x00111678 File Offset: 0x0010F878
		private static bool IsChunkInRange(Vector2 chunkCenter, TerrainUpdater.UpdateLocation[] locations)
		{
			for (int i = 0; i < locations.Length; i++)
			{
				float distance = Vector2.DistanceSquared(locations[i].Center, chunkCenter);
				float content = MathUtils.Sqr(locations[i].ContentDistance);
				if (distance <= content)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06001DBC RID: 7612 RVA: 0x001116C0 File Offset: 0x0010F8C0
		private bool AllocateAndFreeChunks(TerrainUpdater.UpdateLocation[] locations)
		{
			bool result = false;
			TerrainChunk[] allocatedChunks = this.m_terrain.AllocatedChunks;
			foreach (TerrainChunk terrainChunk in allocatedChunks)
			{
				if (!TerrainUpdater.IsChunkInRange(terrainChunk.Center, locations))
				{
					result = true;
					Action<TerrainChunk> onChunkDiscard = this.OnChunkDiscard;
					if (onChunkDiscard != null)
					{
						onChunkDiscard(terrainChunk);
					}
					foreach (SubsystemBlockBehavior blockBehavior in this.m_subsystemBlockBehaviors.BlockBehaviors)
					{
						blockBehavior.OnChunkDiscarding(terrainChunk);
					}
					this.m_subsystemTerrain.TerrainSerializer.SaveChunk(terrainChunk);
					this.m_terrain.FreeChunk(terrainChunk);
					this.m_subsystemTerrain.TerrainRenderer.DisposeTerrainChunkGeometryVertexIndexBuffers(terrainChunk);
				}
			}
			for (int i = 0; i < locations.Length; i++)
			{
				Point2 point = Terrain.ToChunk(locations[i].Center - new Vector2(locations[i].ContentDistance));
				Point2 point2 = Terrain.ToChunk(locations[i].Center + new Vector2(locations[i].ContentDistance));
				for (int j = point.X; j <= point2.X; j++)
				{
					for (int k = point.Y; k <= point2.Y; k++)
					{
						Vector2 chunkCenter = new Vector2(((float)j + 0.5f) * 16f, ((float)k + 0.5f) * 16f);
						TerrainChunk chunkAtCoords = this.m_terrain.GetChunkAtCoords(j, k);
						if (chunkAtCoords == null)
						{
							if (TerrainUpdater.IsChunkInRange(chunkCenter, locations))
							{
								result = true;
								this.m_terrain.AllocateChunk(j, k);
								this.DowngradeChunkNeighborhoodState(new Point2(j, k), 0, TerrainChunkState.NotLoaded, false);
								this.DowngradeChunkNeighborhoodState(new Point2(j, k), 1, TerrainChunkState.InvalidLight, false);
							}
						}
						else if (chunkAtCoords.Coords.X != j || chunkAtCoords.Coords.Y != k)
						{
							Log.Error("Chunk wraparound detected at {0}", new object[]
							{
								chunkAtCoords.Coords
							});
						}
					}
				}
			}
			return result;
		}

		// Token: 0x06001DBD RID: 7613 RVA: 0x00111910 File Offset: 0x0010FB10
		private bool SendReceiveChunkStates()
		{
			bool result = false;
			TerrainChunk[] chunks = this.m_updateParameters.Chunks;
			foreach (TerrainChunk terrainChunk in chunks)
			{
				if (terrainChunk.WasDowngraded)
				{
					terrainChunk.DowngradedState = new TerrainChunkState?(terrainChunk.State);
					terrainChunk.WasDowngraded = false;
					result = true;
				}
				else if (terrainChunk.UpgradedState != null)
				{
					terrainChunk.State = terrainChunk.UpgradedState.Value;
				}
				terrainChunk.UpgradedState = null;
			}
			return result;
		}

		// Token: 0x06001DBE RID: 7614 RVA: 0x00111998 File Offset: 0x0010FB98
		private void SendReceiveChunkStatesThread()
		{
			TerrainChunk[] chunks = this.m_threadUpdateParameters.Chunks;
			foreach (TerrainChunk terrainChunk in chunks)
			{
				if (terrainChunk.DowngradedState != null)
				{
					terrainChunk.ThreadState = terrainChunk.DowngradedState.Value;
					terrainChunk.DowngradedState = null;
				}
				else if (terrainChunk.WasUpgraded)
				{
					terrainChunk.UpgradedState = new TerrainChunkState?(terrainChunk.ThreadState);
				}
				terrainChunk.WasUpgraded = false;
			}
		}

		// Token: 0x06001DBF RID: 7615 RVA: 0x00111A14 File Offset: 0x0010FC14
		private void ThreadUpdateFunction()
		{
			while (!this.m_quitUpdateThread)
			{
				this.m_pauseEvent.WaitOne();
				this.m_updateEvent.WaitOne();
				try
				{
					if (this.SynchronousUpdateFunction())
					{
						object unpauseLock = this.m_unpauseLock;
						lock (unpauseLock)
						{
							if (!this.m_unpauseUpdateThread)
							{
								this.m_pauseEvent.Reset();
							}
							this.m_unpauseUpdateThread = false;
						}
					}
				}
				catch (Exception)
				{
				}
				finally
				{
					this.m_updateEvent.Set();
				}
			}
		}

		// Token: 0x06001DC0 RID: 7616 RVA: 0x00111AC0 File Offset: 0x0010FCC0
		private bool SynchronousUpdateFunction()
		{
			object updateParametersLock = this.m_updateParametersLock;
			lock (updateParametersLock)
			{
				this.m_threadUpdateParameters = this.m_updateParameters;
				this.SendReceiveChunkStatesThread();
			}
			TerrainChunkState desiredState;
			TerrainChunk terrainChunk = this.FindBestChunkToUpdate(out desiredState);
			if (terrainChunk != null)
			{
				if (terrainChunk.ThreadState < desiredState)
				{
					this.UpdateChunkSingleStep(terrainChunk, this.m_subsystemSky.SkyLightValue);
				}
				return false;
			}
			return true;
		}

		// Token: 0x06001DC1 RID: 7617 RVA: 0x00111B38 File Offset: 0x0010FD38
		private TerrainChunk FindBestChunkToUpdate(out TerrainChunkState desiredState)
		{
			TerrainChunk[] chunks = this.m_threadUpdateParameters.Chunks;
			TerrainUpdater.UpdateLocation[] array = this.m_threadUpdateParameters.Locations.Values.ToArray<TerrainUpdater.UpdateLocation>();
			float num = float.MaxValue;
			TerrainChunk result = null;
			desiredState = TerrainChunkState.NotLoaded;
			foreach (TerrainChunk terrainChunk in chunks)
			{
				if (terrainChunk.ThreadState < TerrainChunkState.Valid)
				{
					for (int i = 0; i < array.Length; i++)
					{
						float num2 = Vector2.DistanceSquared(array[i].Center, terrainChunk.Center);
						if (num2 < num)
						{
							if (num2 <= MathUtils.Sqr(array[i].VisibilityDistance))
							{
								desiredState = TerrainChunkState.Valid;
								num = num2;
								result = terrainChunk;
							}
							else if (terrainChunk.ThreadState < TerrainChunkState.InvalidVertices1 && num2 <= MathUtils.Sqr(array[i].ContentDistance))
							{
								desiredState = TerrainChunkState.InvalidVertices1;
								num = num2;
								result = terrainChunk;
							}
						}
					}
				}
			}
			return result;
		}

		// Token: 0x06001DC2 RID: 7618 RVA: 0x00111C20 File Offset: 0x0010FE20
		private List<TerrainChunk> DetermineSynchronousUpdateChunks(Vector3 viewPosition, Vector3 viewDirection)
		{
			Vector3 vector = Vector3.Normalize(Vector3.Cross(viewDirection, Vector3.UnitY));
			Vector3 v = Vector3.Normalize(Vector3.Cross(viewDirection, vector));
			Vector3[] obj = new Vector3[]
			{
				viewPosition,
				viewPosition + 6f * viewDirection,
				viewPosition + 6f * viewDirection - 6f * vector,
				viewPosition + 6f * viewDirection + 6f * vector,
				viewPosition + 6f * viewDirection - 2f * v,
				viewPosition + 6f * viewDirection + 2f * v
			};
			List<TerrainChunk> list = new List<TerrainChunk>();
			foreach (Vector3 vector2 in obj)
			{
				TerrainChunk chunkAtCell = this.m_terrain.GetChunkAtCell(Terrain.ToCell(vector2.X), Terrain.ToCell(vector2.Z));
				if (chunkAtCell != null && chunkAtCell.State < TerrainChunkState.Valid && !list.Contains(chunkAtCell))
				{
					list.Add(chunkAtCell);
				}
			}
			return list;
		}

		// Token: 0x06001DC3 RID: 7619 RVA: 0x00111D80 File Offset: 0x0010FF80
		public void UpdateChunkSingleStep(TerrainChunk chunk, int skylightValue)
		{
			switch (chunk.ThreadState)
			{
			case TerrainChunkState.NotLoaded:
				if (CommonLib.WorkType == WorkType.Client)
				{
					chunk.WasUpgraded = true;
					return;
				}
				if (this.m_subsystemTerrain.TerrainSerializer.LoadChunk(chunk))
				{
					chunk.ThreadState = TerrainChunkState.InvalidLight;
					chunk.WasUpgraded = true;
					chunk.IsLoaded = true;
					return;
				}
				chunk.ThreadState = TerrainChunkState.InvalidContents1;
				chunk.WasUpgraded = true;
				return;
			case TerrainChunkState.InvalidContents1:
				this.m_subsystemTerrain.TerrainContentsGenerator.GenerateChunkContentsPass1(chunk);
				chunk.ThreadState = TerrainChunkState.InvalidContents2;
				chunk.WasUpgraded = true;
				return;
			case TerrainChunkState.InvalidContents2:
				this.m_subsystemTerrain.TerrainContentsGenerator.GenerateChunkContentsPass2(chunk);
				chunk.ThreadState = TerrainChunkState.InvalidContents3;
				chunk.WasUpgraded = true;
				return;
			case TerrainChunkState.InvalidContents3:
				this.m_subsystemTerrain.TerrainContentsGenerator.GenerateChunkContentsPass3(chunk);
				chunk.ThreadState = TerrainChunkState.InvalidContents4;
				chunk.WasUpgraded = true;
				return;
			case TerrainChunkState.InvalidContents4:
				ModsManager.HookAction("OnTerrainContentsGenerated", delegate(ModLoader modLoader)
				{
					modLoader.OnTerrainContentsGenerated(chunk);
					return false;
				});
				BlockChangeEventManager.OnTerrainContentsGenerated(this, chunk);
				this.m_subsystemTerrain.TerrainContentsGenerator.GenerateChunkContentsPass4(chunk);
				chunk.ThreadState = TerrainChunkState.InvalidLight;
				chunk.WasUpgraded = true;
				return;
			case TerrainChunkState.InvalidLight:
				this.GenerateChunkSunLightAndHeight(chunk, skylightValue);
				chunk.ThreadState = TerrainChunkState.InvalidPropagatedLight;
				chunk.WasUpgraded = true;
				chunk.LightPropagationMask = 0;
				return;
			case TerrainChunkState.InvalidPropagatedLight:
				for (int i = -2; i <= 2; i++)
				{
					for (int j = -2; j <= 2; j++)
					{
						TerrainChunk chunkAtCell = this.m_terrain.GetChunkAtCell(chunk.Origin.X + i * 16, chunk.Origin.Y + j * 16);
						if (chunkAtCell != null && chunkAtCell.ThreadState < TerrainChunkState.InvalidPropagatedLight)
						{
							this.UpdateChunkSingleStep(chunkAtCell, skylightValue);
							return;
						}
					}
				}
				this.m_lightSources.Clear();
				for (int k = -1; k <= 1; k++)
				{
					for (int l = -1; l <= 1; l++)
					{
						int num = TerrainUpdater.CalculateLightPropagationBitIndex(k, l);
						if ((chunk.LightPropagationMask >> num & 1) == 0)
						{
							TerrainChunk chunkAtCell2 = this.m_terrain.GetChunkAtCell(chunk.Origin.X + k * 16, chunk.Origin.Y + l * 16);
							if (chunkAtCell2 != null)
							{
								this.GenerateChunkLightSources(chunkAtCell2);
								this.UpdateNeighborsLightPropagationBitmasks(chunkAtCell2);
							}
						}
					}
				}
				this.PropagateLight();
				chunk.ThreadState = TerrainChunkState.InvalidVertices1;
				chunk.WasUpgraded = true;
				return;
			case TerrainChunkState.InvalidVertices1:
			{
				TerrainChunkGeometry geometry = chunk.Geometry;
				lock (geometry)
				{
					chunk.NewGeometryData = false;
					this.GenerateChunkVertices(chunk, true);
					ModsManager.HookAction("GenerateChunkVertices", delegate(ModLoader modLoader)
					{
						modLoader.GenerateChunkVertices(chunk, true);
						return true;
					});
				}
				chunk.ThreadState = TerrainChunkState.InvalidVertices2;
				chunk.WasUpgraded = true;
				return;
			}
			case TerrainChunkState.InvalidVertices2:
			{
				TerrainChunkGeometry geometry2 = chunk.Geometry;
				lock (geometry2)
				{
					this.GenerateChunkVertices(chunk, false);
					ModsManager.HookAction("GenerateChunkVertices", delegate(ModLoader modLoader)
					{
						modLoader.GenerateChunkVertices(chunk, false);
						return true;
					});
					chunk.NewGeometryData = true;
				}
				chunk.ThreadState = TerrainChunkState.Valid;
				chunk.WasUpgraded = true;
				return;
			}
			default:
				return;
			}
		}

		// Token: 0x06001DC4 RID: 7620 RVA: 0x00112170 File Offset: 0x00110370
		private void GenerateChunkSunLightAndHeight(TerrainChunk chunk, int skylightValue)
		{
			for (int i = 0; i < 16; i++)
			{
				for (int j = 0; j < 16; j++)
				{
					int num = 0;
					int num2 = 255;
					int num3 = 255;
					int num4 = TerrainChunk.CalculateCellIndex(i, 255, j);
					while (num3 >= 0)
					{
						int cellValueFast = chunk.GetCellValueFast(num4);
						if (Terrain.ExtractContents(cellValueFast) != 0)
						{
							num = num3;
							break;
						}
						cellValueFast = Terrain.ReplaceLight(cellValueFast, skylightValue);
						chunk.SetCellValueFast(num4, cellValueFast);
						num3--;
						num4--;
					}
					num3 = 0;
					num4 = TerrainChunk.CalculateCellIndex(i, 0, j);
					while (num3 <= num + 1)
					{
						int cellValueFast2 = chunk.GetCellValueFast(num4);
						int num5 = Terrain.ExtractContents(cellValueFast2);
						if (BlocksManager.Blocks[num5].IsTransparent)
						{
							num2 = num3;
							break;
						}
						cellValueFast2 = Terrain.ReplaceLight(cellValueFast2, 0);
						chunk.SetCellValueFast(num4, cellValueFast2);
						num3++;
						num4++;
					}
					int num6 = skylightValue;
					num3 = num;
					num4 = TerrainChunk.CalculateCellIndex(i, num, j);
					if (num6 > 0)
					{
						while (num3 >= num2)
						{
							int cellValueFast3 = chunk.GetCellValueFast(num4);
							int num7 = Terrain.ExtractContents(cellValueFast3);
							if (num7 != 0)
							{
								Block block = BlocksManager.Blocks[num7];
								if (!block.IsTransparent || block.LightAttenuation >= num6)
								{
									break;
								}
								num6 -= block.LightAttenuation;
							}
							cellValueFast3 = Terrain.ReplaceLight(cellValueFast3, num6);
							chunk.SetCellValueFast(num4, cellValueFast3);
							num3--;
							num4--;
						}
					}
					int num8 = num3 + 1;
					while (num3 >= num2)
					{
						int cellValueFast4 = chunk.GetCellValueFast(num4);
						cellValueFast4 = Terrain.ReplaceLight(cellValueFast4, 0);
						chunk.SetCellValueFast(num4, cellValueFast4);
						num3--;
						num4--;
					}
					chunk.SetTopHeightFast(i, j, num);
					chunk.SetBottomHeightFast(i, j, num2);
					chunk.SetSunlightHeightFast(i, j, num8);
				}
			}
		}

		// Token: 0x06001DC5 RID: 7621 RVA: 0x00112330 File Offset: 0x00110530
		private void GenerateChunkLightSources(TerrainChunk chunk)
		{
			Block[] blocks = BlocksManager.Blocks;
			for (int i = 0; i < 16; i++)
			{
				for (int j = 0; j < 16; j++)
				{
					int num = i + chunk.Origin.X;
					int num2 = j + chunk.Origin.Y;
					TerrainChunk chunkAtCell = this.m_terrain.GetChunkAtCell(num - 1, num2);
					TerrainChunk chunkAtCell2 = this.m_terrain.GetChunkAtCell(num + 1, num2);
					TerrainChunk chunkAtCell3 = this.m_terrain.GetChunkAtCell(num, num2 - 1);
					TerrainChunk chunkAtCell4 = this.m_terrain.GetChunkAtCell(num, num2 + 1);
					if (chunkAtCell != null && chunkAtCell2 != null && chunkAtCell3 != null && chunkAtCell4 != null)
					{
						int topHeightFast = chunk.GetTopHeightFast(i, j);
						int bottomHeightFast = chunk.GetBottomHeightFast(i, j);
						int x = num - 1 - chunkAtCell.Origin.X;
						int z = num2 - chunkAtCell.Origin.Y;
						int x2 = num + 1 - chunkAtCell2.Origin.X;
						int z2 = num2 - chunkAtCell2.Origin.Y;
						int x3 = num - chunkAtCell3.Origin.X;
						int z3 = num2 - 1 - chunkAtCell3.Origin.Y;
						int x4 = num - chunkAtCell4.Origin.X;
						int z4 = num2 + 1 - chunkAtCell4.Origin.Y;
						int shaftValueFast = chunkAtCell.GetShaftValueFast(x, z);
						int shaftValueFast2 = chunkAtCell2.GetShaftValueFast(x2, z2);
						int shaftValueFast3 = chunkAtCell3.GetShaftValueFast(x3, z3);
						int shaftValueFast4 = chunkAtCell4.GetShaftValueFast(x4, z4);
						int x5 = Terrain.ExtractSunlightHeight(shaftValueFast);
						int x6 = Terrain.ExtractSunlightHeight(shaftValueFast2);
						int x7 = Terrain.ExtractSunlightHeight(shaftValueFast3);
						int x8 = Terrain.ExtractSunlightHeight(shaftValueFast4);
						int num3 = MathUtils.Min(x5, x6, x7, x8);
						int num4 = bottomHeightFast;
						int num5 = TerrainChunk.CalculateCellIndex(i, bottomHeightFast, j);
						while (num4 <= topHeightFast)
						{
							int cellValueFast = chunk.GetCellValueFast(num5);
							int num6 = 0;
							Block block = blocks[Terrain.ExtractContents(cellValueFast)];
							if (num4 >= num3 && block.IsTransparent)
							{
								int cellLightFast = chunkAtCell.GetCellLightFast(x, num4, z);
								int cellLightFast2 = chunkAtCell2.GetCellLightFast(x2, num4, z2);
								int cellLightFast3 = chunkAtCell3.GetCellLightFast(x3, num4, z3);
								int cellLightFast4 = chunkAtCell4.GetCellLightFast(x4, num4, z4);
								num6 = MathUtils.Max(cellLightFast, cellLightFast2, cellLightFast3, cellLightFast4) - 1 - block.LightAttenuation;
							}
							if (block.DefaultEmittedLightAmount > 0)
							{
								num6 = MathUtils.Max(num6, block.GetEmittedLightAmount(cellValueFast));
							}
							if (num6 > Terrain.ExtractLight(cellValueFast))
							{
								chunk.SetCellValueFast(num5, Terrain.ReplaceLight(cellValueFast, num6));
								this.m_lightSources.Add(new TerrainUpdater.LightSource
								{
									X = num,
									Y = num4,
									Z = num2,
									Light = num6
								});
							}
							num4++;
							num5++;
						}
					}
				}
			}
		}

		// Token: 0x06001DC6 RID: 7622 RVA: 0x00112608 File Offset: 0x00110808
		private void PropagateLightSource(int x, int y, int z, int light)
		{
			TerrainChunk chunkAtCell = this.m_terrain.GetChunkAtCell(x, z);
			if (chunkAtCell == null)
			{
				return;
			}
			int index = TerrainChunk.CalculateCellIndex(x & 15, y, z & 15);
			int cellValueFast = chunkAtCell.GetCellValueFast(index);
			int num = Terrain.ExtractContents(cellValueFast);
			Block block = BlocksManager.Blocks[num];
			if (block.IsTransparent)
			{
				int num2 = light - block.LightAttenuation - 1;
				if (num2 > Terrain.ExtractLight(cellValueFast))
				{
					this.m_lightSources.Add(new TerrainUpdater.LightSource
					{
						X = x,
						Y = y,
						Z = z,
						Light = num2
					});
					chunkAtCell.SetCellValueFast(index, Terrain.ReplaceLight(cellValueFast, num2));
				}
			}
		}

		// Token: 0x06001DC7 RID: 7623 RVA: 0x001126B4 File Offset: 0x001108B4
		private void PropagateLight()
		{
			int i = 0;
			while (i < this.m_lightSources.Count && i < 120000)
			{
				TerrainUpdater.LightSource lightSource = this.m_lightSources.Array[i];
				int light = lightSource.Light;
				if (light > 1)
				{
					this.PropagateLightSource(lightSource.X - 1, lightSource.Y, lightSource.Z, light);
					this.PropagateLightSource(lightSource.X + 1, lightSource.Y, lightSource.Z, light);
					if (lightSource.Y > 0)
					{
						this.PropagateLightSource(lightSource.X, lightSource.Y - 1, lightSource.Z, light);
					}
					if (lightSource.Y < 255)
					{
						this.PropagateLightSource(lightSource.X, lightSource.Y + 1, lightSource.Z, light);
					}
					this.PropagateLightSource(lightSource.X, lightSource.Y, lightSource.Z - 1, light);
					this.PropagateLightSource(lightSource.X, lightSource.Y, lightSource.Z + 1, light);
				}
				i++;
			}
		}

		// Token: 0x06001DC8 RID: 7624 RVA: 0x001127C0 File Offset: 0x001109C0
		public void GenerateChunkVertices(TerrainChunk chunk, bool even)
		{
		}

		// Token: 0x06001DC9 RID: 7625 RVA: 0x001127CD File Offset: 0x001109CD
		private static int CalculateLightPropagationBitIndex(int x, int z)
		{
			return x + 1 + 3 * (z + 1);
		}

		// Token: 0x06001DCA RID: 7626 RVA: 0x001127D8 File Offset: 0x001109D8
		private void UpdateNeighborsLightPropagationBitmasks(TerrainChunk chunk)
		{
			for (int i = -1; i <= 1; i++)
			{
				for (int j = -1; j <= 1; j++)
				{
					TerrainChunk chunkAtCoords = this.m_terrain.GetChunkAtCoords(chunk.Coords.X + i, chunk.Coords.Y + j);
					if (chunkAtCoords != null)
					{
						int num = TerrainUpdater.CalculateLightPropagationBitIndex(-i, -j);
						chunkAtCoords.LightPropagationMask |= 1 << num;
					}
				}
			}
		}

		// Token: 0x06001DCB RID: 7627 RVA: 0x00112844 File Offset: 0x00110A44
		private int CalculateChunkSliceContentsHash(TerrainChunk chunk, int sliceIndex)
		{
			int num = 1;
			int num2 = chunk.Origin.X - 1;
			int num3 = chunk.Origin.X + 16 + 1;
			int num4 = chunk.Origin.Y - 1;
			int num5 = chunk.Origin.Y + 16 + 1;
			int x = MathUtils.Max(16 * sliceIndex - 1, 0);
			int x2 = MathUtils.Min(16 * (sliceIndex + 1) + 1, 256);
			for (int i = num2; i < num3; i++)
			{
				for (int j = num4; j < num5; j++)
				{
					TerrainChunk chunkAtCell = this.m_terrain.GetChunkAtCell(i, j);
					if (chunkAtCell != null)
					{
						int x3 = i & 15;
						int z = j & 15;
						int shaftValueFast = chunkAtCell.GetShaftValueFast(x3, z);
						int num6 = Terrain.ExtractBottomHeight(shaftValueFast);
						int num7 = Terrain.ExtractTopHeight(shaftValueFast);
						int num8 = MathUtils.Max(x, num6 - 1);
						int num9 = MathUtils.Min(x2, num7 + 2);
						int num10 = TerrainChunk.CalculateCellIndex(x3, num8, z);
						int num11 = num10 + num9 - num8;
						while (num10 < num11)
						{
							num += chunkAtCell.GetCellValueFast(num10++);
							num *= 31;
						}
						num += Terrain.ExtractTemperature(shaftValueFast);
						num *= 31;
						num += Terrain.ExtractHumidity(shaftValueFast);
						num *= 31;
						num += num8;
						num *= 31;
					}
				}
			}
			num += this.m_terrain.SeasonTemperature;
			num *= 31;
			num += this.m_terrain.SeasonHumidity;
			return num * 31;
		}

		// Token: 0x06001DCC RID: 7628 RVA: 0x001129C4 File Offset: 0x00110BC4
		private void NotifyBlockBehaviors(TerrainChunk chunk)
		{
			Action<TerrainChunk> onChunkInit = this.OnChunkInit;
			if (onChunkInit != null)
			{
				onChunkInit(chunk);
			}
			foreach (SubsystemBlockBehavior blockBehavior in this.m_subsystemBlockBehaviors.BlockBehaviors)
			{
				blockBehavior.OnChunkInitialized(chunk);
			}
			bool isLoaded = chunk.IsLoaded;
			for (int i = 0; i < 16; i++)
			{
				for (int j = 0; j < 16; j++)
				{
					int x = i + chunk.Origin.X;
					int z = j + chunk.Origin.Y;
					int num = TerrainChunk.CalculateCellIndex(i, 0, j);
					int num2 = 0;
					while (num2 < 255)
					{
						int cellValueFast = chunk.GetCellValueFast(num);
						int num3 = Terrain.ExtractContents(cellValueFast);
						if (num3 != 0)
						{
							SubsystemBlockBehavior[] blockBehaviors = this.m_subsystemBlockBehaviors.GetBlockBehaviors(num3, null, null);
							for (int k = 0; k < blockBehaviors.Length; k++)
							{
								blockBehaviors[k].OnBlockGenerated(cellValueFast, x, num2, z, isLoaded);
							}
						}
						num2++;
						num++;
					}
				}
			}
		}

		// Token: 0x06001DCD RID: 7629 RVA: 0x00112B04 File Offset: 0x00110D04
		private void UnpauseUpdateThread()
		{
			object unpauseLock = this.m_unpauseLock;
			lock (unpauseLock)
			{
				this.m_unpauseUpdateThread = true;
				this.m_pauseEvent.Set();
			}
		}

		// Token: 0x06001DCE RID: 7630 RVA: 0x00112B54 File Offset: 0x00110D54
		private void SettingsManager_SettingChanged(string name)
		{
			if (name == "Brightness")
			{
				this.DowngradeAllChunksState(TerrainChunkState.InvalidVertices1, true);
			}
		}

		// Token: 0x040014F9 RID: 5369
		public FloatCurve TemperatureCurve = new FloatCurve(new Vector2[]
		{
			new Vector2(0f, 0f),
			new Vector2(0.125f, 0f),
			new Vector2(0.25f, 0f),
			new Vector2(0.375f, -4f),
			new Vector2(0.5f, -12f),
			new Vector2(0.625f, -24f),
			new Vector2(0.75f, -12f),
			new Vector2(0.875f, -4f),
			new Vector2(1f, 0f)
		});

		// Token: 0x040014FA RID: 5370
		public FloatCurve HumidityCurve = new FloatCurve(new Vector2[]
		{
			new Vector2(0f, 0f),
			new Vector2(0.25f, 0f),
			new Vector2(0.5f, 0f),
			new Vector2(0.75f, 0f),
			new Vector2(1f, 0f)
		});

		// Token: 0x040014FB RID: 5371
		public SubsystemGameInfo m_subsystemGameInfo;

		// Token: 0x040014FC RID: 5372
		public SubsystemSeasons m_subsystemSeasons;

		// Token: 0x040014FD RID: 5373
		private SubsystemTerrain m_subsystemTerrain;

		// Token: 0x040014FE RID: 5374
		public SubsystemSky m_subsystemSky;

		// Token: 0x040014FF RID: 5375
		private SubsystemBlockBehaviors m_subsystemBlockBehaviors;

		// Token: 0x04001500 RID: 5376
		private Terrain m_terrain;

		// Token: 0x04001501 RID: 5377
		private DynamicArray<TerrainUpdater.LightSource> m_lightSources = new DynamicArray<TerrainUpdater.LightSource>();

		// Token: 0x04001502 RID: 5378
		private Task m_task;

		// Token: 0x04001503 RID: 5379
		private List<Point2> RequestSyncChunkList = new List<Point2>();

		// Token: 0x04001504 RID: 5380
		private AutoResetEvent m_updateEvent = new AutoResetEvent(true);

		// Token: 0x04001505 RID: 5381
		private ManualResetEvent m_pauseEvent = new ManualResetEvent(true);

		// Token: 0x04001506 RID: 5382
		private volatile bool m_quitUpdateThread;

		// Token: 0x04001507 RID: 5383
		private bool m_unpauseUpdateThread;

		// Token: 0x04001508 RID: 5384
		private object m_updateParametersLock = new object();

		// Token: 0x04001509 RID: 5385
		private object m_unpauseLock = new object();

		// Token: 0x0400150A RID: 5386
		private TerrainUpdater.UpdateParameters m_updateParameters;

		// Token: 0x0400150D RID: 5389
		private TerrainUpdater.UpdateParameters m_threadUpdateParameters;

		// Token: 0x0400150E RID: 5390
		private int m_lastSkylightValue;

		// Token: 0x0400150F RID: 5391
		private int m_synchronousUpdateFrame;

		// Token: 0x04001510 RID: 5392
		private Dictionary<int, TerrainUpdater.UpdateLocation?> m_pendingLocations = new Dictionary<int, TerrainUpdater.UpdateLocation?>();

		// Token: 0x04001511 RID: 5393
		public static int SlowTerrainUpdate;

		// Token: 0x04001512 RID: 5394
		public static bool LogTerrainUpdateStats;

		// Token: 0x04001513 RID: 5395
		public SubsystemAnimatedTextures m_subsystemAnimatedTextures;

		// Token: 0x04001515 RID: 5397
		public static int ChunkUpdates;

		// Token: 0x04001517 RID: 5399
		public Dictionary<Client, List<Point2>> waitChunkList = new Dictionary<Client, List<Point2>>();

		// Token: 0x04001518 RID: 5400
		public List<Client> waitChunkList_toRemove = new List<Client>();

		// Token: 0x020006E7 RID: 1767
		public struct UpdateLocation
		{
			// Token: 0x0400230D RID: 8973
			public Vector2 Center;

			// Token: 0x0400230E RID: 8974
			public Vector2? LastChunksUpdateCenter;

			// Token: 0x0400230F RID: 8975
			public float VisibilityDistance;

			// Token: 0x04002310 RID: 8976
			public float ContentDistance;
		}

		// Token: 0x020006E8 RID: 1768
		private struct UpdateParameters
		{
			// Token: 0x04002311 RID: 8977
			public TerrainChunk[] Chunks;

			// Token: 0x04002312 RID: 8978
			public Dictionary<int, TerrainUpdater.UpdateLocation> Locations;
		}

		// Token: 0x020006E9 RID: 1769
		private struct LightSource
		{
			// Token: 0x04002313 RID: 8979
			public int X;

			// Token: 0x04002314 RID: 8980
			public int Y;

			// Token: 0x04002315 RID: 8981
			public int Z;

			// Token: 0x04002316 RID: 8982
			public int Light;
		}
	}
}
