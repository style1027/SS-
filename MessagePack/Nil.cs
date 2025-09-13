using System;

namespace MessagePack
{
	// Token: 0x02000026 RID: 38
	public struct Nil : IEquatable<Nil>
	{
		// Token: 0x06000180 RID: 384 RVA: 0x000095FC File Offset: 0x000077FC
		public static bool operator ==(Nil left, Nil right)
		{
			return true;
		}

		// Token: 0x06000181 RID: 385 RVA: 0x000095FF File Offset: 0x000077FF
		public static bool operator !=(Nil left, Nil right)
		{
			return false;
		}

		// Token: 0x06000182 RID: 386 RVA: 0x00009602 File Offset: 0x00007802
		public override bool Equals(object obj)
		{
			return obj is Nil;
		}

		// Token: 0x06000183 RID: 387 RVA: 0x0000960D File Offset: 0x0000780D
		public bool Equals(Nil other)
		{
			return true;
		}

		// Token: 0x06000184 RID: 388 RVA: 0x00009610 File Offset: 0x00007810
		public override int GetHashCode()
		{
			return 0;
		}

		// Token: 0x06000185 RID: 389 RVA: 0x00009613 File Offset: 0x00007813
		public override string ToString()
		{
			return "()";
		}

		// Token: 0x040000B8 RID: 184
		public static readonly Nil Default;
	}
}
