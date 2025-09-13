using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Security.Cryptography;

namespace System
{
	// Token: 0x0200000B RID: 11
	internal struct HashCode
	{
		// Token: 0x0600002B RID: 43 RVA: 0x00002704 File Offset: 0x00000904
		private static uint GenerateGlobalSeed()
		{
			byte[] array = new byte[4];
			using (RandomNumberGenerator randomNumberGenerator = RandomNumberGenerator.Create())
			{
				randomNumberGenerator.GetBytes(array);
			}
			return BitConverter.ToUInt32(array, 0);
		}

		// Token: 0x0600002C RID: 44 RVA: 0x00002748 File Offset: 0x00000948
		public static int Combine<T1>(T1 value1)
		{
			uint queuedValue = (uint)((value1 != null) ? value1.GetHashCode() : 0);
			return (int)HashCode.MixFinal(HashCode.QueueRound(HashCode.MixEmptyState() + 4U, queuedValue));
		}

		// Token: 0x0600002D RID: 45 RVA: 0x00002780 File Offset: 0x00000980
		public static int Combine<T1, T2>(T1 value1, T2 value2)
		{
			uint queuedValue = (uint)((value1 != null) ? value1.GetHashCode() : 0);
			uint queuedValue2 = (uint)((value2 != null) ? value2.GetHashCode() : 0);
			return (int)HashCode.MixFinal(HashCode.QueueRound(HashCode.QueueRound(HashCode.MixEmptyState() + 8U, queuedValue), queuedValue2));
		}

		// Token: 0x0600002E RID: 46 RVA: 0x000027D8 File Offset: 0x000009D8
		public static int Combine<T1, T2, T3>(T1 value1, T2 value2, T3 value3)
		{
			uint queuedValue = (uint)((value1 != null) ? value1.GetHashCode() : 0);
			uint queuedValue2 = (uint)((value2 != null) ? value2.GetHashCode() : 0);
			uint queuedValue3 = (uint)((value3 != null) ? value3.GetHashCode() : 0);
			return (int)HashCode.MixFinal(HashCode.QueueRound(HashCode.QueueRound(HashCode.QueueRound(HashCode.MixEmptyState() + 12U, queuedValue), queuedValue2), queuedValue3));
		}

		// Token: 0x0600002F RID: 47 RVA: 0x00002850 File Offset: 0x00000A50
		public static int Combine<T1, T2, T3, T4>(T1 value1, T2 value2, T3 value3, T4 value4)
		{
			uint input = (uint)((value1 != null) ? value1.GetHashCode() : 0);
			uint input2 = (uint)((value2 != null) ? value2.GetHashCode() : 0);
			uint input3 = (uint)((value3 != null) ? value3.GetHashCode() : 0);
			uint input4 = (uint)((value4 != null) ? value4.GetHashCode() : 0);
			uint num;
			uint num2;
			uint num3;
			uint num4;
			HashCode.Initialize(out num, out num2, out num3, out num4);
			num = HashCode.Round(num, input);
			num2 = HashCode.Round(num2, input2);
			num3 = HashCode.Round(num3, input3);
			num4 = HashCode.Round(num4, input4);
			return (int)HashCode.MixFinal(HashCode.MixState(num, num2, num3, num4) + 16U);
		}

		// Token: 0x06000030 RID: 48 RVA: 0x0000290C File Offset: 0x00000B0C
		public static int Combine<T1, T2, T3, T4, T5>(T1 value1, T2 value2, T3 value3, T4 value4, T5 value5)
		{
			uint input = (uint)((value1 != null) ? value1.GetHashCode() : 0);
			uint input2 = (uint)((value2 != null) ? value2.GetHashCode() : 0);
			uint input3 = (uint)((value3 != null) ? value3.GetHashCode() : 0);
			uint input4 = (uint)((value4 != null) ? value4.GetHashCode() : 0);
			uint queuedValue = (uint)((value5 != null) ? value5.GetHashCode() : 0);
			uint num;
			uint num2;
			uint num3;
			uint num4;
			HashCode.Initialize(out num, out num2, out num3, out num4);
			num = HashCode.Round(num, input);
			num2 = HashCode.Round(num2, input2);
			num3 = HashCode.Round(num3, input3);
			num4 = HashCode.Round(num4, input4);
			return (int)HashCode.MixFinal(HashCode.QueueRound(HashCode.MixState(num, num2, num3, num4) + 20U, queuedValue));
		}

