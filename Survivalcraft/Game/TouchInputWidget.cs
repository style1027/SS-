using System;
using Engine;
using Engine.Input;

namespace Game
{
	// Token: 0x020003FD RID: 1021
	public class TouchInputWidget : Widget
	{
		// Token: 0x17000566 RID: 1382
		// (get) Token: 0x060022F3 RID: 8947 RVA: 0x0013829D File Offset: 0x0013649D
		// (set) Token: 0x060022F4 RID: 8948 RVA: 0x001382A5 File Offset: 0x001364A5
		public float Radius
		{
			get
			{
				return this.m_radius;
			}
			set
			{
				this.m_radius = MathUtils.Max(value, 1f);
			}
		}

		// Token: 0x17000567 RID: 1383
		// (get) Token: 0x060022F5 RID: 8949 RVA: 0x001382B8 File Offset: 0x001364B8
		public TouchInput? TouchInput
		{
			get
			{
				if (base.IsEnabledGlobal && base.IsVisibleGlobal)
				{
					return this.m_touchInput;
				}
				return null;
			}
		}

		// Token: 0x060022F6 RID: 8950 RVA: 0x001382E8 File Offset: 0x001364E8
		public override void Update()
		{
			this.m_touchInput = null;
			double frameStartTime = Time.FrameStartTime;
			int frameIndex = Time.FrameIndex;
			foreach (TouchLocation touchLocation in base.Input.TouchLocations)
			{
				if (touchLocation.State == TouchLocationState.Pressed)
				{
					if (base.HitTestGlobal(touchLocation.Position, null) == this)
					{
						this.m_touchId = new int?(touchLocation.Id);
						this.m_touchLastPosition = touchLocation.Position;
						this.m_touchOrigin = touchLocation.Position;
						this.m_touchOriginLimited = touchLocation.Position;
						this.m_touchTime = frameStartTime;
						this.m_touchFrameIndex = frameIndex;
						this.m_touchMoved = false;
					}
				}
				else if (touchLocation.State == TouchLocationState.Moved)
				{
					if (this.m_touchId != null && touchLocation.Id == this.m_touchId.Value)
					{
						this.m_touchMoved |= (Vector2.Distance(touchLocation.Position, this.m_touchOrigin) > SettingsManager.MinimumDragDistance * base.GlobalScale);
						TouchInput value = new TouchInput
						{
							InputType = ((!this.m_touchMoved) ? TouchInputType.Hold : TouchInputType.Move),
							Duration = (float)(frameStartTime - this.m_touchTime),
							DurationFrames = frameIndex - this.m_touchFrameIndex,
							Position = touchLocation.Position,
							Move = touchLocation.Position - this.m_touchLastPosition,
							TotalMove = touchLocation.Position - this.m_touchOrigin,
							TotalMoveLimited = touchLocation.Position - this.m_touchOriginLimited
						};
						if (MathUtils.Abs(value.TotalMoveLimited.X) > this.m_radius)
						{
							this.m_touchOriginLimited.X = touchLocation.Position.X - MathUtils.Sign(value.TotalMoveLimited.X) * this.m_radius;
						}
						if (MathUtils.Abs(value.TotalMoveLimited.Y) > this.m_radius)
						{
							this.m_touchOriginLimited.Y = touchLocation.Position.Y - MathUtils.Sign(value.TotalMoveLimited.Y) * this.m_radius;
						}
						this.m_touchInput = new TouchInput?(value);
						this.m_touchLastPosition = touchLocation.Position;
					}
				}
				else if (touchLocation.State == TouchLocationState.Released && this.m_touchId != null && touchLocation.Id == this.m_touchId.Value)
				{
					if (frameStartTime - this.m_touchTime <= (double)SettingsManager.MinimumHoldDuration && Vector2.Distance(touchLocation.Position, this.m_touchOrigin) < SettingsManager.MinimumDragDistance * base.GlobalScale)
					{
						this.m_touchInput = new TouchInput?(new TouchInput
						{
							InputType = TouchInputType.Tap,
							Duration = (float)(frameStartTime - this.m_touchTime),
							DurationFrames = frameIndex - this.m_touchFrameIndex,
							Position = touchLocation.Position
						});
					}
					this.m_touchId = null;
				}
			}
		}

		// Token: 0x0400181A RID: 6170
		public int? m_touchId;

		// Token: 0x0400181B RID: 6171
		public Vector2 m_touchLastPosition;

		// Token: 0x0400181C RID: 6172
		public Vector2 m_touchOrigin;

		// Token: 0x0400181D RID: 6173
		public Vector2 m_touchOriginLimited;

		// Token: 0x0400181E RID: 6174
		public bool m_touchMoved;

		// Token: 0x0400181F RID: 6175
		public double m_touchTime;

		// Token: 0x04001820 RID: 6176
		public int m_touchFrameIndex;

		// Token: 0x04001821 RID: 6177
		public TouchInput? m_touchInput;

		// Token: 0x04001822 RID: 6178
		public float m_radius = 30f;
	}
}
