using System;

namespace MessagePack
{
	// Token: 0x02000006 RID: 6
	[AttributeUsage(AttributeTargets.Class | AttributeTargets.Interface, AllowMultiple = true, Inherited = false)]
	public class UnionAttribute : Attribute
	{
		/// <summary>
		/// Gets the distinguishing value that identifies a particular subtype.
		/// </summary>
		// Token: 0x17000004 RID: 4
		// (get) Token: 0x0600000C RID: 12 RVA: 0x000020D3 File Offset: 0x000002D3
		// (set) Token: 0x0600000D RID: 13 RVA: 0x000020DB File Offset: 0x000002DB
		public int Key { get; private set; }

		/// <summary>
		/// Gets the derived or implementing type.
		/// </summary>
		// Token: 0x17000005 RID: 5
		// (get) Token: 0x0600000E RID: 14 RVA: 0x000020E4 File Offset: 0x000002E4
		// (set) Token: 0x0600000F RID: 15 RVA: 0x000020EC File Offset: 0x000002EC
		public Type SubType { get; private set; }

		/// <summary>
		/// Initializes a new instance of the <see cref="T:MessagePack.UnionAttribute" /> class.
		/// </summary>
		/// <param name="key">The distinguishing value that identifies a particular subtype.</param>
		/// <param name="subType">The derived or implementing type.</param>
		// Token: 0x06000010 RID: 16 RVA: 0x000020F5 File Offset: 0x000002F5
		public UnionAttribute(int key, Type subType)
		{
			this.Key = key;
			this.SubType = subType;
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:MessagePack.UnionAttribute" /> class.
		/// </summary>
		/// <param name="key">The distinguishing value that identifies a particular subtype.</param>
		/// <param name="subType">The full name (should be assembly qualified) of the derived or implementing type.</param>
		// Token: 0x06000011 RID: 17 RVA: 0x0000210B File Offset: 0x0000030B
		public UnionAttribute(int key, string subType)
		{
			this.Key = key;
			this.SubType = Type.GetType(subType, true);
		}
	}
}
