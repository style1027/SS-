using System;
using Engine;

namespace Game
{
	// Token: 0x02000088 RID: 136
	public interface IMovingBlockSet
	{
		// Token: 0x1700000F RID: 15
		// (get) Token: 0x06000333 RID: 819
		Vector3 Position { get; }

		// Token: 0x17000010 RID: 16
		// (get) Token: 0x06000334 RID: 820
		string Id { get; }

		// Token: 0x17000011 RID: 17
		// (get) Token: 0x06000335 RID: 821
		object Tag { get; }

		// Token: 0x17000012 RID: 18
		// (get) Token: 0x06000336 RID: 822
		Vector3 CurrentVelocity { get; }

		// Token: 0x17000013 RID: 19
		// (get) Token: 0x06000337 RID: 823
		ReadOnlyList<MovingBlock> Blocks { get; }

		// Token: 0x06000338 RID: 824
		BoundingBox BoundingBox(bool extendToFillCells);

		// Token: 0x06000339 RID: 825
		void SetBlock(Point3 offset, int value);

		// Token: 0x0600033A RID: 826
		void Stop();
	}
}
