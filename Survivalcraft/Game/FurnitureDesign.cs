using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using Engine;
using TemplatesDatabase;

namespace Game
{
	// Token: 0x020002D0 RID: 720
	public class FurnitureDesign
	{
		// Token: 0x17000318 RID: 792
		// (get) Token: 0x060018D6 RID: 6358 RVA: 0x000E7872 File Offset: 0x000E5A72
		public int Resolution
		{
			get
			{
				return this.m_resolution;
			}
		}

		// Token: 0x17000319 RID: 793
		// (get) Token: 0x060018D7 RID: 6359 RVA: 0x000E787C File Offset: 0x000E5A7C
		public int Hash
		{
			get
			{
				if (this.m_hash == null)
				{
					this.m_hash = new int?((int)(this.m_resolution + ((int)this.m_interactionMode << 4)));
					for (int i = 0; i < this.m_values.Length; i++)
					{
						this.m_hash += this.m_values[i] * (1 + 113 * i);
					}
				}
				return this.m_hash.Value;
			}
		}

		// Token: 0x1700031A RID: 794
		// (get) Token: 0x060018D8 RID: 6360 RVA: 0x000E7910 File Offset: 0x000E5B10
		public Box Box
		{
			get
			{
				if (this.m_box == null)
				{
					this.m_box = new Box?(this.CalculateBox(new Box(0, 0, 0, this.Resolution, this.Resolution, this.Resolution), this.CreatePrecedingEmptySpacesArray()));
				}
				return this.m_box.Value;
			}
		}

		// Token: 0x1700031B RID: 795
		// (get) Token: 0x060018D9 RID: 6361 RVA: 0x000E7966 File Offset: 0x000E5B66
		public int ShadowStrengthFactor
		{
			get
			{
				if (this.m_shadowStrengthFactor == null)
				{
					this.CalculateShadowStrengthFactor();
				}
				return this.m_shadowStrengthFactor.Value;
			}
		}

		// Token: 0x1700031C RID: 796
		// (get) Token: 0x060018DA RID: 6362 RVA: 0x000E7986 File Offset: 0x000E5B86
		public bool IsLightEmitter
		{
			get
			{
				return this.GetTorchPoints(0).Length != 0;
			}
		}

		// Token: 0x1700031D RID: 797
		// (get) Token: 0x060018DB RID: 6363 RVA: 0x000E7993 File Offset: 0x000E5B93
		public int MainValue
		{
			get
			{
				if (this.m_mainValue == 0)
				{
					this.CalculateMainValue();
				}
				return this.m_mainValue;
			}
		}

		// Token: 0x1700031E RID: 798
		// (get) Token: 0x060018DC RID: 6364 RVA: 0x000E79A9 File Offset: 0x000E5BA9
		public int MountingFacesMask
		{
			get
			{
				if (this.m_mountingFacesMask < 0)
				{
					this.CalculateFacesMasks();
				}
				return this.m_mountingFacesMask;
			}
		}

		// Token: 0x1700031F RID: 799
		// (get) Token: 0x060018DD RID: 6365 RVA: 0x000E79C0 File Offset: 0x000E5BC0
		public int TransparentFacesMask
		{
			get
			{
				if (this.m_transparentFacesMask < 0)
				{
					this.CalculateFacesMasks();
				}
				return this.m_transparentFacesMask;
			}
		}

		// Token: 0x17000320 RID: 800
		// (get) Token: 0x060018DE RID: 6366 RVA: 0x000E79D7 File Offset: 0x000E5BD7
		// (set) Token: 0x060018DF RID: 6367 RVA: 0x000E79DF File Offset: 0x000E5BDF
		public int Index
		{
			get
			{
				return this.m_index;
			}
			set
			{
				this.m_index = value;
			}
		}

		// Token: 0x17000321 RID: 801
		// (get) Token: 0x060018E0 RID: 6368 RVA: 0x000E79E8 File Offset: 0x000E5BE8
		// (set) Token: 0x060018E1 RID: 6369 RVA: 0x000E79F0 File Offset: 0x000E5BF0
		public string Name
		{
			get
			{
				return this.m_name;
			}
			set
			{
				if (value.Length > 0)
				{
					if (value[0] == ' ' || value[value.Length - 1] == ' ')
					{
						throw new InvalidOperationException(LanguageControl.Get(FurnitureDesign.fName, 1));
					}
					string text = value;
					foreach (char c in text)
					{
						if (c > '\u007f' || (!char.IsLetterOrDigit(c) && c != ' '))
						{
							throw new InvalidOperationException(LanguageControl.Get(FurnitureDesign.fName, 1));
						}
					}
					if (value.Length > 20)
					{
						value = value.Substring(0, 20);
					}
				}
				this.m_name = value;
			}
		}

		// Token: 0x17000322 RID: 802
		// (get) Token: 0x060018E2 RID: 6370 RVA: 0x000E7A93 File Offset: 0x000E5C93
		// (set) Token: 0x060018E3 RID: 6371 RVA: 0x000E7A9B File Offset: 0x000E5C9B
		public FurnitureSet FurnitureSet
		{
			get
			{
				return this.m_furnitureSet;
			}
			set
			{
				this.m_furnitureSet = value;
			}
		}

		// Token: 0x17000323 RID: 803
		// (get) Token: 0x060018E4 RID: 6372 RVA: 0x000E7AA4 File Offset: 0x000E5CA4
		// (set) Token: 0x060018E5 RID: 6373 RVA: 0x000E7AAC File Offset: 0x000E5CAC
		public FurnitureDesign LinkedDesign
		{
			get
			{
				return this.m_linkedDesign;
			}
			set
			{
				if (value != this.m_linkedDesign)
				{
					this.m_linkedDesign = value;
					this.m_hash = null;
				}
			}
		}

		// Token: 0x17000324 RID: 804
		// (get) Token: 0x060018E6 RID: 6374 RVA: 0x000E7ACA File Offset: 0x000E5CCA
		// (set) Token: 0x060018E7 RID: 6375 RVA: 0x000E7AD2 File Offset: 0x000E5CD2
		public FurnitureInteractionMode InteractionMode
		{
			get
			{
				return this.m_interactionMode;
			}
			set
			{
				if (value != this.m_interactionMode)
				{
					this.m_interactionMode = value;
					this.m_hash = null;
				}
			}
		}

		// Token: 0x17000325 RID: 805
		// (get) Token: 0x060018E8 RID: 6376 RVA: 0x000E7AF0 File Offset: 0x000E5CF0
		public FurnitureGeometry Geometry
		{
			get
			{
				if (this.m_geometry == null)
				{
					this.CreateGeometry();
				}
				return this.m_geometry;
			}
		}

		// Token: 0x060018E9 RID: 6377 RVA: 0x000E7B06 File Offset: 0x000E5D06
		public FurnitureDesign(SubsystemTerrain subsystemTerrain)
		{
			this.m_subsystemTerrain = subsystemTerrain;
		}

