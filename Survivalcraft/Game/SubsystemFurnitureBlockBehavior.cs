using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Engine;
using Engine.Serialization;
using Game.NetWork;
using Game.NetWork.Packages;
using TemplatesDatabase;

namespace Game
{
	// Token: 0x020001D4 RID: 468
	public class SubsystemFurnitureBlockBehavior : SubsystemBlockBehavior
	{
		// Token: 0x170000A4 RID: 164
		// (get) Token: 0x06000DBA RID: 3514 RVA: 0x0008927F File Offset: 0x0008747F
		public override int[] HandledBlocks
		{
			get
			{
				return new int[0];
			}
		}

		// Token: 0x170000A5 RID: 165
		// (get) Token: 0x06000DBB RID: 3515 RVA: 0x00089287 File Offset: 0x00087487
		public ReadOnlyList<FurnitureSet> FurnitureSets
		{
			get
			{
				return new ReadOnlyList<FurnitureSet>(this.m_furnitureSets);
			}
		}

		// Token: 0x06000DBC RID: 3516 RVA: 0x00089294 File Offset: 0x00087494
		public FurnitureDesign GetDesign(int index)
		{
			if (index < 0 || index >= this.m_furnitureDesigns.Length)
			{
				return null;
			}
			return this.m_furnitureDesigns[index];
		}

		// Token: 0x06000DBD RID: 3517 RVA: 0x000892B0 File Offset: 0x000874B0
		public FurnitureDesign FindMatchingDesign(FurnitureDesign design)
		{
			for (int i = 0; i < this.m_furnitureDesigns.Length; i++)
			{
				if (this.m_furnitureDesigns[i] != null && this.m_furnitureDesigns[i].Compare(design))
				{
					return this.m_furnitureDesigns[i];
				}
			}
			return null;
		}

		// Token: 0x06000DBE RID: 3518 RVA: 0x000892F4 File Offset: 0x000874F4
		public FurnitureDesign FindMatchingDesignChain(FurnitureDesign design)
		{
			FurnitureDesign furnitureDesign = this.FindMatchingDesign(design);
			if (furnitureDesign != null && design.CompareChain(furnitureDesign))
			{
				return furnitureDesign;
			}
			return null;
		}

		// Token: 0x06000DBF RID: 3519 RVA: 0x00089318 File Offset: 0x00087518
		public FurnitureDesign TryAddDesign(FurnitureDesign design)
		{
			for (int i = 0; i < this.m_furnitureDesigns.Length; i++)
			{
				if (this.m_furnitureDesigns[i] != null && this.m_furnitureDesigns[i].Compare(design))
				{
					return this.m_furnitureDesigns[i];
				}
			}
			for (int j = 0; j < this.m_furnitureDesigns.Length; j++)
			{
				if (this.m_furnitureDesigns[j] == null)
				{
					this.AddDesign(j, design);
					return design;
				}
			}
			this.GarbageCollectDesigns();
			for (int k = 0; k < this.m_furnitureDesigns.Length; k++)
			{
				if (this.m_furnitureDesigns[k] == null)
				{
					this.AddDesign(k, design);
					return design;
				}
			}
			return null;
		}

		// Token: 0x06000DC0 RID: 3520 RVA: 0x000893B0 File Offset: 0x000875B0
		public FurnitureDesign TryAddDesignChain(FurnitureDesign design, bool garbageCollectIfNeeded)
		{
			FurnitureDesign furnitureDesign = this.FindMatchingDesignChain(design);
			if (furnitureDesign != null)
			{
				return furnitureDesign;
			}
			List<FurnitureDesign> list = design.ListChain();
			if (garbageCollectIfNeeded)
			{
				if (this.m_furnitureDesigns.Count((FurnitureDesign d) => d == null) < list.Count)
				{
					this.GarbageCollectDesigns();
				}
			}
			if (this.m_furnitureDesigns.Count((FurnitureDesign d) => d == null) < list.Count)
			{
				return null;
			}
			int num = 0;
			int i = 0;
			while (i < this.m_furnitureDesigns.Length && num < list.Count)
			{
				if (this.m_furnitureDesigns[i] == null)
				{
					this.AddDesign(i, list[num]);
					num++;
				}
				i++;
			}
			if (num != list.Count)
			{
				throw new InvalidOperationException("public error.");
			}
			return design;
		}

