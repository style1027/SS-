using System;
using System.Collections.Generic;
using System.IO;

namespace Engine.Serialization
{
	// Token: 0x020000A9 RID: 169
	public class BinaryInputArchive : InputArchive, IDisposable
	{
		// Token: 0x1700010A RID: 266
		// (get) Token: 0x06000809 RID: 2057 RVA: 0x0002AEB4 File Offset: 0x000290B4
		public Stream Stream
		{
			get
			{
				return this.m_reader.BaseStream;
			}
		}

		// Token: 0x0600080A RID: 2058 RVA: 0x0002AEC1 File Offset: 0x000290C1
		public BinaryInputArchive(Stream stream, int version = 0) : base(version)
		{
			this.m_reader = new EngineBinaryReader(stream, false);
		}

		// Token: 0x0600080B RID: 2059 RVA: 0x0002AEEB File Offset: 0x000290EB
		public void Dispose()
		{
			Utilities.Dispose<EngineBinaryReader>(ref this.m_reader);
		}

		// Token: 0x0600080C RID: 2060 RVA: 0x0002AEFA File Offset: 0x000290FA
		public override void Serialize(string name, ref sbyte value)
		{
			value = this.m_reader.ReadSByte();
		}

		// Token: 0x0600080D RID: 2061 RVA: 0x0002AF0A File Offset: 0x0002910A
		public override void Serialize(string name, ref byte value)
		{
			value = this.m_reader.ReadByte();
		}

		// Token: 0x0600080E RID: 2062 RVA: 0x0002AF1A File Offset: 0x0002911A
		public override void Serialize(string name, ref short value)
		{
			value = this.m_reader.ReadInt16();
		}

		// Token: 0x0600080F RID: 2063 RVA: 0x0002AF2A File Offset: 0x0002912A
		public override void Serialize(string name, ref ushort value)
		{
			value = this.m_reader.ReadUInt16();
		}

		// Token: 0x06000810 RID: 2064 RVA: 0x0002AF3C File Offset: 0x0002913C
		public override void Serialize(string name, ref int value)
		{
			bool use7BitInts = this.Use7BitInts;
			if (use7BitInts)
			{
				value = this.m_reader.Read7BitEncodedInt();
			}
			else
			{
				value = this.m_reader.ReadInt32();
			}
		}

		// Token: 0x06000811 RID: 2065 RVA: 0x0002AF74 File Offset: 0x00029174
		public override void Serialize(string name, ref uint value)
		{
			value = this.m_reader.ReadUInt32();
		}

		// Token: 0x06000812 RID: 2066 RVA: 0x0002AF84 File Offset: 0x00029184
		public override void Serialize(string name, ref long value)
		{
			value = this.m_reader.ReadInt64();
		}

		// Token: 0x06000813 RID: 2067 RVA: 0x0002AF94 File Offset: 0x00029194
		public override void Serialize(string name, ref ulong value)
		{
			value = this.m_reader.ReadUInt64();
		}

		// Token: 0x06000814 RID: 2068 RVA: 0x0002AFA4 File Offset: 0x000291A4
		public override void Serialize(string name, ref float value)
		{
			value = this.m_reader.ReadSingle();
		}

		// Token: 0x06000815 RID: 2069 RVA: 0x0002AFB4 File Offset: 0x000291B4
		public override void Serialize(string name, ref double value)
		{
			value = this.m_reader.ReadDouble();
		}

		// Token: 0x06000816 RID: 2070 RVA: 0x0002AFC4 File Offset: 0x000291C4
		public override void Serialize(string name, ref bool value)
		{
			value = this.m_reader.ReadBoolean();
		}

		// Token: 0x06000817 RID: 2071 RVA: 0x0002AFD4 File Offset: 0x000291D4
		public override void Serialize(string name, ref char value)
		{
			value = this.m_reader.ReadChar();
		}

		// Token: 0x06000818 RID: 2072 RVA: 0x0002AFE4 File Offset: 0x000291E4
		public override void Serialize(string name, ref string value)
		{
			value = this.m_reader.ReadString();
		}

		// Token: 0x06000819 RID: 2073 RVA: 0x0002AFF4 File Offset: 0x000291F4
		public override void Serialize(string name, ref byte[] value)
		{
			value = new byte[this.m_reader.Read7BitEncodedInt()];
			bool flag = this.m_reader.Read(value, 0, value.Length) != value.Length;
			if (flag)
			{
				throw new InvalidOperationException();
			}
		}

		// Token: 0x0600081A RID: 2074 RVA: 0x0002B03C File Offset: 0x0002923C
		public override void Serialize(string name, int length, ref byte[] value)
		{
			value = new byte[length];
			bool flag = this.m_reader.Read(value, 0, value.Length) != length;
			if (flag)
			{
				throw new InvalidOperationException();
			}
		}

		// Token: 0x0600081B RID: 2075 RVA: 0x0002B075 File Offset: 0x00029275
		public override void Serialize(string name, Type type, ref object value)
		{
			this.ReadObject(Archive.GetSerializeData(type, true), ref value);
		}

		// Token: 0x0600081C RID: 2076 RVA: 0x0002B088 File Offset: 0x00029288
		public override void SerializeCollection<T>(string name, ICollection<T> collection)
		{
			Archive.SerializeData serializeData = Archive.GetSerializeData(typeof(T), true);
			int value = 0;
			this.Serialize(null, ref value);
			for (int i = 0; i < value; i++)
			{
				object value2 = null;
				this.ReadObject(serializeData, ref value2);
				collection.Add((T)((object)value2));
			}
		}

		// Token: 0x0600081D RID: 2077 RVA: 0x0002B0E0 File Offset: 0x000292E0
		public override void SerializeDictionary<K, V>(string name, IDictionary<K, V> dictionary)
		{
			Archive.SerializeData serializeData = Archive.GetSerializeData(typeof(K), true);
			Archive.SerializeData serializeData2 = Archive.GetSerializeData(typeof(V), true);
			int value = 0;
			this.Serialize(null, ref value);
			for (int i = 0; i < value; i++)
			{
				object value2 = null;
				object value3 = null;
				this.ReadObject(serializeData, ref value2);
				V value4;
				bool flag = dictionary.TryGetValue((K)((object)value2), out value4);
				if (flag)
				{
					value3 = value4;
				}
				this.ReadObject(serializeData2, ref value3);
				dictionary.Add((K)((object)value2), (V)((object)value3));
			}
		}

		// Token: 0x0600081E RID: 2078 RVA: 0x0002B180 File Offset: 0x00029380
		protected override void ReadObjectInfo(out int objectId, out bool isReference, out Type runtimeType)
		{
			int value = 0;
			this.Serialize(null, ref value);
			objectId = value >> 3;
			isReference = ((value & 1) == 0);
			bool flag = (value & 2) != 0;
			if (flag)
			{
				int value2 = 0;
				this.Serialize(null, ref value2);
				bool flag2 = (value & 4) != 0;
				if (flag2)
				{
					string value3 = null;
					this.Serialize(null, ref value3);
					runtimeType = TypeCache.FindType(value3, false, true);
					this.m_typeIds.Add(value2, runtimeType);
				}
				else
				{
					runtimeType = this.m_typeIds[value2];
				}
			}
			else
			{
				runtimeType = null;
			}
		}

		// Token: 0x040003BC RID: 956
		private Dictionary<int, Type> m_typeIds = new Dictionary<int, Type>();

		// Token: 0x040003BD RID: 957
		private EngineBinaryReader m_reader;

		// Token: 0x040003BE RID: 958
		public bool Use7BitInts = true;
	}
}
