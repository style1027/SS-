using System;
using System.Collections.Generic;
using System.Globalization;
using System.Xml.Linq;

namespace Engine.Serialization
{
	// Token: 0x020000F9 RID: 249
	public class XmlOutputArchive : OutputArchive
	{
		// Token: 0x1700010E RID: 270
		// (get) Token: 0x06000985 RID: 2437 RVA: 0x0002F13E File Offset: 0x0002D33E
		// (set) Token: 0x06000986 RID: 2438 RVA: 0x0002F146 File Offset: 0x0002D346
		public XElement Node { get; private set; }

		// Token: 0x06000987 RID: 2439 RVA: 0x0002F14F File Offset: 0x0002D34F
		public XmlOutputArchive(string rootNodeName, int version = 0) : this(new XElement(rootNodeName), version)
		{
		}

		// Token: 0x06000988 RID: 2440 RVA: 0x0002F168 File Offset: 0x0002D368
		public XmlOutputArchive(XElement node, int version = 0) : base(version)
		{
			bool flag = node == null;
			if (flag)
			{
				throw new ArgumentNullException("node");
			}
			this.Node = node;
		}

		// Token: 0x06000989 RID: 2441 RVA: 0x0002F19A File Offset: 0x0002D39A
		public override void Serialize(string name, sbyte value)
		{
			this.Serialize(name, value.ToString(CultureInfo.InvariantCulture));
		}

		// Token: 0x0600098A RID: 2442 RVA: 0x0002F1B1 File Offset: 0x0002D3B1
		public override void Serialize(string name, byte value)
		{
			this.Serialize(name, value.ToString(CultureInfo.InvariantCulture));
		}

		// Token: 0x0600098B RID: 2443 RVA: 0x0002F1C8 File Offset: 0x0002D3C8
		public override void Serialize(string name, short value)
		{
			this.Serialize(name, value.ToString(CultureInfo.InvariantCulture));
		}

		// Token: 0x0600098C RID: 2444 RVA: 0x0002F1DF File Offset: 0x0002D3DF
		public override void Serialize(string name, ushort value)
		{
			this.Serialize(name, value.ToString(CultureInfo.InvariantCulture));
		}

		// Token: 0x0600098D RID: 2445 RVA: 0x0002F1F6 File Offset: 0x0002D3F6
		public override void Serialize(string name, int value)
		{
			this.Serialize(name, value.ToString(CultureInfo.InvariantCulture));
		}

		// Token: 0x0600098E RID: 2446 RVA: 0x0002F20D File Offset: 0x0002D40D
		public override void Serialize(string name, uint value)
		{
			this.Serialize(name, value.ToString(CultureInfo.InvariantCulture));
		}

		// Token: 0x0600098F RID: 2447 RVA: 0x0002F224 File Offset: 0x0002D424
		public override void Serialize(string name, long value)
		{
			this.Serialize(name, value.ToString(CultureInfo.InvariantCulture));
		}

		// Token: 0x06000990 RID: 2448 RVA: 0x0002F23B File Offset: 0x0002D43B
		public override void Serialize(string name, ulong value)
		{
			this.Serialize(name, value.ToString(CultureInfo.InvariantCulture));
		}

		// Token: 0x06000991 RID: 2449 RVA: 0x0002F252 File Offset: 0x0002D452
		public override void Serialize(string name, float value)
		{
			this.Serialize(name, value.ToString("R", CultureInfo.InvariantCulture));
		}

		// Token: 0x06000992 RID: 2450 RVA: 0x0002F26E File Offset: 0x0002D46E
		public override void Serialize(string name, double value)
		{
			this.Serialize(name, value.ToString("R", CultureInfo.InvariantCulture));
		}

		// Token: 0x06000993 RID: 2451 RVA: 0x0002F28A File Offset: 0x0002D48A
		public override void Serialize(string name, bool value)
		{
			this.Serialize(name, value ? "True" : "False");
		}

		// Token: 0x06000994 RID: 2452 RVA: 0x0002F2A4 File Offset: 0x0002D4A4
		public override void Serialize(string name, char value)
		{
			this.Serialize(name, value.ToString());
		}

		// Token: 0x06000995 RID: 2453 RVA: 0x0002F2B8 File Offset: 0x0002D4B8
		public override void Serialize(string name, string value)
		{
			bool flag = name == null;
			if (flag)
			{
				this.Node.SetValue(value ?? string.Empty);
			}
			else
			{
				this.Node.SetAttributeValue(name, value ?? string.Empty);
			}
		}

