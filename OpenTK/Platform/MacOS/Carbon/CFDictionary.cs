using System;

namespace OpenTK.Platform.MacOS.Carbon
{
	// Token: 0x02000B4B RID: 2891
	internal struct CFDictionary
	{
		// Token: 0x06005B07 RID: 23303 RVA: 0x000F6A34 File Offset: 0x000F4C34
		public CFDictionary(IntPtr reference)
		{
			this.dictionaryRef = reference;
		}

		// Token: 0x170004C3 RID: 1219
		// (get) Token: 0x06005B08 RID: 23304 RVA: 0x000F6A40 File Offset: 0x000F4C40
		// (set) Token: 0x06005B09 RID: 23305 RVA: 0x000F6A48 File Offset: 0x000F4C48
		public IntPtr Ref
		{
			get
			{
				return this.dictionaryRef;
			}
			set
			{
				this.dictionaryRef = value;
			}
		}

		// Token: 0x170004C4 RID: 1220
		// (get) Token: 0x06005B0A RID: 23306 RVA: 0x000F6A54 File Offset: 0x000F4C54
		public int Count
		{
			get
			{
				return CF.CFDictionaryGetCount(this.dictionaryRef);
			}
		}

		// Token: 0x06005B0B RID: 23307 RVA: 0x000F6A64 File Offset: 0x000F4C64
		public double GetNumberValue(string key)
		{
			IntPtr number = CF.CFDictionaryGetValue(this.dictionaryRef, CF.CFSTR(key));
			double result;
			CF.CFNumberGetValue(number, CF.CFNumberType.kCFNumberDoubleType, out result);
			return result;
		}

		// Token: 0x0400B725 RID: 46885
		private IntPtr dictionaryRef;
	}
}
