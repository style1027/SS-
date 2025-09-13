using System;
using System.Drawing;

namespace Engine.Serialization
{
	// Token: 0x020000E8 RID: 232
	internal class SystemDrawingTypesConverters
	{
		// Token: 0x02000187 RID: 391
		[HumanReadableConverter(typeof(Color))]
		internal class ColorStringConverter : IHumanReadableConverter
		{
			// Token: 0x06000D65 RID: 3429 RVA: 0x000415F8 File Offset: 0x0003F7F8
			public string ConvertToString(object value)
			{
				Color color = (Color)value;
				bool flag = color.A != byte.MaxValue;
				string result;
				if (flag)
				{
					result = HumanReadableConverter.ValuesListToString<byte>(',', new byte[]
					{
						color.A,
						color.R,
						color.G,
						color.B
					});
				}
				else
				{
					result = HumanReadableConverter.ValuesListToString<byte>(',', new byte[]
					{
						color.R,
						color.G,
						color.B
					});
				}
				return result;
			}

			// Token: 0x06000D66 RID: 3430 RVA: 0x0004168C File Offset: 0x0003F88C
			public object ConvertFromString(Type type, string data)
			{
				data = data.Trim();
				bool flag = data.Length > 0;
				if (flag)
				{
					bool flag2 = !char.IsDigit(data[0]) && data[0] != '-' && data[0] != '+';
					object result;
					if (flag2)
					{
						result = Color.FromName(data);
					}
					else
					{
						byte[] array = HumanReadableConverter.ValuesListFromString<byte>(',', data);
						bool flag3 = array.Length == 3;
						if (flag3)
						{
							result = Color.FromArgb((int)array[0], (int)array[1], (int)array[2]);
						}
						else
						{
							bool flag4 = array.Length == 4;
							if (!flag4)
							{
								goto IL_AD;
							}
							result = Color.FromArgb((int)array[0], (int)array[1], (int)array[2], (int)array[3]);
						}
					}
					return result;
				}
				IL_AD:
				throw new InvalidOperationException(string.Concat(new string[]
				{
					"Cannot convert string \"",
					data,
					"\" to a value of type ",
					type.FullName,
					"."
				}));
			}
		}

		// Token: 0x02000188 RID: 392
		[HumanReadableConverter(typeof(Point))]
		internal class PointStringConverter : IHumanReadableConverter
		{
			// Token: 0x06000D68 RID: 3432 RVA: 0x00041788 File Offset: 0x0003F988
			public string ConvertToString(object value)
			{
				Point point = (Point)value;
				return HumanReadableConverter.ValuesListToString<int>(',', new int[]
				{
					point.X,
					point.Y
				});
			}

			// Token: 0x06000D69 RID: 3433 RVA: 0x000417C4 File Offset: 0x0003F9C4
			public object ConvertFromString(Type type, string data)
			{
				int[] array = HumanReadableConverter.ValuesListFromString<int>(',', data);
				bool flag = array.Length == 2;
				if (flag)
				{
					return new Point(array[0], array[1]);
				}
				throw new InvalidOperationException(string.Concat(new string[]
				{
					"Cannot convert string \"",
					data,
					"\" to a value of type ",
					type.FullName,
					"."
				}));
			}
		}

		// Token: 0x02000189 RID: 393
		[HumanReadableConverter(typeof(PointF))]
		internal class PointFStringConverter : IHumanReadableConverter
		{
			// Token: 0x06000D6B RID: 3435 RVA: 0x0004183C File Offset: 0x0003FA3C
			public string ConvertToString(object value)
			{
				PointF pointF = (PointF)value;
				return HumanReadableConverter.ValuesListToString<float>(',', new float[]
				{
					pointF.X,
					pointF.Y
				});
			}

			// Token: 0x06000D6C RID: 3436 RVA: 0x00041878 File Offset: 0x0003FA78
			public object ConvertFromString(Type type, string data)
			{
				float[] array = HumanReadableConverter.ValuesListFromString<float>(',', data);
				bool flag = array.Length == 2;
				if (flag)
				{
					return new PointF(array[0], array[1]);
				}
				throw new InvalidOperationException(string.Concat(new string[]
				{
					"Cannot convert string \"",
					data,
					"\" to a value of type ",
					type.FullName,
					"."
				}));
			}
		}

