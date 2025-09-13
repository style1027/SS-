using System;
using System.Runtime.CompilerServices;

namespace MessagePack.Internal
{
	// Token: 0x0200004B RID: 75
	public static class UnsafeMemory64
	{
		// Token: 0x06000245 RID: 581 RVA: 0x0000E074 File Offset: 0x0000C274
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public unsafe static void WriteRaw8(ref MessagePackWriter writer, ReadOnlySpan<byte> src)
		{
			Span<byte> span = writer.GetSpan(src.Length);
			fixed (byte* ptr = src[0])
			{
				byte* ptr2 = ptr;
				fixed (byte* ptr3 = span[0])
				{
					*(long*)ptr3 = *(long*)ptr2;
				}
			}
			writer.Advance(src.Length);
		}

		// Token: 0x06000246 RID: 582 RVA: 0x0000E0BC File Offset: 0x0000C2BC
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public unsafe static void WriteRaw9(ref MessagePackWriter writer, ReadOnlySpan<byte> src)
		{
			Span<byte> span = writer.GetSpan(src.Length);
			checked
			{
				fixed (byte* ptr = src[0])
				{
					byte* ptr2 = ptr;
					fixed (byte* ptr3 = span[0])
					{
						byte* ptr4 = ptr3;
						*(long*)ptr4 = *(long*)ptr2;
						*(long*)(ptr4 + 1) = *(long*)(ptr2 + 1);
					}
				}
				writer.Advance(src.Length);
			}
		}

		// Token: 0x06000247 RID: 583 RVA: 0x0000E10C File Offset: 0x0000C30C
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public unsafe static void WriteRaw10(ref MessagePackWriter writer, ReadOnlySpan<byte> src)
		{
			Span<byte> span = writer.GetSpan(src.Length);
			checked
			{
				fixed (byte* ptr = src[0])
				{
					byte* ptr2 = ptr;
					fixed (byte* ptr3 = span[0])
					{
						byte* ptr4 = ptr3;
						*(long*)ptr4 = *(long*)ptr2;
						*(long*)(ptr4 + 2) = *(long*)(ptr2 + 2);
					}
				}
				writer.Advance(src.Length);
			}
		}

		// Token: 0x06000248 RID: 584 RVA: 0x0000E15C File Offset: 0x0000C35C
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public unsafe static void WriteRaw11(ref MessagePackWriter writer, ReadOnlySpan<byte> src)
		{
			Span<byte> span = writer.GetSpan(src.Length);
			checked
			{
				fixed (byte* ptr = src[0])
				{
					byte* ptr2 = ptr;
					fixed (byte* ptr3 = span[0])
					{
						byte* ptr4 = ptr3;
						*(long*)ptr4 = *(long*)ptr2;
						*(long*)(ptr4 + 3) = *(long*)(ptr2 + 3);
					}
				}
				writer.Advance(src.Length);
			}
		}

		// Token: 0x06000249 RID: 585 RVA: 0x0000E1AC File Offset: 0x0000C3AC
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public unsafe static void WriteRaw12(ref MessagePackWriter writer, ReadOnlySpan<byte> src)
		{
			Span<byte> span = writer.GetSpan(src.Length);
			checked
			{
				fixed (byte* ptr = src[0])
				{
					byte* ptr2 = ptr;
					fixed (byte* ptr3 = span[0])
					{
						byte* ptr4 = ptr3;
						*(long*)ptr4 = *(long*)ptr2;
						*(long*)(ptr4 + 4) = *(long*)(ptr2 + 4);
					}
				}
				writer.Advance(src.Length);
			}
		}

		// Token: 0x0600024A RID: 586 RVA: 0x0000E1FC File Offset: 0x0000C3FC
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public unsafe static void WriteRaw13(ref MessagePackWriter writer, ReadOnlySpan<byte> src)
		{
			Span<byte> span = writer.GetSpan(src.Length);
			checked
			{
				fixed (byte* ptr = src[0])
				{
					byte* ptr2 = ptr;
					fixed (byte* ptr3 = span[0])
					{
						byte* ptr4 = ptr3;
						*(long*)ptr4 = *(long*)ptr2;
						*(long*)(ptr4 + 5) = *(long*)(ptr2 + 5);
					}
				}
				writer.Advance(src.Length);
			}
		}

