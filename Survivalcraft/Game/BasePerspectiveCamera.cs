using System;
using Engine;
using Engine.Graphics;

namespace Game
{
	// Token: 0x02000273 RID: 627
	public abstract class BasePerspectiveCamera : Camera
	{
		// Token: 0x170002CA RID: 714
		// (get) Token: 0x06001675 RID: 5749 RVA: 0x000D3C40 File Offset: 0x000D1E40
		public override Vector3 ViewPosition
		{
			get
			{
				return this.m_viewPosition;
			}
		}

		// Token: 0x170002CB RID: 715
		// (get) Token: 0x06001676 RID: 5750 RVA: 0x000D3C48 File Offset: 0x000D1E48
		public override Vector3 ViewDirection
		{
			get
			{
				return this.m_viewDirection;
			}
		}

		// Token: 0x170002CC RID: 716
		// (get) Token: 0x06001677 RID: 5751 RVA: 0x000D3C50 File Offset: 0x000D1E50
		public override Vector3 ViewUp
		{
			get
			{
				return this.m_viewUp;
			}
		}

		// Token: 0x170002CD RID: 717
		// (get) Token: 0x06001678 RID: 5752 RVA: 0x000D3C58 File Offset: 0x000D1E58
		public override Vector3 ViewRight
		{
			get
			{
				return this.m_viewRight;
			}
		}

		// Token: 0x170002CE RID: 718
		// (get) Token: 0x06001679 RID: 5753 RVA: 0x000D3C60 File Offset: 0x000D1E60
		public override Matrix ViewMatrix
		{
			get
			{
				if (this.m_viewMatrix == null)
				{
					if (base.Eye == null)
					{
						this.m_viewMatrix = new Matrix?(Matrix.CreateLookAt(this.m_viewPosition, this.m_viewPosition + this.m_viewDirection, this.m_viewUp));
					}
					else
					{
						Matrix eyeToHeadTransform = VrManager.GetEyeToHeadTransform(base.Eye.Value);
						this.m_viewMatrix = new Matrix?(Matrix.CreateLookAt(this.m_viewPosition, this.m_viewPosition + this.m_viewDirection, this.m_viewUp) * Matrix.Invert(eyeToHeadTransform));
					}
				}
				return this.m_viewMatrix.Value;
			}
		}

		// Token: 0x170002CF RID: 719
		// (get) Token: 0x0600167A RID: 5754 RVA: 0x000D3D13 File Offset: 0x000D1F13
		public override Matrix InvertedViewMatrix
		{
			get
			{
				if (this.m_invertedViewMatrix == null)
				{
					this.m_invertedViewMatrix = new Matrix?(Matrix.Invert(this.ViewMatrix));
				}
				return this.m_invertedViewMatrix.Value;
			}
		}

		// Token: 0x170002D0 RID: 720
		// (get) Token: 0x0600167B RID: 5755 RVA: 0x000D3D44 File Offset: 0x000D1F44
		public override Matrix ProjectionMatrix
		{
			get
			{
				if (this.m_projectionMatrix == null)
				{
					this.m_projectionMatrix = new Matrix?(this.CalculateBaseProjectionMatrix());
					ViewWidget viewWidget = base.GameWidget.ViewWidget;
					if (viewWidget.ScalingRenderTargetSize == null && base.Eye == null)
					{
						this.m_projectionMatrix *= MatrixUtils.CreateScaleTranslation(0.5f * viewWidget.ActualSize.X, -0.5f * viewWidget.ActualSize.Y, viewWidget.ActualSize.X / 2f, viewWidget.ActualSize.Y / 2f) * viewWidget.GlobalTransform * MatrixUtils.CreateScaleTranslation(2f / (float)Display.Viewport.Width, -2f / (float)Display.Viewport.Height, -1f, 1f);
					}
				}
				return this.m_projectionMatrix.Value;
			}
		}

