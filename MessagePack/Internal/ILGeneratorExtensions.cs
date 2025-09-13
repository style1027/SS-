using System;
using System.Linq;
using System.Reflection;
using System.Reflection.Emit;

namespace MessagePack.Internal
{
	/// <summary>
	/// Provides optimized generation code and helpers.
	/// </summary>
	// Token: 0x02000059 RID: 89
	internal static class ILGeneratorExtensions
	{
		/// <summary>
		/// Loads the local variable at a specific index onto the evaluation stack.
		/// </summary>
		// Token: 0x060002CC RID: 716 RVA: 0x00011124 File Offset: 0x0000F324
		public static void EmitLdloc(this ILGenerator il, int index)
		{
			checked
			{
				switch (index)
				{
				case 0:
					il.Emit(OpCodes.Ldloc_0);
					return;
				case 1:
					il.Emit(OpCodes.Ldloc_1);
					return;
				case 2:
					il.Emit(OpCodes.Ldloc_2);
					return;
				case 3:
					il.Emit(OpCodes.Ldloc_3);
					return;
				default:
					if (index <= 255)
					{
						il.Emit(OpCodes.Ldloc_S, (byte)index);
						return;
					}
					il.Emit(OpCodes.Ldloc, (short)index);
					return;
				}
			}
		}

		// Token: 0x060002CD RID: 717 RVA: 0x0001119C File Offset: 0x0000F39C
		public static void EmitLdloc(this ILGenerator il, LocalBuilder local)
		{
			il.EmitLdloc(local.LocalIndex);
		}

		/// <summary>
		/// Pops the current value from the top of the evaluation stack and stores it in a the local variable list at a specified index.
		/// </summary>
		// Token: 0x060002CE RID: 718 RVA: 0x000111AC File Offset: 0x0000F3AC
		public static void EmitStloc(this ILGenerator il, int index)
		{
			checked
			{
				switch (index)
				{
				case 0:
					il.Emit(OpCodes.Stloc_0);
					return;
				case 1:
					il.Emit(OpCodes.Stloc_1);
					return;
				case 2:
					il.Emit(OpCodes.Stloc_2);
					return;
				case 3:
					il.Emit(OpCodes.Stloc_3);
					return;
				default:
					if (index <= 255)
					{
						il.Emit(OpCodes.Stloc_S, (byte)index);
						return;
					}
					il.Emit(OpCodes.Stloc, (short)index);
					return;
				}
			}
		}

		// Token: 0x060002CF RID: 719 RVA: 0x00011224 File Offset: 0x0000F424
		public static void EmitStloc(this ILGenerator il, LocalBuilder local)
		{
			il.EmitStloc(local.LocalIndex);
		}

		/// <summary>
		/// Loads the address of the local variable at a specific index onto the evaluation statck.
		/// </summary>
		// Token: 0x060002D0 RID: 720 RVA: 0x00011232 File Offset: 0x0000F432
		public static void EmitLdloca(this ILGenerator il, int index)
		{
			checked
			{
				if (index <= 255)
				{
					il.Emit(OpCodes.Ldloca_S, (byte)index);
					return;
				}
				il.Emit(OpCodes.Ldloca, (short)index);
			}
		}

		// Token: 0x060002D1 RID: 721 RVA: 0x00011257 File Offset: 0x0000F457
		public static void EmitLdloca(this ILGenerator il, LocalBuilder local)
		{
			il.EmitLdloca(local.LocalIndex);
		}

		// Token: 0x060002D2 RID: 722 RVA: 0x00011265 File Offset: 0x0000F465
		public static void EmitTrue(this ILGenerator il)
		{
			il.EmitBoolean(true);
		}

		// Token: 0x060002D3 RID: 723 RVA: 0x0001126E File Offset: 0x0000F46E
		public static void EmitFalse(this ILGenerator il)
		{
			il.EmitBoolean(false);
		}

