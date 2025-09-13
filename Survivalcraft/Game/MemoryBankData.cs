using System;
using System.Collections.Generic;
using System.Text;
using Engine;

namespace Game
{
	// Token: 0x02000300 RID: 768
	public class MemoryBankData : IEditableItemData
	{
		// Token: 0x17000345 RID: 837
		// (get) Token: 0x060019EC RID: 6636 RVA: 0x000F09AA File Offset: 0x000EEBAA
		// (set) Token: 0x060019ED RID: 6637 RVA: 0x000F09B2 File Offset: 0x000EEBB2
		public byte LastOutput { get; set; }

		// Token: 0x060019EE RID: 6638 RVA: 0x000F09BB File Offset: 0x000EEBBB
		public byte Read(int address)
		{
			if (address >= 0 && address < this.Data.Count)
			{
				return this.Data.Array[address];
			}
			return 0;
		}

		// Token: 0x060019EF RID: 6639 RVA: 0x000F09E0 File Offset: 0x000EEBE0
		public void Write(int address, byte data)
		{
			if (address >= 0 && address < this.Data.Count)
			{
				this.Data.Array[address] = data;
				return;
			}
			if (address >= 0 && address < 256 && data != 0)
			{
				this.Data.Count = MathUtils.Max(this.Data.Count, address + 1);
				this.Data.Array[address] = data;
			}
		}

		// Token: 0x060019F0 RID: 6640 RVA: 0x000F0A49 File Offset: 0x000EEC49
		public IEditableItemData Copy()
		{
			return new MemoryBankData
			{
				Data = new DynamicArray<byte>(this.Data),
				LastOutput = this.LastOutput
			};
		}

		// Token: 0x060019F1 RID: 6641 RVA: 0x000F0A70 File Offset: 0x000EEC70
		public void LoadString(string data)
		{
			string[] array = data.Split(new char[]
			{
				';'
			}, StringSplitOptions.RemoveEmptyEntries);
			if (array.Length >= 1)
			{
				string text = array[0];
				text = text.TrimEnd(new char[]
				{
					'0'
				});
				this.Data.Clear();
				for (int i = 0; i < MathUtils.Min(text.Length, 256); i++)
				{
					int num = MemoryBankData.m_hexChars.IndexOf(char.ToUpperInvariant(text[i]));
					if (num < 0)
					{
						num = 0;
					}
					this.Data.Add((byte)num);
				}
			}
			if (array.Length >= 2)
			{
				string text2 = array[1];
				int num2 = MemoryBankData.m_hexChars.IndexOf(char.ToUpperInvariant(text2[0]));
				if (num2 < 0)
				{
					num2 = 0;
				}
				this.LastOutput = (byte)num2;
			}
		}

		// Token: 0x060019F2 RID: 6642 RVA: 0x000F0B31 File Offset: 0x000EED31
		public string SaveString()
		{
			return this.SaveString(true);
		}

		// Token: 0x060019F3 RID: 6643 RVA: 0x000F0B3C File Offset: 0x000EED3C
		public string SaveString(bool saveLastOutput)
		{
			StringBuilder stringBuilder = new StringBuilder();
			int num = 0;
			for (int i = 0; i < this.Data.Count; i++)
			{
				if (this.Data.Array[i] != 0)
				{
					num = i + 1;
				}
			}
			for (int j = 0; j < num; j++)
			{
				int index = MathUtils.Clamp((int)this.Data.Array[j], 0, 15);
				stringBuilder.Append(MemoryBankData.m_hexChars[index]);
			}
			if (saveLastOutput)
			{
				stringBuilder.Append(';');
				stringBuilder.Append(MemoryBankData.m_hexChars[MathUtils.Clamp((int)this.LastOutput, 0, 15)]);
			}
			return stringBuilder.ToString();
		}

		// Token: 0x0400118A RID: 4490
		public static List<char> m_hexChars = new List<char>
		{
			'0',
			'1',
			'2',
			'3',
			'4',
			'5',
			'6',
			'7',
			'8',
			'9',
			'A',
			'B',
			'C',
			'D',
			'E',
			'F'
		};

		// Token: 0x0400118B RID: 4491
		public DynamicArray<byte> Data = new DynamicArray<byte>();
	}
}
