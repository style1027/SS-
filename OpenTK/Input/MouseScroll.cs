using System;

namespace OpenTK.Input
{
	// Token: 0x02000B5D RID: 2909
	public struct MouseScroll : IEquatable<MouseScroll>
	{
		// Token: 0x170004C8 RID: 1224
		// (get) Token: 0x06005B2F RID: 23343 RVA: 0x000F6BE8 File Offset: 0x000F4DE8
		// (set) Token: 0x06005B30 RID: 23344 RVA: 0x000F6BF0 File Offset: 0x000F4DF0
		public float X { get; internal set; }

		// Token: 0x170004C9 RID: 1225
		// (get) Token: 0x06005B31 RID: 23345 RVA: 0x000F6BFC File Offset: 0x000F4DFC
		// (set) Token: 0x06005B32 RID: 23346 RVA: 0x000F6C04 File Offset: 0x000F4E04
		public float Y { get; internal set; }

		// Token: 0x06005B33 RID: 23347 RVA: 0x000F6C10 File Offset: 0x000F4E10
		public static bool operator ==(MouseScroll left, MouseScroll right)
		{
			return left.Equals(right);
		}

		// Token: 0x06005B34 RID: 23348 RVA: 0x000F6C1C File Offset: 0x000F4E1C
		public static bool operator !=(MouseScroll left, MouseScroll right)
		{
			return !left.Equals(right);
		}

		// Token: 0x06005B35 RID: 23349 RVA: 0x000F6C2C File Offset: 0x000F4E2C
		public override string ToString()
		{
			return string.Format("[X={0:0.00}, Y={1:0.00}]", this.X, this.Y);
		}

		// Token: 0x06005B36 RID: 23350 RVA: 0x000F6C50 File Offset: 0x000F4E50
		public override int GetHashCode()
		{
			return this.X.GetHashCode() ^ this.Y.GetHashCode();
		}

		// Token: 0x06005B37 RID: 23351 RVA: 0x000F6C7C File Offset: 0x000F4E7C
		public override bool Equals(object obj)
		{
			return obj is MouseScroll && this.Equals((MouseScroll)obj);
		}

		// Token: 0x06005B38 RID: 23352 RVA: 0x000F6C94 File Offset: 0x000F4E94
		public bool Equals(MouseScroll other)
		{
			return this.X == other.X && this.Y == other.Y;
		}
	}
}