		// Token: 0x0600024B RID: 587 RVA: 0x0000E24C File Offset: 0x0000C44C
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public unsafe static void WriteRaw14(ref MessagePackWriter writer, ReadOnlySpan<byte> src)
		{
			Span<byte> span = writer.GetSpan(src.Length);
			checked
			{
				fixed (byte* ptr = src[0])
				{
					byte* ptr2 = ptr;
					fixed (byte* ptr3 = span[0])
					{
						byte* ptr4 = ptr3;
						*(long*)ptr4 = *(long*)ptr2;
						*(long*)(ptr4 + 6) = *(long*)(ptr2 + 6);
					}
				}
				writer.Advance(src.Length);
			}
		}

		// Token: 0x0600024C RID: 588 RVA: 0x0000E29C File Offset: 0x0000C49C
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public unsafe static void WriteRaw15(ref MessagePackWriter writer, ReadOnlySpan<byte> src)
		{
			Span<byte> span = writer.GetSpan(src.Length);
			checked
			{
				fixed (byte* ptr = src[0])
				{
					byte* ptr2 = ptr;
					fixed (byte* ptr3 = span[0])
					{
						byte* ptr4 = ptr3;
						*(long*)ptr4 = *(long*)ptr2;
						*(long*)(ptr4 + 7) = *(long*)(ptr2 + 7);
					}
				}
				writer.Advance(src.Length);
			}
		}

		// Token: 0x0600024D RID: 589 RVA: 0x0000E2EC File Offset: 0x0000C4EC
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public unsafe static void WriteRaw16(ref MessagePackWriter writer, ReadOnlySpan<byte> src)
		{
			Span<byte> span = writer.GetSpan(src.Length);
			checked
			{
				fixed (byte* ptr = src[0])
				{
					byte* ptr2 = ptr;
					fixed (byte* ptr3 = span[0])
					{
						byte* ptr4 = ptr3;
						*(long*)ptr4 = *(long*)ptr2;
						*(long*)(ptr4 + 8) = *(long*)(ptr2 + 8);
					}
				}
				writer.Advance(src.Length);
			}
		}

		// Token: 0x0600024E RID: 590 RVA: 0x0000E33C File Offset: 0x0000C53C
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public unsafe static void WriteRaw17(ref MessagePackWriter writer, ReadOnlySpan<byte> src)
		{
			Span<byte> span = writer.GetSpan(src.Length);
			checked
			{
				fixed (byte* ptr = src[0])
				{
					byte* ptr2 = ptr;
					fixed (byte* ptr3 = span[0])
					{
						byte* ptr4 = ptr3;
						*(long*)ptr4 = *(long*)ptr2;
						*(long*)(ptr4 + 8) = *(long*)(ptr2 + 8);
						*(long*)(ptr4 + 9) = *(long*)(ptr2 + 9);
					}
				}
				writer.Advance(src.Length);
			}
		}

		// Token: 0x0600024F RID: 591 RVA: 0x0000E398 File Offset: 0x0000C598
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public unsafe static void WriteRaw18(ref MessagePackWriter writer, ReadOnlySpan<byte> src)
		{
			Span<byte> span = writer.GetSpan(src.Length);
			checked
			{
				fixed (byte* ptr = src[0])
				{
					byte* ptr2 = ptr;
					fixed (byte* ptr3 = span[0])
					{
						byte* ptr4 = ptr3;
						*(long*)ptr4 = *(long*)ptr2;
						*(long*)(ptr4 + 8) = *(long*)(ptr2 + 8);
						*(long*)(ptr4 + 10) = *(long*)(ptr2 + 10);
					}
				}
				writer.Advance(src.Length);
			}
		}

		// Token: 0x06000250 RID: 592 RVA: 0x0000E3F4 File Offset: 0x0000C5F4
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public unsafe static void WriteRaw19(ref MessagePackWriter writer, ReadOnlySpan<byte> src)
		{
			Span<byte> span = writer.GetSpan(src.Length);
			checked
			{
				fixed (byte* ptr = src[0])
				{
					byte* ptr2 = ptr;
					fixed (byte* ptr3 = span[0])
					{
						byte* ptr4 = ptr3;
						*(long*)ptr4 = *(long*)ptr2;
						*(long*)(ptr4 + 8) = *(long*)(ptr2 + 8);
						*(long*)(ptr4 + 11) = *(long*)(ptr2 + 11);
					}
				}
				writer.Advance(src.Length);
			}
		}

		// Token: 0x06000251 RID: 593 RVA: 0x0000E450 File Offset: 0x0000C650
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public unsafe static void WriteRaw20(ref MessagePackWriter writer, ReadOnlySpan<byte> src)
		{
			Span<byte> span = writer.GetSpan(src.Length);
			checked
			{
				fixed (byte* ptr = src[0])
				{
					byte* ptr2 = ptr;
					fixed (byte* ptr3 = span[0])
					{
						byte* ptr4 = ptr3;
						*(long*)ptr4 = *(long*)ptr2;
						*(long*)(ptr4 + 8) = *(long*)(ptr2 + 8);
						*(long*)(ptr4 + 12) = *(long*)(ptr2 + 12);
					}
				}
				writer.Advance(src.Length);
			}
		}

