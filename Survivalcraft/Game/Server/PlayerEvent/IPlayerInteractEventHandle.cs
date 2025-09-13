using System;
using Engine;

namespace Game.Server.PlayerEvent
{
	// Token: 0x02000415 RID: 1045
	public interface IPlayerInteractEventHandle
	{
		// Token: 0x170005D4 RID: 1492
		// (get) Token: 0x06002454 RID: 9300
		byte FirstLevel { get; }

		// Token: 0x06002455 RID: 9301
		bool Interact(ComponentPlayer componentPlayer, CellFace cellFace);

		// Token: 0x06002456 RID: 9302
		bool Use(ComponentPlayer componentPlayer, object raycast, int activeBlockValue);

		// Token: 0x06002457 RID: 9303
		bool Hit(ComponentPlayer componentPlayer, ComponentBody componentBody, Vector3 hitPoint, Vector3 hitDirection);

		// Token: 0x06002458 RID: 9304
		bool Aim(ComponentPlayer componentPlayer, int activeBlockValue, Ray3 aim, AimState state);
	}
}
