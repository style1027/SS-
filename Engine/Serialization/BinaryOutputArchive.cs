using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace Engine.Serialization
{
	// Token: 0x020000AA RID: 170
	public class BinaryOutputArchive : OutputArchive, IDisposable
	{
		// Token: 0x1700010B RID: 267
		// (get) Token: 0x0600081F RID: 2079 RVA: 0x0002B20B File Offset: 0x0002940B
		public Stream Stream
		{
			get
			{
				return this.m_writer.BaseStream;
			}
		}

		// Token: 0x06000820 RID: 2080 RVA: 0x0002B218 File Offset: 0x00029418
		public BinaryOutputArchive(Stream stream, int version = 0) : base(version)
		{
			this.m_writer = new EngineBinaryWriter(stream, false);
		}

		// Token: 0x06000821 RID: 2081 RVA: 0x0002B242 File Offset: 0x00029442
		public void Dispose()
		{
			Utilities.Dispose<EngineBinaryWriter>(ref this.m_writer);
		}

		// Token: 0x06000822 RID: 2082 RVA: 0x0002B251 File Offset: 0x00029451
		public override void Serialize(string name, sbyte value)
		{
			this.m_writer.Write(value);
		}

		// Token: 0x06000823 RID: 2083 RVA: 0x0002B261 File Offset: 0x00029461
		public override void Serialize(string name, byte value)
		{
			this.m_writer.Write(value);
		}

		// Token: 0x06000824 RID: 2084 RVA: 0x0002B271 File Offset: 0x00029471
		public override void Serialize(string name, short value)
		{
			this.m_writer.Write(value);
		}

		// Token: 0x06000825 RID: 2085 RVA: 0x0002B281 File Offset: 0x00029481
		public override void Serialize(string name, ushort value)
		{
			this.m_writer.Write(value);
		}

		// Token: 0x06000826 RID: 2086 RVA: 0x0002B294 File Offset: 0x00029494
		public override void Serialize(string name, int value)
		{
			bool use7BitInts = this.Use7BitInts;
			if (use7BitInts)
			{
				this.m_writer.Write7BitEncodedInt(value);
			}
			else
			{
				this.m_writer.Write(value);
			}
		}

		// Token: 0x06000827 RID: 2087 RVA: 0x0002B2CC File Offset: 0x000294CC
		public override void Serialize(string name, uint value)
		{
			this.m_writer.Write(value);
		}

		// Token: 0x06000828 RID: 2088 RVA: 0x0002B2DC File Offset: 0x000294DC
		public override void Serialize(string name, long value)
		{
			this.m_writer.Write(value);
		}

		// Token: 0x06000829 RID: 2089 RVA: 0x0002B2EC File Offset: 0x000294EC
		public override void Serialize(string name, ulong value)
		{
			this.m_writer.Write(value);
		}

		// Token: 0x0600082A RID: 2090 RVA: 0x0002B2FC File Offset: 0x000294FC
		public override void Serialize(string name, float value)
		{
			this.m_writer.Write(value);
		}

		// Token: 0x0600082B RID: 2091 RVA: 0x0002B30C File Offset: 0x0002950C
		public override void Serialize(string name, double value)
		{
			this.m_writer.Write(value);
		}

		// Token: 0x0600082C RID: 2092 RVA: 0x0002B31C File Offset: 0x0002951C
		public override void Serialize(string name, bool value)
		{
			this.m_writer.Write(value);
		}

		// Token: 0x0600082D RID: 2093 RVA: 0x0002B32C File Offset: 0x0002952C
		public override void Serialize(string name, char value)
		{
			this.m_writer.Write(value);
		}

		// Token: 0x0600082E RID: 2094 RVA: 0x0002B33C File Offset: 0x0002953C
		public override void Serialize(string name, string value)
		{
			this.m_writer.Write(value ?? string.Empty);
		}

		// Token: 0x0600082F RID: 2095 RVA: 0x0002B355 File Offset: 0x00029555
		public override void Serialize(string name, byte[] value)
		{
			this.m_writer.Write7BitEncodedInt(value.Length);
			this.m_writer.Write(value);
		}

		// Token: 0x06000830 RID: 2096 RVA: 0x0002B374 File Offset: 0x00029574
		public override void Serialize(string name, int length, byte[] value)
		{
			bool flag = value.Length != length;
			if (flag)
			{
				throw new InvalidOperationException("Invalid fixed array length.");
			}
			this.m_writer.Write(value, 0, length);
		}

		// Token: 0x06000831 RID: 2097 RVA: 0x0002B3AA File Offset: 0x000295AA
		public override void Serialize(string name, Type type, object value)
		{
			this.WriteObject(Archive.GetSerializeData(type, true), value);
		}

		// Token: 0x06000832 RID: 2098 RVA: 0x0002B3BC File Offset: 0x000295BC
		public override void SerializeCollection<T>(string name, string itemName, IEnumerable<T> collection)
		{
			Archive.SerializeData serializeData = Archive.GetSerializeData(typeof(T), true);
			this.Serialize(null, collection.Count<T>());
			foreach (T item in collection)
			{
				this.WriteObject(serializeData, item);
			}
		}

		// Token: 0x06000833 RID: 2099 RVA: 0x0002B430 File Offset: 0x00029630
		public override void SerializeDictionary<K, V>(string name, IDictionary<K, V> dictionary)
		{
			Archive.SerializeData serializeData = Archive.GetSerializeData(typeof(K), true);
			Archive.SerializeData serializeData2 = Archive.GetSerializeData(typeof(V), true);
			this.Serialize(null, dictionary.Count<KeyValuePair<K, V>>());
			foreach (KeyValuePair<K, V> item in dictionary)
			{
				this.WriteObject(serializeData, item.Key);
				this.WriteObject(serializeData2, item.Value);
			}
		}

		// Token: 0x06000834 RID: 2100 RVA: 0x0002B4D0 File Offset: 0x000296D0
		protected override void WriteObjectInfo(int objectId, bool isReference, Type runtimeType)
		{
			if (isReference)
			{
				this.Serialize(null, objectId << 3);
			}
			else
			{
				bool flag = runtimeType != null;
				if (flag)
				{
					int value;
					bool flag2 = this.m_typeIds.TryGetValue(runtimeType, out value);
					if (flag2)
					{
						this.Serialize(null, 3 | objectId << 3);
						this.Serialize(null, value);
					}
					else
					{
						int nextTypeId = this.m_nextTypeId;
						this.m_nextTypeId = nextTypeId + 1;
						value = nextTypeId;
						this.Serialize(null, 7 | objectId << 3);
						this.Serialize(null, value);
						this.Serialize(null, runtimeType.FullName);
						this.m_typeIds.Add(runtimeType, value);
					}
				}
				else
				{
					this.Serialize(null, 1 | objectId << 3);
				}
			}
		}

		// Token: 0x040003BF RID: 959
		private int m_nextTypeId;

		// Token: 0x040003C0 RID: 960
		private Dictionary<Type, int> m_typeIds = new Dictionary<Type, int>();

		// Token: 0x040003C1 RID: 961
		private EngineBinaryWriter m_writer;

		// Token: 0x040003C2 RID: 962
		public bool Use7BitInts = true;
	}
}