		// Token: 0x06000252 RID: 594 RVA: 0x0000E4AC File Offset: 0x0000C6AC
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public unsafe static void WriteRaw21(ref MessagePackWriter writer, ReadOnlySpan<byte> src)
		{
			Span<byte> span = writer.GetSpan(src.Length);
			checked
			{
				fixed (byte* ptr = src[0])
				{
					byte* ptr2 = ptr;
					fixed (byte* ptr3 = span[0])
					{
						byte* ptr4 = ptr3;
						*(long*)ptr4 = *(long*)ptr2;
						*(long*)(ptr4 + 8) = *(long*)(ptr2 + 8);
						*(long*)(ptr4 + 13) = *(long*)(ptr2 + 13);
					}
				}
				writer.Advance(src.Length);
			}
		}

		// Token: 0x06000253 RID: 595 RVA: 0x0000E508 File Offset: 0x0000C708
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public unsafe static void WriteRaw22(ref MessagePackWriter writer, ReadOnlySpan<byte> src)
		{
			Span<byte> span = writer.GetSpan(src.Length);
			checked
			{
				fixed (byte* ptr = src[0])
				{
					byte* ptr2 = ptr;
					fixed (byte* ptr3 = span[0])
					{
						byte* ptr4 = ptr3;
						*(long*)ptr4 = *(long*)ptr2;
						*(long*)(ptr4 + 8) = *(long*)(ptr2 + 8);
						*(long*)(ptr4 + 14) = *(long*)(ptr2 + 14);
					}
				}
				writer.Advance(src.Length);
			}
		}

		// Token: 0x06000254 RID: 596 RVA: 0x0000E564 File Offset: 0x0000C764
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public unsafe static void WriteRaw23(ref MessagePackWriter writer, ReadOnlySpan<byte> src)
		{
			Span<byte> span = writer.GetSpan(src.Length);
			checked
			{
				fixed (byte* ptr = src[0])
				{
					byte* ptr2 = ptr;
					fixed (byte* ptr3 = span[0])
					{
						byte* ptr4 = ptr3;
						*(long*)ptr4 = *(long*)ptr2;
						*(long*)(ptr4 + 8) = *(long*)(ptr2 + 8);
						*(long*)(ptr4 + 15) = *(long*)(ptr2 + 15);
					}
				}
				writer.Advance(src.Length);
			}
		}

		// Token: 0x06000255 RID: 597 RVA: 0x0000E5C0 File Offset: 0x0000C7C0
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public unsafe static void WriteRaw24(ref MessagePackWriter writer, ReadOnlySpan<byte> src)
		{
			Span<byte> span = writer.GetSpan(src.Length);
			checked
			{
				fixed (byte* ptr = src[0])
				{
					byte* ptr2 = ptr;
					fixed (byte* ptr3 = span[0])
					{
						byte* ptr4 = ptr3;
						*(long*)ptr4 = *(long*)ptr2;
						*(long*)(ptr4 + 8) = *(long*)(ptr2 + 8);
						*(long*)(ptr4 + 16) = *(long*)(ptr2 + 16);
					}
				}
				writer.Advance(src.Length);
			}
		}

		// Token: 0x06000256 RID: 598 RVA: 0x0000E61C File Offset: 0x0000C81C
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public unsafe static void WriteRaw25(ref MessagePackWriter writer, ReadOnlySpan<byte> src)
		{
			Span<byte> span = writer.GetSpan(src.Length);
			checked
			{
				fixed (byte* ptr = src[0])
				{
					byte* ptr2 = ptr;
					fixed (byte* ptr3 = span[0])
					{
						byte* ptr4 = ptr3;
						*(long*)ptr4 = *(long*)ptr2;
						*(long*)(ptr4 + 8) = *(long*)(ptr2 + 8);
						*(long*)(ptr4 + 16) = *(long*)(ptr2 + 16);
						*(long*)(ptr4 + 17) = *(long*)(ptr2 + 17);
					}
				}
				writer.Advance(src.Length);
			}
		}

