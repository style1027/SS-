using System;
using System.Reflection;
using System.Reflection.Emit;
using System.Threading;
using MessagePack.Formatters;
using MessagePack.Internal;

namespace MessagePack.Resolvers
{
	/// <summary>
	/// EnumResolver by dynamic code generation, serialized underlying type.
	/// </summary>
	// Token: 0x02000034 RID: 52
	public sealed class DynamicEnumResolver : IFormatterResolver
	{
		// Token: 0x060001D3 RID: 467 RVA: 0x0000A571 File Offset: 0x00008771
		private DynamicEnumResolver()
		{
		}

		// Token: 0x060001D4 RID: 468 RVA: 0x0000A579 File Offset: 0x00008779
		static DynamicEnumResolver()
		{
			DynamicEnumResolver.DynamicAssembly = new Lazy<DynamicAssembly>(() => new DynamicAssembly("MessagePack.Resolvers.DynamicEnumResolver"));
		}

		// Token: 0x060001D5 RID: 469 RVA: 0x0000A5A5 File Offset: 0x000087A5
		public IMessagePackFormatter<T> GetFormatter<T>()
		{
			return DynamicEnumResolver.FormatterCache<T>.Formatter;
		}

		// Token: 0x060001D6 RID: 470 RVA: 0x0000A5AC File Offset: 0x000087AC
		private static TypeInfo BuildType(Type enumType)
		{
			Type underlyingType = Enum.GetUnderlyingType(enumType);
			Type type = typeof(IMessagePackFormatter<>).MakeGenericType(new Type[]
			{
				enumType
			});
			TypeInfo result;
			using (MonoProtection.EnterRefEmitLock())
			{
				TypeBuilder typeBuilder = DynamicEnumResolver.DynamicAssembly.Value.DefineType("MessagePack.Formatters." + enumType.FullName.Replace(".", "_") + "Formatter" + Interlocked.Increment(ref DynamicEnumResolver.nameSequence).ToString(), TypeAttributes.Public | TypeAttributes.Sealed, null, new Type[]
				{
					type
				});
				ILGenerator ilgenerator = typeBuilder.DefineMethod("Serialize", MethodAttributes.FamANDAssem | MethodAttributes.Family | MethodAttributes.Final | MethodAttributes.Virtual, null, new Type[]
				{
					typeof(MessagePackWriter).MakeByRefType(),
					enumType,
					typeof(MessagePackSerializerOptions)
				}).GetILGenerator();
				ilgenerator.Emit(OpCodes.Ldarg_1);
				ilgenerator.Emit(OpCodes.Ldarg_2);
				ilgenerator.Emit(OpCodes.Call, typeof(MessagePackWriter).GetRuntimeMethod("Write", new Type[]
				{
					underlyingType
				}));
				ilgenerator.Emit(OpCodes.Ret);
				ILGenerator ilgenerator2 = typeBuilder.DefineMethod("Deserialize", MethodAttributes.FamANDAssem | MethodAttributes.Family | MethodAttributes.Final | MethodAttributes.Virtual, enumType, new Type[]
				{
					typeof(MessagePackReader).MakeByRefType(),
					typeof(MessagePackSerializerOptions)
				}).GetILGenerator();
				ilgenerator2.Emit(OpCodes.Ldarg_1);
				ilgenerator2.Emit(OpCodes.Call, typeof(MessagePackReader).GetRuntimeMethod("Read" + underlyingType.Name, Type.EmptyTypes));
				ilgenerator2.Emit(OpCodes.Ret);
				result = typeBuilder.CreateTypeInfo();
			}
			return result;
		}

		/// <summary>
		/// The singleton instance that can be used.
		/// </summary>
		// Token: 0x040000DD RID: 221
		public static readonly DynamicEnumResolver Instance = new DynamicEnumResolver();

		// Token: 0x040000DE RID: 222
		private const string ModuleName = "MessagePack.Resolvers.DynamicEnumResolver";

		// Token: 0x040000DF RID: 223
		private static readonly Lazy<DynamicAssembly> DynamicAssembly;

		// Token: 0x040000E0 RID: 224
		private static int nameSequence = 0;

		// Token: 0x02000148 RID: 328
		private static class FormatterCache<T>
		{
			// Token: 0x06000696 RID: 1686 RVA: 0x0001F6FC File Offset: 0x0001D8FC
			static FormatterCache()
			{
				TypeInfo typeInfo = typeof(T).GetTypeInfo();
				if (typeInfo.IsNullable())
				{
					typeInfo = typeInfo.GenericTypeArguments[0].GetTypeInfo();
					if (!typeInfo.IsEnum)
					{
						return;
					}
					object formatterDynamic = DynamicEnumResolver.Instance.GetFormatterDynamic(typeInfo.AsType());
					if (formatterDynamic == null)
					{
						return;
					}
					DynamicEnumResolver.FormatterCache<T>.Formatter = (IMessagePackFormatter<T>)Activator.CreateInstance(typeof(StaticNullableFormatter<>).MakeGenericType(new Type[]
					{
						typeInfo.AsType()
					}), new object[]
					{
						formatterDynamic
					});
					return;
				}
				else
				{
					if (!typeInfo.IsEnum)
					{
						return;
					}
					DynamicEnumResolver.FormatterCache<T>.Formatter = (IMessagePackFormatter<T>)Activator.CreateInstance(DynamicEnumResolver.BuildType(typeof(T)).AsType());
					return;
				}
			}

			// Token: 0x04000288 RID: 648
			public static readonly IMessagePackFormatter<T> Formatter;
		}
	}
}
