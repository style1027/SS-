using System;
using System.Collections.Generic;
using System.Text;
using Engine;

namespace Game
{
	// Token: 0x0200037E RID: 894
	public class TruthTableData : IEditableItemData
	{
		// Token: 0x06001DFE RID: 7678 RVA: 0x001139EC File Offset: 0x00111BEC
		public IEditableItemData Copy()
		{
			return new TruthTableData
			{
				Data = (byte[])this.Data.Clone()
			};
		}

		// Token: 0x06001DFF RID: 7679 RVA: 0x00113A0C File Offset: 0x00111C0C
		public void LoadString(string data)
		{
			for (int i = 0; i < 16; i++)
			{
				int num = (i < data.Length) ? TruthTableData.m_hexChars.IndexOf(char.ToUpperInvariant(data[i])) : 0;
				if (num < 0)
				{
					num = 0;
				}
				this.Data[i] = (byte)num;
			}
		}

		// Token: 0x06001E00 RID: 7680 RVA: 0x00113A5C File Offset: 0x00111C5C
		public void LoadBinaryString(string data)
		{
			for (int i = 0; i < 16; i++)
			{
				this.Data[i] = ((i < data.Length && data[i] != '0') ? 15 : 0);
			}
		}

		// Token: 0x06001E01 RID: 7681 RVA: 0x00113A98 File Offset: 0x00111C98
		public string SaveString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			for (int i = 0; i < this.Data.Length; i++)
			{
				int index = MathUtils.Clamp((int)this.Data[i], 0, 15);
				stringBuilder.Append(TruthTableData.m_hexChars[index]);
			}
			return stringBuilder.ToString().TrimEnd(new char[]
			{
				'0'
			});
		}

		// Token: 0x06001E02 RID: 7682 RVA: 0x00113AF8 File Offset: 0x00111CF8
		public string SaveBinaryString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			for (int i = 0; i < this.Data.Length; i++)
			{
				stringBuilder.Append((this.Data[i] != 0) ? '1' : '0');
			}
			return stringBuilder.ToString().TrimEnd(new char[]
			{
				'0'
			});
		}

		// Token: 0x0400154F RID: 5455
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

		// Token: 0x04001550 RID: 5456
		public byte[] Data = new byte[16];
	}
}