		// Token: 0x06000031 RID: 49 RVA: 0x000029EC File Offset: 0x00000BEC
		public static int Combine<T1, T2, T3, T4, T5, T6>(T1 value1, T2 value2, T3 value3, T4 value4, T5 value5, T6 value6)
		{
			uint input = (uint)((value1 != null) ? value1.GetHashCode() : 0);
			uint input2 = (uint)((value2 != null) ? value2.GetHashCode() : 0);
			uint input3 = (uint)((value3 != null) ? value3.GetHashCode() : 0);
			uint input4 = (uint)((value4 != null) ? value4.GetHashCode() : 0);
			uint queuedValue = (uint)((value5 != null) ? value5.GetHashCode() : 0);
			uint queuedValue2 = (uint)((value6 != null) ? value6.GetHashCode() : 0);
			uint num;
			uint num2;
			uint num3;
			uint num4;
			HashCode.Initialize(out num, out num2, out num3, out num4);
			num = HashCode.Round(num, input);
			num2 = HashCode.Round(num2, input2);
			num3 = HashCode.Round(num3, input3);
			num4 = HashCode.Round(num4, input4);
			return (int)HashCode.MixFinal(HashCode.QueueRound(HashCode.QueueRound(HashCode.MixState(num, num2, num3, num4) + 24U, queuedValue), queuedValue2));
		}

		// Token: 0x06000032 RID: 50 RVA: 0x00002AEC File Offset: 0x00000CEC
		public static int Combine<T1, T2, T3, T4, T5, T6, T7>(T1 value1, T2 value2, T3 value3, T4 value4, T5 value5, T6 value6, T7 value7)
		{
			uint input = (uint)((value1 != null) ? value1.GetHashCode() : 0);
			uint input2 = (uint)((value2 != null) ? value2.GetHashCode() : 0);
			uint input3 = (uint)((value3 != null) ? value3.GetHashCode() : 0);
			uint input4 = (uint)((value4 != null) ? value4.GetHashCode() : 0);
			uint queuedValue = (uint)((value5 != null) ? value5.GetHashCode() : 0);
			uint queuedValue2 = (uint)((value6 != null) ? value6.GetHashCode() : 0);
			uint queuedValue3 = (uint)((value7 != null) ? value7.GetHashCode() : 0);
			uint num;
			uint num2;
			uint num3;
			uint num4;
			HashCode.Initialize(out num, out num2, out num3, out num4);
			num = HashCode.Round(num, input);
			num2 = HashCode.Round(num2, input2);
			num3 = HashCode.Round(num3, input3);
			num4 = HashCode.Round(num4, input4);
			return (int)HashCode.MixFinal(HashCode.QueueRound(HashCode.QueueRound(HashCode.QueueRound(HashCode.MixState(num, num2, num3, num4) + 28U, queuedValue), queuedValue2), queuedValue3));
		}

		// Token: 0x06000033 RID: 51 RVA: 0x00002C10 File Offset: 0x00000E10
		public static int Combine<T1, T2, T3, T4, T5, T6, T7, T8>(T1 value1, T2 value2, T3 value3, T4 value4, T5 value5, T6 value6, T7 value7, T8 value8)
		{
			uint input = (uint)((value1 != null) ? value1.GetHashCode() : 0);
			uint input2 = (uint)((value2 != null) ? value2.GetHashCode() : 0);
			uint input3 = (uint)((value3 != null) ? value3.GetHashCode() : 0);
			uint input4 = (uint)((value4 != null) ? value4.GetHashCode() : 0);
			uint input5 = (uint)((value5 != null) ? value5.GetHashCode() : 0);
			uint input6 = (uint)((value6 != null) ? value6.GetHashCode() : 0);
			uint input7 = (uint)((value7 != null) ? value7.GetHashCode() : 0);
			uint input8 = (uint)((value8 != null) ? value8.GetHashCode() : 0);
			uint num;
			uint num2;
			uint num3;
			uint num4;
			HashCode.Initialize(out num, out num2, out num3, out num4);
			num = HashCode.Round(num, input);
			num2 = HashCode.Round(num2, input2);
			num3 = HashCode.Round(num3, input3);
			num4 = HashCode.Round(num4, input4);
			num = HashCode.Round(num, input5);
			num2 = HashCode.Round(num2, input6);
			num3 = HashCode.Round(num3, input7);
			num4 = HashCode.Round(num4, input8);
			return (int)HashCode.MixFinal(HashCode.MixState(num, num2, num3, num4) + 32U);
		}

		// Token: 0x06000034 RID: 52 RVA: 0x00002D63 File Offset: 0x00000F63
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private static void Initialize(out uint v1, out uint v2, out uint v3, out uint v4)
		{
			v1 = HashCode.s_seed + 2654435761U + 2246822519U;
			v2 = HashCode.s_seed + 2246822519U;
			v3 = HashCode.s_seed;
			v4 = HashCode.s_seed - 2654435761U;
		}

		// Token: 0x06000035 RID: 53 RVA: 0x00002D99 File Offset: 0x00000F99
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private static uint Round(uint hash, uint input)
		{
			return BitOperations.RotateLeft(hash + input * 2246822519U, 13) * 2654435761U;
		}

		// Token: 0x06000036 RID: 54 RVA: 0x00002DB1 File Offset: 0x00000FB1
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private static uint QueueRound(uint hash, uint queuedValue)
		{
			return BitOperations.RotateLeft(hash + queuedValue * 3266489917U, 17) * 668265263U;
		}

