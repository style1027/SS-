using System;
using System.Collections.Generic;
using Engine;
using Game.NetWork;
using Game.NetWork.Packages;
using TemplatesDatabase;

namespace Game
{
	// Token: 0x020001EE RID: 494
	public class SubsystemPistonBlockBehavior : SubsystemBlockBehavior, IUpdateable
	{
		// Token: 0x170000CD RID: 205
		// (get) Token: 0x06000ECA RID: 3786 RVA: 0x00093396 File Offset: 0x00091596
		public UpdateOrder UpdateOrder
		{
			get
			{
				return this.m_subsystemMovingBlocks.UpdateOrder + 1;
			}
		}

		// Token: 0x170000CE RID: 206
		// (get) Token: 0x06000ECB RID: 3787 RVA: 0x000933A5 File Offset: 0x000915A5
		public override int[] HandledBlocks
		{
			get
			{
				return new int[0];
			}
		}

		// Token: 0x06000ECC RID: 3788 RVA: 0x000933B0 File Offset: 0x000915B0
		public void AdjustPiston(Point3 position, int length)
		{
			SubsystemPistonBlockBehavior.QueuedAction value;
			if (!this.m_actions.TryGetValue(position, out value))
			{
				value = new SubsystemPistonBlockBehavior.QueuedAction();
				this.m_actions[position] = value;
			}
			value.Move = new int?(length);
		}

		// Token: 0x06000ECD RID: 3789 RVA: 0x000933EC File Offset: 0x000915EC
		public void Update(float dt)
		{
			if (this.m_subsystemTime.PeriodicGameTimeEvent(0.125, 0.0))
			{
				this.ProcessQueuedActions();
			}
			this.UpdateMovableBlocks();
		}

		// Token: 0x06000ECE RID: 3790 RVA: 0x0009341C File Offset: 0x0009161C
		public override bool OnEditInventoryItem(IInventory inventory, int slotIndex, ComponentPlayer componentPlayer)
		{
			int value = inventory.GetSlotValue(slotIndex);
			int count = inventory.GetSlotCount(slotIndex);
			int data = Terrain.ExtractData(value);
			DialogsManager.ShowDialog(componentPlayer.GuiWidget, new EditPistonDialog(data, delegate(int newData)
			{
				int num = Terrain.ReplaceData(value, newData);
				if (num != value)
				{
					EditableBlockPackage p = new EditableBlockPackage(EditableItemType.Piston, default(CellFace), true, inventory.Id, slotIndex, newData);
					CommonLib.Net.QueuePackage(p);
					if (CommonLib.WorkType != WorkType.Client)
					{
						p.Handle(ProjectNet.project, CommonLib.Net, false);
					}
				}
			}));
			return true;
		}

		// Token: 0x06000ECF RID: 3791 RVA: 0x00093490 File Offset: 0x00091690
		public override bool OnEditBlock(int x, int y, int z, int value, ComponentPlayer componentPlayer)
		{
			int contents = Terrain.ExtractContents(value);
			int data = Terrain.ExtractData(value);
			DialogsManager.ShowDialog(componentPlayer.GuiWidget, new EditPistonDialog(data, delegate(int newData)
			{
				if (newData != data && this.SubsystemTerrain.Terrain.GetCellContents(x, y, z) == contents)
				{
					CellFace cell = new CellFace(x, y, z, 0);
					EditableBlockPackage p = new EditableBlockPackage(EditableItemType.Piston, cell, false, 0, 0, newData);
					CommonLib.Net.QueuePackage(p);
					if (CommonLib.WorkType != WorkType.Client)
					{
						p.Handle(ProjectNet.project, CommonLib.Net, false);
					}
				}
			}));
			return true;
		}