		// Token: 0x06000DC1 RID: 3521 RVA: 0x00089490 File Offset: 0x00087690
		public void ScanDesign(CellFace start, Vector3 direction, ComponentMiner componentMiner)
		{
			FurnitureDesign design = null;
			FurnitureDesign furnitureDesign = null;
			Dictionary<Point3, int> valuesDictionary = new Dictionary<Point3, int>();
			Point3 point = start.Point;
			Point3 point2 = start.Point;
			int startValue = base.SubsystemTerrain.Terrain.GetCellValue(start.Point.X, start.Point.Y, start.Point.Z);
			int num = Terrain.ExtractContents(startValue);
			if (BlocksManager.Blocks[num] is FurnitureBlock)
			{
				int designIndex = FurnitureBlock.GetDesignIndex(Terrain.ExtractData(startValue));
				furnitureDesign = this.GetDesign(designIndex);
				if (furnitureDesign == null)
				{
					ComponentPlayer componentPlayer = componentMiner.ComponentPlayer;
					if (componentPlayer == null)
					{
						return;
					}
					componentPlayer.ComponentGui.DisplaySmallMessage(LanguageControl.Get(SubsystemFurnitureBlockBehavior.fName, 0), Color.White, true, false);
					return;
				}
				else
				{
					design = furnitureDesign.Clone();
					design.LinkedDesign = null;
					design.InteractionMode = FurnitureInteractionMode.None;
					valuesDictionary.Add(start.Point, startValue);
				}
			}
			else
			{
				Stack<Point3> val = new Stack<Point3>();
				val.Push(start.Point);
				while (val.Count > 0)
				{
					Point3 key = val.Pop();
					if (!valuesDictionary.ContainsKey(key))
					{
						int cellValue = base.SubsystemTerrain.Terrain.GetCellValue(key.X, key.Y, key.Z);
						if (SubsystemFurnitureBlockBehavior.IsValueDisallowed(cellValue))
						{
							ComponentPlayer componentPlayer2 = componentMiner.ComponentPlayer;
							if (componentPlayer2 == null)
							{
								return;
							}
							componentPlayer2.ComponentGui.DisplaySmallMessage(LanguageControl.Get(SubsystemFurnitureBlockBehavior.fName, 1), Color.White, true, false);
							return;
						}
						else if (SubsystemFurnitureBlockBehavior.IsValueAllowed(cellValue))
						{
							if (key.X < point.X)
							{
								point.X = key.X;
							}
							if (key.Y < point.Y)
							{
								point.Y = key.Y;
							}
							if (key.Z < point.Z)
							{
								point.Z = key.Z;
							}
							if (key.X > point2.X)
							{
								point2.X = key.X;
							}
							if (key.Y > point2.Y)
							{
								point2.Y = key.Y;
							}
							if (key.Z > point2.Z)
							{
								point2.Z = key.Z;
							}
							if (MathUtils.Abs(point.X - point2.X) >= 256 || MathUtils.Abs(point.Y - point2.Y) >= 256 || MathUtils.Abs(point.Z - point2.Z) >= 256)
							{
								ComponentPlayer componentPlayer3 = componentMiner.ComponentPlayer;
								if (componentPlayer3 == null)
								{
									return;
								}
								componentPlayer3.ComponentGui.DisplaySmallMessage(LanguageControl.Get(SubsystemFurnitureBlockBehavior.fName, 2), Color.White, true, false);
								return;
							}
							else
							{
								valuesDictionary[key] = cellValue;
								val.Push(new Point3(key.X - 1, key.Y, key.Z));
								val.Push(new Point3(key.X + 1, key.Y, key.Z));
								val.Push(new Point3(key.X, key.Y - 1, key.Z));
								val.Push(new Point3(key.X, key.Y + 1, key.Z));
								val.Push(new Point3(key.X, key.Y, key.Z - 1));
								val.Push(new Point3(key.X, key.Y, key.Z + 1));
							}
						}
					}
				}
				if (valuesDictionary.Count == 0)
				{
					ComponentPlayer componentPlayer4 = componentMiner.ComponentPlayer;
					if (componentPlayer4 == null)
					{
						return;
					}
					componentPlayer4.ComponentGui.DisplaySmallMessage(LanguageControl.Get(SubsystemFurnitureBlockBehavior.fName, 0), Color.White, true, false);
					return;
				}
				else
				{
					design = new FurnitureDesign(base.SubsystemTerrain);
					Point3 point3 = point2 - point;
					int num2 = MathUtils.Max(MathUtils.Max(point3.X, point3.Y, point3.Z) + 1, 2);
					int[] array = new int[num2 * num2 * num2];
					foreach (KeyValuePair<Point3, int> item in valuesDictionary)
					{
						Point3 point4 = item.Key - point;
						array[point4.X + point4.Y * num2 + point4.Z * num2 * num2] = item.Value;
					}
					design.SetValues(num2, array);
					int steps = (start.Face > 3) ? CellFace.Vector3ToFace(direction, 3) : CellFace.OppositeFace(start.Face);
					design.Rotate(1, steps);
					Point3 location = design.Box.Location;
					Point3 point5 = new Point3(design.Resolution) - (design.Box.Location + design.Box.Size);
					Point3 delta = new Point3((point5.X - location.X) / 2, -location.Y, (point5.Z - location.Z) / 2);
					design.Shift(delta);
				}
			}
			BuildFurnitureDialog dialog = new BuildFurnitureDialog(design, furnitureDesign, delegate(bool result)
			{
				if (result)
				{
					if (CommonLib.WorkType != WorkType.Client)
					{
						this.CreateDesign(componentMiner, design, valuesDictionary, start, startValue, true);
					}
					CommonLib.Net.QueuePackage(new FurniturePackage(design, valuesDictionary, start, startValue, CommonLib.WorkType == WorkType.Client));
				}
			});
			if (componentMiner.ComponentPlayer != null)
			{
				DialogsManager.ShowDialog(componentMiner.ComponentPlayer.GuiWidget, dialog);
			}
		}

