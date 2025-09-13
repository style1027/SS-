using System;
using System.Buffers;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using MessagePack.Formatters;
using MessagePack.Internal;
using MessagePack.LZ4;
using MessagePack.Resolvers;
using Nerdbank.Streams;

namespace MessagePack
{
	/// <summary>
	/// High-Level API of MessagePack for C#.
	/// </summary>
	// Token: 0x0200000E RID: 14
	public static class MessagePackSerializer
	{
		/// <summary>
		/// Gets or sets the default set of options to use when not explicitly specified for a method call.
		/// </summary>
		/// <value>The default value is <see cref="P:MessagePack.MessagePackSerializerOptions.Standard" />.</value>
		/// <remarks>
		/// This is an AppDomain or process-wide setting.
		/// If you're writing a library, you should NOT set or rely on this property but should instead pass
		/// in <see cref="P:MessagePack.MessagePackSerializerOptions.Standard" /> (or the required options) explicitly to every method call
		/// to guarantee appropriate behavior in any application.
		/// If you are an app author, realize that setting this property impacts the entire application so it should only be
		/// set once, and before any use of <see cref="T:MessagePack.MessagePackSerializer" /> occurs.
		/// </remarks>
		// Token: 0x17000011 RID: 17
		// (get) Token: 0x0600007D RID: 125 RVA: 0x00004918 File Offset: 0x00002B18
		// (set) Token: 0x0600007E RID: 126 RVA: 0x00004930 File Offset: 0x00002B30
		public static MessagePackSerializerOptions DefaultOptions
		{
			get
			{
				if (MessagePackSerializer.defaultOptions == null)
				{
					MessagePackSerializer.defaultOptions = MessagePackSerializerOptions.Standard;
				}
				return MessagePackSerializer.defaultOptions;
			}
			set
			{
				MessagePackSerializer.defaultOptions = value;
			}
		}

		/// <summary>
		/// Serializes a given value with the specified buffer writer.
		/// </summary>
		/// <param name="writer">The buffer writer to serialize with.</param>
		/// <param name="value">The value to serialize.</param>
		/// <param name="options">The options. Use <c>null</c> to use default options.</param>
		/// <param name="cancellationToken">A cancellation token.</param>
		/// <exception cref="T:MessagePack.MessagePackSerializationException">Thrown when any error occurs during serialization.</exception>
		// Token: 0x0600007F RID: 127 RVA: 0x00004938 File Offset: 0x00002B38
		public static void Serialize<T>(IBufferWriter<byte> writer, T value, MessagePackSerializerOptions options = null, CancellationToken cancellationToken = default(CancellationToken))
		{
			MessagePackWriter messagePackWriter = new MessagePackWriter(writer)
			{
				CancellationToken = cancellationToken
			};
			MessagePackSerializer.Serialize<T>(ref messagePackWriter, value, options);
			messagePackWriter.Flush();
		}

		/// <summary>
		/// Serializes a given value with the specified buffer writer.
		/// </summary>
		/// <param name="writer">The buffer writer to serialize with.</param>
		/// <param name="value">The value to serialize.</param>
		/// <param name="options">The options. Use <c>null</c> to use default options.</param>
		/// <exception cref="T:MessagePack.MessagePackSerializationException">Thrown when any error occurs during serialization.</exception>
		// Token: 0x06000080 RID: 128 RVA: 0x00004968 File Offset: 0x00002B68
		public static void Serialize<T>(ref MessagePackWriter writer, T value, MessagePackSerializerOptions options = null)
		{
			options = (options ?? MessagePackSerializer.DefaultOptions);
			bool oldSpec = writer.OldSpec;
			if (options.OldSpec != null)
			{
				writer.OldSpec = options.OldSpec.Value;
			}
			try
			{
				if (options.Compression.IsCompression() && !MessagePackSerializer.PrimitiveChecker<T>.IsMessagePackFixedSizePrimitive)
				{
					using (SequencePool.Rental rental = options.SequencePool.Rent())
					{
						Sequence<byte> value2 = rental.Value;
						MessagePackWriter messagePackWriter = writer.Clone(value2);
						options.Resolver.GetFormatterWithVerify<T>().Serialize(ref messagePackWriter, value, options);
						messagePackWriter.Flush();
						ReadOnlySequence<byte> readOnlySequence = value2;
						MessagePackSerializer.ToLZ4BinaryCore(readOnlySequence, ref writer, options.Compression, options.CompressionMinLength);
						goto IL_C3;
					}
				}
				options.Resolver.GetFormatterWithVerify<T>().Serialize(ref writer, value, options);
				IL_C3:;
			}
			catch (Exception inner)
			{
				throw new MessagePackSerializationException("Failed to serialize " + typeof(T).FullName + " value.", inner);
			}
			finally
			{
				writer.OldSpec = oldSpec;
			}
		}

		/// <summary>
		/// Serializes a given value with the specified buffer writer.
		/// </summary>
		/// <param name="value">The value to serialize.</param>
		/// <param name="options">The options. Use <c>null</c> to use default options.</param>
		/// <param name="cancellationToken">A cancellation token.</param>
		/// <returns>A byte array with the serialized value.</returns>
		/// <exception cref="T:MessagePack.MessagePackSerializationException">Thrown when any error occurs during serialization.</exception>
		// Token: 0x06000081 RID: 129 RVA: 0x00004A94 File Offset: 0x00002C94
		public static byte[] Serialize<T>(T value, MessagePackSerializerOptions options = null, CancellationToken cancellationToken = default(CancellationToken))
		{
			byte[] array = MessagePackSerializer.scratchArray;
			if (array == null)
			{
				array = (MessagePackSerializer.scratchArray = new byte[65536]);
			}
			options = (options ?? MessagePackSerializer.DefaultOptions);
			MessagePackWriter messagePackWriter = new MessagePackWriter(options.SequencePool, array)
			{
				CancellationToken = cancellationToken
			};
			MessagePackSerializer.Serialize<T>(ref messagePackWriter, value, options);
			return messagePackWriter.FlushAndGetArray();
		}

		/// <summary>
		/// Serializes a given value to the specified stream.
		/// </summary>
		/// <param name="stream">The stream to serialize to.</param>
		/// <param name="value">The value to serialize.</param>
		/// <param name="options">The options. Use <c>null</c> to use default options.</param>
		/// <param name="cancellationToken">A cancellation token.</param>
		/// <exception cref="T:MessagePack.MessagePackSerializationException">Thrown when any error occurs during serialization.</exception>
		// Token: 0x06000082 RID: 130 RVA: 0x00004AF0 File Offset: 0x00002CF0
		public static void Serialize<T>(Stream stream, T value, MessagePackSerializerOptions options = null, CancellationToken cancellationToken = default(CancellationToken))
		{
			options = (options ?? MessagePackSerializer.DefaultOptions);
			cancellationToken.ThrowIfCancellationRequested();
			using (SequencePool.Rental rental = options.SequencePool.Rent())
			{
				MessagePackSerializer.Serialize<T>(rental.Value, value, options, cancellationToken);
				try
				{
					foreach (ReadOnlyMemory<byte> readOnlyMemory in rental.Value.AsReadOnlySequence)
					{
						cancellationToken.ThrowIfCancellationRequested();
						stream.Write(readOnlyMemory.Span);
					}
				}
				catch (Exception inner)
				{
					throw new MessagePackSerializationException("Error occurred while writing the serialized data to the stream.", inner);
				}
			}
		}

		/// <summary>
		/// Serializes a given value to the specified stream.
		/// </summary>
		/// <param name="stream">The stream to serialize to.</param>
		/// <param name="value">The value to serialize.</param>
		/// <param name="options">The options. Use <c>null</c> to use default options.</param>
		/// <param name="cancellationToken">A cancellation token.</param>
		/// <returns>A task that completes with the result of the async serialization operation.</returns>
		/// <exception cref="T:MessagePack.MessagePackSerializationException">Thrown when any error occurs during serialization.</exception>
		// Token: 0x06000083 RID: 131 RVA: 0x00004BA4 File Offset: 0x00002DA4
		public static Task SerializeAsync<T>(Stream stream, T value, MessagePackSerializerOptions options = null, CancellationToken cancellationToken = default(CancellationToken))
		{
			MessagePackSerializer.<SerializeAsync>d__10<T> <SerializeAsync>d__;
			<SerializeAsync>d__.<>t__builder = AsyncTaskMethodBuilder.Create();
			<SerializeAsync>d__.stream = stream;
			<SerializeAsync>d__.value = value;
			<SerializeAsync>d__.options = options;
			<SerializeAsync>d__.cancellationToken = cancellationToken;
			<SerializeAsync>d__.<>1__state = -1;
			<SerializeAsync>d__.<>t__builder.Start<MessagePackSerializer.<SerializeAsync>d__10<T>>(ref <SerializeAsync>d__);
			return <SerializeAsync>d__.<>t__builder.Task;
		}

