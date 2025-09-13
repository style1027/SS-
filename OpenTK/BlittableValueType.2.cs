using System;

namespace OpenTK
{
	// Token: 0x02000057 RID: 87
	public static class BlittableValueType
	{
		// Token: 0x06000631 RID: 1585 RVA: 0x00016A4C File Offset: 0x00014C4C
		public static bool Check<T>(T type)
		{
			return BlittableValueType<T>.Check();
		}

		// Token: 0x06000632 RID: 1586 RVA: 0x00016A54 File Offset: 0x00014C54
		[CLSCompliant(false)]
		public static bool Check<T>(T[] type)
		{
			return BlittableValueType<T>.Check();
		}

		// Token: 0x06000633 RID: 1587 RVA: 0x00016A5C File Offset: 0x00014C5C
		[CLSCompliant(false)]
		public static bool Check<T>(T[,] type)
		{
			return BlittableValueType<T>.Check();
		}

		// Token: 0x06000634 RID: 1588 RVA: 0x00016A64 File Offset: 0x00014C64
		[CLSCompliant(false)]
		public static bool Check<T>(T[,,] type)
		{
			return BlittableValueType<T>.Check();
		}

		// Token: 0x06000635 RID: 1589 RVA: 0x00016A6C File Offset: 0x00014C6C
		[CLSCompliant(false)]
		public static bool Check<T>(T[][] type)
		{
			return BlittableValueType<T>.Check();
		}

		// Token: 0x06000636 RID: 1590 RVA: 0x00016A74 File Offset: 0x00014C74
		public static int StrideOf<T>(T type)
		{
			if (!BlittableValueType.Check<T>(type))
			{
				throw new ArgumentException("type");
			}
			return BlittableValueType<T>.Stride;
		}

		// Token: 0x06000637 RID: 1591 RVA: 0x00016A90 File Offset: 0x00014C90
		[CLSCompliant(false)]
		public static int StrideOf<T>(T[] type)
		{
			if (!BlittableValueType.Check<T>(type))
			{
				throw new ArgumentException("type");
			}
			return BlittableValueType<T>.Stride;
		}

		// Token: 0x06000638 RID: 1592 RVA: 0x00016AAC File Offset: 0x00014CAC
		[CLSCompliant(false)]
		public static int StrideOf<T>(T[,] type)
		{
			if (!BlittableValueType.Check<T>(type))
			{
				throw new ArgumentException("type");
			}
			return BlittableValueType<T>.Stride;
		}

		// Token: 0x06000639 RID: 1593 RVA: 0x00016AC8 File Offset: 0x00014CC8
		[CLSCompliant(false)]
		public static int StrideOf<T>(T[,,] type)
		{
			if (!BlittableValueType.Check<T>(type))
			{
				throw new ArgumentException("type");
			}
			return BlittableValueType<T>.Stride;
		}
	}
}
