using System;
using System.Collections.Generic;
using MessagePack.Formatters;

namespace MessagePack.Resolvers
{
	// Token: 0x02000048 RID: 72
	internal sealed class ForceSizePrimitiveObjectResolver : IFormatterResolver
	{
		// Token: 0x06000217 RID: 535 RVA: 0x0000BC3D File Offset: 0x00009E3D
		private ForceSizePrimitiveObjectResolver()
		{
		}

		// Token: 0x06000218 RID: 536 RVA: 0x0000BC45 File Offset: 0x00009E45
		public IMessagePackFormatter<T> GetFormatter<T>()
		{
			return ForceSizePrimitiveObjectResolver.FormatterCache<T>.Formatter;
		}

		/// <summary>
		/// The singleton instance that can be used.
		/// </summary>
		// Token: 0x04000123 RID: 291
		public static readonly ForceSizePrimitiveObjectResolver Instance = new ForceSizePrimitiveObjectResolver();

		/// <summary>
		/// A <see cref="T:MessagePack.MessagePackSerializerOptions" /> instance with this formatter pre-configured.
		/// </summary>
		// Token: 0x04000124 RID: 292
		public static readonly MessagePackSerializerOptions Options = new MessagePackSerializerOptions(ForceSizePrimitiveObjectResolver.Instance);

		// Token: 0x02000163 RID: 355
		private static class FormatterCache<T>
		{
			// Token: 0x040002AF RID: 687
			public static readonly IMessagePackFormatter<T> Formatter = (IMessagePackFormatter<T>)ForceSizePrimitiveObjectResolver.Helper.GetFormatter(typeof(T));
		}

		// Token: 0x02000164 RID: 356
		private static class Helper
		{
			// Token: 0x060006C9 RID: 1737 RVA: 0x00020484 File Offset: 0x0001E684
			public static object GetFormatter(Type type)
			{
				object result;
				if (!ForceSizePrimitiveObjectResolver.Helper.FormatterMap.TryGetValue(type, out result))
				{
					return null;
				}
				return result;
			}

			// Token: 0x040002B0 RID: 688
			private static readonly Dictionary<Type, object> FormatterMap = new Dictionary<Type, object>
			{
				{
					typeof(short),
					ForceInt16BlockFormatter.Instance
				},
				{
					typeof(int),
					ForceInt32BlockFormatter.Instance
				},
				{
					typeof(long),
					ForceInt64BlockFormatter.Instance
				},
				{
					typeof(ushort),
					ForceUInt16BlockFormatter.Instance
				},
				{
					typeof(uint),
					ForceUInt32BlockFormatter.Instance
				},
				{
					typeof(ulong),
					ForceUInt64BlockFormatter.Instance
				},
				{
					typeof(byte),
					ForceByteBlockFormatter.Instance
				},
				{
					typeof(sbyte),
					ForceSByteBlockFormatter.Instance
				},
				{
					typeof(short?),
					NullableForceInt16BlockFormatter.Instance
				},
				{
					typeof(int?),
					NullableForceInt32BlockFormatter.Instance
				},
				{
					typeof(long?),
					NullableForceInt64BlockFormatter.Instance
				},
				{
					typeof(ushort?),
					NullableForceUInt16BlockFormatter.Instance
				},
				{
					typeof(uint?),
					NullableForceUInt32BlockFormatter.Instance
				},
				{
					typeof(ulong?),
					NullableForceUInt64BlockFormatter.Instance
				},
				{
					typeof(byte?),
					NullableForceByteBlockFormatter.Instance
				},
				{
					typeof(sbyte?),
					NullableForceSByteBlockFormatter.Instance
				},
				{
					typeof(short[]),
					ForceInt16BlockArrayFormatter.Instance
				},
				{
					typeof(int[]),
					ForceInt32BlockArrayFormatter.Instance
				},
				{
					typeof(long[]),
					ForceInt64BlockArrayFormatter.Instance
				},
				{
					typeof(ushort[]),
					ForceUInt16BlockArrayFormatter.Instance
				},
				{
					typeof(uint[]),
					ForceUInt32BlockArrayFormatter.Instance
				},
				{
					typeof(ulong[]),
					ForceUInt64BlockArrayFormatter.Instance
				},
				{
					typeof(sbyte[]),
					ForceSByteBlockArrayFormatter.Instance
				}
			};
		}
	}
}
