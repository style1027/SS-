using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;

namespace FluxJpeg.Core.Decoder
{
	// Token: 0x02000080 RID: 128
	internal class JpegScan
	{
		// Token: 0x170000C1 RID: 193
		// (get) Token: 0x060004AC RID: 1196 RVA: 0x0001AFCB File Offset: 0x000191CB
		public IList<JpegComponent> Components
		{
			get
			{
				return new ReadOnlyCollection<JpegComponent>(this.components);
			}
		}

		// Token: 0x170000C2 RID: 194
		// (get) Token: 0x060004AD RID: 1197 RVA: 0x0001AFD8 File Offset: 0x000191D8
		internal int MaxH
		{
			get
			{
				return this.maxH;
			}
		}

		// Token: 0x170000C3 RID: 195
		// (get) Token: 0x060004AE RID: 1198 RVA: 0x0001AFE0 File Offset: 0x000191E0
		internal int MaxV
		{
			get
			{
				return this.maxV;
			}
		}

		// Token: 0x060004AF RID: 1199 RVA: 0x0001AFE8 File Offset: 0x000191E8
		public void AddComponent(byte id, byte factorHorizontal, byte factorVertical, byte quantizationID, byte colorMode)
		{
			JpegComponent item = new JpegComponent(this, id, factorHorizontal, factorVertical, quantizationID, colorMode);
			this.components.Add(item);
			this.maxH = (int)this.components.Max((JpegComponent x) => x.factorH);
			this.maxV = (int)this.components.Max((JpegComponent x) => x.factorV);
		}

		// Token: 0x060004B0 RID: 1200 RVA: 0x0001B074 File Offset: 0x00019274
		public JpegComponent GetComponentById(byte Id)
		{
			return this.components.First((JpegComponent x) => x.component_id == Id);
		}

		// Token: 0x040002ED RID: 749
		private List<JpegComponent> components = new List<JpegComponent>();

		// Token: 0x040002EE RID: 750
		private int maxV;

		// Token: 0x040002EF RID: 751
		private int maxH;
	}
}
