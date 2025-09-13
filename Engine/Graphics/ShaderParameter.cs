using System;

namespace Engine.Graphics
{
	// Token: 0x02000142 RID: 322
	public sealed class ShaderParameter
	{
		// Token: 0x06000C0E RID: 3086 RVA: 0x0003D0C9 File Offset: 0x0003B2C9
		internal ShaderParameter()
		{
		}

		// Token: 0x06000C0F RID: 3087 RVA: 0x0003D0DA File Offset: 0x0003B2DA
		public void SetValue(float value)
		{
		}

		// Token: 0x06000C10 RID: 3088 RVA: 0x0003D0DD File Offset: 0x0003B2DD
		public void SetValue(float[] value, int count)
		{
		}

		// Token: 0x06000C11 RID: 3089 RVA: 0x0003D0E0 File Offset: 0x0003B2E0
		public void SetValue(Vector2 value)
		{
		}

		// Token: 0x06000C12 RID: 3090 RVA: 0x0003D0E3 File Offset: 0x0003B2E3
		public void SetValue(Vector2[] value, int count)
		{
		}

		// Token: 0x06000C13 RID: 3091 RVA: 0x0003D0E6 File Offset: 0x0003B2E6
		public void SetValue(Vector3 value)
		{
		}

		// Token: 0x06000C14 RID: 3092 RVA: 0x0003D0E9 File Offset: 0x0003B2E9
		public void SetValue(Vector3[] value, int count)
		{
		}

		// Token: 0x06000C15 RID: 3093 RVA: 0x0003D0EC File Offset: 0x0003B2EC
		public void SetValue(Vector4 value)
		{
		}

		// Token: 0x06000C16 RID: 3094 RVA: 0x0003D0EF File Offset: 0x0003B2EF
		public void SetValue(Vector4[] value, int count)
		{
		}

		// Token: 0x06000C17 RID: 3095 RVA: 0x0003D0F2 File Offset: 0x0003B2F2
		public void SetValue(Matrix value)
		{
		}

		// Token: 0x06000C18 RID: 3096 RVA: 0x0003D0F5 File Offset: 0x0003B2F5
		public void SetValue(Matrix[] value, int count)
		{
		}

		// Token: 0x06000C19 RID: 3097 RVA: 0x0003D0F8 File Offset: 0x0003B2F8
		public void SetValue(Texture2D value)
		{
		}

		// Token: 0x06000C1A RID: 3098 RVA: 0x0003D0FB File Offset: 0x0003B2FB
		public void SetValue(SamplerState value)
		{
		}

		// Token: 0x0400057B RID: 1403
		internal int Location;

		// Token: 0x0400057C RID: 1404
		internal float[] Value;

		// Token: 0x0400057D RID: 1405
		internal object Resource;

		// Token: 0x0400057E RID: 1406
		internal bool IsChanged = true;

		// Token: 0x0400057F RID: 1407
		public readonly Shader Shader;

		// Token: 0x04000580 RID: 1408
		public readonly string Name;

		// Token: 0x04000581 RID: 1409
		public readonly ShaderParameterType Type;

		// Token: 0x04000582 RID: 1410
		public readonly int Count;
	}
}