		// Token: 0x060002D4 RID: 724 RVA: 0x00011277 File Offset: 0x0000F477
		public static void EmitBoolean(this ILGenerator il, bool value)
		{
			il.EmitLdc_I4(value ? 1 : 0);
		}

		/// <summary>
		/// Pushes a supplied value of type int32 onto the evaluation stack as an int32.
		/// </summary>
		// Token: 0x060002D5 RID: 725 RVA: 0x00011288 File Offset: 0x0000F488
		public static void EmitLdc_I4(this ILGenerator il, int value)
		{
			switch (value)
			{
			case -1:
				il.Emit(OpCodes.Ldc_I4_M1);
				return;
			case 0:
				il.Emit(OpCodes.Ldc_I4_0);
				return;
			case 1:
				il.Emit(OpCodes.Ldc_I4_1);
				return;
			case 2:
				il.Emit(OpCodes.Ldc_I4_2);
				return;
			case 3:
				il.Emit(OpCodes.Ldc_I4_3);
				return;
			case 4:
				il.Emit(OpCodes.Ldc_I4_4);
				return;
			case 5:
				il.Emit(OpCodes.Ldc_I4_5);
				return;
			case 6:
				il.Emit(OpCodes.Ldc_I4_6);
				return;
			case 7:
				il.Emit(OpCodes.Ldc_I4_7);
				return;
			case 8:
				il.Emit(OpCodes.Ldc_I4_8);
				return;
			default:
				if (value >= -128 && value <= 127)
				{
					il.Emit(OpCodes.Ldc_I4_S, checked((sbyte)value));
					return;
				}
				il.Emit(OpCodes.Ldc_I4, value);
				return;
			}
		}

		// Token: 0x060002D6 RID: 726 RVA: 0x00011363 File Offset: 0x0000F563
		public static void EmitUnboxOrCast(this ILGenerator il, Type type)
		{
			if (type.GetTypeInfo().IsValueType)
			{
				il.Emit(OpCodes.Unbox_Any, type);
				return;
			}
			il.Emit(OpCodes.Castclass, type);
		}

		// Token: 0x060002D7 RID: 727 RVA: 0x0001138B File Offset: 0x0000F58B
		public static void EmitBoxOrDoNothing(this ILGenerator il, Type type)
		{
			if (type.GetTypeInfo().IsValueType)
			{
				il.Emit(OpCodes.Box, type);
			}
		}

		// Token: 0x060002D8 RID: 728 RVA: 0x000113A8 File Offset: 0x0000F5A8
		public static void EmitLdarg(this ILGenerator il, int index)
		{
			switch (index)
			{
			case 0:
				il.Emit(OpCodes.Ldarg_0);
				return;
			case 1:
				il.Emit(OpCodes.Ldarg_1);
				return;
			case 2:
				il.Emit(OpCodes.Ldarg_2);
				return;
			case 3:
				il.Emit(OpCodes.Ldarg_3);
				return;
			default:
				if (index <= 255)
				{
					il.Emit(OpCodes.Ldarg_S, checked((byte)index));
					return;
				}
				il.Emit(OpCodes.Ldarg, index);
				return;
			}
		}

		// Token: 0x060002D9 RID: 729 RVA: 0x0001141F File Offset: 0x0000F61F
		public static void EmitLoadThis(this ILGenerator il)
		{
			il.EmitLdarg(0);
		}

		// Token: 0x060002DA RID: 730 RVA: 0x00011428 File Offset: 0x0000F628
		public static void EmitLdarga(this ILGenerator il, int index)
		{
			if (index <= 255)
			{
				il.Emit(OpCodes.Ldarga_S, checked((byte)index));
				return;
			}
			il.Emit(OpCodes.Ldarga, index);
		}

		// Token: 0x060002DB RID: 731 RVA: 0x0001144C File Offset: 0x0000F64C
		public static void EmitStarg(this ILGenerator il, int index)
		{
			if (index <= 255)
			{
				il.Emit(OpCodes.Starg_S, checked((byte)index));
				return;
			}
			il.Emit(OpCodes.Starg, index);
		}

