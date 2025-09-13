using System;
using Engine;
using Engine.Graphics;
using Engine.Input;

namespace Game
{
	// Token: 0x0200029E RID: 670
	public class DebugCamera : BasePerspectiveCamera
	{
		// Token: 0x170002F7 RID: 759
		// (get) Token: 0x060017F8 RID: 6136 RVA: 0x000E0EB3 File Offset: 0x000DF0B3
		public override bool UsesMovementControls
		{
			get
			{
				return true;
			}
		}

		// Token: 0x170002F8 RID: 760
		// (get) Token: 0x060017F9 RID: 6137 RVA: 0x000E0EB6 File Offset: 0x000DF0B6
		public override bool IsEntityControlEnabled
		{
			get
			{
				return true;
			}
		}

		// Token: 0x060017FA RID: 6138 RVA: 0x000E0EB9 File Offset: 0x000DF0B9
		public DebugCamera(GameWidget gameWidget) : base(gameWidget)
		{
		}

		// Token: 0x060017FB RID: 6139 RVA: 0x000E0ECD File Offset: 0x000DF0CD
		public override void Activate(Camera previousCamera)
		{
			this.m_position = previousCamera.ViewPosition;
			this.m_direction = previousCamera.ViewDirection;
			base.SetupPerspectiveCamera(this.m_position, this.m_direction, Vector3.UnitY);
		}

		// Token: 0x060017FC RID: 6140 RVA: 0x000E0F00 File Offset: 0x000DF100
		public override void Update(float dt)
		{
			dt = MathUtils.Min(dt, 0.1f);
			Vector3 zero = Vector3.Zero;
			Vector2 vector;
			bool num;
			bool flag;
			if (base.GameWidget.PlayerData.ComponentPlayer != null)
			{
				PlayerInput i = base.GameWidget.PlayerData.ComponentPlayer.ComponentInput.PlayerInput;
				zero = i.CameraMove;
				vector = new Vector2(i.CameraLook.X, i.CameraLook.Y);
				num = i.ToggleSneak;
				flag = i.Jump;
			}
			else
			{
				if (Keyboard.IsKeyDown(Key.A))
				{
					zero.X = -1f;
				}
				if (Keyboard.IsKeyDown(Key.D))
				{
					zero.X = 1f;
				}
				if (Keyboard.IsKeyDown(Key.W))
				{
					zero.Z = 1f;
				}
				if (Keyboard.IsKeyDown(Key.S))
				{
					zero.Z = -1f;
				}
				vector = 0.03f * new Vector2((float)Mouse.MouseMovement.X, (float)(-(float)Mouse.MouseMovement.Y));
				num = Keyboard.IsKeyDown(Key.Shift);
				flag = Keyboard.IsKeyDown(Key.Control);
			}
			Vector3 direction = this.m_direction;
			Vector3 unitY = Vector3.UnitY;
			Vector3 vector2 = Vector3.Normalize(Vector3.Cross(direction, unitY));
			float num2 = 8f;
			if (num)
			{
				num2 *= 10f;
			}
			if (flag)
			{
				num2 /= 10f;
			}
			Vector3 zero2 = Vector3.Zero;
			zero2 += num2 * zero.X * vector2;
			zero2 += num2 * zero.Y * unitY;
			zero2 += num2 * zero.Z * direction;
			this.m_position += zero2 * dt;
			this.m_direction = Vector3.Transform(this.m_direction, Matrix.CreateFromAxisAngle(unitY, -4f * vector.X * dt));
			this.m_direction = Vector3.Transform(this.m_direction, Matrix.CreateFromAxisAngle(vector2, 4f * vector.Y * dt));
			base.SetupPerspectiveCamera(this.m_position, this.m_direction, Vector3.UnitY);
			Vector2 v = this.ViewportSize / 2f;
			FlatBatch2D flatBatch2D = this.PrimitivesRenderer2D.FlatBatch(0, DepthStencilState.None, null, null);
			int count = flatBatch2D.LineVertices.Count;
			flatBatch2D.QueueLine(v - new Vector2(5f, 0f), v + new Vector2(5f, 0f), 0f, Color.White);
			flatBatch2D.QueueLine(v - new Vector2(0f, 5f), v + new Vector2(0f, 5f), 0f, Color.White);
			flatBatch2D.TransformLines(this.ViewportMatrix, count, -1);
			this.PrimitivesRenderer2D.Flush(true, int.MaxValue);
		}

		// Token: 0x04000FFC RID: 4092
		public static string AmbientParameters = string.Empty;

		// Token: 0x04000FFD RID: 4093
		public static string PlantParameters = string.Empty;

		// Token: 0x04000FFE RID: 4094
		public Vector3 m_position;

		// Token: 0x04000FFF RID: 4095
		public Vector3 m_direction;

		// Token: 0x04001000 RID: 4096
		public PrimitivesRenderer2D PrimitivesRenderer2D = new PrimitivesRenderer2D();
	}
}