		/// <summary>
		/// Deserializes a value of a given type from a sequence of bytes.
		/// </summary>
		/// <typeparam name="T">The type of value to deserialize.</typeparam>
		/// <param name="byteSequence">The sequence to deserialize from.</param>
		/// <param name="options">The options. Use <c>null</c> to use default options.</param>
		/// <param name="cancellationToken">A cancellation token.</param>
		/// <returns>The deserialized value.</returns>
		/// <exception cref="T:MessagePack.MessagePackSerializationException">Thrown when any error occurs during deserialization.</exception>
		// Token: 0x06000084 RID: 132 RVA: 0x00004C00 File Offset: 0x00002E00
		public static T Deserialize<T>(in ReadOnlySequence<byte> byteSequence, MessagePackSerializerOptions options = null, CancellationToken cancellationToken = default(CancellationToken))
		{
			MessagePackReader messagePackReader = new MessagePackReader(ref byteSequence)
			{
				CancellationToken = cancellationToken
			};
			return MessagePackSerializer.Deserialize<T>(ref messagePackReader, options);
		}

		/// <summary>
		/// Deserializes a value of a given type from a sequence of bytes.
		/// </summary>
		/// <typeparam name="T">The type of value to deserialize.</typeparam>
		/// <param name="reader">The reader to deserialize from.</param>
		/// <param name="options">The options. Use <c>null</c> to use default options.</param>
		/// <returns>The deserialized value.</returns>
		/// <exception cref="T:MessagePack.MessagePackSerializationException">Thrown when any error occurs during deserialization.</exception>
		// Token: 0x06000085 RID: 133 RVA: 0x00004C28 File Offset: 0x00002E28
		public static T Deserialize<T>(ref MessagePackReader reader, MessagePackSerializerOptions options = null)
		{
			options = (options ?? MessagePackSerializer.DefaultOptions);
			T result;
			try
			{
				if (options.Compression.IsCompression())
				{
					using (SequencePool.Rental rental = options.SequencePool.Rent())
					{
						Sequence<byte> value = rental.Value;
						if (MessagePackSerializer.TryDecompress(ref reader, value))
						{
							ReadOnlySequence<byte> asReadOnlySequence = value.AsReadOnlySequence;
							MessagePackReader messagePackReader = reader.Clone(asReadOnlySequence);
							return options.Resolver.GetFormatterWithVerify<T>().Deserialize(ref messagePackReader, options);
						}
						return options.Resolver.GetFormatterWithVerify<T>().Deserialize(ref reader, options);
					}
				}
				result = options.Resolver.GetFormatterWithVerify<T>().Deserialize(ref reader, options);
			}
			catch (Exception inner)
			{
				throw new MessagePackSerializationException("Failed to deserialize " + typeof(T).FullName + " value.", inner);
			}
			return result;
		}

		/// <summary>
		/// Deserializes a value of a given type from a sequence of bytes.
		/// </summary>
		/// <typeparam name="T">The type of value to deserialize.</typeparam>
		/// <param name="buffer">The buffer to deserialize from.</param>
		/// <param name="options">The options. Use <c>null</c> to use default options.</param>
		/// <param name="cancellationToken">A cancellation token.</param>
		/// <returns>The deserialized value.</returns>
		/// <exception cref="T:MessagePack.MessagePackSerializationException">Thrown when any error occurs during deserialization.</exception>
		// Token: 0x06000086 RID: 134 RVA: 0x00004D14 File Offset: 0x00002F14
		public static T Deserialize<T>(ReadOnlyMemory<byte> buffer, MessagePackSerializerOptions options = null, CancellationToken cancellationToken = default(CancellationToken))
		{
			MessagePackReader messagePackReader = new MessagePackReader(buffer)
			{
				CancellationToken = cancellationToken
			};
			return MessagePackSerializer.Deserialize<T>(ref messagePackReader, options);
		}

		/// <summary>
		/// Deserializes a value of a given type from a sequence of bytes.
		/// </summary>
		/// <typeparam name="T">The type of value to deserialize.</typeparam>
		/// <param name="buffer">The memory to deserialize from.</param>
		/// <param name="bytesRead">The number of bytes read.</param>
		/// <param name="cancellationToken">A cancellation token.</param>
		/// <returns>The deserialized value.</returns>
		/// <exception cref="T:MessagePack.MessagePackSerializationException">Thrown when any error occurs during deserialization.</exception>
		// Token: 0x06000087 RID: 135 RVA: 0x00004D3B File Offset: 0x00002F3B
		public static T Deserialize<T>(ReadOnlyMemory<byte> buffer, out int bytesRead, CancellationToken cancellationToken = default(CancellationToken))
		{
			return MessagePackSerializer.Deserialize<T>(buffer, null, out bytesRead, cancellationToken);
		}

		/// <summary>
		/// Deserializes a value of a given type from a sequence of bytes.
		/// </summary>
		/// <typeparam name="T">The type of value to deserialize.</typeparam>
		/// <param name="buffer">The memory to deserialize from.</param>
		/// <param name="options">The options. Use <c>null</c> to use default options.</param>
		/// <param name="bytesRead">The number of bytes read.</param>
		/// <param name="cancellationToken">A cancellation token.</param>
		/// <returns>The deserialized value.</returns>
		/// <exception cref="T:MessagePack.MessagePackSerializationException">Thrown when any error occurs during deserialization.</exception>
		// Token: 0x06000088 RID: 136 RVA: 0x00004D48 File Offset: 0x00002F48
		public static T Deserialize<T>(ReadOnlyMemory<byte> buffer, MessagePackSerializerOptions options, out int bytesRead, CancellationToken cancellationToken = default(CancellationToken))
		{
			MessagePackReader messagePackReader = new MessagePackReader(buffer)
			{
				CancellationToken = cancellationToken
			};
			T result = MessagePackSerializer.Deserialize<T>(ref messagePackReader, options);
			bytesRead = buffer.Slice(0, checked((int)messagePackReader.Consumed)).Length;
			return result;
		}

		/// <summary>
		/// Deserializes the entire content of a <see cref="T:System.IO.Stream" />.
		/// </summary>
		/// <typeparam name="T">The type of value to deserialize.</typeparam>
		/// <param name="stream">
		/// The stream to deserialize from.
		/// The entire stream will be read, and the first msgpack token deserialized will be returned.
		/// If <see cref="P:System.IO.Stream.CanSeek" /> is true on the stream, its position will be set to just after the last deserialized byte.
		/// </param>
		/// <param name="options">The options. Use <c>null</c> to use default options.</param>
		/// <param name="cancellationToken">A cancellation token.</param>
		/// <returns>The deserialized value.</returns>
		/// <exception cref="T:MessagePack.MessagePackSerializationException">Thrown when any error occurs during deserialization.</exception>
		/// <remarks>
		/// If multiple top-level msgpack data structures are expected on the stream, use <see cref="T:MessagePack.MessagePackStreamReader" /> instead.
		/// </remarks>
		// Token: 0x06000089 RID: 137 RVA: 0x00004D8C File Offset: 0x00002F8C
		public static T Deserialize<T>(Stream stream, MessagePackSerializerOptions options = null, CancellationToken cancellationToken = default(CancellationToken))
		{
			options = (options ?? MessagePackSerializer.DefaultOptions);
			T result;
			if (MessagePackSerializer.TryDeserializeFromMemoryStream<T>(stream, options, cancellationToken, out result))
			{
				return result;
			}
			T result2;
			using (SequencePool.Rental rental = options.SequencePool.Rent())
			{
				Sequence<byte> value = rental.Value;
				try
				{
					int num;
					do
					{
						cancellationToken.ThrowIfCancellationRequested();
						Span<byte> span = value.GetSpan(stream.CanSeek ? checked((int)Math.Min(unchecked((long)options.SuggestedContiguousMemorySize), stream.Length - stream.Position)) : 0);
						num = stream.Read(span);
						value.Advance(num);
					}
					while (num > 0);
				}
				catch (Exception inner)
				{
					throw new MessagePackSerializationException("Error occurred while reading from the stream.", inner);
				}
				result2 = MessagePackSerializer.DeserializeFromSequenceAndRewindStreamIfPossible<T>(stream, options, value, cancellationToken);
			}
			return result2;
		}

		/// <summary>
		/// Deserializes the entire content of a <see cref="T:System.IO.Stream" />.
		/// </summary>
		/// <typeparam name="T">The type of value to deserialize.</typeparam>
		/// <param name="stream">
		/// The stream to deserialize from.
		/// The entire stream will be read, and the first msgpack token deserialized will be returned.
		/// If <see cref="P:System.IO.Stream.CanSeek" /> is true on the stream, its position will be set to just after the last deserialized byte.
		/// </param>
		/// <param name="options">The options. Use <c>null</c> to use default options.</param>
		/// <param name="cancellationToken">A cancellation token.</param>
		/// <returns>The deserialized value.</returns>
		/// <exception cref="T:MessagePack.MessagePackSerializationException">Thrown when any error occurs during deserialization.</exception>
		/// <remarks>
		/// If multiple top-level msgpack data structures are expected on the stream, use <see cref="T:MessagePack.MessagePackStreamReader" /> instead.
		/// </remarks>
		// Token: 0x0600008A RID: 138 RVA: 0x00004E60 File Offset: 0x00003060
		public static ValueTask<T> DeserializeAsync<T>(Stream stream, MessagePackSerializerOptions options = null, CancellationToken cancellationToken = default(CancellationToken))
		{
			MessagePackSerializer.<DeserializeAsync>d__17<T> <DeserializeAsync>d__;
			<DeserializeAsync>d__.<>t__builder = AsyncValueTaskMethodBuilder<T>.Create();
			<DeserializeAsync>d__.stream = stream;
			<DeserializeAsync>d__.options = options;
			<DeserializeAsync>d__.cancellationToken = cancellationToken;
			<DeserializeAsync>d__.<>1__state = -1;
			<DeserializeAsync>d__.<>t__builder.Start<MessagePackSerializer.<DeserializeAsync>d__17<T>>(ref <DeserializeAsync>d__);
			return <DeserializeAsync>d__.<>t__builder.Task;
		}

