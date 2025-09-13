using System;

namespace Game
{
	// Token: 0x020002C9 RID: 713
	public class FixedCamera : BasePerspectiveCamera
	{
		// Token: 0x17000312 RID: 786
		// (get) Token: 0x060018C2 RID: 6338 RVA: 0x000E70A1 File Offset: 0x000E52A1
		public override bool UsesMovementControls
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000313 RID: 787
		// (get) Token: 0x060018C3 RID: 6339 RVA: 0x000E70A4 File Offset: 0x000E52A4
		public override bool IsEntityControlEnabled
		{
			get
			{
				return true;
			}
		}

		// Token: 0x060018C4 RID: 6340 RVA: 0x000E70A7 File Offset: 0x000E52A7
		public FixedCamera(GameWidget gameWidget) : base(gameWidget)
		{
		}

		// Token: 0x060018C5 RID: 6341 RVA: 0x000E70B0 File Offset: 0x000E52B0
		public override void Activate(Camera previousCamera)
		{
			base.SetupPerspectiveCamera(previousCamera.ViewPosition, previousCamera.ViewDirection, previousCamera.ViewUp);
		}

		// Token: 0x060018C6 RID: 6342 RVA: 0x000E70CA File Offset: 0x000E52CA
		public override void Update(float dt)
		{
		}
	}
}
