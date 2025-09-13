using System;
using Engine;
using Engine.Graphics;

namespace Game
{
	// Token: 0x02000289 RID: 649
	public abstract class Camera
	{
		// Token: 0x170002DB RID: 731
		// (get) Token: 0x0600175E RID: 5982 RVA: 0x000DD556 File Offset: 0x000DB756
		// (set) Token: 0x0600175F RID: 5983 RVA: 0x000DD55E File Offset: 0x000DB75E
		public GameWidget GameWidget { get; set; }

		// Token: 0x170002DC RID: 732
		// (get) Token: 0x06001760 RID: 5984 RVA: 0x000DD567 File Offset: 0x000DB767
		// (set) Token: 0x06001761 RID: 5985 RVA: 0x000DD56F File Offset: 0x000DB76F
		public VrEye? Eye { get; set; }

		// Token: 0x170002DD RID: 733
		// (get) Token: 0x06001762 RID: 5986
		public abstract Vector3 ViewPosition { get; }

		// Token: 0x170002DE RID: 734
		// (get) Token: 0x06001763 RID: 5987
		public abstract Vector3 ViewDirection { get; }

		// Token: 0x170002DF RID: 735
		// (get) Token: 0x06001764 RID: 5988
		public abstract Vector3 ViewUp { get; }

		// Token: 0x170002E0 RID: 736
		// (get) Token: 0x06001765 RID: 5989
		public abstract Vector3 ViewRight { get; }

		// Token: 0x170002E1 RID: 737
		// (get) Token: 0x06001766 RID: 5990
		public abstract Matrix ViewMatrix { get; }

		// Token: 0x170002E2 RID: 738
		// (get) Token: 0x06001767 RID: 5991
		public abstract Matrix InvertedViewMatrix { get; }

		// Token: 0x170002E3 RID: 739
		// (get) Token: 0x06001768 RID: 5992
		public abstract Matrix ProjectionMatrix { get; }

		// Token: 0x170002E4 RID: 740
		// (get) Token: 0x06001769 RID: 5993
		public abstract Matrix ScreenProjectionMatrix { get; }

		// Token: 0x170002E5 RID: 741
		// (get) Token: 0x0600176A RID: 5994
		public abstract Matrix InvertedProjectionMatrix { get; }

		// Token: 0x170002E6 RID: 742
		// (get) Token: 0x0600176B RID: 5995
		public abstract Matrix ViewProjectionMatrix { get; }

		// Token: 0x170002E7 RID: 743
		// (get) Token: 0x0600176C RID: 5996
		public abstract Vector2 ViewportSize { get; }

		// Token: 0x170002E8 RID: 744
		// (get) Token: 0x0600176D RID: 5997
		public abstract Matrix ViewportMatrix { get; }

		// Token: 0x170002E9 RID: 745
		// (get) Token: 0x0600176E RID: 5998
		public abstract BoundingFrustum ViewFrustum { get; }

		// Token: 0x170002EA RID: 746
		// (get) Token: 0x0600176F RID: 5999
		public abstract bool UsesMovementControls { get; }

		// Token: 0x170002EB RID: 747
		// (get) Token: 0x06001770 RID: 6000
		public abstract bool IsEntityControlEnabled { get; }

		// Token: 0x06001771 RID: 6001 RVA: 0x000DD578 File Offset: 0x000DB778
		public Camera(GameWidget gameWidget)
		{
			this.GameWidget = gameWidget;
		}

		// Token: 0x06001772 RID: 6002 RVA: 0x000DD588 File Offset: 0x000DB788
		public Vector3 WorldToScreen(Vector3 worldPoint, Matrix worldMatrix)
		{
			if (this.Eye == null)
			{
				return new Viewport(0, 0, Window.Size.X, Window.Size.Y, 0f, 1f).Project(worldPoint, this.ScreenProjectionMatrix, this.ViewMatrix, worldMatrix);
			}
			return new Viewport(0, 0, (int)this.ViewportSize.X, (int)this.ViewportSize.Y, 0f, 1f).Project(worldPoint, this.ScreenProjectionMatrix, this.ViewMatrix, worldMatrix);
		}

		// Token: 0x06001773 RID: 6003 RVA: 0x000DD620 File Offset: 0x000DB820
		public Vector3 ScreenToWorld(Vector3 screenPoint, Matrix worldMatrix)
		{
			if (this.Eye == null)
			{
				return new Viewport(0, 0, Window.Size.X, Window.Size.Y, 0f, 1f).Unproject(screenPoint, this.ScreenProjectionMatrix, this.ViewMatrix, worldMatrix);
			}
			return new Viewport(0, 0, (int)this.ViewportSize.X, (int)this.ViewportSize.Y, 0f, 1f).Unproject(screenPoint, this.ScreenProjectionMatrix, this.ViewMatrix, worldMatrix);
		}

		// Token: 0x06001774 RID: 6004 RVA: 0x000DD6B8 File Offset: 0x000DB8B8
		public virtual void Activate(Camera previousCamera)
		{
		}

		// Token: 0x06001775 RID: 6005
		public abstract void Update(float dt);

		// Token: 0x06001776 RID: 6006 RVA: 0x000DD6BA File Offset: 0x000DB8BA
		public virtual void PrepareForDrawing(VrEye? eye)
		{
			this.Eye = eye;
		}
	}
}
