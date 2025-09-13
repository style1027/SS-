using System;
using System.CodeDom.Compiler;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;

namespace SimpleJson
{
	// Token: 0x02000008 RID: 8
	[GeneratedCode("simple-json", "1.0.0")]
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class JsonObject : IDictionary<string, object>, ICollection<KeyValuePair<string, object>>, IEnumerable<KeyValuePair<string, object>>, IEnumerable
	{
		// Token: 0x17000001 RID: 1
		public object this[int index]
		{
			get
			{
				return JsonObject.GetAtIndex(this._members, index);
			}
		}

		// Token: 0x17000002 RID: 2
		// (get) Token: 0x06000054 RID: 84 RVA: 0x0000744C File Offset: 0x0000564C
		public ICollection<string> Keys
		{
			get
			{
				return this._members.Keys;
			}
		}

		// Token: 0x17000003 RID: 3
		// (get) Token: 0x06000055 RID: 85 RVA: 0x00007459 File Offset: 0x00005659
		public ICollection<object> Values
		{
			get
			{
				return this._members.Values;
			}
		}

		// Token: 0x17000004 RID: 4
		public object this[string key]
		{
			get
			{
				return this._members[key];
			}
			set
			{
				this._members[key] = value;
			}
		}

		// Token: 0x17000005 RID: 5
		// (get) Token: 0x06000058 RID: 88 RVA: 0x00007483 File Offset: 0x00005683
		public int Count
		{
			get
			{
				return this._members.Count;
			}
		}

		// Token: 0x17000006 RID: 6
		// (get) Token: 0x06000059 RID: 89 RVA: 0x00007490 File Offset: 0x00005690
		public bool IsReadOnly
		{
			get
			{
				return false;
			}
		}

		// Token: 0x0600005A RID: 90 RVA: 0x00007493 File Offset: 0x00005693
		public JsonObject()
		{
			this._members = new Dictionary<string, object>();
		}

		// Token: 0x0600005B RID: 91 RVA: 0x000074A6 File Offset: 0x000056A6
		public JsonObject(IEqualityComparer<string> comparer)
		{
			this._members = new Dictionary<string, object>(comparer);
		}

		// Token: 0x0600005C RID: 92 RVA: 0x000074BC File Offset: 0x000056BC
		internal static object GetAtIndex(IDictionary<string, object> obj, int index)
		{
			if (obj == null)
			{
				throw new ArgumentNullException("obj");
			}
			if (index >= obj.Count)
			{
				throw new ArgumentOutOfRangeException("index");
			}
			int num = 0;
			foreach (KeyValuePair<string, object> item in obj)
			{
				if (num++ == index)
				{
					return item.Value;
				}
			}
			return null;
		}

		// Token: 0x0600005D RID: 93 RVA: 0x00007538 File Offset: 0x00005738
		public void Add(string key, object value)
		{
			this._members.Add(key, value);
		}

		// Token: 0x0600005E RID: 94 RVA: 0x00007547 File Offset: 0x00005747
		public bool ContainsKey(string key)
		{
			return this._members.ContainsKey(key);
		}

		// Token: 0x0600005F RID: 95 RVA: 0x00007555 File Offset: 0x00005755
		public bool Remove(string key)
		{
			return this._members.Remove(key);
		}

		// Token: 0x06000060 RID: 96 RVA: 0x00007563 File Offset: 0x00005763
		public bool TryGetValue(string key, out object value)
		{
			return this._members.TryGetValue(key, out value);
		}

		// Token: 0x06000061 RID: 97 RVA: 0x00007572 File Offset: 0x00005772
		public void Add(KeyValuePair<string, object> item)
		{
			this._members.Add(item.Key, item.Value);
		}

		// Token: 0x06000062 RID: 98 RVA: 0x0000758D File Offset: 0x0000578D
		public void Clear()
		{
			this._members.Clear();
		}

		// Token: 0x06000063 RID: 99 RVA: 0x0000759A File Offset: 0x0000579A
		public bool Contains(KeyValuePair<string, object> item)
		{
			return this._members.ContainsKey(item.Key) && this._members[item.Key] == item.Value;
		}

		// Token: 0x06000064 RID: 100 RVA: 0x000075D0 File Offset: 0x000057D0
		public void CopyTo(KeyValuePair<string, object>[] array, int arrayIndex)
		{
			if (array == null)
			{
				throw new ArgumentNullException("array");
			}
			int num = this.Count;
			foreach (KeyValuePair<string, object> current in this)
			{
				array[arrayIndex++] = current;
				if (--num <= 0)
				{
					break;
				}
			}
		}

		// Token: 0x06000065 RID: 101 RVA: 0x00007640 File Offset: 0x00005840
		public bool Remove(KeyValuePair<string, object> item)
		{
			return this._members.Remove(item.Key);
		}

		// Token: 0x06000066 RID: 102 RVA: 0x00007654 File Offset: 0x00005854
		public IEnumerator<KeyValuePair<string, object>> GetEnumerator()
		{
			return this._members.GetEnumerator();
		}

		// Token: 0x06000067 RID: 103 RVA: 0x00007666 File Offset: 0x00005866
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this._members.GetEnumerator();
		}

		// Token: 0x06000068 RID: 104 RVA: 0x00007678 File Offset: 0x00005878
		public override string ToString()
		{
			return SimpleJson.SerializeObject(this);
		}

		// Token: 0x04000059 RID: 89
		public readonly Dictionary<string, object> _members;
	}
}
