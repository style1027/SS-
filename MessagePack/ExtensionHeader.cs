using System;

namespace MessagePack
{
	// Token: 0x02000011 RID: 17
	public struct ExtensionHeader : IEquatable<ExtensionHeader>
	{
		// Token: 0x17000018 RID: 24
		// (get) Token: 0x060000CE RID: 206 RVA: 0x00006817 File Offset: 0x00004A17
		// (set) Token: 0x060000CF RID: 207 RVA: 0x0000681F File Offset: 0x00004A1F
		public sbyte TypeCode { readonly get; private set; }

		// Token: 0x17000019 RID: 25
		// (get) Token: 0x060000D0 RID: 208 RVA: 0x00006828 File Offset: 0x00004A28
		// (set) Token: 0x060000D1 RID: 209 RVA: 0x00006830 File Offset: 0x00004A30
		public uint Length { readonly get; private set; }

		// Token: 0x060000D2 RID: 210 RVA: 0x00006839 File Offset: 0x00004A39
		public ExtensionHeader(sbyte typeCode, uint length)
		{
			this.TypeCode = typeCode;
			this.Length = length;
		}

		// Token: 0x060000D3 RID: 211 RVA: 0x00006849 File Offset: 0x00004A49
		public ExtensionHeader(sbyte typeCode, int length)
		{
			this.TypeCode = typeCode;
			this.Length = checked((uint)length);
		}

		// Token: 0x060000D4 RID: 212 RVA: 0x0000685A File Offset: 0x00004A5A
		public bool Equals(ExtensionHeader other)
		{
			return this.TypeCode == other.TypeCode && this.Length == other.Length;
		}
	}
}
