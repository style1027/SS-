using System;
using Engine;
using Engine.Input;

namespace Game
{
	// Token: 0x020002CC RID: 716
	public class FlyCamera : BasePerspectiveCamera
	{
		// Token: 0x17000314 RID: 788
		// (get) Token: 0x060018C8 RID: 6344 RVA: 0x000E70F2 File Offset: 0x000E52F2
		public override bool UsesMovementControls
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17000315 RID: 789
		// (get) Token: 0x060018C9 RID: 6345 RVA: 0x000E70F5 File Offset: 0x000E52F5
		public override bool IsEntityControlEnabled
		{
			get
			{
				return false;
			}
		}

		// Token: 0x060018CA RID: 6346 RVA: 0x000E70F8 File Offset: 0x000E52F8
		public FlyCamera(GameWidget gameWidget) : base(gameWidget)
		{
		}

		// Token: 0x060018CB RID: 6347 RVA: 0x000E7101 File Offset: 0x000E5301
		public override void Activate(Camera previousCamera)
		{
			this.m_position = previousCamera.ViewPosition;
			this.m_direction = previousCamera.ViewDirection;
			base.SetupPerspectiveCamera(this.m_position, this.m_direction, Vector3.UnitY);
		}

		// Token: 0x060018CC RID: 6348 RVA: 0x000E7134 File Offset: 0x000E5334
		public override void Update(float dt)
		{
			Vector3 vector = Vector3.Zero;
			Vector2 vector2 = Vector2.Zero;
			ComponentPlayer componentPlayer = base.GameWidget.PlayerData.ComponentPlayer;
			ComponentInput componentInput = (componentPlayer != null) ? componentPlayer.ComponentInput : null;
			if (componentInput != null)
			{
				vector = componentInput.PlayerInput.CameraMove * new Vector3(1f, 0f, 1f);
				vector2 = componentInput.PlayerInput.CameraLook;
			}
			bool num = Keyboard.IsKeyDown(Key.Shift);
			bool flag = Keyboard.IsKeyDown(Key.Control);
			Vector3 direction = this.m_direction;
			Vector3 unitY = Vector3.UnitY;
			Vector3 vector3 = Vector3.Normalize(Vector3.Cross(direction, unitY));
			float num2 = 10f;
			if (num)
			{
				num2 *= 5f;
			}
			if (flag)
			{
				num2 /= 5f;
			}
			Vector3 zero = Vector3.Zero;
			zero += num2 * vector.X * vector3;
			zero += num2 * vector.Y * unitY;
			zero += num2 * vector.Z * direction;
			this.m_rollSpeed = MathUtils.Lerp(this.m_rollSpeed, -1.5f * vector2.X, 3f * dt);
			this.m_rollAngle += this.m_rollSpeed * dt;
			this.m_rollAngle *= MathUtils.Pow(0.33f, dt);
			this.m_pitchSpeed = MathUtils.Lerp(this.m_pitchSpeed, -0.2f * vector2.Y, 3f * dt);
			this.m_pitchSpeed *= MathUtils.Pow(0.33f, dt);
			this.m_velocity += 1.5f * (zero - this.m_velocity) * dt;
			this.m_position += this.m_velocity * dt;
			this.m_direction = Vector3.Transform(this.m_direction, Matrix.CreateFromAxisAngle(unitY, 0.05f * this.m_rollAngle));
			this.m_direction = Vector3.Transform(this.m_direction, Matrix.CreateFromAxisAngle(vector3, 0.2f * this.m_pitchSpeed));
			Vector3 up = Vector3.TransformNormal(Vector3.UnitY, Matrix.CreateFromAxisAngle(this.m_direction, 0f - this.m_rollAngle));
			base.SetupPerspectiveCamera(this.m_position, this.m_direction, up);
		}

		// Token: 0x040010CF RID: 4303
		public Vector3 m_position;

		// Token: 0x040010D0 RID: 4304
		public Vector3 m_direction;

		// Token: 0x040010D1 RID: 4305
		public Vector3 m_velocity;

		// Token: 0x040010D2 RID: 4306
		public float m_rollSpeed;

		// Token: 0x040010D3 RID: 4307
		public float m_pitchSpeed;

		// Token: 0x040010D4 RID: 4308
		public float m_rollAngle;
	}
}
