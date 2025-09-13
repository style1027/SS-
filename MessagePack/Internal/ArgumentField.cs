using System;
using System.Reflection;
using System.Reflection.Emit;

namespace MessagePack.Internal
{
	// Token: 0x02000058 RID: 88
	internal struct ArgumentField
	{
		// Token: 0x060002C6 RID: 710 RVA: 0x0001105E File Offset: 0x0000F25E
		public ArgumentField(ILGenerator il, int i, bool @ref = false)
		{
			this.il = il;
			this.i = i;
			this.@ref = @ref;
		}

		// Token: 0x060002C7 RID: 711 RVA: 0x00011078 File Offset: 0x0000F278
		public ArgumentField(ILGenerator il, int i, Type type)
		{
			this.il = il;
			this.i = i;
			TypeInfo typeInfo = type.GetTypeInfo();
			this.@ref = (!typeInfo.IsClass && !typeInfo.IsInterface && !typeInfo.IsAbstract);
		}

		// Token: 0x060002C8 RID: 712 RVA: 0x000110BC File Offset: 0x0000F2BC
		public void EmitLoad()
		{
			if (this.@ref)
			{
				this.il.EmitLdarga(this.i);
				return;
			}
			this.il.EmitLdarg(this.i);
		}

		// Token: 0x060002C9 RID: 713 RVA: 0x000110E9 File Offset: 0x0000F2E9
		public void EmitLdarg()
		{
			this.il.EmitLdarg(this.i);
		}

		// Token: 0x060002CA RID: 714 RVA: 0x000110FC File Offset: 0x0000F2FC
		public void EmitLdarga()
		{
			this.il.EmitLdarga(this.i);
		}

		// Token: 0x060002CB RID: 715 RVA: 0x0001110F File Offset: 0x0000F30F
		public void EmitStore()
		{
			this.il.EmitStarg(this.i);
		}

		// Token: 0x0400016E RID: 366
		private readonly int i;

		// Token: 0x0400016F RID: 367
		private readonly bool @ref;

		// Token: 0x04000170 RID: 368
		private readonly ILGenerator il;
	}
}
