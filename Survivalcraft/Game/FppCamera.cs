using System;
using Engine;

namespace Game
{
	// Token: 0x020002CF RID: 719
	public class FppCamera : BasePerspectiveCamera
	{
		// Token: 0x17000316 RID: 790
		// (get) Token: 0x060018D1 RID: 6353 RVA: 0x000E76B0 File Offset: 0x000E58B0
		public override bool UsesMovementControls
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000317 RID: 791
		// (get) Token: 0x060018D2 RID: 6354 RVA: 0x000E76B3 File Offset: 0x000E58B3
		public override bool IsEntityControlEnabled
		{
			get
			{
				return true;
			}
		}

		// Token: 0x060018D3 RID: 6355 RVA: 0x000E76B6 File Offset: 0x000E58B6
		public FppCamera(GameWidget gameWidget) : base(gameWidget)
		{
		}

		// Token: 0x060018D4 RID: 6356 RVA: 0x000E76BF File Offset: 0x000E58BF
		public override void Activate(Camera previousCamera)
		{
			base.SetupPerspectiveCamera(previousCamera.ViewPosition, previousCamera.ViewDirection, previousCamera.ViewUp);
		}

		// Token: 0x060018D5 RID: 6357 RVA: 0x000E76DC File Offset: 0x000E58DC
		public override void Update(float dt)
		{
			if (base.GameWidget.Target != null)
			{
				if (base.Eye == null)
				{
					Matrix matrix = Matrix.CreateFromQuaternion(base.GameWidget.Target.ComponentCreatureModel.EyeRotation);
					matrix.Translation = base.GameWidget.Target.ComponentCreatureModel.EyePosition;
					base.SetupPerspectiveCamera(matrix.Translation, matrix.Forward, matrix.Up);
					return;
				}
				Vector3 translation = VrManager.HmdMatrix.Translation;
				Vector3 position = base.GameWidget.Target.ComponentBody.Position;
				float y = position.Y + MathUtils.Clamp(translation.Y, 0.2f, base.GameWidget.Target.ComponentBody.BoxSize.Y - 0.1f);
				Vector3 hmdMatrixYpr = VrManager.HmdMatrixYpr;
				Vector3 vector = base.GameWidget.Target.ComponentCreatureModel.EyeRotation.ToYawPitchRoll();
				float radians = vector.X - hmdMatrixYpr.X;
				Matrix identity = Matrix.Identity;
				identity.Translation = new Vector3(position.X, y, position.Z);
				identity.OrientationMatrix = VrManager.HmdMatrix * Matrix.CreateRotationY(radians);
				identity.OrientationMatrix *= Matrix.CreateFromAxisAngle(identity.OrientationMatrix.Forward, vector.Z);
				base.SetupPerspectiveCamera(identity.Translation, identity.Forward, identity.Up);
			}
		}
	}
}
