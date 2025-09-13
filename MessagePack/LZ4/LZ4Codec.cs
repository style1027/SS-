using System;

namespace MessagePack.LZ4
{
	/// <summary>Unsafe LZ4 codec.</summary>
	// Token: 0x02000049 RID: 73
	internal static class LZ4Codec
	{
		/// <summary>Gets maximum the length of the output.</summary>
		/// <param name="inputLength">Length of the input.</param>
		/// <returns>Maximum number of bytes needed for compressed buffer.</returns>
		// Token: 0x06000219 RID: 537 RVA: 0x0000BC4C File Offset: 0x00009E4C
		public static int MaximumOutputLength(int inputLength)
		{
			return checked(inputLength + inputLength / 255 + 16);
		}

		// Token: 0x0600021A RID: 538 RVA: 0x0000BC5C File Offset: 0x00009E5C
		internal static void CheckArguments(byte[] input, int inputOffset, int inputLength, byte[] output, int outputOffset, int outputLength)
		{
			if (inputLength == 0)
			{
				outputLength = 0;
				return;
			}
			if (input == null)
			{
				throw new ArgumentNullException("input");
			}
			checked
			{
				if ((uint)inputOffset > (uint)input.Length)
				{
					throw new ArgumentOutOfRangeException("inputOffset");
				}
				if ((uint)inputLength > (uint)input.Length - (uint)inputOffset)
				{
					throw new ArgumentOutOfRangeException("inputLength");
				}
				if (output == null)
				{
					throw new ArgumentNullException("output");
				}
				if ((uint)outputOffset > (uint)output.Length)
				{
					throw new ArgumentOutOfRangeException("outputOffset");
				}
				if ((uint)outputLength > (uint)output.Length - (uint)outputOffset)
				{
					throw new ArgumentOutOfRangeException("outputLength");
				}
			}
		}

		/// <summary>Encodes the specified input.</summary>
		/// <param name="input">The input.</param>
		/// <param name="output">The output.</param>
		/// <returns>Number of bytes written.</returns>
		// Token: 0x0600021B RID: 539 RVA: 0x0000BCE4 File Offset: 0x00009EE4
		public unsafe static int Encode(ReadOnlySpan<byte> input, Span<byte> output)
		{
			if (output.Length == 0)
			{
				throw new MessagePackSerializationException("Output is empty.");
			}
			fixed (byte* pinnableReference = input.GetPinnableReference())
			{
				byte* src = pinnableReference;
				fixed (byte* pinnableReference2 = output.GetPinnableReference())
				{
					byte* dst = pinnableReference2;
					if (input.Length < 65547)
					{
						fixed (ushort* ptr = &LZ4Codec.HashTablePool.GetUShortHashTablePool()[0])
						{
							ushort* hash_table = ptr;
							if (IntPtr.Size == 4)
							{
								return LZ4Codec.LZ4_compress64kCtx_32(hash_table, src, dst, input.Length, output.Length);
							}
							return LZ4Codec.LZ4_compress64kCtx_64(hash_table, src, dst, input.Length, output.Length);
						}
					}
					else
					{
						fixed (uint* ptr2 = &LZ4Codec.HashTablePool.GetUIntHashTablePool()[0])
						{
							uint* hash_table2 = ptr2;
							if (IntPtr.Size == 4)
							{
								return LZ4Codec.LZ4_compressCtx_32(hash_table2, src, dst, input.Length, output.Length);
							}
							return LZ4Codec.LZ4_compressCtx_64(hash_table2, src, dst, input.Length, output.Length);
						}
					}
				}
			}
		}

		/// <summary>Decodes the specified input.</summary>
		/// <param name="input">The input.</param>
		/// <param name="output">The output.</param>
		/// <returns>Number of bytes written.</returns>
		// Token: 0x0600021C RID: 540 RVA: 0x0000BDBC File Offset: 0x00009FBC
		public unsafe static int Decode(ReadOnlySpan<byte> input, Span<byte> output)
		{
			if (output.Length == 0)
			{
				throw new MessagePackSerializationException("Output is empty.");
			}
			fixed (byte* pinnableReference = input.GetPinnableReference())
			{
				byte* src = pinnableReference;
				fixed (byte* pinnableReference2 = output.GetPinnableReference())
				{
					byte* dst = pinnableReference2;
					int num;
					if (IntPtr.Size == 4)
					{
						num = LZ4Codec.LZ4_uncompress_32(src, dst, output.Length);
					}
					else
					{
						num = LZ4Codec.LZ4_uncompress_64(src, dst, output.Length);
					}
					if (num != input.Length)
					{
						throw new MessagePackSerializationException("LZ4 block is corrupted, or invalid length has been given.");
					}
					return output.Length;
				}
			}
		}