		// Token: 0x06000996 RID: 2454 RVA: 0x0002F306 File Offset: 0x0002D506
		public override void Serialize(string name, byte[] value)
		{
			this.Serialize(name, Convert.ToBase64String(value));
		}

		// Token: 0x06000997 RID: 2455 RVA: 0x0002F318 File Offset: 0x0002D518
		public override void Serialize(string name, int length, byte[] value)
		{
			bool flag = value.Length != length;
			if (flag)
			{
				throw new InvalidOperationException("Invalid fixed array length.");
			}
			this.Serialize(name, Convert.ToBase64String(value));
		}

		// Token: 0x06000998 RID: 2456 RVA: 0x0002F34D File Offset: 0x0002D54D
		public override void Serialize(string name, Type type, object value)
		{
			this.WriteObject(name, Archive.GetSerializeData(type, true), value);
		}

		// Token: 0x06000999 RID: 2457 RVA: 0x0002F360 File Offset: 0x0002D560
		public override void SerializeCollection<T>(string name, string itemName, IEnumerable<T> collection)
		{
			this.EnterNode(name);
			Archive.SerializeData serializeData = Archive.GetSerializeData(typeof(T), true);
			foreach (T item in collection)
			{
				this.EnterNode(itemName);
				this.WriteObject(null, serializeData, item);
				this.LeaveNode(itemName);
			}
			this.LeaveNode(name);
		}

		// Token: 0x0600099A RID: 2458 RVA: 0x0002F3E8 File Offset: 0x0002D5E8
		public override void SerializeDictionary<K, V>(string name, IDictionary<K, V> dictionary)
		{
			this.EnterNode(name);
			bool flag = typeof(K) == typeof(string);
			if (flag)
			{
				Archive.SerializeData serializeData = Archive.GetSerializeData(typeof(V), true);
				foreach (KeyValuePair<K, V> item in dictionary)
				{
					string name2 = item.Key as string;
					this.EnterNode(name2);
					this.WriteObject(null, serializeData, item.Value);
					this.LeaveNode(name2);
				}
			}
			else
			{
				Archive.SerializeData serializeData2 = Archive.GetSerializeData(typeof(K), true);
				Archive.SerializeData serializeData3 = Archive.GetSerializeData(typeof(V), true);
				foreach (KeyValuePair<K, V> item2 in dictionary)
				{
					this.EnterNode("e");
					this.WriteObject("k", serializeData2, item2.Key);
					this.WriteObject("v", serializeData3, item2.Value);
					this.LeaveNode("e");
				}
			}
			this.LeaveNode(name);
		}

		// Token: 0x0600099B RID: 2459 RVA: 0x0002F55C File Offset: 0x0002D75C
		protected override void WriteObjectInfo(int objectId, bool isReference, Type runtimeType)
		{
			if (isReference)
			{
				this.Node.SetAttributeValue("_ref", objectId.ToString(CultureInfo.InvariantCulture));
			}
			else
			{
				this.Node.SetAttributeValue("_def", objectId.ToString(CultureInfo.InvariantCulture));
				bool flag = runtimeType != null;
				if (flag)
				{
					this.Node.SetAttributeValue("_type", runtimeType.FullName);
				}
			}
		}

		// Token: 0x0600099C RID: 2460 RVA: 0x0002F5E0 File Offset: 0x0002D7E0
		private void WriteObject(string name, Archive.SerializeData staticSerializeData, object value)
		{
			bool isHumanReadableSupported = staticSerializeData.IsHumanReadableSupported;
			if (isHumanReadableSupported)
			{
				this.Serialize(name, (value != null) ? HumanReadableConverter.ConvertToString(value) : string.Empty);
			}
			else
			{
				this.EnterNode(name);
				base.WriteObject(staticSerializeData, value);
				this.LeaveNode(name);
			}
		}

		// Token: 0x0600099D RID: 2461 RVA: 0x0002F62C File Offset: 0x0002D82C
		private void EnterNode(string name)
		{
			bool flag = name != null;
			if (flag)
			{
				XElement xElement = new XElement(name);
				this.Node.Add(xElement);
				this.Node = xElement;
			}
		}

		// Token: 0x0600099E RID: 2462 RVA: 0x0002F668 File Offset: 0x0002D868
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