		// Token: 0x06000ED0 RID: 3792 RVA: 0x00093500 File Offset: 0x00091700
		public override void OnBlockRemoved(int value, int newValue, int x, int y, int z)
		{
			if (CommonLib.WorkType == WorkType.Client)
			{
				return;
			}
			int num = Terrain.ExtractContents(value);
			int data = Terrain.ExtractData(value);
			if (num != 237)
			{
				if (num != 238)
				{
					return;
				}
				if (!this.m_allowPistonHeadRemove)
				{
					int face = PistonHeadBlock.GetFace(data);
					Point3 point = CellFace.FaceToPoint3(face);
					int cellValue = this.m_subsystemTerrain.Terrain.GetCellValue(x + point.X, y + point.Y, z + point.Z);
					int cellValue2 = this.m_subsystemTerrain.Terrain.GetCellValue(x - point.X, y - point.Y, z - point.Z);
					int num2 = Terrain.ExtractContents(cellValue);
					int num3 = Terrain.ExtractContents(cellValue2);
					int data2 = Terrain.ExtractData(cellValue);
					int data3 = Terrain.ExtractData(cellValue2);
					if (num2 == 238 && PistonHeadBlock.GetFace(data2) == face)
					{
						this.m_subsystemTerrain.DestroyCell(0, x + point.X, y + point.Y, z + point.Z, 0, false, false, null);
					}
					if (num3 == 237 && PistonBlock.GetFace(data3) == face)
					{
						this.m_subsystemTerrain.DestroyCell(0, x - point.X, y - point.Y, z - point.Z, 0, false, false, null);
						return;
					}
					if (num3 == 238 && PistonHeadBlock.GetFace(data3) == face)
					{
						this.m_subsystemTerrain.DestroyCell(0, x - point.X, y - point.Y, z - point.Z, 0, false, false, null);
					}
				}
			}
			else
			{
				this.StopPiston(new Point3(x, y, z));
				int face2 = PistonBlock.GetFace(data);
				Point3 point2 = CellFace.FaceToPoint3(face2);
				int cellValue3 = this.m_subsystemTerrain.Terrain.GetCellValue(x + point2.X, y + point2.Y, z + point2.Z);
				int num4 = Terrain.ExtractContents(cellValue3);
				int data4 = Terrain.ExtractData(cellValue3);
				if (num4 == 238 && PistonHeadBlock.GetFace(data4) == face2)
				{
					this.m_subsystemTerrain.DestroyCell(0, x + point2.X, y + point2.Y, z + point2.Z, 0, false, false, null);
					return;
				}
			}
		}

		// Token: 0x06000ED1 RID: 3793 RVA: 0x0009373C File Offset: 0x0009193C
		public override void OnChunkDiscarding(TerrainChunk chunk)
		{
			BoundingBox boundingBox = new BoundingBox(chunk.BoundingBox.Min - new Vector3(16f), chunk.BoundingBox.Max + new Vector3(16f));
			DynamicArray<IMovingBlockSet> dynamicArray = new DynamicArray<IMovingBlockSet>();
			this.m_subsystemMovingBlocks.FindMovingBlocks(boundingBox, false, dynamicArray);
			foreach (IMovingBlockSet item in dynamicArray)
			{
				if (item.Id == "Piston")
				{
					this.StopPiston((Point3)item.Tag);
				}
			}
		}

		// Token: 0x06000ED2 RID: 3794 RVA: 0x000937F8 File Offset: 0x000919F8
		public override void Load(ValuesDictionary valuesDictionary)
		{
			base.Load(valuesDictionary);
			this.m_subsystemTime = base.Project.FindSubsystem<SubsystemTime>(true);
			this.m_subsystemTerrain = base.Project.FindSubsystem<SubsystemTerrain>(true);
			this.m_subsystemAudio = base.Project.FindSubsystem<SubsystemAudio>(true);
			this.m_subsystemMovingBlocks = base.Project.FindSubsystem<SubsystemMovingBlocks>(true);
			this.m_subsystemMovingBlocks.Stopped += this.MovingBlocksStopped;
			this.m_subsystemMovingBlocks.CollidedWithTerrain += this.MovingBlocksCollidedWithTerrain;
		}