		// Token: 0x0600021D RID: 541 RVA: 0x0000BE3C File Offset: 0x0000A03C
		private unsafe static int LZ4_compressCtx_32(uint* hash_table, byte* src, byte* dst, int src_len, int dst_maxlen)
		{
			fixed (int* ptr = &LZ4Codec.DEBRUIJN_TABLE_32[0])
			{
				int* ptr2 = ptr;
				byte* ptr3 = src;
				byte* ptr4 = src + src_len;
				byte* ptr5 = ptr4 - 12;
				byte* ptr6 = dst;
				byte* ptr7 = ptr6 + dst_maxlen;
				byte* ptr8 = ptr4 - 5;
				byte* ptr9 = ptr8 - 1;
				byte* ptr10 = ptr8 - 3;
				byte* ptr11 = ptr7 - 6;
				byte* ptr12 = ptr7 - 8;
				if (src_len >= 13)
				{
					hash_table[(ulong)(*(uint*)src * 2654435761U >> 22) * 4UL / 4UL] = (uint)((long)(src - src));
					byte* ptr13 = src + 1;
					uint num = *(uint*)ptr13 * 2654435761U >> 22;
					for (;;)
					{
						int num2 = 67;
						byte* ptr14 = ptr13;
						byte* ptr15;
						do
						{
							uint num3 = num;
							int num4 = num2++ >> 6;
							ptr13 = ptr14;
							ptr14 = ptr13 + num4;
							if (ptr14 != ptr5)
							{
								goto IL_37B;
							}
							num = *(uint*)ptr14 * 2654435761U >> 22;
							ptr15 = src + hash_table[(ulong)num3 * 4UL / 4UL];
							hash_table[(ulong)num3 * 4UL / 4UL] = (uint)((long)(ptr13 - src));
						}
						while (ptr15 < ptr13 - 65535 || *(uint*)ptr15 != *(uint*)ptr13);
						while (ptr13 != ptr3 && ptr15 != src && ptr13[-1] == ptr15[-1])
						{
							ptr13--;
							ptr15--;
						}
						int i = (int)((long)(ptr13 - ptr3));
						byte* ptr16 = ptr6++;
						if (ptr6 + i + (i >> 8) != ptr12)
						{
							break;
						}
						if (i < 15)
						{
							*ptr16 = (byte)(i << 4);
							goto IL_19F;
						}
						int num5 = i - 15;
						*ptr16 = 240;
						if (num5 <= 254)
						{
							*(ptr6++) = (byte)num5;
							goto IL_19F;
						}
						do
						{
							*(ptr6++) = byte.MaxValue;
							num5 -= 255;
						}
						while (num5 > 254);
						*(ptr6++) = (byte)num5;
						LZ4Codec.BlockCopy32(ptr3, ptr6, i);
						ptr6 += i;
						for (;;)
						{
							IL_1D1:
							*(short*)ptr6 = (short)((ushort)((long)(ptr13 - ptr15)));
							ptr6 += 2;
							ptr13 += 4;
							ptr15 += 4;
							ptr3 = ptr13;
							while (ptr13 < ptr10)
							{
								int num6 = *(int*)ptr15 ^ *(int*)ptr13;
								if (num6 == 0)
								{
									ptr13 += 4;
									ptr15 += 4;
								}
								else
								{
									ptr13 += ptr2[(ulong)((uint)((num6 & -num6) * 125613361) >> 27) * 4UL / 4UL];
									IL_250:
									i = (int)((long)(ptr13 - ptr3));
									if (ptr6 + (i >> 8) != ptr11)
									{
										return 0;
									}
									if (i >= 15)
									{
										byte* ptr17 = ptr16;
										*ptr17 += 15;
										for (i -= 15; i > 509; i -= 510)
										{
											*(ptr6++) = byte.MaxValue;
											*(ptr6++) = byte.MaxValue;
										}
										if (i > 254)
										{
											i -= 255;
											*(ptr6++) = byte.MaxValue;
										}
										*(ptr6++) = (byte)i;
									}
									else
									{
										byte* ptr18 = ptr16;
										*ptr18 += (byte)i;
									}
									if (ptr13 != ptr5)
									{
										goto Block_21;
									}
									hash_table[(ulong)(*(uint*)(ptr13 - 2) * 2654435761U >> 22) * 4UL / 4UL] = (uint)((long)(ptr13 - 2 - src));
									uint num3 = *(uint*)ptr13 * 2654435761U >> 22;
									ptr15 = src + hash_table[(ulong)num3 * 4UL / 4UL];
									hash_table[(ulong)num3 * 4UL / 4UL] = (uint)((long)(ptr13 - src));
									if (ptr15 != ptr13 - 65536 && *(uint*)ptr15 == *(uint*)ptr13)
									{
										ptr16 = ptr6++;
										*ptr16 = 0;
										goto IL_1D1;
									}
									goto IL_362;
								}
							}
							if (ptr13 < ptr9 && *(ushort*)ptr15 == *(ushort*)ptr13)
							{
								ptr13 += 2;
								ptr15 += 2;
							}
							if (ptr13 < ptr8 && *ptr15 == *ptr13)
							{
								ptr13++;
								goto IL_250;
							}
							goto IL_250;
						}
						IL_362:
						ptr3 = ptr13++;
						num = *(uint*)ptr13 * 2654435761U >> 22;
						continue;
						IL_19F:
						byte* ptr19 = ptr6 + i;
						do
						{
							*(int*)ptr6 = (int)(*(uint*)ptr3);
							ptr6 += 4;
							ptr3 += 4;
							*(int*)ptr6 = (int)(*(uint*)ptr3);
							ptr6 += 4;
							ptr3 += 4;
						}
						while (ptr6 < ptr19);
						ptr6 = ptr19;
						goto IL_1D1;
					}
					return 0;
					Block_21:
					ptr3 = ptr13;
				}
				IL_37B:
				int j = (int)((long)(ptr4 - ptr3));
				if (ptr6 + j + 1 + (j + 255 - 15) / 255 != ptr7)
				{
					return 0;
				}
				if (j >= 15)
				{
					*(ptr6++) = 240;
					for (j -= 15; j > 254; j -= 255)
					{
						*(ptr6++) = byte.MaxValue;
					}
					*(ptr6++) = (byte)j;
				}
				else
				{
					*(ptr6++) = (byte)(j << 4);
				}
				LZ4Codec.BlockCopy32(ptr3, ptr6, (int)((long)(ptr4 - ptr3)));
				ptr6 += (long)(ptr4 - ptr3);
				return (int)((long)(ptr6 - dst));
			}
		}