		// Token: 0x0200018A RID: 394
		[HumanReadableConverter(typeof(Size))]
		internal class SizeStringConverter : IHumanReadableConverter
		{
			// Token: 0x06000D6E RID: 3438 RVA: 0x000418F0 File Offset: 0x0003FAF0
			public string ConvertToString(object value)
			{
				Size size = (Size)value;
				return HumanReadableConverter.ValuesListToString<int>(',', new int[]
				{
					size.Width,
					size.Height
				});
			}

			// Token: 0x06000D6F RID: 3439 RVA: 0x0004192C File Offset: 0x0003FB2C
			public object ConvertFromString(Type type, string data)
			{
				int[] array = HumanReadableConverter.ValuesListFromString<int>(',', data);
				bool flag = array.Length == 2;
				if (flag)
				{
					return new Size(array[0], array[1]);
				}
				throw new InvalidOperationException(string.Concat(new string[]
				{
					"Cannot convert string \"",
					data,
					"\" to a value of type ",
					type.FullName,
					"."
				}));
			}
		}

		// Token: 0x0200018B RID: 395
		[HumanReadableConverter(typeof(SizeF))]
		internal class SizeFStringConverter : IHumanReadableConverter
		{
			// Token: 0x06000D71 RID: 3441 RVA: 0x000419A4 File Offset: 0x0003FBA4
			public string ConvertToString(object value)
			{
				SizeF sizeF = (SizeF)value;
				return HumanReadableConverter.ValuesListToString<float>(',', new float[]
				{
					sizeF.Width,
					sizeF.Height
				});
			}

			// Token: 0x06000D72 RID: 3442 RVA: 0x000419E0 File Offset: 0x0003FBE0
			public object ConvertFromString(Type type, string data)
			{
				float[] array = HumanReadableConverter.ValuesListFromString<float>(',', data);
				bool flag = array.Length == 2;
				if (flag)
				{
					return new SizeF(array[0], array[1]);
				}
				throw new InvalidOperationException(string.Concat(new string[]
				{
					"Cannot convert string \"",
					data,
					"\" to a value of type ",
					type.FullName,
					"."
				}));
			}
		}

		// Token: 0x0200018C RID: 396
		[HumanReadableConverter(typeof(Rectangle))]
		internal class RectangleStringConverter : IHumanReadableConverter
		{
			// Token: 0x06000D74 RID: 3444 RVA: 0x00041A58 File Offset: 0x0003FC58
			public string ConvertToString(object value)
			{
				Rectangle rectangle = (Rectangle)value;
				return HumanReadableConverter.ValuesListToString<int>(',', new int[]
				{
					rectangle.X,
					rectangle.Y,
					rectangle.Width,
					rectangle.Height
				});
			}

			// Token: 0x06000D75 RID: 3445 RVA: 0x00041AA8 File Offset: 0x0003FCA8
			public object ConvertFromString(Type type, string data)
			{
				int[] array = HumanReadableConverter.ValuesListFromString<int>(',', data);
				bool flag = array.Length == 4;
				if (flag)
				{
					return new Rectangle(array[0], array[1], array[2], array[3]);
				}
				throw new InvalidOperationException(string.Concat(new string[]
				{
					"Cannot convert string \"",
					data,
					"\" to a value of type ",
					type.FullName,
					"."
				}));
			}
		}

		// Token: 0x0200018D RID: 397
		[HumanReadableConverter(typeof(RectangleF))]
		internal class RectangleFStringConverter : IHumanReadableConverter
		{
			// Token: 0x06000D77 RID: 3447 RVA: 0x00041B24 File Offset: 0x0003FD24
			public string ConvertToString(object value)
			{
				RectangleF rectangleF = (RectangleF)value;
				return HumanReadableConverter.ValuesListToString<float>(',', new float[]
				{
					rectangleF.X,
					rectangleF.Y,
					rectangleF.Width,
					rectangleF.Height
				});
			}

			// Token: 0x06000D78 RID: 3448 RVA: 0x00041B74 File Offset: 0x0003FD74
			public object ConvertFromString(Type type, string data)
			{
				float[] array = HumanReadableConverter.ValuesListFromString<float>(',', data);
				bool flag = array.Length == 4;
				if (flag)
				{
					return new RectangleF(array[0], array[1], array[2], array[3]);
				}
				throw new InvalidOperationException(string.Concat(new string[]
				{
					"Cannot convert string \"",
					data,
					"\" to a value of type ",
					type.FullName,
					"."
				}));
			}
		}
	}
}
