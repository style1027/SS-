using System;
using System.Collections.Generic;
using Engine;
using Engine.Graphics;
using Engine.Serialization;

namespace Game
{
	// Token: 0x020003BF RID: 959
	public class ArrowLineWidget : Widget
	{
		// Token: 0x17000468 RID: 1128
		// (get) Token: 0x06001FAE RID: 8110 RVA: 0x00121E9E File Offset: 0x0012009E
		// (set) Token: 0x06001FAF RID: 8111 RVA: 0x00121EA6 File Offset: 0x001200A6
		public float Width
		{
			get
			{
				return this.m_width;
			}
			set
			{
				this.m_width = value;
				this.m_parsingPending = true;
			}
		}

		// Token: 0x17000469 RID: 1129
		// (get) Token: 0x06001FB0 RID: 8112 RVA: 0x00121EB6 File Offset: 0x001200B6
		// (set) Token: 0x06001FB1 RID: 8113 RVA: 0x00121EBE File Offset: 0x001200BE
		public float ArrowWidth
		{
			get
			{
				return this.m_arrowWidth;
			}
			set
			{
				this.m_arrowWidth = value;
				this.m_parsingPending = true;
			}
		}

		// Token: 0x1700046A RID: 1130
		// (get) Token: 0x06001FB2 RID: 8114 RVA: 0x00121ECE File Offset: 0x001200CE
		// (set) Token: 0x06001FB3 RID: 8115 RVA: 0x00121ED6 File Offset: 0x001200D6
		public Color Color { get; set; }

		// Token: 0x1700046B RID: 1131
		// (get) Token: 0x06001FB4 RID: 8116 RVA: 0x00121EDF File Offset: 0x001200DF
		// (set) Token: 0x06001FB5 RID: 8117 RVA: 0x00121EE7 File Offset: 0x001200E7
		public string PointsString
		{
			get
			{
				return this.m_pointsString;
			}
			set
			{
				this.m_pointsString = value;
				this.m_parsingPending = true;
			}
		}

		// Token: 0x1700046C RID: 1132
		// (get) Token: 0x06001FB6 RID: 8118 RVA: 0x00121EF7 File Offset: 0x001200F7
		// (set) Token: 0x06001FB7 RID: 8119 RVA: 0x00121EFF File Offset: 0x001200FF
		public bool AbsoluteCoordinates
		{
			get
			{
				return this.m_absoluteCoordinates;
			}
			set
			{
				this.m_absoluteCoordinates = value;
				this.m_parsingPending = true;
			}
		}

		// Token: 0x06001FB8 RID: 8120 RVA: 0x00121F10 File Offset: 0x00120110
		public ArrowLineWidget()
		{
			this.Width = 6f;
			this.ArrowWidth = 0f;
			this.Color = Color.White;
			this.IsHitTestVisible = false;
			this.PointsString = "0, 0; 50, 0";
		}

		// Token: 0x06001FB9 RID: 8121 RVA: 0x00121F64 File Offset: 0x00120164
		public override void Draw(Widget.DrawContext dc)
		{
			if (this.m_parsingPending)
			{
				this.ParsePoints();
			}
			Color color = this.Color * base.GlobalColorTransform;
			FlatBatch2D flatBatch2D = dc.PrimitivesRenderer2D.FlatBatch(1, DepthStencilState.None, null, null);
			int count = flatBatch2D.TriangleVertices.Count;
			for (int i = 0; i < this.m_vertices.Count; i += 3)
			{
				Vector2 p = this.m_startOffset + this.m_vertices[i];
				Vector2 p2 = this.m_startOffset + this.m_vertices[i + 1];
				Vector2 p3 = this.m_startOffset + this.m_vertices[i + 2];
				flatBatch2D.QueueTriangle(p, p2, p3, 0f, color);
			}
			flatBatch2D.TransformTriangles(base.GlobalTransform, count, -1);
		}

		// Token: 0x06001FBA RID: 8122 RVA: 0x00122038 File Offset: 0x00120238
		public override void MeasureOverride(Vector2 parentAvailableSize)
		{
			if (this.m_parsingPending)
			{
				this.ParsePoints();
			}
			base.IsDrawRequired = (this.Color.A > 0 && this.Width > 0f);
		}

