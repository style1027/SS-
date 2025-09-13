using System;
using System.Collections.Generic;

namespace OpenTK
{
	// Token: 0x0200052C RID: 1324
	[Serializable]
	public struct BezierCurve
	{
		// Token: 0x17000317 RID: 791
		// (get) Token: 0x06003F3F RID: 16191 RVA: 0x000A727C File Offset: 0x000A547C
		public IList<Vector2> Points
		{
			get
			{
				return this.points;
			}
		}

		// Token: 0x06003F40 RID: 16192 RVA: 0x000A7284 File Offset: 0x000A5484
		public BezierCurve(IEnumerable<Vector2> points)
		{
			if (points == null)
			{
				throw new ArgumentNullException("points", "Must point to a valid list of Vector2 structures.");
			}
			this.points = new List<Vector2>(points);
			this.Parallel = 0f;
		}

		// Token: 0x06003F41 RID: 16193 RVA: 0x000A72B0 File Offset: 0x000A54B0
		public BezierCurve(params Vector2[] points)
		{
			if (points == null)
			{
				throw new ArgumentNullException("points", "Must point to a valid list of Vector2 structures.");
			}
			this.points = new List<Vector2>(points);
			this.Parallel = 0f;
		}

		// Token: 0x06003F42 RID: 16194 RVA: 0x000A72DC File Offset: 0x000A54DC
		public BezierCurve(float parallel, params Vector2[] points)
		{
			if (points == null)
			{
				throw new ArgumentNullException("points", "Must point to a valid list of Vector2 structures.");
			}
			this.Parallel = parallel;
			this.points = new List<Vector2>(points);
		}

		// Token: 0x06003F43 RID: 16195 RVA: 0x000A7304 File Offset: 0x000A5504
		public BezierCurve(float parallel, IEnumerable<Vector2> points)
		{
			if (points == null)
			{
				throw new ArgumentNullException("points", "Must point to a valid list of Vector2 structures.");
			}
			this.Parallel = parallel;
			this.points = new List<Vector2>(points);
		}

		// Token: 0x06003F44 RID: 16196 RVA: 0x000A732C File Offset: 0x000A552C
		public Vector2 CalculatePoint(float t)
		{
			return BezierCurve.CalculatePoint(this.points, t, this.Parallel);
		}

		// Token: 0x06003F45 RID: 16197 RVA: 0x000A7340 File Offset: 0x000A5540
		public float CalculateLength(float precision)
		{
			return BezierCurve.CalculateLength(this.points, precision, this.Parallel);
		}

		// Token: 0x06003F46 RID: 16198 RVA: 0x000A7354 File Offset: 0x000A5554
		public static float CalculateLength(IList<Vector2> points, float precision)
		{
			return BezierCurve.CalculateLength(points, precision, 0f);
		}

		// Token: 0x06003F47 RID: 16199 RVA: 0x000A7364 File Offset: 0x000A5564
		public static float CalculateLength(IList<Vector2> points, float precision, float parallel)
		{
			float num = 0f;
			Vector2 right = BezierCurve.CalculatePoint(points, 0f, parallel);
			for (float num2 = precision; num2 < 1f + precision; num2 += precision)
			{
				Vector2 vector = BezierCurve.CalculatePoint(points, num2, parallel);
				num += (vector - right).Length;
				right = vector;
			}
			return num;
		}

		// Token: 0x06003F48 RID: 16200 RVA: 0x000A73B8 File Offset: 0x000A55B8
		public static Vector2 CalculatePoint(IList<Vector2> points, float t)
		{
			return BezierCurve.CalculatePoint(points, t, 0f);
		}

		// Token: 0x06003F49 RID: 16201 RVA: 0x000A73C8 File Offset: 0x000A55C8
		public static Vector2 CalculatePoint(IList<Vector2> points, float t, float parallel)
		{
			Vector2 vector = default(Vector2);
			double x = 1.0 - (double)t;
			int num = 0;
			foreach (Vector2 vector2 in points)
			{
				float num2 = (float)MathHelper.BinomialCoefficient(points.Count - 1, num) * (float)(Math.Pow((double)t, (double)num) * Math.Pow(x, (double)(points.Count - 1 - num)));
				vector.X += num2 * vector2.X;
				vector.Y += num2 * vector2.Y;
				num++;
			}
			if (parallel == 0f)
			{
				return vector;
			}
			Vector2 vec = default(Vector2);
			if (t != 0f)
			{
				vec = vector - BezierCurve.CalculatePointOfDerivative(points, t);
			}
			else
			{
				vec = points[1] - points[0];
			}
			return vector + Vector2.Normalize(vec).PerpendicularRight * parallel;
		}

		// Token: 0x06003F4A RID: 16202 RVA: 0x000A74E4 File Offset: 0x000A56E4
		private static Vector2 CalculatePointOfDerivative(IList<Vector2> points, float t)
		{
			Vector2 result = default(Vector2);
			double x = 1.0 - (double)t;
			int num = 0;
			foreach (Vector2 vector in points)
			{
				float num2 = (float)MathHelper.BinomialCoefficient(points.Count - 2, num) * (float)(Math.Pow((double)t, (double)num) * Math.Pow(x, (double)(points.Count - 2 - num)));
				result.X += num2 * vector.X;
				result.Y += num2 * vector.Y;
				num++;
			}
			return result;
		}

		// Token: 0x04004DF9 RID: 19961
		private List<Vector2> points;

		// Token: 0x04004DFA RID: 19962
		public float Parallel;
	}
}