		// Token: 0x06000ED3 RID: 3795 RVA: 0x00093884 File Offset: 0x00091A84
		public void ProcessQueuedActions()
		{
			this.m_tmpActions.Clear();
			this.m_tmpActions.AddRange(this.m_actions);
			foreach (KeyValuePair<Point3, SubsystemPistonBlockBehavior.QueuedAction> tmpAction in this.m_tmpActions)
			{
				Point3 key = tmpAction.Key;
				SubsystemPistonBlockBehavior.QueuedAction value = tmpAction.Value;
				if (Terrain.ExtractContents(this.m_subsystemTerrain.Terrain.GetCellValue(key.X, key.Y, key.Z)) != 237)
				{
					this.StopPiston(key);
					value.Move = null;
					value.Stop = false;
				}
				else if (value.Stop)
				{
					this.StopPiston(key);
					value.Stop = false;
					value.StoppedFrame = Time.FrameIndex;
				}
			}
			foreach (KeyValuePair<Point3, SubsystemPistonBlockBehavior.QueuedAction> tmpAction2 in this.m_tmpActions)
			{
				Point3 key2 = tmpAction2.Key;
				SubsystemPistonBlockBehavior.QueuedAction value2 = tmpAction2.Value;
				if (value2.Move != null && !value2.Stop && Time.FrameIndex != value2.StoppedFrame && this.m_subsystemMovingBlocks.FindMovingBlocks("Piston", key2) == null)
				{
					bool flag = true;
					for (int i = -1; i <= 1; i++)
					{
						for (int j = -1; j <= 1; j++)
						{
							TerrainChunk chunkAtCell = this.m_subsystemTerrain.Terrain.GetChunkAtCell(key2.X + i * 16, key2.Z + j * 16);
							if (chunkAtCell == null || chunkAtCell.State <= TerrainChunkState.InvalidContents4)
							{
								flag = false;
							}
						}
					}
					if (flag && this.MovePiston(key2, value2.Move.Value))
					{
						value2.Move = null;
					}
				}
			}
			foreach (KeyValuePair<Point3, SubsystemPistonBlockBehavior.QueuedAction> tmpAction3 in this.m_tmpActions)
			{
				Point3 key3 = tmpAction3.Key;
				SubsystemPistonBlockBehavior.QueuedAction value3 = tmpAction3.Value;
				if (value3.Move == null && !value3.Stop)
				{
					this.m_actions.Remove(key3);
				}
			}
		}

		// Token: 0x06000ED4 RID: 3796 RVA: 0x00093B08 File Offset: 0x00091D08
		public void UpdateMovableBlocks()
		{
			foreach (IMovingBlockSet movingBlockSet in this.m_subsystemMovingBlocks.MovingBlockSets)
			{
				if (movingBlockSet.Id == "Piston")
				{
					Point3 point = (Point3)movingBlockSet.Tag;
					int cellValue = this.m_subsystemTerrain.Terrain.GetCellValue(point.X, point.Y, point.Z);
					if (Terrain.ExtractContents(cellValue) == 237)
					{
						int data = Terrain.ExtractData(cellValue);
						PistonMode mode = PistonBlock.GetMode(data);
						int face = PistonBlock.GetFace(data);
						Point3 p = CellFace.FaceToPoint3(face);
						int num = int.MaxValue;
						foreach (MovingBlock block in movingBlockSet.Blocks)
						{
							num = MathUtils.Min(num, block.Offset.X * p.X + block.Offset.Y * p.Y + block.Offset.Z * p.Z);
						}
						float num2 = movingBlockSet.Position.X * (float)p.X + movingBlockSet.Position.Y * (float)p.Y + movingBlockSet.Position.Z * (float)p.Z;
						float num3 = (float)(point.X * p.X + point.Y * p.Y + point.Z * p.Z);
						if (num2 > num3)
						{
							if ((float)num + num2 - num3 > 1f)
							{
								movingBlockSet.SetBlock(p * (num - 1), Terrain.MakeBlockValue(238, 0, PistonHeadBlock.SetFace(PistonHeadBlock.SetIsShaft(PistonHeadBlock.SetMode(0, mode), true), face)));
							}
						}
						else if (num2 < num3 && (float)num + num2 - num3 <= 0f)
						{
							movingBlockSet.SetBlock(p * num, 0);
						}
					}
				}
			}
		}