		/// <summary>
		/// Helper for Pop op.
		/// </summary>
		// Token: 0x060002DC RID: 732 RVA: 0x00011470 File Offset: 0x0000F670
		public static void EmitPop(this ILGenerator il, int count)
		{
			checked
			{
				for (int i = 0; i < count; i++)
				{
					il.Emit(OpCodes.Pop);
				}
			}
		}

		// Token: 0x060002DD RID: 733 RVA: 0x00011494 File Offset: 0x0000F694
		public static void EmitCall(this ILGenerator il, MethodInfo methodInfo)
		{
			if (methodInfo.IsFinal || !methodInfo.IsVirtual)
			{
				il.Emit(OpCodes.Call, methodInfo);
				return;
			}
			il.Emit(OpCodes.Callvirt, methodInfo);
		}

		// Token: 0x060002DE RID: 734 RVA: 0x000114BF File Offset: 0x0000F6BF
		public static void EmitLdfld(this ILGenerator il, FieldInfo fieldInfo)
		{
			il.Emit(OpCodes.Ldfld, fieldInfo);
		}

		// Token: 0x060002DF RID: 735 RVA: 0x000114CD File Offset: 0x0000F6CD
		public static void EmitLdsfld(this ILGenerator il, FieldInfo fieldInfo)
		{
			il.Emit(OpCodes.Ldsfld, fieldInfo);
		}

		// Token: 0x060002E0 RID: 736 RVA: 0x000114DB File Offset: 0x0000F6DB
		public static void EmitRet(this ILGenerator il)
		{
			il.Emit(OpCodes.Ret);
		}

		// Token: 0x060002E1 RID: 737 RVA: 0x000114E8 File Offset: 0x0000F6E8
		public static void EmitIntZeroReturn(this ILGenerator il)
		{
			il.EmitLdc_I4(0);
			il.Emit(OpCodes.Ret);
		}

		// Token: 0x060002E2 RID: 738 RVA: 0x000114FC File Offset: 0x0000F6FC
		public static void EmitNullReturn(this ILGenerator il)
		{
			il.Emit(OpCodes.Ldnull);
			il.Emit(OpCodes.Ret);
		}

		// Token: 0x060002E3 RID: 739 RVA: 0x00011514 File Offset: 0x0000F714
		public static void EmitULong(this ILGenerator il, ulong value)
		{
			il.Emit(OpCodes.Ldc_I8, (long)value);
		}

		// Token: 0x060002E4 RID: 740 RVA: 0x00011524 File Offset: 0x0000F724
		public static void EmitThrowNotimplemented(this ILGenerator il)
		{
			il.Emit(OpCodes.Newobj, typeof(NotImplementedException).GetTypeInfo().DeclaredConstructors.First((ConstructorInfo x) => x.GetParameters().Length == 0));
			il.Emit(OpCodes.Throw);
		}

		/// <summary>for  var i = 0, i ..., i++. </summary>
		// Token: 0x060002E5 RID: 741 RVA: 0x00011580 File Offset: 0x0000F780
		public static void EmitIncrementFor(this ILGenerator il, LocalBuilder conditionGreater, Action<LocalBuilder> emitBody)
		{
			Label label = il.DefineLabel();
			Label label2 = il.DefineLabel();
			LocalBuilder localBuilder = il.DeclareLocal(typeof(int));
			il.EmitLdc_I4(0);
			il.EmitStloc(localBuilder);
			il.Emit(OpCodes.Br, label2);
			il.MarkLabel(label);
			emitBody(localBuilder);
			il.EmitLdloc(localBuilder);
			il.EmitLdc_I4(1);
			il.Emit(OpCodes.Add);
			il.EmitStloc(localBuilder);
			il.MarkLabel(label2);
			il.EmitLdloc(localBuilder);
			il.EmitLdloc(conditionGreater);
			il.Emit(OpCodes.Blt, label);
		}
	}
}
