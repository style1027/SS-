using System;
using System.Buffers;
using System.ComponentModel;

namespace MessagePack.Internal
{
	/// <summary>
	/// Helpers for generated code.
	/// </summary>
	/// <remarks>
	/// This code is used by dynamically generated code as well as AOT generated code,
	/// and thus must be public for the "C# generated and compiled into saved assembly" scenario.
	/// </remarks>
	// Token: 0x02000052 RID: 82
	[EditorBrowsable(EditorBrowsableState.Never)]
	public static class CodeGenHelpers
	{
		/// <summary>
		/// Gets the messagepack encoding for a given string.
		/// </summary>
		/// <param name="value">The string to encode.</param>
		/// <returns>The messagepack encoding for <paramref name="value" />, including messagepack header and UTF-8 bytes.</returns>
		// Token: 0x06000292 RID: 658 RVA: 0x0000F5A4 File Offset: 0x0000D7A4
		public static byte[] GetEncodedStringBytes(string value)
		{
			int byteCount = StringEncoding.UTF8.GetByteCount(value);
			byte[] array4;
			checked
			{
				if (byteCount <= 31)
				{
					byte[] array = new byte[byteCount + 1];
					array[0] = (byte)(160 | byteCount);
					StringEncoding.UTF8.GetBytes(value, 0, value.Length, array, 1);
					return array;
				}
				if (byteCount <= 255)
				{
					byte[] array2 = new byte[byteCount + 2];
					array2[0] = 217;
					array2[1] = unchecked((byte)byteCount);
					StringEncoding.UTF8.GetBytes(value, 0, value.Length, array2, 2);
					return array2;
				}
				if (byteCount <= 65535)
				{
					byte[] array3 = new byte[byteCount + 3];
					array3[0] = 218;
					unchecked
					{
						array3[1] = (byte)(byteCount >> 8);
						array3[2] = (byte)byteCount;
						StringEncoding.UTF8.GetBytes(value, 0, value.Length, array3, 3);
						return array3;
					}
				}
				array4 = new byte[byteCount + 5];
				array4[0] = 219;
			}
			array4[1] = (byte)(byteCount >> 24);
			array4[2] = (byte)(byteCount >> 16);
			array4[3] = (byte)(byteCount >> 8);
			array4[4] = (byte)byteCount;
			StringEncoding.UTF8.GetBytes(value, 0, value.Length, array4, 5);
			return array4;
		}

		/// <summary>
		/// Gets a single <see cref="T:System.ReadOnlySpan`1" /> containing all bytes in a given <see cref="T:System.Buffers.ReadOnlySequence`1" />.
		/// An array may be allocated if the bytes are not already contiguous in memory.
		/// </summary>
		/// <param name="sequence">The sequence to get a span for.</param>
		/// <returns>The span.</returns>
		// Token: 0x06000293 RID: 659 RVA: 0x0000F6AC File Offset: 0x0000D8AC
		public static ReadOnlySpan<byte> GetSpanFromSequence(in ReadOnlySequence<byte> sequence)
		{
			if (sequence.IsSingleSegment)
			{
				return sequence.First.Span;
			}
			return sequence.ToArray<byte>();
		}

		/// <summary>
		/// Reads a string as a contiguous span of UTF-8 encoded characters.
		/// An array may be allocated if the string is not already contiguous in memory.
		/// </summary>
		/// <param name="reader">The reader to use.</param>
		/// <returns>The span of UTF-8 encoded characters.</returns>
		// Token: 0x06000294 RID: 660 RVA: 0x0000F6DC File Offset: 0x0000D8DC
		public static ReadOnlySpan<byte> ReadStringSpan(ref MessagePackReader reader)
		{
			ReadOnlySpan<byte> result;
			if (!reader.TryReadStringSpan(out result))
			{
				ReadOnlySequence<byte>? readOnlySequence = reader.ReadStringSequence();
				return CodeGenHelpers.GetSpanFromSequence(readOnlySequence);
			}
			return result;
		}

		/// <summary>
		/// Creates a <see cref="T:System.Byte" /> array for a given sequence, or <see langword="null" /> if the optional sequence is itself <see langword="null" />.
		/// </summary>
		/// <param name="sequence">The sequence.</param>
		/// <returns>The byte array or <see langword="null" /> .</returns>
		// Token: 0x06000295 RID: 661 RVA: 0x0000F704 File Offset: 0x0000D904
		public static byte[] GetArrayFromNullableSequence(in ReadOnlySequence<byte>? sequence)
		{
			if (sequence == null)
			{
				return null;
			}
			ReadOnlySequence<byte> valueOrDefault = sequence.GetValueOrDefault();
			return valueOrDefault.ToArray<byte>();
		}

		// Token: 0x06000296 RID: 662 RVA: 0x0000F72C File Offset: 0x0000D92C
		private static ReadOnlySpan<byte> GetSpanFromSequence(in ReadOnlySequence<byte>? sequence)
		{
			if (sequence == null)
			{
				return default(ReadOnlySpan<byte>);
			}
			ReadOnlySequence<byte> value = sequence.Value;
			return CodeGenHelpers.GetSpanFromSequence(value);
		}
	}
}