		// Token: 0x06000ED5 RID: 3797 RVA: 0x00093D58 File Offset: 0x00091F58
		public static void GetSpeedAndSmoothness(int pistonSpeed, out float speed, out Vector2 smoothness)
		{
			switch (pistonSpeed)
			{
			case 1:
				speed = 4.5f;
				smoothness = new Vector2(0.6f, 0.6f);
				return;
			case 2:
				speed = 4f;
				smoothness = new Vector2(0.9f, 0.9f);
				return;
			case 3:
				speed = 3.5f;
				smoothness = new Vector2(1.2f, 1.2f);
				return;
			default:
				speed = 5f;
				smoothness = new Vector2(0f, 0.5f);
				return;
			}
		}

		// Token: 0x06000ED6 RID: 3798 RVA: 0x00093DEC File Offset: 0x00091FEC
		public bool MovePiston(Point3 position, int length)
		{
			return CommonLib.WorkType == WorkType.Client || this.MovePistonNet(position, length);
		}

		// Token: 0x06000ED7 RID: 3799 RVA: 0x00093E00 File Offset: 0x00092000
		public bool MovePistonNet(Point3 position, int length)
		{
			Terrain terrain = this.m_subsystemTerrain.Terrain;
			int data = Terrain.ExtractData(terrain.GetCellValue(position.X, position.Y, position.Z));
			int face = PistonBlock.GetFace(data);
			PistonMode mode = PistonBlock.GetMode(data);
			int maxExtension = PistonBlock.GetMaxExtension(data);
			int pullCount = PistonBlock.GetPullCount(data);
			int speed = PistonBlock.GetSpeed(data);
			Point3 point = CellFace.FaceToPoint3(face);
			length = MathUtils.Clamp(length, 0, maxExtension + 1);
			int num = 0;
			this.m_movingBlocks.Clear();
			Point3 offset = point;
			while (this.m_movingBlocks.Count < 8)
			{
				int cellValue = terrain.GetCellValue(position.X + offset.X, position.Y + offset.Y, position.Z + offset.Z);
				int num2 = Terrain.ExtractContents(cellValue);
				int face2 = PistonHeadBlock.GetFace(Terrain.ExtractData(cellValue));
				if (num2 != 238 || face2 != face)
				{
					break;
				}
				DynamicArray<MovingBlock> movingBlocks = this.m_movingBlocks;
				MovingBlock item = new MovingBlock
				{
					Offset = offset,
					Value = cellValue
				};
				movingBlocks.Add(item);
				offset += point;
				num++;
			}
			if (length > num)
			{
				DynamicArray<MovingBlock> movingBlocks2 = this.m_movingBlocks;
				MovingBlock item = new MovingBlock
				{
					Offset = Point3.Zero,
					Value = Terrain.MakeBlockValue(238, 0, PistonHeadBlock.SetFace(PistonHeadBlock.SetMode(PistonHeadBlock.SetIsShaft(0, num > 0), mode), face))
				};
				movingBlocks2.Add(item);
				int num3 = 0;
				bool pass = true;
				while (num3 < 8)
				{
					Territoriy territoriy;
					if (SubsystemBedrockBlockBehavior.CheckIsInTerritoriyBorder(position.X + offset.X, position.Z + offset.Z, out territoriy) && territoriy.IsVisible)
					{
						pass = false;
						break;
					}
					int cellValue2 = terrain.GetCellValue(position.X + offset.X, position.Y + offset.Y, position.Z + offset.Z);
					bool isEnd;
					if (!SubsystemPistonBlockBehavior.IsBlockMovable(cellValue2, face, position.Y + offset.Y, out isEnd))
					{
						break;
					}
					DynamicArray<MovingBlock> movingBlocks3 = this.m_movingBlocks;
					item = new MovingBlock
					{
						Offset = offset,
						Value = cellValue2
					};
					movingBlocks3.Add(item);
					num3++;
					offset += point;
					if (isEnd)
					{
						break;
					}
				}
				if (!SubsystemPistonBlockBehavior.IsBlockBlocking(terrain.GetCellValue(position.X + offset.X, position.Y + offset.Y, position.Z + offset.Z)) && pass)
				{
					float speed2;
					Vector2 smoothness;
					SubsystemPistonBlockBehavior.GetSpeedAndSmoothness(speed, out speed2, out smoothness);
					Point3 p = position + (length - num) * point;
					if (this.m_subsystemMovingBlocks.AddMovingBlockSet(new Vector3(position) + 0.01f * new Vector3(point), new Vector3(p), speed2, 0f, 0f, smoothness, this.m_movingBlocks, "Piston", position, true) != null)
					{
						this.m_allowPistonHeadRemove = true;
						try
						{
							foreach (MovingBlock movingBlock in this.m_movingBlocks)
							{
								if (movingBlock.Offset != Point3.Zero)
								{
									this.m_subsystemTerrain.ChangeCell(position.X + movingBlock.Offset.X, position.Y + movingBlock.Offset.Y, position.Z + movingBlock.Offset.Z, 0, true, null);
								}
							}
						}
						finally
						{
							this.m_allowPistonHeadRemove = false;
						}
						this.m_subsystemTerrain.ChangeCell(position.X, position.Y, position.Z, Terrain.MakeBlockValue(237, 0, PistonBlock.SetIsExtended(data, true)), true, null);
						this.m_subsystemAudio.PlaySound("Audio/Piston", 1f, 0f, new Vector3(position), 2f, true);
					}
				}
				return false;
			}
			if (length < num)
			{
				if (mode != PistonMode.Pushing)
				{
					int num4 = 0;
					int i = 0;
					Territoriy territoriy2;
					while (i < pullCount + 1 && (!SubsystemBedrockBlockBehavior.CheckIsInTerritoriyBorder(position.X + offset.X, position.Z + offset.Z, out territoriy2) || !territoriy2.IsVisible))
					{
						int cellValue3 = terrain.GetCellValue(position.X + offset.X, position.Y + offset.Y, position.Z + offset.Z);
						bool isEnd2;
						if (!SubsystemPistonBlockBehavior.IsBlockMovable(cellValue3, face, position.Y + offset.Y, out isEnd2))
						{
							break;
						}
						DynamicArray<MovingBlock> movingBlocks4 = this.m_movingBlocks;
						MovingBlock item = new MovingBlock
						{
							Offset = offset,
							Value = cellValue3
						};
						movingBlocks4.Add(item);
						offset += point;
						num4++;
						if (isEnd2)
						{
							break;
						}
						i++;
					}
					if (mode == PistonMode.StrictPulling && num4 < pullCount + 1)
					{
						return false;
					}
				}
				float speed3;
				Vector2 smoothness2;
				SubsystemPistonBlockBehavior.GetSpeedAndSmoothness(speed, out speed3, out smoothness2);
				float s = (length == 0) ? 0.01f : 0f;
				Vector3 targetPosition = new Vector3(position) + (float)(length - num) * new Vector3(point) + s * new Vector3(point);
				if (this.m_subsystemMovingBlocks.AddMovingBlockSet(new Vector3(position), targetPosition, speed3, 0f, 0f, smoothness2, this.m_movingBlocks, "Piston", position, true) != null)
				{
					this.m_allowPistonHeadRemove = true;
					try
					{
						foreach (MovingBlock movingBlock2 in this.m_movingBlocks)
						{
							this.m_subsystemTerrain.ChangeCell(position.X + movingBlock2.Offset.X, position.Y + movingBlock2.Offset.Y, position.Z + movingBlock2.Offset.Z, 0, true, null);
						}
					}
					finally
					{
						this.m_allowPistonHeadRemove = false;
					}
					this.m_subsystemAudio.PlaySound("Audio/Piston", 1f, 0f, new Vector3(position), 2f, true);
				}
				return false;
			}
			return true;
		}