		// Token: 0x0600021E RID: 542 RVA: 0x0000C26C File Offset: 0x0000A46C
		private unsafe static int LZ4_compress64kCtx_32(ushort* hash_table, byte* src, byte* dst, int src_len, int dst_maxlen)
		{
			fixed (int* ptr = &LZ4Codec.DEBRUIJN_TABLE_32[0])
			{
				int* ptr2 = ptr;
				byte* ptr3 = src;
				byte* ptr4 = src + src_len;
				byte* ptr5 = ptr4 - 12;
				byte* ptr6 = dst;
				byte* ptr7 = ptr6 + dst_maxlen;
				byte* ptr8 = ptr4 - 5;
				byte* ptr9 = ptr8 - 1;
				byte* ptr10 = ptr8 - 3;
				byte* ptr11 = ptr7 - 6;
				byte* ptr12 = ptr7 - 8;
				if (src_len >= 13)
				{
					byte* ptr13 = src + 1;
					uint num = *(uint*)ptr13 * 2654435761U >> 21;
					for (;;)
					{
						int num2 = 67;
						byte* ptr14 = ptr13;
						byte* ptr15;
						do
						{
							uint num3 = num;
							int num4 = num2++ >> 6;
							ptr13 = ptr14;
							ptr14 = ptr13 + num4;
							if (ptr14 != ptr5)
							{
								goto IL_345;
							}
							num = *(uint*)ptr14 * 2654435761U >> 21;
							ptr15 = src + hash_table[(ulong)num3 * 2UL / 2UL];
							hash_table[(ulong)num3 * 2UL / 2UL] = (ushort)((long)(ptr13 - src));
						}
						while (*(uint*)ptr15 != *(uint*)ptr13);
						while (ptr13 != ptr3 && ptr15 != src && ptr13[-1] == ptr15[-1])
						{
							ptr13--;
							ptr15--;
						}
						int num5 = (int)((long)(ptr13 - ptr3));
						byte* ptr16 = ptr6++;
						if (ptr6 + num5 + (num5 >> 8) != ptr12)
						{
							break;
						}
						if (num5 < 15)
						{
							*ptr16 = (byte)(num5 << 4);
							goto IL_178;
						}
						int i = num5 - 15;
						*ptr16 = 240;
						if (i <= 254)
						{
							*(ptr6++) = (byte)i;
							goto IL_178;
						}
						do
						{
							*(ptr6++) = byte.MaxValue;
							i -= 255;
						}
						while (i > 254);
						*(ptr6++) = (byte)i;
						LZ4Codec.BlockCopy32(ptr3, ptr6, num5);
						ptr6 += num5;
						for (;;)
						{
							IL_1AA:
							*(short*)ptr6 = (short)((ushort)((long)(ptr13 - ptr15)));
							ptr6 += 2;
							ptr13 += 4;
							ptr15 += 4;
							ptr3 = ptr13;
							while (ptr13 < ptr10)
							{
								int num6 = *(int*)ptr15 ^ *(int*)ptr13;
								if (num6 == 0)
								{
									ptr13 += 4;
									ptr15 += 4;
								}
								else
								{
									ptr13 += ptr2[(ulong)((uint)((num6 & -num6) * 125613361) >> 27) * 4UL / 4UL];
									IL_229:
									i = (int)((long)(ptr13 - ptr3));
									if (ptr6 + (i >> 8) != ptr11)
									{
										return 0;
									}
									if (i >= 15)
									{
										byte* ptr17 = ptr16;
										*ptr17 += 15;
										for (i -= 15; i > 509; i -= 510)
										{
											*(ptr6++) = byte.MaxValue;
											*(ptr6++) = byte.MaxValue;
										}
										if (i > 254)
										{
											i -= 255;
											*(ptr6++) = byte.MaxValue;
										}
										*(ptr6++) = (byte)i;
									}
									else
									{
										byte* ptr18 = ptr16;
										*ptr18 += (byte)i;
									}
									if (ptr13 != ptr5)
									{
										goto Block_20;
									}
									hash_table[(ulong)(*(uint*)(ptr13 - 2) * 2654435761U >> 21) * 2UL / 2UL] = (ushort)((long)(ptr13 - 2 - src));
									uint num3 = *(uint*)ptr13 * 2654435761U >> 21;
									ptr15 = src + hash_table[(ulong)num3 * 2UL / 2UL];
									hash_table[(ulong)num3 * 2UL / 2UL] = (ushort)((long)(ptr13 - src));
									if (*(uint*)ptr15 == *(uint*)ptr13)
									{
										ptr16 = ptr6++;
										*ptr16 = 0;
										goto IL_1AA;
									}
									goto IL_32C;
								}
							}
							if (ptr13 < ptr9 && *(ushort*)ptr15 == *(ushort*)ptr13)
							{
								ptr13 += 2;
								ptr15 += 2;
							}
							if (ptr13 < ptr8 && *ptr15 == *ptr13)
							{
								ptr13++;
								goto IL_229;
							}
							goto IL_229;
						}
						IL_32C:
						ptr3 = ptr13++;
						num = *(uint*)ptr13 * 2654435761U >> 21;
						continue;
						IL_178:
						byte* ptr19 = ptr6 + num5;
						do
						{
							*(int*)ptr6 = (int)(*(uint*)ptr3);
							ptr6 += 4;
							ptr3 += 4;
							*(int*)ptr6 = (int)(*(uint*)ptr3);
							ptr6 += 4;
							ptr3 += 4;
						}
						while (ptr6 < ptr19);
						ptr6 = ptr19;
						goto IL_1AA;
					}
					return 0;
					Block_20:
					ptr3 = ptr13;
				}
				IL_345:
				int j = (int)((long)(ptr4 - ptr3));
				if (ptr6 + j + 1 + (j - 15 + 255) / 255 != ptr7)
				{
					return 0;
				}
				if (j >= 15)
				{
					*(ptr6++) = 240;
					for (j -= 15; j > 254; j -= 255)
					{
						*(ptr6++) = byte.MaxValue;
					}
					*(ptr6++) = (byte)j;
				}
				else
				{
					*(ptr6++) = (byte)(j << 4);
				}
				LZ4Codec.BlockCopy32(ptr3, ptr6, (int)((long)(ptr4 - ptr3)));
				ptr6 += (long)(ptr4 - ptr3);
				return (int)((long)(ptr6 - dst));
			}
		}

