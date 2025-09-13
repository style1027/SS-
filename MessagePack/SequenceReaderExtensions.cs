using System;
using System.Buffers.Binary;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace MessagePack
{
	// Token: 0x0200002A RID: 42
	internal static class SequenceReaderExtensions
	{
		/// <summary>
		/// Try to read the given type out of the buffer if possible. Warning: this is dangerous to use with arbitrary
		/// structs- see remarks for full details.
		/// </summary>
		/// <remarks>
		/// IMPORTANT: The read is a straight copy of bits. If a struct depends on specific state of its members to
		/// behave correctly this can lead to exceptions, etc. If reading endian specific integers, use the explicit
		/// overloads such as <see cref="M:MessagePack.SequenceReaderExtensions.TryReadBigEndian(MessagePack.SequenceReader{System.Byte}@,System.Int16@)" />.
		/// </remarks>
		/// <returns>
		/// True if successful. <paramref name="value" /> will be default if failed (due to lack of space).
		/// </returns>
		// Token: 0x060001AB RID: 427 RVA: 0x00009F48 File Offset: 0x00008148
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		internal static bool TryRead<[IsUnmanaged] T>(this SequenceReader<byte> reader, out T value) where T : struct, ValueType
		{
			ReadOnlySpan<byte> unreadSpan = reader.UnreadSpan;
			if (unreadSpan.Length < sizeof(T))
			{
				return SequenceReaderExtensions.TryReadMultisegment<T>(ref reader, out value);
			}
			value = Unsafe.ReadUnaligned<T>(MemoryMarshal.GetReference<byte>(unreadSpan));
			reader.Advance((long)sizeof(T));
			return true;
		}

		// Token: 0x060001AC RID: 428 RVA: 0x00009F94 File Offset: 0x00008194
		private unsafe static bool TryReadMultisegment<[IsUnmanaged] T>(ref SequenceReader<byte> reader, out T value) where T : struct, ValueType
		{
			T t = default(T);
			Span<byte> span = new Span<byte>((void*)(&t), sizeof(T));
			if (!reader.TryCopyTo(span))
			{
				value = default(T);
				return false;
			}
			value = Unsafe.ReadUnaligned<T>(MemoryMarshal.GetReference<byte>(span));
			reader.Advance((long)sizeof(T));
			return true;
		}

		/// <summary>
		/// Reads an <see cref="T:System.SByte" /> from the next position in the sequence.
		/// </summary>
		/// <param name="reader">The reader to read from.</param>
		/// <param name="value">Receives the value read.</param>
		/// <returns><c>true</c> if there was another byte in the sequence; <c>false</c> otherwise.</returns>
		// Token: 0x060001AD RID: 429 RVA: 0x00009FEC File Offset: 0x000081EC
		public static bool TryRead(this SequenceReader<byte> reader, out sbyte value)
		{
			byte b;
			if (ref reader.TryRead(out b))
			{
				value = (sbyte)b;
				return true;
			}
			value = 0;
			return false;
		}

		/// <summary>
		/// Reads an <see cref="T:System.Int16" /> as big endian.
		/// </summary>
		/// <returns>False if there wasn't enough data for an <see cref="T:System.Int16" />.</returns>
		// Token: 0x060001AE RID: 430 RVA: 0x0000A00D File Offset: 0x0000820D
		public static bool TryReadBigEndian(this SequenceReader<byte> reader, out short value)
		{
			if (!BitConverter.IsLittleEndian)
			{
				return ref reader.TryRead(out value);
			}
			return SequenceReaderExtensions.TryReadReverseEndianness(ref reader, out value);
		}

		/// <summary>
		/// Reads an <see cref="T:System.UInt16" /> as big endian.
		/// </summary>
		/// <returns>False if there wasn't enough data for an <see cref="T:System.UInt16" />.</returns>
		// Token: 0x060001AF RID: 431 RVA: 0x0000A028 File Offset: 0x00008228
		public static bool TryReadBigEndian(this SequenceReader<byte> reader, out ushort value)
		{
			short num;
			if (ref reader.TryReadBigEndian(out num))
			{
				value = (ushort)num;
				return true;
			}
			value = 0;
			return false;
		}

		// Token: 0x060001B0 RID: 432 RVA: 0x0000A049 File Offset: 0x00008249
		private static bool TryReadReverseEndianness(ref SequenceReader<byte> reader, out short value)
		{
			if (ref reader.TryRead(out value))
			{
				value = BinaryPrimitives.ReverseEndianness(value);
				return true;
			}
			return false;
		}

		/// <summary>
		/// Reads an <see cref="T:System.Int32" /> as big endian.
		/// </summary>
		/// <returns>False if there wasn't enough data for an <see cref="T:System.Int32" />.</returns>
		// Token: 0x060001B1 RID: 433 RVA: 0x0000A060 File Offset: 0x00008260
		public static bool TryReadBigEndian(this SequenceReader<byte> reader, out int value)
		{
			if (!BitConverter.IsLittleEndian)
			{
				return ref reader.TryRead(out value);
			}
			return SequenceReaderExtensions.TryReadReverseEndianness(ref reader, out value);
		}

		/// <summary>
		/// Reads an <see cref="T:System.UInt32" /> as big endian.
		/// </summary>
		/// <returns>False if there wasn't enough data for an <see cref="T:System.UInt32" />.</returns>
		// Token: 0x060001B2 RID: 434 RVA: 0x0000A078 File Offset: 0x00008278
		public static bool TryReadBigEndian(this SequenceReader<byte> reader, out uint value)
		{
			int num;
			if (ref reader.TryReadBigEndian(out num))
			{
				value = (uint)num;
				return true;
			}
			value = 0U;
			return false;
		}

		// Token: 0x060001B3 RID: 435 RVA: 0x0000A098 File Offset: 0x00008298
		private static bool TryReadReverseEndianness(ref SequenceReader<byte> reader, out int value)
		{
			if (ref reader.TryRead(out value))
			{
				value = BinaryPrimitives.ReverseEndianness(value);
				return true;
			}
			return false;
		}

		/// <summary>
		/// Reads an <see cref="T:System.Int64" /> as big endian.
		/// </summary>
		/// <returns>False if there wasn't enough data for an <see cref="T:System.Int64" />.</returns>
		// Token: 0x060001B4 RID: 436 RVA: 0x0000A0AF File Offset: 0x000082AF
		public static bool TryReadBigEndian(this SequenceReader<byte> reader, out long value)
		{
			if (!BitConverter.IsLittleEndian)
			{
				return ref reader.TryRead(out value);
			}
			return SequenceReaderExtensions.TryReadReverseEndianness(ref reader, out value);
		}

		/// <summary>
		/// Reads an <see cref="T:System.UInt64" /> as big endian.
		/// </summary>
		/// <returns>False if there wasn't enough data for an <see cref="T:System.UInt64" />.</returns>
		// Token: 0x060001B5 RID: 437 RVA: 0x0000A0C8 File Offset: 0x000082C8
		public static bool TryReadBigEndian(this SequenceReader<byte> reader, out ulong value)
		{
			long num;
			if (ref reader.TryReadBigEndian(out num))
			{
				value = (ulong)num;
				return true;
			}
			value = 0UL;
			return false;
		}

		// Token: 0x060001B6 RID: 438 RVA: 0x0000A0E9 File Offset: 0x000082E9
		private static bool TryReadReverseEndianness(ref SequenceReader<byte> reader, out long value)
		{
			if (ref reader.TryRead(out value))
			{
				value = BinaryPrimitives.ReverseEndianness(value);
				return true;
			}
			return false;
		}

		/// <summary>
		/// Reads a <see cref="T:System.Single" /> as big endian.
		/// </summary>
		/// <returns>False if there wasn't enough data for a <see cref="T:System.Single" />.</returns>
		// Token: 0x060001B7 RID: 439 RVA: 0x0000A100 File Offset: 0x00008300
		public unsafe static bool TryReadBigEndian(this SequenceReader<byte> reader, out float value)
		{
			int num;
			if (ref reader.TryReadBigEndian(out num))
			{
				value = *(float*)(&num);
				return true;
			}
			value = 0f;
			return false;
		}

		/// <summary>
		/// Reads a <see cref="T:System.Double" /> as big endian.
		/// </summary>
		/// <returns>False if there wasn't enough data for a <see cref="T:System.Double" />.</returns>
		// Token: 0x060001B8 RID: 440 RVA: 0x0000A128 File Offset: 0x00008328
		public unsafe static bool TryReadBigEndian(this SequenceReader<byte> reader, out double value)
		{
			long num;
			if (ref reader.TryReadBigEndian(out num))
			{
				value = *(double*)(&num);
				return true;
			}
			value = 0.0;
			return false;
		}
	}
}
