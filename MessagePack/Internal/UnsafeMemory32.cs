using System;
using System.Runtime.CompilerServices;

namespace MessagePack.Internal
{
	// Token: 0x0200004A RID: 74
	public static class UnsafeMemory32
	{
		// Token: 0x06000226 RID: 550 RVA: 0x0000D3E8 File Offset: 0x0000B5E8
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

		// Token: 0x06000227 RID: 551 RVA: 0x0000D430 File Offset: 0x0000B630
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

		// Token: 0x06000228 RID: 552 RVA: 0x0000D480 File Offset: 0x0000B680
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

		// Token: 0x06000229 RID: 553 RVA: 0x0000D4D0 File Offset: 0x0000B6D0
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

		// Token: 0x0600022A RID: 554 RVA: 0x0000D520 File Offset: 0x0000B720
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public unsafe static void WriteRaw8(ref MessagePackWriter writer, ReadOnlySpan<byte> src)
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
						*(int*)(ptr4 + 4) = *(int*)(ptr2 + 4);
					}
				}
				writer.Advance(src.Length);
			}
		}

		// Token: 0x0600022B RID: 555 RVA: 0x0000D570 File Offset: 0x0000B770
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
						*(int*)ptr4 = *(int*)ptr2;
						*(int*)(ptr4 + 4) = *(int*)(ptr2 + 4);
						*(int*)(ptr4 + 5) = *(int*)(ptr2 + 5);
					}
				}
				writer.Advance(src.Length);
			}
		}

		// Token: 0x0600022C RID: 556 RVA: 0x0000D5C8 File Offset: 0x0000B7C8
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
						*(int*)ptr4 = *(int*)ptr2;
						*(int*)(ptr4 + 4) = *(int*)(ptr2 + 4);
						*(int*)(ptr4 + 6) = *(int*)(ptr2 + 6);
					}
				}
				writer.Advance(src.Length);
			}
		}

		// Token: 0x0600022D RID: 557 RVA: 0x0000D620 File Offset: 0x0000B820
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
						*(int*)ptr4 = *(int*)ptr2;
						*(int*)(ptr4 + 4) = *(int*)(ptr2 + 4);
						*(int*)(ptr4 + 7) = *(int*)(ptr2 + 7);
					}
				}
				writer.Advance(src.Length);
			}
		}

		// Token: 0x0600022E RID: 558 RVA: 0x0000D678 File Offset: 0x0000B878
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
						*(int*)ptr4 = *(int*)ptr2;
						*(int*)(ptr4 + 4) = *(int*)(ptr2 + 4);
						*(int*)(ptr4 + 8) = *(int*)(ptr2 + 8);
					}
				}
				writer.Advance(src.Length);
			}
		}

		// Token: 0x0600022F RID: 559 RVA: 0x0000D6D0 File Offset: 0x0000B8D0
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
						*(int*)ptr4 = *(int*)ptr2;
						*(int*)(ptr4 + 4) = *(int*)(ptr2 + 4);
						*(int*)(ptr4 + 8) = *(int*)(ptr2 + 8);
						*(int*)(ptr4 + 9) = *(int*)(ptr2 + 9);
					}
				}
				writer.Advance(src.Length);
			}
		}

		// Token: 0x06000230 RID: 560 RVA: 0x0000D734 File Offset: 0x0000B934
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
						*(int*)ptr4 = *(int*)ptr2;
						*(int*)(ptr4 + 4) = *(int*)(ptr2 + 4);
						*(int*)(ptr4 + 8) = *(int*)(ptr2 + 8);
						*(int*)(ptr4 + 10) = *(int*)(ptr2 + 10);
					}
				}
				writer.Advance(src.Length);
			}
		}

		// Token: 0x06000231 RID: 561 RVA: 0x0000D798 File Offset: 0x0000B998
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
						*(int*)ptr4 = *(int*)ptr2;
						*(int*)(ptr4 + 4) = *(int*)(ptr2 + 4);
						*(int*)(ptr4 + 8) = *(int*)(ptr2 + 8);
						*(int*)(ptr4 + 11) = *(int*)(ptr2 + 11);
					}
				}
				writer.Advance(src.Length);
			}
		}

		// Token: 0x06000232 RID: 562 RVA: 0x0000D7FC File Offset: 0x0000B9FC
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
						*(int*)ptr4 = *(int*)ptr2;
						*(int*)(ptr4 + 4) = *(int*)(ptr2 + 4);
						*(int*)(ptr4 + 8) = *(int*)(ptr2 + 8);
						*(int*)(ptr4 + 12) = *(int*)(ptr2 + 12);
					}
				}
				writer.Advance(src.Length);
			}
		}

		// Token: 0x06000233 RID: 563 RVA: 0x0000D860 File Offset: 0x0000BA60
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
						*(int*)ptr4 = *(int*)ptr2;
						*(int*)(ptr4 + 4) = *(int*)(ptr2 + 4);
						*(int*)(ptr4 + 8) = *(int*)(ptr2 + 8);
						*(int*)(ptr4 + 12) = *(int*)(ptr2 + 12);
						*(int*)(ptr4 + 13) = *(int*)(ptr2 + 13);
					}
				}
				writer.Advance(src.Length);
			}
		}

		// Token: 0x06000234 RID: 564 RVA: 0x0000D8CC File Offset: 0x0000BACC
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
						*(int*)ptr4 = *(int*)ptr2;
						*(int*)(ptr4 + 4) = *(int*)(ptr2 + 4);
						*(int*)(ptr4 + 8) = *(int*)(ptr2 + 8);
						*(int*)(ptr4 + 12) = *(int*)(ptr2 + 12);
						*(int*)(ptr4 + 14) = *(int*)(ptr2 + 14);
					}
				}
				writer.Advance(src.Length);
			}
		}

		// Token: 0x06000235 RID: 565 RVA: 0x0000D938 File Offset: 0x0000BB38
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
						*(int*)ptr4 = *(int*)ptr2;
						*(int*)(ptr4 + 4) = *(int*)(ptr2 + 4);
						*(int*)(ptr4 + 8) = *(int*)(ptr2 + 8);
						*(int*)(ptr4 + 12) = *(int*)(ptr2 + 12);
						*(int*)(ptr4 + 15) = *(int*)(ptr2 + 15);
					}
				}
				writer.Advance(src.Length);
			}
		}

		// Token: 0x06000236 RID: 566 RVA: 0x0000D9A4 File Offset: 0x0000BBA4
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
						*(int*)ptr4 = *(int*)ptr2;
						*(int*)(ptr4 + 4) = *(int*)(ptr2 + 4);
						*(int*)(ptr4 + 8) = *(int*)(ptr2 + 8);
						*(int*)(ptr4 + 12) = *(int*)(ptr2 + 12);
						*(int*)(ptr4 + 16) = *(int*)(ptr2 + 16);
					}
				}
				writer.Advance(src.Length);
			}
		}

		// Token: 0x06000237 RID: 567 RVA: 0x0000DA10 File Offset: 0x0000BC10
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
						*(int*)ptr4 = *(int*)ptr2;
						*(int*)(ptr4 + 4) = *(int*)(ptr2 + 4);
						*(int*)(ptr4 + 8) = *(int*)(ptr2 + 8);
						*(int*)(ptr4 + 12) = *(int*)(ptr2 + 12);
						*(int*)(ptr4 + 16) = *(int*)(ptr2 + 16);
						*(int*)(ptr4 + 17) = *(int*)(ptr2 + 17);
					}
				}
				writer.Advance(src.Length);
			}
		}

		// Token: 0x06000238 RID: 568 RVA: 0x0000DA88 File Offset: 0x0000BC88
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
						*(int*)ptr4 = *(int*)ptr2;
						*(int*)(ptr4 + 4) = *(int*)(ptr2 + 4);
						*(int*)(ptr4 + 8) = *(int*)(ptr2 + 8);
						*(int*)(ptr4 + 12) = *(int*)(ptr2 + 12);
						*(int*)(ptr4 + 16) = *(int*)(ptr2 + 16);
						*(int*)(ptr4 + 18) = *(int*)(ptr2 + 18);
					}
				}
				writer.Advance(src.Length);
			}
		}

		// Token: 0x06000239 RID: 569 RVA: 0x0000DB00 File Offset: 0x0000BD00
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
						*(int*)ptr4 = *(int*)ptr2;
						*(int*)(ptr4 + 4) = *(int*)(ptr2 + 4);
						*(int*)(ptr4 + 8) = *(int*)(ptr2 + 8);
						*(int*)(ptr4 + 12) = *(int*)(ptr2 + 12);
						*(int*)(ptr4 + 16) = *(int*)(ptr2 + 16);
						*(int*)(ptr4 + 19) = *(int*)(ptr2 + 19);
					}
				}
				writer.Advance(src.Length);
			}
		}

		// Token: 0x0600023A RID: 570 RVA: 0x0000DB78 File Offset: 0x0000BD78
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
						*(int*)ptr4 = *(int*)ptr2;
						*(int*)(ptr4 + 4) = *(int*)(ptr2 + 4);
						*(int*)(ptr4 + 8) = *(int*)(ptr2 + 8);
						*(int*)(ptr4 + 12) = *(int*)(ptr2 + 12);
						*(int*)(ptr4 + 16) = *(int*)(ptr2 + 16);
						*(int*)(ptr4 + 20) = *(int*)(ptr2 + 20);
					}
				}
				writer.Advance(src.Length);
			}
		}

		// Token: 0x0600023B RID: 571 RVA: 0x0000DBF0 File Offset: 0x0000BDF0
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
						*(int*)ptr4 = *(int*)ptr2;
						*(int*)(ptr4 + 4) = *(int*)(ptr2 + 4);
						*(int*)(ptr4 + 8) = *(int*)(ptr2 + 8);
						*(int*)(ptr4 + 12) = *(int*)(ptr2 + 12);
						*(int*)(ptr4 + 16) = *(int*)(ptr2 + 16);
						*(int*)(ptr4 + 20) = *(int*)(ptr2 + 20);
						*(int*)(ptr4 + 21) = *(int*)(ptr2 + 21);
					}
				}
				writer.Advance(src.Length);
			}
		}

		// Token: 0x0600023C RID: 572 RVA: 0x0000DC70 File Offset: 0x0000BE70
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
						*(int*)ptr4 = *(int*)ptr2;
						*(int*)(ptr4 + 4) = *(int*)(ptr2 + 4);
						*(int*)(ptr4 + 8) = *(int*)(ptr2 + 8);
						*(int*)(ptr4 + 12) = *(int*)(ptr2 + 12);
						*(int*)(ptr4 + 16) = *(int*)(ptr2 + 16);
						*(int*)(ptr4 + 20) = *(int*)(ptr2 + 20);
						*(int*)(ptr4 + 22) = *(int*)(ptr2 + 22);
					}
				}
				writer.Advance(src.Length);
			}
		}

		// Token: 0x0600023D RID: 573 RVA: 0x0000DCF0 File Offset: 0x0000BEF0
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
						*(int*)ptr4 = *(int*)ptr2;
						*(int*)(ptr4 + 4) = *(int*)(ptr2 + 4);
						*(int*)(ptr4 + 8) = *(int*)(ptr2 + 8);
						*(int*)(ptr4 + 12) = *(int*)(ptr2 + 12);
						*(int*)(ptr4 + 16) = *(int*)(ptr2 + 16);
						*(int*)(ptr4 + 20) = *(int*)(ptr2 + 20);
						*(int*)(ptr4 + 23) = *(int*)(ptr2 + 23);
					}
				}
				writer.Advance(src.Length);
			}
		}

		// Token: 0x0600023E RID: 574 RVA: 0x0000DD70 File Offset: 0x0000BF70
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
						*(int*)ptr4 = *(int*)ptr2;
						*(int*)(ptr4 + 4) = *(int*)(ptr2 + 4);
						*(int*)(ptr4 + 8) = *(int*)(ptr2 + 8);
						*(int*)(ptr4 + 12) = *(int*)(ptr2 + 12);
						*(int*)(ptr4 + 16) = *(int*)(ptr2 + 16);
						*(int*)(ptr4 + 20) = *(int*)(ptr2 + 20);
						*(int*)(ptr4 + 24) = *(int*)(ptr2 + 24);
					}
				}
				writer.Advance(src.Length);
			}
		}

		// Token: 0x0600023F RID: 575 RVA: 0x0000DDF0 File Offset: 0x0000BFF0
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
						*(int*)ptr4 = *(int*)ptr2;
						*(int*)(ptr4 + 4) = *(int*)(ptr2 + 4);
						*(int*)(ptr4 + 8) = *(int*)(ptr2 + 8);
						*(int*)(ptr4 + 12) = *(int*)(ptr2 + 12);
						*(int*)(ptr4 + 16) = *(int*)(ptr2 + 16);
						*(int*)(ptr4 + 20) = *(int*)(ptr2 + 20);
						*(int*)(ptr4 + 24) = *(int*)(ptr2 + 24);
						*(int*)(ptr4 + 25) = *(int*)(ptr2 + 25);
					}
				}
				writer.Advance(src.Length);
			}
		}

		// Token: 0x06000240 RID: 576 RVA: 0x0000DE7C File Offset: 0x0000C07C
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
						*(int*)ptr4 = *(int*)ptr2;
						*(int*)(ptr4 + 4) = *(int*)(ptr2 + 4);
						*(int*)(ptr4 + 8) = *(int*)(ptr2 + 8);
						*(int*)(ptr4 + 12) = *(int*)(ptr2 + 12);
						*(int*)(ptr4 + 16) = *(int*)(ptr2 + 16);
						*(int*)(ptr4 + 20) = *(int*)(ptr2 + 20);
						*(int*)(ptr4 + 24) = *(int*)(ptr2 + 24);
						*(int*)(ptr4 + 26) = *(int*)(ptr2 + 26);
					}
				}
				writer.Advance(src.Length);
			}
		}

		// Token: 0x06000241 RID: 577 RVA: 0x0000DF08 File Offset: 0x0000C108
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
						*(int*)ptr4 = *(int*)ptr2;
						*(int*)(ptr4 + 4) = *(int*)(ptr2 + 4);
						*(int*)(ptr4 + 8) = *(int*)(ptr2 + 8);
						*(int*)(ptr4 + 12) = *(int*)(ptr2 + 12);
						*(int*)(ptr4 + 16) = *(int*)(ptr2 + 16);
						*(int*)(ptr4 + 20) = *(int*)(ptr2 + 20);
						*(int*)(ptr4 + 24) = *(int*)(ptr2 + 24);
						*(int*)(ptr4 + 27) = *(int*)(ptr2 + 27);
					}
				}
				writer.Advance(src.Length);
			}
		}

		// Token: 0x06000242 RID: 578 RVA: 0x0000DF94 File Offset: 0x0000C194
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

		// Token: 0x06000243 RID: 579 RVA: 0x0000DFDC File Offset: 0x0000C1DC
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

		// Token: 0x06000244 RID: 580 RVA: 0x0000E024 File Offset: 0x0000C224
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
	}
}
