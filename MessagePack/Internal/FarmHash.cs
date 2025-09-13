using System;
using System.Runtime.CompilerServices;

namespace MessagePack.Internal
{
	// Token: 0x02000056 RID: 86
	internal static class FarmHash
	{
		// Token: 0x060002A5 RID: 677 RVA: 0x0000F868 File Offset: 0x0000DA68
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public unsafe static uint Hash32(ReadOnlySpan<byte> bytes)
		{
			if (bytes.Length <= 4)
			{
				return FarmHash.Hash32Len0to4(bytes);
			}
			fixed (byte* pinnableReference = bytes.GetPinnableReference())
			{
				return FarmHash.Hash32(pinnableReference, checked((uint)bytes.Length));
			}
		}

		// Token: 0x060002A6 RID: 678 RVA: 0x0000F89D File Offset: 0x0000DA9D
		private unsafe static uint Fetch32(byte* p)
		{
			return *(uint*)p;
		}

		// Token: 0x060002A7 RID: 679 RVA: 0x0000F8A1 File Offset: 0x0000DAA1
		private static uint Rotate32(uint val, int shift)
		{
			if (shift != 0)
			{
				return val >> shift | val << checked(32 - shift);
			}
			return val;
		}

		// Token: 0x060002A8 RID: 680 RVA: 0x0000F8B8 File Offset: 0x0000DAB8
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private static uint fmix(uint h)
		{
			h ^= h >> 16;
			h *= 2246822507U;
			h ^= h >> 13;
			h *= 3266489909U;
			h ^= h >> 16;
			return h;
		}

		// Token: 0x060002A9 RID: 681 RVA: 0x0000F8E5 File Offset: 0x0000DAE5
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private static uint Mur(uint a, uint h)
		{
			a *= 3432918353U;
			a = FarmHash.Rotate32(a, 17);
			a *= 461845907U;
			h ^= a;
			h = FarmHash.Rotate32(h, 19);
			return h * 5U + 3864292196U;
		}

		// Token: 0x060002AA RID: 682 RVA: 0x0000F91C File Offset: 0x0000DB1C
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private unsafe static uint Hash32Len0to4(ReadOnlySpan<byte> s)
		{
			uint num = 0U;
			uint num2 = 9U;
			for (int i = 0; i < s.Length; i++)
			{
				num = num * 3432918353U + (uint)(*s[i]);
				num2 ^= num;
			}
			return FarmHash.fmix(FarmHash.Mur(num, FarmHash.Mur((uint)s.Length, num2)));
		}

		// Token: 0x060002AB RID: 683 RVA: 0x0000F970 File Offset: 0x0000DB70
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private unsafe static uint Hash32Len5to12(byte* s, uint len)
		{
			uint num = len * 5U;
			uint num2 = 9U;
			uint h = num;
			uint a = len + FarmHash.Fetch32(s);
			num += FarmHash.Fetch32(s + len - 4);
			return FarmHash.fmix(FarmHash.Mur(num2 + FarmHash.Fetch32(s + (len >> 1 & 4U)), FarmHash.Mur(num, FarmHash.Mur(a, h))));
		}

		// Token: 0x060002AC RID: 684 RVA: 0x0000F9C4 File Offset: 0x0000DBC4
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private unsafe static uint Hash32Len13to24(byte* s, uint len)
		{
			uint num = FarmHash.Fetch32(s - 4 + (len >> 1));
			uint a = FarmHash.Fetch32(s + 4);
			uint num2 = FarmHash.Fetch32(s + len - 8);
			uint num3 = FarmHash.Fetch32(s + (len >> 1));
			uint a2 = FarmHash.Fetch32(s);
			uint num4 = FarmHash.Fetch32(s + len - 4);
			uint h = num3 * 3432918353U + len;
			num = FarmHash.Rotate32(num, 12) + num4;
			h = FarmHash.Mur(num2, h) + num;
			num = FarmHash.Rotate32(num, 3) + num2;
			h = FarmHash.Mur(a2, h) + num;
			num = FarmHash.Rotate32(num + num4, 12) + num3;
			h = FarmHash.Mur(a, h) + num;
			return FarmHash.fmix(h);
		}

