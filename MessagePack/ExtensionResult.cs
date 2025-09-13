using System;
using System.Buffers;

namespace MessagePack
{
	// Token: 0x02000012 RID: 18
	public struct ExtensionResult
	{
		// Token: 0x060000D5 RID: 213 RVA: 0x0000687C File Offset: 0x00004A7C
		public ExtensionResult(sbyte typeCode, Memory<byte> data)
		{
			this.TypeCode = typeCode;
			this.Data = new ReadOnlySequence<byte>(data);
		}

		// Token: 0x060000D6 RID: 214 RVA: 0x00006896 File Offset: 0x00004A96
		public ExtensionResult(sbyte typeCode, ReadOnlySequence<byte> data)
		{
			this.TypeCode = typeCode;
			this.Data = data;
		}

		// Token: 0x1700001A RID: 26
		// (get) Token: 0x060000D7 RID: 215 RVA: 0x000068A6 File Offset: 0x00004AA6
		// (set) Token: 0x060000D8 RID: 216 RVA: 0x000068AE File Offset: 0x00004AAE
		public sbyte TypeCode { readonly get; private set; }

		// Token: 0x1700001B RID: 27
		// (get) Token: 0x060000D9 RID: 217 RVA: 0x000068B7 File Offset: 0x00004AB7
		// (set) Token: 0x060000DA RID: 218 RVA: 0x000068BF File Offset: 0x00004ABF
		public ReadOnlySequence<byte> Data { readonly get; private set; }

		// Token: 0x1700001C RID: 28
		// (get) Token: 0x060000DB RID: 219 RVA: 0x000068C8 File Offset: 0x00004AC8
		public ExtensionHeader Header
		{
			get
			{
				return new ExtensionHeader(this.TypeCode, checked((uint)this.Data.Length));
			}
		}
	}
}
