using System;

namespace OpenTK.Input
{
	// Token: 0x02000B0A RID: 2826
	public struct JoystickHatState : IEquatable<JoystickHatState>
	{
		// Token: 0x0600599D RID: 22941 RVA: 0x000F34B4 File Offset: 0x000F16B4
		internal JoystickHatState(HatPosition pos)
		{
			this.position = pos;
		}

		// Token: 0x1700048B RID: 1163
		// (get) Token: 0x0600599E RID: 22942 RVA: 0x000F34C0 File Offset: 0x000F16C0
		public HatPosition Position
		{
			get
			{
				return this.position;
			}
		}

		// Token: 0x1700048C RID: 1164
		// (get) Token: 0x0600599F RID: 22943 RVA: 0x000F34C8 File Offset: 0x000F16C8
		public bool IsUp
		{
			get
			{
				return this.Position == HatPosition.Up || this.Position == HatPosition.UpLeft || this.Position == HatPosition.UpRight;
			}
		}

		// Token: 0x1700048D RID: 1165
		// (get) Token: 0x060059A0 RID: 22944 RVA: 0x000F34E8 File Offset: 0x000F16E8
		public bool IsDown
		{
			get
			{
				return this.Position == HatPosition.Down || this.Position == HatPosition.DownLeft || this.Position == HatPosition.DownRight;
			}
		}

		// Token: 0x1700048E RID: 1166
		// (get) Token: 0x060059A1 RID: 22945 RVA: 0x000F3508 File Offset: 0x000F1708
		public bool IsLeft
		{
			get
			{
				return this.Position == HatPosition.Left || this.Position == HatPosition.UpLeft || this.Position == HatPosition.DownLeft;
			}
		}

		// Token: 0x1700048F RID: 1167
		// (get) Token: 0x060059A2 RID: 22946 RVA: 0x000F3528 File Offset: 0x000F1728
		public bool IsRight
		{
			get
			{
				return this.Position == HatPosition.Right || this.Position == HatPosition.UpRight || this.Position == HatPosition.DownRight;
			}
		}

		// Token: 0x060059A3 RID: 22947 RVA: 0x000F3548 File Offset: 0x000F1748
		public override string ToString()
		{
			return string.Format("{{{0}{1}{2}{3}}}", new object[]
			{
				this.IsUp ? "U" : string.Empty,
				this.IsLeft ? "L" : string.Empty,
				this.IsDown ? "D" : string.Empty,
				this.IsRight ? "R" : string.Empty
			});
		}

		// Token: 0x060059A4 RID: 22948 RVA: 0x000F35C4 File Offset: 0x000F17C4
		public override int GetHashCode()
		{
			return this.Position.GetHashCode();
		}

		// Token: 0x060059A5 RID: 22949 RVA: 0x000F35D8 File Offset: 0x000F17D8
		public override bool Equals(object obj)
		{
			return obj is JoystickHatState && this.Equals((JoystickHatState)obj);
		}

		// Token: 0x060059A6 RID: 22950 RVA: 0x000F35F0 File Offset: 0x000F17F0
		public bool Equals(JoystickHatState other)
		{
			return this.Position == other.Position;
		}

		// Token: 0x0400B4DC RID: 46300
		private HatPosition position;
	}
}
