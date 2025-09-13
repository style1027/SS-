using System;
using Engine;

namespace Game
{
	// Token: 0x020000FA RID: 250
	public abstract class SignBlock : Block
	{
		// Token: 0x06000518 RID: 1304
		public abstract BlockMesh GetSignSurfaceBlockMesh(int data);

		// Token: 0x06000519 RID: 1305
		public abstract Vector3 GetSignSurfaceNormal(int data);
	}
}