		// Token: 0x06000DC2 RID: 3522 RVA: 0x00089AAC File Offset: 0x00087CAC
		public FurnitureDesign CreateDesign(ComponentMiner componentMiner, FurnitureDesign design, Dictionary<Point3, int> valuesDictionary, CellFace start, int startValue, bool tryAdd = true)
		{
			if (tryAdd)
			{
				design = this.TryAddDesign(design);
			}
			else
			{
				this.AddDesign(design.Index, design);
			}
			if (design == null)
			{
				ComponentPlayer componentPlayer = componentMiner.ComponentPlayer;
				if (componentPlayer != null)
				{
					componentPlayer.ComponentGui.DisplaySmallMessage(LanguageControl.Get(SubsystemFurnitureBlockBehavior.fName, 3), Color.White, true, false);
				}
			}
			else
			{
				if (this.m_subsystemGameInfo.WorldSettings.GameMode != GameMode.Creative)
				{
					foreach (KeyValuePair<Point3, int> item2 in valuesDictionary)
					{
						base.SubsystemTerrain.DestroyCell(0, item2.Key.X, item2.Key.Y, item2.Key.Z, 0, true, true, componentMiner);
					}
				}
				int num3 = this.AddPickable(componentMiner.ComponentPlayer, design);
				Action <>9__0;
				for (int i = 0; i < 3; i++)
				{
					double time = Time.FrameStartTime + (double)((float)i * 0.25f);
					Action action;
					if ((action = <>9__0) == null)
					{
						action = (<>9__0 = delegate()
						{
							this.m_subsystemSoundMaterials.PlayImpactSound(startValue, new Vector3(start.Point), 1f);
						});
					}
					Time.QueueTimeDelayedExecution(time, action);
				}
				if (componentMiner.ComponentCreature.PlayerStats != null)
				{
					componentMiner.ComponentCreature.PlayerStats.FurnitureItemsMade += (long)num3;
				}
			}
			return design;
		}

		// Token: 0x06000DC3 RID: 3523 RVA: 0x00089C20 File Offset: 0x00087E20
		public int AddPickable(ComponentPlayer player, FurnitureDesign design)
		{
			ComponentMiner componentMiner = player.ComponentMiner;
			int value = Terrain.MakeBlockValue(227, 0, FurnitureBlock.SetDesignIndex(0, design.Index, design.ShadowStrengthFactor, design.IsLightEmitter));
			int num3 = MathUtils.Clamp(design.Resolution, 4, 8);
			Matrix matrix = componentMiner.ComponentCreature.ComponentBody.Matrix;
			Vector3 position = matrix.Translation + 1f * matrix.Forward + 1f * Vector3.UnitY;
			this.m_subsystemPickables.AddPickable(value, num3, position, null, null);
			componentMiner.DamageActiveTool(1);
			componentMiner.Poke(false);
			return num3;
		}