		// Token: 0x06000257 RID: 599 RVA: 0x0000E680 File Offset: 0x0000C880
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public unsafe static void WriteRaw26(ref MessagePackWriter writer, ReadOnlySpan<byte> src)
		{
			Span<byte> span = writer.GetSpan(src.Length);
			checked
			{
				fixed (byte* ptr = src[0])
				{
					byte* ptr2 = ptr;
					fixed (byte* ptr3 = span[0])
					{
						byte* ptr4 = ptr3;
						*(long*)ptr4 = *(long*)ptr2;
						*(long*)(ptr4 + 8) = *(long*)(ptr2 + 8);
						*(long*)(ptr4 + 16) = *(long*)(ptr2 + 16);
						*(long*)(ptr4 + 18) = *(long*)(ptr2 + 18);
					}
				}
				writer.Advance(src.Length);
			}
		}

		// Token: 0x06000258 RID: 600 RVA: 0x0000E6E4 File Offset: 0x0000C8E4
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public unsafe static void WriteRaw27(ref MessagePackWriter writer, ReadOnlySpan<byte> src)
		{
			Span<byte> span = writer.GetSpan(src.Length);
			checked
			{
				fixed (byte* ptr = src[0])
				{
					byte* ptr2 = ptr;
					fixed (byte* ptr3 = span[0])
					{
						byte* ptr4 = ptr3;
						*(long*)ptr4 = *(long*)ptr2;
						*(long*)(ptr4 + 8) = *(long*)(ptr2 + 8);
						*(long*)(ptr4 + 16) = *(long*)(ptr2 + 16);
						*(long*)(ptr4 + 19) = *(long*)(ptr2 + 19);
					}
				}
				writer.Advance(src.Length);
			}
		}

		// Token: 0x06000259 RID: 601 RVA: 0x0000E748 File Offset: 0x0000C948
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public unsafe static void WriteRaw28(ref MessagePackWriter writer, ReadOnlySpan<byte> src)
		{
			Span<byte> span = writer.GetSpan(src.Length);
			checked
			{
				fixed (byte* ptr = src[0])
				{
					byte* ptr2 = ptr;
					fixed (byte* ptr3 = span[0])
					{
						byte* ptr4 = ptr3;
						*(long*)ptr4 = *(long*)ptr2;
						*(long*)(ptr4 + 8) = *(long*)(ptr2 + 8);
						*(long*)(ptr4 + 16) = *(long*)(ptr2 + 16);
						*(long*)(ptr4 + 20) = *(long*)(ptr2 + 20);
					}
				}
				writer.Advance(src.Length);
			}
		}

		// Token: 0x0600025A RID: 602 RVA: 0x0000E7AC File Offset: 0x0000C9AC
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public unsafe static void WriteRaw29(ref MessagePackWriter writer, ReadOnlySpan<byte> src)
		{
			Span<byte> span = writer.GetSpan(src.Length);
			checked
			{
				fixed (byte* ptr = src[0])
				{
					byte* ptr2 = ptr;
					fixed (byte* ptr3 = span[0])
					{
						byte* ptr4 = ptr3;
						*(long*)ptr4 = *(long*)ptr2;
						*(long*)(ptr4 + 8) = *(long*)(ptr2 + 8);
						*(long*)(ptr4 + 16) = *(long*)(ptr2 + 16);
						*(long*)(ptr4 + 21) = *(long*)(ptr2 + 21);
					}
				}
				writer.Advance(src.Length);
			}
		}

		// Token: 0x0600025B RID: 603 RVA: 0x0000E810 File Offset: 0x0000CA10
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public unsafe static void WriteRaw30(ref MessagePackWriter writer, ReadOnlySpan<byte> src)
		{
			Span<byte> span = writer.GetSpan(src.Length);
			checked
			{
				fixed (byte* ptr = src[0])
				{
					byte* ptr2 = ptr;
					fixed (byte* ptr3 = span[0])
					{
						byte* ptr4 = ptr3;
						*(long*)ptr4 = *(long*)ptr2;
						*(long*)(ptr4 + 8) = *(long*)(ptr2 + 8);
						*(long*)(ptr4 + 16) = *(long*)(ptr2 + 16);
						*(long*)(ptr4 + 22) = *(long*)(ptr2 + 22);
					}
				}
				writer.Advance(src.Length);
			}
		}

		// Token: 0x0600025C RID: 604 RVA: 0x0000E874 File Offset: 0x0000CA74
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public unsafe static void WriteRaw31(ref MessagePackWriter writer, ReadOnlySpan<byte> src)
		{
			Span<byte> span = writer.GetSpan(src.Length);
			checked
			{
				fixed (byte* ptr = src[0])
				{
					byte* ptr2 = ptr;
					fixed (byte* ptr3 = span[0])
					{
						byte* ptr4 = ptr3;
						*(long*)ptr4 = *(long*)ptr2;
						*(long*)(ptr4 + 8) = *(long*)(ptr2 + 8);
						*(long*)(ptr4 + 16) = *(long*)(ptr2 + 16);
						*(long*)(ptr4 + 23) = *(long*)(ptr2 + 23);
					}
				}
				writer.Advance(src.Length);
			}
		}