		// Token: 0x06000ED8 RID: 3800 RVA: 0x0009446C File Offset: 0x0009266C
		public void StopPiston(Point3 position)
		{
			if (CommonLib.WorkType != WorkType.Client)
			{
				this.StopPistonNet(position);
			}
		}

		// Token: 0x06000ED9 RID: 3801 RVA: 0x00094480 File Offset: 0x00092680
		public void StopPistonNet(Point3 position)
		{
			IMovingBlockSet movingBlockSet = this.m_subsystemMovingBlocks.FindMovingBlocks("Piston", position);
			if (movingBlockSet != null)
			{
				int cellValue = this.m_subsystemTerrain.Terrain.GetCellValue(position.X, position.Y, position.Z);
				int num = Terrain.ExtractContents(cellValue);
				int data = Terrain.ExtractData(cellValue);
				bool flag = num == 237;
				bool isExtended = false;
				this.m_subsystemMovingBlocks.RemoveMovingBlockSet(movingBlockSet);
				foreach (MovingBlock block in movingBlockSet.Blocks)
				{
					int x = Terrain.ToCell(MathUtils.Round(movingBlockSet.Position.X)) + block.Offset.X;
					int y = Terrain.ToCell(MathUtils.Round(movingBlockSet.Position.Y)) + block.Offset.Y;
					int z = Terrain.ToCell(MathUtils.Round(movingBlockSet.Position.Z)) + block.Offset.Z;
					if (!(new Point3(x, y, z) == position))
					{
						int num2 = Terrain.ExtractContents(block.Value);
						if (flag || num2 != 238)
						{
							this.m_subsystemTerrain.DestroyCell(0, x, y, z, block.Value, false, false, null);
							if (num2 == 238)
							{
								isExtended = true;
							}
						}
					}
				}
				if (flag)
				{
					this.m_subsystemTerrain.ChangeCell(position.X, position.Y, position.Z, Terrain.MakeBlockValue(237, 0, PistonBlock.SetIsExtended(data, isExtended)), true, null);
				}
			}
		}

