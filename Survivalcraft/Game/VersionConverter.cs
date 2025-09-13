using System;
using System.Xml.Linq;

namespace Game
{
	// Token: 0x02000382 RID: 898
	public abstract class VersionConverter
	{
		// Token: 0x17000410 RID: 1040
		// (get) Token: 0x06001E0B RID: 7691
		public abstract string SourceVersion { get; }

		// Token: 0x17000411 RID: 1041
		// (get) Token: 0x06001E0C RID: 7692
		public abstract string TargetVersion { get; }

		// Token: 0x06001E0D RID: 7693
		public abstract void ConvertProjectXml(XElement projectNode);

		// Token: 0x06001E0E RID: 7694
		public abstract void ConvertWorld(string directoryName);
	}
}
