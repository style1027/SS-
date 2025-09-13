using System;
using System.Buffers;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Reflection;

namespace MessagePack.Formatters
{
	// Token: 0x02000110 RID: 272
	public class PrimitiveObjectFormatter : IMessagePackFormatter<object>, IMessagePackFormatter
	{
		// Token: 0x060005BF RID: 1471 RVA: 0x0001B9A9 File Offset: 0x00019BA9
		protected PrimitiveObjectFormatter()
		{
		}

		// Token: 0x060005C0 RID: 1472 RVA: 0x0001B9B1 File Offset: 0x00019BB1
		public static bool IsSupportedType(Type type, TypeInfo typeInfo, object value)
		{
			return value == null || PrimitiveObjectFormatter.TypeToJumpCode.ContainsKey(type) || typeInfo.IsEnum || value is IDictionary || value is ICollection;
		}

		// Token: 0x060005C1 RID: 1473 RVA: 0x0001B9E8 File Offset: 0x00019BE8
		public void Serialize(ref MessagePackWriter writer, object value, MessagePackSerializerOptions options)
		{
			if (value == null)
			{
				writer.WriteNil();
				return;
			}
			Type type = value.GetType();
			int num;
			if (!PrimitiveObjectFormatter.TypeToJumpCode.TryGetValue(type, out num))
			{
				if (type.GetTypeInfo().IsEnum)
				{
					Type underlyingType = Enum.GetUnderlyingType(type);
					switch (PrimitiveObjectFormatter.TypeToJumpCode[underlyingType])
					{
					case 2:
						writer.WriteInt8((sbyte)value);
						return;
					case 3:
						writer.WriteUInt8((byte)value);
						return;
					case 4:
						writer.WriteInt16((short)value);
						return;
					case 5:
						writer.WriteUInt16((ushort)value);
						return;
					case 6:
						writer.WriteInt32((int)value);
						return;
					case 7:
						writer.WriteUInt32((uint)value);
						return;
					case 8:
						writer.WriteInt64((long)value);
						return;
					case 9:
						writer.WriteUInt64((ulong)value);
						return;
					}
				}
				else
				{
					if (value is IDictionary)
					{
						IDictionary dictionary = value as IDictionary;
						writer.WriteMapHeader(dictionary.Count);
						foreach (object obj in dictionary)
						{
							DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
							this.Serialize(ref writer, dictionaryEntry.Key, options);
							this.Serialize(ref writer, dictionaryEntry.Value, options);
						}
						return;
					}
					if (value is ICollection)
					{
						ICollection collection = value as ICollection;
						writer.WriteArrayHeader(collection.Count);
						foreach (object value2 in collection)
						{
							this.Serialize(ref writer, value2, options);
						}
						return;
					}
				}
				throw new MessagePackSerializationException("Not supported primitive object resolver. type:" + type.Name);
			}
			switch (num)
			{
			case 0:
				writer.Write((bool)value);
				return;
			case 1:
				writer.Write((char)value);
				return;
			case 2:
				writer.WriteInt8((sbyte)value);
				return;
			case 3:
				writer.WriteUInt8((byte)value);
				return;
			case 4:
				writer.WriteInt16((short)value);
				return;
			case 5:
				writer.WriteUInt16((ushort)value);
				return;
			case 6:
				writer.WriteInt32((int)value);
				return;
			case 7:
				writer.WriteUInt32((uint)value);
				return;
			case 8:
				writer.WriteInt64((long)value);
				return;
			case 9:
				writer.WriteUInt64((ulong)value);
				return;
			case 10:
				writer.Write((float)value);
				return;
			case 11:
				writer.Write((double)value);
				return;
			case 12:
				writer.Write((DateTime)value);
				return;
			case 13:
				writer.Write((string)value);
				return;
			case 14:
				writer.Write((byte[])value);
				return;
			default:
				throw new MessagePackSerializationException("Not supported primitive object resolver. type:" + type.Name);
			}
		}