		// Token: 0x06000DC4 RID: 3524 RVA: 0x00089CE0 File Offset: 0x00087EE0
		public void SwitchToNextState(int x, int y, int z, bool playSound)
		{
			HashSet<Point3> hashSet = new HashSet<Point3>();
			List<Point3> list = new List<Point3>
			{
				new Point3(x, y, z)
			};
			int num = 0;
			while (num < list.Count && num < 4096)
			{
				Point3 item = list[num++];
				if (hashSet.Add(item))
				{
					int cellValue = base.SubsystemTerrain.Terrain.GetCellValue(item.X, item.Y, item.Z);
					if (Terrain.ExtractContents(cellValue) == 227)
					{
						int data = Terrain.ExtractData(cellValue);
						int designIndex = FurnitureBlock.GetDesignIndex(data);
						FurnitureDesign design = this.GetDesign(designIndex);
						if (design != null && design.LinkedDesign != null && design.LinkedDesign.Index >= 0 && (list.Count == 1 || design.InteractionMode == FurnitureInteractionMode.ConnectedMultistate))
						{
							int data2 = FurnitureBlock.SetDesignIndex(data, design.LinkedDesign.Index, design.LinkedDesign.ShadowStrengthFactor, design.LinkedDesign.IsLightEmitter);
							int value = Terrain.ReplaceData(cellValue, data2);
							base.SubsystemTerrain.ChangeCell(item.X, item.Y, item.Z, value, true, null);
							if (design.InteractionMode == FurnitureInteractionMode.ConnectedMultistate)
							{
								list.Add(new Point3(item.X - 1, item.Y, item.Z));
								list.Add(new Point3(item.X + 1, item.Y, item.Z));
								list.Add(new Point3(item.X, item.Y - 1, item.Z));
								list.Add(new Point3(item.X, item.Y + 1, item.Z));
								list.Add(new Point3(item.X, item.Y, item.Z - 1));
								list.Add(new Point3(item.X, item.Y, item.Z + 1));
							}
						}
					}
				}
			}
			if (playSound)
			{
				this.m_subsystemAudio.PlaySound("Audio/BlockPlaced", 1f, 0f, new Vector3((float)x, (float)y, (float)z), 2f, true);
			}
		}

		// Token: 0x06000DC5 RID: 3525 RVA: 0x00089F15 File Offset: 0x00088115
		public void GarbageCollectDesigns()
		{
			this.GarbageCollectDesigns(this.m_subsystemItemsScanner.ScanItems());
		}

		// Token: 0x06000DC6 RID: 3526 RVA: 0x00089F28 File Offset: 0x00088128
		public FurnitureSet NewFurnitureSet(string name, string importedFrom)
		{
			if (name.Length > 64)
			{
				name = name.Substring(0, 64);
			}
			int num = 0;
			while (this.FurnitureSets.FirstOrDefault((FurnitureSet fs) => fs.Name == name) != null)
			{
				num++;
				name = ((num > 0) ? (name + num.ToString(CultureInfo.InvariantCulture)) : name);
			}
			FurnitureSet furnitureSet = new FurnitureSet
			{
				Name = name,
				ImportedFrom = importedFrom
			};
			this.m_furnitureSets.Add(furnitureSet);
			return furnitureSet;
		}

		// Token: 0x06000DC7 RID: 3527 RVA: 0x00089FDC File Offset: 0x000881DC
		public void DeleteFurnitureSet(FurnitureSet furnitureSet)
		{
			foreach (FurnitureDesign furnitureSetDesign in this.GetFurnitureSetDesigns(furnitureSet))
			{
				furnitureSetDesign.FurnitureSet = null;
			}
			this.m_furnitureSets.Remove(furnitureSet);
		}

		// Token: 0x06000DC8 RID: 3528 RVA: 0x0008A038 File Offset: 0x00088238
		public void MoveFurnitureSet(FurnitureSet furnitureSet, int move)
		{
			int num = this.m_furnitureSets.IndexOf(furnitureSet);
			if (num >= 0)
			{
				this.m_furnitureSets.RemoveAt(num);
				this.m_furnitureSets.Insert(MathUtils.Clamp(num + move, 0, this.m_furnitureSets.Count), furnitureSet);
			}
		}

		// Token: 0x06000DC9 RID: 3529 RVA: 0x0008A084 File Offset: 0x00088284
		public void AddToFurnitureSet(FurnitureDesign design, FurnitureSet furnitureSet)
		{
			foreach (FurnitureDesign item in design.ListChain())
			{
				item.FurnitureSet = furnitureSet;
			}
		}

