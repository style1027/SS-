using System;
using System.Linq;
using Engine;
using Engine.Serialization;

namespace Game
{
	// Token: 0x02000147 RID: 327
	public struct FloatCurve
	{
		// Token: 0x0600065F RID: 1631 RVA: 0x00025B5B File Offset: 0x00023D5B
		public FloatCurve(params Vector2[] points)
		{
			this.Points = points.ToArray<Vector2>();
		}

		// Token: 0x06000660 RID: 1632 RVA: 0x00025B6C File Offset: 0x00023D6C
		public float Sample(float x)
		{
			if (this.Points == null || this.Points.Length == 0)
			{
				return 0f;
			}
			int num = -1;
			for (int i = 0; i < this.Points.Length; i++)
			{
				if (this.Points[i].X > x)
				{
					num = i;
					break;
				}
			}
			if (num < 0)
			{
				return this.Points[this.Points.Length - 1].Y;
			}
			if (num == 0)
			{
				return this.Points[0].Y;
			}
			Vector2 vector = this.Points[num - 1];
			Vector2 vector2 = this.Points[num];
			return MathUtils.Lerp(vector.Y, vector2.Y, MathUtils.LinearStep(vector.X, vector2.X, x));
		}

		// Token: 0x04000309 RID: 777
		public Vector2[] Points;

		// Token: 0x02000514 RID: 1300
		private class HumanReadableConverter : IHumanReadableConverter
		{
			// Token: 0x06002B92 RID: 11154 RVA: 0x001589D4 File Offset: 0x00156BD4
			public string ConvertToString(object value)
			{
				return Engine.Serialization.HumanReadableConverter.ValuesListToString<Vector2>('|', ((FloatCurve)value).Points ?? Array.Empty<Vector2>());
			}

			// Token: 0x06002B93 RID: 11155 RVA: 0x001589F1 File Offset: 0x00156BF1
			public object ConvertFromString(Type type, string data)
			{
				return new FloatCurve(Engine.Serialization.HumanReadableConverter.ValuesListFromString<Vector2>('|', data));
			}
		}
	}
}
