using System;
using System.Collections.Generic;

namespace Engine.Serialization
{
	// Token: 0x020000C8 RID: 200
	public abstract class InputArchive : Archive
	{
		// Token: 0x060008AC RID: 2220 RVA: 0x0002CC37 File Offset: 0x0002AE37
		protected InputArchive(int version) : base(version)
		{
		}

		// Token: 0x060008AD RID: 2221
		public abstract void Serialize(string name, ref sbyte value);

		// Token: 0x060008AE RID: 2222
		public abstract void Serialize(string name, ref byte value);

		// Token: 0x060008AF RID: 2223
		public abstract void Serialize(string name, ref short value);

		// Token: 0x060008B0 RID: 2224
		public abstract void Serialize(string name, ref ushort value);

		// Token: 0x060008B1 RID: 2225
		public abstract void Serialize(string name, ref int value);

		// Token: 0x060008B2 RID: 2226
		public abstract void Serialize(string name, ref uint value);

		// Token: 0x060008B3 RID: 2227
		public abstract void Serialize(string name, ref long value);

		// Token: 0x060008B4 RID: 2228
		public abstract void Serialize(string name, ref ulong value);

		// Token: 0x060008B5 RID: 2229
		public abstract void Serialize(string name, ref float value);

		// Token: 0x060008B6 RID: 2230
		public abstract void Serialize(string name, ref double value);

		// Token: 0x060008B7 RID: 2231
		public abstract void Serialize(string name, ref bool value);

		// Token: 0x060008B8 RID: 2232
		public abstract void Serialize(string name, ref char value);

		// Token: 0x060008B9 RID: 2233
		public abstract void Serialize(string name, ref string value);

		// Token: 0x060008BA RID: 2234
		public abstract void Serialize(string name, ref byte[] value);

		// Token: 0x060008BB RID: 2235
		public abstract void Serialize(string name, int length, ref byte[] value);

		// Token: 0x060008BC RID: 2236
		public abstract void Serialize(string name, Type type, ref object value);

		// Token: 0x060008BD RID: 2237
		public abstract void SerializeCollection<T>(string name, ICollection<T> collection);

		// Token: 0x060008BE RID: 2238
		public abstract void SerializeDictionary<K, V>(string name, IDictionary<K, V> dictionary);

		// Token: 0x060008BF RID: 2239 RVA: 0x0002CC50 File Offset: 0x0002AE50
		public void Serialize(string name, Type type, object value)
		{
			bool flag = value == null;
			if (flag)
			{
				throw new InvalidOperationException("Value cannot be null");
			}
			this.Serialize(name, type, ref value);
		}

		// Token: 0x060008C0 RID: 2240 RVA: 0x0002CC80 File Offset: 0x0002AE80
		public void Serialize<T>(string name, T value) where T : class
		{
			object value2 = value;
			this.Serialize(name, typeof(T), ref value2);
		}

		// Token: 0x060008C1 RID: 2241 RVA: 0x0002CCAC File Offset: 0x0002AEAC
		public void Serialize<T>(string name, ref T value)
		{
			object value2 = value;
			this.Serialize(name, typeof(T), ref value2);
			value = (T)((object)value2);
		}

		// Token: 0x060008C2 RID: 2242 RVA: 0x0002CCE8 File Offset: 0x0002AEE8
		public void Serialize<T>(string name, Action<T> setter)
		{
			T value = default(T);
			this.Serialize<T>(name, ref value);
			setter(value);
		}

		// Token: 0x060008C3 RID: 2243 RVA: 0x0002CD10 File Offset: 0x0002AF10
		public T Serialize<T>(string name)
		{
			T value = default(T);
			this.Serialize<T>(name, ref value);
			return value;
		}

		// Token: 0x060008C4 RID: 2244 RVA: 0x0002CD38 File Offset: 0x0002AF38
		public void Serialize(string name, Type type, Action<object> setter)
		{
			object value = null;
			this.Serialize(name, type, ref value);
			setter(value);
		}