		// Token: 0x06000037 RID: 55 RVA: 0x00002DC9 File Offset: 0x00000FC9
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private static uint MixState(uint v1, uint v2, uint v3, uint v4)
		{
			return BitOperations.RotateLeft(v1, 1) + BitOperations.RotateLeft(v2, 7) + BitOperations.RotateLeft(v3, 12) + BitOperations.RotateLeft(v4, 18);
		}

		// Token: 0x06000038 RID: 56 RVA: 0x00002DEC File Offset: 0x00000FEC
		private static uint MixEmptyState()
		{
			return HashCode.s_seed + 374761393U;
		}

		// Token: 0x06000039 RID: 57 RVA: 0x00002DF9 File Offset: 0x00000FF9
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private static uint MixFinal(uint hash)
		{
			hash ^= hash >> 15;
			hash *= 2246822519U;
			hash ^= hash >> 13;
			hash *= 3266489917U;
			hash ^= hash >> 16;
			return hash;
		}

		// Token: 0x0600003A RID: 58 RVA: 0x00002E26 File Offset: 0x00001026
		public void Add<T>(T value)
		{
			this.Add((value != null) ? value.GetHashCode() : 0);
		}

		// Token: 0x0600003B RID: 59 RVA: 0x00002E46 File Offset: 0x00001046
		public void Add<T>(T value, IEqualityComparer<T> comparer)
		{
			this.Add((comparer != null) ? comparer.GetHashCode(value) : ((value != null) ? value.GetHashCode() : 0));
		}

		// Token: 0x0600003C RID: 60 RVA: 0x00002E74 File Offset: 0x00001074
		private void Add(int value)
		{
			uint length = this._length;
			this._length = length + 1U;
			uint num = length;
			uint num2 = num % 4U;
			if (num2 == 0U)
			{
				this._queue1 = (uint)value;
				return;
			}
			if (num2 == 1U)
			{
				this._queue2 = (uint)value;
				return;
			}
			if (num2 == 2U)
			{
				this._queue3 = (uint)value;
				return;
			}
			if (num == 3U)
			{
				HashCode.Initialize(out this._v1, out this._v2, out this._v3, out this._v4);
			}
			this._v1 = HashCode.Round(this._v1, this._queue1);
			this._v2 = HashCode.Round(this._v2, this._queue2);
			this._v3 = HashCode.Round(this._v3, this._queue3);
			this._v4 = HashCode.Round(this._v4, (uint)value);
		}

		// Token: 0x0600003D RID: 61 RVA: 0x00002F34 File Offset: 0x00001134
		public int ToHashCode()
		{
			uint length = this._length;
			uint num = length % 4U;
			uint num2 = (length < 4U) ? HashCode.MixEmptyState() : HashCode.MixState(this._v1, this._v2, this._v3, this._v4);
			num2 += length * 4U;
			if (num > 0U)
			{
				num2 = HashCode.QueueRound(num2, this._queue1);
				if (num > 1U)
				{
					num2 = HashCode.QueueRound(num2, this._queue2);
					if (num > 2U)
					{
						num2 = HashCode.QueueRound(num2, this._queue3);
					}
				}
			}
			return (int)HashCode.MixFinal(num2);
		}

		// Token: 0x0600003E RID: 62 RVA: 0x00002FB6 File Offset: 0x000011B6
		[Obsolete("HashCode is a mutable struct and should not be compared with other HashCodes. Use ToHashCode to retrieve the computed hash code.", true)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public override int GetHashCode()
		{
			throw new NotSupportedException();
		}

		// Token: 0x0600003F RID: 63 RVA: 0x00002FBD File Offset: 0x000011BD
		[Obsolete("HashCode is a mutable struct and should not be compared with other HashCodes.", true)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public override bool Equals(object obj)
		{
			throw new NotSupportedException();
		}

		// Token: 0x0400001A RID: 26
		private static readonly uint s_seed = HashCode.GenerateGlobalSeed();

		// Token: 0x0400001B RID: 27
		private const uint Prime1 = 2654435761U;

		// Token: 0x0400001C RID: 28
		private const uint Prime2 = 2246822519U;

		// Token: 0x0400001D RID: 29
		private const uint Prime3 = 3266489917U;

		// Token: 0x0400001E RID: 30
		private const uint Prime4 = 668265263U;

		// Token: 0x0400001F RID: 31
		private const uint Prime5 = 374761393U;

		// Token: 0x04000020 RID: 32
		private uint _v1;

		// Token: 0x04000021 RID: 33
		private uint _v2;

		// Token: 0x04000022 RID: 34
		private uint _v3;

		// Token: 0x04000023 RID: 35
		private uint _v4;

		// Token: 0x04000024 RID: 36
		private uint _queue1;

		// Token: 0x04000025 RID: 37
		private uint _queue2;

		// Token: 0x04000026 RID: 38
		private uint _queue3;

		// Token: 0x04000027 RID: 39
		private uint _length;
	}
}