		// Token: 0x060018EA RID: 6378 RVA: 0x000E7B3C File Offset: 0x000E5D3C
		public FurnitureDesign(int index, SubsystemTerrain subsystemTerrain, ValuesDictionary valuesDictionary)
		{
			this.m_subsystemTerrain = subsystemTerrain;
			this.m_index = index;
			this.Name = valuesDictionary.GetValue<string>("Name", string.Empty);
			this.m_terrainUseCount = valuesDictionary.GetValue<int>("TerrainUseCount");
			int value = valuesDictionary.GetValue<int>("Resolution");
			this.InteractionMode = valuesDictionary.GetValue<FurnitureInteractionMode>("InteractionMode");
			this.m_loadTimeLinkedDesignIndex = valuesDictionary.GetValue<int>("LinkedDesign", -1);
			string value2 = valuesDictionary.GetValue<string>("Values");
			int num = 0;
			int[] array = new int[value * value * value];
			string[] array2 = value2.Split(new char[]
			{
				','
			}, StringSplitOptions.RemoveEmptyEntries);
			for (int i = 0; i < array2.Length; i++)
			{
				string[] array3 = array2[i].Split(new char[]
				{
					'*'
				}, StringSplitOptions.None);
				if (array3.Length != 2)
				{
					throw new InvalidOperationException(LanguageControl.Get(FurnitureDesign.fName, 2));
				}
				int num2 = int.Parse(array3[0], CultureInfo.InvariantCulture);
				int num3 = int.Parse(array3[1], CultureInfo.InvariantCulture);
				int num4 = 0;
				while (num4 < num2)
				{
					array[num] = num3;
					num4++;
					num++;
				}
			}
			this.SetValues(value, array);
		}

		// Token: 0x060018EB RID: 6379 RVA: 0x000E7C8C File Offset: 0x000E5E8C
		public int GetValue(int index)
		{
			return this.m_values[index];
		}

		// Token: 0x060018EC RID: 6380 RVA: 0x000E7C98 File Offset: 0x000E5E98
		public void SetValues(int resolution, int[] values)
		{
			if (resolution < 2 || resolution > 256)
			{
				throw new ArgumentException(LanguageControl.Get(FurnitureDesign.fName, 3));
			}
			if (values.Length != resolution * resolution * resolution)
			{
				throw new ArgumentException(LanguageControl.Get(FurnitureDesign.fName, 4));
			}
			this.m_resolution = resolution;
			if (this.m_values == null || this.m_values.Length != resolution * resolution * resolution)
			{
				this.m_values = new int[resolution * resolution * resolution];
			}
			values.CopyTo(this.m_values, 0);
			this.m_hash = null;
			this.m_geometry = null;
			this.m_box = null;
			this.m_collisionBoxesByRotation = null;
			this.m_interactionBoxesByRotation = null;
			this.m_torchPointsByRotation = null;
			this.m_mainValue = 0;
			this.m_mountingFacesMask = -1;
			this.m_transparentFacesMask = -1;
		}

		// Token: 0x060018ED RID: 6381 RVA: 0x000E7D64 File Offset: 0x000E5F64
		public string GetDefaultName()
		{
			if (this.InteractionMode == FurnitureInteractionMode.Multistate)
			{
				int count = this.ListChain().Count;
				if (count > 1)
				{
					return string.Format(LanguageControl.Get(FurnitureDesign.fName, 5), count);
				}
			}
			else
			{
				if (this.InteractionMode == FurnitureInteractionMode.ElectricButton)
				{
					return LanguageControl.Get(FurnitureDesign.fName, 6);
				}
				if (this.InteractionMode == FurnitureInteractionMode.ElectricSwitch)
				{
					return LanguageControl.Get(FurnitureDesign.fName, 7);
				}
				if (this.InteractionMode == FurnitureInteractionMode.ConnectedMultistate)
				{
					int count2 = this.ListChain().Count;
					if (count2 > 1)
					{
						return string.Format(LanguageControl.Get(FurnitureDesign.fName, 8), count2);
					}
				}
			}
			return LanguageControl.Get(FurnitureDesign.fName, 9);
		}

		// Token: 0x060018EE RID: 6382 RVA: 0x000E7E07 File Offset: 0x000E6007
		public BoundingBox[] GetCollisionBoxes(int rotation)
		{
			if (this.m_collisionBoxesByRotation == null)
			{
				this.CreateCollisionAndInteractionBoxes();
			}
			return this.m_collisionBoxesByRotation[rotation];
		}

		// Token: 0x060018EF RID: 6383 RVA: 0x000E7E1F File Offset: 0x000E601F
		public BoundingBox[] GetInteractionBoxes(int rotation)
		{
			if (this.m_interactionBoxesByRotation == null)
			{
				this.CreateCollisionAndInteractionBoxes();
			}
			return this.m_interactionBoxesByRotation[rotation];
		}

		// Token: 0x060018F0 RID: 6384 RVA: 0x000E7E37 File Offset: 0x000E6037
		public BoundingBox[] GetTorchPoints(int rotation)
		{
			if (this.m_torchPointsByRotation == null)
			{
				this.CreateTorchPoints();
			}
			return this.m_torchPointsByRotation[rotation];
		}

		// Token: 0x060018F1 RID: 6385 RVA: 0x000E7E50 File Offset: 0x000E6050
		public void Paint(int? color)
		{
			int[] array = new int[this.m_values.Length];
			for (int i = 0; i < this.m_values.Length; i++)
			{
				int num = this.m_values[i];
				int num2 = Terrain.ExtractContents(num);
				IPaintableBlock paintableBlock = BlocksManager.Blocks[num2] as IPaintableBlock;
				array[i] = ((paintableBlock != null) ? paintableBlock.Paint(null, num, color) : num);
			}
			this.SetValues(this.Resolution, array);
		}

		// Token: 0x060018F2 RID: 6386 RVA: 0x000E7EC0 File Offset: 0x000E60C0
		public void Resize(int resolution)
		{
			if (resolution < 2 || resolution > 256)
			{
				throw new ArgumentException(LanguageControl.Get(FurnitureDesign.fName, 3));
			}
			if (resolution == this.m_resolution)
			{
				return;
			}
			int[] array = new int[resolution * resolution * resolution];
			for (int i = 0; i < resolution; i++)
			{
				for (int j = 0; j < resolution; j++)
				{
					for (int k = 0; k < resolution; k++)
					{
						if (k >= 0 && k < this.m_resolution && j >= 0 && j < this.m_resolution && i >= 0 && i < this.m_resolution)
						{
							array[k + j * resolution + i * resolution * resolution] = this.m_values[k + j * this.m_resolution + i * this.m_resolution * this.m_resolution];
						}
					}
				}
			}
			this.SetValues(resolution, array);
		}

		// Token: 0x060018F3 RID: 6387 RVA: 0x000E7F80 File Offset: 0x000E6180
		public void Shift(Point3 delta)
		{
			if (!(delta != Point3.Zero))
			{
				return;
			}
			int[] array = new int[this.m_resolution * this.m_resolution * this.m_resolution];
			for (int i = 0; i < this.m_resolution; i++)
			{
				for (int j = 0; j < this.m_resolution; j++)
				{
					for (int k = 0; k < this.m_resolution; k++)
					{
						int num = k + delta.X;
						int num2 = j + delta.Y;
						int num3 = i + delta.Z;
						if (num >= 0 && num < this.m_resolution && num2 >= 0 && num2 < this.m_resolution && num3 >= 0 && num3 < this.m_resolution)
						{
							array[num + num2 * this.m_resolution + num3 * this.m_resolution * this.m_resolution] = this.m_values[k + j * this.m_resolution + i * this.m_resolution * this.m_resolution];
						}
					}
				}
			}
			this.SetValues(this.m_resolution, array);
		}

