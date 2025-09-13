using System;
using System.Collections.Generic;
using System.Globalization;
using System.Xml.Linq;

namespace Engine.Serialization
{
	// Token: 0x020000F8 RID: 248
	public class XmlInputArchive : InputArchive
	{
		// Token: 0x1700010D RID: 269
		// (get) Token: 0x0600096C RID: 2412 RVA: 0x0002E9AF File Offset: 0x0002CBAF
		// (set) Token: 0x0600096D RID: 2413 RVA: 0x0002E9B7 File Offset: 0x0002CBB7
		public XElement Node { get; private set; }

		// Token: 0x0600096E RID: 2414 RVA: 0x0002E9C0 File Offset: 0x0002CBC0
		public XmlInputArchive(XElement node, int version = 0) : base(version)
		{
			bool flag = node == null;
			if (flag)
			{
				throw new ArgumentNullException("node");
			}
			this.Node = node;
		}

		// Token: 0x0600096F RID: 2415 RVA: 0x0002E9F4 File Offset: 0x0002CBF4
		public override void Serialize(string name, ref sbyte value)
		{
			string value2 = null;
			this.Serialize(name, ref value2);
			value = sbyte.Parse(value2, CultureInfo.InvariantCulture);
		}

		// Token: 0x06000970 RID: 2416 RVA: 0x0002EA1C File Offset: 0x0002CC1C
		public override void Serialize(string name, ref byte value)
		{
			string value2 = null;
			this.Serialize(name, ref value2);
			value = byte.Parse(value2, CultureInfo.InvariantCulture);
		}

		// Token: 0x06000971 RID: 2417 RVA: 0x0002EA44 File Offset: 0x0002CC44
		public override void Serialize(string name, ref short value)
		{
			string value2 = null;
			this.Serialize(name, ref value2);
			value = short.Parse(value2, CultureInfo.InvariantCulture);
		}

		// Token: 0x06000972 RID: 2418 RVA: 0x0002EA6C File Offset: 0x0002CC6C
		public override void Serialize(string name, ref ushort value)
		{
			string value2 = null;
			this.Serialize(name, ref value2);
			value = ushort.Parse(value2, CultureInfo.InvariantCulture);
		}

		// Token: 0x06000973 RID: 2419 RVA: 0x0002EA94 File Offset: 0x0002CC94
		public override void Serialize(string name, ref int value)
		{
			string value2 = null;
			this.Serialize(name, ref value2);
			value = int.Parse(value2, CultureInfo.InvariantCulture);
		}

		// Token: 0x06000974 RID: 2420 RVA: 0x0002EABC File Offset: 0x0002CCBC
		public override void Serialize(string name, ref uint value)
		{
			string value2 = null;
			this.Serialize(name, ref value2);
			value = uint.Parse(value2, CultureInfo.InvariantCulture);
		}

		// Token: 0x06000975 RID: 2421 RVA: 0x0002EAE4 File Offset: 0x0002CCE4
		public override void Serialize(string name, ref long value)
		{
			string value2 = null;
			this.Serialize(name, ref value2);
			value = long.Parse(value2, CultureInfo.InvariantCulture);
		}

		// Token: 0x06000976 RID: 2422 RVA: 0x0002EB0C File Offset: 0x0002CD0C
		public override void Serialize(string name, ref ulong value)
		{
			string value2 = null;
			this.Serialize(name, ref value2);
			value = ulong.Parse(value2, CultureInfo.InvariantCulture);
		}

		// Token: 0x06000977 RID: 2423 RVA: 0x0002EB34 File Offset: 0x0002CD34
		public override void Serialize(string name, ref float value)
		{
			string value2 = null;
			this.Serialize(name, ref value2);
			value = float.Parse(value2, CultureInfo.InvariantCulture);
		}

		// Token: 0x06000978 RID: 2424 RVA: 0x0002EB5C File Offset: 0x0002CD5C
		public override void Serialize(string name, ref double value)
		{
			string value2 = null;
			this.Serialize(name, ref value2);
			value = double.Parse(value2, CultureInfo.InvariantCulture);
		}

		// Token: 0x06000979 RID: 2425 RVA: 0x0002EB84 File Offset: 0x0002CD84
		public override void Serialize(string name, ref bool value)
		{
			string value2 = null;
			this.Serialize(name, ref value2);
			bool flag = string.Equals(value2, "False", StringComparison.OrdinalIgnoreCase);
			if (flag)
			{
				value = false;
			}
			else
			{
				bool flag2 = string.Equals(value2, "True", StringComparison.OrdinalIgnoreCase);
				if (!flag2)
				{
					throw new InvalidOperationException("Cannot convert string \"" + value2 + "\" to a Boolean.");
				}
				value = true;
			}
		}

		// Token: 0x0600097A RID: 2426 RVA: 0x0002EBE0 File Offset: 0x0002CDE0
		public override void Serialize(string name, ref char value)
		{
			string value2 = null;
			this.Serialize(name, ref value2);
			bool flag = value2.Length == 1;
			if (flag)
			{
				value = value2[0];
				return;
			}
			throw new InvalidOperationException("Cannot convert string \"" + value2 + "\" to a Char.");
		}

		// Token: 0x0600097B RID: 2427 RVA: 0x0002EC2C File Offset: 0x0002CE2C
		public override void Serialize(string name, ref string value)
		{
			bool flag = name != null;
			if (flag)
			{
				XAttribute xAttribute = this.Node.Attribute(name);
				bool flag2 = xAttribute == null;
				if (flag2)
				{
					throw new InvalidOperationException("Required XML node \"" + name + "\" not found.");
				}
				value = xAttribute.Value;
			}
			else
			{
				value = this.Node.Value;
			}
		}