		// Token: 0x170002D1 RID: 721
		// (get) Token: 0x0600167C RID: 5756 RVA: 0x000D3E70 File Offset: 0x000D2070
		public override Matrix ScreenProjectionMatrix
		{
			get
			{
				if (this.m_screenProjectionMatrix == null)
				{
					if (base.Eye == null)
					{
						Point2 size = Window.Size;
						ViewWidget viewWidget = base.GameWidget.ViewWidget;
						this.m_screenProjectionMatrix = new Matrix?(this.CalculateBaseProjectionMatrix() * MatrixUtils.CreateScaleTranslation(0.5f * viewWidget.ActualSize.X, -0.5f * viewWidget.ActualSize.Y, viewWidget.ActualSize.X / 2f, viewWidget.ActualSize.Y / 2f) * viewWidget.GlobalTransform * MatrixUtils.CreateScaleTranslation(2f / (float)size.X, -2f / (float)size.Y, -1f, 1f));
					}
					else
					{
						this.m_screenProjectionMatrix = new Matrix?(this.CalculateBaseProjectionMatrix());
					}
				}
				return this.m_screenProjectionMatrix.Value;
			}
		}

		// Token: 0x170002D2 RID: 722
		// (get) Token: 0x0600167D RID: 5757 RVA: 0x000D3F68 File Offset: 0x000D2168
		public override Matrix InvertedProjectionMatrix
		{
			get
			{
				if (this.m_invertedProjectionMatrix == null)
				{
					this.m_invertedProjectionMatrix = new Matrix?(Matrix.Invert(this.ProjectionMatrix));
				}
				return this.m_invertedProjectionMatrix.Value;
			}
		}

		// Token: 0x170002D3 RID: 723
		// (get) Token: 0x0600167E RID: 5758 RVA: 0x000D3F98 File Offset: 0x000D2198
		public override Matrix ViewProjectionMatrix
		{
			get
			{
				if (this.m_viewProjectionMatrix == null)
				{
					this.m_viewProjectionMatrix = new Matrix?(this.ViewMatrix * this.ProjectionMatrix);
				}
				return this.m_viewProjectionMatrix.Value;
			}
		}

		// Token: 0x170002D4 RID: 724
		// (get) Token: 0x0600167F RID: 5759 RVA: 0x000D3FD0 File Offset: 0x000D21D0
		public override Vector2 ViewportSize
		{
			get
			{
				if (this.m_viewportSize == null)
				{
					ViewWidget viewWidget = base.GameWidget.ViewWidget;
					if (viewWidget.ScalingRenderTargetSize != null)
					{
						this.m_viewportSize = new Vector2?(new Vector2(viewWidget.ScalingRenderTargetSize.Value));
					}
					else
					{
						this.m_viewportSize = ((base.Eye == null) ? new Vector2?(new Vector2(viewWidget.ActualSize.X * viewWidget.GlobalTransform.Right.Length(), viewWidget.ActualSize.Y * viewWidget.GlobalTransform.Up.Length())) : new Vector2?(new Vector2((float)VrManager.VrRenderTarget.Width, (float)VrManager.VrRenderTarget.Height)));
					}
				}
				return this.m_viewportSize.Value;
			}
		}

		// Token: 0x170002D5 RID: 725
		// (get) Token: 0x06001680 RID: 5760 RVA: 0x000D40C0 File Offset: 0x000D22C0
		public override Matrix ViewportMatrix
		{
			get
			{
				if (this.m_viewportMatrix == null)
				{
					if (base.Eye == null)
					{
						ViewWidget viewWidget = base.GameWidget.ViewWidget;
						if (viewWidget.ScalingRenderTargetSize != null)
						{
							this.m_viewportMatrix = new Matrix?(Matrix.Identity);
						}
						else
						{
							Matrix identity = Matrix.Identity;
							identity.Right = Vector3.Normalize(viewWidget.GlobalTransform.Right);
							identity.Up = Vector3.Normalize(viewWidget.GlobalTransform.Up);
							identity.Forward = viewWidget.GlobalTransform.Forward;
							identity.Translation = viewWidget.GlobalTransform.Translation;
							this.m_viewportMatrix = new Matrix?(identity);
						}
					}
					else
					{
						this.m_viewportMatrix = new Matrix?(Matrix.Identity);
					}
				}
				return this.m_viewportMatrix.Value;
			}
		}

