using System;
using Engine;

namespace Game.Server.Event
{
	// Token: 0x0200042D RID: 1069
	public interface IFireEventHandle
	{
		// Token: 0x170005E0 RID: 1504
		// (get) Token: 0x060024BC RID: 9404
		byte FirstLevel { get; }

		// Token: 0x060024BD RID: 9405
		bool Fire(Ray3 ray, ComponentMiner componentMiner);

		// Token: 0x060024BE RID: 9406
		bool FireTerrain(CellFace cellFace, ComponentMiner componentMiner);
	}
}