		// Token: 0x0600097C RID: 2428 RVA: 0x0002EC90 File Offset: 0x0002CE90
		public override void Serialize(string name, ref byte[] value)
		{
			string value2 = null;
			this.Serialize(name, ref value2);
			value = Convert.FromBase64String(value2);
		}

		// Token: 0x0600097D RID: 2429 RVA: 0x0002ECB4 File Offset: 0x0002CEB4
		public override void Serialize(string name, int length, ref byte[] value)
		{
			string value2 = null;
			this.Serialize(name, ref value2);
			value = Convert.FromBase64String(value2);
			bool flag = value.Length != length;
			if (flag)
			{
				throw new InvalidOperationException("Invalid fixed array length.");
			}
		}

		// Token: 0x0600097E RID: 2430 RVA: 0x0002ECF0 File Offset: 0x0002CEF0
		public override void Serialize(string name, Type type, ref object value)
		{
			this.ReadObject(name, Archive.GetSerializeData(type, true), ref value);
		}

		// Token: 0x0600097F RID: 2431 RVA: 0x0002ED04 File Offset: 0x0002CF04
		public override void SerializeCollection<T>(string name, ICollection<T> collection)
		{
			this.EnterNode(name);
			Archive.SerializeData serializeData = Archive.GetSerializeData(typeof(T), true);
			foreach (XElement node in this.Node.Elements())
			{
				XElement xelement = this.Node = node;
				object value = null;
				this.ReadObject(null, serializeData, ref value);
				collection.Add((T)((object)value));
				this.Node = this.Node.Parent;
			}
			this.LeaveNode(name);
		}

		// Token: 0x06000980 RID: 2432 RVA: 0x0002EDB4 File Offset: 0x0002CFB4
		public override void SerializeDictionary<K, V>(string name, IDictionary<K, V> dictionary)
		{
			this.EnterNode(name);
			Archive.SerializeData serializeData = Archive.GetSerializeData(typeof(K), true);
			Archive.SerializeData serializeData2 = Archive.GetSerializeData(typeof(V), true);
			bool flag = typeof(K) == typeof(string);
			if (flag)
			{
				foreach (XElement node in this.Node.Elements())
				{
					XElement xElement = this.Node = node;
					object localName = xElement.Name.LocalName;
					object value = null;
					V value2;
					bool flag2 = dictionary.TryGetValue((K)((object)localName), out value2);
					if (flag2)
					{
						value = value2;
						this.ReadObject(null, serializeData2, ref value);
					}
					else
					{
						this.ReadObject(null, serializeData2, ref value);
						dictionary.Add((K)((object)localName), (V)((object)value));
					}
					this.Node = this.Node.Parent;
				}
			}
			else
			{
				foreach (XElement node2 in this.Node.Elements())
				{
					XElement xelement = this.Node = node2;
					object value3 = null;
					object value4 = null;
					this.ReadObject("k", serializeData, ref value3);
					V value5;
					bool flag3 = dictionary.TryGetValue((K)((object)value3), out value5);
					if (flag3)
					{
						value4 = value5;
					}
					this.ReadObject("v", serializeData2, ref value4);
					dictionary.Add((K)((object)value3), (V)((object)value4));
					this.Node = this.Node.Parent;
				}
			}
			this.LeaveNode(name);
		}

		// Token: 0x06000981 RID: 2433 RVA: 0x0002EFB0 File Offset: 0x0002D1B0
		protected override void ReadObjectInfo(out int objectId, out bool isReference, out Type runtimeType)
		{
			XAttribute xAttribute = this.Node.Attribute("_ref");
			bool flag = xAttribute != null;
			if (flag)
			{
				runtimeType = null;
				isReference = true;
				objectId = int.Parse(xAttribute.Value);
			}
			else
			{
				XAttribute xAttribute2 = this.Node.Attribute("_def");
				bool flag2 = xAttribute2 != null;
				if (!flag2)
				{
					throw new InvalidOperationException("Required XML _ref/_def attribute not found.");
				}
				XAttribute xAttribute3 = this.Node.Attribute("_type");
				bool flag3 = xAttribute3 != null;
				if (flag3)
				{
					runtimeType = TypeCache.FindType(xAttribute3.Value, false, true);
				}
				else
				{
					runtimeType = null;
				}
				isReference = false;
				objectId = int.Parse(xAttribute2.Value);
			}
		}

		// Token: 0x06000982 RID: 2434 RVA: 0x0002F06C File Offset: 0x0002D26C
		private void ReadObject(string name, Archive.SerializeData staticSerializeData, ref object value)
		{
			bool isHumanReadableSupported = staticSerializeData.IsHumanReadableSupported;
			if (isHumanReadableSupported)
			{
				string value2 = null;
				this.Serialize(name, ref value2);
				value = HumanReadableConverter.ConvertFromString(staticSerializeData.Type, value2);
			}
			else
			{
				this.EnterNode(name);
				base.ReadObject(staticSerializeData, ref value);
				this.LeaveNode(name);
			}
		}

		// Token: 0x06000983 RID: 2435 RVA: 0x0002F0C0 File Offset: 0x0002D2C0
		private void EnterNode(string name)
		{
			bool flag = name != null;
			if (flag)
			{
				XElement xElement = this.Node.Element(name);
				bool flag2 = xElement == null;
				if (flag2)
				{
					throw new InvalidOperationException("XML element \"" + name + "\" not found.");
				}
				this.Node = xElement;
			}
		}

		// Token: 0x06000984 RID: 2436 RVA: 0x0002F114 File Offset: 0x0002D314
		private void LeaveNode(string name)
		{
			bool flag = name != null;
			if (flag)
			{
				this.Node = this.Node.Parent;
			}
		}
	}
}
