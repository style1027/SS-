using System;
using Engine;

namespace Game
{
	// Token: 0x020002EE RID: 750
	public class IntroCamera : BasePerspectiveCamera
	{
		// Token: 0x17000338 RID: 824
		// (get) Token: 0x060019A2 RID: 6562 RVA: 0x000EECF4 File Offset: 0x000ECEF4
		public override bool UsesMovementControls
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000339 RID: 825
		// (get) Token: 0x060019A3 RID: 6563 RVA: 0x000EECF7 File Offset: 0x000ECEF7
		public override bool IsEntityControlEnabled
		{
			get
			{
				return false;
			}
		}

		// Token: 0x1700033A RID: 826
		// (get) Token: 0x060019A4 RID: 6564 RVA: 0x000EECFA File Offset: 0x000ECEFA
		// (set) Token: 0x060019A5 RID: 6565 RVA: 0x000EED02 File Offset: 0x000ECF02
		public Vector3 CameraPosition { get; set; }

		// Token: 0x1700033B RID: 827
		// (get) Token: 0x060019A6 RID: 6566 RVA: 0x000EED0B File Offset: 0x000ECF0B
		// (set) Token: 0x060019A7 RID: 6567 RVA: 0x000EED13 File Offset: 0x000ECF13
		public Vector3 TargetPosition { get; set; }

		// Token: 0x1700033C RID: 828
		// (get) Token: 0x060019A8 RID: 6568 RVA: 0x000EED1C File Offset: 0x000ECF1C
		// (set) Token: 0x060019A9 RID: 6569 RVA: 0x000EED24 File Offset: 0x000ECF24
		public Vector3 TargetCameraPosition { get; set; }

		// Token: 0x1700033D RID: 829
		// (get) Token: 0x060019AA RID: 6570 RVA: 0x000EED2D File Offset: 0x000ECF2D
		// (set) Token: 0x060019AB RID: 6571 RVA: 0x000EED35 File Offset: 0x000ECF35
		public float Speed { get; set; }

		// Token: 0x060019AC RID: 6572 RVA: 0x000EED3E File Offset: 0x000ECF3E
		public IntroCamera(GameWidget gameWidget) : base(gameWidget)
		{
			this.Speed = 1f;
		}

		// Token: 0x060019AD RID: 6573 RVA: 0x000EED52 File Offset: 0x000ECF52
		public override void Activate(Camera previousCamera)
		{
			base.SetupPerspectiveCamera(previousCamera.ViewPosition, previousCamera.ViewDirection, previousCamera.ViewUp);
		}

		// Token: 0x060019AE RID: 6574 RVA: 0x000EED6C File Offset: 0x000ECF6C
		public override void Update(float dt)
		{
			float x = Vector3.Distance(this.TargetCameraPosition, this.CameraPosition);
			this.CameraPosition += MathUtils.Min(dt * this.Speed, x) * Vector3.Normalize(this.TargetCameraPosition - this.CameraPosition);
			base.SetupPerspectiveCamera(this.CameraPosition, this.TargetPosition - this.CameraPosition, Vector3.UnitY);
		}
	}
}
