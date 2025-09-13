using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using System.Resources;
using System.Runtime.CompilerServices;

namespace Game.Properties
{
	// Token: 0x02000407 RID: 1031
	[GeneratedCode("System.Resources.Tools.StronglyTypedResourceBuilder", "16.0.0.0")]
	[DebuggerNonUserCode]
	[CompilerGenerated]
	internal class Resources
	{
		// Token: 0x060023EC RID: 9196 RVA: 0x0013CF49 File Offset: 0x0013B149
		internal Resources()
		{
		}

		// Token: 0x170005BB RID: 1467
		// (get) Token: 0x060023ED RID: 9197 RVA: 0x0013CF54 File Offset: 0x0013B154
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		internal static ResourceManager ResourceManager
		{
			get
			{
				if (Resources.resourceMan == null)
				{
					ResourceManager temp = new ResourceManager("Game.Properties.Resources", typeof(Resources).Assembly);
					Resources.resourceMan = temp;
				}
				return Resources.resourceMan;
			}
		}

		// Token: 0x170005BC RID: 1468
		// (get) Token: 0x060023EE RID: 9198 RVA: 0x0013CF8D File Offset: 0x0013B18D
		// (set) Token: 0x060023EF RID: 9199 RVA: 0x0013CF94 File Offset: 0x0013B194
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		internal static CultureInfo Culture
		{
			get
			{
				return Resources.resourceCulture;
			}
			set
			{
				Resources.resourceCulture = value;
			}
		}

		// Token: 0x040018B7 RID: 6327
		public static ResourceManager resourceMan;

		// Token: 0x040018B8 RID: 6328
		public static CultureInfo resourceCulture;
	}
}