		// Token: 0x06000EDA RID: 3802 RVA: 0x00094638 File Offset: 0x00092838
		public void MovingBlocksCollidedWithTerrain(IMovingBlockSet movingBlockSet, Point3 p)
		{
			if (!(movingBlockSet.Id == "Piston"))
			{
				return;
			}
			Point3 point = (Point3)movingBlockSet.Tag;
			int cellValue = this.m_subsystemTerrain.Terrain.GetCellValue(point.X, point.Y, point.Z);
			if (Terrain.ExtractContents(cellValue) != 237)
			{
				return;
			}
			Point3 point2 = CellFace.FaceToPoint3(PistonBlock.GetFace(Terrain.ExtractData(cellValue)));
			int num = p.X * point2.X + p.Y * point2.Y + p.Z * point2.Z;
			int num2 = point.X * point2.X + point.Y * point2.Y + point.Z * point2.Z;
			if (num > num2)
			{
				if (SubsystemPistonBlockBehavior.IsBlockBlocking(base.SubsystemTerrain.Terrain.GetCellValue(p.X, p.Y, p.Z)))
				{
					movingBlockSet.Stop();
					return;
				}
				base.SubsystemTerrain.DestroyCell(0, p.X, p.Y, p.Z, 0, false, false, null);
			}
		}

		// Token: 0x06000EDB RID: 3803 RVA: 0x00094754 File Offset: 0x00092954
		public void MovingBlocksStopped(IMovingBlockSet movingBlockSet)
		{
			if (!(movingBlockSet.Id == "Piston") || !(movingBlockSet.Tag is Point3))
			{
				return;
			}
			Point3 key = (Point3)movingBlockSet.Tag;
			if (Terrain.ExtractContents(this.m_subsystemTerrain.Terrain.GetCellValue(key.X, key.Y, key.Z)) == 237)
			{
				SubsystemPistonBlockBehavior.QueuedAction value;
				if (!this.m_actions.TryGetValue(key, out value))
				{
					value = new SubsystemPistonBlockBehavior.QueuedAction();
					this.m_actions.Add(key, value);
				}
				value.Stop = true;
			}
		}