		// Token: 0x0600008B RID: 139 RVA: 0x00004EB4 File Offset: 0x000030B4
		private static bool TryDeserializeFromMemoryStream<T>(Stream stream, MessagePackSerializerOptions options, CancellationToken cancellationToken, out T result)
		{
			cancellationToken.ThrowIfCancellationRequested();
			MemoryStream memoryStream = stream as MemoryStream;
			ArraySegment<byte> segment;
			if (memoryStream != null && memoryStream.TryGetBuffer(out segment))
			{
				int num;
				result = MessagePackSerializer.Deserialize<T>(segment.AsMemory(checked((int)memoryStream.Position)), options, out num, cancellationToken);
				memoryStream.Seek((long)num, SeekOrigin.Current);
				return true;
			}
			result = default(T);
			return false;
		}

		// Token: 0x0600008C RID: 140 RVA: 0x00004F14 File Offset: 0x00003114
		private static T DeserializeFromSequenceAndRewindStreamIfPossible<T>(Stream streamToRewind, MessagePackSerializerOptions options, ReadOnlySequence<byte> sequence, CancellationToken cancellationToken)
		{
			if (streamToRewind == null)
			{
				throw new ArgumentNullException("streamToRewind");
			}
			MessagePackReader messagePackReader = new MessagePackReader(ref sequence)
			{
				CancellationToken = cancellationToken
			};
			T result = MessagePackSerializer.Deserialize<T>(ref messagePackReader, options);
			if (streamToRewind.CanSeek && !messagePackReader.End)
			{
				int num = checked((int)messagePackReader.Sequence.Slice(messagePackReader.Position).Length);
				streamToRewind.Seek((long)(checked(0 - num)), SeekOrigin.Current);
			}
			return result;
		}

		/// <summary>
		/// Performs LZ4 compression or decompression.
		/// </summary>
		/// <param name="input">The input for the operation.</param>
		/// <param name="output">The buffer to write the result of the operation.</param>
		/// <param name="lz4Operation">The LZ4 codec transformation.</param>
		/// <returns>The number of bytes written to the <paramref name="output" />.</returns>
		// Token: 0x0600008D RID: 141 RVA: 0x00004F88 File Offset: 0x00003188
		private static int LZ4Operation(in ReadOnlySequence<byte> input, Span<byte> output, MessagePackSerializer.LZ4Transform lz4Operation)
		{
			byte[] array = null;
			checked
			{
				ReadOnlySpan<byte> input2;
				if (input.IsSingleSegment)
				{
					input2 = input.First.Span;
				}
				else
				{
					array = ArrayPool<byte>.Shared.Rent((int)input.Length);
					input.CopyTo(array);
					input2 = array.AsSpan(0, (int)input.Length);
				}
				int result;
				try
				{
					result = lz4Operation(input2, output);
				}
				finally
				{
					if (array != null)
					{
						ArrayPool<byte>.Shared.Return(array, false);
					}
				}
				return result;
			}
		}

		// Token: 0x0600008E RID: 142 RVA: 0x00005010 File Offset: 0x00003210
		private static bool TryDecompress(ref MessagePackReader reader, IBufferWriter<byte> writer)
		{
			checked
			{
				if (!reader.End)
				{
					if (reader.NextMessagePackType == MessagePackType.Extension && reader.CreatePeekReader().ReadExtensionFormatHeader().TypeCode == 99)
					{
						ReadOnlySequence<byte> readOnlySequence = reader.ReadExtensionFormat().Data;
						MessagePackReader messagePackReader = new MessagePackReader(ref readOnlySequence);
						int num = messagePackReader.ReadInt32();
						readOnlySequence = messagePackReader.Sequence;
						ReadOnlySequence<byte> readOnlySequence2 = readOnlySequence.Slice(messagePackReader.Position);
						Span<byte> output = writer.GetSpan(num).Slice(0, num);
						int count = MessagePackSerializer.LZ4Operation(readOnlySequence2, output, MessagePackSerializer.LZ4CodecDecode);
						writer.Advance(count);
						return true;
					}
					if (reader.NextMessagePackType == MessagePackType.Array)
					{
						MessagePackReader messagePackReader2 = reader.CreatePeekReader();
						int num2 = messagePackReader2.ReadArrayHeader();
						if (num2 != 0 && messagePackReader2.NextMessagePackType == MessagePackType.Extension && messagePackReader2.ReadExtensionFormatHeader().TypeCode == 98)
						{
							reader = messagePackReader2;
							int num3 = num2 - 1;
							int[] array = ArrayPool<int>.Shared.Rent(num3);
							try
							{
								for (int i = 0; i < num3; i++)
								{
									array[i] = reader.ReadInt32();
								}
								for (int j = 0; j < num3; j++)
								{
									int num4 = array[j];
									ReadOnlySequence<byte>? readOnlySequence3 = reader.ReadBytes();
									Span<byte> output2 = writer.GetSpan(num4).Slice(0, num4);
									ReadOnlySequence<byte> readOnlySequence = readOnlySequence3.Value;
									int count2 = MessagePackSerializer.LZ4Operation(readOnlySequence, output2, MessagePackSerializer.LZ4CodecDecode);
									writer.Advance(count2);
								}
								return true;
							}
							finally
							{
								ArrayPool<int>.Shared.Return(array, false);
							}
							return false;
						}
					}
				}
				return false;
			}
		}

		// Token: 0x0600008F RID: 143 RVA: 0x000051B8 File Offset: 0x000033B8
		private static void ToLZ4BinaryCore(in ReadOnlySequence<byte> msgpackUncompressedData, ref MessagePackWriter writer, MessagePackCompression compression, int minCompressionSize)
		{
			if (msgpackUncompressedData.Length < (long)minCompressionSize)
			{
				writer.WriteRaw(msgpackUncompressedData);
				return;
			}
			checked
			{
				if (compression == MessagePackCompression.Lz4Block)
				{
					int minimumLength = LZ4Codec.MaximumOutputLength((int)msgpackUncompressedData.Length);
					byte[] array = ArrayPool<byte>.Shared.Rent(minimumLength);
					try
					{
						int num = MessagePackSerializer.LZ4Operation(msgpackUncompressedData, array, MessagePackSerializer.LZ4CodecEncode);
						writer.WriteExtensionFormatHeader(new ExtensionHeader(99, 5U + (uint)num));
						writer.WriteInt32((int)msgpackUncompressedData.Length);
						writer.WriteRaw(array.AsSpan(0, num));
						return;
					}
					finally
					{
						ArrayPool<byte>.Shared.Return(array, false);
					}
				}
				if (compression == MessagePackCompression.Lz4BlockArray)
				{
					int num2 = 0;
					int num3 = 0;
					foreach (ReadOnlyMemory<byte> readOnlyMemory in msgpackUncompressedData)
					{
						num2++;
						num3 += MessagePackSerializer.GetUInt32WriteSize((uint)readOnlyMemory.Length);
					}
					writer.WriteArrayHeader(num2 + 1);
					writer.WriteExtensionFormatHeader(new ExtensionHeader(98, num3));
					foreach (ReadOnlyMemory<byte> readOnlyMemory2 in msgpackUncompressedData)
					{
						writer.Write(readOnlyMemory2.Length);
					}
					foreach (ReadOnlyMemory<byte> readOnlyMemory3 in msgpackUncompressedData)
					{
						int num4 = LZ4Codec.MaximumOutputLength(readOnlyMemory3.Length);
						Span<byte> span = writer.GetSpan(num4 + 5);
						int num5 = LZ4Codec.Encode(readOnlyMemory3.Span, span.Slice(5, span.Length - 5));
						MessagePackSerializer.WriteBin32Header((uint)num5, span);
						writer.Advance(num5 + 5);
					}
					return;
				}
				throw new ArgumentException("Invalid MessagePackCompression Code. Code:" + compression.ToString());
			}
		}

		// Token: 0x06000090 RID: 144 RVA: 0x00005360 File Offset: 0x00003560
		private static int GetUInt32WriteSize(uint value)
		{
			if (value <= 127U)
			{
				return 1;
			}
			if (value <= 255U)
			{
				return 2;
			}
			if (value <= 65535U)
			{
				return 3;
			}
			return 5;
		}

		// Token: 0x06000091 RID: 145 RVA: 0x00005380 File Offset: 0x00003580
		private unsafe static void WriteBin32Header(uint value, Span<byte> span)
		{
			*span[0] = 198;
			*span[4] = (byte)value;
			*span[3] = (byte)(value >> 8);
			*span[2] = (byte)(value >> 16);
			*span[1] = (byte)(value >> 24);
		}

		// Token: 0x06000092 RID: 146 RVA: 0x000053D0 File Offset: 0x000035D0
		private static bool IsMessagePackFixedSizePrimitiveTypeHelper(Type type)
		{
			return type == typeof(short) || type == typeof(int) || type == typeof(long) || type == typeof(ushort) || type == typeof(uint) || type == typeof(ulong) || type == typeof(float) || type == typeof(double) || type == typeof(bool) || type == typeof(byte) || type == typeof(sbyte) || type == typeof(char);
		}

