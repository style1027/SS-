using System;
using System.Collections;
using System.Collections.Generic;

namespace OpenTK.Platform
{
	// Token: 0x02000BA6 RID: 2982
	internal class DeviceCollection<T> : IEnumerable<T>, IEnumerable
	{
		// Token: 0x06005CA0 RID: 23712 RVA: 0x000FAE8C File Offset: 0x000F908C
		public IEnumerator<T> GetEnumerator()
		{
			return this.Devices.GetEnumerator();
		}

		// Token: 0x06005CA1 RID: 23713 RVA: 0x000FAEA0 File Offset: 0x000F90A0
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.GetEnumerator();
		}

		// Token: 0x06005CA2 RID: 23714 RVA: 0x000FAEA8 File Offset: 0x000F90A8
		public void Add(int id, T device)
		{
			if (!this.Map.ContainsKey(id))
			{
				int index = this.GetIndex();
				this.Map.Add(id, index);
			}
			this.Devices[this.Map[id]] = device;
		}

		// Token: 0x06005CA3 RID: 23715 RVA: 0x000FAEF0 File Offset: 0x000F90F0
		public void Remove(int id)
		{
			this.TryRemove(id);
		}

		// Token: 0x06005CA4 RID: 23716 RVA: 0x000FAEFC File Offset: 0x000F90FC
		public bool TryRemove(int id)
		{
			if (!this.Map.ContainsKey(id))
			{
				return false;
			}
			this.Devices[this.Map[id]] = default(T);
			this.Map.Remove(id);
			return true;
		}

		// Token: 0x06005CA5 RID: 23717 RVA: 0x000FAF48 File Offset: 0x000F9148
		public T FromIndex(int index)
		{
			if (index >= 0 && index < this.Devices.Count)
			{
				return this.Devices[index];
			}
			return default(T);
		}

		// Token: 0x06005CA6 RID: 23718 RVA: 0x000FAF80 File Offset: 0x000F9180
		public T FromHardwareId(int id)
		{
			if (this.Map.ContainsKey(id))
			{
				return this.FromIndex(this.Map[id]);
			}
			return default(T);
		}

		// Token: 0x1700050A RID: 1290
		// (get) Token: 0x06005CA7 RID: 23719 RVA: 0x000FAFB8 File Offset: 0x000F91B8
		public int Count
		{
			get
			{
				return this.Map.Count;
			}
		}

		// Token: 0x06005CA8 RID: 23720 RVA: 0x000FAFC8 File Offset: 0x000F91C8
		private int GetIndex()
		{
			for (int i = 0; i < this.Devices.Count; i++)
			{
				if (this.Devices[i] == null)
				{
					return i;
				}
			}
			this.Devices.Add(default(T));
			return this.Devices.Count - 1;
		}

		// Token: 0x0400B980 RID: 47488
		private readonly Dictionary<int, int> Map = new Dictionary<int, int>();

		// Token: 0x0400B981 RID: 47489
		private readonly List<T> Devices = new List<T>();
	}
}