		// Token: 0x06000EDC RID: 3804 RVA: 0x000947E8 File Offset: 0x000929E8
		public static bool IsBlockMovable(int value, int pistonFace, int y, out bool isEnd)
		{
			isEnd = false;
			int num = Terrain.ExtractContents(value);
			int data = Terrain.ExtractData(value);
			if (num <= 132)
			{
				if (num <= 27)
				{
					if (num == 1)
					{
						return data != 1 && y > 1;
					}
					if (num != 27)
					{
						goto IL_B7;
					}
				}
				else if (num != 45 && num - 64 > 1)
				{
					switch (num)
					{
					case 126:
						return false;
					case 127:
						return false;
					case 128:
					case 129:
					case 130:
						goto IL_B7;
					case 131:
					case 132:
						return false;
					default:
						goto IL_B7;
					}
				}
			}
			else if (num <= 227)
			{
				if (num != 216)
				{
					if (num != 227)
					{
						goto IL_B7;
					}
					return true;
				}
			}
			else
			{
				if (num == 237)
				{
					return !PistonBlock.GetIsExtended(data);
				}
				if (num == 238)
				{
					return false;
				}
				if (num != 244)
				{
					goto IL_B7;
				}
				return false;
			}
			return false;
			IL_B7:
			Block block = BlocksManager.Blocks[num];
			if (block is BottomSuckerBlock)
			{
				return false;
			}
			if (block is MountedElectricElementBlock)
			{
				isEnd = true;
				return ((MountedElectricElementBlock)block).GetFace(value) == pistonFace;
			}
			if (block is DoorBlock || block is TrapdoorBlock)
			{
				return false;
			}
			if (block is LadderBlock)
			{
				isEnd = true;
				return pistonFace == LadderBlock.GetFace(data);
			}
			if (block is AttachedSignBlock)
			{
				isEnd = true;
				return pistonFace == AttachedSignBlock.GetFace(data);
			}
			return !block.IsNonDuplicable && block.IsCollidable;
		}

		// Token: 0x06000EDD RID: 3805 RVA: 0x0009492C File Offset: 0x00092B2C
		public static bool IsBlockBlocking(int value)
		{
			int num = Terrain.ExtractContents(value);
			return BlocksManager.Blocks[num].IsCollidable;
		}

		// Token: 0x040008BA RID: 2234
		public SubsystemTime m_subsystemTime;

		// Token: 0x040008BB RID: 2235
		public SubsystemTerrain m_subsystemTerrain;

		// Token: 0x040008BC RID: 2236
		public SubsystemAudio m_subsystemAudio;

		// Token: 0x040008BD RID: 2237
		public SubsystemMovingBlocks m_subsystemMovingBlocks;

		// Token: 0x040008BE RID: 2238
		public bool m_allowPistonHeadRemove;

		// Token: 0x040008BF RID: 2239
		public Dictionary<Point3, SubsystemPistonBlockBehavior.QueuedAction> m_actions = new Dictionary<Point3, SubsystemPistonBlockBehavior.QueuedAction>();

		// Token: 0x040008C0 RID: 2240
		public List<KeyValuePair<Point3, SubsystemPistonBlockBehavior.QueuedAction>> m_tmpActions = new List<KeyValuePair<Point3, SubsystemPistonBlockBehavior.QueuedAction>>();

		// Token: 0x040008C1 RID: 2241
		public DynamicArray<MovingBlock> m_movingBlocks = new DynamicArray<MovingBlock>();

		// Token: 0x040008C2 RID: 2242
		public const string IdString = "Piston";

		// Token: 0x040008C3 RID: 2243
		public const int PistonMaxMovedBlocks = 8;

		// Token: 0x040008C4 RID: 2244
		public const int PistonMaxExtension = 8;

		// Token: 0x040008C5 RID: 2245
		public const int PistonMaxSpeedSetting = 3;

		// Token: 0x020005E7 RID: 1511
		public class QueuedAction
		{
			// Token: 0x04001FEE RID: 8174
			public int StoppedFrame;

			// Token: 0x04001FEF RID: 8175
			public bool Stop;

			// Token: 0x04001FF0 RID: 8176
			public int? Move;
		}
	}
}