		// Token: 0x0600025D RID: 605 RVA: 0x0000E8D8 File Offset: 0x0000CAD8
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public unsafe static void WriteRaw1(ref MessagePackWriter writer, ReadOnlySpan<byte> src)
		{
			Span<byte> span = writer.GetSpan(src.Length);
			fixed (byte* ptr = src[0])
			{
				byte* ptr2 = ptr;
				fixed (byte* ptr3 = span[0])
				{
					*ptr3 = *ptr2;
				}
			}
			writer.Advance(src.Length);
		}

		// Token: 0x0600025E RID: 606 RVA: 0x0000E920 File Offset: 0x0000CB20
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public unsafe static void WriteRaw2(ref MessagePackWriter writer, ReadOnlySpan<byte> src)
		{
			Span<byte> span = writer.GetSpan(src.Length);
			fixed (byte* ptr = src[0])
			{
				byte* ptr2 = ptr;
				fixed (byte* ptr3 = span[0])
				{
					*(short*)ptr3 = *(short*)ptr2;
				}
			}
			writer.Advance(src.Length);
		}

		// Token: 0x0600025F RID: 607 RVA: 0x0000E968 File Offset: 0x0000CB68
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public unsafe static void WriteRaw3(ref MessagePackWriter writer, ReadOnlySpan<byte> src)
		{
			Span<byte> span = writer.GetSpan(src.Length);
			checked
			{
				fixed (byte* ptr = src[0])
				{
					byte* ptr2 = ptr;
					fixed (byte* ptr3 = span[0])
					{
						byte* ptr4 = ptr3;
						*ptr4 = *ptr2;
						*(short*)(ptr4 + 1) = *(short*)(ptr2 + 1);
					}
				}
				writer.Advance(src.Length);
			}
		}

		// Token: 0x06000260 RID: 608 RVA: 0x0000E9B8 File Offset: 0x0000CBB8
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public unsafe static void WriteRaw4(ref MessagePackWriter writer, ReadOnlySpan<byte> src)
		{
			Span<byte> span = writer.GetSpan(src.Length);
			fixed (byte* ptr = src[0])
			{
				byte* ptr2 = ptr;
				fixed (byte* ptr3 = span[0])
				{
					*(int*)ptr3 = *(int*)ptr2;
				}
			}
			writer.Advance(src.Length);
		}

		// Token: 0x06000261 RID: 609 RVA: 0x0000EA00 File Offset: 0x0000CC00
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public unsafe static void WriteRaw5(ref MessagePackWriter writer, ReadOnlySpan<byte> src)
		{
			Span<byte> span = writer.GetSpan(src.Length);
			checked
			{
				fixed (byte* ptr = src[0])
				{
					byte* ptr2 = ptr;
					fixed (byte* ptr3 = span[0])
					{
						byte* ptr4 = ptr3;
						*(int*)ptr4 = *(int*)ptr2;
						*(int*)(ptr4 + 1) = *(int*)(ptr2 + 1);
					}
				}
				writer.Advance(src.Length);
			}
		}

		// Token: 0x06000262 RID: 610 RVA: 0x0000EA50 File Offset: 0x0000CC50
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public unsafe static void WriteRaw6(ref MessagePackWriter writer, ReadOnlySpan<byte> src)
		{
			Span<byte> span = writer.GetSpan(src.Length);
			checked
			{
				fixed (byte* ptr = src[0])
				{
					byte* ptr2 = ptr;
					fixed (byte* ptr3 = span[0])
					{
						byte* ptr4 = ptr3;
						*(int*)ptr4 = *(int*)ptr2;
						*(int*)(ptr4 + 2) = *(int*)(ptr2 + 2);
					}
				}
				writer.Advance(src.Length);
			}
		}

		// Token: 0x06000263 RID: 611 RVA: 0x0000EAA0 File Offset: 0x0000CCA0
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public unsafe static void WriteRaw7(ref MessagePackWriter writer, ReadOnlySpan<byte> src)
		{
			Span<byte> span = writer.GetSpan(src.Length);
			checked
			{
				fixed (byte* ptr = src[0])
				{
					byte* ptr2 = ptr;
					fixed (byte* ptr3 = span[0])
					{
						byte* ptr4 = ptr3;
						*(int*)ptr4 = *(int*)ptr2;
						*(int*)(ptr4 + 3) = *(int*)(ptr2 + 3);
					}
				}
				writer.Advance(src.Length);
			}
		}
	}
}
