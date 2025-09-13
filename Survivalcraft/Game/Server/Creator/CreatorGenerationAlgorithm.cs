using System;
using System.Collections.Generic;
using Engine;

namespace Game.Server.Creator
{
	// Token: 0x0200043D RID: 1085
	public static class CreatorGenerationAlgorithm
	{
		// Token: 0x0600251C RID: 9500 RVA: 0x00141794 File Offset: 0x0013F994
		public static void StartEnd(ref Point3 Start, ref Point3 End)
		{
			if (Start.X < End.X)
			{
				int num = Start.X;
				Start.X = End.X;
				End.X = num;
			}
			if (Start.Y < End.Y)
			{
				int num2 = Start.Y;
				Start.Y = End.Y;
				End.Y = num2;
			}
			if (Start.Z < End.Z)
			{
				int num3 = Start.Z;
				Start.Z = End.Z;
				End.Z = num3;
			}
		}

		// Token: 0x0600251D RID: 9501 RVA: 0x00141819 File Offset: 0x0013FA19
		public static IEnumerable<Point3> Rectangular(Point3 Start, Point3 End, bool? type = null)
		{
			CreatorGenerationAlgorithm.<Rectangular>d__1 <Rectangular>d__ = new CreatorGenerationAlgorithm.<Rectangular>d__1(-2);
			<Rectangular>d__.<>3__Start = Start;
			<Rectangular>d__.<>3__End = End;
			<Rectangular>d__.<>3__type = type;
			return <Rectangular>d__;
		}
	}
}
