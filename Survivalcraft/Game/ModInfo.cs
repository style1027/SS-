using System;
using System.Collections.Generic;

namespace Game
{
	// Token: 0x02000158 RID: 344
	public class ModInfo
	{
		// Token: 0x060006DB RID: 1755 RVA: 0x0002AD91 File Offset: 0x00028F91
		public override int GetHashCode()
		{
			return (this.PackageName + this.ApiVersion + this.Version).GetHashCode();
		}

		// Token: 0x060006DC RID: 1756 RVA: 0x0002ADAF File Offset: 0x00028FAF
		public override bool Equals(object obj)
		{
			return obj is ModInfo && obj.GetHashCode() == this.GetHashCode();
		}

		// Token: 0x04000350 RID: 848
		public string Name;

		// Token: 0x04000351 RID: 849
		public string Version;

		// Token: 0x04000352 RID: 850
		public string ApiVersion;

		// Token: 0x04000353 RID: 851
		public string Description;

		// Token: 0x04000354 RID: 852
		public string ScVersion;

		// Token: 0x04000355 RID: 853
		public string Link;

		// Token: 0x04000356 RID: 854
		public string Author;

		// Token: 0x04000357 RID: 855
		public string PackageName;

		// Token: 0x04000358 RID: 856
		public List<string> Dependencies = new List<string>();
	}
}