		/// <summary>
		/// Serialize an object to JSON string.
		/// </summary>
		/// <exception cref="T:MessagePack.MessagePackSerializationException">Thrown if an error occurs during serialization.</exception>
		// Token: 0x06000093 RID: 147 RVA: 0x000054C4 File Offset: 0x000036C4
		public static void SerializeToJson<T>(TextWriter textWriter, T obj, MessagePackSerializerOptions options = null, CancellationToken cancellationToken = default(CancellationToken))
		{
			options = (options ?? MessagePackSerializer.DefaultOptions);
			using (SequencePool.Rental rental = options.SequencePool.Rent())
			{
				MessagePackWriter messagePackWriter = new MessagePackWriter(rental.Value)
				{
					CancellationToken = cancellationToken
				};
				MessagePackSerializer.Serialize<T>(ref messagePackWriter, obj, options);
				messagePackWriter.Flush();
				ReadOnlySequence<byte> readOnlySequence = rental.Value;
				MessagePackReader messagePackReader = new MessagePackReader(ref readOnlySequence)
				{
					CancellationToken = cancellationToken
				};
				MessagePackSerializer.ConvertToJson(ref messagePackReader, textWriter, options);
			}
		}

		/// <summary>
		/// Serialize an object to JSON string.
		/// </summary>
		/// <exception cref="T:MessagePack.MessagePackSerializationException">Thrown if an error occurs during serialization.</exception>
		// Token: 0x06000094 RID: 148 RVA: 0x0000555C File Offset: 0x0000375C
		public static string SerializeToJson<T>(T obj, MessagePackSerializerOptions options = null, CancellationToken cancellationToken = default(CancellationToken))
		{
			StringWriter stringWriter = new StringWriter();
			MessagePackSerializer.SerializeToJson<T>(stringWriter, obj, options, cancellationToken);
			return stringWriter.ToString();
		}

		/// <summary>
		/// Convert a message-pack binary to a JSON string.
		/// </summary>
		/// <exception cref="T:MessagePack.MessagePackSerializationException">Thrown if an error occurs while reading the messagepack data or writing out the JSON.</exception>
		// Token: 0x06000095 RID: 149 RVA: 0x00005574 File Offset: 0x00003774
		public static string ConvertToJson(ReadOnlyMemory<byte> bytes, MessagePackSerializerOptions options = null, CancellationToken cancellationToken = default(CancellationToken))
		{
			ReadOnlySequence<byte> readOnlySequence = new ReadOnlySequence<byte>(bytes);
			return MessagePackSerializer.ConvertToJson(readOnlySequence, options, cancellationToken);
		}

		/// <summary>
		/// Convert a message-pack binary to a JSON string.
		/// </summary>
		/// <exception cref="T:MessagePack.MessagePackSerializationException">Thrown if an error occurs while reading the messagepack data or writing out the JSON.</exception>
		// Token: 0x06000096 RID: 150 RVA: 0x00005594 File Offset: 0x00003794
		public static string ConvertToJson(in ReadOnlySequence<byte> bytes, MessagePackSerializerOptions options = null, CancellationToken cancellationToken = default(CancellationToken))
		{
			StringWriter stringWriter = new StringWriter();
			MessagePackReader messagePackReader = new MessagePackReader(ref bytes)
			{
				CancellationToken = cancellationToken
			};
			MessagePackSerializer.ConvertToJson(ref messagePackReader, stringWriter, options);
			return stringWriter.ToString();
		}

		/// <summary>
		/// Convert a message-pack binary to a JSON string.
		/// </summary>
		/// <exception cref="T:MessagePack.MessagePackSerializationException">Thrown if an error occurs while reading the messagepack data or writing out the JSON.</exception>
		// Token: 0x06000097 RID: 151 RVA: 0x000055C8 File Offset: 0x000037C8
		public static void ConvertToJson(ref MessagePackReader reader, TextWriter jsonWriter, MessagePackSerializerOptions options = null)
		{
			if (reader.End)
			{
				return;
			}
			options = (options ?? MessagePackSerializer.DefaultOptions);
			try
			{
				if (options.Compression.IsCompression())
				{
					using (SequencePool.Rental rental = options.SequencePool.Rent())
					{
						if (MessagePackSerializer.TryDecompress(ref reader, rental.Value))
						{
							ReadOnlySequence<byte> readOnlySequence = rental.Value;
							MessagePackReader messagePackReader = new MessagePackReader(ref readOnlySequence)
							{
								CancellationToken = reader.CancellationToken
							};
							if (!messagePackReader.End)
							{
								MessagePackSerializer.ToJsonCore(ref messagePackReader, jsonWriter, options);
							}
						}
						else
						{
							MessagePackSerializer.ToJsonCore(ref reader, jsonWriter, options);
						}
						goto IL_97;
					}
				}
				MessagePackSerializer.ToJsonCore(ref reader, jsonWriter, options);
				IL_97:;
			}
			catch (Exception inner)
			{
				throw new MessagePackSerializationException("Error occurred while translating msgpack to JSON.", inner);
			}
		}

		/// <summary>
		/// Translates the given JSON to MessagePack.
		/// </summary>
		// Token: 0x06000098 RID: 152 RVA: 0x0000569C File Offset: 0x0000389C
		public static void ConvertFromJson(string str, ref MessagePackWriter writer, MessagePackSerializerOptions options = null)
		{
			using (StringReader stringReader = new StringReader(str))
			{
				MessagePackSerializer.ConvertFromJson(stringReader, ref writer, options);
			}
		}

		/// <summary>
		/// Translates the given JSON to MessagePack.
		/// </summary>
		// Token: 0x06000099 RID: 153 RVA: 0x000056D4 File Offset: 0x000038D4
		public static byte[] ConvertFromJson(string str, MessagePackSerializerOptions options = null, CancellationToken cancellationToken = default(CancellationToken))
		{
			options = (options ?? MessagePackSerializer.DefaultOptions);
			byte[] result;
			using (SequencePool.Rental rental = options.SequencePool.Rent())
			{
				MessagePackWriter messagePackWriter = new MessagePackWriter(rental.Value)
				{
					CancellationToken = cancellationToken
				};
				using (StringReader stringReader = new StringReader(str))
				{
					MessagePackSerializer.ConvertFromJson(stringReader, ref messagePackWriter, options);
				}
				messagePackWriter.Flush();
				ReadOnlySequence<byte> asReadOnlySequence = rental.Value.AsReadOnlySequence;
				result = asReadOnlySequence.ToArray<byte>();
			}
			return result;
		}

		/// <summary>
		/// Translates the given JSON to MessagePack.
		/// </summary>
		// Token: 0x0600009A RID: 154 RVA: 0x00005778 File Offset: 0x00003978
		public static void ConvertFromJson(TextReader reader, ref MessagePackWriter writer, MessagePackSerializerOptions options = null)
		{
			options = (options ?? MessagePackSerializer.DefaultOptions);
			if (options.Compression.IsCompression())
			{
				using (SequencePool.Rental rental = options.SequencePool.Rent())
				{
					MessagePackWriter messagePackWriter = writer.Clone(rental.Value);
					using (TinyJsonReader tinyJsonReader = new TinyJsonReader(reader, false))
					{
						MessagePackSerializer.FromJsonCore(tinyJsonReader, ref messagePackWriter, options);
					}
					messagePackWriter.Flush();
					ReadOnlySequence<byte> readOnlySequence = rental.Value;
					MessagePackSerializer.ToLZ4BinaryCore(readOnlySequence, ref writer, options.Compression, options.CompressionMinLength);
					return;
				}
			}
			using (TinyJsonReader tinyJsonReader2 = new TinyJsonReader(reader, false))
			{
				MessagePackSerializer.FromJsonCore(tinyJsonReader2, ref writer, options);
			}
		}

		// Token: 0x0600009B RID: 155 RVA: 0x00005858 File Offset: 0x00003A58
		private static uint FromJsonCore(TinyJsonReader jr, ref MessagePackWriter writer, MessagePackSerializerOptions options)
		{
			uint num = 0U;
			checked
			{
				while (jr.Read())
				{
					switch (jr.TokenType)
					{
					case TinyJsonToken.StartObject:
						using (SequencePool.Rental rental = options.SequencePool.Rent())
						{
							MessagePackWriter messagePackWriter = writer.Clone(rental.Value);
							uint num2 = MessagePackSerializer.FromJsonCore(jr, ref messagePackWriter, options);
							messagePackWriter.Flush();
							num2 /= 2U;
							writer.WriteMapHeader(num2);
							ReadOnlySequence<byte> readOnlySequence = rental.Value;
							writer.WriteRaw(readOnlySequence);
						}
						num += 1U;
						break;
					case TinyJsonToken.EndObject:
						return num;
					case TinyJsonToken.StartArray:
						using (SequencePool.Rental rental2 = options.SequencePool.Rent())
						{
							MessagePackWriter messagePackWriter2 = writer.Clone(rental2.Value);
							uint count = MessagePackSerializer.FromJsonCore(jr, ref messagePackWriter2, options);
							messagePackWriter2.Flush();
							writer.WriteArrayHeader(count);
							ReadOnlySequence<byte> readOnlySequence = rental2.Value;
							writer.WriteRaw(readOnlySequence);
						}
						num += 1U;
						break;
					case TinyJsonToken.EndArray:
						return num;
					case TinyJsonToken.Number:
					{
						ValueType valueType = jr.ValueType;
						if (valueType == ValueType.Double)
						{
							writer.Write(jr.DoubleValue);
						}
						else if (valueType == ValueType.Long)
						{
							writer.Write(jr.LongValue);
						}
						else if (valueType == ValueType.ULong)
						{
							writer.Write(jr.ULongValue);
						}
						else if (valueType == ValueType.Decimal)
						{
							DecimalFormatter.Instance.Serialize(ref writer, jr.DecimalValue, null);
						}
						num += 1U;
						break;
					}
					case TinyJsonToken.String:
						writer.Write(jr.StringValue);
						num += 1U;
						break;
					case TinyJsonToken.True:
						writer.Write(true);
						num += 1U;
						break;
					case TinyJsonToken.False:
						writer.Write(false);
						num += 1U;
						break;
					case TinyJsonToken.Null:
						writer.WriteNil();
						num += 1U;
						break;
					}
				}
				return num;
			}
		}