		// Token: 0x06000DCA RID: 3530 RVA: 0x0008A0D8 File Offset: 0x000882D8
		public IEnumerable<FurnitureDesign> GetFurnitureSetDesigns(FurnitureSet furnitureSet)
		{
			return from fd in this.m_furnitureDesigns
			where fd != null && fd.FurnitureSet == furnitureSet
			select fd;
		}

		// Token: 0x06000DCB RID: 3531 RVA: 0x0008A10C File Offset: 0x0008830C
		public static List<FurnitureDesign> LoadFurnitureDesigns(SubsystemTerrain subsystemTerrain, ValuesDictionary valuesDictionary)
		{
			List<FurnitureDesign> list = new List<FurnitureDesign>();
			foreach (KeyValuePair<string, object> item2 in valuesDictionary)
			{
				int index = int.Parse(item2.Key, CultureInfo.InvariantCulture);
				ValuesDictionary valuesDictionary2 = (ValuesDictionary)item2.Value;
				FurnitureDesign item3 = new FurnitureDesign(index, subsystemTerrain, valuesDictionary2);
				list.Add(item3);
			}
			using (List<FurnitureDesign>.Enumerator enumerator2 = list.GetEnumerator())
			{
				while (enumerator2.MoveNext())
				{
					FurnitureDesign design = enumerator2.Current;
					if (design.m_loadTimeLinkedDesignIndex >= 0)
					{
						design.LinkedDesign = list.FirstOrDefault((FurnitureDesign d) => d.Index == design.m_loadTimeLinkedDesignIndex);
					}
				}
			}
			return list;
		}

		// Token: 0x06000DCC RID: 3532 RVA: 0x0008A1FC File Offset: 0x000883FC
		public static void SaveFurnitureDesigns(ValuesDictionary valuesDictionary, ICollection<FurnitureDesign> designs)
		{
			foreach (FurnitureDesign design in designs)
			{
				valuesDictionary.SetValue<ValuesDictionary>(design.Index.ToString(CultureInfo.InvariantCulture), design.Save());
			}
		}

		// Token: 0x06000DCD RID: 3533 RVA: 0x0008A25C File Offset: 0x0008845C
		public override void OnBlockAdded(int value, int oldValue, int x, int y, int z)
		{
			this.AddTerrainFurniture(value);
			this.AddParticleSystems(value, x, y, z);
		}

		// Token: 0x06000DCE RID: 3534 RVA: 0x0008A271 File Offset: 0x00088471
		public override void OnBlockRemoved(int value, int newValue, int x, int y, int z)
		{
			this.RemoveTerrainFurniture(value);
			this.RemoveParticleSystems(x, y, z);
		}

		// Token: 0x06000DCF RID: 3535 RVA: 0x0008A285 File Offset: 0x00088485
		public override void OnBlockModified(int value, int oldValue, int x, int y, int z)
		{
			this.RemoveTerrainFurniture(oldValue);
			this.RemoveParticleSystems(x, y, z);
			this.AddTerrainFurniture(value);
			this.AddParticleSystems(value, x, y, z);
		}

		// Token: 0x06000DD0 RID: 3536 RVA: 0x0008A2AC File Offset: 0x000884AC
		public override void OnBlockGenerated(int value, int x, int y, int z, bool isLoaded)
		{
			if (!isLoaded)
			{
				this.AddTerrainFurniture(value);
			}
			this.AddParticleSystems(value, x, y, z);
		}

		// Token: 0x06000DD1 RID: 3537 RVA: 0x0008A2C4 File Offset: 0x000884C4
		public override void OnChunkDiscarding(TerrainChunk chunk)
		{
			List<Point3> list = new List<Point3>();
			foreach (Point3 key in this.m_particleSystemsByCell.Keys)
			{
				if (key.X >= chunk.Origin.X && key.X < chunk.Origin.X + 16 && key.Z >= chunk.Origin.Y && key.Z < chunk.Origin.Y + 16)
				{
					list.Add(key);
				}
			}
			foreach (Point3 item in list)
			{
				this.RemoveParticleSystems(item.X, item.Y, item.Z);
			}
		}