		// Token: 0x060002AD RID: 685 RVA: 0x0000FA68 File Offset: 0x0000DC68
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private unsafe static uint Hash32(byte* s, uint len)
		{
			if (len > 24U)
			{
				uint num = 3432918353U * len;
				uint num2 = num;
				uint num3 = FarmHash.Rotate32(FarmHash.Fetch32(s + len - 4) * 3432918353U, 17) * 461845907U;
				uint num4 = FarmHash.Rotate32(FarmHash.Fetch32(s + len - 8) * 3432918353U, 17) * 461845907U;
				uint num5 = FarmHash.Rotate32(FarmHash.Fetch32(s + len - 16) * 3432918353U, 17) * 461845907U;
				uint num6 = FarmHash.Rotate32(FarmHash.Fetch32(s + len - 12) * 3432918353U, 17) * 461845907U;
				uint num7 = FarmHash.Rotate32(FarmHash.Fetch32(s + len - 20) * 3432918353U, 17) * 461845907U;
				uint num8 = len ^ num3;
				num8 = FarmHash.Rotate32(num8, 19);
				num8 = num8 * 5U + 3864292196U;
				num8 ^= num5;
				num8 = FarmHash.Rotate32(num8, 19);
				num8 = num8 * 5U + 3864292196U;
				num ^= num4;
				num = FarmHash.Rotate32(num, 19);
				num = num * 5U + 3864292196U;
				num ^= num6;
				num = FarmHash.Rotate32(num, 19);
				num = num * 5U + 3864292196U;
				num2 += num7;
				num2 = FarmHash.Rotate32(num2, 19) + 113U;
				uint num9 = (len - 1U) / 20U;
				do
				{
					uint num10 = FarmHash.Fetch32(s);
					uint num11 = FarmHash.Fetch32(s + 4);
					uint num12 = FarmHash.Fetch32(s + 8);
					uint num13 = FarmHash.Fetch32(s + 12);
					uint num14 = FarmHash.Fetch32(s + 16);
					num8 += num10;
					num += num11;
					num2 += num12;
					num8 = FarmHash.Mur(num13, num8) + num14;
					num = FarmHash.Mur(num12, num) + num10;
					num2 = FarmHash.Mur(num11 + num14 * 3432918353U, num2) + num13;
					num2 += num;
					num += num2;
					s += 20;
				}
				while ((num9 -= 1U) != 0U);
				num = FarmHash.Rotate32(num, 11) * 3432918353U;
				num = FarmHash.Rotate32(num, 17) * 3432918353U;
				num2 = FarmHash.Rotate32(num2, 11) * 3432918353U;
				num2 = FarmHash.Rotate32(num2, 17) * 3432918353U;
				num8 = FarmHash.Rotate32(num8 + num, 19);
				num8 = num8 * 5U + 3864292196U;
				num8 = FarmHash.Rotate32(num8, 17) * 3432918353U;
				num8 = FarmHash.Rotate32(num8 + num2, 19);
				num8 = num8 * 5U + 3864292196U;
				return FarmHash.Rotate32(num8, 17) * 3432918353U;
			}
			if (len > 12U)
			{
				return FarmHash.Hash32Len13to24(s, len);
			}
			return FarmHash.Hash32Len5to12(s, len);
		}

		// Token: 0x060002AE RID: 686 RVA: 0x0000FCC4 File Offset: 0x0000DEC4
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public unsafe static ulong Hash64(ReadOnlySpan<byte> bytes)
		{
			fixed (byte* pinnableReference = bytes.GetPinnableReference())
			{
				return FarmHash.Hash64(pinnableReference, checked((uint)bytes.Length));
			}
		}

		// Token: 0x060002AF RID: 687 RVA: 0x0000FCE8 File Offset: 0x0000DEE8
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private static void swap(ref ulong x, ref ulong z)
		{
			ulong num = z;
			z = x;
			x = num;
		}

		// Token: 0x060002B0 RID: 688 RVA: 0x0000FCFF File Offset: 0x0000DEFF
		private unsafe static ulong Fetch64(byte* p)
		{
			return (ulong)(*(long*)p);
		}

		// Token: 0x060002B1 RID: 689 RVA: 0x0000FD03 File Offset: 0x0000DF03
		private static ulong Rotate64(ulong val, int shift)
		{
			if (shift != 0)
			{
				return val >> shift | val << checked(64 - shift);
			}
			return val;
		}

		// Token: 0x060002B2 RID: 690 RVA: 0x0000FD1A File Offset: 0x0000DF1A
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private static ulong ShiftMix(ulong val)
		{
			return val ^ val >> 47;
		}

		// Token: 0x060002B3 RID: 691 RVA: 0x0000FD24 File Offset: 0x0000DF24
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private static ulong HashLen16(ulong u, ulong v, ulong mul)
		{
			ulong num = (u ^ v) * mul;
			num ^= num >> 47;
			ulong num2 = (v ^ num) * mul;
			return (num2 ^ num2 >> 47) * mul;
		}