		// Token: 0x0600009C RID: 156 RVA: 0x00005A30 File Offset: 0x00003C30
		private static void ToJsonCore(ref MessagePackReader reader, TextWriter writer, MessagePackSerializerOptions options)
		{
			checked
			{
				switch (reader.NextMessagePackType)
				{
				case MessagePackType.Integer:
					if (MessagePackCode.IsSignedInteger(reader.NextCode))
					{
						writer.Write(reader.ReadInt64().ToString(CultureInfo.InvariantCulture));
						return;
					}
					writer.Write(reader.ReadUInt64().ToString(CultureInfo.InvariantCulture));
					return;
				case MessagePackType.Nil:
					reader.Skip();
					writer.Write("null");
					return;
				case MessagePackType.Boolean:
					writer.Write(reader.ReadBoolean() ? "true" : "false");
					return;
				case MessagePackType.Float:
					if (reader.NextCode == 202)
					{
						writer.Write(reader.ReadSingle().ToString(CultureInfo.InvariantCulture));
						return;
					}
					writer.Write(reader.ReadDouble().ToString(CultureInfo.InvariantCulture));
					return;
				case MessagePackType.String:
					MessagePackSerializer.WriteJsonString(reader.ReadString(), writer);
					return;
				case MessagePackType.Binary:
				{
					ArraySegment<byte> arraySegment = ByteArraySegmentFormatter.Instance.Deserialize(ref reader, options);
					writer.Write("\"" + Convert.ToBase64String(arraySegment.Array, arraySegment.Offset, arraySegment.Count) + "\"");
					return;
				}
				case MessagePackType.Array:
				{
					int num = reader.ReadArrayHeader();
					options.Security.DepthStep(ref reader);
					try
					{
						writer.Write("[");
						for (int i = 0; i < num; i++)
						{
							MessagePackSerializer.ToJsonCore(ref reader, writer, options);
							if (i != num - 1)
							{
								writer.Write(",");
							}
						}
						writer.Write("]");
					}
					finally
					{
						int depth = reader.Depth;
						reader.Depth = depth - 1;
					}
					return;
				}
				case MessagePackType.Map:
				{
					int num2 = reader.ReadMapHeader();
					options.Security.DepthStep(ref reader);
					try
					{
						writer.Write("{");
						for (int j = 0; j < num2; j++)
						{
							MessagePackType nextMessagePackType = reader.NextMessagePackType;
							if (nextMessagePackType == MessagePackType.String || nextMessagePackType == MessagePackType.Binary)
							{
								MessagePackSerializer.ToJsonCore(ref reader, writer, options);
							}
							else
							{
								writer.Write("\"");
								MessagePackSerializer.ToJsonCore(ref reader, writer, options);
								writer.Write("\"");
							}
							writer.Write(":");
							MessagePackSerializer.ToJsonCore(ref reader, writer, options);
							if (j != num2 - 1)
							{
								writer.Write(",");
							}
						}
						writer.Write("}");
					}
					finally
					{
						int depth = reader.Depth;
						reader.Depth = depth - 1;
					}
					return;
				}
				case MessagePackType.Extension:
				{
					ExtensionHeader header = reader.ReadExtensionFormatHeader();
					if (header.TypeCode == -1)
					{
						DateTime dateTime = reader.ReadDateTime(header);
						writer.Write("\"");
						writer.Write(dateTime.ToString("o", CultureInfo.InvariantCulture));
						writer.Write("\"");
						return;
					}
					if (header.TypeCode != 100)
					{
						ReadOnlySequence<byte> readOnlySequence = reader.ReadRaw((long)(unchecked((ulong)header.Length)));
						writer.Write("[");
						writer.Write((int)header.TypeCode);
						writer.Write(",");
						writer.Write("\"");
						writer.Write(Convert.ToBase64String(readOnlySequence.ToArray<byte>()));
						writer.Write("\"");
						writer.Write("]");
						return;
					}
					StringBuilder stringBuilder = new StringBuilder();
					StringBuilder stringBuilder2 = new StringBuilder();
					SequencePosition position = reader.Position;
					MessagePackSerializer.ToJsonCore(ref reader, new StringWriter(stringBuilder2), options);
					int num3 = (int)reader.Sequence.Slice(position, reader.Position).Length;
					if (unchecked((ulong)header.Length > (ulong)((long)num3)))
					{
						MessagePackType nextMessagePackType2 = reader.NextMessagePackType;
						if (nextMessagePackType2 != MessagePackType.Array && nextMessagePackType2 != MessagePackType.Map)
						{
							stringBuilder.Append("{");
						}
						MessagePackSerializer.ToJsonCore(ref reader, new StringWriter(stringBuilder), options);
						if (nextMessagePackType2 != MessagePackType.Array)
						{
							stringBuilder2.Insert(0, "\"$type\":");
						}
						if (nextMessagePackType2 != MessagePackType.Array && nextMessagePackType2 != MessagePackType.Map)
						{
							stringBuilder.Append("}");
						}
						if (stringBuilder.Length > 2)
						{
							stringBuilder2.Append(",");
						}
						stringBuilder.Insert(1, stringBuilder2.ToString());
						writer.Write(stringBuilder.ToString());
						return;
					}
					writer.Write("{\"$type\":" + stringBuilder2.ToString() + "}");
					return;
				}
				default:
					throw new MessagePackSerializationException(string.Format("code is invalid. code: {0} format: {1}", reader.NextCode, MessagePackCode.ToFormatName(reader.NextCode)));
				}
			}
		}

		// Token: 0x0600009D RID: 157 RVA: 0x00005E8C File Offset: 0x0000408C
		private static void WriteJsonString(string value, TextWriter builder)
		{
			builder.Write('"');
			int length = value.Length;
			int i = 0;
			checked
			{
				while (i < length)
				{
					char c = value[i];
					switch (c)
					{
					case '\b':
						builder.Write("\\b");
						break;
					case '\t':
						builder.Write("\\t");
						break;
					case '\n':
						builder.Write("\\n");
						break;
					case '\v':
						goto IL_A5;
					case '\f':
						builder.Write("\\f");
						break;
					case '\r':
						builder.Write("\\r");
						break;
					default:
						if (c != '"')
						{
							if (c != '\\')
							{
								goto IL_A5;
							}
							builder.Write("\\\\");
						}
						else
						{
							builder.Write("\\\"");
						}
						break;
					}
					IL_AC:
					i++;
					continue;
					IL_A5:
					builder.Write(c);
					goto IL_AC;
				}
				builder.Write('"');
			}
		}

		// Token: 0x0600009E RID: 158 RVA: 0x00005F58 File Offset: 0x00004158
		static MessagePackSerializer()
		{
			MessagePackSerializer.CreateCompiledMethods = ((Type t) => new MessagePackSerializer.CompiledMethods(t));
		}

		/// <seealso cref="M:MessagePack.MessagePackSerializer.Serialize``1(MessagePack.MessagePackWriter@,``0,MessagePack.MessagePackSerializerOptions)" />
		// Token: 0x0600009F RID: 159 RVA: 0x00005FAD File Offset: 0x000041AD
		public static void Serialize(Type type, ref MessagePackWriter writer, object obj, MessagePackSerializerOptions options = null)
		{
			MessagePackSerializer.GetOrAdd(type).Serialize_MessagePackWriter_T_Options(ref writer, obj, options);
		}

		/// <seealso cref="M:MessagePack.MessagePackSerializer.Serialize``1(System.Buffers.IBufferWriter{System.Byte},``0,MessagePack.MessagePackSerializerOptions,System.Threading.CancellationToken)" />
		// Token: 0x060000A0 RID: 160 RVA: 0x00005FC2 File Offset: 0x000041C2
		public static void Serialize(Type type, IBufferWriter<byte> writer, object obj, MessagePackSerializerOptions options = null, CancellationToken cancellationToken = default(CancellationToken))
		{
			MessagePackSerializer.GetOrAdd(type).Serialize_IBufferWriter_T_Options_CancellationToken(writer, obj, options, cancellationToken);
		}