		// Token: 0x06000DD2 RID: 3538 RVA: 0x0008A3C8 File Offset: 0x000885C8
		public override bool OnInteract(TerrainRaycastResult raycastResult, ComponentMiner componentMiner)
		{
			int cellValue = base.SubsystemTerrain.Terrain.GetCellValue(raycastResult.CellFace.X, raycastResult.CellFace.Y, raycastResult.CellFace.Z);
			if (Terrain.ExtractContents(cellValue) == 227)
			{
				int designIndex = FurnitureBlock.GetDesignIndex(Terrain.ExtractData(cellValue));
				FurnitureDesign design = this.GetDesign(designIndex);
				if (design != null && (design.InteractionMode == FurnitureInteractionMode.Multistate || design.InteractionMode == FurnitureInteractionMode.ConnectedMultistate))
				{
					this.SwitchToNextState(raycastResult.CellFace.X, raycastResult.CellFace.Y, raycastResult.CellFace.Z, true);
					return true;
				}
			}
			return false;
		}

		// Token: 0x06000DD3 RID: 3539 RVA: 0x0008A468 File Offset: 0x00088668
		public override void Load(ValuesDictionary valuesDictionary)
		{
			base.Load(valuesDictionary);
			this.m_subsystemAudio = base.Project.FindSubsystem<SubsystemAudio>(true);
			this.m_subsystemSoundMaterials = base.Project.FindSubsystem<SubsystemSoundMaterials>(true);
			this.m_subsystemItemsScanner = base.Project.FindSubsystem<SubsystemItemsScanner>(true);
			this.m_subsystemGameInfo = base.Project.FindSubsystem<SubsystemGameInfo>(true);
			this.m_subsystemPickables = base.Project.FindSubsystem<SubsystemPickables>(true);
			this.m_subsystemParticles = base.Project.FindSubsystem<SubsystemParticles>(true);
			ValuesDictionary value = valuesDictionary.GetValue<ValuesDictionary>("FurnitureDesigns");
			foreach (FurnitureDesign item in SubsystemFurnitureBlockBehavior.LoadFurnitureDesigns(base.SubsystemTerrain, value))
			{
				this.m_furnitureDesigns[item.Index] = item;
			}
			foreach (object obj in from v in valuesDictionary.GetValue<ValuesDictionary>("FurnitureSets").Values
			where v is ValuesDictionary
			select v)
			{
				ValuesDictionary item2 = (ValuesDictionary)obj;
				string value2 = item2.GetValue<string>("Name");
				string value3 = item2.GetValue<string>("ImportedFrom", null);
				string value4 = item2.GetValue<string>("Indices");
				int[] array = HumanReadableConverter.ValuesListFromString<int>(';', value4);
				FurnitureSet furnitureSet = new FurnitureSet
				{
					Name = value2,
					ImportedFrom = value3
				};
				this.m_furnitureSets.Add(furnitureSet);
				int[] array2 = array;
				foreach (int num in array2)
				{
					if (num >= 0 && num < this.m_furnitureDesigns.Length && this.m_furnitureDesigns[num] != null)
					{
						this.m_furnitureDesigns[num].FurnitureSet = furnitureSet;
					}
				}
			}
			this.m_subsystemItemsScanner.ItemsScanned += this.GarbageCollectDesigns;
		}

		// Token: 0x06000DD4 RID: 3540 RVA: 0x0008A678 File Offset: 0x00088878
		public override void Save(ValuesDictionary valuesDictionary)
		{
			base.Save(valuesDictionary);
			this.GarbageCollectDesigns();
			ValuesDictionary valuesDictionary2 = new ValuesDictionary();
			valuesDictionary.SetValue<ValuesDictionary>("FurnitureDesigns", valuesDictionary2);
			SubsystemFurnitureBlockBehavior.SaveFurnitureDesigns(valuesDictionary2, (from d in this.m_furnitureDesigns
			where d != null
			select d).ToArray<FurnitureDesign>());
			ValuesDictionary valuesDictionary3 = new ValuesDictionary();
			valuesDictionary.SetValue<ValuesDictionary>("FurnitureSets", valuesDictionary3);
			int num = 0;
			foreach (FurnitureSet furnitureSet in this.FurnitureSets)
			{
				ValuesDictionary valuesDictionary4 = new ValuesDictionary();
				valuesDictionary3.SetValue<ValuesDictionary>(num.ToString(CultureInfo.InvariantCulture), valuesDictionary4);
				valuesDictionary4.SetValue<string>("Name", furnitureSet.Name);
				if (furnitureSet.ImportedFrom != null)
				{
					valuesDictionary4.SetValue<string>("ImportedFrom", furnitureSet.ImportedFrom);
				}
				string value = HumanReadableConverter.ValuesListToString<int>(';', (from d in this.GetFurnitureSetDesigns(furnitureSet)
				select d.Index).ToArray<int>());
				valuesDictionary4.SetValue<string>("Indices", value);
				num++;
			}
		}

