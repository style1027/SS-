using System;
using Engine;
using Engine.Graphics;
using Game.NetWork;
using Game.NetWork.Packages;

namespace Game
{
	// Token: 0x02000400 RID: 1024
	public class ViewWidget : TouchInputWidget, IDragTargetWidget
	{
		// Token: 0x17000576 RID: 1398
		// (get) Token: 0x0600231B RID: 8987 RVA: 0x0013914C File Offset: 0x0013734C
		// (set) Token: 0x0600231C RID: 8988 RVA: 0x00139154 File Offset: 0x00137354
		public GameWidget GameWidget { get; set; }

		// Token: 0x17000577 RID: 1399
		// (get) Token: 0x0600231D RID: 8989 RVA: 0x00139160 File Offset: 0x00137360
		public Point2? ScalingRenderTargetSize
		{
			get
			{
				if (this.m_scalingRenderTarget == null)
				{
					return null;
				}
				return new Point2?(new Point2(this.m_scalingRenderTarget.Width, this.m_scalingRenderTarget.Height));
			}
		}

		// Token: 0x0600231E RID: 8990 RVA: 0x001391A0 File Offset: 0x001373A0
		public override void ChangeParent(ContainerWidget parentWidget)
		{
			if (parentWidget is GameWidget)
			{
				this.GameWidget = (GameWidget)parentWidget;
				this.m_subsystemDrawing = this.GameWidget.SubsystemGameWidgets.Project.FindSubsystem<SubsystemDrawing>(true);
				base.ChangeParent(parentWidget);
				return;
			}
			throw new InvalidOperationException("ViewWidget must be a child of GameWidget.");
		}

		// Token: 0x0600231F RID: 8991 RVA: 0x001391EF File Offset: 0x001373EF
		public override void MeasureOverride(Vector2 parentAvailableSize)
		{
			base.IsDrawRequired = true;
			base.MeasureOverride(parentAvailableSize);
		}

		// Token: 0x06002320 RID: 8992 RVA: 0x00139200 File Offset: 0x00137400
		public override void Draw(Widget.DrawContext dc)
		{
			if (this.GameWidget.PlayerData.ComponentPlayer != null && this.GameWidget.PlayerData.IsReadyForPlaying)
			{
				if (CommonLib.WorkType == WorkType.Local)
				{
					this.DrawToScreen(dc);
					return;
				}
				if (this.GameWidget.PlayerData.IsMainPlayer)
				{
					this.DrawToScreen(dc);
				}
			}
		}

		// Token: 0x06002321 RID: 8993 RVA: 0x00139259 File Offset: 0x00137459
		public override void Dispose()
		{
			base.Dispose();
			Utilities.Dispose<RenderTarget2D>(ref this.m_scalingRenderTarget);
		}

		// Token: 0x06002322 RID: 8994 RVA: 0x0013926C File Offset: 0x0013746C
		public void DragOver(Widget dragWidget, object data)
		{
		}

		// Token: 0x06002323 RID: 8995 RVA: 0x00139270 File Offset: 0x00137470
		public void NetDragDrop(Vector3 worldPos, InventoryDragData inventoryDragData, int count)
		{
			SubsystemPickables subsystemPickables = GameManager.Project.FindSubsystem<SubsystemPickables>(true);
			int slotValue = inventoryDragData.Inventory.GetSlotValue(inventoryDragData.SlotIndex);
			int num = inventoryDragData.Inventory.RemoveSlotItems(inventoryDragData.SlotIndex, count);
			if (num > 0)
			{
				subsystemPickables.AddPickable(slotValue, num, this.GameWidget.ActiveCamera.ViewPosition, new Vector3?(worldPos), null);
			}
		}

		// Token: 0x06002324 RID: 8996 RVA: 0x001392DC File Offset: 0x001374DC
		public void DragDrop(Widget dragWidget, object data)
		{
			InventoryDragData inventoryDragData = data as InventoryDragData;
			Vector2 screenPos = dragWidget.WidgetToScreen(dragWidget.ActualSize / 2f);
			Vector3 worldPos = Vector3.Normalize(this.GameWidget.ActiveCamera.ScreenToWorld(new Vector3(screenPos.X, screenPos.Y, 1f), Matrix.Identity) - this.GameWidget.ActiveCamera.ViewPosition) * 12f;
			ComponentPlayer componentPlayer = this.GameWidget.PlayerData.ComponentPlayer;
			int count = (componentPlayer != null && componentPlayer.ComponentInput.SplitSourceInventory == inventoryDragData.Inventory && componentPlayer.ComponentInput.SplitSourceSlotIndex == inventoryDragData.SlotIndex) ? 1 : ((inventoryDragData.DragMode != DragMode.SingleItem) ? inventoryDragData.Inventory.GetSlotCount(inventoryDragData.SlotIndex) : MathUtils.Min(inventoryDragData.Inventory.GetSlotCount(inventoryDragData.SlotIndex), 1));
			if (inventoryDragData != null && GameManager.Project != null)
			{
				if (CommonLib.WorkType == WorkType.Client)
				{
					CommonLib.Net.QueuePackage(new ComponentPlayerPackage(this.GameWidget.PlayerData, inventoryDragData.Inventory.Id, inventoryDragData.SlotIndex, worldPos, count));
					return;
				}
				this.NetDragDrop(worldPos, inventoryDragData, count);
			}
		}