		/// <seealso cref="M:MessagePack.MessagePackSerializer.Serialize``1(``0,MessagePack.MessagePackSerializerOptions,System.Threading.CancellationToken)" />
		// Token: 0x060000A1 RID: 161 RVA: 0x00005FD9 File Offset: 0x000041D9
		public static byte[] Serialize(Type type, object obj, MessagePackSerializerOptions options = null, CancellationToken cancellationToken = default(CancellationToken))
		{
			return MessagePackSerializer.GetOrAdd(type).Serialize_T_Options(obj, options, cancellationToken);
		}

		/// <seealso cref="M:MessagePack.MessagePackSerializer.Serialize``1(System.IO.Stream,``0,MessagePack.MessagePackSerializerOptions,System.Threading.CancellationToken)" />
		// Token: 0x060000A2 RID: 162 RVA: 0x00005FEE File Offset: 0x000041EE
		public static void Serialize(Type type, Stream stream, object obj, MessagePackSerializerOptions options = null, CancellationToken cancellationToken = default(CancellationToken))
		{
			MessagePackSerializer.GetOrAdd(type).Serialize_Stream_T_Options_CancellationToken(stream, obj, options, cancellationToken);
		}

		/// <seealso cref="M:MessagePack.MessagePackSerializer.SerializeAsync``1(System.IO.Stream,``0,MessagePack.MessagePackSerializerOptions,System.Threading.CancellationToken)" />
		// Token: 0x060000A3 RID: 163 RVA: 0x00006005 File Offset: 0x00004205
		public static Task SerializeAsync(Type type, Stream stream, object obj, MessagePackSerializerOptions options = null, CancellationToken cancellationToken = default(CancellationToken))
		{
			return MessagePackSerializer.GetOrAdd(type).SerializeAsync_Stream_T_Options_CancellationToken(stream, obj, options, cancellationToken);
		}

		/// <seealso cref="M:MessagePack.MessagePackSerializer.Deserialize``1(MessagePack.MessagePackReader@,MessagePack.MessagePackSerializerOptions)" />
		// Token: 0x060000A4 RID: 164 RVA: 0x0000601C File Offset: 0x0000421C
		public static object Deserialize(Type type, ref MessagePackReader reader, MessagePackSerializerOptions options = null)
		{
			return MessagePackSerializer.GetOrAdd(type).Deserialize_MessagePackReader_Options(ref reader, options);
		}

		/// <seealso cref="M:MessagePack.MessagePackSerializer.Deserialize``1(System.IO.Stream,MessagePack.MessagePackSerializerOptions,System.Threading.CancellationToken)" />
		// Token: 0x060000A5 RID: 165 RVA: 0x00006030 File Offset: 0x00004230
		public static object Deserialize(Type type, Stream stream, MessagePackSerializerOptions options = null, CancellationToken cancellationToken = default(CancellationToken))
		{
			return MessagePackSerializer.GetOrAdd(type).Deserialize_Stream_Options_CancellationToken(stream, options, cancellationToken);
		}

		/// <seealso cref="M:MessagePack.MessagePackSerializer.DeserializeAsync``1(System.IO.Stream,MessagePack.MessagePackSerializerOptions,System.Threading.CancellationToken)" />
		// Token: 0x060000A6 RID: 166 RVA: 0x00006045 File Offset: 0x00004245
		public static ValueTask<object> DeserializeAsync(Type type, Stream stream, MessagePackSerializerOptions options = null, CancellationToken cancellationToken = default(CancellationToken))
		{
			return MessagePackSerializer.GetOrAdd(type).DeserializeAsync_Stream_Options_CancellationToken(stream, options, cancellationToken);
		}

		/// <seealso cref="M:MessagePack.MessagePackSerializer.Deserialize``1(System.ReadOnlyMemory{System.Byte},MessagePack.MessagePackSerializerOptions,System.Threading.CancellationToken)" />
		// Token: 0x060000A7 RID: 167 RVA: 0x0000605A File Offset: 0x0000425A
		public static object Deserialize(Type type, ReadOnlyMemory<byte> bytes, MessagePackSerializerOptions options = null, CancellationToken cancellationToken = default(CancellationToken))
		{
			return MessagePackSerializer.GetOrAdd(type).Deserialize_ReadOnlyMemory_Options(bytes, options, cancellationToken);
		}

		/// <seealso cref="M:MessagePack.MessagePackSerializer.Deserialize``1(System.Buffers.ReadOnlySequence{System.Byte}@,MessagePack.MessagePackSerializerOptions,System.Threading.CancellationToken)" />
		// Token: 0x060000A8 RID: 168 RVA: 0x0000606F File Offset: 0x0000426F
		public static object Deserialize(Type type, ReadOnlySequence<byte> bytes, MessagePackSerializerOptions options = null, CancellationToken cancellationToken = default(CancellationToken))
		{
			return MessagePackSerializer.GetOrAdd(type).Deserialize_ReadOnlySequence_Options_CancellationToken(bytes, options, cancellationToken);
		}

		/// <summary>
		/// Helper method used by reflection.
		/// </summary>
		// Token: 0x060000A9 RID: 169 RVA: 0x00006084 File Offset: 0x00004284
		private static void SerializeSemiGeneric<T>(ref MessagePackWriter writer, object valueObject, MessagePackSerializerOptions options = null)
		{
			MessagePackSerializer.Serialize<T>(ref writer, (T)((object)valueObject), options);
		}

		/// <summary>
		/// Helper method used by reflection.
		/// </summary>
		// Token: 0x060000AA RID: 170 RVA: 0x00006093 File Offset: 0x00004293
		private static object DeserializeSemiGeneric<T>(ref MessagePackReader reader, MessagePackSerializerOptions options = null)
		{
			return MessagePackSerializer.Deserialize<T>(ref reader, options);
		}

		// Token: 0x060000AB RID: 171 RVA: 0x000060A4 File Offset: 0x000042A4
		private static ValueTask<object> DeserializeObjectAsync<T>(Stream stream, MessagePackSerializerOptions options, CancellationToken cancellationToken)
		{
			MessagePackSerializer.<DeserializeObjectAsync>d__56<T> <DeserializeObjectAsync>d__;
			<DeserializeObjectAsync>d__.<>t__builder = AsyncValueTaskMethodBuilder<object>.Create();
			<DeserializeObjectAsync>d__.stream = stream;
			<DeserializeObjectAsync>d__.options = options;
			<DeserializeObjectAsync>d__.cancellationToken = cancellationToken;
			<DeserializeObjectAsync>d__.<>1__state = -1;
			<DeserializeObjectAsync>d__.<>t__builder.Start<MessagePackSerializer.<DeserializeObjectAsync>d__56<T>>(ref <DeserializeObjectAsync>d__);
			return <DeserializeObjectAsync>d__.<>t__builder.Task;
		}

		// Token: 0x060000AC RID: 172 RVA: 0x000060F7 File Offset: 0x000042F7
		private static MessagePackSerializer.CompiledMethods GetOrAdd(Type type)
		{
			return MessagePackSerializer.Serializes.GetOrAdd(type, MessagePackSerializer.CreateCompiledMethods);
		}

		// Token: 0x0400002B RID: 43
		private static MessagePackSerializerOptions defaultOptions;

		/// <summary>
		/// A thread-local, recyclable array that may be used for short bursts of code.
		/// </summary>
		// Token: 0x0400002C RID: 44
		[ThreadStatic]
		private static byte[] scratchArray;

		// Token: 0x0400002D RID: 45
		private static readonly MessagePackSerializer.LZ4Transform LZ4CodecEncode = new MessagePackSerializer.LZ4Transform(LZ4Codec.Encode);

		// Token: 0x0400002E RID: 46
		private static readonly MessagePackSerializer.LZ4Transform LZ4CodecDecode = new MessagePackSerializer.LZ4Transform(LZ4Codec.Decode);

		// Token: 0x0400002F RID: 47
		private static readonly Func<Type, MessagePackSerializer.CompiledMethods> CreateCompiledMethods;

		// Token: 0x04000030 RID: 48
		private static readonly ThreadsafeTypeKeyHashTable<MessagePackSerializer.CompiledMethods> Serializes = new ThreadsafeTypeKeyHashTable<MessagePackSerializer.CompiledMethods>(64, 0.75f);

		/// <summary>
		/// A convenience wrapper around <see cref="T:MessagePack.MessagePackSerializer" /> that assumes all generic type arguments are <see cref="T:System.Object" />
		/// causing the type of top-level objects to be recorded in the MessagePack stream and thus deserialized to the original type automatically.
		/// </summary>
		// Token: 0x02000128 RID: 296
		public static class Typeless
		{
			/// <summary>
			/// Gets or sets the default set of options to use when not explicitly specified for a method call.
			/// </summary>
			/// <value>The default value is <see cref="F:MessagePack.Resolvers.TypelessContractlessStandardResolver.Options" />.</value>
			/// <remarks>
			/// This is an AppDomain or process-wide setting.
			/// If you're writing a library, you should NOT set or rely on this property but should instead pass
			/// in <see cref="P:MessagePack.MessagePackSerializerOptions.Standard" /> (or the required options) explicitly to every method call
			/// to guarantee appropriate behavior in any application.
			/// If you are an app author, realize that setting this property impacts the entire application so it should only be
			/// set once, and before any use of <see cref="T:MessagePack.MessagePackSerializer" /> occurs.
			/// </remarks>
			// Token: 0x17000053 RID: 83
			// (get) Token: 0x0600062F RID: 1583 RVA: 0x0001D7FC File Offset: 0x0001B9FC
			// (set) Token: 0x06000630 RID: 1584 RVA: 0x0001D803 File Offset: 0x0001BA03
			public static MessagePackSerializerOptions DefaultOptions { get; set; } = TypelessContractlessStandardResolver.Options;