		// Token: 0x060002B4 RID: 692 RVA: 0x0000FD4C File Offset: 0x0000DF4C
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private unsafe static ulong Hash64(byte* s, uint len)
		{
			if (len <= 16U)
			{
				return FarmHash.HashLen0to16(s, len);
			}
			if (len <= 32U)
			{
				return FarmHash.HashLen17to32(s, len);
			}
			if (len <= 64U)
			{
				return FarmHash.HashLen33to64(s, len);
			}
			if (len <= 96U)
			{
				return FarmHash.HashLen65to96(s, len);
			}
			if (len <= 256U)
			{
				return FarmHash.Hash64NA(s, len);
			}
			return FarmHash.Hash64UO(s, len);
		}

		// Token: 0x060002B5 RID: 693 RVA: 0x0000FDA4 File Offset: 0x0000DFA4
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private unsafe static ulong HashLen0to16(byte* s, uint len)
		{
			if (len >= 8U)
			{
				ulong num = 11160318154034397263UL + (ulong)(len * 2U);
				ulong num2 = FarmHash.Fetch64(s) + 11160318154034397263UL;
				ulong num3 = FarmHash.Fetch64(s + len - 8);
				ulong u = FarmHash.Rotate64(num3, 37) * num + num2;
				ulong v = (FarmHash.Rotate64(num2, 25) + num3) * num;
				return FarmHash.HashLen16(u, v, num);
			}
			if (len >= 4U)
			{
				ulong mul = 11160318154034397263UL + (ulong)(len * 2U);
				ulong num4 = (ulong)FarmHash.Fetch32(s);
				return FarmHash.HashLen16((ulong)len + (num4 << 3), (ulong)FarmHash.Fetch32(s + len - 4), mul);
			}
			if (len > 0U)
			{
				ulong num5 = (ulong)(*s);
				ushort num6 = (ushort)s[len >> 1];
				ushort num7 = (ushort)s[len - 1U];
				ulong num8 = num5 + (ulong)((ulong)num6 << 8);
				uint num9 = len + (uint)((uint)num7 << 2);
				return FarmHash.ShiftMix(num8 * 11160318154034397263UL ^ (ulong)num9 * 14097894508562428199UL) * 11160318154034397263UL;
			}
			return 11160318154034397263UL;
		}

		// Token: 0x060002B6 RID: 694 RVA: 0x0000FE94 File Offset: 0x0000E094
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private unsafe static ulong HashLen17to32(byte* s, uint len)
		{
			ulong num = 11160318154034397263UL + (ulong)(len * 2U);
			ulong num2 = FarmHash.Fetch64(s) * 13011662864482103923UL;
			ulong num3 = FarmHash.Fetch64(s + 8);
			ulong num4 = FarmHash.Fetch64(s + len - 8) * num;
			ulong num5 = FarmHash.Fetch64(s + len - 16) * 11160318154034397263UL;
			return FarmHash.HashLen16(FarmHash.Rotate64(num2 + num3, 43) + FarmHash.Rotate64(num4, 30) + num5, num2 + FarmHash.Rotate64(num3 + 11160318154034397263UL, 18) + num4, num);
		}

		// Token: 0x060002B7 RID: 695 RVA: 0x0000FF24 File Offset: 0x0000E124
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private unsafe static ulong H32(byte* s, uint len, ulong mul, ulong seed0 = 0UL, ulong seed1 = 0UL)
		{
			ulong num = FarmHash.Fetch64(s) * 13011662864482103923UL;
			ulong num2 = FarmHash.Fetch64(s + 8);
			ulong num3 = FarmHash.Fetch64(s + len - 8) * mul;
			ulong num4 = FarmHash.Fetch64(s + len - 16) * 11160318154034397263UL;
			ulong num5 = FarmHash.Rotate64(num + num2, 43) + FarmHash.Rotate64(num3, 30) + num4 + seed0;
			ulong num6 = num + FarmHash.Rotate64(num2 + 11160318154034397263UL, 18) + num3 + seed1;
			num = FarmHash.ShiftMix((num5 ^ num6) * mul);
			return FarmHash.ShiftMix((num6 ^ num) * mul);
		}

		// Token: 0x060002B8 RID: 696 RVA: 0x0000FFBC File Offset: 0x0000E1BC
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private unsafe static ulong HashLen33to64(byte* s, uint len)
		{
			ulong num = 11160318154034397233UL + (ulong)(2U * len);
			ulong num2 = FarmHash.H32(s, 32U, 11160318154034397233UL, 0UL, 0UL);
			return (FarmHash.H32(s + len - 32, 32U, num, 0UL, 0UL) * num + num2) * num;
		}

