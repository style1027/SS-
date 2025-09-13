using System;
using System.Collections.Generic;

namespace Engine.Serialization
{
	// Token: 0x020000D6 RID: 214
	public abstract class OutputArchive : Archive
	{
		// Token: 0x060008F1 RID: 2289 RVA: 0x0002D5DD File Offset: 0x0002B7DD
		protected OutputArchive(int version) : base(version)
		{
		}

		// Token: 0x060008F2 RID: 2290
		public abstract void Serialize(string name, sbyte value);

		// Token: 0x060008F3 RID: 2291
		public abstract void Serialize(string name, byte value);

		// Token: 0x060008F4 RID: 2292
		public abstract void Serialize(string name, short value);

		// Token: 0x060008F5 RID: 2293
		public abstract void Serialize(string name, ushort value);

		// Token: 0x060008F6 RID: 2294
		public abstract void Serialize(string name, int value);

		// Token: 0x060008F7 RID: 2295
		public abstract void Serialize(string name, uint value);

		// Token: 0x060008F8 RID: 2296
		public abstract void Serialize(string name, long value);

		// Token: 0x060008F9 RID: 2297
		public abstract void Serialize(string name, ulong value);

		// Token: 0x060008FA RID: 2298
		public abstract void Serialize(string name, float value);

		// Token: 0x060008FB RID: 2299
		public abstract void Serialize(string name, double value);

		// Token: 0x060008FC RID: 2300
		public abstract void Serialize(string name, bool value);

		// Token: 0x060008FD RID: 2301
		public abstract void Serialize(string name, char value);

		// Token: 0x060008FE RID: 2302
		public abstract void Serialize(string name, string value);

		// Token: 0x060008FF RID: 2303
		public abstract void Serialize(string name, byte[] value);

		// Token: 0x06000900 RID: 2304
		public abstract void Serialize(string name, int length, byte[] value);

		// Token: 0x06000901 RID: 2305
		public abstract void Serialize(string name, Type type, object value);

		// Token: 0x06000902 RID: 2306
		public abstract void SerializeCollection<T>(string name, string itemName, IEnumerable<T> collection);

		// Token: 0x06000903 RID: 2307
		public abstract void SerializeDictionary<K, V>(string name, IDictionary<K, V> dictionary);

		// Token: 0x06000904 RID: 2308 RVA: 0x0002D5FA File Offset: 0x0002B7FA
		public void Serialize<T>(string name, T value)
		{
			this.Serialize(name, typeof(T), value);
		}

		// Token: 0x06000905 RID: 2309
		protected abstract void WriteObjectInfo(int objectId, bool isReference, Type runtimeType);

		// Token: 0x06000906 RID: 2310 RVA: 0x0002D618 File Offset: 0x0002B818
		protected virtual void WriteObject(Archive.SerializeData staticSerializeData, object value)
		{
			bool flag = !staticSerializeData.UseObjectInfo || !base.UseObjectInfos;
			if (flag)
			{
				staticSerializeData.Write(this, value);
			}
			else
			{
				bool flag2 = value == null;
				if (flag2)
				{
					this.WriteObjectInfo(0, true, null);
				}
				else
				{
					int value2;
					bool flag3 = this.m_idByObject.TryGetValue(value, out value2);
					if (flag3)
					{
						this.WriteObjectInfo(value2, true, null);
					}
					else
					{
						int nextObjectId = this.m_nextObjectId;
						this.m_nextObjectId = nextObjectId + 1;
						value2 = nextObjectId;
						this.m_idByObject.Add(value, value2);
						Type type = value.GetType();
						bool flag4 = type == staticSerializeData.Type;
						if (flag4)
						{
							this.WriteObjectInfo(value2, false, null);
							staticSerializeData.Write(this, value);
						}
						else
						{
							Archive.SerializeData serializeData = Archive.GetSerializeData(type, false);
							this.WriteObjectInfo(value2, false, type);
							serializeData.Write(this, value);
						}
					}
				}
			}
		}

		// Token: 0x040003C7 RID: 967
		private int m_nextObjectId = 1;

		// Token: 0x040003C8 RID: 968
		private Dictionary<object, int> m_idByObject = new Dictionary<object, int>();
	}
}