		// Token: 0x0600021F RID: 543 RVA: 0x0000C668 File Offset: 0x0000A868
		private unsafe static int LZ4_uncompress_32(byte* src, byte* dst, int dst_len)
		{
			fixed (int* ptr = &LZ4Codec.DECODER_TABLE_32[0])
			{
				int* ptr2 = ptr;
				byte* ptr3 = src;
				byte* ptr4 = dst;
				byte* ptr5 = ptr4 + dst_len;
				byte* ptr6 = ptr5 - 5;
				byte* ptr7 = ptr5 - 8;
				byte* ptr8 = ptr5 - 8;
				int num2;
				byte* ptr9;
				for (;;)
				{
					uint num = (uint)(*(ptr3++));
					if ((num2 = (int)(num >> 4)) == 15)
					{
						int num3;
						while ((num3 = (int)(*(ptr3++))) == 255)
						{
							num2 += 255;
						}
						num2 += num3;
					}
					ptr9 = ptr4 + num2;
					if (ptr9 != ptr7)
					{
						break;
					}
					do
					{
						*(int*)ptr4 = (int)(*(uint*)ptr3);
						ptr4 += 4;
						ptr3 += 4;
						*(int*)ptr4 = (int)(*(uint*)ptr3);
						ptr4 += 4;
						ptr3 += 4;
					}
					while (ptr4 < ptr9);
					ptr3 -= (long)(ptr4 - ptr9);
					ptr4 = ptr9;
					byte* ptr10 = ptr9 - *(ushort*)ptr3;
					ptr3 += 2;
					if (ptr10 < dst)
					{
						goto IL_1EE;
					}
					if ((num2 = (int)(num & 15U)) == 15)
					{
						while (*ptr3 == 255)
						{
							ptr3++;
							num2 += 255;
						}
						num2 += (int)(*(ptr3++));
					}
					if ((long)(ptr4 - ptr10) < 4L)
					{
						*ptr4 = *ptr10;
						ptr4[1] = ptr10[1];
						ptr4[2] = ptr10[2];
						ptr4[3] = ptr10[3];
						ptr4 += 4;
						ptr10 += 4;
						ptr10 -= ptr2[(long)(ptr4 - ptr10) * 4L / 4L];
						*(int*)ptr4 = (int)(*(uint*)ptr10);
						ptr4 = ptr4;
						ptr10 = ptr10;
					}
					else
					{
						*(int*)ptr4 = (int)(*(uint*)ptr10);
						ptr4 += 4;
						ptr10 += 4;
					}
					ptr9 = ptr4 + num2;
					if (ptr9 != ptr8)
					{
						if (ptr9 != ptr6)
						{
							goto IL_1EE;
						}
						do
						{
							*(int*)ptr4 = (int)(*(uint*)ptr10);
							ptr4 += 4;
							ptr10 += 4;
							*(int*)ptr4 = (int)(*(uint*)ptr10);
							ptr4 += 4;
							ptr10 += 4;
						}
						while (ptr4 < ptr7);
						while (ptr4 < ptr9)
						{
							*(ptr4++) = *(ptr10++);
						}
						ptr4 = ptr9;
					}
					else
					{
						do
						{
							*(int*)ptr4 = (int)(*(uint*)ptr10);
							ptr4 += 4;
							ptr10 += 4;
							*(int*)ptr4 = (int)(*(uint*)ptr10);
							ptr4 += 4;
							ptr10 += 4;
						}
						while (ptr4 < ptr9);
						ptr4 = ptr9;
					}
				}
				if (ptr9 == ptr5)
				{
					LZ4Codec.BlockCopy32(ptr3, ptr4, num2);
					ptr3 += num2;
					return (int)((long)(ptr3 - src));
				}
				IL_1EE:
				return (int)(-(int)((long)(ptr3 - src)));
			}
		}

		/// <summary>Copies block of memory.</summary>
		/// <param name="src">The source.</param>
		/// <param name="dst">The destination.</param>
		/// <param name="len">The length (in bytes).</param>
		// Token: 0x06000220 RID: 544 RVA: 0x0000C86B File Offset: 0x0000AA6B
		private unsafe static void BlockCopy32(byte* src, byte* dst, int len)
		{
			checked
			{
				while (len >= 4)
				{
					*(int*)dst = (int)(*(uint*)src);
					dst += 4;
					src += 4;
					len -= 4;
				}
				if (len >= 2)
				{
					*(short*)dst = (short)(*(ushort*)src);
					dst += 2;
					src += 2;
					len -= 2;
				}
				if (len >= 1)
				{
					*dst = *src;
				}
			}
		}