		// Token: 0x06001FBB RID: 8123 RVA: 0x0012207C File Offset: 0x0012027C
		public void ParsePoints()
		{
			this.m_parsingPending = false;
			List<Vector2> list = new List<Vector2>();
			string[] array = this.m_pointsString.Split(new string[]
			{
				";"
			}, StringSplitOptions.None);
			foreach (string data in array)
			{
				list.Add(HumanReadableConverter.ConvertFromString<Vector2>(data));
			}
			this.m_vertices.Clear();
			for (int i = 0; i < list.Count; i++)
			{
				if (i >= 1)
				{
					Vector2 vector = list[i - 1];
					Vector2 vector2 = list[i];
					Vector2 vector3 = Vector2.Normalize(vector2 - vector);
					Vector2 vector4 = vector3;
					Vector2 v = vector3;
					if (i >= 2)
					{
						vector4 = Vector2.Normalize(vector - list[i - 2]);
					}
					if (i <= list.Count - 2)
					{
						v = Vector2.Normalize(list[i + 1] - vector2);
					}
					Vector2 v2 = Vector2.Perpendicular(vector4);
					Vector2 v3 = Vector2.Perpendicular(vector3);
					float num = 3.1415927f - Vector2.Angle(vector4, vector3);
					float s = 0.5f * this.Width / MathUtils.Tan(num / 2f);
					Vector2 v4 = 0.5f * v2 * this.Width - vector4 * s;
					float num2 = 3.1415927f - Vector2.Angle(vector3, v);
					float s2 = 0.5f * this.Width / MathUtils.Tan(num2 / 2f);
					Vector2 v5 = 0.5f * v3 * this.Width - vector3 * s2;
					this.m_vertices.Add(vector + v4);
					this.m_vertices.Add(vector - v4);
					this.m_vertices.Add(vector2 - v5);
					this.m_vertices.Add(vector2 - v5);
					this.m_vertices.Add(vector2 + v5);
					this.m_vertices.Add(vector + v4);
					if (i == list.Count - 1)
					{
						this.m_vertices.Add(vector2 - 0.5f * this.ArrowWidth * v3);
						this.m_vertices.Add(vector2 + 0.5f * this.ArrowWidth * v3);
						this.m_vertices.Add(vector2 + 0.5f * this.ArrowWidth * vector3);
					}
				}
			}
			if (this.m_vertices.Count <= 0)
			{
				base.DesiredSize = Vector2.Zero;
				this.m_startOffset = Vector2.Zero;
				return;
			}
			float? num3 = null;
			float? num4 = null;
			float? num5 = null;
			float? num6 = null;
			int j = 0;
			while (j < this.m_vertices.Count)
			{
				if (num3 == null)
				{
					goto IL_2FF;
				}
				float x = this.m_vertices[j].X;
				float? num7 = num3;
				if (x < num7.GetValueOrDefault() & num7 != null)
				{
					goto IL_2FF;
				}
				IL_318:
				if (num4 == null)
				{
					goto IL_34A;
				}
				float y = this.m_vertices[j].Y;
				num7 = num4;
				if (y < num7.GetValueOrDefault() & num7 != null)
				{
					goto IL_34A;
				}
				IL_363:
				if (num5 == null)
				{
					goto IL_395;
				}
				float x2 = this.m_vertices[j].X;
				num7 = num5;
				if (x2 > num7.GetValueOrDefault() & num7 != null)
				{
					goto IL_395;
				}
				IL_3AE:
				if (num6 == null)
				{
					goto IL_3E0;
				}
				float y2 = this.m_vertices[j].Y;
				num7 = num6;
				if (y2 > num7.GetValueOrDefault() & num7 != null)
				{
					goto IL_3E0;
				}
				IL_3F9:
				j++;
				continue;
				IL_3E0:
				num6 = new float?(this.m_vertices[j].Y);
				goto IL_3F9;
				IL_395:
				num5 = new float?(this.m_vertices[j].X);
				goto IL_3AE;
				IL_34A:
				num4 = new float?(this.m_vertices[j].Y);
				goto IL_363;
				IL_2FF:
				num3 = new float?(this.m_vertices[j].X);
				goto IL_318;
			}
			if (this.AbsoluteCoordinates)
			{
				base.DesiredSize = new Vector2(num5.Value, num6.Value);
				this.m_startOffset = Vector2.Zero;
				return;
			}
			base.DesiredSize = new Vector2(num5.Value - num3.Value, num6.Value - num4.Value);
			this.m_startOffset = -new Vector2(num3.Value, num4.Value);
		}

		// Token: 0x0400161D RID: 5661
		public string m_pointsString;

		// Token: 0x0400161E RID: 5662
		public float m_width;

		// Token: 0x0400161F RID: 5663
		public float m_arrowWidth;

		// Token: 0x04001620 RID: 5664
		public bool m_absoluteCoordinates;

		// Token: 0x04001621 RID: 5665
		public List<Vector2> m_vertices = new List<Vector2>();

		// Token: 0x04001622 RID: 5666
		public bool m_parsingPending;

		// Token: 0x04001623 RID: 5667
		public Vector2 m_startOffset;
	}
}