		// Token: 0x060002B9 RID: 697 RVA: 0x00010008 File Offset: 0x0000E208
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private unsafe static ulong HashLen65to96(byte* s, uint len)
		{
			ulong num = 11160318154034397149UL + (ulong)(2U * len);
			ulong num2 = FarmHash.H32(s, 32U, 11160318154034397149UL, 0UL, 0UL);
			ulong num3 = FarmHash.H32(s + 32, 32U, num, 0UL, 0UL);
			return (FarmHash.H32(s + len - 32, 32U, num, num2, num3) * 9UL + (num2 >> 17) + (num3 >> 21)) * num;
		}

		// Token: 0x060002BA RID: 698 RVA: 0x0001006C File Offset: 0x0000E26C
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private static void WeakHashLen32WithSeeds(ulong w, ulong x, ulong y, ulong z, ulong a, ulong b, out ulong first, out ulong second)
		{
			a += w;
			b = FarmHash.Rotate64(b + a + z, 21);
			ulong num = a;
			a += x;
			a += y;
			b += FarmHash.Rotate64(a, 44);
			first = a + z;
			second = b + num;
		}

		// Token: 0x060002BB RID: 699 RVA: 0x000100BA File Offset: 0x0000E2BA
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private unsafe static void WeakHashLen32WithSeeds(byte* s, ulong a, ulong b, out ulong first, out ulong second)
		{
			checked
			{
				FarmHash.WeakHashLen32WithSeeds(FarmHash.Fetch64(s), FarmHash.Fetch64(s + 8), FarmHash.Fetch64(s + 16), FarmHash.Fetch64(s + 24), a, b, out first, out second);
			}
		}

		// Token: 0x060002BC RID: 700 RVA: 0x000100E8 File Offset: 0x0000E2E8
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private unsafe static ulong Hash64NA(byte* s, uint len)
		{
			ulong num = 81UL;
			ulong num2 = 2480279821605975764UL;
			ulong num3 = FarmHash.ShiftMix(num2 * 11160318154034397263UL + 113UL) * 11160318154034397263UL;
			ulong num4 = 0UL;
			ulong num5 = 0UL;
			ulong num6 = 0UL;
			ulong num7 = 0UL;
			num = num * 11160318154034397263UL + FarmHash.Fetch64(s);
			byte* ptr = s + (len - 1U) / 64U * 64U;
			byte* ptr2 = ptr + (len - 1U & 63U) - 63;
			do
			{
				num = FarmHash.Rotate64(num + num2 + num4 + FarmHash.Fetch64(s + 8), 37) * 13011662864482103923UL;
				num2 = FarmHash.Rotate64(num2 + num5 + FarmHash.Fetch64(s + 48), 42) * 13011662864482103923UL;
				num ^= num7;
				num2 += num4 + FarmHash.Fetch64(s + 40);
				num3 = FarmHash.Rotate64(num3 + num6, 33) * 13011662864482103923UL;
				FarmHash.WeakHashLen32WithSeeds(s, num5 * 13011662864482103923UL, num + num6, out num4, out num5);
				FarmHash.WeakHashLen32WithSeeds(s + 32, num3 + num7, num2 + FarmHash.Fetch64(s + 16), out num6, out num7);
				FarmHash.swap(ref num3, ref num);
				s += 64;
			}
			while (s != ptr);
			ulong num8 = 13011662864482103923UL + ((num3 & 255UL) << 1);
			s = ptr2;
			num6 += (ulong)(len - 1U & 63U);
			num4 += num6;
			num6 += num4;
			num = FarmHash.Rotate64(num + num2 + num4 + FarmHash.Fetch64(s + 8), 37) * num8;
			num2 = FarmHash.Rotate64(num2 + num5 + FarmHash.Fetch64(s + 48), 42) * num8;
			num ^= num7 * 9UL;
			num2 += num4 * 9UL + FarmHash.Fetch64(s + 40);
			num3 = FarmHash.Rotate64(num3 + num6, 33) * num8;
			FarmHash.WeakHashLen32WithSeeds(s, num5 * num8, num + num6, out num4, out num5);
			FarmHash.WeakHashLen32WithSeeds(s + 32, num3 + num7, num2 + FarmHash.Fetch64(s + 16), out num6, out num7);
			FarmHash.swap(ref num3, ref num);
			return FarmHash.HashLen16(FarmHash.HashLen16(num4, num6, num8) + FarmHash.ShiftMix(num2) * 14097894508562428199UL + num3, FarmHash.HashLen16(num5, num7, num8) + num, num8);
		}

