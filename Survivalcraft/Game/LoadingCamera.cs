using System;
using Engine;

namespace Game
{
	// Token: 0x020002FC RID: 764
	public class LoadingCamera : BasePerspectiveCamera
	{
		// Token: 0x17000343 RID: 835
		// (get) Token: 0x060019E3 RID: 6627 RVA: 0x000F03F6 File Offset: 0x000EE5F6
		public override bool UsesMovementControls
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000344 RID: 836
		// (get) Token: 0x060019E4 RID: 6628 RVA: 0x000F03F9 File Offset: 0x000EE5F9
		public override bool IsEntityControlEnabled
		{
			get
			{
				return false;
			}
		}

		// Token: 0x060019E5 RID: 6629 RVA: 0x000F03FC File Offset: 0x000EE5FC
		public LoadingCamera(GameWidget gameWidget) : base(gameWidget)
		{
		}

		// Token: 0x060019E6 RID: 6630 RVA: 0x000F0405 File Offset: 0x000EE605
		public override void Activate(Camera previousCamera)
		{
			base.SetupPerspectiveCamera(previousCamera.ViewPosition, previousCamera.ViewDirection, previousCamera.ViewUp);
		}

		// Token: 0x060019E7 RID: 6631 RVA: 0x000F041F File Offset: 0x000EE61F
		public override void Update(float dt)
		{
			base.SetupPerspectiveCamera(base.GameWidget.PlayerData.SpawnPosition, Vector3.UnitX, Vector3.UnitY);
		}
	}
}