		// Token: 0x06000221 RID: 545 RVA: 0x0000C8A8 File Offset: 0x0000AAA8
		private unsafe static int LZ4_compressCtx_64(uint* hash_table, byte* src, byte* dst, int src_len, int dst_maxlen)
		{
			fixed (int* ptr = &LZ4Codec.DEBRUIJN_TABLE_64[0])
			{
				int* ptr2 = ptr;
				byte* ptr3 = src;
				byte* ptr4 = src + src_len;
				byte* ptr5 = ptr4 - 12;
				byte* ptr6 = dst;
				byte* ptr7 = ptr6 + dst_maxlen;
				byte* ptr8 = ptr4 - 5;
				byte* ptr9 = ptr8 - 1;
				byte* ptr10 = ptr8 - 3;
				byte* ptr11 = ptr8 - 7;
				byte* ptr12 = ptr7 - 6;
				byte* ptr13 = ptr7 - 8;
				if (src_len >= 13)
				{
					hash_table[(ulong)(*(uint*)src * 2654435761U >> 22) * 4UL / 4UL] = (uint)((long)(src - src));
					byte* ptr14 = src + 1;
					uint num = *(uint*)ptr14 * 2654435761U >> 22;
					for (;;)
					{
						int num2 = 67;
						byte* ptr15 = ptr14;
						byte* ptr16;
						do
						{
							uint num3 = num;
							int num4 = num2++ >> 6;
							ptr14 = ptr15;
							ptr15 = ptr14 + num4;
							if (ptr15 != ptr5)
							{
								goto IL_388;
							}
							num = *(uint*)ptr15 * 2654435761U >> 22;
							ptr16 = src + hash_table[(ulong)num3 * 4UL / 4UL];
							hash_table[(ulong)num3 * 4UL / 4UL] = (uint)((long)(ptr14 - src));
						}
						while (ptr16 < ptr14 - 65535 || *(uint*)ptr16 != *(uint*)ptr14);
						while (ptr14 != ptr3 && ptr16 != src && ptr14[-1] == ptr16[-1])
						{
							ptr14--;
							ptr16--;
						}
						int i = (int)((long)(ptr14 - ptr3));
						byte* ptr17 = ptr6++;
						if (ptr6 + i + (i >> 8) != ptr13)
						{
							break;
						}
						if (i < 15)
						{
							*ptr17 = (byte)(i << 4);
							goto IL_1A5;
						}
						int num5 = i - 15;
						*ptr17 = 240;
						if (num5 <= 254)
						{
							*(ptr6++) = (byte)num5;
							goto IL_1A5;
						}
						do
						{
							*(ptr6++) = byte.MaxValue;
							num5 -= 255;
						}
						while (num5 > 254);
						*(ptr6++) = (byte)num5;
						LZ4Codec.BlockCopy64(ptr3, ptr6, i);
						ptr6 += i;
						for (;;)
						{
							IL_1C5:
							*(short*)ptr6 = (short)((ushort)((long)(ptr14 - ptr16)));
							ptr6 += 2;
							ptr14 += 4;
							ptr16 += 4;
							ptr3 = ptr14;
							while (ptr14 < ptr11)
							{
								long num6 = *(long*)ptr16 ^ *(long*)ptr14;
								if (num6 == 0L)
								{
									ptr14 += 8;
									ptr16 += 8;
								}
								else
								{
									ptr14 += ptr2[((ulong)((num6 & -num6) * 151050438428048703L) >> 58) * 4UL / 4UL];
									IL_25D:
									i = (int)((long)(ptr14 - ptr3));
									if (ptr6 + (i >> 8) != ptr12)
									{
										return 0;
									}
									if (i >= 15)
									{
										byte* ptr18 = ptr17;
										*ptr18 += 15;
										for (i -= 15; i > 509; i -= 510)
										{
											*(ptr6++) = byte.MaxValue;
											*(ptr6++) = byte.MaxValue;
										}
										if (i > 254)
										{
											i -= 255;
											*(ptr6++) = byte.MaxValue;
										}
										*(ptr6++) = (byte)i;
									}
									else
									{
										byte* ptr19 = ptr17;
										*ptr19 += (byte)i;
									}
									if (ptr14 != ptr5)
									{
										goto Block_23;
									}
									hash_table[(ulong)(*(uint*)(ptr14 - 2) * 2654435761U >> 22) * 4UL / 4UL] = (uint)((long)(ptr14 - 2 - src));
									uint num3 = *(uint*)ptr14 * 2654435761U >> 22;
									ptr16 = src + hash_table[(ulong)num3 * 4UL / 4UL];
									hash_table[(ulong)num3 * 4UL / 4UL] = (uint)((long)(ptr14 - src));
									if (ptr16 != ptr14 - 65536 && *(uint*)ptr16 == *(uint*)ptr14)
									{
										ptr17 = ptr6++;
										*ptr17 = 0;
										goto IL_1C5;
									}
									goto IL_36F;
								}
							}
							if (ptr14 < ptr10 && *(uint*)ptr16 == *(uint*)ptr14)
							{
								ptr14 += 4;
								ptr16 += 4;
							}
							if (ptr14 < ptr9 && *(ushort*)ptr16 == *(ushort*)ptr14)
							{
								ptr14 += 2;
								ptr16 += 2;
							}
							if (ptr14 < ptr8 && *ptr16 == *ptr14)
							{
								ptr14++;
								goto IL_25D;
							}
							goto IL_25D;
						}
						IL_36F:
						ptr3 = ptr14++;
						num = *(uint*)ptr14 * 2654435761U >> 22;
						continue;
						IL_1A5:
						byte* ptr20 = ptr6 + i;
						do
						{
							*(long*)ptr6 = *(long*)ptr3;
							ptr6 += 8;
							ptr3 += 8;
						}
						while (ptr6 < ptr20);
						ptr6 = ptr20;
						goto IL_1C5;
					}
					return 0;
					Block_23:
					ptr3 = ptr14;
				}
				IL_388:
				int j = (int)((long)(ptr4 - ptr3));
				if (ptr6 + j + 1 + (j + 255 - 15) / 255 != ptr7)
				{
					return 0;
				}
				if (j >= 15)
				{
					*(ptr6++) = 240;
					for (j -= 15; j > 254; j -= 255)
					{
						*(ptr6++) = byte.MaxValue;
					}
					*(ptr6++) = (byte)j;
				}
				else
				{
					*(ptr6++) = (byte)(j << 4);
				}
				LZ4Codec.BlockCopy64(ptr3, ptr6, (int)((long)(ptr4 - ptr3)));
				ptr6 += (long)(ptr4 - ptr3);
				return (int)((long)(ptr6 - dst));
			}
		}