		// Token: 0x060002BD RID: 701 RVA: 0x00010310 File Offset: 0x0000E510
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private static ulong H(ulong x, ulong y, ulong mul, int r)
		{
			ulong num = (x ^ y) * mul;
			num ^= num >> 47;
			return FarmHash.Rotate64((y ^ num) * mul, r) * mul;
		}

		// Token: 0x060002BE RID: 702 RVA: 0x00010338 File Offset: 0x0000E538
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private unsafe static ulong Hash64UO(byte* s, uint len)
		{
			ulong num = 81UL;
			ulong num2 = 113UL;
			ulong num3 = FarmHash.ShiftMix(num2 * 11160318154034397263UL) * 11160318154034397263UL;
			ulong num4 = 81UL;
			ulong num5 = 0UL;
			ulong num6 = 0UL;
			ulong num7 = 0UL;
			ulong num8 = num - num3;
			num *= 11160318154034397263UL;
			ulong num9 = 11160318154034397263UL + (num8 & 130UL);
			byte* ptr = s + (len - 1U) / 64U * 64U;
			byte* ptr2 = ptr + (len - 1U & 63U) - 63;
			do
			{
				ulong num10 = FarmHash.Fetch64(s);
				ulong num11 = FarmHash.Fetch64(s + 8);
				ulong num12 = FarmHash.Fetch64(s + 16);
				ulong num13 = FarmHash.Fetch64(s + 24);
				ulong num14 = FarmHash.Fetch64(s + 32);
				ulong num15 = FarmHash.Fetch64(s + 40);
				ulong num16 = FarmHash.Fetch64(s + 48);
				ulong num17 = FarmHash.Fetch64(s + 56);
				num += num10 + num11;
				num2 += num12;
				num3 += num13;
				num4 += num14;
				num5 += num15 + num11;
				num6 += num16;
				num7 += num17;
				num = FarmHash.Rotate64(num, 26);
				num *= 9UL;
				num2 = FarmHash.Rotate64(num2, 29);
				num3 *= num9;
				num4 = FarmHash.Rotate64(num4, 33);
				num5 = FarmHash.Rotate64(num5, 30);
				num6 ^= num;
				num6 *= 9UL;
				num3 = FarmHash.Rotate64(num3, 32);
				num3 += num7;
				num7 += num3;
				num3 *= 9UL;
				FarmHash.swap(ref num8, ref num2);
				num3 += num10 + num16;
				num4 += num12;
				num5 += num13;
				num6 += num14;
				num7 += num15 + num16;
				num += num11;
				num2 += num17;
				num2 += num4;
				num4 += num - num2;
				num5 += num6;
				num6 += num5;
				num7 += num - num2;
				num += num7;
				num7 = FarmHash.Rotate64(num7, 34);
				FarmHash.swap(ref num8, ref num3);
				s += 64;
			}
			while (s != ptr);
			s = ptr2;
			num8 *= 9UL;
			num5 = FarmHash.Rotate64(num5, 28);
			num4 = FarmHash.Rotate64(num4, 20);
			num6 += (ulong)(len - 1U & 63U);
			num8 += num2;
			num2 += num8;
			num = FarmHash.Rotate64(num2 - num + num4 + FarmHash.Fetch64(s + 8), 37) * num9;
			num2 = FarmHash.Rotate64(num2 ^ num5 ^ FarmHash.Fetch64(s + 48), 42) * num9;
			num ^= num7 * 9UL;
			num2 += num4 + FarmHash.Fetch64(s + 40);
			num3 = FarmHash.Rotate64(num3 + num6, 33) * num9;
			FarmHash.WeakHashLen32WithSeeds(s, num5 * num9, num + num6, out num4, out num5);
			FarmHash.WeakHashLen32WithSeeds(s + 32, num3 + num7, num2 + FarmHash.Fetch64(s + 16), out num6, out num7);
			return FarmHash.H(FarmHash.HashLen16(num4 + num, num6 ^ num2, num9) + num3 - num8, FarmHash.H(num5 + num2, num7 + num3, 11160318154034397263UL, 30) ^ num, 11160318154034397263UL, 31);
		}

		// Token: 0x04000158 RID: 344
		private const uint c1 = 3432918353U;

		// Token: 0x04000159 RID: 345
		private const uint c2 = 461845907U;

		// Token: 0x0400015A RID: 346
		private const ulong k0 = 14097894508562428199UL;

		// Token: 0x0400015B RID: 347
		private const ulong k1 = 13011662864482103923UL;

		// Token: 0x0400015C RID: 348
		private const ulong k2 = 11160318154034397263UL;
	}
}
