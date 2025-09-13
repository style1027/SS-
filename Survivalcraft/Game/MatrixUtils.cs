using System;
using Engine;

namespace Game
{
	// Token: 0x020002FF RID: 767
	internal class MatrixUtils
	{
		// Token: 0x060019EA RID: 6634 RVA: 0x000F0950 File Offset: 0x000EEB50
		public static Matrix CreateScaleTranslation(float sx, float sy, float tx, float ty)
		{
			return new Matrix(sx, 0f, 0f, 0f, 0f, sy, 0f, 0f, 0f, 0f, 1f, 0f, tx, ty, 0f, 1f);
		}
	}
}