		// Token: 0x06000222 RID: 546 RVA: 0x0000CCE8 File Offset: 0x0000AEE8
		private unsafe static int LZ4_compress64kCtx_64(ushort* hash_table, byte* src, byte* dst, int src_len, int dst_maxlen)
		{
			fixed (int* ptr = &LZ4Codec.DEBRUIJN_TABLE_64[0])
			{
				int* ptr2 = ptr;
				byte* ptr3 = src;
				byte* ptr4 = src + src_len;
				byte* ptr5 = ptr4 - 12;
				byte* ptr6 = dst;
				byte* ptr7 = ptr6 + dst_maxlen;
				byte* ptr8 = ptr4 - 5;
				byte* ptr9 = ptr8 - 1;
				byte* ptr10 = ptr8 - 3;
				byte* ptr11 = ptr8 - 7;
				byte* ptr12 = ptr7 - 6;
				byte* ptr13 = ptr7 - 8;
				if (src_len >= 13)
				{
					byte* ptr14 = src + 1;
					uint num = *(uint*)ptr14 * 2654435761U >> 21;
					for (;;)
					{
						int num2 = 67;
						byte* ptr15 = ptr14;
						byte* ptr16;
						do
						{
							uint num3 = num;
							int num4 = num2++ >> 6;
							ptr14 = ptr15;
							ptr15 = ptr14 + num4;
							if (ptr15 != ptr5)
							{
								goto IL_352;
							}
							num = *(uint*)ptr15 * 2654435761U >> 21;
							ptr16 = src + hash_table[(ulong)num3 * 2UL / 2UL];
							hash_table[(ulong)num3 * 2UL / 2UL] = (ushort)((long)(ptr14 - src));
						}
						while (*(uint*)ptr16 != *(uint*)ptr14);
						while (ptr14 != ptr3 && ptr16 != src && ptr14[-1] == ptr16[-1])
						{
							ptr14--;
							ptr16--;
						}
						int num5 = (int)((long)(ptr14 - ptr3));
						byte* ptr17 = ptr6++;
						if (ptr6 + num5 + (num5 >> 8) != ptr13)
						{
							break;
						}
						if (num5 < 15)
						{
							*ptr17 = (byte)(num5 << 4);
							goto IL_17E;
						}
						int i = num5 - 15;
						*ptr17 = 240;
						if (i <= 254)
						{
							*(ptr6++) = (byte)i;
							goto IL_17E;
						}
						do
						{
							*(ptr6++) = byte.MaxValue;
							i -= 255;
						}
						while (i > 254);
						*(ptr6++) = (byte)i;
						LZ4Codec.BlockCopy64(ptr3, ptr6, num5);
						ptr6 += num5;
						for (;;)
						{
							IL_19E:
							*(short*)ptr6 = (short)((ushort)((long)(ptr14 - ptr16)));
							ptr6 += 2;
							ptr14 += 4;
							ptr16 += 4;
							ptr3 = ptr14;
							while (ptr14 < ptr11)
							{
								long num6 = *(long*)ptr16 ^ *(long*)ptr14;
								if (num6 == 0L)
								{
									ptr14 += 8;
									ptr16 += 8;
								}
								else
								{
									ptr14 += ptr2[((ulong)((num6 & -num6) * 151050438428048703L) >> 58) * 4UL / 4UL];
									IL_236:
									i = (int)((long)(ptr14 - ptr3));
									if (ptr6 + (i >> 8) != ptr12)
									{
										return 0;
									}
									if (i >= 15)
									{
										byte* ptr18 = ptr17;
										*ptr18 += 15;
										for (i -= 15; i > 509; i -= 510)
										{
											*(ptr6++) = byte.MaxValue;
											*(ptr6++) = byte.MaxValue;
										}
										if (i > 254)
										{
											i -= 255;
											*(ptr6++) = byte.MaxValue;
										}
										*(ptr6++) = (byte)i;
									}
									else
									{
										byte* ptr19 = ptr17;
										*ptr19 += (byte)i;
									}
									if (ptr14 != ptr5)
									{
										goto Block_22;
									}
									hash_table[(ulong)(*(uint*)(ptr14 - 2) * 2654435761U >> 21) * 2UL / 2UL] = (ushort)((long)(ptr14 - 2 - src));
									uint num3 = *(uint*)ptr14 * 2654435761U >> 21;
									ptr16 = src + hash_table[(ulong)num3 * 2UL / 2UL];
									hash_table[(ulong)num3 * 2UL / 2UL] = (ushort)((long)(ptr14 - src));
									if (*(uint*)ptr16 == *(uint*)ptr14)
									{
										ptr17 = ptr6++;
										*ptr17 = 0;
										goto IL_19E;
									}
									goto IL_339;
								}
							}
							if (ptr14 < ptr10 && *(uint*)ptr16 == *(uint*)ptr14)
							{
								ptr14 += 4;
								ptr16 += 4;
							}
							if (ptr14 < ptr9 && *(ushort*)ptr16 == *(ushort*)ptr14)
							{
								ptr14 += 2;
								ptr16 += 2;
							}
							if (ptr14 < ptr8 && *ptr16 == *ptr14)
							{
								ptr14++;
								goto IL_236;
							}
							goto IL_236;
						}
						IL_339:
						ptr3 = ptr14++;
						num = *(uint*)ptr14 * 2654435761U >> 21;
						continue;
						IL_17E:
						byte* ptr20 = ptr6 + num5;
						do
						{
							*(long*)ptr6 = *(long*)ptr3;
							ptr6 += 8;
							ptr3 += 8;
						}
						while (ptr6 < ptr20);
						ptr6 = ptr20;
						goto IL_19E;
					}
					return 0;
					Block_22:
					ptr3 = ptr14;
				}
				IL_352:
				int j = (int)((long)(ptr4 - ptr3));
				if (ptr6 + j + 1 + (j - 15 + 255) / 255 != ptr7)
				{
					return 0;
				}
				if (j >= 15)
				{
					*(ptr6++) = 240;
					for (j -= 15; j > 254; j -= 255)
					{
						*(ptr6++) = byte.MaxValue;
					}
					*(ptr6++) = (byte)j;
				}
				else
				{
					*(ptr6++) = (byte)(j << 4);
				}
				LZ4Codec.BlockCopy64(ptr3, ptr6, (int)((long)(ptr4 - ptr3)));
				ptr6 += (long)(ptr4 - ptr3);
				return (int)((long)(ptr6 - dst));
			}
		}

