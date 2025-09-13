using System;
using Engine;

namespace Game.NetWork
{
	// Token: 0x02000444 RID: 1092
	public class NetVector2 : NetSimulate<Vector2>
	{
		// Token: 0x06002535 RID: 9525 RVA: 0x00141B5F File Offset: 0x0013FD5F
		public NetVector2(Vector2 vector) : base(vector)
		{
			this.LerpFunc = delegate(Vector2 b, Vector2 e, float f)
			{
				if (f >= 1f)
				{
					return e;
				}
				return Vector2.Lerp(b, e, f);
			};
		}
	}
}
