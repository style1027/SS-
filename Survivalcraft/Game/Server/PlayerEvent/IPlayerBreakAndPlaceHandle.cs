using System;
using Engine;

namespace Game.Server.PlayerEvent
{
	// Token: 0x02000419 RID: 1049
	public interface IPlayerBreakAndPlaceHandle
	{
		// Token: 0x170005D6 RID: 1494
		// (get) Token: 0x06002468 RID: 9320
		byte FirstLevel { get; }

		// Token: 0x06002469 RID: 9321
		bool PlayerPlaceEvent(ComponentPlayer componentPlayer, Point3 point, int placeBlockValue);

		// Token: 0x0600246A RID: 9322
		bool PlayerBreakEvent(ComponentPlayer componentPlayer, Point3 point, int digBlockValue, int toolLevel);
	}
}