		// Token: 0x060018F4 RID: 6388 RVA: 0x000E8094 File Offset: 0x000E6294
		public void Rotate(int axis, int steps)
		{
			steps %= 4;
			if (steps < 0)
			{
				steps += 4;
			}
			if (steps <= 0)
			{
				return;
			}
			int[] array = new int[this.m_resolution * this.m_resolution * this.m_resolution];
			for (int i = 0; i < this.m_resolution; i++)
			{
				for (int j = 0; j < this.m_resolution; j++)
				{
					for (int k = 0; k < this.m_resolution; k++)
					{
						Vector3 vector = FurnitureDesign.RotatePoint(new Vector3((float)k, (float)j, (float)i) - new Vector3((float)this.m_resolution / 2f - 0.5f), axis, steps) + new Vector3((float)this.m_resolution / 2f - 0.5f);
						Point3 point = new Point3((int)MathUtils.Round(vector.X), (int)MathUtils.Round(vector.Y), (int)MathUtils.Round(vector.Z));
						if (point.X >= 0 && point.X < this.m_resolution && point.Y >= 0 && point.Y < this.m_resolution && point.Z >= 0 && point.Z < this.m_resolution)
						{
							array[point.X + point.Y * this.m_resolution + point.Z * this.m_resolution * this.m_resolution] = this.m_values[k + j * this.m_resolution + i * this.m_resolution * this.m_resolution];
						}
					}
				}
			}
			this.SetValues(this.m_resolution, array);
		}

		// Token: 0x060018F5 RID: 6389 RVA: 0x000E823C File Offset: 0x000E643C
		public void Mirror(int axis)
		{
			int[] array = new int[this.m_resolution * this.m_resolution * this.m_resolution];
			for (int i = 0; i < this.m_resolution; i++)
			{
				for (int j = 0; j < this.m_resolution; j++)
				{
					for (int k = 0; k < this.m_resolution; k++)
					{
						Vector3 vector = FurnitureDesign.MirrorPoint(new Vector3((float)k, (float)j, (float)i) - new Vector3((float)this.m_resolution / 2f - 0.5f), axis) + new Vector3((float)this.m_resolution / 2f - 0.5f);
						Point3 point = new Point3((int)MathUtils.Round(vector.X), (int)MathUtils.Round(vector.Y), (int)MathUtils.Round(vector.Z));
						if (point.X >= 0 && point.X < this.m_resolution && point.Y >= 0 && point.Y < this.m_resolution && point.Z >= 0 && point.Z < this.m_resolution)
						{
							array[point.X + point.Y * this.m_resolution + point.Z * this.m_resolution * this.m_resolution] = this.m_values[k + j * this.m_resolution + i * this.m_resolution * this.m_resolution];
						}
					}
				}
			}
			this.SetValues(this.m_resolution, array);
		}

		// Token: 0x060018F6 RID: 6390 RVA: 0x000E83D0 File Offset: 0x000E65D0
		public ValuesDictionary Save()
		{
			StringBuilder stringBuilder = new StringBuilder();
			int num = this.m_values[0];
			int num2 = 1;
			for (int i = 1; i < this.m_values.Length; i++)
			{
				if (this.m_values[i] != num)
				{
					stringBuilder.Append(num2.ToString(CultureInfo.InvariantCulture));
					stringBuilder.Append('*');
					stringBuilder.Append(num.ToString(CultureInfo.InvariantCulture));
					stringBuilder.Append(',');
					num = this.m_values[i];
					num2 = 1;
				}
				else
				{
					num2++;
				}
			}
			stringBuilder.Append(num2.ToString(CultureInfo.InvariantCulture));
			stringBuilder.Append('*');
			stringBuilder.Append(num.ToString(CultureInfo.InvariantCulture));
			stringBuilder.Append(',');
			ValuesDictionary valuesDictionary = new ValuesDictionary();
			if (!string.IsNullOrEmpty(this.Name))
			{
				valuesDictionary.SetValue<string>("Name", this.Name);
			}
			valuesDictionary.SetValue<int>("TerrainUseCount", this.m_terrainUseCount);
			valuesDictionary.SetValue<int>("Resolution", this.m_resolution);
			valuesDictionary.SetValue<FurnitureInteractionMode>("InteractionMode", this.m_interactionMode);
			if (this.LinkedDesign != null)
			{
				valuesDictionary.SetValue<int>("LinkedDesign", this.LinkedDesign.Index);
			}
			valuesDictionary.SetValue<string>("Values", stringBuilder.ToString());
			return valuesDictionary;
		}

		// Token: 0x060018F7 RID: 6391 RVA: 0x000E851C File Offset: 0x000E671C
		public bool Compare(FurnitureDesign other)
		{
			if (this == other)
			{
				return true;
			}
			if (this.Resolution == other.Resolution && this.InteractionMode == other.InteractionMode && this.Hash == other.Hash && this.Name == other.Name)
			{
				for (int i = 0; i < this.m_values.Length; i++)
				{
					if (this.m_values[i] != other.m_values[i])
					{
						return false;
					}
				}
				return true;
			}
			return false;
		}