		// Token: 0x06000223 RID: 547 RVA: 0x0000D0F0 File Offset: 0x0000B2F0
		private unsafe static int LZ4_uncompress_64(byte* src, byte* dst, int dst_len)
		{
			fixed (int* ptr = &LZ4Codec.DECODER_TABLE_32[0])
			{
				int* ptr2 = ptr;
				fixed (int* ptr3 = &LZ4Codec.DECODER_TABLE_64[0])
				{
					int* ptr4 = ptr3;
					byte* ptr5 = src;
					byte* ptr6 = dst;
					byte* ptr7 = ptr6 + dst_len;
					byte* ptr8 = ptr7 - 5;
					byte* ptr9 = ptr7 - 8;
					byte* ptr10 = ptr7 - 8 - 4;
					int num;
					byte* ptr11;
					for (;;)
					{
						byte b = *(ptr5++);
						if ((num = b >> 4) == 15)
						{
							int num2;
							while ((num2 = (int)(*(ptr5++))) == 255)
							{
								num += 255;
							}
							num += num2;
						}
						ptr11 = ptr6 + num;
						if (ptr11 != ptr9)
						{
							break;
						}
						do
						{
							*(long*)ptr6 = *(long*)ptr5;
							ptr6 += 8;
							ptr5 += 8;
						}
						while (ptr6 < ptr11);
						ptr5 -= (long)(ptr6 - ptr11);
						ptr6 = ptr11;
						byte* ptr12 = ptr11 - *(ushort*)ptr5;
						ptr5 += 2;
						if (ptr12 < dst)
						{
							goto IL_21C;
						}
						if ((num = (int)(b & 15)) == 15)
						{
							while (*ptr5 == 255)
							{
								ptr5++;
								num += 255;
							}
							num += (int)(*(ptr5++));
						}
						if ((long)(ptr6 - ptr12) < 8L)
						{
							int num3 = ptr4[(long)(ptr6 - ptr12) * 4L / 4L];
							*ptr6 = *ptr12;
							ptr6[1] = ptr12[1];
							ptr6[2] = ptr12[2];
							ptr6[3] = ptr12[3];
							ptr6 += 4;
							ptr12 += 4;
							ptr12 -= ptr2[(long)(ptr6 - ptr12) * 4L / 4L];
							*(int*)ptr6 = (int)(*(uint*)ptr12);
							ptr6 += 4;
							ptr12 -= num3;
						}
						else
						{
							*(long*)ptr6 = *(long*)ptr12;
							ptr6 += 8;
							ptr12 += 8;
						}
						ptr11 = ptr6 + num - 4;
						if (ptr11 != ptr10)
						{
							if (ptr11 != ptr8)
							{
								goto Block_11;
							}
							while (ptr6 < ptr9)
							{
								*(long*)ptr6 = *(long*)ptr12;
								ptr6 += 8;
								ptr12 += 8;
							}
							while (ptr6 < ptr11)
							{
								*(ptr6++) = *(ptr12++);
							}
							ptr6 = ptr11;
						}
						else
						{
							do
							{
								*(long*)ptr6 = *(long*)ptr12;
								ptr6 += 8;
								ptr12 += 8;
							}
							while (ptr6 < ptr11);
							ptr6 = ptr11;
						}
					}
					if (ptr11 == ptr7)
					{
						LZ4Codec.BlockCopy64(ptr5, ptr6, num);
						ptr5 += num;
						return (int)((long)(ptr5 - src));
					}
					Block_11:
					IL_21C:
					return (int)(-(int)((long)(ptr5 - src)));
				}
			}
		}

		/// <summary>Copies block of memory.</summary>
		/// <param name="src">The source.</param>
		/// <param name="dst">The destination.</param>
		/// <param name="len">The length (in bytes).</param>
		// Token: 0x06000224 RID: 548 RVA: 0x0000D324 File Offset: 0x0000B524
		private unsafe static void BlockCopy64(byte* src, byte* dst, int len)
		{
			checked
			{
				while (len >= 8)
				{
					*(long*)dst = *(long*)src;
					dst += 8;
					src += 8;
					len -= 8;
				}
				if (len >= 4)
				{
					*(int*)dst = (int)(*(uint*)src);
					dst += 4;
					src += 4;
					len -= 4;
				}
				if (len >= 2)
				{
					*(short*)dst = (short)(*(ushort*)src);
					dst += 2;
					src += 2;
					len -= 2;
				}
				if (len >= 1)
				{
					*dst = *src;
				}
			}
		}

		/// <summary>
		/// Memory usage formula : N-&gt;2^N Bytes (examples : 10 -&gt; 1KB; 12 -&gt; 4KB ; 16 -&gt; 64KB; 20 -&gt; 1MB; etc.)
		/// Increasing memory usage improves compression ratio
		/// Reduced memory usage can improve speed, due to cache effect
		/// Default value is 14, for 16KB, which nicely fits into Intel x86 L1 cache.
		/// </summary>
		// Token: 0x04000125 RID: 293
		private const int MEMORY_USAGE = 12;

		/// <summary>
		/// Decreasing this value will make the algorithm skip faster data segments considered "incompressible"
		/// This may decrease compression ratio dramatically, but will be faster on incompressible data
		/// Increasing this value will make the algorithm search more before declaring a segment "incompressible"
		/// This could improve compression a bit, but will be slower on incompressible data
		/// The default value (6) is recommended.
		/// </summary>
		// Token: 0x04000126 RID: 294
		private const int NOTCOMPRESSIBLE_DETECTIONLEVEL = 6;

		// Token: 0x04000127 RID: 295
		private const int MINMATCH = 4;

		// Token: 0x04000128 RID: 296
		private const int SKIPSTRENGTH = 6;

		// Token: 0x04000129 RID: 297
		private const int COPYLENGTH = 8;

		// Token: 0x0400012A RID: 298
		private const int LASTLITERALS = 5;

		// Token: 0x0400012B RID: 299
		private const int MFLIMIT = 12;