		// Token: 0x060008C5 RID: 2245 RVA: 0x0002CD5C File Offset: 0x0002AF5C
		public object Serialize(string name, Type type)
		{
			object value = null;
			this.Serialize(name, type, ref value);
			return value;
		}

		// Token: 0x060008C6 RID: 2246 RVA: 0x0002CD7C File Offset: 0x0002AF7C
		public List<T> SerializeCollection<T>(string name)
		{
			List<T> list = new List<T>();
			this.SerializeCollection<T>(name, list);
			return list;
		}

		// Token: 0x060008C7 RID: 2247 RVA: 0x0002CDA0 File Offset: 0x0002AFA0
		public Dictionary<K, V> SerializeDictionary<K, V>(string name)
		{
			Dictionary<K, V> dictionary = new Dictionary<K, V>();
			this.SerializeDictionary<K, V>(name, dictionary);
			return dictionary;
		}

		// Token: 0x060008C8 RID: 2248
		protected abstract void ReadObjectInfo(out int objectId, out bool isReference, out Type runtimeType);

		// Token: 0x060008C9 RID: 2249 RVA: 0x0002CDC4 File Offset: 0x0002AFC4
		protected virtual void ReadObject(Archive.SerializeData staticSerializeData, ref object value)
		{
			bool flag = !staticSerializeData.UseObjectInfo || !base.UseObjectInfos;
			if (flag)
			{
				this.ReadObjectWithoutObjectInfo(staticSerializeData, ref value);
			}
			else
			{
				this.ReadObjectWithObjectInfo(staticSerializeData, ref value);
			}
		}

		// Token: 0x060008CA RID: 2250 RVA: 0x0002CE04 File Offset: 0x0002B004
		private void ReadObjectWithoutObjectInfo(Archive.SerializeData staticSerializeData, ref object value)
		{
			Type type = (value != null) ? value.GetType() : null;
			Archive.SerializeData serializeData = (!(type == null) && !(staticSerializeData.Type == type)) ? Archive.GetSerializeData(type, false) : staticSerializeData;
			bool flag = serializeData.AutoConstructObject && value == null;
			if (flag)
			{
				value = Activator.CreateInstance(serializeData.Type, true);
			}
			serializeData.Read(this, ref value);
		}

		// Token: 0x060008CB RID: 2251 RVA: 0x0002CE78 File Offset: 0x0002B078
		private void ReadObjectWithObjectInfo(Archive.SerializeData staticSerializeData, ref object value)
		{
			int objectId;
			bool isReference;
			Type runtimeType;
			this.ReadObjectInfo(out objectId, out isReference, out runtimeType);
			bool flag = objectId == 0;
			if (flag)
			{
				bool flag2 = value != null;
				if (flag2)
				{
					throw new InvalidOperationException("Serializing null reference into an existing object.");
				}
			}
			else
			{
				bool flag3 = isReference;
				if (flag3)
				{
					bool flag4 = value != null;
					if (flag4)
					{
						throw new InvalidOperationException("Serializing a reference into an existing object.");
					}
					value = this.m_objectById[objectId];
				}
				else
				{
					Type type = (value != null) ? value.GetType() : null;
					bool flag5 = !(type != null);
					Archive.SerializeData serializeData;
					if (flag5)
					{
						serializeData = ((!(runtimeType != null)) ? staticSerializeData : Archive.GetSerializeData(runtimeType, false));
					}
					else
					{
						bool flag6 = runtimeType != null && runtimeType != type;
						if (flag6)
						{
							throw new InvalidOperationException("Serialized object has different type than existing object.");
						}
						serializeData = Archive.GetSerializeData(type, false);
					}
					bool flag7 = serializeData.AutoConstructObject && value == null;
					if (flag7)
					{
						value = Activator.CreateInstance(serializeData.Type, true);
					}
					serializeData.Read(this, ref value);
					this.m_objectById.Add(objectId, value);
				}
			}
		}

		// Token: 0x040003C6 RID: 966
		private Dictionary<int, object> m_objectById = new Dictionary<int, object>();
	}
}