			// Token: 0x06000631 RID: 1585 RVA: 0x0001D80B File Offset: 0x0001BA0B
			public static void Serialize(ref MessagePackWriter writer, object obj, MessagePackSerializerOptions options = null)
			{
				MessagePackSerializer.Serialize<object>(ref writer, obj, options ?? MessagePackSerializer.Typeless.DefaultOptions);
			}

			// Token: 0x06000632 RID: 1586 RVA: 0x0001D81E File Offset: 0x0001BA1E
			public static void Serialize(IBufferWriter<byte> writer, object obj, MessagePackSerializerOptions options = null, CancellationToken cancellationToken = default(CancellationToken))
			{
				MessagePackSerializer.Serialize<object>(writer, obj, options ?? MessagePackSerializer.Typeless.DefaultOptions, cancellationToken);
			}

			// Token: 0x06000633 RID: 1587 RVA: 0x0001D832 File Offset: 0x0001BA32
			public static byte[] Serialize(object obj, MessagePackSerializerOptions options = null, CancellationToken cancellationToken = default(CancellationToken))
			{
				return MessagePackSerializer.Serialize<object>(obj, options ?? MessagePackSerializer.Typeless.DefaultOptions, cancellationToken);
			}

			// Token: 0x06000634 RID: 1588 RVA: 0x0001D845 File Offset: 0x0001BA45
			public static void Serialize(Stream stream, object obj, MessagePackSerializerOptions options = null, CancellationToken cancellationToken = default(CancellationToken))
			{
				MessagePackSerializer.Serialize<object>(stream, obj, options ?? MessagePackSerializer.Typeless.DefaultOptions, cancellationToken);
			}

			// Token: 0x06000635 RID: 1589 RVA: 0x0001D859 File Offset: 0x0001BA59
			public static Task SerializeAsync(Stream stream, object obj, MessagePackSerializerOptions options = null, CancellationToken cancellationToken = default(CancellationToken))
			{
				return MessagePackSerializer.SerializeAsync<object>(stream, obj, options ?? MessagePackSerializer.Typeless.DefaultOptions, cancellationToken);
			}

			// Token: 0x06000636 RID: 1590 RVA: 0x0001D86D File Offset: 0x0001BA6D
			public static object Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options = null)
			{
				return MessagePackSerializer.Deserialize<object>(ref reader, options ?? MessagePackSerializer.Typeless.DefaultOptions);
			}

			// Token: 0x06000637 RID: 1591 RVA: 0x0001D87F File Offset: 0x0001BA7F
			public static object Deserialize(in ReadOnlySequence<byte> byteSequence, MessagePackSerializerOptions options = null, CancellationToken cancellationToken = default(CancellationToken))
			{
				return MessagePackSerializer.Deserialize<object>(byteSequence, options ?? MessagePackSerializer.Typeless.DefaultOptions, cancellationToken);
			}

			// Token: 0x06000638 RID: 1592 RVA: 0x0001D892 File Offset: 0x0001BA92
			public static object Deserialize(Stream stream, MessagePackSerializerOptions options = null, CancellationToken cancellationToken = default(CancellationToken))
			{
				return MessagePackSerializer.Deserialize<object>(stream, options ?? MessagePackSerializer.Typeless.DefaultOptions, cancellationToken);
			}

			// Token: 0x06000639 RID: 1593 RVA: 0x0001D8A5 File Offset: 0x0001BAA5
			public static object Deserialize(Memory<byte> bytes, MessagePackSerializerOptions options = null, CancellationToken cancellationToken = default(CancellationToken))
			{
				return MessagePackSerializer.Deserialize<object>(bytes, options ?? MessagePackSerializer.Typeless.DefaultOptions, cancellationToken);
			}

			// Token: 0x0600063A RID: 1594 RVA: 0x0001D8BD File Offset: 0x0001BABD
			public static ValueTask<object> DeserializeAsync(Stream stream, MessagePackSerializerOptions options = null, CancellationToken cancellationToken = default(CancellationToken))
			{
				return MessagePackSerializer.DeserializeAsync<object>(stream, options ?? MessagePackSerializer.Typeless.DefaultOptions, cancellationToken);
			}
		}

		// Token: 0x02000129 RID: 297
		// (Invoke) Token: 0x0600063D RID: 1597
		private delegate int LZ4Transform(ReadOnlySpan<byte> input, Span<byte> output);

		// Token: 0x0200012A RID: 298
		private static class PrimitiveChecker<T>
		{
			// Token: 0x0400021F RID: 543
			public static readonly bool IsMessagePackFixedSizePrimitive = MessagePackSerializer.IsMessagePackFixedSizePrimitiveTypeHelper(typeof(T));
		}

