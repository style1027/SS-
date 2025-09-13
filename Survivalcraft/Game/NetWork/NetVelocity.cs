using System;
using Engine;

namespace Game.NetWork
{
	// Token: 0x02000445 RID: 1093
	public class NetVelocity : NetSimulate<Vector3>
	{
		// Token: 0x06002536 RID: 9526 RVA: 0x00141B8D File Offset: 0x0013FD8D
		public NetVelocity(Vector3 vector) : base(vector)
		{
			this.LerpFunc = delegate(Vector3 b, Vector3 e, float f)
			{
				if (f >= 1f)
				{
					return e;
				}
				return Vector3.Lerp(b, e, f);
			};
		}
	}
}
