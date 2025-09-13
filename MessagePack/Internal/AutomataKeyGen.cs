using System;
using System.Reflection;

namespace MessagePack.Internal
{
	/// <remarks>
	/// This is used by dynamically generated code. It can be made internal after we enable our dynamic assemblies to access internals.
	/// But that trick may require net46, so maybe we should leave this as public.
	/// </remarks>
	// Token: 0x02000050 RID: 80
	public static class AutomataKeyGen
	{
		// Token: 0x06000283 RID: 643 RVA: 0x0000F154 File Offset: 0x0000D354
		public unsafe static ulong GetKey(ref ReadOnlySpan<byte> span)
		{
			ulong result;
			if (span.Length >= 8)
			{
				result = SafeBitConverter.ToUInt64(span);
				span = span.Slice(8);
			}
			else
			{
				switch (span.Length)
				{
				case 1:
					result = (ulong)(*span[0]);
					span = span.Slice(1);
					break;
				case 2:
					result = (ulong)SafeBitConverter.ToUInt16(span);
					span = span.Slice(2);
					break;
				case 3:
				{
					ulong num = (ulong)(*span[0]);
					ushort num2 = SafeBitConverter.ToUInt16(span.Slice(1));
					result = (num | (ulong)num2 << 8);
					span = span.Slice(3);
					break;
				}
				case 4:
					result = (ulong)SafeBitConverter.ToUInt32(span);
					span = span.Slice(4);
					break;
				case 5:
				{
					ulong num3 = (ulong)(*span[0]);
					uint num4 = SafeBitConverter.ToUInt32(span.Slice(1));
					result = (num3 | (ulong)num4 << 8);
					span = span.Slice(5);
					break;
				}
				case 6:
				{
					ulong num5 = (ulong)SafeBitConverter.ToUInt16(span);
					ulong num6 = (ulong)SafeBitConverter.ToUInt32(span.Slice(2));
					result = (num5 | num6 << 16);
					span = span.Slice(6);
					break;
				}
				case 7:
				{
					ulong num7 = (ulong)(*span[0]);
					ushort num8 = SafeBitConverter.ToUInt16(span.Slice(1));
					uint num9 = SafeBitConverter.ToUInt32(span.Slice(3));
					result = (num7 | (ulong)num8 << 8 | (ulong)num9 << 24);
					span = span.Slice(7);
					break;
				}
				default:
					throw new MessagePackSerializationException("Not Supported Length");
				}
			}
			return result;
		}

		// Token: 0x0400014F RID: 335
		public static readonly MethodInfo GetKeyMethod = typeof(AutomataKeyGen).GetRuntimeMethod("GetKey", new Type[]
		{
			typeof(ReadOnlySpan<byte>).MakeByRefType()
		});
	}
}