		// Token: 0x060018F8 RID: 6392 RVA: 0x000E8598 File Offset: 0x000E6798
		public bool CompareChain(FurnitureDesign other)
		{
			if (this == other)
			{
				return true;
			}
			List<FurnitureDesign> list = this.ListChain();
			List<FurnitureDesign> list2 = other.ListChain();
			if (list.Count != list2.Count)
			{
				return false;
			}
			for (int i = 0; i < list.Count; i++)
			{
				if (!list[i].Compare(list2[i]))
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x060018F9 RID: 6393 RVA: 0x000E85F4 File Offset: 0x000E67F4
		public FurnitureDesign Clone()
		{
			FurnitureDesign furnitureDesign = new FurnitureDesign(this.m_subsystemTerrain);
			furnitureDesign.SetValues(this.Resolution, this.m_values);
			furnitureDesign.Name = this.Name;
			furnitureDesign.LinkedDesign = this.LinkedDesign;
			furnitureDesign.InteractionMode = this.InteractionMode;
			return furnitureDesign;
		}

		// Token: 0x060018FA RID: 6394 RVA: 0x000E8644 File Offset: 0x000E6844
		public List<FurnitureDesign> CloneChain()
		{
			List<FurnitureDesign> list = this.ListChain();
			List<FurnitureDesign> list2 = new List<FurnitureDesign>(list.Count);
			for (int i = 0; i < list.Count; i++)
			{
				list2.Add(list[i].Clone());
			}
			for (int j = 0; j < list2.Count - 1; j++)
			{
				list2[j].LinkedDesign = list2[j + 1];
			}
			int num = list.IndexOf(list[list.Count - 1].LinkedDesign);
			if (num >= 0)
			{
				list2[list2.Count - 1].LinkedDesign = list2[num];
			}
			return list2;
		}

		// Token: 0x060018FB RID: 6395 RVA: 0x000E86F0 File Offset: 0x000E68F0
		public List<FurnitureDesign> ListChain()
		{
			FurnitureDesign furnitureDesign = this;
			HashSet<FurnitureDesign> hashSet = new HashSet<FurnitureDesign>();
			List<FurnitureDesign> list = new List<FurnitureDesign>();
			do
			{
				hashSet.Add(furnitureDesign);
				list.Add(furnitureDesign);
				furnitureDesign = furnitureDesign.LinkedDesign;
			}
			while (furnitureDesign != null && !hashSet.Contains(furnitureDesign));
			return list;
		}

		// Token: 0x060018FC RID: 6396 RVA: 0x000E8730 File Offset: 0x000E6930
		public static List<List<FurnitureDesign>> ListChains(IEnumerable<FurnitureDesign> designs)
		{
			List<List<FurnitureDesign>> list = new List<List<FurnitureDesign>>();
			List<FurnitureDesign> list2 = new List<FurnitureDesign>(designs);
			while (list2.Count > 0)
			{
				List<FurnitureDesign> list3 = list2[0].ListChain();
				list.Add(list3);
				foreach (FurnitureDesign item in list3)
				{
					list2.Remove(item);
				}
			}
			return list;
		}

		// Token: 0x060018FD RID: 6397 RVA: 0x000E87B0 File Offset: 0x000E69B0
		public byte[] CreatePrecedingEmptySpacesArray()
		{
			byte[] array = new byte[this.m_values.Length];
			int num = 0;
			for (int i = 0; i < this.Resolution; i++)
			{
				for (int j = 0; j < this.Resolution; j++)
				{
					int num2 = 0;
					int num3 = 0;
					while (num3 < this.Resolution)
					{
						num2 = ((this.m_values[num] == 0) ? (num2 + 1) : 0);
						array[num] = (byte)num2;
						num3++;
						num++;
					}
				}
			}
			return array;
		}

		// Token: 0x060018FE RID: 6398 RVA: 0x000E8828 File Offset: 0x000E6A28
		public Box CalculateBox(Box box, byte[] precedingEmptySpaces)
		{
			int num = int.MaxValue;
			int num2 = int.MaxValue;
			int num3 = int.MaxValue;
			int num4 = int.MinValue;
			int num5 = int.MinValue;
			int num6 = int.MinValue;
			for (int i = box.Near; i < box.Far; i++)
			{
				int num7 = Math.Min(num3, i);
				int num8 = Math.Max(num6, i);
				int num9 = box.Top;
				int num10 = (num9 + i * this.Resolution) * this.Resolution;
				while (num9 < box.Bottom)
				{
					int num11 = box.Right - 1 - (int)precedingEmptySpaces[num10 + box.Right - 1];
					if (num11 >= box.Left)
					{
						num4 = Math.Max(num4, num11);
						num2 = Math.Min(num2, num9);
						num5 = Math.Max(num5, num9);
						num3 = num7;
						num6 = num8;
						int num12 = num - 1;
						for (int j = box.Left; j <= num12; j++)
						{
							if (this.m_values[num10 + j] != 0)
							{
								num = Math.Min(num, j);
								break;
							}
						}
					}
					num9++;
					num10 += this.Resolution;
				}
			}
			return new Box(num, num2, num3, num4 - num + 1, num5 - num2 + 1, num6 - num3 + 1);
		}

		// Token: 0x060018FF RID: 6399 RVA: 0x000E8968 File Offset: 0x000E6B68
		public void CalculateShadowStrengthFactor()
		{
			float[] array = new float[this.Resolution * this.Resolution];
			int num = 0;
			for (int i = 0; i < this.Resolution; i++)
			{
				for (int j = 0; j < this.Resolution; j++)
				{
					float x = (float)(j + 1) / (float)this.Resolution;
					for (int k = 0; k < this.Resolution; k++)
					{
						if (!FurnitureDesign.IsValueTransparent(this.m_values[num++]))
						{
							array[k + i * this.Resolution] = MathUtils.Max(array[k + i * this.Resolution], x);
						}
					}
				}
			}
			float num2 = 0f;
			for (int l = 0; l < this.Resolution * this.Resolution; l++)
			{
				num2 += array[l];
			}
			num2 /= (float)(this.Resolution * this.Resolution);
			float num3 = 1.5f;
			this.m_shadowStrengthFactor = new int?((int)MathUtils.Clamp(MathUtils.Round(num2 * 3f * num3), 0f, 3f));
		}

		// Token: 0x06001900 RID: 6400 RVA: 0x000E8A78 File Offset: 0x000E6C78
		public void CreateGeometry()
		{
			this.m_geometry = new FurnitureGeometry();
			for (int i = 0; i < 6; i++)
			{
				int num = CellFace.OppositeFace(i);
				Point3 point;
				Point3 point2;
				Point3 point3;
				Point3 point4;
				Point3 point5;
				switch (i)
				{
				case 0:
					point = new Point3(0, 0, 1);
					point2 = new Point3(-1, 0, 0);
					point3 = new Point3(0, -1, 0);
					point4 = new Point3(this.m_resolution, this.m_resolution, 0);
					point5 = new Point3(this.m_resolution - 1, this.m_resolution - 1, 0);
					break;
				case 1:
					point = new Point3(1, 0, 0);
					point2 = new Point3(0, 0, 1);
					point3 = new Point3(0, -1, 0);
					point4 = new Point3(0, this.m_resolution, 0);
					point5 = new Point3(0, this.m_resolution - 1, 0);
					break;
				case 2:
					point = new Point3(0, 0, -1);
					point2 = new Point3(1, 0, 0);
					point3 = new Point3(0, -1, 0);
					point4 = new Point3(0, this.m_resolution, this.m_resolution);
					point5 = new Point3(0, this.m_resolution - 1, this.m_resolution - 1);
					break;
				case 3:
					point = new Point3(-1, 0, 0);
					point2 = new Point3(0, 0, -1);
					point3 = new Point3(0, -1, 0);
					point4 = new Point3(this.m_resolution, this.m_resolution, this.m_resolution);
					point5 = new Point3(this.m_resolution - 1, this.m_resolution - 1, this.m_resolution - 1);
					break;
				case 4:
					point = new Point3(0, 1, 0);
					point2 = new Point3(-1, 0, 0);
					point3 = new Point3(0, 0, 1);
					point4 = new Point3(this.m_resolution, 0, 0);
					point5 = new Point3(this.m_resolution - 1, 0, 0);
					break;
				default:
					point = new Point3(0, -1, 0);
					point2 = new Point3(-1, 0, 0);
					point3 = new Point3(0, 0, -1);
					point4 = new Point3(this.m_resolution, this.m_resolution, this.m_resolution);
					point5 = new Point3(this.m_resolution - 1, this.m_resolution - 1, this.m_resolution - 1);
					break;
				}
				BlockMesh blockMesh = new BlockMesh();
				BlockMesh blockMesh2 = new BlockMesh();
				for (int j = 0; j < this.m_resolution; j++)
				{
					FurnitureDesign.Cell[] array = new FurnitureDesign.Cell[this.m_resolution * this.m_resolution];
					for (int k = 0; k < this.m_resolution; k++)
					{
						for (int l = 0; l < this.m_resolution; l++)
						{
							int num2 = j * point.X + k * point3.X + l * point2.X + point5.X;
							int num3 = j * point.Y + k * point3.Y + l * point2.Y + point5.Y;
							int num4 = j * point.Z + k * point3.Z + l * point2.Z + point5.Z;
							int num5 = num2 + num3 * this.m_resolution + num4 * this.m_resolution * this.m_resolution;
							int num6 = this.m_values[num5];
							FurnitureDesign.Cell cell2 = new FurnitureDesign.Cell
							{
								Value = num6
							};
							if (j > 0 && num6 != 0)
							{
								int num7 = num2 - point.X + (num3 - point.Y) * this.m_resolution + (num4 - point.Z) * this.m_resolution * this.m_resolution;
								int value = this.m_values[num7];
								if (!FurnitureDesign.IsValueTransparent(value) || Terrain.ExtractContents(num6) == Terrain.ExtractContents(value))
								{
									cell2.Value = 0;
								}
							}
							array[l + k * this.m_resolution] = cell2;
						}
					}
					for (int m = 0; m < this.m_resolution; m++)
					{
						for (int n = 0; n < this.m_resolution; n++)
						{
							int value2 = array[n + m * this.m_resolution].Value;
							if (value2 != 0)
							{
								Point2 point6 = this.FindLargestSize(array, new Point2(n, m), value2);
								if (!(point6 == Point2.Zero))
								{
									this.MarkUsed(array, new Point2(n, m), point6);
									float num8 = 0.0005f * (float)this.m_resolution;
									float num9 = (float)n - num8;
									float num10 = (float)(n + point6.X) + num8;
									float num11 = (float)m - num8;
									float num12 = (float)(m + point6.Y) + num8;
									float x = (float)(j * point.X) + num11 * (float)point3.X + num9 * (float)point2.X + (float)point4.X;
									float y = (float)(j * point.Y) + num11 * (float)point3.Y + num9 * (float)point2.Y + (float)point4.Y;
									float z = (float)(j * point.Z) + num11 * (float)point3.Z + num9 * (float)point2.Z + (float)point4.Z;
									float x2 = (float)(j * point.X) + num11 * (float)point3.X + num10 * (float)point2.X + (float)point4.X;
									float y2 = (float)(j * point.Y) + num11 * (float)point3.Y + num10 * (float)point2.Y + (float)point4.Y;
									float z2 = (float)(j * point.Z) + num11 * (float)point3.Z + num10 * (float)point2.Z + (float)point4.Z;
									float x3 = (float)(j * point.X) + num12 * (float)point3.X + num10 * (float)point2.X + (float)point4.X;
									float y3 = (float)(j * point.Y) + num12 * (float)point3.Y + num10 * (float)point2.Y + (float)point4.Y;
									float z3 = (float)(j * point.Z) + num12 * (float)point3.Z + num10 * (float)point2.Z + (float)point4.Z;
									float x4 = (float)(j * point.X) + num12 * (float)point3.X + num9 * (float)point2.X + (float)point4.X;
									float y4 = (float)(j * point.Y) + num12 * (float)point3.Y + num9 * (float)point2.Y + (float)point4.Y;
									float z4 = (float)(j * point.Z) + num12 * (float)point3.Z + num9 * (float)point2.Z + (float)point4.Z;
									BlockMesh blockMesh3 = blockMesh;
									int num13 = Terrain.ExtractContents(value2);
									Block block = BlocksManager.Blocks[num13];
									int num14 = block.GetFaceTextureSlot(i, value2);
									bool isEmissive = false;
									Color color = Color.White;
									IPaintableBlock paintableBlock = block as IPaintableBlock;
									if (paintableBlock != null)
									{
										int? paintColor = paintableBlock.GetPaintColor(value2);
										color = SubsystemPalette.GetColor(this.m_subsystemTerrain, paintColor);
									}
									else if (block is WaterBlock)
									{
										color = BlockColorsMap.WaterColorsMap.Lookup(12, 12);
										num14 = 189;
									}
									else if (block is CarpetBlock)
									{
										int color2 = CarpetBlock.GetColor(Terrain.ExtractData(value2));
										color = SubsystemPalette.GetFabricColor(this.m_subsystemTerrain, new int?(color2));
									}
									else if (block is TorchBlock || block is WickerLampBlock)
									{
										isEmissive = true;
										num14 = 31;
									}
									else if (block is GlassBlock)
									{
										blockMesh3 = blockMesh2;
									}
									ModsManager.HookAction("SetFurnitureDesignColor", delegate(ModLoader loader)
									{
										loader.SetFurnitureDesignColor(this, block, value2, ref num14, ref color);
										return false;
									});
									int num16 = num14 % 16;
									int num15 = num14 / 16;
									int count = blockMesh3.Vertices.Count;
									blockMesh3.Vertices.Count += 4;
									BlockMeshVertex[] array2 = blockMesh3.Vertices.Array;
									float x5 = (((float)n + 0.01f) / (float)this.m_resolution + (float)num16) / 16f;
									float x6 = (((float)(n + point6.X) - 0.01f) / (float)this.m_resolution + (float)num16) / 16f;
									float y5 = (((float)m + 0.01f) / (float)this.m_resolution + (float)num15) / 16f;
									float y6 = (((float)(m + point6.Y) - 0.01f) / (float)this.m_resolution + (float)num15) / 16f;
									BlockMeshVertex blockMeshVertex = array2[count] = new BlockMeshVertex
									{
										Position = new Vector3(x, y, z) / (float)this.m_resolution,
										Color = color,
										Face = (byte)num,
										TextureCoordinates = new Vector2(x5, y5),
										IsEmissive = isEmissive
									};
									blockMeshVertex = (array2[count + 1] = new BlockMeshVertex
									{
										Position = new Vector3(x2, y2, z2) / (float)this.m_resolution,
										Color = color,
										Face = (byte)num,
										TextureCoordinates = new Vector2(x6, y5),
										IsEmissive = isEmissive
									});
									blockMeshVertex = (array2[count + 2] = new BlockMeshVertex
									{
										Position = new Vector3(x3, y3, z3) / (float)this.m_resolution,
										Color = color,
										Face = (byte)num,
										TextureCoordinates = new Vector2(x6, y6),
										IsEmissive = isEmissive
									});
									blockMeshVertex = (array2[count + 3] = new BlockMeshVertex
									{
										Position = new Vector3(x4, y4, z4) / (float)this.m_resolution,
										Color = color,
										Face = (byte)num,
										TextureCoordinates = new Vector2(x5, y6),
										IsEmissive = isEmissive
									});
									int count2 = blockMesh3.Indices.Count;
									blockMesh3.Indices.Count += 6;
									ushort[] array3 = blockMesh3.Indices.Array;
									array3[count2] = (ushort)count;
									array3[count2 + 1] = (ushort)(count + 1);
									array3[count2 + 2] = (ushort)(count + 2);
									array3[count2 + 3] = (ushort)(count + 2);
									array3[count2 + 4] = (ushort)(count + 3);
									array3[count2 + 5] = (ushort)count;
								}
							}
						}
					}
				}
				if (blockMesh.Indices.Count > 0)
				{
					blockMesh.Trim();
					blockMesh.GenerateSidesData();
					this.m_geometry.SubsetOpaqueByFace[i] = blockMesh;
				}
				if (blockMesh2.Indices.Count > 0)
				{
					blockMesh2.Trim();
					blockMesh2.GenerateSidesData();
					this.m_geometry.SubsetAlphaTestByFace[i] = blockMesh2;
				}
			}
		}

		// Token: 0x06001901 RID: 6401 RVA: 0x000E95C4 File Offset: 0x000E77C4
		public void CreateCollisionAndInteractionBoxes()
		{
			FurnitureDesign.Subdivision subdivision = this.CreateBoundingBoxesHelper(this.Box, 0, this.CreatePrecedingEmptySpacesArray());
			List<BoundingBox> list = new List<BoundingBox>(subdivision.Boxes.Count);
			for (int i = 0; i < subdivision.Boxes.Count; i++)
			{
				Box box = subdivision.Boxes[i];
				Vector3 min = new Vector3((float)box.Left, (float)box.Top, (float)box.Near) / (float)this.Resolution;
				Vector3 max = new Vector3((float)box.Right, (float)box.Bottom, (float)box.Far) / (float)this.Resolution;
				list.Add(new BoundingBox(min, max));
			}
			this.m_collisionBoxesByRotation = new BoundingBox[4][];
			for (int j = 0; j < 4; j++)
			{
				Matrix k = Matrix.CreateTranslation(-0.5f, 0f, -0.5f) * Matrix.CreateRotationY((float)j * 3.1415927f / 2f) * Matrix.CreateTranslation(0.5f, 0f, 0.5f);
				this.m_collisionBoxesByRotation[j] = new BoundingBox[list.Count];
				for (int l = 0; l < list.Count; l++)
				{
					Vector3 v = Vector3.Transform(list[l].Min, k);
					Vector3 v2 = Vector3.Transform(list[l].Max, k);
					BoundingBox boundingBox = new BoundingBox(Vector3.Min(v, v2), Vector3.Max(v, v2));
					this.m_collisionBoxesByRotation[j][l] = boundingBox;
				}
			}
			List<BoundingBox> list2 = new List<BoundingBox>(list);
			for (;;)
			{
				IL_1AA:
				for (int num = 0; num < list2.Count; num++)
				{
					for (int m = 0; m < list2.Count; m++)
					{
						if (num != m)
						{
							BoundingBox b = list2[num];
							BoundingBox b2 = list2[m];
							BoundingBox item = BoundingBox.Union(b, b2);
							Vector3 vector = item.Size();
							if ((item.Volume() - b.Volume() - b2.Volume()) / MathUtils.Min(vector.X, vector.Y, vector.Z) < 0.4f)
							{
								list2.RemoveAt(num);
								list2.RemoveAt((num < m) ? (m - 1) : m);
								list2.Add(item);
								goto IL_1AA;
							}
						}
					}
				}
				break;
			}
			bool flag = false;
			for (int n = 0; n < list2.Count; n++)
			{
				Vector3 vector2 = list2[n].Size();
				flag |= (vector2.X >= 0.6f && vector2.Y >= 0.6f);
				flag |= (vector2.X >= 0.6f && vector2.Z >= 0.6f);
				flag |= (vector2.Y >= 0.6f && vector2.Z >= 0.6f);
			}
			float minSize = flag ? 0.0625f : 0.6f;
			for (int num2 = 0; num2 < list2.Count; num2++)
			{
				BoundingBox value = list2[num2];
				Vector3 min2 = value.Min;
				Vector3 max2 = value.Max;
				FurnitureDesign.EnsureMinSize(ref min2.X, ref max2.X, minSize);
				FurnitureDesign.EnsureMinSize(ref min2.Y, ref max2.Y, minSize);
				FurnitureDesign.EnsureMinSize(ref min2.Z, ref max2.Z, minSize);
				value.Min = min2;
				value.Max = max2;
				list2[num2] = value;
			}
			this.m_interactionBoxesByRotation = new BoundingBox[4][];
			for (int num3 = 0; num3 < 4; num3++)
			{
				Matrix m2 = Matrix.CreateTranslation(-0.5f, 0f, -0.5f) * Matrix.CreateRotationY((float)num3 * 3.1415927f / 2f) * Matrix.CreateTranslation(0.5f, 0f, 0.5f);
				this.m_interactionBoxesByRotation[num3] = new BoundingBox[list2.Count];
				for (int num4 = 0; num4 < list2.Count; num4++)
				{
					Vector3 v3 = Vector3.Transform(list2[num4].Min, m2);
					Vector3 v4 = Vector3.Transform(list2[num4].Max, m2);
					BoundingBox boundingBox2 = new BoundingBox(Vector3.Min(v3, v4), Vector3.Max(v3, v4));
					this.m_interactionBoxesByRotation[num3][num4] = boundingBox2;
				}
			}
		}

		// Token: 0x06001902 RID: 6402 RVA: 0x000E9A78 File Offset: 0x000E7C78
		public void CreateTorchPoints()
		{
			List<BoundingBox> list = new List<BoundingBox>();
			for (int i = 0; i < this.Resolution; i++)
			{
				for (int j = 0; j < this.Resolution; j++)
				{
					for (int k = 0; k < this.Resolution; k++)
					{
						int num = Terrain.ExtractContents(this.m_values[k + j * this.Resolution + i * this.Resolution * this.Resolution]);
						if (num == 31 || num == 17)
						{
							BoundingBox boundingBox = new BoundingBox(new Vector3((float)k, (float)j, (float)i) / (float)this.Resolution, new Vector3((float)(k + 1), (float)(j + 1), (float)(i + 1)) / (float)this.Resolution);
							int num2 = -1;
							for (int l = 0; l < list.Count; l++)
							{
								BoundingBox boundingBox2 = list[l];
								Vector3 vector = boundingBox2.Size();
								Vector3 vector2 = boundingBox2.Center() - boundingBox.Center();
								vector2.X = MathUtils.Max(MathUtils.Abs(vector2.X) - vector.X / 2f, 0f);
								vector2.Y = MathUtils.Max(MathUtils.Abs(vector2.Y) - vector.Y / 2f, 0f);
								vector2.Z = MathUtils.Max(MathUtils.Abs(vector2.Z) - vector.Z / 2f, 0f);
								if (vector2.Length() < 0.15f)
								{
									num2 = l;
									break;
								}
							}
							if (num2 >= 0)
							{
								list[num2] = BoundingBox.Union(list[num2], boundingBox);
							}
							else if (list.Count < 4)
							{
								list.Add(boundingBox);
							}
						}
					}
				}
			}
			this.m_torchPointsByRotation = new BoundingBox[4][];
			for (int m = 0; m < 4; m++)
			{
				Matrix m2 = Matrix.CreateTranslation(-0.5f, 0f, -0.5f) * Matrix.CreateRotationY((float)m * 3.1415927f / 2f) * Matrix.CreateTranslation(0.5f, 0f, 0.5f);
				this.m_torchPointsByRotation[m] = new BoundingBox[list.Count];
				for (int n = 0; n < list.Count; n++)
				{
					Vector3 v = Vector3.Transform(list[n].Min, m2);
					Vector3 v2 = Vector3.Transform(list[n].Max, m2);
					this.m_torchPointsByRotation[m][n] = new BoundingBox(Vector3.Min(v, v2), Vector3.Max(v, v2));
				}
			}
		}

		// Token: 0x06001903 RID: 6403 RVA: 0x000E9D3C File Offset: 0x000E7F3C
		public void CalculateMainValue()
		{
			Dictionary<int, int> dictionary = new Dictionary<int, int>();
			for (int i = 0; i < this.Resolution; i++)
			{
				for (int j = 0; j < this.Resolution; j++)
				{
					for (int num = this.Resolution - 1; num >= 0; num--)
					{
						int num2 = this.m_values[j + num * this.Resolution + i * this.Resolution * this.Resolution];
						if (num2 != 0)
						{
							int value;
							dictionary.TryGetValue(num2, out value);
							dictionary[num2] = value + 1;
							break;
						}
					}
				}
			}
			int num3 = 0;
			foreach (KeyValuePair<int, int> item in dictionary)
			{
				if (item.Value > num3)
				{
					this.m_mainValue = item.Key;
					num3 = item.Value;
				}
			}
		}

		// Token: 0x06001904 RID: 6404 RVA: 0x000E9E28 File Offset: 0x000E8028
		public void CalculateFacesMasks()
		{
			this.m_mountingFacesMask = 0;
			this.m_transparentFacesMask = 0;
			for (int i = 0; i < this.Resolution; i++)
			{
				for (int j = 0; j < this.Resolution; j++)
				{
					int[] values = this.m_values;
					int num = i + j * this.Resolution;
					int resolution = this.Resolution;
					int[] array = values;
					int num3 = num;
					int resolution2 = this.Resolution;
					int value = array[num3 + 0];
					int value2 = this.m_values[i + j * this.Resolution + (this.Resolution - 1) * this.Resolution * this.Resolution];
					if (FurnitureDesign.IsValueTransparent(value))
					{
						this.m_transparentFacesMask |= 4;
					}
					else
					{
						this.m_mountingFacesMask |= 4;
					}
					if (FurnitureDesign.IsValueTransparent(value2))
					{
						this.m_transparentFacesMask |= 1;
					}
					else
					{
						this.m_mountingFacesMask |= 1;
					}
				}
			}
			for (int k = 0; k < this.Resolution; k++)
			{
				for (int l = 0; l < this.Resolution; l++)
				{
					int value3 = this.m_values[k * this.Resolution + l * this.Resolution * this.Resolution];
					int value4 = this.m_values[this.Resolution - 1 + k * this.Resolution + l * this.Resolution * this.Resolution];
					if (FurnitureDesign.IsValueTransparent(value3))
					{
						this.m_transparentFacesMask |= 8;
					}
					else
					{
						this.m_mountingFacesMask |= 8;
					}
					if (FurnitureDesign.IsValueTransparent(value4))
					{
						this.m_transparentFacesMask |= 2;
					}
					else
					{
						this.m_mountingFacesMask |= 2;
					}
				}
			}
			for (int m = 0; m < this.Resolution; m++)
			{
				for (int n = 0; n < this.Resolution; n++)
				{
					int[] values2 = this.m_values;
					int num2 = m;
					int resolution3 = this.Resolution;
					int value5 = values2[num2 + n * this.Resolution * this.Resolution];
					int value6 = this.m_values[m + (this.Resolution - 1) * this.Resolution + n * this.Resolution * this.Resolution];
					if (FurnitureDesign.IsValueTransparent(value5))
					{
						this.m_transparentFacesMask |= 32;
					}
					else
					{
						this.m_mountingFacesMask |= 32;
					}
					if (FurnitureDesign.IsValueTransparent(value6))
					{
						this.m_transparentFacesMask |= 16;
					}
					else
					{
						this.m_mountingFacesMask |= 16;
					}
				}
			}
		}

		// Token: 0x06001905 RID: 6405 RVA: 0x000EA0C4 File Offset: 0x000E82C4
		public FurnitureDesign.Subdivision CreateBoundingBoxesHelper(Box box, int depth, byte[] precedingEmptySpaces)
		{
			int num = 0;
			FurnitureDesign.Subdivision result = default(FurnitureDesign.Subdivision);
			result.TotalVolume = box.Width * box.Height * box.Depth;
			result.MinVolume = result.TotalVolume;
			result.Boxes = new List<Box>
			{
				box
			};
			if (depth < 2)
			{
				for (int num2 = box.Bottom - 1; num2 >= box.Top + 1; num2--)
				{
					Box box2 = this.CalculateBox(new Box(box.Left, box.Top, box.Near, box.Width, num2 - box.Top, box.Depth), precedingEmptySpaces);
					Box box3 = this.CalculateBox(new Box(box.Left, num2, box.Near, box.Width, box.Bottom - num2, box.Depth), precedingEmptySpaces);
					FurnitureDesign.Subdivision subdivision = this.CreateBoundingBoxesHelper(box2, depth + 1, precedingEmptySpaces);
					FurnitureDesign.Subdivision subdivision2 = this.CreateBoundingBoxesHelper(box3, depth + 1, precedingEmptySpaces);
					int num3 = subdivision.Boxes.Count + subdivision2.Boxes.Count;
					int num4 = subdivision.TotalVolume + subdivision2.TotalVolume;
					int num5 = MathUtils.Min(subdivision.MinVolume, subdivision2.MinVolume);
					int num6 = (num3 > result.Boxes.Count) ? (num4 + num) : num4;
					if (num6 < result.TotalVolume || (num6 == result.TotalVolume && num5 > result.MinVolume))
					{
						result.TotalVolume = num4;
						result.MinVolume = num5;
						result.Boxes = subdivision.Boxes;
						result.Boxes.AddRange(subdivision2.Boxes);
					}
				}
				for (int i = box.Near + 1; i < box.Far; i++)
				{
					Box box4 = this.CalculateBox(new Box(box.Left, box.Top, box.Near, box.Width, box.Height, i - box.Near), precedingEmptySpaces);
					Box box5 = this.CalculateBox(new Box(box.Left, box.Top, i, box.Width, box.Height, box.Far - i), precedingEmptySpaces);
					FurnitureDesign.Subdivision subdivision3 = this.CreateBoundingBoxesHelper(box4, depth + 1, precedingEmptySpaces);
					FurnitureDesign.Subdivision subdivision4 = this.CreateBoundingBoxesHelper(box5, depth + 1, precedingEmptySpaces);
					int num7 = subdivision3.Boxes.Count + subdivision4.Boxes.Count;
					int num8 = subdivision3.TotalVolume + subdivision4.TotalVolume;
					int num9 = MathUtils.Min(subdivision3.MinVolume, subdivision4.MinVolume);
					int num10 = (num7 > result.Boxes.Count) ? (num8 + num) : num8;
					if (num10 < result.TotalVolume || (num10 == result.TotalVolume && num9 > result.MinVolume))
					{
						result.TotalVolume = num8;
						result.MinVolume = num9;
						result.Boxes = subdivision3.Boxes;
						result.Boxes.AddRange(subdivision4.Boxes);
					}
				}
				for (int j = box.Left + 1; j < box.Right; j++)
				{
					Box box6 = this.CalculateBox(new Box(box.Left, box.Top, box.Near, j - box.Left, box.Height, box.Depth), precedingEmptySpaces);
					Box box7 = this.CalculateBox(new Box(j, box.Top, box.Near, box.Right - j, box.Height, box.Depth), precedingEmptySpaces);
					FurnitureDesign.Subdivision subdivision5 = this.CreateBoundingBoxesHelper(box6, depth + 1, precedingEmptySpaces);
					FurnitureDesign.Subdivision subdivision6 = this.CreateBoundingBoxesHelper(box7, depth + 1, precedingEmptySpaces);
					int num11 = subdivision5.Boxes.Count + subdivision6.Boxes.Count;
					int num12 = subdivision5.TotalVolume + subdivision6.TotalVolume;
					int num13 = MathUtils.Min(subdivision5.MinVolume, subdivision6.MinVolume);
					int num14 = (num11 > result.Boxes.Count) ? (num12 + num) : num12;
					if (num14 < result.TotalVolume || (num14 == result.TotalVolume && num13 > result.MinVolume))
					{
						result.TotalVolume = num12;
						result.MinVolume = num13;
						result.Boxes = subdivision5.Boxes;
						result.Boxes.AddRange(subdivision6.Boxes);
					}
				}
			}
			return result;
		}

		// Token: 0x06001906 RID: 6406 RVA: 0x000EA508 File Offset: 0x000E8708
		public Point2 FindLargestSize(FurnitureDesign.Cell[] surface, Point2 start, int value)
		{
			Point2 result = Point2.Zero;
			int num = this.m_resolution;
			for (int i = start.Y; i < this.m_resolution; i++)
			{
				for (int j = start.X; j <= num; j++)
				{
					if (j == num || surface[j + i * this.m_resolution].Value != value)
					{
						num = j;
						Point2 point = new Point2(num - start.X, i - start.Y + 1);
						if (point.X * point.Y > result.X * result.Y)
						{
							result = point;
						}
					}
				}
			}
			return result;
		}

		// Token: 0x06001907 RID: 6407 RVA: 0x000EA5A4 File Offset: 0x000E87A4
		public void MarkUsed(FurnitureDesign.Cell[] surface, Point2 start, Point2 size)
		{
			for (int i = start.Y; i < start.Y + size.Y; i++)
			{
				for (int j = start.X; j < start.X + size.X; j++)
				{
					surface[j + i * this.m_resolution].Value = 0;
				}
			}
		}

		// Token: 0x06001908 RID: 6408 RVA: 0x000EA604 File Offset: 0x000E8804
		public static Vector3 RotatePoint(Vector3 p, int axis, int steps)
		{
			for (int i = 0; i < steps; i++)
			{
				if (axis != 0)
				{
					if (axis != 1)
					{
						p = new Vector3(0f - p.Y, p.X, p.Z);
					}
					else
					{
						p = new Vector3(0f - p.Z, p.Y, p.X);
					}
				}
				else
				{
					p = new Vector3(p.X, p.Z, 0f - p.Y);
				}
			}
			return p;
		}

		// Token: 0x06001909 RID: 6409 RVA: 0x000EA688 File Offset: 0x000E8888
		public static Vector3 MirrorPoint(Vector3 p, int axis)
		{
			if (axis != 0)
			{
				if (axis != 1)
				{
					p = new Vector3(0f - p.X, p.Y, p.Z);
				}
				else
				{
					p = new Vector3(0f - p.X, p.Y, p.Z);
				}
			}
			else
			{
				p = new Vector3(p.X, p.Y, 0f - p.Z);
			}
			return p;
		}

		// Token: 0x0600190A RID: 6410 RVA: 0x000EA700 File Offset: 0x000E8900
		public static void EnsureMinSize(ref float min, ref float max, float minSize)
		{
			float num = max - min;
			if (num < minSize)
			{
				float num2 = minSize - num;
				min -= num2 / 2f;
				max += num2 / 2f;
				if (min < 0f)
				{
					max -= min;
					min = 0f;
					return;
				}
				if (max > 1f)
				{
					min -= max - 1f;
					max = 1f;
				}
			}
		}

		// Token: 0x0600190B RID: 6411 RVA: 0x000EA768 File Offset: 0x000E8968
		public static bool IsValueTransparent(int value)
		{
			return value == 0 || Terrain.ExtractContents(value) == 15;
		}

		// Token: 0x040010E0 RID: 4320
		public static string fName = "FurnitureDesign";

		// Token: 0x040010E1 RID: 4321
		public const int MinResolution = 2;

		// Token: 0x040010E2 RID: 4322
		public const int maxDesign = 4096;

		// Token: 0x040010E3 RID: 4323
		public const int MaxResolution = 256;

		// Token: 0x040010E4 RID: 4324
		public const int MaxTriangles = 65536;

		// Token: 0x040010E5 RID: 4325
		public const int MaxNameLength = 100;

		// Token: 0x040010E6 RID: 4326
		public int m_index = -1;

		// Token: 0x040010E7 RID: 4327
		public string m_name = string.Empty;

		// Token: 0x040010E8 RID: 4328
		public FurnitureSet m_furnitureSet;

		// Token: 0x040010E9 RID: 4329
		public SubsystemTerrain m_subsystemTerrain;

		// Token: 0x040010EA RID: 4330
		public bool m_gcUsed;

		// Token: 0x040010EB RID: 4331
		public int m_terrainUseCount;

		// Token: 0x040010EC RID: 4332
		public int m_loadTimeLinkedDesignIndex = -1;

		// Token: 0x040010ED RID: 4333
		public int m_resolution;

		// Token: 0x040010EE RID: 4334
		public int[] m_values;

		// Token: 0x040010EF RID: 4335
		public int? m_hash;

		// Token: 0x040010F0 RID: 4336
		public FurnitureGeometry m_geometry;

		// Token: 0x040010F1 RID: 4337
		public Box? m_box;

		// Token: 0x040010F2 RID: 4338
		public int? m_shadowStrengthFactor;

		// Token: 0x040010F3 RID: 4339
		public BoundingBox[][] m_collisionBoxesByRotation;

		// Token: 0x040010F4 RID: 4340
		public BoundingBox[][] m_interactionBoxesByRotation;

		// Token: 0x040010F5 RID: 4341
		public BoundingBox[][] m_torchPointsByRotation;

		// Token: 0x040010F6 RID: 4342
		public int m_mainValue;

		// Token: 0x040010F7 RID: 4343
		public int m_mountingFacesMask = -1;

		// Token: 0x040010F8 RID: 4344
		public int m_transparentFacesMask = -1;

		// Token: 0x040010F9 RID: 4345
		public FurnitureDesign m_linkedDesign;

		// Token: 0x040010FA RID: 4346
		public FurnitureInteractionMode m_interactionMode;

		// Token: 0x0200067E RID: 1662
		public struct Cell
		{
			// Token: 0x040021C0 RID: 8640
			public int Value;
		}

		// Token: 0x0200067F RID: 1663
		public struct Subdivision
		{
			// Token: 0x040021C1 RID: 8641
			public int TotalVolume;

			// Token: 0x040021C2 RID: 8642
			public int MinVolume;

			// Token: 0x040021C3 RID: 8643
			public List<Box> Boxes;
		}
	}
}
