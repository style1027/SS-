using System;
using Engine;

namespace Game.NetWork
{
	// Token: 0x02000442 RID: 1090
	public class NetRotation : NetSimulate<Quaternion>
	{
		// Token: 0x06002530 RID: 9520 RVA: 0x00141ABC File Offset: 0x0013FCBC
		public NetRotation(Quaternion quaternion) : base(quaternion)
		{
			this.LerpFunc = new Func<Quaternion, Quaternion, float, Quaternion>(NetRotation.Lerp);
		}

		// Token: 0x06002531 RID: 9521 RVA: 0x00141AD7 File Offset: 0x0013FCD7
		public static Quaternion Lerp(Quaternion rotation, Quaternion target, float f)
		{
			if (f >= 1f)
			{
				return target;
			}
			return Quaternion.Lerp(rotation, target, f);
		}
	}
}
