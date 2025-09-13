using System;
using Engine;
using Engine.Graphics;
using GameEntitySystem;
using TemplatesDatabase;

namespace Game
{
	// Token: 0x02000210 RID: 528
	public class ComponentAimingSights : Component, IUpdateable, IDrawable
	{
		// Token: 0x17000134 RID: 308
		// (get) Token: 0x0600108F RID: 4239 RVA: 0x000A4778 File Offset: 0x000A2978
		// (set) Token: 0x06001090 RID: 4240 RVA: 0x000A4780 File Offset: 0x000A2980
		public bool IsSightsVisible { get; set; }

		// Token: 0x17000135 RID: 309
		// (get) Token: 0x06001091 RID: 4241 RVA: 0x000A4789 File Offset: 0x000A2989
		public UpdateOrder UpdateOrder
		{
			get
			{
				return UpdateOrder.Reset;
			}
		}

		// Token: 0x17000136 RID: 310
		// (get) Token: 0x06001092 RID: 4242 RVA: 0x000A478D File Offset: 0x000A298D
		public int[] DrawOrders
		{
			get
			{
				return ComponentAimingSights.m_drawOrders;
			}
		}

		// Token: 0x06001093 RID: 4243 RVA: 0x000A4794 File Offset: 0x000A2994
		public void ShowAimingSights(Vector3 position, Vector3 direction)
		{
			this.IsSightsVisible = true;
			this.m_sightsPosition = position;
			this.m_sightsDirection = direction;
		}

		// Token: 0x06001094 RID: 4244 RVA: 0x000A47AB File Offset: 0x000A29AB
		public void Update(float dt)
		{
			this.IsSightsVisible = false;
		}

		// Token: 0x06001095 RID: 4245 RVA: 0x000A47B4 File Offset: 0x000A29B4
		public void Draw(Camera camera, int drawOrder)
		{
			if (camera.GameWidget != this.m_componentPlayer.GameWidget)
			{
				return;
			}
			if (this.m_componentPlayer.ComponentHealth.Health > 0f && this.m_componentPlayer.ComponentGui.ControlsContainerWidget.IsVisible)
			{
				if (this.IsSightsVisible)
				{
					Texture2D texture = ContentManager.Get<Texture2D>("Textures/Gui/Sights", null);
					float s = (camera.Eye == null) ? 8f : 2.5f;
					Vector3 v = this.m_sightsPosition + this.m_sightsDirection * 50f;
					Vector3 vector = Vector3.Normalize(Vector3.Cross(this.m_sightsDirection, Vector3.UnitY));
					Vector3 v2 = Vector3.Normalize(Vector3.Cross(this.m_sightsDirection, vector));
					Vector3 p = v + s * (-vector - v2);
					Vector3 p2 = v + s * (vector - v2);
					Vector3 p3 = v + s * (vector + v2);
					Vector3 p4 = v + s * (-vector + v2);
					TexturedBatch3D texturedBatch3D = this.m_primitivesRenderer3D.TexturedBatch(texture, false, 0, DepthStencilState.None, null, null, null);
					int count = texturedBatch3D.TriangleVertices.Count;
					texturedBatch3D.QueueQuad(p, p2, p3, p4, new Vector2(0f, 0f), new Vector2(1f, 0f), new Vector2(1f, 1f), new Vector2(0f, 1f), Color.White);
					texturedBatch3D.TransformTriangles(camera.ViewMatrix, count, -1);
				}
				if (camera.Eye == null && !camera.UsesMovementControls && !this.IsSightsVisible && (SettingsManager.LookControlMode == LookControlMode.SplitTouch || !this.m_componentPlayer.ComponentInput.IsControlledByTouch))
				{
					Subtexture subtexture = ContentManager.Get<Subtexture>("Textures/Atlas/Crosshair", null);
					float s2 = 1.25f;
					Vector3 v3 = camera.ViewPosition + camera.ViewDirection * 50f;
					Vector3 vector2 = Vector3.Normalize(Vector3.Cross(camera.ViewDirection, Vector3.UnitY));
					Vector3 v4 = Vector3.Normalize(Vector3.Cross(camera.ViewDirection, vector2));
					Vector3 p5 = v3 + s2 * (-vector2 - v4);
					Vector3 p6 = v3 + s2 * (vector2 - v4);
					Vector3 p7 = v3 + s2 * (vector2 + v4);
					Vector3 p8 = v3 + s2 * (-vector2 + v4);
					TexturedBatch3D texturedBatch3D2 = this.m_primitivesRenderer3D.TexturedBatch(subtexture.Texture, false, 0, DepthStencilState.None, null, null, null);
					int count2 = texturedBatch3D2.TriangleVertices.Count;
					texturedBatch3D2.QueueQuad(p5, p6, p7, p8, new Vector2(subtexture.TopLeft.X, subtexture.TopLeft.Y), new Vector2(subtexture.BottomRight.X, subtexture.TopLeft.Y), new Vector2(subtexture.BottomRight.X, subtexture.BottomRight.Y), new Vector2(subtexture.TopLeft.X, subtexture.BottomRight.Y), Color.White);
					texturedBatch3D2.TransformTriangles(camera.ViewMatrix, count2, -1);
				}
			}
			this.m_primitivesRenderer2D.Flush(true, int.MaxValue);
			this.m_primitivesRenderer3D.Flush(camera.ProjectionMatrix, true, int.MaxValue);
		}

		// Token: 0x06001096 RID: 4246 RVA: 0x000A4B68 File Offset: 0x000A2D68
		public override void Load(ValuesDictionary valuesDictionary, IdToEntityMap idToEntityMap)
		{
			this.m_componentPlayer = base.Entity.FindComponent<ComponentPlayer>(true);
		}

		// Token: 0x040009E6 RID: 2534
		public ComponentPlayer m_componentPlayer;

		// Token: 0x040009E7 RID: 2535
		public readonly PrimitivesRenderer2D m_primitivesRenderer2D = new PrimitivesRenderer2D();

		// Token: 0x040009E8 RID: 2536
		public readonly PrimitivesRenderer3D m_primitivesRenderer3D = new PrimitivesRenderer3D();

		// Token: 0x040009E9 RID: 2537
		public Vector3 m_sightsPosition;

		// Token: 0x040009EA RID: 2538
		public Vector3 m_sightsDirection;

		// Token: 0x040009EB RID: 2539
		public static int[] m_drawOrders = new int[]
		{
			2000
		};
	}
}