		// Token: 0x170002D6 RID: 726
		// (get) Token: 0x06001681 RID: 5761 RVA: 0x000D41B4 File Offset: 0x000D23B4
		public override BoundingFrustum ViewFrustum
		{
			get
			{
				if (!this.m_viewFrustumValid)
				{
					if (this.m_viewFrustum == null)
					{
						this.m_viewFrustum = new BoundingFrustum(this.ViewProjectionMatrix);
					}
					else
					{
						this.m_viewFrustum.Matrix = this.ViewProjectionMatrix;
					}
					this.m_viewFrustumValid = true;
				}
				return this.m_viewFrustum;
			}
		}

		// Token: 0x06001682 RID: 5762 RVA: 0x000D4208 File Offset: 0x000D2408
		public override void PrepareForDrawing(VrEye? eye)
		{
			base.PrepareForDrawing(eye);
			this.m_viewMatrix = null;
			this.m_invertedViewMatrix = null;
			this.m_projectionMatrix = null;
			this.m_invertedProjectionMatrix = null;
			this.m_screenProjectionMatrix = null;
			this.m_viewProjectionMatrix = null;
			this.m_viewportSize = null;
			this.m_viewportMatrix = null;
			this.m_viewFrustumValid = false;
		}

		// Token: 0x06001683 RID: 5763 RVA: 0x000D4283 File Offset: 0x000D2483
		public BasePerspectiveCamera(GameWidget gameWidget) : base(gameWidget)
		{
		}

		// Token: 0x06001684 RID: 5764 RVA: 0x000D428C File Offset: 0x000D248C
		public void SetupPerspectiveCamera(Vector3 position, Vector3 direction, Vector3 up)
		{
			this.m_viewPosition = position;
			this.m_viewDirection = Vector3.Normalize(direction);
			this.m_viewUp = Vector3.Normalize(up);
			this.m_viewRight = Vector3.Normalize(Vector3.Cross(this.m_viewDirection, this.m_viewUp));
		}

		// Token: 0x06001685 RID: 5765 RVA: 0x000D42CC File Offset: 0x000D24CC
		public Matrix CalculateBaseProjectionMatrix()
		{
			if (base.Eye == null)
			{
				float num = 80f * SettingsManager.ViewAngle;
				ViewWidget viewWidget = base.GameWidget.ViewWidget;
				float num2 = viewWidget.ActualSize.X / viewWidget.ActualSize.Y;
				float num3 = MathUtils.Min(num * num2, num);
				float num4 = num3 * num2;
				if (num4 < 90f)
				{
					num3 *= 90f / num4;
				}
				else if (num4 > 175f)
				{
					num3 *= 175f / num4;
				}
				return Matrix.CreatePerspectiveFieldOfView(MathUtils.DegToRad(num3), num2, 0.1f, 2048f);
			}
			return VrManager.GetProjectionMatrix(base.Eye.Value, 0.1f, 2048f);
		}

		// Token: 0x04000EC6 RID: 3782
		public Vector3 m_viewPosition;

		// Token: 0x04000EC7 RID: 3783
		public Vector3 m_viewDirection;

		// Token: 0x04000EC8 RID: 3784
		public Vector3 m_viewUp;

		// Token: 0x04000EC9 RID: 3785
		public Vector3 m_viewRight;

		// Token: 0x04000ECA RID: 3786
		public Matrix? m_viewMatrix;

		// Token: 0x04000ECB RID: 3787
		public Matrix? m_invertedViewMatrix;

		// Token: 0x04000ECC RID: 3788
		public Matrix? m_projectionMatrix;

		// Token: 0x04000ECD RID: 3789
		public Matrix? m_invertedProjectionMatrix;

		// Token: 0x04000ECE RID: 3790
		public Matrix? m_screenProjectionMatrix;

		// Token: 0x04000ECF RID: 3791
		public Matrix? m_viewProjectionMatrix;

		// Token: 0x04000ED0 RID: 3792
		public Vector2? m_viewportSize;

		// Token: 0x04000ED1 RID: 3793
		public Matrix? m_viewportMatrix;

		// Token: 0x04000ED2 RID: 3794
		public BoundingFrustum m_viewFrustum;

		// Token: 0x04000ED3 RID: 3795
		public bool m_viewFrustumValid;
	}
}
