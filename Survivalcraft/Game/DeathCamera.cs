using System;
using Engine;

namespace Game
{
	// Token: 0x0200029D RID: 669
	public class DeathCamera : BasePerspectiveCamera
	{
		// Token: 0x170002F5 RID: 757
		// (get) Token: 0x060017F2 RID: 6130 RVA: 0x000E0B58 File Offset: 0x000DED58
		public override bool UsesMovementControls
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170002F6 RID: 758
		// (get) Token: 0x060017F3 RID: 6131 RVA: 0x000E0B5B File Offset: 0x000DED5B
		public override bool IsEntityControlEnabled
		{
			get
			{
				return false;
			}
		}

		// Token: 0x060017F4 RID: 6132 RVA: 0x000E0B5E File Offset: 0x000DED5E
		public DeathCamera(GameWidget gameWidget) : base(gameWidget)
		{
		}

		// Token: 0x060017F5 RID: 6133 RVA: 0x000E0B68 File Offset: 0x000DED68
		public override void Activate(Camera previousCamera)
		{
			this.m_position = previousCamera.ViewPosition;
			ComponentCreature target = base.GameWidget.Target;
			Vector3 vector = (target != null) ? target.ComponentBody.BoundingBox.Center() : this.m_position;
			this.m_bestPosition = new Vector3?(this.FindBestCameraPosition(vector, 6f));
			base.SetupPerspectiveCamera(this.m_position, vector - this.m_position, Vector3.UnitY);
			ComponentPlayer componentPlayer = base.GameWidget.Target as ComponentPlayer;
			if (componentPlayer != null && componentPlayer.ComponentInput.IsControlledByVr && this.m_bestPosition != null)
			{
				Vector3 vector2 = Matrix.CreateWorld(Vector3.Zero, vector - this.m_bestPosition.Value, Vector3.UnitY).ToYawPitchRoll();
				this.m_vrDeltaYaw = vector2.X - VrManager.HmdMatrixYpr.X;
			}
		}

		// Token: 0x060017F6 RID: 6134 RVA: 0x000E0C50 File Offset: 0x000DEE50
		public override void Update(float dt)
		{
			ComponentCreature target = base.GameWidget.Target;
			Vector3 v = (target != null) ? target.ComponentBody.BoundingBox.Center() : this.m_position;
			if (this.m_bestPosition != null)
			{
				if (Vector3.Distance(this.m_bestPosition.Value, this.m_position) > 20f)
				{
					this.m_position = this.m_bestPosition.Value;
				}
				this.m_position += 1.5f * dt * (this.m_bestPosition.Value - this.m_position);
			}
			if (base.Eye == null)
			{
				base.SetupPerspectiveCamera(this.m_position, v - this.m_position, Vector3.UnitY);
				return;
			}
			Matrix identity = Matrix.Identity;
			identity.Translation = this.m_position;
			identity.OrientationMatrix = VrManager.HmdMatrix * Matrix.CreateRotationY(this.m_vrDeltaYaw);
			base.SetupPerspectiveCamera(identity.Translation, identity.Forward, identity.Up);
		}

		// Token: 0x060017F7 RID: 6135 RVA: 0x000E0D70 File Offset: 0x000DEF70
		public Vector3 FindBestCameraPosition(Vector3 targetPosition, float distance)
		{
			Vector3? vector = null;
			for (int i = 0; i < 36; i++)
			{
				float x = 1f + 6.2831855f * (float)i / 36f;
				Vector3 v2 = Vector3.Normalize(new Vector3(MathUtils.Sin(x), 0.5f, MathUtils.Cos(x)));
				Vector3 vector2 = targetPosition + v2 * distance;
				TerrainRaycastResult? terrainRaycastResult = base.GameWidget.SubsystemGameWidgets.SubsystemTerrain.Raycast(targetPosition, vector2, false, true, (int v, float d) => !BlocksManager.Blocks[Terrain.ExtractContents(v)].IsTransparent);
				Vector3 zero = Vector3.Zero;
				if (terrainRaycastResult != null)
				{
					CellFace cellFace = terrainRaycastResult.Value.CellFace;
					zero = new Vector3((float)cellFace.X + 0.5f, (float)cellFace.Y + 0.5f, (float)cellFace.Z + 0.5f) - 1f * v2;
				}
				else
				{
					zero = vector2;
				}
				if (vector == null || Vector3.Distance(zero, targetPosition) > Vector3.Distance(vector.Value, targetPosition))
				{
					vector = new Vector3?(zero);
				}
			}
			if (vector != null)
			{
				return vector.Value;
			}
			return targetPosition;
		}

		// Token: 0x04000FF9 RID: 4089
		public Vector3 m_position;

		// Token: 0x04000FFA RID: 4090
		public Vector3? m_bestPosition;

		// Token: 0x04000FFB RID: 4091
		public float m_vrDeltaYaw;
	}
}
