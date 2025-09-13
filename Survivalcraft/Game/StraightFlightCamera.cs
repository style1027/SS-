using System;
using Engine;

namespace Game
{
	// Token: 0x02000357 RID: 855
	public class StraightFlightCamera : BasePerspectiveCamera
	{
		// Token: 0x170003F9 RID: 1017
		// (get) Token: 0x06001C82 RID: 7298 RVA: 0x00100491 File Offset: 0x000FE691
		public override bool UsesMovementControls
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170003FA RID: 1018
		// (get) Token: 0x06001C83 RID: 7299 RVA: 0x00100494 File Offset: 0x000FE694
		public override bool IsEntityControlEnabled
		{
			get
			{
				return false;
			}
		}

		// Token: 0x06001C84 RID: 7300 RVA: 0x00100497 File Offset: 0x000FE697
		public StraightFlightCamera(GameWidget gameWidget) : base(gameWidget)
		{
		}

		// Token: 0x06001C85 RID: 7301 RVA: 0x001004A0 File Offset: 0x000FE6A0
		public override void Activate(Camera previousCamera)
		{
			this.m_position = previousCamera.ViewPosition;
			base.SetupPerspectiveCamera(this.m_position, previousCamera.ViewDirection, previousCamera.ViewUp);
		}

		// Token: 0x06001C86 RID: 7302 RVA: 0x001004C8 File Offset: 0x000FE6C8
		public override void Update(float dt)
		{
			Vector3 vector = 10f * (Vector3.UnitX + (float)MathUtils.Sin(0.20000000298023224 * Time.FrameStartTime) * Vector3.UnitZ);
			this.m_position.Y = 120f;
			this.m_position += vector * dt;
			base.SetupPerspectiveCamera(this.m_position, vector, Vector3.UnitY);
		}

		// Token: 0x040013ED RID: 5101
		public Vector3 m_position;
	}
}