		// Token: 0x0200012B RID: 299
		private class CompiledMethods
		{
			// Token: 0x06000641 RID: 1601 RVA: 0x0001D8F4 File Offset: 0x0001BAF4
			internal CompiledMethods(Type type)
			{
				TypeInfo typeInfo = type.GetTypeInfo();
				MethodInfo method = MessagePackSerializer.CompiledMethods.GetMethod("Serialize", type, new Type[]
				{
					null,
					typeof(MessagePackSerializerOptions),
					typeof(CancellationToken)
				});
				ParameterExpression parameterExpression;
				ParameterExpression parameterExpression2;
				ParameterExpression parameterExpression3;
				Func<object, MessagePackSerializerOptions, CancellationToken, byte[]> serialize_T_Options = Expression.Lambda<Func<object, MessagePackSerializerOptions, CancellationToken, byte[]>>(Expression.Call(null, method, typeInfo.IsValueType ? Expression.Unbox(parameterExpression, type) : Expression.Convert(parameterExpression, type), parameterExpression2, parameterExpression3), new ParameterExpression[]
				{
					parameterExpression,
					parameterExpression2,
					parameterExpression3
				}).Compile(false);
				this.Serialize_T_Options = serialize_T_Options;
				MethodInfo method2 = MessagePackSerializer.CompiledMethods.GetMethod("Serialize", type, new Type[]
				{
					typeof(Stream),
					null,
					typeof(MessagePackSerializerOptions),
					typeof(CancellationToken)
				});
				ParameterExpression parameterExpression4;
				ParameterExpression parameterExpression5;
				ParameterExpression parameterExpression6;
				ParameterExpression parameterExpression7;
				Action<Stream, object, MessagePackSerializerOptions, CancellationToken> serialize_Stream_T_Options_CancellationToken = Expression.Lambda<Action<Stream, object, MessagePackSerializerOptions, CancellationToken>>(Expression.Call(null, method2, new Expression[]
				{
					parameterExpression4,
					typeInfo.IsValueType ? Expression.Unbox(parameterExpression5, type) : Expression.Convert(parameterExpression5, type),
					parameterExpression6,
					parameterExpression7
				}), new ParameterExpression[]
				{
					parameterExpression4,
					parameterExpression5,
					parameterExpression6,
					parameterExpression7
				}).Compile(false);
				this.Serialize_Stream_T_Options_CancellationToken = serialize_Stream_T_Options_CancellationToken;
				MethodInfo method3 = MessagePackSerializer.CompiledMethods.GetMethod("SerializeAsync", type, new Type[]
				{
					typeof(Stream),
					null,
					typeof(MessagePackSerializerOptions),
					typeof(CancellationToken)
				});
				ParameterExpression parameterExpression8;
				ParameterExpression parameterExpression9;
				ParameterExpression parameterExpression10;
				ParameterExpression parameterExpression11;
				Func<Stream, object, MessagePackSerializerOptions, CancellationToken, Task> serializeAsync_Stream_T_Options_CancellationToken = Expression.Lambda<Func<Stream, object, MessagePackSerializerOptions, CancellationToken, Task>>(Expression.Call(null, method3, new Expression[]
				{
					parameterExpression8,
					typeInfo.IsValueType ? Expression.Unbox(parameterExpression9, type) : Expression.Convert(parameterExpression9, type),
					parameterExpression10,
					parameterExpression11
				}), new ParameterExpression[]
				{
					parameterExpression8,
					parameterExpression9,
					parameterExpression10,
					parameterExpression11
				}).Compile(false);
				this.SerializeAsync_Stream_T_Options_CancellationToken = serializeAsync_Stream_T_Options_CancellationToken;
				MethodInfo method4 = MessagePackSerializer.CompiledMethods.GetMethod("Serialize", type, new Type[]
				{
					typeof(IBufferWriter<byte>),
					null,
					typeof(MessagePackSerializerOptions),
					typeof(CancellationToken)
				});
				ParameterExpression parameterExpression12;
				ParameterExpression parameterExpression13;
				ParameterExpression parameterExpression14;
				ParameterExpression parameterExpression15;
				Action<IBufferWriter<byte>, object, MessagePackSerializerOptions, CancellationToken> serialize_IBufferWriter_T_Options_CancellationToken = Expression.Lambda<Action<IBufferWriter<byte>, object, MessagePackSerializerOptions, CancellationToken>>(Expression.Call(null, method4, new Expression[]
				{
					parameterExpression12,
					typeInfo.IsValueType ? Expression.Unbox(parameterExpression13, type) : Expression.Convert(parameterExpression13, type),
					parameterExpression14,
					parameterExpression15
				}), new ParameterExpression[]
				{
					parameterExpression12,
					parameterExpression13,
					parameterExpression14,
					parameterExpression15
				}).Compile(false);
				this.Serialize_IBufferWriter_T_Options_CancellationToken = serialize_IBufferWriter_T_Options_CancellationToken;
				MethodInfo method5 = MessagePackSerializer.CompiledMethods.GetMethod("SerializeSemiGeneric", type, new Type[]
				{
					typeof(MessagePackWriter).MakeByRefType(),
					typeof(object),
					typeof(MessagePackSerializerOptions)
				});
				this.Serialize_MessagePackWriter_T_Options = (MessagePackSerializer.CompiledMethods.MessagePackWriterSerialize)method5.CreateDelegate(typeof(MessagePackSerializer.CompiledMethods.MessagePackWriterSerialize));
				MethodInfo method6 = MessagePackSerializer.CompiledMethods.GetMethod("DeserializeSemiGeneric", type, new Type[]
				{
					typeof(MessagePackReader).MakeByRefType(),
					typeof(MessagePackSerializerOptions)
				});
				this.Deserialize_MessagePackReader_Options = (MessagePackSerializer.CompiledMethods.MessagePackReaderDeserialize)method6.CreateDelegate(typeof(MessagePackSerializer.CompiledMethods.MessagePackReaderDeserialize));
				MethodInfo method7 = MessagePackSerializer.CompiledMethods.GetMethod("Deserialize", type, new Type[]
				{
					typeof(Stream),
					typeof(MessagePackSerializerOptions),
					typeof(CancellationToken)
				});
				ParameterExpression parameterExpression16;
				ParameterExpression parameterExpression17;
				ParameterExpression parameterExpression18;
				Func<Stream, MessagePackSerializerOptions, CancellationToken, object> deserialize_Stream_Options_CancellationToken = Expression.Lambda<Func<Stream, MessagePackSerializerOptions, CancellationToken, object>>(Expression.Convert(Expression.Call(null, method7, parameterExpression16, parameterExpression17, parameterExpression18), typeof(object)), new ParameterExpression[]
				{
					parameterExpression16,
					parameterExpression17,
					parameterExpression18
				}).Compile(false);
				this.Deserialize_Stream_Options_CancellationToken = deserialize_Stream_Options_CancellationToken;
				MethodInfo method8 = MessagePackSerializer.CompiledMethods.GetMethod("DeserializeObjectAsync", type, new Type[]
				{
					typeof(Stream),
					typeof(MessagePackSerializerOptions),
					typeof(CancellationToken)
				});
				ParameterExpression parameterExpression19;
				ParameterExpression parameterExpression20;
				ParameterExpression parameterExpression21;
				Func<Stream, MessagePackSerializerOptions, CancellationToken, ValueTask<object>> deserializeAsync_Stream_Options_CancellationToken = Expression.Lambda<Func<Stream, MessagePackSerializerOptions, CancellationToken, ValueTask<object>>>(Expression.Convert(Expression.Call(null, method8, parameterExpression19, parameterExpression20, parameterExpression21), typeof(ValueTask<object>)), new ParameterExpression[]
				{
					parameterExpression19,
					parameterExpression20,
					parameterExpression21
				}).Compile(false);
				this.DeserializeAsync_Stream_Options_CancellationToken = deserializeAsync_Stream_Options_CancellationToken;
				MethodInfo method9 = MessagePackSerializer.CompiledMethods.GetMethod("Deserialize", type, new Type[]
				{
					typeof(ReadOnlyMemory<byte>),
					typeof(MessagePackSerializerOptions),
					typeof(CancellationToken)
				});
				ParameterExpression parameterExpression22;
				ParameterExpression parameterExpression23;
				ParameterExpression parameterExpression24;
				Func<ReadOnlyMemory<byte>, MessagePackSerializerOptions, CancellationToken, object> deserialize_ReadOnlyMemory_Options = Expression.Lambda<Func<ReadOnlyMemory<byte>, MessagePackSerializerOptions, CancellationToken, object>>(Expression.Convert(Expression.Call(null, method9, parameterExpression22, parameterExpression23, parameterExpression24), typeof(object)), new ParameterExpression[]
				{
					parameterExpression22,
					parameterExpression23,
					parameterExpression24
				}).Compile(false);
				this.Deserialize_ReadOnlyMemory_Options = deserialize_ReadOnlyMemory_Options;
				MethodInfo method10 = MessagePackSerializer.CompiledMethods.GetMethod("Deserialize", type, new Type[]
				{
					typeof(ReadOnlySequence<byte>).MakeByRefType(),
					typeof(MessagePackSerializerOptions),
					typeof(CancellationToken)
				});
				ParameterExpression parameterExpression25;
				ParameterExpression parameterExpression26;
				ParameterExpression parameterExpression27;
				Func<ReadOnlySequence<byte>, MessagePackSerializerOptions, CancellationToken, object> deserialize_ReadOnlySequence_Options_CancellationToken = Expression.Lambda<Func<ReadOnlySequence<byte>, MessagePackSerializerOptions, CancellationToken, object>>(Expression.Convert(Expression.Call(null, method10, parameterExpression25, parameterExpression26, parameterExpression27), typeof(object)), new ParameterExpression[]
				{
					parameterExpression25,
					parameterExpression26,
					parameterExpression27
				}).Compile(false);
				this.Deserialize_ReadOnlySequence_Options_CancellationToken = deserialize_ReadOnlySequence_Options_CancellationToken;
			}

			// Token: 0x06000642 RID: 1602 RVA: 0x0001E06F File Offset: 0x0001C26F
			private static void ThrowRefStructNotSupported()
			{
				throw new NotSupportedException("MessagePackWriter/Reader overload is not supported in MessagePackSerializer.NonGenerics.");
			}

			// Token: 0x06000643 RID: 1603 RVA: 0x0001E07C File Offset: 0x0001C27C
			private static MethodInfo GetMethod(string methodName, Type type, Type[] parameters)
			{
				return typeof(MessagePackSerializer).GetRuntimeMethods().Single(checked(delegate(MethodInfo x)
				{
					if (methodName != x.Name)
					{
						return false;
					}
					ParameterInfo[] parameters2 = x.GetParameters();
					if (parameters2.Length != parameters.Length)
					{
						return false;
					}
					for (int i = 0; i < parameters2.Length; i++)
					{
						if ((!(parameters[i] == null) || !parameters2[i].ParameterType.IsGenericParameter) && parameters2[i].ParameterType != parameters[i])
						{
							return false;
						}
					}
					return true;
				})).MakeGenericMethod(new Type[]
				{
					type
				});
			}

			// Token: 0x04000220 RID: 544
			private const bool PreferInterpretation = false;

			// Token: 0x04000221 RID: 545
			internal readonly Func<object, MessagePackSerializerOptions, CancellationToken, byte[]> Serialize_T_Options;

			// Token: 0x04000222 RID: 546
			internal readonly Action<Stream, object, MessagePackSerializerOptions, CancellationToken> Serialize_Stream_T_Options_CancellationToken;

			// Token: 0x04000223 RID: 547
			internal readonly Func<Stream, object, MessagePackSerializerOptions, CancellationToken, Task> SerializeAsync_Stream_T_Options_CancellationToken;

			// Token: 0x04000224 RID: 548
			internal readonly MessagePackSerializer.CompiledMethods.MessagePackWriterSerialize Serialize_MessagePackWriter_T_Options;

			// Token: 0x04000225 RID: 549
			internal readonly Action<IBufferWriter<byte>, object, MessagePackSerializerOptions, CancellationToken> Serialize_IBufferWriter_T_Options_CancellationToken;

			// Token: 0x04000226 RID: 550
			internal readonly MessagePackSerializer.CompiledMethods.MessagePackReaderDeserialize Deserialize_MessagePackReader_Options;

			// Token: 0x04000227 RID: 551
			internal readonly Func<Stream, MessagePackSerializerOptions, CancellationToken, object> Deserialize_Stream_Options_CancellationToken;

			// Token: 0x04000228 RID: 552
			internal readonly Func<Stream, MessagePackSerializerOptions, CancellationToken, ValueTask<object>> DeserializeAsync_Stream_Options_CancellationToken;

			// Token: 0x04000229 RID: 553
			internal readonly Func<ReadOnlyMemory<byte>, MessagePackSerializerOptions, CancellationToken, object> Deserialize_ReadOnlyMemory_Options;

			// Token: 0x0400022A RID: 554
			internal readonly Func<ReadOnlySequence<byte>, MessagePackSerializerOptions, CancellationToken, object> Deserialize_ReadOnlySequence_Options_CancellationToken;

			// Token: 0x0200019C RID: 412
			// (Invoke) Token: 0x060007D4 RID: 2004
			internal delegate void MessagePackWriterSerialize(ref MessagePackWriter writer, object value, MessagePackSerializerOptions options);

			// Token: 0x0200019D RID: 413
			// (Invoke) Token: 0x060007D8 RID: 2008
			internal delegate object MessagePackReaderDeserialize(ref MessagePackReader reader, MessagePackSerializerOptions options);
		}
	}
}
