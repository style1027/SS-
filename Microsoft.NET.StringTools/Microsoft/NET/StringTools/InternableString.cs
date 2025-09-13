using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace Microsoft.NET.StringTools
{
	/// <summary>
	/// Represents a string that can be converted to System.String with interning, i.e. by returning an existing string if it has been seen before
	/// and is still tracked in the intern table.
	/// </summary>
	// Token: 0x02000005 RID: 5
	[NullableContext(1)]
	[Nullable(0)]
	internal ref struct InternableString
	{
		/// <summary>
		/// Constructs a new InternableString wrapping the given <see cref="T:System.ReadOnlySpan`1" />.
		/// </summary>
		/// <param name="span">The span to wrap.</param>
		/// <remarks>
		/// When wrapping a span representing an entire System.String, use Internable(string) for optimum performance.
		/// </remarks>
		// Token: 0x06000005 RID: 5 RVA: 0x0000208E File Offset: 0x0000028E
		[NullableContext(0)]
		internal InternableString(ReadOnlySpan<char> span)
		{
			this._inlineSpan = span;
			this._spans = null;
			this.Length = span.Length;
		}

		/// <summary>
		/// Constructs a new InternableString wrapping the given string.
		/// </summary>
		/// <param name="str">The string to wrap, must be non-null.</param>
		// Token: 0x06000006 RID: 6 RVA: 0x000020AB File Offset: 0x000002AB
		internal InternableString(string str)
		{
			if (str == null)
			{
				throw new ArgumentNullException("str");
			}
			this._inlineSpan = str.AsSpan();
			this._spans = null;
			this.Length = str.Length;
		}

		/// <summary>
		/// Constructs a new InternableString wrapping the given SpanBasedStringBuilder.
		/// </summary>
		// Token: 0x06000007 RID: 7 RVA: 0x000020DA File Offset: 0x000002DA
		internal InternableString(SpanBasedStringBuilder stringBuilder)
		{
			this._inlineSpan = default(ReadOnlySpan<char>);
			this._spans = stringBuilder.Spans;
			this.Length = stringBuilder.Length;
		}

		/// <summary>
		/// Gets the length of the string.
		/// </summary>
		// Token: 0x17000001 RID: 1
		// (get) Token: 0x06000008 RID: 8 RVA: 0x00002100 File Offset: 0x00000300
		// (set) Token: 0x06000009 RID: 9 RVA: 0x00002108 File Offset: 0x00000308
		public int Length { readonly get; private set; }

		/// <summary>
		/// Creates a new enumerator for enumerating characters in this string. Does not allocate.
		/// </summary>
		/// <returns>The enumerator.</returns>
		// Token: 0x0600000A RID: 10 RVA: 0x00002111 File Offset: 0x00000311
		public InternableString.Enumerator GetEnumerator()
		{
			return new InternableString.Enumerator(ref this);
		}

		/// <summary>
		/// Returns true if the string is equal to another string by ordinal comparison.
		/// </summary>
		/// <param name="other">Another string.</param>
		/// <returns>True if this string is equal to <paramref name="other" />.</returns>
		// Token: 0x0600000B RID: 11 RVA: 0x0000211C File Offset: 0x0000031C
		public bool Equals(string other)
		{
			if (other.Length != this.Length)
			{
				return false;
			}
			if (this._inlineSpan.SequenceCompareTo(other.AsSpan(0, this._inlineSpan.Length)) != 0)
			{
				return false;
			}
			if (this._spans != null)
			{
				int otherStart = this._inlineSpan.Length;
				foreach (ReadOnlyMemory<char> span in this._spans)
				{
					if (span.Span.SequenceCompareTo(other.AsSpan(otherStart, span.Length)) != 0)
					{
						return false;
					}
					otherStart += span.Length;
				}
				return true;
			}
			return true;
		}

		/// <summary>
		/// Returns a System.String representing this string. Allocates memory unless this InternableString was created by wrapping a
		/// System.String in which case the original string is returned.
		/// </summary>
		/// <returns>The string.</returns>
		// Token: 0x0600000C RID: 12 RVA: 0x000021DC File Offset: 0x000003DC
		public unsafe string ExpensiveConvertToString()
		{
			if (this.Length == 0)
			{
				return string.Empty;
			}
			if (this._inlineSpan.Length == this.Length)
			{
				return this._inlineSpan.ToString();
			}
			if (this._inlineSpan.IsEmpty)
			{
				List<ReadOnlyMemory<char>> spans = this._spans;
				int? num = (spans != null) ? new int?(spans[0].Length) : null;
				int length = this.Length;
				if (num.GetValueOrDefault() == length & num != null)
				{
					return this._spans[0].ToString();
				}
			}
			string result = new string('\0', this.Length);
			fixed (string text = result)
			{
				char* resultPtr = text;
				if (resultPtr != null)
				{
					resultPtr += RuntimeHelpers.OffsetToStringData / 2;
				}
				char* destPtr = resultPtr;
				if (!this._inlineSpan.IsEmpty)
				{
					fixed (char* ptr = this._inlineSpan.GetPinnableReference())
					{
						char* sourcePtr = ptr;
						Unsafe.CopyBlockUnaligned((void*)destPtr, (void*)sourcePtr, (uint)(2 * this._inlineSpan.Length));
					}
					destPtr += this._inlineSpan.Length;
				}
				if (this._spans != null)
				{
					foreach (ReadOnlyMemory<char> span in this._spans)
					{
						if (!span.IsEmpty)
						{
							try
							{
								fixed (char* ptr = span.Span.GetPinnableReference())
								{
									char* sourcePtr2 = ptr;
									Unsafe.CopyBlockUnaligned((void*)destPtr, (void*)sourcePtr2, (uint)(2 * span.Length));
								}
							}
							finally
							{
								char* ptr = null;
							}
							destPtr += span.Length;
						}
					}
				}
				if (destPtr != resultPtr + this.Length)
				{
					throw new InvalidOperationException(string.Format("Length of {0} does not match the sum of span lengths of {1}.", this.Length, (long)(destPtr - resultPtr)));
				}
			}
			return result;
		}

		/// <summary>
		/// Returns true if this InternableString wraps a System.String and the same System.String is passed as the argument.
		/// </summary>
		/// <param name="str">The string to compare to.</param>
		/// <returns>True is this instance wraps the given string.</returns>
		// Token: 0x0600000D RID: 13 RVA: 0x000023D8 File Offset: 0x000005D8
		public bool ReferenceEquals(string str)
		{
			if (this._inlineSpan.Length == this.Length)
			{
				return this._inlineSpan == str.AsSpan();
			}
			if (this._inlineSpan.IsEmpty)
			{
				List<ReadOnlyMemory<char>> spans = this._spans;
				if (spans != null && spans.Count == 1 && this._spans[0].Length == this.Length)
				{
					return this._spans[0].Span == str.AsSpan();
				}
			}
			return false;
		}

		/// <summary>
		/// Converts this instance to a System.String while first searching for a match in the intern table.
		/// </summary>
		/// <remarks>
		/// May allocate depending on whether the string has already been interned.
		/// </remarks>
		// Token: 0x0600000E RID: 14 RVA: 0x0000246B File Offset: 0x0000066B
		public override string ToString()
		{
			return WeakStringCacheInterner.Instance.InternableToString(ref this);
		}

		/// <summary>
		/// Implements the simple yet very decently performing djb2-like hash function (xor version) as inspired by
		/// https://github.com/dotnet/runtime/blob/6262ae8e6a33abac569ab6086cdccc470c810ea4/src/libraries/System.Private.CoreLib/src/System/String.Comparison.cs#L810-L840
		/// </summary>
		/// <returns>A stable hashcode of the string represented by this instance.</returns>
		/// <remarks>
		/// Unlike the BCL method, this implementation works only on two characters at a time to cut on the complexity with
		/// characters that feed into the same operation but straddle multiple spans. Note that it must return the same value for
		/// a given string regardless of how it's split into spans (e.g. { "AB" } and { "A", "B" } have the same hash code).
		/// </remarks>
		// Token: 0x0600000F RID: 15 RVA: 0x00002478 File Offset: 0x00000678
		public unsafe override int GetHashCode()
		{
			uint hash = 352654597U;
			bool hashedOddNumberOfCharacters = false;
			fixed (char* ptr = this._inlineSpan.GetPinnableReference())
			{
				char* ptr;
				hash = InternableString.GetHashCodeHelper(ptr, this._inlineSpan.Length, hash, ref hashedOddNumberOfCharacters);
			}
			if (this._spans != null)
			{
				foreach (ReadOnlyMemory<char> span in this._spans)
				{
					try
					{
						fixed (char* ptr = span.Span.GetPinnableReference())
						{
							hash = InternableString.GetHashCodeHelper(ptr, span.Length, hash, ref hashedOddNumberOfCharacters);
						}
					}
					finally
					{
						char* ptr = null;
					}
				}
			}
			return (int)hash;
		}

		/// <summary>
		/// Hashes a memory block specified by a pointer and length.
		/// </summary>
		/// <param name="charPtr">Pointer to the first character.</param>
		/// <param name="length">Number of characters at <paramref name="charPtr" />.</param>
		/// <param name="hash">The running hash code.</param>
		/// <param name="hashedOddNumberOfCharacters">True if the incoming <paramref name="hash" /> was calculated from an odd number of characters.</param>
		/// <returns>The updated running hash code (not passed as a ref parameter to play nicely with JIT optimizations).</returns>
		// Token: 0x06000010 RID: 16 RVA: 0x00002530 File Offset: 0x00000730
		[NullableContext(0)]
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private unsafe static uint GetHashCodeHelper(char* charPtr, int length, uint hash, ref bool hashedOddNumberOfCharacters)
		{
			if (hashedOddNumberOfCharacters && length > 0)
			{
				hash ^= (uint)(BitConverter.IsLittleEndian ? ((uint)(*charPtr) << 16) : (*charPtr));
				length--;
				charPtr++;
				hashedOddNumberOfCharacters = false;
			}
			uint* ptr = (uint*)charPtr;
			while (length >= 2)
			{
				length -= 2;
				hash = (InternableString.RotateLeft(hash, 5) + hash ^ *ptr);
				ptr++;
			}
			if (length > 0)
			{
				hash = (InternableString.RotateLeft(hash, 5) + hash ^ (uint)(BitConverter.IsLittleEndian ? ((int)(*(ushort*)ptr)) : ((int)(*(ushort*)ptr) << 16)));
				hashedOddNumberOfCharacters = true;
			}
			return hash;
		}

		/// <summary>
		/// Rotates an integer by the specified number of bits.
		/// </summary>
		/// <param name="value">The value to rotate.</param>
		/// <param name="offset">The number of bits.</param>
		/// <returns>The rotated value.</returns>
		// Token: 0x06000011 RID: 17 RVA: 0x000025A9 File Offset: 0x000007A9
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private static uint RotateLeft(uint value, int offset)
		{
			return value << offset | value >> 32 - offset;
		}

		/// <summary>
		/// The span held by this struct, inline to be able to represent <see cref="T:System.ReadOnlySpan`1" />. May be empty.
		/// </summary>
		// Token: 0x04000003 RID: 3
		[Nullable(0)]
		private readonly ReadOnlySpan<char> _inlineSpan;

		/// <summary>
		/// Additional spans held by this struct. May be null.
		/// </summary>
		// Token: 0x04000004 RID: 4
		[Nullable(new byte[]
		{
			2,
			0
		})]
		private List<ReadOnlyMemory<char>> _spans;

		/// <summary>
		/// Enumerator for the top-level struct. Enumerates characters of the string.
		/// </summary>
		// Token: 0x0200000A RID: 10
		[NullableContext(0)]
		public ref struct Enumerator
		{
			// Token: 0x06000037 RID: 55 RVA: 0x00002F68 File Offset: 0x00001168
			internal Enumerator(ref InternableString str)
			{
				this._string = str;
				this._spanIndex = -1;
				this._charIndex = -1;
			}

			/// <summary>
			/// Returns the current character.
			/// </summary>
			// Token: 0x17000005 RID: 5
			// (get) Token: 0x06000038 RID: 56 RVA: 0x00002F84 File Offset: 0x00001184
			public ref readonly char Current
			{
				get
				{
					if (this._spanIndex == -1)
					{
						return this._string._inlineSpan[this._charIndex];
					}
					return this._string._spans[this._spanIndex].Span[this._charIndex];
				}
			}

			/// <summary>
			/// Moves to the next character.
			/// </summary>
			/// <returns>True if there is another character, false if the enumerator reached the end.</returns>
			// Token: 0x06000039 RID: 57 RVA: 0x00002FE0 File Offset: 0x000011E0
			public bool MoveNext()
			{
				int newCharIndex = this._charIndex + 1;
				if (this._spanIndex == -1)
				{
					if (newCharIndex < this._string._inlineSpan.Length)
					{
						this._charIndex = newCharIndex;
						return true;
					}
					this._spanIndex = 0;
					newCharIndex = 0;
				}
				if (this._string._spans != null)
				{
					while (this._spanIndex < this._string._spans.Count)
					{
						if (newCharIndex < this._string._spans[this._spanIndex].Length)
						{
							this._charIndex = newCharIndex;
							return true;
						}
						this._spanIndex++;
						newCharIndex = 0;
					}
				}
				return false;
			}

			/// <summary>
			/// The InternableString being enumerated.
			/// </summary>
			// Token: 0x04000013 RID: 19
			private InternableString _string;

			/// <summary>
			/// Index of the current span, -1 represents the inline span.
			/// </summary>
			// Token: 0x04000014 RID: 20
			private int _spanIndex;

			/// <summary>
			/// Index of the current character in the current span, -1 if MoveNext has not been called yet.
			/// </summary>
			// Token: 0x04000015 RID: 21
			private int _charIndex;
		}
	}
}