		// Token: 0x06000DD5 RID: 3541 RVA: 0x0008A7D0 File Offset: 0x000889D0
		public void AddDesign(int index, FurnitureDesign design)
		{
			this.m_furnitureDesigns[index] = design;
			design.Index = index;
			design.m_terrainUseCount = 0;
		}

		// Token: 0x06000DD6 RID: 3542 RVA: 0x0008A7EC File Offset: 0x000889EC
		public void AddTerrainFurniture(int value)
		{
			if (Terrain.ExtractContents(value) == 227)
			{
				int designIndex = FurnitureBlock.GetDesignIndex(Terrain.ExtractData(value));
				if (designIndex < this.m_furnitureDesigns.Length)
				{
					this.m_furnitureDesigns[designIndex].m_terrainUseCount++;
				}
			}
		}

		// Token: 0x06000DD7 RID: 3543 RVA: 0x0008A834 File Offset: 0x00088A34
		public void RemoveTerrainFurniture(int value)
		{
			if (Terrain.ExtractContents(value) == 227)
			{
				int designIndex = FurnitureBlock.GetDesignIndex(Terrain.ExtractData(value));
				if (designIndex < this.m_furnitureDesigns.Length)
				{
					this.m_furnitureDesigns[designIndex].m_terrainUseCount = MathUtils.Max(this.m_furnitureDesigns[designIndex].m_terrainUseCount - 1, 0);
				}
			}
		}

		// Token: 0x06000DD8 RID: 3544 RVA: 0x0008A888 File Offset: 0x00088A88
		public void GarbageCollectDesigns(ReadOnlyList<ScannedItemData> allExistingItems)
		{
			if (CommonLib.WorkType == WorkType.Client)
			{
				return;
			}
			for (int i = 0; i < this.m_furnitureDesigns.Length; i++)
			{
				if (this.m_furnitureDesigns[i] != null)
				{
					this.m_furnitureDesigns[i].m_gcUsed = (this.m_furnitureDesigns[i].m_terrainUseCount > 0);
				}
			}
			foreach (ScannedItemData item in allExistingItems)
			{
				if (Terrain.ExtractContents(item.Value) == 227)
				{
					int designIndex = FurnitureBlock.GetDesignIndex(Terrain.ExtractData(item.Value));
					FurnitureDesign design = this.GetDesign(designIndex);
					if (design != null)
					{
						design.m_gcUsed = true;
					}
				}
			}
			for (int j = 0; j < this.m_furnitureDesigns.Length; j++)
			{
				if (this.m_furnitureDesigns[j] != null && this.m_furnitureDesigns[j].m_gcUsed)
				{
					FurnitureDesign linkedDesign = this.m_furnitureDesigns[j].LinkedDesign;
					while (linkedDesign != null && !linkedDesign.m_gcUsed)
					{
						linkedDesign.m_gcUsed = true;
						linkedDesign = linkedDesign.LinkedDesign;
					}
				}
			}
			List<int> list = new List<int>();
			for (int k = 0; k < this.m_furnitureDesigns.Length; k++)
			{
				if (this.m_furnitureDesigns[k] != null && !this.m_furnitureDesigns[k].m_gcUsed && this.m_furnitureDesigns[k].FurnitureSet == null)
				{
					FurnitureDesign item2 = this.m_furnitureDesigns[k];
					list.Add(item2.Index);
					item2.Index = -1;
					this.m_furnitureDesigns[k] = null;
				}
			}
			if (CommonLib.WorkType == WorkType.Server)
			{
				CommonLib.Net.QueuePackage(new FurniturePackage(list));
			}
		}

