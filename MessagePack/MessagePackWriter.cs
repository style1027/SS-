using System;
using System.Buffers;
using System.Runtime.CompilerServices;
using System.Threading;

namespace MessagePack
{
	/// <summary>
	/// A primitive types writer for the MessagePack format.
	/// </summary>
	/// <remarks>
	/// <see href="https://github.com/msgpack/msgpack/blob/master/spec.md">The MessagePack spec.</see>.
	/// </remarks>
	// Token: 0x02000023 RID: 35
	public ref struct MessagePackWriter
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:MessagePack.MessagePackWriter" /> struct.
		/// </summary>
		/// <param name="writer">The writer to use.</param>
		// Token: 0x06000139 RID: 313 RVA: 0x00007F93 File Offset: 0x00006193
		public MessagePackWriter(IBufferWriter<byte> writer)
		{
			this = default(MessagePackWriter);
			this.writer = new BufferWriter(writer);
			this.OldSpec = false;
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:MessagePack.MessagePackWriter" /> struct.
		/// </summary>
		/// <param name="sequencePool">The pool from which to draw an <see cref="T:System.Buffers.IBufferWriter`1" /> if required..</param>
		/// <param name="array">An array to start with so we can avoid accessing the <paramref name="sequencePool" /> if possible.</param>
		// Token: 0x0600013A RID: 314 RVA: 0x00007FAF File Offset: 0x000061AF
		internal MessagePackWriter(SequencePool sequencePool, byte[] array)
		{
			this = default(MessagePackWriter);
			this.writer = new BufferWriter(sequencePool, array);
			this.OldSpec = false;
		}

		/// <summary>
		/// Gets or sets the cancellation token for this serialization operation.
		/// </summary>
		// Token: 0x17000030 RID: 48
		// (get) Token: 0x0600013B RID: 315 RVA: 0x00007FCC File Offset: 0x000061CC
		// (set) Token: 0x0600013C RID: 316 RVA: 0x00007FD4 File Offset: 0x000061D4
		public CancellationToken CancellationToken { readonly get; set; }

		/// <summary>
		/// Gets or sets a value indicating whether to write in <see href="https://github.com/msgpack/msgpack/blob/master/spec-old.md">old spec</see> compatibility mode.
		/// </summary>
		// Token: 0x17000031 RID: 49
		// (get) Token: 0x0600013D RID: 317 RVA: 0x00007FDD File Offset: 0x000061DD
		// (set) Token: 0x0600013E RID: 318 RVA: 0x00007FE5 File Offset: 0x000061E5
		public bool OldSpec { readonly get; set; }

		/// <summary>
		/// Initializes a new instance of the <see cref="T:MessagePack.MessagePackWriter" /> struct,
		/// with the same settings as this one, but with its own buffer writer.
		/// </summary>
		/// <param name="writer">The writer to use for the new instance.</param>
		/// <returns>The new writer.</returns>
		// Token: 0x0600013F RID: 319 RVA: 0x00007FF0 File Offset: 0x000061F0
		public MessagePackWriter Clone(IBufferWriter<byte> writer)
		{
			return new MessagePackWriter(writer)
			{
				OldSpec = this.OldSpec,
				CancellationToken = this.CancellationToken
			};
		}

		/// <summary>
		/// Ensures everything previously written has been flushed to the underlying <see cref="T:System.Buffers.IBufferWriter`1" />.
		/// </summary>
		// Token: 0x06000140 RID: 320 RVA: 0x00008020 File Offset: 0x00006220
		public void Flush()
		{
			this.writer.Commit();
		}

		/// <summary>
		/// Writes a <see cref="F:MessagePack.MessagePackCode.Nil" /> value.
		/// </summary>
		// Token: 0x06000141 RID: 321 RVA: 0x00008030 File Offset: 0x00006230
		public unsafe void WriteNil()
		{
			*this.writer.GetSpan(1)[0] = 192;
			this.writer.Advance(1);
		}

		/// <summary>
		/// Copies bytes directly into the message pack writer.
		/// </summary>
		/// <param name="rawMessagePackBlock">The span of bytes to copy from.</param>
		// Token: 0x06000142 RID: 322 RVA: 0x00008064 File Offset: 0x00006264
		public void WriteRaw(ReadOnlySpan<byte> rawMessagePackBlock)
		{
			this.writer.Write(rawMessagePackBlock);
		}

		/// <summary>
		/// Copies bytes directly into the message pack writer.
		/// </summary>
		/// <param name="rawMessagePackBlock">The span of bytes to copy from.</param>
		// Token: 0x06000143 RID: 323 RVA: 0x00008074 File Offset: 0x00006274
		public void WriteRaw(in ReadOnlySequence<byte> rawMessagePackBlock)
		{
			foreach (ReadOnlyMemory<byte> readOnlyMemory in rawMessagePackBlock)
			{
				this.writer.Write(readOnlyMemory.Span);
			}
		}

		/// <summary>
		/// Write the length of the next array to be written in the most compact form of
		/// <see cref="F:MessagePack.MessagePackCode.MinFixArray" />,
		/// <see cref="F:MessagePack.MessagePackCode.Array16" />, or
		/// <see cref="F:MessagePack.MessagePackCode.Array32" />.
		/// </summary>
		/// <param name="count">The number of elements that will be written in the array.</param>
		// Token: 0x06000144 RID: 324 RVA: 0x000080AD File Offset: 0x000062AD
		public void WriteArrayHeader(int count)
		{
			this.WriteArrayHeader(checked((uint)count));
		}

		/// <summary>
		/// Write the length of the next array to be written in the most compact form of
		/// <see cref="F:MessagePack.MessagePackCode.MinFixArray" />,
		/// <see cref="F:MessagePack.MessagePackCode.Array16" />, or
		/// <see cref="F:MessagePack.MessagePackCode.Array32" />.
		/// </summary>
		/// <param name="count">The number of elements that will be written in the array.</param>
		// Token: 0x06000145 RID: 325 RVA: 0x000080B8 File Offset: 0x000062B8
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public unsafe void WriteArrayHeader(uint count)
		{
			checked
			{
				if (count <= 15U)
				{
					*this.writer.GetSpan(1)[0] = (byte)(144U | count);
					this.writer.Advance(1);
					return;
				}
				if (count <= 65535U)
				{
					Span<byte> span = this.writer.GetSpan(3);
					*span[0] = 220;
					MessagePackWriter.WriteBigEndian((ushort)count, span.Slice(1));
					this.writer.Advance(3);
					return;
				}
				Span<byte> span2 = this.writer.GetSpan(5);
				*span2[0] = 221;
				MessagePackWriter.WriteBigEndian(count, span2.Slice(1));
				this.writer.Advance(5);
			}
		}

		/// <summary>
		/// Write the length of the next map to be written in the most compact form of
		/// <see cref="F:MessagePack.MessagePackCode.MinFixMap" />,
		/// <see cref="F:MessagePack.MessagePackCode.Map16" />, or
		/// <see cref="F:MessagePack.MessagePackCode.Map32" />.
		/// </summary>
		/// <param name="count">The number of key=value pairs that will be written in the map.</param>
		// Token: 0x06000146 RID: 326 RVA: 0x00008169 File Offset: 0x00006369
		public void WriteMapHeader(int count)
		{
			this.WriteMapHeader(checked((uint)count));
		}

		/// <summary>
		/// Write the length of the next map to be written in the most compact form of
		/// <see cref="F:MessagePack.MessagePackCode.MinFixMap" />,
		/// <see cref="F:MessagePack.MessagePackCode.Map16" />, or
		/// <see cref="F:MessagePack.MessagePackCode.Map32" />.
		/// </summary>
		/// <param name="count">The number of key=value pairs that will be written in the map.</param>
		// Token: 0x06000147 RID: 327 RVA: 0x00008174 File Offset: 0x00006374
		public unsafe void WriteMapHeader(uint count)
		{
			checked
			{
				if (count <= 15U)
				{
					*this.writer.GetSpan(1)[0] = (byte)(128U | count);
					this.writer.Advance(1);
					return;
				}
				if (count <= 65535U)
				{
					Span<byte> span = this.writer.GetSpan(3);
					*span[0] = 222;
					MessagePackWriter.WriteBigEndian((ushort)count, span.Slice(1));
					this.writer.Advance(3);
					return;
				}
				Span<byte> span2 = this.writer.GetSpan(5);
				*span2[0] = 223;
				MessagePackWriter.WriteBigEndian(count, span2.Slice(1));
				this.writer.Advance(5);
			}
		}

		/// <summary>
		/// Writes a <see cref="T:System.Byte" /> value using a 1-byte code when possible, otherwise as <see cref="F:MessagePack.MessagePackCode.UInt8" />.
		/// </summary>
		/// <param name="value">The value.</param>
		// Token: 0x06000148 RID: 328 RVA: 0x00008228 File Offset: 0x00006428
		public unsafe void Write(byte value)
		{
			if (value <= 127)
			{
				*this.writer.GetSpan(1)[0] = value;
				this.writer.Advance(1);
				return;
			}
			this.WriteUInt8(value);
		}

		/// <summary>
		/// Writes a <see cref="T:System.Byte" /> value using <see cref="F:MessagePack.MessagePackCode.UInt8" />.
		/// </summary>
		/// <param name="value">The value.</param>
		// Token: 0x06000149 RID: 329 RVA: 0x00008268 File Offset: 0x00006468
		public unsafe void WriteUInt8(byte value)
		{
			Span<byte> span = this.writer.GetSpan(2);
			*span[0] = 204;
			*span[1] = value;
			this.writer.Advance(2);
		}

		/// <summary>
		/// Writes an 8-bit value using a 1-byte code when possible, otherwise as <see cref="F:MessagePack.MessagePackCode.Int8" />.
		/// </summary>
		/// <param name="value">The value.</param>
		// Token: 0x0600014A RID: 330 RVA: 0x000082A8 File Offset: 0x000064A8
		public unsafe void Write(sbyte value)
		{
			if (value < -32)
			{
				this.WriteInt8(value);
				return;
			}
			*this.writer.GetSpan(1)[0] = (byte)value;
			this.writer.Advance(1);
		}

		/// <summary>
		/// Writes an 8-bit value using <see cref="F:MessagePack.MessagePackCode.Int8" />.
		/// </summary>
		/// <param name="value">The value.</param>
		// Token: 0x0600014B RID: 331 RVA: 0x000082E8 File Offset: 0x000064E8
		public unsafe void WriteInt8(sbyte value)
		{
			Span<byte> span = this.writer.GetSpan(2);
			*span[0] = 208;
			*span[1] = (byte)value;
			this.writer.Advance(2);
		}

		/// <summary>
		/// Writes a <see cref="T:System.UInt16" /> value using a 1-byte code when possible, otherwise as <see cref="F:MessagePack.MessagePackCode.UInt8" /> or <see cref="F:MessagePack.MessagePackCode.UInt16" />.
		/// </summary>
		/// <param name="value">The value.</param>
		// Token: 0x0600014C RID: 332 RVA: 0x00008328 File Offset: 0x00006528
		public unsafe void Write(ushort value)
		{
			if (value <= 127)
			{
				*this.writer.GetSpan(1)[0] = (byte)value;
				this.writer.Advance(1);
				return;
			}
			if (value <= 255)
			{
				Span<byte> span = this.writer.GetSpan(2);
				*span[0] = 204;
				*span[1] = (byte)value;
				this.writer.Advance(2);
				return;
			}
			this.WriteUInt16(value);
		}

		/// <summary>
		/// Writes a <see cref="T:System.UInt16" /> value using <see cref="F:MessagePack.MessagePackCode.UInt16" />.
		/// </summary>
		/// <param name="value">The value.</param>
		// Token: 0x0600014D RID: 333 RVA: 0x000083A4 File Offset: 0x000065A4
		public unsafe void WriteUInt16(ushort value)
		{
			Span<byte> span = this.writer.GetSpan(3);
			*span[0] = 205;
			MessagePackWriter.WriteBigEndian(value, span.Slice(1));
			this.writer.Advance(3);
		}

		/// <summary>
		/// Writes a <see cref="T:System.Int16" /> using a built-in 1-byte code when within specific MessagePack-supported ranges,
		/// or the most compact of
		/// <see cref="F:MessagePack.MessagePackCode.UInt8" />,
		/// <see cref="F:MessagePack.MessagePackCode.UInt16" />,
		/// <see cref="F:MessagePack.MessagePackCode.Int8" />, or
		/// <see cref="F:MessagePack.MessagePackCode.Int16" />.
		/// </summary>
		/// <param name="value">The value to write.</param>
		// Token: 0x0600014E RID: 334 RVA: 0x000083E8 File Offset: 0x000065E8
		public unsafe void Write(short value)
		{
			if (value >= 0)
			{
				this.Write(checked((ushort)value));
				return;
			}
			if (value >= -32)
			{
				*this.writer.GetSpan(1)[0] = (byte)value;
				this.writer.Advance(1);
				return;
			}
			if (value >= -128)
			{
				Span<byte> span = this.writer.GetSpan(2);
				*span[0] = 208;
				*span[1] = (byte)value;
				this.writer.Advance(2);
				return;
			}
			this.WriteInt16(value);
		}

		/// <summary>
		/// Writes a <see cref="T:System.Int16" /> using <see cref="F:MessagePack.MessagePackCode.Int16" />.
		/// </summary>
		/// <param name="value">The value to write.</param>
		// Token: 0x0600014F RID: 335 RVA: 0x0000846C File Offset: 0x0000666C
		public unsafe void WriteInt16(short value)
		{
			Span<byte> span = this.writer.GetSpan(3);
			*span[0] = 209;
			MessagePackWriter.WriteBigEndian(value, span.Slice(1));
			this.writer.Advance(3);
		}

		/// <summary>
		/// Writes an <see cref="T:System.UInt32" /> using a built-in 1-byte code when within specific MessagePack-supported ranges,
		/// or the most compact of
		/// <see cref="F:MessagePack.MessagePackCode.UInt8" />,
		/// <see cref="F:MessagePack.MessagePackCode.UInt16" />, or
		/// <see cref="F:MessagePack.MessagePackCode.UInt32" />.
		/// </summary>
		/// <param name="value">The value to write.</param>
		// Token: 0x06000150 RID: 336 RVA: 0x000084B0 File Offset: 0x000066B0
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public unsafe void Write(uint value)
		{
			if (value <= 127U)
			{
				*this.writer.GetSpan(1)[0] = (byte)value;
				this.writer.Advance(1);
				return;
			}
			if (value <= 255U)
			{
				Span<byte> span = this.writer.GetSpan(2);
				*span[0] = 204;
				*span[1] = (byte)value;
				this.writer.Advance(2);
				return;
			}
			if (value <= 65535U)
			{
				Span<byte> span2 = this.writer.GetSpan(3);
				*span2[0] = 205;
				MessagePackWriter.WriteBigEndian(checked((ushort)value), span2.Slice(1));
				this.writer.Advance(3);
				return;
			}
			this.WriteUInt32(value);
		}

		/// <summary>
		/// Writes an <see cref="T:System.UInt32" /> using <see cref="F:MessagePack.MessagePackCode.UInt32" />.
		/// </summary>
		/// <param name="value">The value to write.</param>
		// Token: 0x06000151 RID: 337 RVA: 0x00008568 File Offset: 0x00006768
		public unsafe void WriteUInt32(uint value)
		{
			Span<byte> span = this.writer.GetSpan(5);
			*span[0] = 206;
			MessagePackWriter.WriteBigEndian(value, span.Slice(1));
			this.writer.Advance(5);
		}

		/// <summary>
		/// Writes an <see cref="T:System.Int32" /> using a built-in 1-byte code when within specific MessagePack-supported ranges,
		/// or the most compact of
		/// <see cref="F:MessagePack.MessagePackCode.UInt8" />,
		/// <see cref="F:MessagePack.MessagePackCode.UInt16" />,
		/// <see cref="F:MessagePack.MessagePackCode.UInt32" />,
		/// <see cref="F:MessagePack.MessagePackCode.Int8" />,
		/// <see cref="F:MessagePack.MessagePackCode.Int16" />,
		/// <see cref="F:MessagePack.MessagePackCode.Int32" />.
		/// </summary>
		/// <param name="value">The value to write.</param>
		// Token: 0x06000152 RID: 338 RVA: 0x000085AC File Offset: 0x000067AC
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public unsafe void Write(int value)
		{
			if (value >= 0)
			{
				this.Write(checked((uint)value));
				return;
			}
			if (value >= -32)
			{
				*this.writer.GetSpan(1)[0] = (byte)value;
				this.writer.Advance(1);
				return;
			}
			if (value >= -128)
			{
				Span<byte> span = this.writer.GetSpan(2);
				*span[0] = 208;
				*span[1] = (byte)value;
				this.writer.Advance(2);
				return;
			}
			if (value >= -32768)
			{
				Span<byte> span2 = this.writer.GetSpan(3);
				*span2[0] = 209;
				MessagePackWriter.WriteBigEndian(checked((short)value), span2.Slice(1));
				this.writer.Advance(3);
				return;
			}
			this.WriteInt32(value);
		}

		/// <summary>
		/// Writes an <see cref="T:System.Int32" /> using <see cref="F:MessagePack.MessagePackCode.Int32" />.
		/// </summary>
		/// <param name="value">The value to write.</param>
		// Token: 0x06000153 RID: 339 RVA: 0x00008670 File Offset: 0x00006870
		public unsafe void WriteInt32(int value)
		{
			Span<byte> span = this.writer.GetSpan(5);
			*span[0] = 210;
			MessagePackWriter.WriteBigEndian(value, span.Slice(1));
			this.writer.Advance(5);
		}

		/// <summary>
		/// Writes an <see cref="T:System.UInt64" /> using a built-in 1-byte code when within specific MessagePack-supported ranges,
		/// or the most compact of
		/// <see cref="F:MessagePack.MessagePackCode.UInt8" />,
		/// <see cref="F:MessagePack.MessagePackCode.UInt16" />,
		/// <see cref="F:MessagePack.MessagePackCode.UInt32" />,
		/// <see cref="F:MessagePack.MessagePackCode.Int8" />,
		/// <see cref="F:MessagePack.MessagePackCode.Int16" />,
		/// <see cref="F:MessagePack.MessagePackCode.Int32" />.
		/// </summary>
		/// <param name="value">The value to write.</param>
		// Token: 0x06000154 RID: 340 RVA: 0x000086B4 File Offset: 0x000068B4
		public unsafe void Write(ulong value)
		{
			if (value <= 127UL)
			{
				*this.writer.GetSpan(1)[0] = (byte)value;
				this.writer.Advance(1);
				return;
			}
			if (value <= 255UL)
			{
				Span<byte> span = this.writer.GetSpan(2);
				*span[0] = 204;
				*span[1] = (byte)value;
				this.writer.Advance(2);
				return;
			}
			if (value <= 65535UL)
			{
				Span<byte> span2 = this.writer.GetSpan(3);
				*span2[0] = 205;
				MessagePackWriter.WriteBigEndian(checked((ushort)value), span2.Slice(1));
				this.writer.Advance(3);
				return;
			}
			if (value <= (ulong)-1)
			{
				Span<byte> span3 = this.writer.GetSpan(5);
				*span3[0] = 206;
				MessagePackWriter.WriteBigEndian(checked((uint)value), span3.Slice(1));
				this.writer.Advance(5);
				return;
			}
			this.WriteUInt64(value);
		}

		/// <summary>
		/// Writes an <see cref="T:System.UInt64" /> using <see cref="F:MessagePack.MessagePackCode.Int32" />.
		/// </summary>
		/// <param name="value">The value to write.</param>
		// Token: 0x06000155 RID: 341 RVA: 0x000087AC File Offset: 0x000069AC
		public unsafe void WriteUInt64(ulong value)
		{
			Span<byte> span = this.writer.GetSpan(9);
			*span[0] = 207;
			MessagePackWriter.WriteBigEndian(value, span.Slice(1));
			this.writer.Advance(9);
		}

		/// <summary>
		/// Writes an <see cref="T:System.Int64" /> using a built-in 1-byte code when within specific MessagePack-supported ranges,
		/// or the most compact of
		/// <see cref="F:MessagePack.MessagePackCode.UInt8" />,
		/// <see cref="F:MessagePack.MessagePackCode.UInt16" />,
		/// <see cref="F:MessagePack.MessagePackCode.UInt32" />,
		/// <see cref="F:MessagePack.MessagePackCode.UInt64" />,
		/// <see cref="F:MessagePack.MessagePackCode.Int8" />,
		/// <see cref="F:MessagePack.MessagePackCode.Int16" />,
		/// <see cref="F:MessagePack.MessagePackCode.Int32" />,
		/// <see cref="F:MessagePack.MessagePackCode.Int64" />.
		/// </summary>
		/// <param name="value">The value to write.</param>
		// Token: 0x06000156 RID: 342 RVA: 0x000087F0 File Offset: 0x000069F0
		public unsafe void Write(long value)
		{
			if (value >= 0L)
			{
				this.Write(checked((ulong)value));
				return;
			}
			if (value >= -32L)
			{
				*this.writer.GetSpan(1)[0] = (byte)value;
				this.writer.Advance(1);
				return;
			}
			if (value >= -128L)
			{
				Span<byte> span = this.writer.GetSpan(2);
				*span[0] = 208;
				*span[1] = (byte)value;
				this.writer.Advance(2);
				return;
			}
			checked
			{
				if (value >= -32768L)
				{
					Span<byte> span2 = this.writer.GetSpan(3);
					*span2[0] = 209;
					MessagePackWriter.WriteBigEndian((short)value, span2.Slice(1));
					this.writer.Advance(3);
					return;
				}
				if (value >= -2147483648L)
				{
					Span<byte> span3 = this.writer.GetSpan(5);
					*span3[0] = 210;
					MessagePackWriter.WriteBigEndian((int)value, span3.Slice(1));
					this.writer.Advance(5);
					return;
				}
				this.WriteInt64(value);
			}
		}

		/// <summary>
		/// Writes a <see cref="T:System.Int64" /> using <see cref="F:MessagePack.MessagePackCode.Int64" />.
		/// </summary>
		/// <param name="value">The value to write.</param>
		// Token: 0x06000157 RID: 343 RVA: 0x000088F8 File Offset: 0x00006AF8
		public unsafe void WriteInt64(long value)
		{
			Span<byte> span = this.writer.GetSpan(9);
			*span[0] = 211;
			MessagePackWriter.WriteBigEndian(value, span.Slice(1));
			this.writer.Advance(9);
		}

		/// <summary>
		/// Writes a <see cref="T:System.Boolean" /> value using either <see cref="F:MessagePack.MessagePackCode.True" /> or <see cref="F:MessagePack.MessagePackCode.False" />.
		/// </summary>
		/// <param name="value">The value.</param>
		// Token: 0x06000158 RID: 344 RVA: 0x0000893C File Offset: 0x00006B3C
		public unsafe void Write(bool value)
		{
			*this.writer.GetSpan(1)[0] = (value ? 195 : 194);
			this.writer.Advance(1);
		}

		/// <summary>
		/// Writes a <see cref="T:System.Char" /> value using a 1-byte code when possible, otherwise as <see cref="F:MessagePack.MessagePackCode.UInt8" /> or <see cref="F:MessagePack.MessagePackCode.UInt16" />.
		/// </summary>
		/// <param name="value">The value.</param>
		// Token: 0x06000159 RID: 345 RVA: 0x0000897A File Offset: 0x00006B7A
		public void Write(char value)
		{
			this.Write((ushort)value);
		}

		/// <summary>
		/// Writes a <see cref="F:MessagePack.MessagePackCode.Float32" /> value.
		/// </summary>
		/// <param name="value">The value.</param>
		// Token: 0x0600015A RID: 346 RVA: 0x00008984 File Offset: 0x00006B84
		public unsafe void Write(float value)
		{
			Span<byte> span = this.writer.GetSpan(5);
			*span[0] = 202;
			MessagePackWriter.WriteBigEndian(value, span.Slice(1));
			this.writer.Advance(5);
		}

		/// <summary>
		/// Writes a <see cref="F:MessagePack.MessagePackCode.Float64" /> value.
		/// </summary>
		/// <param name="value">The value.</param>
		// Token: 0x0600015B RID: 347 RVA: 0x000089C8 File Offset: 0x00006BC8
		public unsafe void Write(double value)
		{
			Span<byte> span = this.writer.GetSpan(9);
			*span[0] = 203;
			MessagePackWriter.WriteBigEndian(value, span.Slice(1));
			this.writer.Advance(9);
		}

		/// <summary>
		/// Writes a <see cref="T:System.DateTime" /> using the message code <see cref="F:MessagePack.ReservedMessagePackExtensionTypeCode.DateTime" />.
		/// </summary>
		/// <param name="dateTime">The value to write.</param>
		/// <exception cref="T:System.NotSupportedException">Thrown when <see cref="P:MessagePack.MessagePackWriter.OldSpec" /> is true because the old spec does not define a <see cref="T:System.DateTime" /> format.</exception>
		// Token: 0x0600015C RID: 348 RVA: 0x00008A0C File Offset: 0x00006C0C
		public unsafe void Write(DateTime dateTime)
		{
			if (this.OldSpec)
			{
				throw new NotSupportedException("The MsgPack spec does not define a format for DateTime in OldSpec mode. Turn off OldSpec mode or use NativeDateTimeFormatter.");
			}
			if (dateTime.Kind == DateTimeKind.Local)
			{
				dateTime = dateTime.ToUniversalTime();
			}
			checked
			{
				long num = dateTime.Ticks / 10000000L - 62135596800L;
				long num2 = dateTime.Ticks % 10000000L * 100L;
				if (num >> 34 != 0L)
				{
					Span<byte> span = this.writer.GetSpan(15);
					*span[0] = 199;
					*span[1] = 12;
					*span[2] = byte.MaxValue;
					MessagePackWriter.WriteBigEndian((uint)num2, span.Slice(3));
					MessagePackWriter.WriteBigEndian(num, span.Slice(7));
					this.writer.Advance(15);
					return;
				}
				ulong num3 = (ulong)(num2 << 34 | num);
				if ((num3 & 18446744069414584320UL) == 0UL)
				{
					uint value = (uint)num3;
					Span<byte> span2 = this.writer.GetSpan(6);
					*span2[0] = 214;
					*span2[1] = byte.MaxValue;
					MessagePackWriter.WriteBigEndian(value, span2.Slice(2));
					this.writer.Advance(6);
					return;
				}
				Span<byte> span3 = this.writer.GetSpan(10);
				*span3[0] = 215;
				*span3[1] = byte.MaxValue;
				MessagePackWriter.WriteBigEndian(num3, span3.Slice(2));
				this.writer.Advance(10);
			}
		}

		/// <summary>
		/// Writes a <see cref="T:System.Byte" />[], prefixed with a length encoded as the smallest fitting from:
		/// <see cref="F:MessagePack.MessagePackCode.Bin8" />,
		/// <see cref="F:MessagePack.MessagePackCode.Bin16" />,
		/// <see cref="F:MessagePack.MessagePackCode.Bin32" />,
		/// or <see cref="F:MessagePack.MessagePackCode.Nil" /> if <paramref name="src" /> is <c>null</c>.
		/// </summary>
		/// <param name="src">The array of bytes to write. May be <c>null</c>.</param>
		// Token: 0x0600015D RID: 349 RVA: 0x00008B74 File Offset: 0x00006D74
		public void Write(byte[] src)
		{
			if (src == null)
			{
				this.WriteNil();
				return;
			}
			this.Write(src.AsSpan<byte>());
		}

		/// <summary>
		/// Writes a span of bytes, prefixed with a length encoded as the smallest fitting from:
		/// <see cref="F:MessagePack.MessagePackCode.Bin8" />,
		/// <see cref="F:MessagePack.MessagePackCode.Bin16" />, or
		/// <see cref="F:MessagePack.MessagePackCode.Bin32" />.
		/// </summary>
		/// <param name="src">The span of bytes to write.</param>
		/// <remarks>
		/// When <see cref="P:MessagePack.MessagePackWriter.OldSpec" /> is <c>true</c>, the msgpack code used is <see cref="F:MessagePack.MessagePackCode.Str8" />, <see cref="F:MessagePack.MessagePackCode.Str16" /> or <see cref="F:MessagePack.MessagePackCode.Str32" /> instead.
		/// </remarks>
		// Token: 0x0600015E RID: 350 RVA: 0x00008B94 File Offset: 0x00006D94
		public void Write(ReadOnlySpan<byte> src)
		{
			int length = src.Length;
			this.WriteBinHeader(length);
			Span<byte> span = this.writer.GetSpan(length);
			src.CopyTo(span);
			this.writer.Advance(length);
		}

		/// <summary>
		/// Writes a sequence of bytes, prefixed with a length encoded as the smallest fitting from:
		/// <see cref="F:MessagePack.MessagePackCode.Bin8" />,
		/// <see cref="F:MessagePack.MessagePackCode.Bin16" />, or
		/// <see cref="F:MessagePack.MessagePackCode.Bin32" />.
		/// </summary>
		/// <param name="src">The span of bytes to write.</param>
		/// <remarks>
		/// When <see cref="P:MessagePack.MessagePackWriter.OldSpec" /> is <c>true</c>, the msgpack code used is <see cref="F:MessagePack.MessagePackCode.Str8" />, <see cref="F:MessagePack.MessagePackCode.Str16" /> or <see cref="F:MessagePack.MessagePackCode.Str32" /> instead.
		/// </remarks>
		// Token: 0x0600015F RID: 351 RVA: 0x00008BD4 File Offset: 0x00006DD4
		public void Write(in ReadOnlySequence<byte> src)
		{
			int num = checked((int)src.Length);
			this.WriteBinHeader(num);
			Span<byte> span = this.writer.GetSpan(num);
			src.CopyTo(span);
			this.writer.Advance(num);
		}

		/// <summary>
		/// Writes the header that precedes a raw binary sequence with a length encoded as the smallest fitting from:
		/// <see cref="F:MessagePack.MessagePackCode.Bin8" />,
		/// <see cref="F:MessagePack.MessagePackCode.Bin16" />, or
		/// <see cref="F:MessagePack.MessagePackCode.Bin32" />.
		/// </summary>
		/// <param name="length">The length of bytes that will be written next.</param>
		/// <remarks>
		/// <para>
		/// The caller should use <see cref="M:MessagePack.MessagePackWriter.WriteRaw(System.Buffers.ReadOnlySequence{System.Byte}@)" /> or <see cref="M:MessagePack.MessagePackWriter.WriteRaw(System.ReadOnlySpan{System.Byte})" />
		/// after calling this method to actually write the content.
		/// Alternatively a single call to <see cref="M:MessagePack.MessagePackWriter.Write(System.ReadOnlySpan{System.Byte})" /> or <see cref="M:MessagePack.MessagePackWriter.Write(System.Buffers.ReadOnlySequence{System.Byte}@)" /> will take care of the header and content in one call.
		/// </para>
		/// <para>
		/// When <see cref="P:MessagePack.MessagePackWriter.OldSpec" /> is <c>true</c>, the msgpack code used is <see cref="F:MessagePack.MessagePackCode.Str8" />, <see cref="F:MessagePack.MessagePackCode.Str16" /> or <see cref="F:MessagePack.MessagePackCode.Str32" /> instead.
		/// </para>
		/// </remarks>
		// Token: 0x06000160 RID: 352 RVA: 0x00008C10 File Offset: 0x00006E10
		public unsafe void WriteBinHeader(int length)
		{
			if (this.OldSpec)
			{
				this.WriteStringHeader(length);
				return;
			}
			checked
			{
				if (length <= 255)
				{
					int sizeHint = length + 2;
					Span<byte> span = this.writer.GetSpan(sizeHint);
					*span[0] = 196;
					*span[1] = (byte)length;
					this.writer.Advance(2);
					return;
				}
				if (length <= 65535)
				{
					int sizeHint2 = length + 3;
					Span<byte> span2 = this.writer.GetSpan(sizeHint2);
					*span2[0] = 197;
					MessagePackWriter.WriteBigEndian((ushort)length, span2.Slice(1));
					this.writer.Advance(3);
					return;
				}
				int sizeHint3 = length + 5;
				Span<byte> span3 = this.writer.GetSpan(sizeHint3);
				*span3[0] = 198;
				MessagePackWriter.WriteBigEndian(length, span3.Slice(1));
				this.writer.Advance(5);
			}
		}

		/// <summary>
		/// Writes out an array of bytes that (may) represent a UTF-8 encoded string, prefixed with the length using one of these message codes:
		/// <see cref="F:MessagePack.MessagePackCode.MinFixStr" />,
		/// <see cref="F:MessagePack.MessagePackCode.Str8" />,
		/// <see cref="F:MessagePack.MessagePackCode.Str16" />, or
		/// <see cref="F:MessagePack.MessagePackCode.Str32" />.
		/// </summary>
		/// <param name="utf8stringBytes">The bytes to write.</param>
		// Token: 0x06000161 RID: 353 RVA: 0x00008CEC File Offset: 0x00006EEC
		public void WriteString(in ReadOnlySequence<byte> utf8stringBytes)
		{
			int num = checked((int)utf8stringBytes.Length);
			this.WriteStringHeader(num);
			Span<byte> span = this.writer.GetSpan(num);
			utf8stringBytes.CopyTo(span);
			this.writer.Advance(num);
		}

		/// <summary>
		/// Writes out an array of bytes that (may) represent a UTF-8 encoded string, prefixed with the length using one of these message codes:
		/// <see cref="F:MessagePack.MessagePackCode.MinFixStr" />,
		/// <see cref="F:MessagePack.MessagePackCode.Str8" />,
		/// <see cref="F:MessagePack.MessagePackCode.Str16" />, or
		/// <see cref="F:MessagePack.MessagePackCode.Str32" />.
		/// </summary>
		/// <param name="utf8stringBytes">The bytes to write.</param>
		// Token: 0x06000162 RID: 354 RVA: 0x00008D28 File Offset: 0x00006F28
		public void WriteString(ReadOnlySpan<byte> utf8stringBytes)
		{
			int length = utf8stringBytes.Length;
			this.WriteStringHeader(length);
			Span<byte> span = this.writer.GetSpan(length);
			utf8stringBytes.CopyTo(span);
			this.writer.Advance(length);
		}

		/// <summary>
		/// Writes out the header that may precede a UTF-8 encoded string, prefixed with the length using one of these message codes:
		/// <see cref="F:MessagePack.MessagePackCode.MinFixStr" />,
		/// <see cref="F:MessagePack.MessagePackCode.Str8" />,
		/// <see cref="F:MessagePack.MessagePackCode.Str16" />, or
		/// <see cref="F:MessagePack.MessagePackCode.Str32" />.
		/// </summary>
		/// <param name="byteCount">The number of bytes in the string that will follow this header.</param>
		/// <remarks>
		/// The caller should use <see cref="M:MessagePack.MessagePackWriter.WriteRaw(System.Buffers.ReadOnlySequence{System.Byte}@)" /> or <see cref="M:MessagePack.MessagePackWriter.WriteRaw(System.ReadOnlySpan{System.Byte})" />
		/// after calling this method to actually write the content.
		/// Alternatively a single call to <see cref="M:MessagePack.MessagePackWriter.WriteString(System.ReadOnlySpan{System.Byte})" /> or <see cref="M:MessagePack.MessagePackWriter.WriteString(System.Buffers.ReadOnlySequence{System.Byte}@)" /> will take care of the header and content in one call.
		/// </remarks>
		// Token: 0x06000163 RID: 355 RVA: 0x00008D68 File Offset: 0x00006F68
		public unsafe void WriteStringHeader(int byteCount)
		{
			checked
			{
				if (byteCount <= 31)
				{
					*this.writer.GetSpan(byteCount + 1)[0] = (byte)(160 | byteCount);
					this.writer.Advance(1);
					return;
				}
				if (byteCount <= 255 && !this.OldSpec)
				{
					Span<byte> span = this.writer.GetSpan(byteCount + 2);
					*span[0] = 217;
					*span[1] = unchecked((byte)byteCount);
					this.writer.Advance(2);
					return;
				}
				if (byteCount <= 65535)
				{
					Span<byte> span2 = this.writer.GetSpan(byteCount + 3);
					*span2[0] = 218;
					MessagePackWriter.WriteBigEndian((ushort)byteCount, span2.Slice(1));
					this.writer.Advance(3);
					return;
				}
				Span<byte> span3 = this.writer.GetSpan(byteCount + 5);
				*span3[0] = 219;
				MessagePackWriter.WriteBigEndian(byteCount, span3.Slice(1));
				this.writer.Advance(5);
			}
		}

		/// <summary>
		/// Writes out a <see cref="T:System.String" />, prefixed with the length using one of these message codes:
		/// <see cref="F:MessagePack.MessagePackCode.MinFixStr" />,
		/// <see cref="F:MessagePack.MessagePackCode.Str8" />,
		/// <see cref="F:MessagePack.MessagePackCode.Str16" />,
		/// <see cref="F:MessagePack.MessagePackCode.Str32" />,
		/// or <see cref="F:MessagePack.MessagePackCode.Nil" /> if the <paramref name="value" /> is <c>null</c>.
		/// </summary>
		/// <param name="value">The value to write. May be null.</param>
		// Token: 0x06000164 RID: 356 RVA: 0x00008E64 File Offset: 0x00007064
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public unsafe void Write(string value)
		{
			if (value == null)
			{
				this.WriteNil();
				return;
			}
			int byteCount;
			int num;
			byte* ptr = ref this.WriteString_PrepareSpan(value.Length, out byteCount, out num);
			fixed (string text = value)
			{
				char* ptr2 = text;
				if (ptr2 != null)
				{
					ptr2 += RuntimeHelpers.OffsetToStringData / 2;
				}
				fixed (byte* ptr3 = ptr)
				{
					byte* ptr4 = ptr3;
					int bytes = StringEncoding.UTF8.GetBytes(ptr2, value.Length, checked(ptr4 + num), byteCount);
					this.WriteString_PostEncoding(ptr4, num, bytes);
				}
			}
		}

		/// <summary>
		/// Writes out a <see cref="T:System.String" />, prefixed with the length using one of these message codes:
		/// <see cref="F:MessagePack.MessagePackCode.MinFixStr" />,
		/// <see cref="F:MessagePack.MessagePackCode.Str8" />,
		/// <see cref="F:MessagePack.MessagePackCode.Str16" />,
		/// <see cref="F:MessagePack.MessagePackCode.Str32" />.
		/// </summary>
		/// <param name="value">The value to write.</param>
		// Token: 0x06000165 RID: 357 RVA: 0x00008ECC File Offset: 0x000070CC
		public unsafe void Write(ReadOnlySpan<char> value)
		{
			int byteCount;
			int num;
			byte* ptr = ref this.WriteString_PrepareSpan(value.Length, out byteCount, out num);
			fixed (char* pinnableReference = value.GetPinnableReference())
			{
				char* chars = pinnableReference;
				fixed (byte* ptr2 = ptr)
				{
					byte* ptr3 = ptr2;
					int bytes = StringEncoding.UTF8.GetBytes(chars, value.Length, checked(ptr3 + num), byteCount);
					this.WriteString_PostEncoding(ptr3, num, bytes);
				}
			}
		}

		/// <summary>
		/// Writes the extension format header, using the smallest one of these codes:
		/// <see cref="F:MessagePack.MessagePackCode.FixExt1" />,
		/// <see cref="F:MessagePack.MessagePackCode.FixExt2" />,
		/// <see cref="F:MessagePack.MessagePackCode.FixExt4" />,
		/// <see cref="F:MessagePack.MessagePackCode.FixExt8" />,
		/// <see cref="F:MessagePack.MessagePackCode.FixExt16" />,
		/// <see cref="F:MessagePack.MessagePackCode.Ext8" />,
		/// <see cref="F:MessagePack.MessagePackCode.Ext16" />, or
		/// <see cref="F:MessagePack.MessagePackCode.Ext32" />.
		/// </summary>
		/// <param name="extensionHeader">The extension header.</param>
		// Token: 0x06000166 RID: 358 RVA: 0x00008F28 File Offset: 0x00007128
		public unsafe void WriteExtensionFormatHeader(ExtensionHeader extensionHeader)
		{
			int num = checked((int)extensionHeader.Length);
			byte b = (byte)extensionHeader.TypeCode;
			Span<byte> span;
			switch (num)
			{
			case 1:
				span = this.writer.GetSpan(2);
				*span[0] = 212;
				*span[1] = b;
				this.writer.Advance(2);
				return;
			case 2:
				span = this.writer.GetSpan(2);
				*span[0] = 213;
				*span[1] = b;
				this.writer.Advance(2);
				return;
			case 3:
				break;
			case 4:
				span = this.writer.GetSpan(2);
				*span[0] = 214;
				*span[1] = b;
				this.writer.Advance(2);
				return;
			default:
				if (num == 8)
				{
					span = this.writer.GetSpan(2);
					*span[0] = 215;
					*span[1] = b;
					this.writer.Advance(2);
					return;
				}
				if (num == 16)
				{
					span = this.writer.GetSpan(2);
					*span[0] = 216;
					*span[1] = b;
					this.writer.Advance(2);
					return;
				}
				break;
			}
			if (num <= 255)
			{
				span = this.writer.GetSpan(num + 3);
				*span[0] = 199;
				*span[1] = (byte)num;
				*span[2] = b;
				this.writer.Advance(3);
				return;
			}
			if (num <= 65535)
			{
				span = this.writer.GetSpan(num + 4);
				*span[0] = 200;
				MessagePackWriter.WriteBigEndian((ushort)num, span.Slice(1));
				*span[3] = b;
				this.writer.Advance(4);
				return;
			}
			span = this.writer.GetSpan(num + 6);
			*span[0] = 201;
			MessagePackWriter.WriteBigEndian(num, span.Slice(1));
			*span[5] = b;
			this.writer.Advance(6);
		}

		/// <summary>
		/// Writes an extension format, using the smallest one of these codes:
		/// <see cref="F:MessagePack.MessagePackCode.FixExt1" />,
		/// <see cref="F:MessagePack.MessagePackCode.FixExt2" />,
		/// <see cref="F:MessagePack.MessagePackCode.FixExt4" />,
		/// <see cref="F:MessagePack.MessagePackCode.FixExt8" />,
		/// <see cref="F:MessagePack.MessagePackCode.FixExt16" />,
		/// <see cref="F:MessagePack.MessagePackCode.Ext8" />,
		/// <see cref="F:MessagePack.MessagePackCode.Ext16" />, or
		/// <see cref="F:MessagePack.MessagePackCode.Ext32" />.
		/// </summary>
		/// <param name="extensionData">The extension data.</param>
		// Token: 0x06000167 RID: 359 RVA: 0x00009140 File Offset: 0x00007340
		public void WriteExtensionFormat(ExtensionResult extensionData)
		{
			this.WriteExtensionFormatHeader(extensionData.Header);
			ReadOnlySequence<byte> data = extensionData.Data;
			this.WriteRaw(data);
		}

		/// <summary>
		/// Gets memory where raw messagepack data can be written.
		/// </summary>
		/// <param name="length">The size of the memory block required.</param>
		/// <returns>The span of memory to write to. This *may* exceed <paramref name="length" />.</returns>
		/// <remarks>
		/// <para>After initializing the resulting memory, always follow up with a call to <see cref="M:MessagePack.MessagePackWriter.Advance(System.Int32)" />.</para>
		/// <para>
		/// This is similar in purpose to <see cref="M:MessagePack.MessagePackWriter.WriteRaw(System.ReadOnlySpan{System.Byte})" />
		/// but provides uninitialized memory for the caller to write to instead of copying initialized memory from elsewhere.
		/// </para>
		/// </remarks>
		/// <seealso cref="M:System.Buffers.IBufferWriter`1.GetSpan(System.Int32)" />
		// Token: 0x06000168 RID: 360 RVA: 0x0000916A File Offset: 0x0000736A
		public Span<byte> GetSpan(int length)
		{
			return this.writer.GetSpan(length);
		}

		/// <summary>
		/// Commits memory previously returned from <see cref="M:MessagePack.MessagePackWriter.GetSpan(System.Int32)" /> as initialized.
		/// </summary>
		/// <param name="length">The number of bytes initialized with messagepack data from the previously returned span.</param>
		/// <seealso cref="M:System.Buffers.IBufferWriter`1.Advance(System.Int32)" />
		// Token: 0x06000169 RID: 361 RVA: 0x00009178 File Offset: 0x00007378
		public void Advance(int length)
		{
			this.writer.Advance(length);
		}

		/// <summary>
		/// Writes a 16-bit integer in big endian format.
		/// </summary>
		/// <param name="value">The integer.</param>
		// Token: 0x0600016A RID: 362 RVA: 0x00009188 File Offset: 0x00007388
		internal void WriteBigEndian(ushort value)
		{
			Span<byte> span = this.writer.GetSpan(2);
			MessagePackWriter.WriteBigEndian(value, span);
			this.writer.Advance(2);
		}

		/// <summary>
		/// Writes a 32-bit integer in big endian format.
		/// </summary>
		/// <param name="value">The integer.</param>
		// Token: 0x0600016B RID: 363 RVA: 0x000091B8 File Offset: 0x000073B8
		internal void WriteBigEndian(uint value)
		{
			Span<byte> span = this.writer.GetSpan(4);
			MessagePackWriter.WriteBigEndian(value, span);
			this.writer.Advance(4);
		}

		/// <summary>
		/// Writes a 64-bit integer in big endian format.
		/// </summary>
		/// <param name="value">The integer.</param>
		// Token: 0x0600016C RID: 364 RVA: 0x000091E8 File Offset: 0x000073E8
		internal void WriteBigEndian(ulong value)
		{
			Span<byte> span = this.writer.GetSpan(8);
			MessagePackWriter.WriteBigEndian(value, span);
			this.writer.Advance(8);
		}

		// Token: 0x0600016D RID: 365 RVA: 0x00009218 File Offset: 0x00007418
		internal byte[] FlushAndGetArray()
		{
			ReadOnlySpan<byte> readOnlySpan;
			if (this.writer.TryGetUncommittedSpan(out readOnlySpan))
			{
				return readOnlySpan.ToArray();
			}
			if (this.writer.SequenceRental.Value == null)
			{
				throw new NotSupportedException("This instance was not initialized to support this operation.");
			}
			this.Flush();
			ReadOnlySequence<byte> asReadOnlySequence = this.writer.SequenceRental.Value.AsReadOnlySequence;
			byte[] result = asReadOnlySequence.ToArray<byte>();
			this.writer.SequenceRental.Dispose();
			return result;
		}

		// Token: 0x0600016E RID: 366 RVA: 0x00009295 File Offset: 0x00007495
		private static void WriteBigEndian(short value, Span<byte> span)
		{
			MessagePackWriter.WriteBigEndian((ushort)value, span);
		}

		// Token: 0x0600016F RID: 367 RVA: 0x0000929F File Offset: 0x0000749F
		private static void WriteBigEndian(int value, Span<byte> span)
		{
			MessagePackWriter.WriteBigEndian((uint)value, span);
		}

		// Token: 0x06000170 RID: 368 RVA: 0x000092A8 File Offset: 0x000074A8
		private static void WriteBigEndian(long value, Span<byte> span)
		{
			MessagePackWriter.WriteBigEndian((ulong)value, span);
		}

		// Token: 0x06000171 RID: 369 RVA: 0x000092B1 File Offset: 0x000074B1
		private unsafe static void WriteBigEndian(ushort value, Span<byte> span)
		{
			*span[1] = (byte)value;
			*span[0] = (byte)(value >> 8);
		}

		// Token: 0x06000172 RID: 370 RVA: 0x000092CB File Offset: 0x000074CB
		private unsafe static void WriteBigEndian(ushort value, byte* span)
		{
			*span = (byte)(value >> 8);
			span[1] = (byte)value;
		}

		// Token: 0x06000173 RID: 371 RVA: 0x000092D9 File Offset: 0x000074D9
		private unsafe static void WriteBigEndian(uint value, Span<byte> span)
		{
			*span[3] = (byte)value;
			*span[2] = (byte)(value >> 8);
			*span[1] = (byte)(value >> 16);
			*span[0] = (byte)(value >> 24);
		}

		// Token: 0x06000174 RID: 372 RVA: 0x0000930F File Offset: 0x0000750F
		private unsafe static void WriteBigEndian(uint value, byte* span)
		{
			*span = (byte)(value >> 24);
			span[1] = (byte)(value >> 16);
			span[2] = (byte)(value >> 8);
			span[3] = (byte)value;
		}

		// Token: 0x06000175 RID: 373 RVA: 0x00009330 File Offset: 0x00007530
		private unsafe static void WriteBigEndian(ulong value, Span<byte> span)
		{
			*span[7] = (byte)value;
			*span[6] = (byte)(value >> 8);
			*span[5] = (byte)(value >> 16);
			*span[4] = (byte)(value >> 24);
			*span[3] = (byte)(value >> 32);
			*span[2] = (byte)(value >> 40);
			*span[1] = (byte)(value >> 48);
			*span[0] = (byte)(value >> 56);
		}

		// Token: 0x06000176 RID: 374 RVA: 0x000093A9 File Offset: 0x000075A9
		private unsafe static void WriteBigEndian(float value, Span<byte> span)
		{
			MessagePackWriter.WriteBigEndian(*(int*)(&value), span);
		}

		// Token: 0x06000177 RID: 375 RVA: 0x000093B5 File Offset: 0x000075B5
		private unsafe static void WriteBigEndian(double value, Span<byte> span)
		{
			MessagePackWriter.WriteBigEndian(*(long*)(&value), span);
		}

		/// <summary>
		/// Estimates the length of the header required for a given string.
		/// </summary>
		/// <param name="characterLength">The length of the string to be written, in characters.</param>
		/// <param name="bufferSize">Receives the guaranteed length of the returned buffer.</param>
		/// <param name="encodedBytesOffset">Receives the offset within the returned buffer to write the encoded string to.</param>
		/// <returns>
		/// A reference to the first byte in the buffer.
		/// </returns>
		// Token: 0x06000178 RID: 376 RVA: 0x000093C4 File Offset: 0x000075C4
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private ref byte WriteString_PrepareSpan(int characterLength, out int bufferSize, out int encodedBytesOffset)
		{
			bufferSize = checked(StringEncoding.UTF8.GetMaxByteCount(characterLength) + 5);
			ref byte pointer = ref this.writer.GetPointer(bufferSize);
			int num;
			if (characterLength <= 31)
			{
				num = 1;
			}
			else if (characterLength <= 255 && !this.OldSpec)
			{
				num = 2;
			}
			else if (characterLength <= 65535)
			{
				num = 3;
			}
			else
			{
				num = 5;
			}
			encodedBytesOffset = num;
			return ref pointer;
		}

		/// <summary>
		/// Finalizes an encoding of a string.
		/// </summary>
		/// <param name="pBuffer">A pointer obtained from a prior call to <see cref="M:MessagePack.MessagePackWriter.WriteString_PrepareSpan(System.Int32,System.Int32@,System.Int32@)" />.</param>
		/// <param name="estimatedOffset">The offset obtained from a prior call to <see cref="M:MessagePack.MessagePackWriter.WriteString_PrepareSpan(System.Int32,System.Int32@,System.Int32@)" />.</param>
		/// <param name="byteCount">The number of bytes used to actually encode the string.</param>
		// Token: 0x06000179 RID: 377 RVA: 0x0000941C File Offset: 0x0000761C
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private unsafe void WriteString_PostEncoding(byte* pBuffer, int estimatedOffset, int byteCount)
		{
			checked
			{
				if (byteCount <= 31)
				{
					if (estimatedOffset != 1)
					{
						MessagePackWriter.MemoryCopy((void*)(pBuffer + estimatedOffset), (void*)(pBuffer + 1), unchecked((long)byteCount), unchecked((long)byteCount));
					}
					*pBuffer = (byte)(160 | byteCount);
					this.writer.Advance(byteCount + 1);
					return;
				}
				if (byteCount <= 255 && !this.OldSpec)
				{
					if (estimatedOffset != 2)
					{
						MessagePackWriter.MemoryCopy((void*)(pBuffer + estimatedOffset), (void*)(pBuffer + 2), unchecked((long)byteCount), unchecked((long)byteCount));
					}
					*pBuffer = 217;
					unchecked
					{
						pBuffer[1] = (byte)byteCount;
					}
					this.writer.Advance(byteCount + 2);
					return;
				}
				if (byteCount <= 65535)
				{
					if (estimatedOffset != 3)
					{
						MessagePackWriter.MemoryCopy((void*)(pBuffer + estimatedOffset), (void*)(pBuffer + 3), unchecked((long)byteCount), unchecked((long)byteCount));
					}
					*pBuffer = 218;
					MessagePackWriter.WriteBigEndian((ushort)byteCount, pBuffer + 1);
					this.writer.Advance(byteCount + 3);
					return;
				}
				if (estimatedOffset != 5)
				{
					MessagePackWriter.MemoryCopy((void*)(pBuffer + estimatedOffset), (void*)(pBuffer + 5), unchecked((long)byteCount), unchecked((long)byteCount));
				}
				*pBuffer = 219;
				MessagePackWriter.WriteBigEndian((uint)byteCount, pBuffer + 1);
				this.writer.Advance(byteCount + 5);
			}
		}

		// Token: 0x0600017A RID: 378 RVA: 0x0000950C File Offset: 0x0000770C
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private unsafe static void MemoryCopy(void* source, void* destination, long destinationSizeInBytes, long sourceBytesToCopy)
		{
			if (Utilities.IsMono)
			{
				byte[] array = ArrayPool<byte>.Shared.Rent(checked((int)sourceBytesToCopy));
				try
				{
					try
					{
						byte[] array2;
						byte* ptr;
						if ((array2 = array) == null || array2.Length == 0)
						{
							ptr = null;
						}
						else
						{
							ptr = &array2[0];
						}
						Buffer.MemoryCopy(source, (void*)ptr, sourceBytesToCopy, sourceBytesToCopy);
						Buffer.MemoryCopy((void*)ptr, destination, destinationSizeInBytes, sourceBytesToCopy);
						return;
					}
					finally
					{
						byte[] array2 = null;
					}
				}
				finally
				{
					ArrayPool<byte>.Shared.Return(array, false);
				}
			}
			Buffer.MemoryCopy(source, destination, destinationSizeInBytes, sourceBytesToCopy);
		}

		/// <summary>
		/// The writer to use.
		/// </summary>
		// Token: 0x040000B3 RID: 179
		private BufferWriter writer;
	}
}
