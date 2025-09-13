using System;
using System.Runtime.CompilerServices;

namespace MessagePack.Formatters
{
	// Token: 0x02000105 RID: 261
	public sealed class GenericEnumFormatter<T> : IMessagePackFormatter<T>, IMessagePackFormatter where T : Enum
	{
		// Token: 0x060005A0 RID: 1440 RVA: 0x0001AFB0 File Offset: 0x000191B0
		public unsafe GenericEnumFormatter()
		{
			switch (Type.GetTypeCode(typeof(T).GetEnumUnderlyingType()))
			{
			case TypeCode.SByte:
				this.serializer = delegate(ref MessagePackWriter writer, ref T value)
				{
					writer.Write(*Unsafe.As<T, sbyte>(ref value));
				};
				this.deserializer = delegate(ref MessagePackReader reader)
				{
					sbyte b = reader.ReadSByte();
					return *Unsafe.As<sbyte, T>(ref b);
				};
				return;
			case TypeCode.Byte:
				this.serializer = delegate(ref MessagePackWriter writer, ref T value)
				{
					writer.Write(*Unsafe.As<T, byte>(ref value));
				};
				this.deserializer = delegate(ref MessagePackReader reader)
				{
					byte b = reader.ReadByte();
					return *Unsafe.As<byte, T>(ref b);
				};
				return;
			case TypeCode.Int16:
				this.serializer = delegate(ref MessagePackWriter writer, ref T value)
				{
					writer.Write(*Unsafe.As<T, short>(ref value));
				};
				this.deserializer = delegate(ref MessagePackReader reader)
				{
					short num = reader.ReadInt16();
					return *Unsafe.As<short, T>(ref num);
				};
				return;
			case TypeCode.UInt16:
				this.serializer = delegate(ref MessagePackWriter writer, ref T value)
				{
					writer.Write(*Unsafe.As<T, ushort>(ref value));
				};
				this.deserializer = delegate(ref MessagePackReader reader)
				{
					ushort num = reader.ReadUInt16();
					return *Unsafe.As<ushort, T>(ref num);
				};
				return;
			case TypeCode.Int32:
				this.serializer = delegate(ref MessagePackWriter writer, ref T value)
				{
					writer.Write(*Unsafe.As<T, int>(ref value));
				};
				this.deserializer = delegate(ref MessagePackReader reader)
				{
					int num = reader.ReadInt32();
					return *Unsafe.As<int, T>(ref num);
				};
				return;
			case TypeCode.UInt32:
				this.serializer = delegate(ref MessagePackWriter writer, ref T value)
				{
					writer.Write(*Unsafe.As<T, uint>(ref value));
				};
				this.deserializer = delegate(ref MessagePackReader reader)
				{
					uint num = reader.ReadUInt32();
					return *Unsafe.As<uint, T>(ref num);
				};
				return;
			case TypeCode.Int64:
				this.serializer = delegate(ref MessagePackWriter writer, ref T value)
				{
					writer.Write(*Unsafe.As<T, long>(ref value));
				};
				this.deserializer = delegate(ref MessagePackReader reader)
				{
					long num = reader.ReadInt64();
					return *Unsafe.As<long, T>(ref num);
				};
				return;
			case TypeCode.UInt64:
				this.serializer = delegate(ref MessagePackWriter writer, ref T value)
				{
					writer.Write(*Unsafe.As<T, ulong>(ref value));
				};
				this.deserializer = delegate(ref MessagePackReader reader)
				{
					ulong num = reader.ReadUInt64();
					return *Unsafe.As<ulong, T>(ref num);
				};
				return;
			default:
				return;
			}
		}

		// Token: 0x060005A1 RID: 1441 RVA: 0x0001B258 File Offset: 0x00019458
		public void Serialize(ref MessagePackWriter writer, T value, MessagePackSerializerOptions options)
		{
			this.serializer(ref writer, ref value);
		}

		// Token: 0x060005A2 RID: 1442 RVA: 0x0001B268 File Offset: 0x00019468
		public T Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			return this.deserializer(ref reader);
		}

		// Token: 0x040001F0 RID: 496
		private readonly GenericEnumFormatter<T>.EnumSerialize serializer;

		// Token: 0x040001F1 RID: 497
		private readonly GenericEnumFormatter<T>.EnumDeserialize deserializer;

		// Token: 0x02000192 RID: 402
		// (Invoke) Token: 0x060007AA RID: 1962
		private delegate void EnumSerialize(ref MessagePackWriter writer, ref T value);

		// Token: 0x02000193 RID: 403
		// (Invoke) Token: 0x060007AE RID: 1966
		private delegate T EnumDeserialize(ref MessagePackReader reader);
	}
}
