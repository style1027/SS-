using System;
using System.Buffers;
using System.IO;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading;
using MessagePack.Internal;

namespace MessagePack
{
	/// <summary>
	/// A primitive types reader for the MessagePack format.
	/// </summary>
	/// <remarks>
	/// <see href="https://github.com/msgpack/msgpack/blob/master/spec.md">The MessagePack spec.</see>.
	/// </remarks>
	/// <exception cref="T:MessagePack.MessagePackSerializationException">Thrown when reading methods fail due to invalid data.</exception>
	/// <exception cref="T:System.IO.EndOfStreamException">Thrown by reading methods when there are not enough bytes to read the required value.</exception>
	// Token: 0x0200000D RID: 13
	public ref struct MessagePackReader
	{
		/// <summary>
		/// Reads an <see cref="T:System.Byte" /> value from:
		/// Some value between <see cref="F:MessagePack.MessagePackCode.MinNegativeFixInt" /> and <see cref="F:MessagePack.MessagePackCode.MaxNegativeFixInt" />,
		/// Some value between <see cref="F:MessagePack.MessagePackCode.MinFixInt" /> and <see cref="F:MessagePack.MessagePackCode.MaxFixInt" />,
		/// or any of the other MsgPack integer types.
		/// </summary>
		/// <returns>The value.</returns>
		/// <exception cref="T:System.OverflowException">Thrown when the value exceeds what can be stored in the returned type.</exception>
		// Token: 0x06000042 RID: 66 RVA: 0x00002FE4 File Offset: 0x000011E4
		public byte ReadByte()
		{
			byte b;
			MessagePackReader.ThrowInsufficientBufferUnless(this.reader.TryRead(out b));
			checked
			{
				switch (b)
				{
				case 204:
				{
					byte result;
					MessagePackReader.ThrowInsufficientBufferUnless(this.reader.TryRead(out result));
					return result;
				}
				case 205:
				{
					ushort num;
					MessagePackReader.ThrowInsufficientBufferUnless(ref this.reader.TryReadBigEndian(out num));
					return (byte)num;
				}
				case 206:
				{
					uint num2;
					MessagePackReader.ThrowInsufficientBufferUnless(ref this.reader.TryReadBigEndian(out num2));
					return (byte)num2;
				}
				case 207:
				{
					ulong num3;
					MessagePackReader.ThrowInsufficientBufferUnless(ref this.reader.TryReadBigEndian(out num3));
					return (byte)num3;
				}
				case 208:
				{
					sbyte b2;
					MessagePackReader.ThrowInsufficientBufferUnless(ref this.reader.TryRead(out b2));
					return (byte)b2;
				}
				case 209:
				{
					short num4;
					MessagePackReader.ThrowInsufficientBufferUnless(ref this.reader.TryReadBigEndian(out num4));
					return (byte)num4;
				}
				case 210:
				{
					int num5;
					MessagePackReader.ThrowInsufficientBufferUnless(ref this.reader.TryReadBigEndian(out num5));
					return (byte)num5;
				}
				case 211:
				{
					long num6;
					MessagePackReader.ThrowInsufficientBufferUnless(ref this.reader.TryReadBigEndian(out num6));
					return (byte)num6;
				}
				default:
					if (b >= 224 && b <= 255)
					{
						return (byte)(unchecked((sbyte)b));
					}
					if (b >= 0 && b <= 127)
					{
						return b;
					}
					throw MessagePackReader.ThrowInvalidCode(b);
				}
			}
		}

		/// <summary>
		/// Reads an <see cref="T:System.UInt16" /> value from:
		/// Some value between <see cref="F:MessagePack.MessagePackCode.MinNegativeFixInt" /> and <see cref="F:MessagePack.MessagePackCode.MaxNegativeFixInt" />,
		/// Some value between <see cref="F:MessagePack.MessagePackCode.MinFixInt" /> and <see cref="F:MessagePack.MessagePackCode.MaxFixInt" />,
		/// or any of the other MsgPack integer types.
		/// </summary>
		/// <returns>The value.</returns>
		/// <exception cref="T:System.OverflowException">Thrown when the value exceeds what can be stored in the returned type.</exception>
		// Token: 0x06000043 RID: 67 RVA: 0x00003108 File Offset: 0x00001308
		public ushort ReadUInt16()
		{
			byte b;
			MessagePackReader.ThrowInsufficientBufferUnless(this.reader.TryRead(out b));
			checked
			{
				switch (b)
				{
				case 204:
				{
					byte result;
					MessagePackReader.ThrowInsufficientBufferUnless(this.reader.TryRead(out result));
					return (ushort)result;
				}
				case 205:
				{
					ushort result2;
					MessagePackReader.ThrowInsufficientBufferUnless(ref this.reader.TryReadBigEndian(out result2));
					return result2;
				}
				case 206:
				{
					uint num;
					MessagePackReader.ThrowInsufficientBufferUnless(ref this.reader.TryReadBigEndian(out num));
					return (ushort)num;
				}
				case 207:
				{
					ulong num2;
					MessagePackReader.ThrowInsufficientBufferUnless(ref this.reader.TryReadBigEndian(out num2));
					return (ushort)num2;
				}
				case 208:
				{
					sbyte b2;
					MessagePackReader.ThrowInsufficientBufferUnless(ref this.reader.TryRead(out b2));
					return (ushort)b2;
				}
				case 209:
				{
					short num3;
					MessagePackReader.ThrowInsufficientBufferUnless(ref this.reader.TryReadBigEndian(out num3));
					return (ushort)num3;
				}
				case 210:
				{
					int num4;
					MessagePackReader.ThrowInsufficientBufferUnless(ref this.reader.TryReadBigEndian(out num4));
					return (ushort)num4;
				}
				case 211:
				{
					long num5;
					MessagePackReader.ThrowInsufficientBufferUnless(ref this.reader.TryReadBigEndian(out num5));
					return (ushort)num5;
				}
				default:
					if (b >= 224 && b <= 255)
					{
						return (ushort)(unchecked((sbyte)b));
					}
					if (b >= 0 && b <= 127)
					{
						return (ushort)b;
					}
					throw MessagePackReader.ThrowInvalidCode(b);
				}
			}
		}

		/// <summary>
		/// Reads an <see cref="T:System.UInt32" /> value from:
		/// Some value between <see cref="F:MessagePack.MessagePackCode.MinNegativeFixInt" /> and <see cref="F:MessagePack.MessagePackCode.MaxNegativeFixInt" />,
		/// Some value between <see cref="F:MessagePack.MessagePackCode.MinFixInt" /> and <see cref="F:MessagePack.MessagePackCode.MaxFixInt" />,
		/// or any of the other MsgPack integer types.
		/// </summary>
		/// <returns>The value.</returns>
		/// <exception cref="T:System.OverflowException">Thrown when the value exceeds what can be stored in the returned type.</exception>
		// Token: 0x06000044 RID: 68 RVA: 0x00003228 File Offset: 0x00001428
		public uint ReadUInt32()
		{
			byte b;
			MessagePackReader.ThrowInsufficientBufferUnless(this.reader.TryRead(out b));
			checked
			{
				switch (b)
				{
				case 204:
				{
					byte result;
					MessagePackReader.ThrowInsufficientBufferUnless(this.reader.TryRead(out result));
					return (uint)result;
				}
				case 205:
				{
					ushort result2;
					MessagePackReader.ThrowInsufficientBufferUnless(ref this.reader.TryReadBigEndian(out result2));
					return (uint)result2;
				}
				case 206:
				{
					uint result3;
					MessagePackReader.ThrowInsufficientBufferUnless(ref this.reader.TryReadBigEndian(out result3));
					return result3;
				}
				case 207:
				{
					ulong num;
					MessagePackReader.ThrowInsufficientBufferUnless(ref this.reader.TryReadBigEndian(out num));
					return (uint)num;
				}
				case 208:
				{
					sbyte b2;
					MessagePackReader.ThrowInsufficientBufferUnless(ref this.reader.TryRead(out b2));
					return (uint)b2;
				}
				case 209:
				{
					short num2;
					MessagePackReader.ThrowInsufficientBufferUnless(ref this.reader.TryReadBigEndian(out num2));
					return (uint)num2;
				}
				case 210:
				{
					int num3;
					MessagePackReader.ThrowInsufficientBufferUnless(ref this.reader.TryReadBigEndian(out num3));
					return (uint)num3;
				}
				case 211:
				{
					long num4;
					MessagePackReader.ThrowInsufficientBufferUnless(ref this.reader.TryReadBigEndian(out num4));
					return (uint)num4;
				}
				default:
					if (b >= 224 && b <= 255)
					{
						return (uint)(unchecked((sbyte)b));
					}
					if (b >= 0 && b <= 127)
					{
						return (uint)b;
					}
					throw MessagePackReader.ThrowInvalidCode(b);
				}
			}
		}

		/// <summary>
		/// Reads an <see cref="T:System.UInt64" /> value from:
		/// Some value between <see cref="F:MessagePack.MessagePackCode.MinNegativeFixInt" /> and <see cref="F:MessagePack.MessagePackCode.MaxNegativeFixInt" />,
		/// Some value between <see cref="F:MessagePack.MessagePackCode.MinFixInt" /> and <see cref="F:MessagePack.MessagePackCode.MaxFixInt" />,
		/// or any of the other MsgPack integer types.
		/// </summary>
		/// <returns>The value.</returns>
		/// <exception cref="T:System.OverflowException">Thrown when the value exceeds what can be stored in the returned type.</exception>
		// Token: 0x06000045 RID: 69 RVA: 0x00003348 File Offset: 0x00001548
		public ulong ReadUInt64()
		{
			byte b;
			MessagePackReader.ThrowInsufficientBufferUnless(this.reader.TryRead(out b));
			switch (b)
			{
			case 204:
			{
				byte b2;
				MessagePackReader.ThrowInsufficientBufferUnless(this.reader.TryRead(out b2));
				return (ulong)b2;
			}
			case 205:
			{
				ushort num;
				MessagePackReader.ThrowInsufficientBufferUnless(ref this.reader.TryReadBigEndian(out num));
				return (ulong)num;
			}
			case 206:
			{
				uint num2;
				MessagePackReader.ThrowInsufficientBufferUnless(ref this.reader.TryReadBigEndian(out num2));
				return (ulong)num2;
			}
			case 207:
			{
				ulong result;
				MessagePackReader.ThrowInsufficientBufferUnless(ref this.reader.TryReadBigEndian(out result));
				return result;
			}
			case 208:
			{
				sbyte b3;
				MessagePackReader.ThrowInsufficientBufferUnless(ref this.reader.TryRead(out b3));
				return checked((ulong)b3);
			}
			case 209:
			{
				short num3;
				MessagePackReader.ThrowInsufficientBufferUnless(ref this.reader.TryReadBigEndian(out num3));
				return checked((ulong)num3);
			}
			case 210:
			{
				int num4;
				MessagePackReader.ThrowInsufficientBufferUnless(ref this.reader.TryReadBigEndian(out num4));
				return checked((ulong)num4);
			}
			case 211:
			{
				long num5;
				MessagePackReader.ThrowInsufficientBufferUnless(ref this.reader.TryReadBigEndian(out num5));
				return checked((ulong)num5);
			}
			default:
				if (b >= 224 && b <= 255)
				{
					return checked((ulong)(unchecked((sbyte)b)));
				}
				if (b >= 0 && b <= 127)
				{
					return (ulong)b;
				}
				throw MessagePackReader.ThrowInvalidCode(b);
			}
		}

		/// <summary>
		/// Reads an <see cref="T:System.SByte" /> value from:
		/// Some value between <see cref="F:MessagePack.MessagePackCode.MinNegativeFixInt" /> and <see cref="F:MessagePack.MessagePackCode.MaxNegativeFixInt" />,
		/// Some value between <see cref="F:MessagePack.MessagePackCode.MinFixInt" /> and <see cref="F:MessagePack.MessagePackCode.MaxFixInt" />,
		/// or any of the other MsgPack integer types.
		/// </summary>
		/// <returns>The value.</returns>
		/// <exception cref="T:System.OverflowException">Thrown when the value exceeds what can be stored in the returned type.</exception>
		// Token: 0x06000046 RID: 70 RVA: 0x0000346C File Offset: 0x0000166C
		public sbyte ReadSByte()
		{
			byte b;
			MessagePackReader.ThrowInsufficientBufferUnless(this.reader.TryRead(out b));
			checked
			{
				switch (b)
				{
				case 204:
				{
					byte b2;
					MessagePackReader.ThrowInsufficientBufferUnless(this.reader.TryRead(out b2));
					return (sbyte)b2;
				}
				case 205:
				{
					ushort num;
					MessagePackReader.ThrowInsufficientBufferUnless(ref this.reader.TryReadBigEndian(out num));
					return (sbyte)num;
				}
				case 206:
				{
					uint num2;
					MessagePackReader.ThrowInsufficientBufferUnless(ref this.reader.TryReadBigEndian(out num2));
					return (sbyte)num2;
				}
				case 207:
				{
					ulong num3;
					MessagePackReader.ThrowInsufficientBufferUnless(ref this.reader.TryReadBigEndian(out num3));
					return (sbyte)num3;
				}
				case 208:
				{
					sbyte result;
					MessagePackReader.ThrowInsufficientBufferUnless(ref this.reader.TryRead(out result));
					return result;
				}
				case 209:
				{
					short num4;
					MessagePackReader.ThrowInsufficientBufferUnless(ref this.reader.TryReadBigEndian(out num4));
					return (sbyte)num4;
				}
				case 210:
				{
					int num5;
					MessagePackReader.ThrowInsufficientBufferUnless(ref this.reader.TryReadBigEndian(out num5));
					return (sbyte)num5;
				}
				case 211:
				{
					long num6;
					MessagePackReader.ThrowInsufficientBufferUnless(ref this.reader.TryReadBigEndian(out num6));
					return (sbyte)num6;
				}
				default:
					if (b >= 224 && b <= 255)
					{
						return unchecked((sbyte)b);
					}
					if (b >= 0 && b <= 127)
					{
						return (sbyte)b;
					}
					throw MessagePackReader.ThrowInvalidCode(b);
				}
			}
		}

		/// <summary>
		/// Reads an <see cref="T:System.Int16" /> value from:
		/// Some value between <see cref="F:MessagePack.MessagePackCode.MinNegativeFixInt" /> and <see cref="F:MessagePack.MessagePackCode.MaxNegativeFixInt" />,
		/// Some value between <see cref="F:MessagePack.MessagePackCode.MinFixInt" /> and <see cref="F:MessagePack.MessagePackCode.MaxFixInt" />,
		/// or any of the other MsgPack integer types.
		/// </summary>
		/// <returns>The value.</returns>
		/// <exception cref="T:System.OverflowException">Thrown when the value exceeds what can be stored in the returned type.</exception>
		// Token: 0x06000047 RID: 71 RVA: 0x00003590 File Offset: 0x00001790
		public short ReadInt16()
		{
			byte b;
			MessagePackReader.ThrowInsufficientBufferUnless(this.reader.TryRead(out b));
			checked
			{
				switch (b)
				{
				case 204:
				{
					byte result;
					MessagePackReader.ThrowInsufficientBufferUnless(this.reader.TryRead(out result));
					return (short)result;
				}
				case 205:
				{
					ushort num;
					MessagePackReader.ThrowInsufficientBufferUnless(ref this.reader.TryReadBigEndian(out num));
					return (short)num;
				}
				case 206:
				{
					uint num2;
					MessagePackReader.ThrowInsufficientBufferUnless(ref this.reader.TryReadBigEndian(out num2));
					return (short)num2;
				}
				case 207:
				{
					ulong num3;
					MessagePackReader.ThrowInsufficientBufferUnless(ref this.reader.TryReadBigEndian(out num3));
					return (short)num3;
				}
				case 208:
				{
					sbyte result2;
					MessagePackReader.ThrowInsufficientBufferUnless(ref this.reader.TryRead(out result2));
					return (short)result2;
				}
				case 209:
				{
					short result3;
					MessagePackReader.ThrowInsufficientBufferUnless(ref this.reader.TryReadBigEndian(out result3));
					return result3;
				}
				case 210:
				{
					int num4;
					MessagePackReader.ThrowInsufficientBufferUnless(ref this.reader.TryReadBigEndian(out num4));
					return (short)num4;
				}
				case 211:
				{
					long num5;
					MessagePackReader.ThrowInsufficientBufferUnless(ref this.reader.TryReadBigEndian(out num5));
					return (short)num5;
				}
				default:
					if (b >= 224 && b <= 255)
					{
						return (short)(unchecked((sbyte)b));
					}
					if (b >= 0 && b <= 127)
					{
						return (short)b;
					}
					throw MessagePackReader.ThrowInvalidCode(b);
				}
			}
		}

		/// <summary>
		/// Reads an <see cref="T:System.Int32" /> value from:
		/// Some value between <see cref="F:MessagePack.MessagePackCode.MinNegativeFixInt" /> and <see cref="F:MessagePack.MessagePackCode.MaxNegativeFixInt" />,
		/// Some value between <see cref="F:MessagePack.MessagePackCode.MinFixInt" /> and <see cref="F:MessagePack.MessagePackCode.MaxFixInt" />,
		/// or any of the other MsgPack integer types.
		/// </summary>
		/// <returns>The value.</returns>
		/// <exception cref="T:System.OverflowException">Thrown when the value exceeds what can be stored in the returned type.</exception>
		// Token: 0x06000048 RID: 72 RVA: 0x000036B0 File Offset: 0x000018B0
		public int ReadInt32()
		{
			byte b;
			MessagePackReader.ThrowInsufficientBufferUnless(this.reader.TryRead(out b));
			checked
			{
				switch (b)
				{
				case 204:
				{
					byte result;
					MessagePackReader.ThrowInsufficientBufferUnless(this.reader.TryRead(out result));
					return (int)result;
				}
				case 205:
				{
					ushort result2;
					MessagePackReader.ThrowInsufficientBufferUnless(ref this.reader.TryReadBigEndian(out result2));
					return (int)result2;
				}
				case 206:
				{
					uint num;
					MessagePackReader.ThrowInsufficientBufferUnless(ref this.reader.TryReadBigEndian(out num));
					return (int)num;
				}
				case 207:
				{
					ulong num2;
					MessagePackReader.ThrowInsufficientBufferUnless(ref this.reader.TryReadBigEndian(out num2));
					return (int)num2;
				}
				case 208:
				{
					sbyte result3;
					MessagePackReader.ThrowInsufficientBufferUnless(ref this.reader.TryRead(out result3));
					return (int)result3;
				}
				case 209:
				{
					short result4;
					MessagePackReader.ThrowInsufficientBufferUnless(ref this.reader.TryReadBigEndian(out result4));
					return (int)result4;
				}
				case 210:
				{
					int result5;
					MessagePackReader.ThrowInsufficientBufferUnless(ref this.reader.TryReadBigEndian(out result5));
					return result5;
				}
				case 211:
				{
					long num3;
					MessagePackReader.ThrowInsufficientBufferUnless(ref this.reader.TryReadBigEndian(out num3));
					return (int)num3;
				}
				default:
					if (b >= 224 && b <= 255)
					{
						return (int)(unchecked((sbyte)b));
					}
					if (b >= 0 && b <= 127)
					{
						return (int)b;
					}
					throw MessagePackReader.ThrowInvalidCode(b);
				}
			}
		}

		/// <summary>
		/// Reads an <see cref="T:System.Int64" /> value from:
		/// Some value between <see cref="F:MessagePack.MessagePackCode.MinNegativeFixInt" /> and <see cref="F:MessagePack.MessagePackCode.MaxNegativeFixInt" />,
		/// Some value between <see cref="F:MessagePack.MessagePackCode.MinFixInt" /> and <see cref="F:MessagePack.MessagePackCode.MaxFixInt" />,
		/// or any of the other MsgPack integer types.
		/// </summary>
		/// <returns>The value.</returns>
		/// <exception cref="T:System.OverflowException">Thrown when the value exceeds what can be stored in the returned type.</exception>
		// Token: 0x06000049 RID: 73 RVA: 0x000037CC File Offset: 0x000019CC
		public long ReadInt64()
		{
			byte b;
			MessagePackReader.ThrowInsufficientBufferUnless(this.reader.TryRead(out b));
			switch (b)
			{
			case 204:
			{
				byte b2;
				MessagePackReader.ThrowInsufficientBufferUnless(this.reader.TryRead(out b2));
				return (long)((ulong)b2);
			}
			case 205:
			{
				ushort num;
				MessagePackReader.ThrowInsufficientBufferUnless(ref this.reader.TryReadBigEndian(out num));
				return (long)((ulong)num);
			}
			case 206:
			{
				uint num2;
				MessagePackReader.ThrowInsufficientBufferUnless(ref this.reader.TryReadBigEndian(out num2));
				return (long)((ulong)num2);
			}
			case 207:
			{
				ulong num3;
				MessagePackReader.ThrowInsufficientBufferUnless(ref this.reader.TryReadBigEndian(out num3));
				return checked((long)num3);
			}
			case 208:
			{
				sbyte b3;
				MessagePackReader.ThrowInsufficientBufferUnless(ref this.reader.TryRead(out b3));
				return (long)b3;
			}
			case 209:
			{
				short num4;
				MessagePackReader.ThrowInsufficientBufferUnless(ref this.reader.TryReadBigEndian(out num4));
				return (long)num4;
			}
			case 210:
			{
				int num5;
				MessagePackReader.ThrowInsufficientBufferUnless(ref this.reader.TryReadBigEndian(out num5));
				return (long)num5;
			}
			case 211:
			{
				long result;
				MessagePackReader.ThrowInsufficientBufferUnless(ref this.reader.TryReadBigEndian(out result));
				return result;
			}
			default:
				if (b >= 224 && b <= 255)
				{
					return (long)((sbyte)b);
				}
				if (b >= 0 && b <= 127)
				{
					return (long)((ulong)b);
				}
				throw MessagePackReader.ThrowInvalidCode(b);
			}
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:MessagePack.MessagePackReader" /> struct.
		/// </summary>
		/// <param name="memory">The buffer to read from.</param>
		// Token: 0x0600004A RID: 74 RVA: 0x000038EE File Offset: 0x00001AEE
		public MessagePackReader(ReadOnlyMemory<byte> memory)
		{
			this = default(MessagePackReader);
			this.reader = new SequenceReader<byte>(memory);
			this.Depth = 0;
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:MessagePack.MessagePackReader" /> struct.
		/// </summary>
		/// <param name="readOnlySequence">The sequence to read from.</param>
		// Token: 0x0600004B RID: 75 RVA: 0x0000390A File Offset: 0x00001B0A
		public MessagePackReader(in ReadOnlySequence<byte> readOnlySequence)
		{
			this = default(MessagePackReader);
			this.reader = new SequenceReader<byte>(ref readOnlySequence);
			this.Depth = 0;
		}

		/// <summary>
		/// Gets or sets the cancellation token for this deserialization operation.
		/// </summary>
		// Token: 0x17000008 RID: 8
		// (get) Token: 0x0600004C RID: 76 RVA: 0x00003926 File Offset: 0x00001B26
		// (set) Token: 0x0600004D RID: 77 RVA: 0x0000392E File Offset: 0x00001B2E
		public CancellationToken CancellationToken { readonly get; set; }

		/// <summary>
		/// Gets or sets the present depth of the object graph being deserialized.
		/// </summary>
		// Token: 0x17000009 RID: 9
		// (get) Token: 0x0600004E RID: 78 RVA: 0x00003937 File Offset: 0x00001B37
		// (set) Token: 0x0600004F RID: 79 RVA: 0x0000393F File Offset: 0x00001B3F
		public int Depth { readonly get; set; }

		/// <summary>
		/// Gets the <see cref="T:System.Buffers.ReadOnlySequence`1" /> originally supplied to the constructor.
		/// </summary>
		// Token: 0x1700000A RID: 10
		// (get) Token: 0x06000050 RID: 80 RVA: 0x00003948 File Offset: 0x00001B48
		public ReadOnlySequence<byte> Sequence
		{
			get
			{
				return this.reader.Sequence;
			}
		}

		/// <summary>
		/// Gets the current position of the reader within <see cref="P:MessagePack.MessagePackReader.Sequence" />.
		/// </summary>
		// Token: 0x1700000B RID: 11
		// (get) Token: 0x06000051 RID: 81 RVA: 0x00003955 File Offset: 0x00001B55
		public SequencePosition Position
		{
			get
			{
				return this.reader.Position;
			}
		}

		/// <summary>
		/// Gets the number of bytes consumed by the reader.
		/// </summary>
		// Token: 0x1700000C RID: 12
		// (get) Token: 0x06000052 RID: 82 RVA: 0x00003962 File Offset: 0x00001B62
		public long Consumed
		{
			get
			{
				return this.reader.Consumed;
			}
		}

		/// <summary>
		/// Gets a value indicating whether the reader is at the end of the sequence.
		/// </summary>
		// Token: 0x1700000D RID: 13
		// (get) Token: 0x06000053 RID: 83 RVA: 0x0000396F File Offset: 0x00001B6F
		public bool End
		{
			get
			{
				return this.reader.End;
			}
		}

		/// <summary>
		/// Gets a value indicating whether the reader position is pointing at a nil value.
		/// </summary>
		/// <exception cref="T:System.IO.EndOfStreamException">Thrown if the end of the sequence provided to the constructor is reached before the expected end of the data.</exception>
		// Token: 0x1700000E RID: 14
		// (get) Token: 0x06000054 RID: 84 RVA: 0x0000397C File Offset: 0x00001B7C
		public bool IsNil
		{
			get
			{
				return this.NextCode == 192;
			}
		}

		/// <summary>
		/// Gets the next message pack type to be read.
		/// </summary>
		// Token: 0x1700000F RID: 15
		// (get) Token: 0x06000055 RID: 85 RVA: 0x0000398B File Offset: 0x00001B8B
		public MessagePackType NextMessagePackType
		{
			get
			{
				return MessagePackCode.ToMessagePackType(this.NextCode);
			}
		}

		/// <summary>
		/// Gets the type of the next MessagePack block.
		/// </summary>
		/// <exception cref="T:System.IO.EndOfStreamException">Thrown if the end of the sequence provided to the constructor is reached before the expected end of the data.</exception>
		/// <remarks>
		/// See <see cref="T:MessagePack.MessagePackCode" /> for valid message pack codes and ranges.
		/// </remarks>
		// Token: 0x17000010 RID: 16
		// (get) Token: 0x06000056 RID: 86 RVA: 0x00003998 File Offset: 0x00001B98
		public byte NextCode
		{
			get
			{
				byte result;
				MessagePackReader.ThrowInsufficientBufferUnless(this.reader.TryPeek(out result));
				return result;
			}
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:MessagePack.MessagePackReader" /> struct,
		/// with the same settings as this one, but with its own buffer to read from.
		/// </summary>
		/// <param name="readOnlySequence">The sequence to read from.</param>
		/// <returns>The new reader.</returns>
		// Token: 0x06000057 RID: 87 RVA: 0x000039B8 File Offset: 0x00001BB8
		public MessagePackReader Clone(in ReadOnlySequence<byte> readOnlySequence)
		{
			return new MessagePackReader(ref readOnlySequence)
			{
				CancellationToken = this.CancellationToken,
				Depth = this.Depth
			};
		}

		/// <summary>
		/// Creates a new <see cref="T:MessagePack.MessagePackReader" /> at this reader's current position.
		/// The two readers may then be used independently without impacting each other.
		/// </summary>
		/// <returns>A new <see cref="T:MessagePack.MessagePackReader" />.</returns>
		/// <devremarks>
		/// Since this is a struct, copying it completely is as simple as returning itself
		/// from a property that isn't a "ref return" property.
		/// </devremarks>
		// Token: 0x06000058 RID: 88 RVA: 0x000039E7 File Offset: 0x00001BE7
		public MessagePackReader CreatePeekReader()
		{
			return this;
		}

		/// <summary>
		/// Advances the reader to the next MessagePack primitive to be read.
		/// </summary>
		/// <remarks>
		/// The entire primitive is skipped, including content of maps or arrays, or any other type with payloads.
		/// To get the raw MessagePack sequence that was skipped, use <see cref="M:MessagePack.MessagePackReader.ReadRaw" /> instead.
		/// </remarks>
		// Token: 0x06000059 RID: 89 RVA: 0x000039EF File Offset: 0x00001BEF
		public void Skip()
		{
			MessagePackReader.ThrowInsufficientBufferUnless(this.TrySkip());
		}

		/// <summary>
		/// Advances the reader to the next MessagePack primitive to be read.
		/// </summary>
		/// <returns><c>true</c> if the entire structure beginning at the current <see cref="P:MessagePack.MessagePackReader.Position" /> is found in the <see cref="P:MessagePack.MessagePackReader.Sequence" />; <c>false</c> otherwise.</returns>
		/// <remarks>
		/// The entire primitive is skipped, including content of maps or arrays, or any other type with payloads.
		/// To get the raw MessagePack sequence that was skipped, use <see cref="M:MessagePack.MessagePackReader.ReadRaw" /> instead.
		/// WARNING: when false is returned, the position of the reader is undefined.
		/// </remarks>
		// Token: 0x0600005A RID: 90 RVA: 0x000039FC File Offset: 0x00001BFC
		internal bool TrySkip()
		{
			if (this.reader.Remaining == 0L)
			{
				return false;
			}
			byte nextCode = this.NextCode;
			switch (nextCode)
			{
			case 192:
			case 194:
			case 195:
				return this.reader.TryAdvance(1L);
			case 196:
			case 197:
			case 198:
			{
				int num;
				return this.TryGetBytesLength(out num) && this.reader.TryAdvance((long)num);
			}
			case 199:
			case 200:
			case 201:
			case 212:
			case 213:
			case 214:
			case 215:
			case 216:
			{
				ExtensionHeader extensionHeader;
				return this.TryReadExtensionFormatHeader(out extensionHeader) && this.reader.TryAdvance((long)((ulong)extensionHeader.Length));
			}
			case 202:
			case 206:
			case 210:
				return this.reader.TryAdvance(5L);
			case 203:
			case 207:
			case 211:
				return this.reader.TryAdvance(9L);
			case 204:
			case 208:
				return this.reader.TryAdvance(2L);
			case 205:
			case 209:
				return this.reader.TryAdvance(3L);
			case 217:
			case 218:
			case 219:
			{
				int num;
				return this.TryGetStringLengthInBytes(out num) && this.reader.TryAdvance((long)num);
			}
			case 220:
			case 221:
				return this.TrySkipNextArray();
			case 222:
			case 223:
				return this.TrySkipNextMap();
			}
			if ((nextCode >= 224 && nextCode <= 255) || (nextCode >= 0 && nextCode <= 127))
			{
				return this.reader.TryAdvance(1L);
			}
			if (nextCode >= 128 && nextCode <= 143)
			{
				return this.TrySkipNextMap();
			}
			if (nextCode >= 144 && nextCode <= 159)
			{
				return this.TrySkipNextArray();
			}
			if (nextCode >= 160 && nextCode <= 191)
			{
				int num;
				return this.TryGetStringLengthInBytes(out num) && this.reader.TryAdvance((long)num);
			}
			throw MessagePackReader.ThrowInvalidCode(nextCode);
		}

		/// <summary>
		/// Reads a <see cref="F:MessagePack.MessagePackCode.Nil" /> value.
		/// </summary>
		/// <returns>A nil value.</returns>
		// Token: 0x0600005B RID: 91 RVA: 0x00003BE0 File Offset: 0x00001DE0
		public Nil ReadNil()
		{
			byte b;
			MessagePackReader.ThrowInsufficientBufferUnless(this.reader.TryRead(out b));
			if (b != 192)
			{
				throw MessagePackReader.ThrowInvalidCode(b);
			}
			return Nil.Default;
		}

		/// <summary>
		/// Reads nil if it is the next token.
		/// </summary>
		/// <returns><c>true</c> if the next token was nil; <c>false</c> otherwise.</returns>
		/// <exception cref="T:System.IO.EndOfStreamException">Thrown if the end of the sequence provided to the constructor is reached before the expected end of the data.</exception>
		// Token: 0x0600005C RID: 92 RVA: 0x00003C13 File Offset: 0x00001E13
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public bool TryReadNil()
		{
			if (this.NextCode == 192)
			{
				this.reader.Advance(1L);
				return true;
			}
			return false;
		}

		/// <summary>
		/// Reads a sequence of bytes without any decoding.
		/// </summary>
		/// <param name="length">The number of bytes to read.</param>
		/// <returns>The sequence of bytes read.</returns>
		// Token: 0x0600005D RID: 93 RVA: 0x00003C34 File Offset: 0x00001E34
		public ReadOnlySequence<byte> ReadRaw(long length)
		{
			ReadOnlySequence<byte> result;
			try
			{
				result = this.reader.Sequence;
				ReadOnlySequence<byte> readOnlySequence = result.Slice(this.reader.Position, length);
				this.reader.Advance(length);
				result = readOnlySequence;
			}
			catch (ArgumentOutOfRangeException innerException)
			{
				throw MessagePackReader.ThrowNotEnoughBytesException(innerException);
			}
			return result;
		}

		/// <summary>
		/// Reads the next MessagePack primitive.
		/// </summary>
		/// <returns>The raw MessagePack sequence.</returns>
		/// <remarks>
		/// The entire primitive is read, including content of maps or arrays, or any other type with payloads.
		/// </remarks>
		// Token: 0x0600005E RID: 94 RVA: 0x00003C88 File Offset: 0x00001E88
		public ReadOnlySequence<byte> ReadRaw()
		{
			SequencePosition position = this.Position;
			this.Skip();
			return this.Sequence.Slice(position, this.Position);
		}

		/// <summary>
		/// Read an array header from
		/// <see cref="F:MessagePack.MessagePackCode.Array16" />,
		/// <see cref="F:MessagePack.MessagePackCode.Array32" />, or
		/// some built-in code between <see cref="F:MessagePack.MessagePackCode.MinFixArray" /> and <see cref="F:MessagePack.MessagePackCode.MaxFixArray" />.
		/// </summary>
		/// <exception cref="T:System.IO.EndOfStreamException">
		/// Thrown if the header cannot be read in the bytes left in the <see cref="P:MessagePack.MessagePackReader.Sequence" />
		/// or if it is clear that there are insufficient bytes remaining after the header to include all the elements the header claims to be there.
		/// </exception>
		/// <exception cref="T:MessagePack.MessagePackSerializationException">Thrown if a code other than an array header is encountered.</exception>
		// Token: 0x0600005F RID: 95 RVA: 0x00003CB8 File Offset: 0x00001EB8
		public int ReadArrayHeader()
		{
			int num;
			MessagePackReader.ThrowInsufficientBufferUnless(this.TryReadArrayHeader(out num));
			MessagePackReader.ThrowInsufficientBufferUnless(this.reader.Remaining >= (long)num);
			return num;
		}

		/// <summary>
		/// Reads an array header from
		/// <see cref="F:MessagePack.MessagePackCode.Array16" />,
		/// <see cref="F:MessagePack.MessagePackCode.Array32" />, or
		/// some built-in code between <see cref="F:MessagePack.MessagePackCode.MinFixArray" /> and <see cref="F:MessagePack.MessagePackCode.MaxFixArray" />
		/// if there is sufficient buffer to read it.
		/// </summary>
		/// <param name="count">Receives the number of elements in the array if the entire array header could be read.</param>
		/// <returns><c>true</c> if there was sufficient buffer and an array header was found; <c>false</c> if the buffer incompletely describes an array header.</returns>
		/// <exception cref="T:MessagePack.MessagePackSerializationException">Thrown if a code other than an array header is encountered.</exception>
		/// <remarks>
		/// When this method returns <c>false</c> the position of the reader is left in an undefined position.
		/// The caller is expected to recreate the reader (presumably with a longer sequence to read from) before continuing.
		/// </remarks>
		// Token: 0x06000060 RID: 96 RVA: 0x00003CEC File Offset: 0x00001EEC
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public bool TryReadArrayHeader(out int count)
		{
			count = -1;
			byte b;
			if (!this.reader.TryRead(out b))
			{
				return false;
			}
			if (b != 220)
			{
				if (b != 221)
				{
					if (b < 144 || b > 159)
					{
						throw MessagePackReader.ThrowInvalidCode(b);
					}
					count = (int)(b & 15);
				}
				else
				{
					int num;
					if (!ref this.reader.TryReadBigEndian(out num))
					{
						return false;
					}
					count = num;
				}
			}
			else
			{
				short num2;
				if (!ref this.reader.TryReadBigEndian(out num2))
				{
					return false;
				}
				count = (int)((ushort)num2);
			}
			return true;
		}

		/// <summary>
		/// Read a map header from
		/// <see cref="F:MessagePack.MessagePackCode.Map16" />,
		/// <see cref="F:MessagePack.MessagePackCode.Map32" />, or
		/// some built-in code between <see cref="F:MessagePack.MessagePackCode.MinFixMap" /> and <see cref="F:MessagePack.MessagePackCode.MaxFixMap" />.
		/// </summary>
		/// <returns>The number of key=value pairs in the map.</returns>
		/// <exception cref="T:System.IO.EndOfStreamException">
		/// Thrown if the header cannot be read in the bytes left in the <see cref="P:MessagePack.MessagePackReader.Sequence" />
		/// or if it is clear that there are insufficient bytes remaining after the header to include all the elements the header claims to be there.
		/// </exception>
		/// <exception cref="T:MessagePack.MessagePackSerializationException">Thrown if a code other than an map header is encountered.</exception>
		// Token: 0x06000061 RID: 97 RVA: 0x00003D6C File Offset: 0x00001F6C
		public int ReadMapHeader()
		{
			int num;
			MessagePackReader.ThrowInsufficientBufferUnless(this.TryReadMapHeader(out num));
			MessagePackReader.ThrowInsufficientBufferUnless(this.reader.Remaining >= (long)(checked(num * 2)));
			return num;
		}

		/// <summary>
		/// Reads a map header from
		/// <see cref="F:MessagePack.MessagePackCode.Map16" />,
		/// <see cref="F:MessagePack.MessagePackCode.Map32" />, or
		/// some built-in code between <see cref="F:MessagePack.MessagePackCode.MinFixMap" /> and <see cref="F:MessagePack.MessagePackCode.MaxFixMap" />
		/// if there is sufficient buffer to read it.
		/// </summary>
		/// <param name="count">Receives the number of key=value pairs in the map if the entire map header can be read.</param>
		/// <returns><c>true</c> if there was sufficient buffer and a map header was found; <c>false</c> if the buffer incompletely describes an map header.</returns>
		/// <exception cref="T:MessagePack.MessagePackSerializationException">Thrown if a code other than an map header is encountered.</exception>
		/// <remarks>
		/// When this method returns <c>false</c> the position of the reader is left in an undefined position.
		/// The caller is expected to recreate the reader (presumably with a longer sequence to read from) before continuing.
		/// </remarks>
		// Token: 0x06000062 RID: 98 RVA: 0x00003DA0 File Offset: 0x00001FA0
		public bool TryReadMapHeader(out int count)
		{
			count = -1;
			byte b;
			if (!this.reader.TryRead(out b))
			{
				return false;
			}
			if (b != 222)
			{
				if (b != 223)
				{
					if (b < 128 || b > 143)
					{
						throw MessagePackReader.ThrowInvalidCode(b);
					}
					count = (int)(b & 15);
				}
				else
				{
					int num;
					if (!ref this.reader.TryReadBigEndian(out num))
					{
						return false;
					}
					count = num;
				}
			}
			else
			{
				short num2;
				if (!ref this.reader.TryReadBigEndian(out num2))
				{
					return false;
				}
				count = (int)((ushort)num2);
			}
			return true;
		}

		/// <summary>
		/// Reads a boolean value from either a <see cref="F:MessagePack.MessagePackCode.False" /> or <see cref="F:MessagePack.MessagePackCode.True" />.
		/// </summary>
		/// <returns>The value.</returns>
		// Token: 0x06000063 RID: 99 RVA: 0x00003E24 File Offset: 0x00002024
		public bool ReadBoolean()
		{
			byte b;
			MessagePackReader.ThrowInsufficientBufferUnless(this.reader.TryRead(out b));
			if (b == 194)
			{
				return false;
			}
			if (b == 195)
			{
				return true;
			}
			throw MessagePackReader.ThrowInvalidCode(b);
		}

		/// <summary>
		/// Reads a <see cref="T:System.Char" /> from any of:
		/// <see cref="F:MessagePack.MessagePackCode.UInt8" />,
		/// <see cref="F:MessagePack.MessagePackCode.UInt16" />,
		/// or anything between <see cref="F:MessagePack.MessagePackCode.MinFixInt" /> and <see cref="F:MessagePack.MessagePackCode.MaxFixInt" />.
		/// </summary>
		/// <returns>A character.</returns>
		// Token: 0x06000064 RID: 100 RVA: 0x00003E5D File Offset: 0x0000205D
		public char ReadChar()
		{
			return (char)this.ReadUInt16();
		}

		/// <summary>
		/// Reads an <see cref="T:System.Single" /> value from any value encoded with:
		/// <see cref="F:MessagePack.MessagePackCode.Float32" />,
		/// <see cref="F:MessagePack.MessagePackCode.Int8" />,
		/// <see cref="F:MessagePack.MessagePackCode.Int16" />,
		/// <see cref="F:MessagePack.MessagePackCode.Int32" />,
		/// <see cref="F:MessagePack.MessagePackCode.Int64" />,
		/// <see cref="F:MessagePack.MessagePackCode.UInt8" />,
		/// <see cref="F:MessagePack.MessagePackCode.UInt16" />,
		/// <see cref="F:MessagePack.MessagePackCode.UInt32" />,
		/// <see cref="F:MessagePack.MessagePackCode.UInt64" />,
		/// or some value between <see cref="F:MessagePack.MessagePackCode.MinNegativeFixInt" /> and <see cref="F:MessagePack.MessagePackCode.MaxNegativeFixInt" />,
		/// or some value between <see cref="F:MessagePack.MessagePackCode.MinFixInt" /> and <see cref="F:MessagePack.MessagePackCode.MaxFixInt" />.
		/// </summary>
		/// <returns>The value.</returns>
		// Token: 0x06000065 RID: 101 RVA: 0x00003E68 File Offset: 0x00002068
		public float ReadSingle()
		{
			byte b;
			MessagePackReader.ThrowInsufficientBufferUnless(this.reader.TryRead(out b));
			switch (b)
			{
			case 202:
			{
				float result;
				MessagePackReader.ThrowInsufficientBufferUnless(ref this.reader.TryReadBigEndian(out result));
				return result;
			}
			case 203:
			{
				double num;
				MessagePackReader.ThrowInsufficientBufferUnless(ref this.reader.TryReadBigEndian(out num));
				return (float)num;
			}
			case 204:
			{
				byte b2;
				MessagePackReader.ThrowInsufficientBufferUnless(this.reader.TryRead(out b2));
				return (float)b2;
			}
			case 205:
			{
				ushort num2;
				MessagePackReader.ThrowInsufficientBufferUnless(ref this.reader.TryReadBigEndian(out num2));
				return (float)num2;
			}
			case 206:
			{
				uint num3;
				MessagePackReader.ThrowInsufficientBufferUnless(ref this.reader.TryReadBigEndian(out num3));
				return num3;
			}
			case 207:
			{
				ulong num4;
				MessagePackReader.ThrowInsufficientBufferUnless(ref this.reader.TryReadBigEndian(out num4));
				return num4;
			}
			case 208:
			{
				sbyte b3;
				MessagePackReader.ThrowInsufficientBufferUnless(ref this.reader.TryRead(out b3));
				return (float)b3;
			}
			case 209:
			{
				short num5;
				MessagePackReader.ThrowInsufficientBufferUnless(ref this.reader.TryReadBigEndian(out num5));
				return (float)num5;
			}
			case 210:
			{
				int num6;
				MessagePackReader.ThrowInsufficientBufferUnless(ref this.reader.TryReadBigEndian(out num6));
				return (float)num6;
			}
			case 211:
			{
				long num7;
				MessagePackReader.ThrowInsufficientBufferUnless(ref this.reader.TryReadBigEndian(out num7));
				return (float)num7;
			}
			default:
				if (b >= 224 && b <= 255)
				{
					return (float)((sbyte)b);
				}
				if (b >= 0 && b <= 127)
				{
					return (float)b;
				}
				throw MessagePackReader.ThrowInvalidCode(b);
			}
		}

		/// <summary>
		/// Reads an <see cref="T:System.Double" /> value from any value encoded with:
		/// <see cref="F:MessagePack.MessagePackCode.Float64" />,
		/// <see cref="F:MessagePack.MessagePackCode.Float32" />,
		/// <see cref="F:MessagePack.MessagePackCode.Int8" />,
		/// <see cref="F:MessagePack.MessagePackCode.Int16" />,
		/// <see cref="F:MessagePack.MessagePackCode.Int32" />,
		/// <see cref="F:MessagePack.MessagePackCode.Int64" />,
		/// <see cref="F:MessagePack.MessagePackCode.UInt8" />,
		/// <see cref="F:MessagePack.MessagePackCode.UInt16" />,
		/// <see cref="F:MessagePack.MessagePackCode.UInt32" />,
		/// <see cref="F:MessagePack.MessagePackCode.UInt64" />,
		/// or some value between <see cref="F:MessagePack.MessagePackCode.MinNegativeFixInt" /> and <see cref="F:MessagePack.MessagePackCode.MaxNegativeFixInt" />,
		/// or some value between <see cref="F:MessagePack.MessagePackCode.MinFixInt" /> and <see cref="F:MessagePack.MessagePackCode.MaxFixInt" />.
		/// </summary>
		/// <returns>The value.</returns>
		// Token: 0x06000066 RID: 102 RVA: 0x00003FC0 File Offset: 0x000021C0
		public double ReadDouble()
		{
			byte b;
			MessagePackReader.ThrowInsufficientBufferUnless(this.reader.TryRead(out b));
			switch (b)
			{
			case 202:
			{
				float num;
				MessagePackReader.ThrowInsufficientBufferUnless(ref this.reader.TryReadBigEndian(out num));
				return (double)num;
			}
			case 203:
			{
				double result;
				MessagePackReader.ThrowInsufficientBufferUnless(ref this.reader.TryReadBigEndian(out result));
				return result;
			}
			case 204:
			{
				byte b2;
				MessagePackReader.ThrowInsufficientBufferUnless(this.reader.TryRead(out b2));
				return (double)b2;
			}
			case 205:
			{
				short num2;
				MessagePackReader.ThrowInsufficientBufferUnless(ref this.reader.TryReadBigEndian(out num2));
				return (double)((ushort)num2);
			}
			case 206:
			{
				int num3;
				MessagePackReader.ThrowInsufficientBufferUnless(ref this.reader.TryReadBigEndian(out num3));
				return num3;
			}
			case 207:
			{
				long num4;
				MessagePackReader.ThrowInsufficientBufferUnless(ref this.reader.TryReadBigEndian(out num4));
				return num4;
			}
			case 208:
			{
				byte b2;
				MessagePackReader.ThrowInsufficientBufferUnless(this.reader.TryRead(out b2));
				return (double)((sbyte)b2);
			}
			case 209:
			{
				short num2;
				MessagePackReader.ThrowInsufficientBufferUnless(ref this.reader.TryReadBigEndian(out num2));
				return (double)num2;
			}
			case 210:
			{
				int num3;
				MessagePackReader.ThrowInsufficientBufferUnless(ref this.reader.TryReadBigEndian(out num3));
				return (double)num3;
			}
			case 211:
			{
				long num4;
				MessagePackReader.ThrowInsufficientBufferUnless(ref this.reader.TryReadBigEndian(out num4));
				return (double)num4;
			}
			default:
				if (b >= 224 && b <= 255)
				{
					return (double)((sbyte)b);
				}
				if (b >= 0 && b <= 127)
				{
					return (double)b;
				}
				throw MessagePackReader.ThrowInvalidCode(b);
			}
		}

		/// <summary>
		/// Reads a <see cref="T:System.DateTime" /> from a value encoded with
		/// <see cref="F:MessagePack.MessagePackCode.FixExt4" />,
		/// <see cref="F:MessagePack.MessagePackCode.FixExt8" />, or
		/// <see cref="F:MessagePack.MessagePackCode.Ext8" />.
		/// Expects extension type code <see cref="F:MessagePack.ReservedMessagePackExtensionTypeCode.DateTime" />.
		/// </summary>
		/// <returns>The value.</returns>
		// Token: 0x06000067 RID: 103 RVA: 0x00004119 File Offset: 0x00002319
		public DateTime ReadDateTime()
		{
			return this.ReadDateTime(this.ReadExtensionFormatHeader());
		}

		/// <summary>
		/// Reads a <see cref="T:System.DateTime" /> from a value encoded with
		/// <see cref="F:MessagePack.MessagePackCode.FixExt4" />,
		/// <see cref="F:MessagePack.MessagePackCode.FixExt8" />,
		/// <see cref="F:MessagePack.MessagePackCode.Ext8" />.
		/// Expects extension type code <see cref="F:MessagePack.ReservedMessagePackExtensionTypeCode.DateTime" />.
		/// </summary>
		/// <param name="header">The extension header that was already read.</param>
		/// <returns>The value.</returns>
		// Token: 0x06000068 RID: 104 RVA: 0x00004128 File Offset: 0x00002328
		public DateTime ReadDateTime(ExtensionHeader header)
		{
			if (header.TypeCode != -1)
			{
				throw new MessagePackSerializationException(string.Format("Extension TypeCode is invalid. typeCode: {0}", header.TypeCode));
			}
			uint length = header.Length;
			int num;
			if (length == 4U)
			{
				MessagePackReader.ThrowInsufficientBufferUnless(ref this.reader.TryReadBigEndian(out num));
				return DateTimeConstants.UnixEpoch.AddSeconds(num);
			}
			long num2;
			long num4;
			if (length == 8U)
			{
				MessagePackReader.ThrowInsufficientBufferUnless(ref this.reader.TryReadBigEndian(out num2));
				long num3 = num2;
				num4 = checked((long)((ulong)num3 >> 34));
				ulong num5 = (ulong)(num3 & 17179869183L);
				return DateTimeConstants.UnixEpoch.AddSeconds(num5).AddTicks(num4 / 100L);
			}
			if (length != 12U)
			{
				throw new MessagePackSerializationException(string.Format("Length of extension was {0}. Either 4 or 8 were expected.", header.Length));
			}
			MessagePackReader.ThrowInsufficientBufferUnless(ref this.reader.TryReadBigEndian(out num));
			num4 = (long)((ulong)num);
			MessagePackReader.ThrowInsufficientBufferUnless(ref this.reader.TryReadBigEndian(out num2));
			return DateTimeConstants.UnixEpoch.AddSeconds((double)num2).AddTicks(num4 / 100L);
		}

		/// <summary>
		/// Reads a span of bytes, whose length is determined by a header of one of these types:
		/// <see cref="F:MessagePack.MessagePackCode.Bin8" />,
		/// <see cref="F:MessagePack.MessagePackCode.Bin16" />,
		/// <see cref="F:MessagePack.MessagePackCode.Bin32" />,
		/// or to support OldSpec compatibility:
		/// <see cref="F:MessagePack.MessagePackCode.Str16" />,
		/// <see cref="F:MessagePack.MessagePackCode.Str32" />,
		/// or something between <see cref="F:MessagePack.MessagePackCode.MinFixStr" /> and <see cref="F:MessagePack.MessagePackCode.MaxFixStr" />.
		/// </summary>
		/// <returns>
		/// A sequence of bytes, or <c>null</c> if the read token is <see cref="F:MessagePack.MessagePackCode.Nil" />.
		/// The data is a slice from the original sequence passed to this reader's constructor.
		/// </returns>
		// Token: 0x06000069 RID: 105 RVA: 0x00004244 File Offset: 0x00002444
		public ReadOnlySequence<byte>? ReadBytes()
		{
			if (this.TryReadNil())
			{
				return null;
			}
			int bytesLength = this.GetBytesLength();
			MessagePackReader.ThrowInsufficientBufferUnless(this.reader.Remaining >= (long)bytesLength);
			ReadOnlySequence<byte> value = this.reader.Sequence.Slice(this.reader.Position, bytesLength);
			this.reader.Advance((long)bytesLength);
			return new ReadOnlySequence<byte>?(value);
		}

		/// <summary>
		/// Reads a string of bytes, whose length is determined by a header of one of these types:
		/// <see cref="F:MessagePack.MessagePackCode.Str8" />,
		/// <see cref="F:MessagePack.MessagePackCode.Str16" />,
		/// <see cref="F:MessagePack.MessagePackCode.Str32" />,
		/// or a code between <see cref="F:MessagePack.MessagePackCode.MinFixStr" /> and <see cref="F:MessagePack.MessagePackCode.MaxFixStr" />.
		/// </summary>
		/// <returns>
		/// The sequence of bytes, or <c>null</c> if the read token is <see cref="F:MessagePack.MessagePackCode.Nil" />.
		/// The data is a slice from the original sequence passed to this reader's constructor.
		/// </returns>
		// Token: 0x0600006A RID: 106 RVA: 0x000042B4 File Offset: 0x000024B4
		public ReadOnlySequence<byte>? ReadStringSequence()
		{
			if (this.TryReadNil())
			{
				return null;
			}
			int stringLengthInBytes = this.GetStringLengthInBytes();
			MessagePackReader.ThrowInsufficientBufferUnless(this.reader.Remaining >= (long)stringLengthInBytes);
			ReadOnlySequence<byte> value = this.reader.Sequence.Slice(this.reader.Position, stringLengthInBytes);
			this.reader.Advance((long)stringLengthInBytes);
			return new ReadOnlySequence<byte>?(value);
		}

		/// <summary>
		/// Reads a string of bytes, whose length is determined by a header of one of these types:
		/// <see cref="F:MessagePack.MessagePackCode.Str8" />,
		/// <see cref="F:MessagePack.MessagePackCode.Str16" />,
		/// <see cref="F:MessagePack.MessagePackCode.Str32" />,
		/// or a code between <see cref="F:MessagePack.MessagePackCode.MinFixStr" /> and <see cref="F:MessagePack.MessagePackCode.MaxFixStr" />.
		/// </summary>
		/// <param name="span">Receives the span to the string.</param>
		/// <returns>
		/// <c>true</c> if the string is contiguous in memory such that it could be set as a single span.
		/// <c>false</c> if the read token is <see cref="F:MessagePack.MessagePackCode.Nil" /> or the string is not in a contiguous span.
		/// </returns>
		/// <remarks>
		/// Callers should generally be prepared for a <c>false</c> result and failover to calling <see cref="M:MessagePack.MessagePackReader.ReadStringSequence" />
		/// which can represent a <c>null</c> result and handle strings that are not contiguous in memory.
		/// </remarks>
		// Token: 0x0600006B RID: 107 RVA: 0x00004324 File Offset: 0x00002524
		public bool TryReadStringSpan(out ReadOnlySpan<byte> span)
		{
			if (this.IsNil)
			{
				span = default(ReadOnlySpan<byte>);
				return false;
			}
			long consumed = this.reader.Consumed;
			int stringLengthInBytes = this.GetStringLengthInBytes();
			MessagePackReader.ThrowInsufficientBufferUnless(this.reader.Remaining >= (long)stringLengthInBytes);
			if (checked(this.reader.CurrentSpanIndex + stringLengthInBytes) <= this.reader.CurrentSpan.Length)
			{
				span = this.reader.CurrentSpan.Slice(this.reader.CurrentSpanIndex, stringLengthInBytes);
				this.reader.Advance((long)stringLengthInBytes);
				return true;
			}
			this.reader.Rewind(checked(this.reader.Consumed - consumed));
			span = default(ReadOnlySpan<byte>);
			return false;
		}

		/// <summary>
		/// Reads a string, whose length is determined by a header of one of these types:
		/// <see cref="F:MessagePack.MessagePackCode.Str8" />,
		/// <see cref="F:MessagePack.MessagePackCode.Str16" />,
		/// <see cref="F:MessagePack.MessagePackCode.Str32" />,
		/// or a code between <see cref="F:MessagePack.MessagePackCode.MinFixStr" /> and <see cref="F:MessagePack.MessagePackCode.MaxFixStr" />.
		/// </summary>
		/// <returns>A string, or <c>null</c> if the current msgpack token is <see cref="F:MessagePack.MessagePackCode.Nil" />.</returns>
		// Token: 0x0600006C RID: 108 RVA: 0x000043E4 File Offset: 0x000025E4
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public string ReadString()
		{
			if (this.TryReadNil())
			{
				return null;
			}
			int stringLengthInBytes = this.GetStringLengthInBytes();
			ReadOnlySpan<byte> unreadSpan = this.reader.UnreadSpan;
			if (unreadSpan.Length >= stringLengthInBytes)
			{
				string @string = StringEncoding.UTF8.GetString(unreadSpan.Slice(0, stringLengthInBytes));
				this.reader.Advance((long)stringLengthInBytes);
				return @string;
			}
			return this.ReadStringSlow(stringLengthInBytes);
		}

		/// <summary>
		/// Reads an extension format header, based on one of these codes:
		/// <see cref="F:MessagePack.MessagePackCode.FixExt1" />,
		/// <see cref="F:MessagePack.MessagePackCode.FixExt2" />,
		/// <see cref="F:MessagePack.MessagePackCode.FixExt4" />,
		/// <see cref="F:MessagePack.MessagePackCode.FixExt8" />,
		/// <see cref="F:MessagePack.MessagePackCode.FixExt16" />,
		/// <see cref="F:MessagePack.MessagePackCode.Ext8" />,
		/// <see cref="F:MessagePack.MessagePackCode.Ext16" />, or
		/// <see cref="F:MessagePack.MessagePackCode.Ext32" />.
		/// </summary>
		/// <returns>The extension header.</returns>
		/// <exception cref="T:System.IO.EndOfStreamException">
		/// Thrown if the header cannot be read in the bytes left in the <see cref="P:MessagePack.MessagePackReader.Sequence" />
		/// or if it is clear that there are insufficient bytes remaining after the header to include all the bytes the header claims to be there.
		/// </exception>
		/// <exception cref="T:MessagePack.MessagePackSerializationException">Thrown if a code other than an extension format header is encountered.</exception>
		// Token: 0x0600006D RID: 109 RVA: 0x00004440 File Offset: 0x00002640
		public ExtensionHeader ReadExtensionFormatHeader()
		{
			ExtensionHeader result;
			MessagePackReader.ThrowInsufficientBufferUnless(this.TryReadExtensionFormatHeader(out result));
			MessagePackReader.ThrowInsufficientBufferUnless(this.reader.Remaining >= (long)((ulong)result.Length));
			return result;
		}

		/// <summary>
		/// Reads an extension format header, based on one of these codes:
		/// <see cref="F:MessagePack.MessagePackCode.FixExt1" />,
		/// <see cref="F:MessagePack.MessagePackCode.FixExt2" />,
		/// <see cref="F:MessagePack.MessagePackCode.FixExt4" />,
		/// <see cref="F:MessagePack.MessagePackCode.FixExt8" />,
		/// <see cref="F:MessagePack.MessagePackCode.FixExt16" />,
		/// <see cref="F:MessagePack.MessagePackCode.Ext8" />,
		/// <see cref="F:MessagePack.MessagePackCode.Ext16" />, or
		/// <see cref="F:MessagePack.MessagePackCode.Ext32" />
		/// if there is sufficient buffer to read it.
		/// </summary>
		/// <param name="extensionHeader">Receives the extension header if the remaining bytes in the <see cref="P:MessagePack.MessagePackReader.Sequence" /> fully describe the header.</param>
		/// <returns>The number of key=value pairs in the map.</returns>
		/// <exception cref="T:MessagePack.MessagePackSerializationException">Thrown if a code other than an extension format header is encountered.</exception>
		/// <remarks>
		/// When this method returns <c>false</c> the position of the reader is left in an undefined position.
		/// The caller is expected to recreate the reader (presumably with a longer sequence to read from) before continuing.
		/// </remarks>
		// Token: 0x0600006E RID: 110 RVA: 0x00004478 File Offset: 0x00002678
		public bool TryReadExtensionFormatHeader(out ExtensionHeader extensionHeader)
		{
			extensionHeader = default(ExtensionHeader);
			byte code;
			if (!this.reader.TryRead(out code))
			{
				return false;
			}
			uint length;
			switch (code)
			{
			case 199:
			{
				byte b;
				if (!this.reader.TryRead(out b))
				{
					return false;
				}
				length = (uint)b;
				break;
			}
			case 200:
			{
				short num;
				if (!ref this.reader.TryReadBigEndian(out num))
				{
					return false;
				}
				length = (uint)((ushort)num);
				break;
			}
			case 201:
			{
				int num2;
				if (!ref this.reader.TryReadBigEndian(out num2))
				{
					return false;
				}
				length = (uint)num2;
				break;
			}
			default:
				switch (code)
				{
				case 212:
					length = 1U;
					break;
				case 213:
					length = 2U;
					break;
				case 214:
					length = 4U;
					break;
				case 215:
					length = 8U;
					break;
				case 216:
					length = 16U;
					break;
				default:
					throw MessagePackReader.ThrowInvalidCode(code);
				}
				break;
			}
			byte b2;
			if (!this.reader.TryRead(out b2))
			{
				return false;
			}
			extensionHeader = new ExtensionHeader((sbyte)b2, length);
			return true;
		}

		/// <summary>
		/// Reads an extension format header and data, based on one of these codes:
		/// <see cref="F:MessagePack.MessagePackCode.FixExt1" />,
		/// <see cref="F:MessagePack.MessagePackCode.FixExt2" />,
		/// <see cref="F:MessagePack.MessagePackCode.FixExt4" />,
		/// <see cref="F:MessagePack.MessagePackCode.FixExt8" />,
		/// <see cref="F:MessagePack.MessagePackCode.FixExt16" />,
		/// <see cref="F:MessagePack.MessagePackCode.Ext8" />,
		/// <see cref="F:MessagePack.MessagePackCode.Ext16" />, or
		/// <see cref="F:MessagePack.MessagePackCode.Ext32" />.
		/// </summary>
		/// <returns>
		/// The extension format.
		/// The data is a slice from the original sequence passed to this reader's constructor.
		/// </returns>
		// Token: 0x0600006F RID: 111 RVA: 0x00004558 File Offset: 0x00002758
		public ExtensionResult ReadExtensionFormat()
		{
			ExtensionHeader extensionHeader = this.ReadExtensionFormatHeader();
			ExtensionResult result;
			try
			{
				ReadOnlySequence<byte> data = this.reader.Sequence.Slice(this.reader.Position, (long)((ulong)extensionHeader.Length));
				this.reader.Advance((long)((ulong)extensionHeader.Length));
				result = new ExtensionResult(extensionHeader.TypeCode, data);
			}
			catch (ArgumentOutOfRangeException innerException)
			{
				throw MessagePackReader.ThrowNotEnoughBytesException(innerException);
			}
			return result;
		}

		/// <summary>
		/// Throws an exception indicating that there aren't enough bytes remaining in the buffer to store
		/// the promised data.
		/// </summary>
		// Token: 0x06000070 RID: 112 RVA: 0x000045D0 File Offset: 0x000027D0
		private static EndOfStreamException ThrowNotEnoughBytesException()
		{
			throw new EndOfStreamException();
		}

		/// <summary>
		/// Throws an exception indicating that there aren't enough bytes remaining in the buffer to store
		/// the promised data.
		/// </summary>
		// Token: 0x06000071 RID: 113 RVA: 0x000045D7 File Offset: 0x000027D7
		private static EndOfStreamException ThrowNotEnoughBytesException(Exception innerException)
		{
			throw new EndOfStreamException(new EndOfStreamException().Message, innerException);
		}

		/// <summary>
		/// Throws an <see cref="T:MessagePack.MessagePackSerializationException" /> explaining an unexpected code was encountered.
		/// </summary>
		/// <param name="code">The code that was encountered.</param>
		/// <returns>Nothing. This method always throws.</returns>
		// Token: 0x06000072 RID: 114 RVA: 0x000045E9 File Offset: 0x000027E9
		private static Exception ThrowInvalidCode(byte code)
		{
			throw new MessagePackSerializationException(string.Format("Unexpected msgpack code {0} ({1}) encountered.", code, MessagePackCode.ToFormatName(code)));
		}

		/// <summary>
		/// Throws <see cref="T:System.IO.EndOfStreamException" /> if a condition is false.
		/// </summary>
		/// <param name="condition">A boolean value.</param>
		/// <exception cref="T:System.IO.EndOfStreamException">Thrown if <paramref name="condition" /> is <c>false</c>.</exception>
		// Token: 0x06000073 RID: 115 RVA: 0x00004606 File Offset: 0x00002806
		private static void ThrowInsufficientBufferUnless(bool condition)
		{
			if (!condition)
			{
				MessagePackReader.ThrowNotEnoughBytesException();
			}
		}

		// Token: 0x06000074 RID: 116 RVA: 0x00004614 File Offset: 0x00002814
		private int GetBytesLength()
		{
			int result;
			MessagePackReader.ThrowInsufficientBufferUnless(this.TryGetBytesLength(out result));
			return result;
		}

		// Token: 0x06000075 RID: 117 RVA: 0x00004630 File Offset: 0x00002830
		private bool TryGetBytesLength(out int length)
		{
			byte b;
			if (!this.reader.TryRead(out b))
			{
				length = 0;
				return false;
			}
			switch (b)
			{
			case 196:
			{
				byte b2;
				if (this.reader.TryRead(out b2))
				{
					length = (int)b2;
					return true;
				}
				goto IL_96;
			}
			case 197:
				break;
			case 198:
				goto IL_67;
			default:
				if (b != 218)
				{
					if (b == 219)
					{
						goto IL_67;
					}
					if (b >= 160 && b <= 191)
					{
						length = (int)(b & 31);
						return true;
					}
					throw MessagePackReader.ThrowInvalidCode(b);
				}
				break;
			}
			short num;
			if (ref this.reader.TryReadBigEndian(out num))
			{
				length = (int)((ushort)num);
				return true;
			}
			goto IL_96;
			IL_67:
			if (ref this.reader.TryReadBigEndian(out length))
			{
				return true;
			}
			IL_96:
			length = 0;
			return false;
		}

		/// <summary>
		/// Gets the length of the next string.
		/// </summary>
		/// <param name="length">Receives the length of the next string, if there were enough bytes to read it.</param>
		/// <returns><c>true</c> if there were enough bytes to read the length of the next string; <c>false</c> otherwise.</returns>
		// Token: 0x06000076 RID: 118 RVA: 0x000046D8 File Offset: 0x000028D8
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private bool TryGetStringLengthInBytes(out int length)
		{
			byte b;
			if (!this.reader.TryRead(out b))
			{
				length = 0;
				return false;
			}
			if (b >= 160 && b <= 191)
			{
				length = (int)(b & 31);
				return true;
			}
			return this.TryGetStringLengthInBytesSlow(b, out length);
		}

		/// <summary>
		/// Gets the length of the next string.
		/// </summary>
		/// <returns>The length of the next string.</returns>
		// Token: 0x06000077 RID: 119 RVA: 0x0000471C File Offset: 0x0000291C
		private int GetStringLengthInBytes()
		{
			int result;
			MessagePackReader.ThrowInsufficientBufferUnless(this.TryGetStringLengthInBytes(out result));
			return result;
		}

		// Token: 0x06000078 RID: 120 RVA: 0x00004738 File Offset: 0x00002938
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private bool TryGetStringLengthInBytesSlow(byte code, out int length)
		{
			switch (code)
			{
			case 217:
			{
				byte b;
				if (this.reader.TryRead(out b))
				{
					length = (int)b;
					return true;
				}
				break;
			}
			case 218:
			{
				short num;
				if (ref this.reader.TryReadBigEndian(out num))
				{
					length = (int)((ushort)num);
					return true;
				}
				break;
			}
			case 219:
			{
				int num2;
				if (ref this.reader.TryReadBigEndian(out num2))
				{
					length = num2;
					return true;
				}
				break;
			}
			default:
				if (code >= 160 && code <= 191)
				{
					length = (int)(code & 31);
					return true;
				}
				throw MessagePackReader.ThrowInvalidCode(code);
			}
			length = 0;
			return false;
		}

		/// <summary>
		/// Reads a string assuming that it is spread across multiple spans in the <see cref="T:System.Buffers.ReadOnlySequence`1" />.
		/// </summary>
		/// <param name="byteLength">The length of the string to be decoded, in bytes.</param>
		/// <returns>The decoded string.</returns>
		// Token: 0x06000079 RID: 121 RVA: 0x000047C0 File Offset: 0x000029C0
		private unsafe string ReadStringSlow(int byteLength)
		{
			MessagePackReader.ThrowInsufficientBufferUnless(this.reader.Remaining >= (long)byteLength);
			int maxCharCount = StringEncoding.UTF8.GetMaxCharCount(byteLength);
			char[] array = ArrayPool<char>.Shared.Rent(maxCharCount);
			Decoder decoder = StringEncoding.UTF8.GetDecoder();
			int i = byteLength;
			int num = 0;
			while (i > 0)
			{
				int num2 = Math.Min(i, this.reader.UnreadSpan.Length);
				checked
				{
					i -= num2;
					bool flush = i == 0;
					fixed (byte* pinnableReference = this.reader.UnreadSpan.GetPinnableReference())
					{
						byte* bytes = pinnableReference;
						fixed (char* ptr = &array[num])
						{
							char* chars = ptr;
							num += decoder.GetChars(bytes, num2, chars, array.Length - num, flush);
						}
					}
				}
				this.reader.Advance((long)num2);
			}
			string result = new string(array, 0, num);
			ArrayPool<char>.Shared.Return(array, false);
			return result;
		}

		// Token: 0x0600007A RID: 122 RVA: 0x000048B0 File Offset: 0x00002AB0
		private bool TrySkipNextArray()
		{
			int count;
			return this.TryReadArrayHeader(out count) && this.TrySkip(count);
		}

		// Token: 0x0600007B RID: 123 RVA: 0x000048D0 File Offset: 0x00002AD0
		private bool TrySkipNextMap()
		{
			int num;
			return this.TryReadMapHeader(out num) && this.TrySkip(checked(num * 2));
		}

		// Token: 0x0600007C RID: 124 RVA: 0x000048F4 File Offset: 0x00002AF4
		private bool TrySkip(int count)
		{
			checked
			{
				for (int i = 0; i < count; i++)
				{
					if (!this.TrySkip())
					{
						return false;
					}
				}
				return true;
			}
		}

		/// <summary>
		/// The reader over the sequence.
		/// </summary>
		// Token: 0x04000028 RID: 40
		private SequenceReader<byte> reader;
	}
}
