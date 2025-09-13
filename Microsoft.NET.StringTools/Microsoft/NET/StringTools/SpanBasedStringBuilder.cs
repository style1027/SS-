using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace Microsoft.NET.StringTools
{
	/// <summary>
	/// A StringBuilder replacement that keeps a list of <see cref="T:System.ReadOnlyMemory`1" /> spans making up the intermediate string rather
	/// than a copy of its characters. This has positive impact on both memory (no need to allocate space for the intermediate string)
	/// and time (no need to copy characters to the intermediate string).
	/// </summary>
	/// <remarks>
	/// The <see cref="M:Microsoft.NET.StringTools.SpanBasedStringBuilder.ToString" /> method tries to intern the resulting string without even allocating it if it's already interned.
	/// Use <see cref="M:Microsoft.NET.StringTools.Strings.GetSpanBasedStringBuilder" /> to take advantage of pooling to eliminate allocation overhead of this class.
	/// </remarks>
	// Token: 0x02000006 RID: 6
	public class SpanBasedStringBuilder : IDisposable
	{
		/// <summary>
		/// Internal getter to get the list of spans out of the SpanBasedStringBuilder.
		/// </summary>
		// Token: 0x17000002 RID: 2
		// (get) Token: 0x06000012 RID: 18 RVA: 0x000025BB File Offset: 0x000007BB
		[Nullable(new byte[]
		{
			1,
			0
		})]
		internal List<ReadOnlyMemory<char>> Spans
		{
			[return: Nullable(new byte[]
			{
				1,
				0
			})]
			get
			{
				return this._spans;
			}
		}

		/// <summary>
		/// Constructs a new SpanBasedStringBuilder containing the given string.
		/// </summary>
		/// <param name="str">The string to wrap, must be non-null.</param>
		// Token: 0x06000013 RID: 19 RVA: 0x000025C3 File Offset: 0x000007C3
		[NullableContext(1)]
		public SpanBasedStringBuilder(string str) : this(4)
		{
			if (str == null)
			{
				throw new ArgumentNullException("str");
			}
			this.Append(str);
		}

		/// <summary>
		/// Constructs a new empty SpanBasedStringBuilder with the given expected number of spans.
		/// </summary>
		// Token: 0x06000014 RID: 20 RVA: 0x000025E1 File Offset: 0x000007E1
		public SpanBasedStringBuilder(int capacity = 4)
		{
			this._spans = new List<ReadOnlyMemory<char>>(capacity);
			this.Length = 0;
		}

		/// <summary>
		/// Gets the length of the string.
		/// </summary>
		// Token: 0x17000003 RID: 3
		// (get) Token: 0x06000015 RID: 21 RVA: 0x000025FC File Offset: 0x000007FC
		// (set) Token: 0x06000016 RID: 22 RVA: 0x00002604 File Offset: 0x00000804
		public int Length { get; private set; }

		/// <summary>
		/// Gets the capacity of the SpanBasedStringBuilder in terms of number of spans it can hold without allocating.
		/// </summary>
		// Token: 0x17000004 RID: 4
		// (get) Token: 0x06000017 RID: 23 RVA: 0x0000260D File Offset: 0x0000080D
		public int Capacity
		{
			get
			{
				return this._spans.Capacity;
			}
		}

		/// <summary>
		/// Creates a new enumerator for enumerating characters in this string. Does not allocate.
		/// </summary>
		/// <returns>The enumerator.</returns>
		// Token: 0x06000018 RID: 24 RVA: 0x0000261A File Offset: 0x0000081A
		public SpanBasedStringBuilder.Enumerator GetEnumerator()
		{
			return new SpanBasedStringBuilder.Enumerator(this._spans);
		}

		/// <summary>
		/// Converts this instance to a System.String while first searching for a match in the intern table.
		/// </summary>
		/// <remarks>
		/// May allocate depending on whether the string has already been interned.
		/// </remarks>
		// Token: 0x06000019 RID: 25 RVA: 0x00002628 File Offset: 0x00000828
		[NullableContext(1)]
		public override string ToString()
		{
			return new InternableString(this).ToString();
		}

		/// <summary>
		/// Releases this instance.
		/// </summary>
		// Token: 0x0600001A RID: 26 RVA: 0x00002649 File Offset: 0x00000849
		public void Dispose()
		{
			Strings.ReturnSpanBasedStringBuilder(this);
		}

		/// <summary>
		/// Appends a string.
		/// </summary>
		/// <param name="value">The string to append.</param>
		// Token: 0x0600001B RID: 27 RVA: 0x00002651 File Offset: 0x00000851
		[NullableContext(1)]
		public void Append(string value)
		{
			if (!string.IsNullOrEmpty(value))
			{
				this._spans.Add(value.AsMemory());
				this.Length += value.Length;
			}
		}

		/// <summary>
		/// Appends a substring.
		/// </summary>
		/// <param name="value">The string to append.</param>
		/// <param name="startIndex">The start index of the substring within <paramref name="value" /> to append.</param>
		/// <param name="count">The length of the substring to append.</param>
		// Token: 0x0600001C RID: 28 RVA: 0x0000267F File Offset: 0x0000087F
		[NullableContext(1)]
		public void Append(string value, int startIndex, int count)
		{
			if (value != null)
			{
				if (count > 0)
				{
					this._spans.Add(value.AsMemory(startIndex, count));
					this.Length += count;
					return;
				}
			}
			else if (startIndex != 0 || count != 0)
			{
				throw new ArgumentNullException("value");
			}
		}

		/// <summary>
		/// Appends a character span represented by <see cref="T:System.ReadOnlyMemory`1" />.
		/// </summary>
		/// <param name="span">The character span to append.</param>
		// Token: 0x0600001D RID: 29 RVA: 0x000026BB File Offset: 0x000008BB
		public void Append(ReadOnlyMemory<char> span)
		{
			if (!span.IsEmpty)
			{
				this._spans.Add(span);
				this.Length += span.Length;
			}
		}

		/// <summary>
		/// Removes leading white-space characters from the string.
		/// </summary>
		// Token: 0x0600001E RID: 30 RVA: 0x000026E8 File Offset: 0x000008E8
		public unsafe void TrimStart()
		{
			for (int spanIdx = 0; spanIdx < this._spans.Count; spanIdx++)
			{
				ReadOnlySpan<char> span = this._spans[spanIdx].Span;
				int i = 0;
				while (i < span.Length && char.IsWhiteSpace((char)(*span[i])))
				{
					i++;
				}
				if (i > 0)
				{
					this._spans[spanIdx] = this._spans[spanIdx].Slice(i);
					this.Length -= i;
				}
				if (!this._spans[spanIdx].IsEmpty)
				{
					return;
				}
			}
		}

		/// <summary>
		/// Removes trailing white-space characters from the string.
		/// </summary>
		// Token: 0x0600001F RID: 31 RVA: 0x00002794 File Offset: 0x00000994
		public unsafe void TrimEnd()
		{
			for (int spanIdx = this._spans.Count - 1; spanIdx >= 0; spanIdx--)
			{
				ReadOnlySpan<char> span = this._spans[spanIdx].Span;
				int i = span.Length - 1;
				while (i >= 0 && char.IsWhiteSpace((char)(*span[i])))
				{
					i--;
				}
				if (i + 1 < span.Length)
				{
					this._spans[spanIdx] = this._spans[spanIdx].Slice(0, i + 1);
					this.Length -= span.Length - (i + 1);
				}
				if (!this._spans[spanIdx].IsEmpty)
				{
					return;
				}
			}
		}

		/// <summary>
		/// Removes leading and trailing white-space characters from the string.
		/// </summary>
		// Token: 0x06000020 RID: 32 RVA: 0x00002857 File Offset: 0x00000A57
		public void Trim()
		{
			this.TrimStart();
			this.TrimEnd();
		}

		/// <summary>
		/// Clears this instance making it represent an empty string.
		/// </summary>
		// Token: 0x06000021 RID: 33 RVA: 0x00002865 File Offset: 0x00000A65
		public void Clear()
		{
			this._spans.Clear();
			this.Length = 0;
		}

		/// <summary>
		/// Spans making up the rope.
		/// </summary>
		// Token: 0x04000006 RID: 6
		[Nullable(new byte[]
		{
			1,
			0
		})]
		private readonly List<ReadOnlyMemory<char>> _spans;

		/// <summary>
		/// Enumerator for the top-level class. Enumerates characters of the string.
		/// </summary>
		// Token: 0x0200000B RID: 11
		public struct Enumerator
		{
			// Token: 0x0600003A RID: 58 RVA: 0x00003086 File Offset: 0x00001286
			internal Enumerator([Nullable(new byte[]
			{
				1,
				0
			})] List<ReadOnlyMemory<char>> spans)
			{
				this._spans = spans;
				this._spanIndex = 0;
				this._charIndex = -1;
			}

			/// <summary>
			/// Returns the current character.
			/// </summary>
			// Token: 0x17000006 RID: 6
			// (get) Token: 0x0600003B RID: 59 RVA: 0x000030A0 File Offset: 0x000012A0
			public unsafe readonly char Current
			{
				get
				{
					return (char)(*this._spans[this._spanIndex].Span[this._charIndex]);
				}
			}

			/// <summary>
			/// Moves to the next character.
			/// </summary>
			/// <returns>True if there is another character, false if the enumerator reached the end.</returns>
			// Token: 0x0600003C RID: 60 RVA: 0x000030D8 File Offset: 0x000012D8
			public bool MoveNext()
			{
				int newCharIndex = this._charIndex + 1;
				while (this._spanIndex < this._spans.Count)
				{
					if (newCharIndex < this._spans[this._spanIndex].Length)
					{
						this._charIndex = newCharIndex;
						return true;
					}
					this._spanIndex++;
					newCharIndex = 0;
				}
				return false;
			}

			/// <summary>
			/// The spans being enumerated.
			/// </summary>
			// Token: 0x04000016 RID: 22
			[Nullable(new byte[]
			{
				1,
				0
			})]
			private readonly List<ReadOnlyMemory<char>> _spans;

			/// <summary>
			/// Index of the current span.
			/// </summary>
			// Token: 0x04000017 RID: 23
			private int _spanIndex;

			/// <summary>
			/// Index of the current character in the current span, -1 if MoveNext has not been called yet.
			/// </summary>
			// Token: 0x04000018 RID: 24
			private int _charIndex;
		}
	}
}