		// Token: 0x06000DD9 RID: 3545 RVA: 0x0008AA3C File Offset: 0x00088C3C
		public static bool IsValueAllowed(int value)
		{
			int num = Terrain.ExtractContents(value);
			if (num <= 46)
			{
				if (num <= 21)
				{
					switch (num)
					{
					case 3:
						return true;
					case 4:
						return true;
					case 5:
						return true;
					case 6:
						break;
					case 7:
						return true;
					default:
						switch (num)
						{
						case 15:
							return true;
						case 17:
							return true;
						case 18:
							return true;
						case 21:
							return true;
						}
						break;
					}
				}
				else
				{
					if (num == 26)
					{
						return true;
					}
					if (num == 31)
					{
						return true;
					}
					if (num == 46)
					{
						return true;
					}
				}
			}
			else if (num <= 92)
			{
				if (num == 47)
				{
					return true;
				}
				switch (num)
				{
				case 67:
					return true;
				case 68:
					return true;
				case 69:
				case 70:
					break;
				case 71:
					return true;
				case 72:
					return true;
				case 73:
					return true;
				default:
					if (num == 92)
					{
						return true;
					}
					break;
				}
			}
			else
			{
				if (num == 126)
				{
					return true;
				}
				if (num == 150)
				{
					return true;
				}
				if (num == 208)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06000DDA RID: 3546 RVA: 0x0008AB2C File Offset: 0x00088D2C
		public static bool IsValueDisallowed(int value)
		{
			int num = Terrain.ExtractContents(value);
			int data = Terrain.ExtractData(value);
			return (num == 18 || num == 92) && FluidBlock.GetLevel(data) != 0 && FluidBlock.GetIsTop(data);
		}

		// Token: 0x06000DDB RID: 3547 RVA: 0x0008AB64 File Offset: 0x00088D64
		public void AddParticleSystems(int value, int x, int y, int z)
		{
			if (Terrain.ExtractContents(value) != 227)
			{
				return;
			}
			int data = Terrain.ExtractData(value);
			int rotation = FurnitureBlock.GetRotation(data);
			int designIndex = FurnitureBlock.GetDesignIndex(data);
			FurnitureDesign design = this.GetDesign(designIndex);
			if (design == null)
			{
				return;
			}
			List<FireParticleSystem> list = new List<FireParticleSystem>();
			BoundingBox[] torchPoints = design.GetTorchPoints(rotation);
			if (torchPoints.Length != 0)
			{
				foreach (BoundingBox boundingBox in torchPoints)
				{
					float num = (boundingBox.Size().X + boundingBox.Size().Y + boundingBox.Size().Z) / 3f;
					float size = MathUtils.Clamp(1.5f * num, 0.1f, 1f);
					FireParticleSystem fireParticleSystem = new FireParticleSystem(new Vector3((float)x, (float)y, (float)z) + boundingBox.Center(), size, 24f);
					this.m_subsystemParticles.AddParticleSystem(fireParticleSystem);
					list.Add(fireParticleSystem);
				}
			}
			if (list.Count > 0)
			{
				this.m_particleSystemsByCell[new Point3(x, y, z)] = list;
			}
		}

		// Token: 0x06000DDC RID: 3548 RVA: 0x0008AC84 File Offset: 0x00088E84
		public void RemoveParticleSystems(int x, int y, int z)
		{
			List<FireParticleSystem> value;
			if (this.m_particleSystemsByCell.TryGetValue(new Point3(x, y, z), out value))
			{
				foreach (FireParticleSystem item in value)
				{
					item.IsStopped = true;
				}
				this.m_particleSystemsByCell.Remove(new Point3(x, y, z));
			}
		}

		// Token: 0x04000829 RID: 2089
		public const int MaxFurnitureSetNameLength = 64;

		// Token: 0x0400082A RID: 2090
		public SubsystemAudio m_subsystemAudio;

		// Token: 0x0400082B RID: 2091
		public SubsystemSoundMaterials m_subsystemSoundMaterials;

		// Token: 0x0400082C RID: 2092
		public SubsystemItemsScanner m_subsystemItemsScanner;

		// Token: 0x0400082D RID: 2093
		public SubsystemGameInfo m_subsystemGameInfo;

		// Token: 0x0400082E RID: 2094
		public SubsystemPickables m_subsystemPickables;

		// Token: 0x0400082F RID: 2095
		public SubsystemParticles m_subsystemParticles;

		// Token: 0x04000830 RID: 2096
		public static string fName = "SubsystemFurnitureBlockBehavior";

		// Token: 0x04000831 RID: 2097
		public List<FurnitureSet> m_furnitureSets = new List<FurnitureSet>();

		// Token: 0x04000832 RID: 2098
		public FurnitureDesign[] m_furnitureDesigns = new FurnitureDesign[65535];

		// Token: 0x04000833 RID: 2099
		public Dictionary<Point3, List<FireParticleSystem>> m_particleSystemsByCell = new Dictionary<Point3, List<FireParticleSystem>>();
	}
}