		// Token: 0x060005C2 RID: 1474 RVA: 0x0001BCF4 File Offset: 0x00019EF4
		public object Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			checked
			{
				switch (reader.NextMessagePackType)
				{
				case MessagePackType.Integer:
				{
					byte nextCode = reader.NextCode;
					if (nextCode >= 224 && nextCode <= 255)
					{
						return reader.ReadSByte();
					}
					if (nextCode >= 0 && nextCode <= 127)
					{
						return reader.ReadByte();
					}
					if (nextCode == 208)
					{
						return reader.ReadSByte();
					}
					if (nextCode == 209)
					{
						return reader.ReadInt16();
					}
					if (nextCode == 210)
					{
						return reader.ReadInt32();
					}
					if (nextCode == 211)
					{
						return reader.ReadInt64();
					}
					if (nextCode == 204)
					{
						return reader.ReadByte();
					}
					if (nextCode == 205)
					{
						return reader.ReadUInt16();
					}
					if (nextCode == 206)
					{
						return reader.ReadUInt32();
					}
					if (nextCode == 207)
					{
						return reader.ReadUInt64();
					}
					throw new MessagePackSerializationException(string.Format(CultureInfo.CurrentCulture, "Unrecognized primitive code 0x{0:x2} for integer type.", nextCode));
				}
				case MessagePackType.Nil:
					break;
				case MessagePackType.Boolean:
					return reader.ReadBoolean();
				case MessagePackType.Float:
					if (reader.NextCode == 202)
					{
						return reader.ReadSingle();
					}
					return reader.ReadDouble();
				case MessagePackType.String:
					return reader.ReadString();
				case MessagePackType.Binary:
				{
					if (reader.ReadBytes() == null)
					{
						return null;
					}
					ReadOnlySequence<byte>? readOnlySequence;
					ReadOnlySequence<byte> valueOrDefault = readOnlySequence.GetValueOrDefault();
					return valueOrDefault.ToArray<byte>();
				}
				case MessagePackType.Array:
				{
					int num = reader.ReadArrayHeader();
					if (num == 0)
					{
						return Array.Empty<object>();
					}
					IMessagePackFormatter<object> formatter = options.Resolver.GetFormatter<object>();
					object[] array = new object[num];
					options.Security.DepthStep(ref reader);
					try
					{
						for (int i = 0; i < num; i++)
						{
							array[i] = formatter.Deserialize(ref reader, options);
						}
					}
					finally
					{
						int depth = reader.Depth;
						reader.Depth = depth - 1;
					}
					return array;
				}
				case MessagePackType.Map:
				{
					int length = reader.ReadMapHeader();
					options.Security.DepthStep(ref reader);
					try
					{
						return this.DeserializeMap(ref reader, length, options);
					}
					finally
					{
						int depth = reader.Depth;
						reader.Depth = depth - 1;
					}
					break;
				}
				case MessagePackType.Extension:
				{
					ExtensionHeader header = reader.ReadExtensionFormatHeader();
					if (header.TypeCode == -1)
					{
						return reader.ReadDateTime(header);
					}
					throw new MessagePackSerializationException(string.Format(CultureInfo.CurrentCulture, "Extension type code 0x{0:x2} is not supported by the {1}.", header.TypeCode, "PrimitiveObjectFormatter"));
				}
				default:
					throw new MessagePackSerializationException(string.Format(CultureInfo.CurrentCulture, "Unrecognized code: 0x{0:X2}.", reader.NextCode));
				}
				reader.ReadNil();
				return null;
			}
		}

		// Token: 0x060005C3 RID: 1475 RVA: 0x0001BFB4 File Offset: 0x0001A1B4
		protected virtual object DeserializeMap(ref MessagePackReader reader, int length, MessagePackSerializerOptions options)
		{
			IMessagePackFormatter<object> formatter = options.Resolver.GetFormatter<object>();
			Dictionary<object, object> dictionary = new Dictionary<object, object>(length, options.Security.GetEqualityComparer<object>());
			checked
			{
				for (int i = 0; i < length; i++)
				{
					object key = formatter.Deserialize(ref reader, options);
					object value = formatter.Deserialize(ref reader, options);
					dictionary.Add(key, value);
				}
				return dictionary;
			}
		}

		// Token: 0x040001F8 RID: 504
		public static readonly IMessagePackFormatter<object> Instance = new PrimitiveObjectFormatter();

		// Token: 0x040001F9 RID: 505
		private static readonly Dictionary<Type, int> TypeToJumpCode = new Dictionary<Type, int>
		{
			{
				typeof(bool),
				0
			},
			{
				typeof(char),
				1
			},
			{
				typeof(sbyte),
				2
			},
			{
				typeof(byte),
				3
			},
			{
				typeof(short),
				4
			},
			{
				typeof(ushort),
				5
			},
			{
				typeof(int),
				6
			},
			{
				typeof(uint),
				7
			},
			{
				typeof(long),
				8
			},
			{
				typeof(ulong),
				9
			},
			{
				typeof(float),
				10
			},
			{
				typeof(double),
				11
			},
			{
				typeof(DateTime),
				12
			},
			{
				typeof(string),
				13
			},
			{
				typeof(byte[]),
				14
			}
		};
	}
}