		// Token: 0x06002325 RID: 8997 RVA: 0x00139414 File Offset: 0x00137614
		public void SetupScalingRenderTarget()
		{
			float num = (SettingsManager.ResolutionMode == ResolutionMode.Low) ? 0.5f : ((SettingsManager.ResolutionMode != ResolutionMode.Medium) ? 1f : 0.75f);
			float num2 = base.GlobalTransform.Right.Length();
			float num3 = base.GlobalTransform.Up.Length();
			Vector2 vector = new Vector2(base.ActualSize.X * num2, base.ActualSize.Y * num3);
			Point2 point2 = new Point2
			{
				X = (int)MathUtils.Round(vector.X * num),
				Y = (int)MathUtils.Round(vector.Y * num)
			};
			if ((num < 1f || base.GlobalColorTransform != Color.White) && point2.X > 0 && point2.Y > 0)
			{
				if (this.m_scalingRenderTarget == null || this.m_scalingRenderTarget.Width != point2.X || this.m_scalingRenderTarget.Height != point2.Y)
				{
					Utilities.Dispose<RenderTarget2D>(ref this.m_scalingRenderTarget);
					this.m_scalingRenderTarget = new RenderTarget2D(point2.X, point2.Y, 1, ColorFormat.Rgba8888, DepthFormat.Depth24Stencil8);
				}
				Display.RenderTarget = this.m_scalingRenderTarget;
				Display.Clear(new Color?(Color.Black), new float?(1f), new int?(0));
				return;
			}
			Utilities.Dispose<RenderTarget2D>(ref this.m_scalingRenderTarget);
		}

		// Token: 0x06002326 RID: 8998 RVA: 0x00139594 File Offset: 0x00137794
		public void ApplyScalingRenderTarget(Widget.DrawContext dc)
		{
			if (this.m_scalingRenderTarget != null)
			{
				BlendState blendState = (base.GlobalColorTransform.A < byte.MaxValue) ? BlendState.AlphaBlend : BlendState.Opaque;
				TexturedBatch2D texturedBatch2D = dc.PrimitivesRenderer2D.TexturedBatch(this.m_scalingRenderTarget, false, 0, DepthStencilState.None, RasterizerState.CullNoneScissor, blendState, SamplerState.PointClamp);
				int count = texturedBatch2D.TriangleVertices.Count;
				texturedBatch2D.QueueQuad(Vector2.Zero, base.ActualSize, 0f, Vector2.Zero, Vector2.One, base.GlobalColorTransform);
				texturedBatch2D.TransformTriangles(base.GlobalTransform, count, -1);
				dc.PrimitivesRenderer2D.Flush(true, int.MaxValue);
			}
		}

		// Token: 0x06002327 RID: 8999 RVA: 0x00139644 File Offset: 0x00137844
		public void DrawToScreen(Widget.DrawContext dc)
		{
			this.GameWidget.ActiveCamera.PrepareForDrawing(null);
			RenderTarget2D renderTarget = Display.RenderTarget;
			this.SetupScalingRenderTarget();
			try
			{
				this.m_subsystemDrawing.Draw(this.GameWidget.ActiveCamera);
			}
			finally
			{
				Display.RenderTarget = renderTarget;
			}
			this.ApplyScalingRenderTarget(dc);
			ModsManager.HookAction("DrawToScreen", delegate(ModLoader loader)
			{
				loader.DrawToScreen(this, dc);
				return false;
			});
		}

		// Token: 0x06002328 RID: 9000 RVA: 0x001396DC File Offset: 0x001378DC
		public void DragOut(Widget dragWidget, object data)
		{
		}

		// Token: 0x06002329 RID: 9001 RVA: 0x001396DE File Offset: 0x001378DE
		public void DragIn(Widget dragWidget, object data)
		{
		}

		// Token: 0x04001833 RID: 6195
		public SubsystemDrawing m_subsystemDrawing;

		// Token: 0x04001834 RID: 6196
		public RenderTarget2D m_scalingRenderTarget;
	}
}