		// Token: 0x0400012C RID: 300
		private const int MINLENGTH = 13;

		// Token: 0x0400012D RID: 301
		private const int MAXD_LOG = 16;

		// Token: 0x0400012E RID: 302
		private const int MAXD = 65536;

		// Token: 0x0400012F RID: 303
		private const int MAXD_MASK = 65535;

		// Token: 0x04000130 RID: 304
		private const int MAX_DISTANCE = 65535;

		// Token: 0x04000131 RID: 305
		private const int ML_BITS = 4;

		// Token: 0x04000132 RID: 306
		private const int ML_MASK = 15;

		// Token: 0x04000133 RID: 307
		private const int RUN_BITS = 4;

		// Token: 0x04000134 RID: 308
		private const int RUN_MASK = 15;

		// Token: 0x04000135 RID: 309
		private const int STEPSIZE_64 = 8;

		// Token: 0x04000136 RID: 310
		private const int STEPSIZE_32 = 4;

		// Token: 0x04000137 RID: 311
		private const int LZ4_64KLIMIT = 65547;

		// Token: 0x04000138 RID: 312
		private const int HASH_LOG = 10;

		// Token: 0x04000139 RID: 313
		private const int HASH_TABLESIZE = 1024;

		// Token: 0x0400013A RID: 314
		private const int HASH_ADJUST = 22;

		// Token: 0x0400013B RID: 315
		private const int HASH64K_LOG = 11;

		// Token: 0x0400013C RID: 316
		private const int HASH64K_TABLESIZE = 2048;

		// Token: 0x0400013D RID: 317
		private const int HASH64K_ADJUST = 21;

		// Token: 0x0400013E RID: 318
		private const int HASHHC_LOG = 15;

		// Token: 0x0400013F RID: 319
		private const int HASHHC_TABLESIZE = 32768;

		// Token: 0x04000140 RID: 320
		private const int HASHHC_ADJUST = 17;

		// Token: 0x04000141 RID: 321
		private const int MAX_NB_ATTEMPTS = 256;

		// Token: 0x04000142 RID: 322
		private const int OPTIMAL_ML = 18;

		// Token: 0x04000143 RID: 323
		private const int BLOCK_COPY_LIMIT = 16;

		// Token: 0x04000144 RID: 324
		private static readonly int[] DECODER_TABLE_32 = new int[]
		{
			0,
			3,
			2,
			3,
			0,
			0,
			0,
			0
		};

		// Token: 0x04000145 RID: 325
		private static readonly int[] DECODER_TABLE_64 = new int[]
		{
			0,
			0,
			0,
			-1,
			0,
			1,
			2,
			3
		};

		// Token: 0x04000146 RID: 326
		private static readonly int[] DEBRUIJN_TABLE_32 = new int[]
		{
			0,
			0,
			3,
			0,
			3,
			1,
			3,
			0,
			3,
			2,
			2,
			1,
			3,
			2,
			0,
			1,
			3,
			3,
			1,
			2,
			2,
			2,
			2,
			0,
			3,
			1,
			2,
			0,
			1,
			0,
			1,
			1
		};

		// Token: 0x04000147 RID: 327
		private static readonly int[] DEBRUIJN_TABLE_64 = new int[]
		{
			0,
			0,
			0,
			0,
			0,
			1,
			1,
			2,
			0,
			3,
			1,
			3,
			1,
			4,
			2,
			7,
			0,
			2,
			3,
			6,
			1,
			5,
			3,
			5,
			1,
			3,
			4,
			4,
			2,
			5,
			6,
			7,
			7,
			0,
			1,
			2,
			3,
			3,
			4,
			6,
			2,
			6,
			5,
			5,
			3,
			4,
			5,
			6,
			7,
			1,
			2,
			4,
			6,
			4,
			4,
			5,
			7,
			2,
			6,
			5,
			7,
			6,
			7,
			7
		};

		// Token: 0x02000165 RID: 357
		internal static class HashTablePool
		{
			// Token: 0x060006CB RID: 1739 RVA: 0x0002069E File Offset: 0x0001E89E
			public static ushort[] GetUShortHashTablePool()
			{
				if (LZ4Codec.HashTablePool.ushortPool == null)
				{
					LZ4Codec.HashTablePool.ushortPool = new ushort[2048];
				}
				else
				{
					Array.Clear(LZ4Codec.HashTablePool.ushortPool, 0, LZ4Codec.HashTablePool.ushortPool.Length);
				}
				return LZ4Codec.HashTablePool.ushortPool;
			}

			// Token: 0x060006CC RID: 1740 RVA: 0x000206CF File Offset: 0x0001E8CF
			public static uint[] GetUIntHashTablePool()
			{
				if (LZ4Codec.HashTablePool.uintPool == null)
				{
					LZ4Codec.HashTablePool.uintPool = new uint[1024];
				}
				else
				{
					Array.Clear(LZ4Codec.HashTablePool.uintPool, 0, LZ4Codec.HashTablePool.uintPool.Length);
				}
				return LZ4Codec.HashTablePool.uintPool;
			}

			// Token: 0x060006CD RID: 1741 RVA: 0x00020700 File Offset: 0x0001E900
			public static int[] GetIntHashTablePool()
			{
				if (LZ4Codec.HashTablePool.intPool == null)
				{
					LZ4Codec.HashTablePool.intPool = new int[1024];
				}
				else
				{
					Array.Clear(LZ4Codec.HashTablePool.intPool, 0, LZ4Codec.HashTablePool.intPool.Length);
				}
				return LZ4Codec.HashTablePool.intPool;
			}

			// Token: 0x040002B1 RID: 689
			[ThreadStatic]
			private static ushort[] ushortPool;

			// Token: 0x040002B2 RID: 690
			[ThreadStatic]
			private static uint[] uintPool;

			// Token: 0x040002B3 RID: 691
			[ThreadStatic]
			private static int[] intPool;
		}
	}
}
