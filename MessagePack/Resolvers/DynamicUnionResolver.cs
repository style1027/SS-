using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Reflection.Emit;
using System.Text.RegularExpressions;
using System.Threading;
using MessagePack.Formatters;
using MessagePack.Internal;

namespace MessagePack.Resolvers
{
	/// <summary>
	/// UnionResolver by dynamic code generation.
	/// </summary>
	// Token: 0x0200003A RID: 58
	public sealed class DynamicUnionResolver : IFormatterResolver
	{
		// Token: 0x060001E6 RID: 486 RVA: 0x0000A844 File Offset: 0x00008A44
		static DynamicUnionResolver()
		{
			DynamicUnionResolver.Instance = new DynamicUnionResolver();
			DynamicUnionResolver.Options = new MessagePackSerializerOptions(DynamicUnionResolver.Instance);
			DynamicUnionResolver.DynamicAssembly = new Lazy<DynamicAssembly>(() => new DynamicAssembly("MessagePack.Resolvers.DynamicUnionResolver"));
		}

		// Token: 0x060001E7 RID: 487 RVA: 0x0000AB8E File Offset: 0x00008D8E
		private DynamicUnionResolver()
		{
		}

		// Token: 0x060001E8 RID: 488 RVA: 0x0000AB96 File Offset: 0x00008D96
		public IMessagePackFormatter<T> GetFormatter<T>()
		{
			return DynamicUnionResolver.FormatterCache<T>.Formatter;
		}

		// Token: 0x060001E9 RID: 489 RVA: 0x0000ABA0 File Offset: 0x00008DA0
		private static TypeInfo BuildType(Type type)
		{
			TypeInfo typeInfo = type.GetTypeInfo();
			UnionAttribute[] array = (from x in typeInfo.GetCustomAttributes<UnionAttribute>()
			orderby x.Key
			select x).ToArray<UnionAttribute>();
			if (array.Length == 0)
			{
				return null;
			}
			if (!typeInfo.IsInterface && !typeInfo.IsAbstract)
			{
				throw new MessagePackDynamicUnionResolverException("Union can only be interface or abstract class. Type:" + type.Name);
			}
			HashSet<int> hashSet = new HashSet<int>();
			HashSet<Type> hashSet2 = new HashSet<Type>();
			foreach (UnionAttribute unionAttribute in array)
			{
				if (!hashSet.Add(unionAttribute.Key))
				{
					throw new MessagePackDynamicUnionResolverException("Same union key has found. Type:" + type.Name + " Key:" + unionAttribute.Key.ToString());
				}
				if (!hashSet2.Add(unionAttribute.SubType))
				{
					string str = "Same union subType has found. Type:";
					string name = type.Name;
					string str2 = " SubType: ";
					Type subType = unionAttribute.SubType;
					throw new MessagePackDynamicUnionResolverException(str + name + str2 + ((subType != null) ? subType.ToString() : null));
				}
			}
			Type type2 = typeof(IMessagePackFormatter<>).MakeGenericType(new Type[]
			{
				type
			});
			TypeInfo result;
			using (MonoProtection.EnterRefEmitLock())
			{
				TypeBuilder typeBuilder = DynamicUnionResolver.DynamicAssembly.Value.DefineType("MessagePack.Formatters." + DynamicUnionResolver.SubtractFullNameRegex.Replace(type.FullName, string.Empty).Replace(".", "_") + "Formatter" + Interlocked.Increment(ref DynamicUnionResolver.nameSequence).ToString(), TypeAttributes.Public | TypeAttributes.Sealed, null, new Type[]
				{
					type2
				});
				ConstructorBuilder constructorBuilder = typeBuilder.DefineConstructor(MethodAttributes.Public, CallingConventions.Standard, Type.EmptyTypes);
				FieldBuilder typeToKeyAndJumpMap = typeBuilder.DefineField("typeToKeyAndJumpMap", typeof(Dictionary<RuntimeTypeHandle, KeyValuePair<int, int>>), FieldAttributes.Private | FieldAttributes.InitOnly);
				FieldBuilder keyToJumpMap = typeBuilder.DefineField("keyToJumpMap", typeof(Dictionary<int, int>), FieldAttributes.Private | FieldAttributes.InitOnly);
				ILGenerator ilgenerator = constructorBuilder.GetILGenerator();
				DynamicUnionResolver.BuildConstructor(type, array, constructorBuilder, typeToKeyAndJumpMap, keyToJumpMap, ilgenerator);
				MethodBuilder methodBuilder = typeBuilder.DefineMethod("Serialize", MethodAttributes.FamANDAssem | MethodAttributes.Family | MethodAttributes.Final | MethodAttributes.Virtual | MethodAttributes.HideBySig | MethodAttributes.VtableLayoutMask, null, new Type[]
				{
					typeof(MessagePackWriter).MakeByRefType(),
					type,
					typeof(MessagePackSerializerOptions)
				});
				ILGenerator ilgenerator2 = methodBuilder.GetILGenerator();
				DynamicUnionResolver.BuildSerialize(type, array, methodBuilder, typeToKeyAndJumpMap, ilgenerator2);
				MethodBuilder methodBuilder2 = typeBuilder.DefineMethod("Deserialize", MethodAttributes.FamANDAssem | MethodAttributes.Family | MethodAttributes.Final | MethodAttributes.Virtual | MethodAttributes.HideBySig | MethodAttributes.VtableLayoutMask, type, new Type[]
				{
					DynamicUnionResolver.refMessagePackReader,
					typeof(MessagePackSerializerOptions)
				});
				ILGenerator ilgenerator3 = methodBuilder2.GetILGenerator();
				DynamicUnionResolver.BuildDeserialize(type, array, methodBuilder2, keyToJumpMap, ilgenerator3);
				result = typeBuilder.CreateTypeInfo();
			}
			return result;
		}

		// Token: 0x060001EA RID: 490 RVA: 0x0000AE74 File Offset: 0x00009074
		private static void BuildConstructor(Type type, UnionAttribute[] infos, ConstructorInfo method, FieldBuilder typeToKeyAndJumpMap, FieldBuilder keyToJumpMap, ILGenerator il)
		{
			il.EmitLdarg(0);
			il.Emit(OpCodes.Call, DynamicUnionResolver.objectCtor);
			il.EmitLdarg(0);
			il.EmitLdc_I4(infos.Length);
			il.Emit(OpCodes.Ldsfld, DynamicUnionResolver.runtimeTypeHandleEqualityComparer);
			il.Emit(OpCodes.Newobj, DynamicUnionResolver.typeMapDictionaryConstructor);
			int num = 0;
			checked
			{
				foreach (UnionAttribute unionAttribute in infos)
				{
					il.Emit(OpCodes.Dup);
					il.Emit(OpCodes.Ldtoken, unionAttribute.SubType);
					il.EmitLdc_I4(unionAttribute.Key);
					il.EmitLdc_I4(num);
					il.Emit(OpCodes.Newobj, DynamicUnionResolver.intIntKeyValuePairConstructor);
					il.EmitCall(DynamicUnionResolver.typeMapDictionaryAdd);
					num++;
				}
				il.Emit(OpCodes.Stfld, typeToKeyAndJumpMap);
				il.EmitLdarg(0);
				il.EmitLdc_I4(infos.Length);
				il.Emit(OpCodes.Newobj, DynamicUnionResolver.keyMapDictionaryConstructor);
				int num2 = 0;
				foreach (UnionAttribute unionAttribute2 in infos)
				{
					il.Emit(OpCodes.Dup);
					il.EmitLdc_I4(unionAttribute2.Key);
					il.EmitLdc_I4(num2);
					il.EmitCall(DynamicUnionResolver.keyMapDictionaryAdd);
					num2++;
				}
				il.Emit(OpCodes.Stfld, keyToJumpMap);
				il.Emit(OpCodes.Ret);
			}
		}

		// Token: 0x060001EB RID: 491 RVA: 0x0000AFD0 File Offset: 0x000091D0
		private static void BuildSerialize(Type type, UnionAttribute[] infos, MethodBuilder method, FieldBuilder typeToKeyAndJumpMap, ILGenerator il)
		{
			Label label = il.DefineLabel();
			Label label2 = il.DefineLabel();
			il.EmitLdarg(2);
			il.Emit(OpCodes.Brtrue_S, label);
			il.Emit(OpCodes.Br, label2);
			il.MarkLabel(label);
			LocalBuilder local = il.DeclareLocal(typeof(IFormatterResolver));
			il.EmitLdarg(3);
			il.EmitCall(DynamicUnionResolver.getResolverFromOptions);
			il.EmitStloc(local);
			LocalBuilder local2 = il.DeclareLocal(typeof(KeyValuePair<int, int>));
			il.EmitLoadThis();
			il.EmitLdfld(typeToKeyAndJumpMap);
			il.EmitLdarg(2);
			il.EmitCall(DynamicUnionResolver.objectGetType);
			il.EmitCall(DynamicUnionResolver.getTypeHandle);
			il.EmitLdloca(local2);
			il.EmitCall(DynamicUnionResolver.typeMapDictionaryTryGetValue);
			il.Emit(OpCodes.Brfalse, label2);
			il.EmitLdarg(1);
			il.EmitLdc_I4(2);
			il.EmitCall(DynamicUnionResolver.MessagePackWriterTypeInfo.WriteArrayHeader);
			il.EmitLdarg(1);
			il.EmitLdloca(local2);
			il.EmitCall(DynamicUnionResolver.intIntKeyValuePairGetKey);
			il.EmitCall(DynamicUnionResolver.MessagePackWriterTypeInfo.WriteInt32);
			Label label3 = il.DefineLabel();
			var array = (from x in infos
			select new
			{
				Label = il.DefineLabel(),
				Attr = x
			}).ToArray();
			il.EmitLdloca(local2);
			il.EmitCall(DynamicUnionResolver.intIntKeyValuePairGetValue);
			il.Emit(OpCodes.Switch, (from x in array
			select x.Label).ToArray<Label>());
			il.Emit(OpCodes.Br, label3);
			var array2 = array;
			for (int i = 0; i < array2.Length; i++)
			{
				var <>f__AnonymousType = array2[i];
				il.MarkLabel(<>f__AnonymousType.Label);
				il.EmitLdloc(local);
				il.Emit(OpCodes.Call, DynamicUnionResolver.getFormatterWithVerify.MakeGenericMethod(new Type[]
				{
					<>f__AnonymousType.Attr.SubType
				}));
				il.EmitLdarg(1);
				il.EmitLdarg(2);
				if (<>f__AnonymousType.Attr.SubType.GetTypeInfo().IsValueType)
				{
					il.Emit(OpCodes.Unbox_Any, <>f__AnonymousType.Attr.SubType);
				}
				else
				{
					il.Emit(OpCodes.Castclass, <>f__AnonymousType.Attr.SubType);
				}
				il.EmitLdarg(3);
				il.Emit(OpCodes.Callvirt, DynamicUnionResolver.getSerialize(<>f__AnonymousType.Attr.SubType));
				il.Emit(OpCodes.Br, label3);
			}
			il.MarkLabel(label3);
			il.Emit(OpCodes.Ret);
			il.MarkLabel(label2);
			il.EmitLdarg(1);
			il.EmitCall(DynamicUnionResolver.MessagePackWriterTypeInfo.WriteNil);
			il.Emit(OpCodes.Ret);
		}

		// Token: 0x060001EC RID: 492 RVA: 0x0000B368 File Offset: 0x00009568
		private static void BuildDeserialize(Type type, UnionAttribute[] infos, MethodBuilder method, FieldBuilder keyToJumpMap, ILGenerator il)
		{
			Label label = il.DefineLabel();
			il.EmitLdarg(1);
			il.EmitCall(DynamicUnionResolver.MessagePackReaderTypeInfo.TryReadNil);
			il.Emit(OpCodes.Brfalse_S, label);
			il.Emit(OpCodes.Ldnull);
			il.Emit(OpCodes.Ret);
			il.MarkLabel(label);
			LocalBuilder local = il.DeclareLocal(typeof(IFormatterResolver));
			il.EmitLdarg(2);
			il.EmitCall(DynamicUnionResolver.getResolverFromOptions);
			il.EmitStloc(local);
			Label label2 = il.DefineLabel();
			ArgumentField argumentField = new ArgumentField(il, 1, false);
			argumentField.EmitLdarg();
			il.EmitCall(DynamicUnionResolver.MessagePackReaderTypeInfo.ReadArrayHeader);
			il.EmitLdc_I4(2);
			il.Emit(OpCodes.Beq_S, label2);
			il.Emit(OpCodes.Ldstr, "Invalid Union data was detected. Type:" + type.FullName);
			il.Emit(OpCodes.Newobj, DynamicUnionResolver.invalidOperationExceptionConstructor);
			il.Emit(OpCodes.Throw);
			il.MarkLabel(label2);
			LocalBuilder local2 = il.DeclareLocal(typeof(int));
			argumentField.EmitLdarg();
			il.EmitCall(DynamicUnionResolver.MessagePackReaderTypeInfo.ReadInt32);
			il.EmitStloc(local2);
			if (!DynamicUnionResolver.IsZeroStartSequential(infos))
			{
				Label label3 = il.DefineLabel();
				il.EmitLdarg(0);
				il.EmitLdfld(keyToJumpMap);
				il.EmitLdloc(local2);
				il.EmitLdloca(local2);
				il.EmitCall(DynamicUnionResolver.keyMapDictionaryTryGetValue);
				il.Emit(OpCodes.Brtrue_S, label3);
				il.EmitLdc_I4(-1);
				il.EmitStloc(local2);
				il.MarkLabel(label3);
			}
			LocalBuilder local3 = il.DeclareLocal(type);
			Label label4 = il.DefineLabel();
			il.Emit(OpCodes.Ldnull);
			il.EmitStloc(local3);
			il.Emit(OpCodes.Ldloc, local2);
			var array = (from x in infos
			select new
			{
				Label = il.DefineLabel(),
				Attr = x
			}).ToArray();
			il.Emit(OpCodes.Switch, (from x in array
			select x.Label).ToArray<Label>());
			argumentField.EmitLdarg();
			il.EmitCall(DynamicUnionResolver.MessagePackReaderTypeInfo.Skip);
			il.Emit(OpCodes.Br, label4);
			var array2 = array;
			for (int i = 0; i < array2.Length; i++)
			{
				var <>f__AnonymousType = array2[i];
				il.MarkLabel(<>f__AnonymousType.Label);
				il.EmitLdloc(local);
				il.EmitCall(DynamicUnionResolver.getFormatterWithVerify.MakeGenericMethod(new Type[]
				{
					<>f__AnonymousType.Attr.SubType
				}));
				il.EmitLdarg(1);
				il.EmitLdarg(2);
				il.EmitCall(DynamicUnionResolver.getDeserialize(<>f__AnonymousType.Attr.SubType));
				if (<>f__AnonymousType.Attr.SubType.GetTypeInfo().IsValueType)
				{
					il.Emit(OpCodes.Box, <>f__AnonymousType.Attr.SubType);
				}
				il.Emit(OpCodes.Stloc, local3);
				il.Emit(OpCodes.Br, label4);
			}
			il.MarkLabel(label4);
			il.Emit(OpCodes.Ldloc, local3);
			il.Emit(OpCodes.Ret);
		}

		// Token: 0x060001ED RID: 493 RVA: 0x0000B788 File Offset: 0x00009988
		private static bool IsZeroStartSequential(UnionAttribute[] infos)
		{
			checked
			{
				for (int i = 0; i < infos.Length; i++)
				{
					if (infos[i].Key != i)
					{
						return false;
					}
				}
				return true;
			}
		}

		// Token: 0x040000EB RID: 235
		private const string ModuleName = "MessagePack.Resolvers.DynamicUnionResolver";

		/// <summary>
		/// The singleton instance that can be used.
		/// </summary>
		// Token: 0x040000EC RID: 236
		public static readonly DynamicUnionResolver Instance;

		/// <summary>
		/// A <see cref="T:MessagePack.MessagePackSerializerOptions" /> instance with this formatter pre-configured.
		/// </summary>
		// Token: 0x040000ED RID: 237
		public static readonly MessagePackSerializerOptions Options;

		// Token: 0x040000EE RID: 238
		private static readonly Lazy<DynamicAssembly> DynamicAssembly;

		// Token: 0x040000EF RID: 239
		private static readonly Regex SubtractFullNameRegex = new Regex(", Version=\\d+.\\d+.\\d+.\\d+, Culture=\\w+, PublicKeyToken=\\w+", RegexOptions.Compiled);

		// Token: 0x040000F0 RID: 240
		private static int nameSequence = 0;

		// Token: 0x040000F1 RID: 241
		private static readonly Type refMessagePackReader = typeof(MessagePackReader).MakeByRefType();

		// Token: 0x040000F2 RID: 242
		private static readonly Type refKvp = typeof(KeyValuePair<int, int>).MakeByRefType();

		// Token: 0x040000F3 RID: 243
		private static readonly MethodInfo getFormatterWithVerify = typeof(FormatterResolverExtensions).GetRuntimeMethods().First((MethodInfo x) => x.Name == "GetFormatterWithVerify");

		// Token: 0x040000F4 RID: 244
		private static readonly MethodInfo getResolverFromOptions = typeof(MessagePackSerializerOptions).GetRuntimeProperty("Resolver").GetMethod;

		// Token: 0x040000F5 RID: 245
		private static readonly Func<Type, MethodInfo> getSerialize = (Type t) => typeof(IMessagePackFormatter<>).MakeGenericType(new Type[]
		{
			t
		}).GetRuntimeMethod("Serialize", new Type[]
		{
			typeof(MessagePackWriter).MakeByRefType(),
			t,
			typeof(MessagePackSerializerOptions)
		});

		// Token: 0x040000F6 RID: 246
		private static readonly Func<Type, MethodInfo> getDeserialize = (Type t) => typeof(IMessagePackFormatter<>).MakeGenericType(new Type[]
		{
			t
		}).GetRuntimeMethod("Deserialize", new Type[]
		{
			typeof(MessagePackReader).MakeByRefType(),
			typeof(MessagePackSerializerOptions)
		});

		// Token: 0x040000F7 RID: 247
		private static readonly FieldInfo runtimeTypeHandleEqualityComparer = typeof(RuntimeTypeHandleEqualityComparer).GetRuntimeField("Default");

		// Token: 0x040000F8 RID: 248
		private static readonly ConstructorInfo intIntKeyValuePairConstructor = typeof(KeyValuePair<int, int>).GetTypeInfo().DeclaredConstructors.First((ConstructorInfo x) => x.GetParameters().Length == 2);

		// Token: 0x040000F9 RID: 249
		private static readonly ConstructorInfo typeMapDictionaryConstructor = typeof(Dictionary<RuntimeTypeHandle, KeyValuePair<int, int>>).GetTypeInfo().DeclaredConstructors.First(delegate(ConstructorInfo x)
		{
			ParameterInfo[] parameters = x.GetParameters();
			return parameters.Length == 2 && parameters[0].ParameterType == typeof(int);
		});

		// Token: 0x040000FA RID: 250
		private static readonly MethodInfo typeMapDictionaryAdd = typeof(Dictionary<RuntimeTypeHandle, KeyValuePair<int, int>>).GetRuntimeMethod("Add", new Type[]
		{
			typeof(RuntimeTypeHandle),
			typeof(KeyValuePair<int, int>)
		});

		// Token: 0x040000FB RID: 251
		private static readonly MethodInfo typeMapDictionaryTryGetValue = typeof(Dictionary<RuntimeTypeHandle, KeyValuePair<int, int>>).GetRuntimeMethod("TryGetValue", new Type[]
		{
			typeof(RuntimeTypeHandle),
			DynamicUnionResolver.refKvp
		});

		// Token: 0x040000FC RID: 252
		private static readonly ConstructorInfo keyMapDictionaryConstructor = typeof(Dictionary<int, int>).GetTypeInfo().DeclaredConstructors.First(delegate(ConstructorInfo x)
		{
			ParameterInfo[] parameters = x.GetParameters();
			return parameters.Length == 1 && parameters[0].ParameterType == typeof(int);
		});

		// Token: 0x040000FD RID: 253
		private static readonly MethodInfo keyMapDictionaryAdd = typeof(Dictionary<int, int>).GetRuntimeMethod("Add", new Type[]
		{
			typeof(int),
			typeof(int)
		});

		// Token: 0x040000FE RID: 254
		private static readonly MethodInfo keyMapDictionaryTryGetValue = typeof(Dictionary<int, int>).GetRuntimeMethod("TryGetValue", new Type[]
		{
			typeof(int),
			typeof(int).MakeByRefType()
		});

		// Token: 0x040000FF RID: 255
		private static readonly MethodInfo objectGetType = typeof(object).GetRuntimeMethod("GetType", Type.EmptyTypes);

		// Token: 0x04000100 RID: 256
		private static readonly MethodInfo getTypeHandle = typeof(Type).GetRuntimeProperty("TypeHandle").GetGetMethod();

		// Token: 0x04000101 RID: 257
		private static readonly MethodInfo intIntKeyValuePairGetKey = typeof(KeyValuePair<int, int>).GetRuntimeProperty("Key").GetGetMethod();

		// Token: 0x04000102 RID: 258
		private static readonly MethodInfo intIntKeyValuePairGetValue = typeof(KeyValuePair<int, int>).GetRuntimeProperty("Value").GetGetMethod();

		// Token: 0x04000103 RID: 259
		private static readonly ConstructorInfo invalidOperationExceptionConstructor = typeof(InvalidOperationException).GetTypeInfo().DeclaredConstructors.First(delegate(ConstructorInfo x)
		{
			ParameterInfo[] parameters = x.GetParameters();
			return parameters.Length == 1 && parameters[0].ParameterType == typeof(string);
		});

		// Token: 0x04000104 RID: 260
		private static readonly ConstructorInfo objectCtor = typeof(object).GetTypeInfo().DeclaredConstructors.First((ConstructorInfo x) => x.GetParameters().Length == 0);

		// Token: 0x02000151 RID: 337
		private static class FormatterCache<T>
		{
			// Token: 0x060006A5 RID: 1701 RVA: 0x0001FC2C File Offset: 0x0001DE2C
			static FormatterCache()
			{
				TypeInfo typeInfo = typeof(T).GetTypeInfo();
				if (typeInfo.IsNullable())
				{
					typeInfo = typeInfo.GenericTypeArguments[0].GetTypeInfo();
					object formatterDynamic = DynamicUnionResolver.Instance.GetFormatterDynamic(typeInfo.AsType());
					if (formatterDynamic == null)
					{
						return;
					}
					DynamicUnionResolver.FormatterCache<T>.Formatter = (IMessagePackFormatter<T>)Activator.CreateInstance(typeof(StaticNullableFormatter<>).MakeGenericType(new Type[]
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
					TypeInfo typeInfo2 = DynamicUnionResolver.BuildType(typeof(T));
					if (typeInfo2 == null)
					{
						return;
					}
					DynamicUnionResolver.FormatterCache<T>.Formatter = (IMessagePackFormatter<T>)Activator.CreateInstance(typeInfo2.AsType());
					return;
				}
			}

			// Token: 0x04000291 RID: 657
			public static readonly IMessagePackFormatter<T> Formatter;
		}

		// Token: 0x02000152 RID: 338
		private static class MessagePackReaderTypeInfo
		{
			// Token: 0x04000292 RID: 658
			internal static readonly TypeInfo ReaderTypeInfo = typeof(MessagePackReader).GetTypeInfo();

			// Token: 0x04000293 RID: 659
			internal static readonly MethodInfo ReadBytes = typeof(MessagePackReader).GetRuntimeMethod("ReadBytes", Type.EmptyTypes);

			// Token: 0x04000294 RID: 660
			internal static readonly MethodInfo ReadInt32 = typeof(MessagePackReader).GetRuntimeMethod("ReadInt32", Type.EmptyTypes);

			// Token: 0x04000295 RID: 661
			internal static readonly MethodInfo ReadString = typeof(MessagePackReader).GetRuntimeMethod("ReadString", Type.EmptyTypes);

			// Token: 0x04000296 RID: 662
			internal static readonly MethodInfo TryReadNil = typeof(MessagePackReader).GetRuntimeMethod("TryReadNil", Type.EmptyTypes);

			// Token: 0x04000297 RID: 663
			internal static readonly MethodInfo Skip = typeof(MessagePackReader).GetRuntimeMethod("Skip", Type.EmptyTypes);

			// Token: 0x04000298 RID: 664
			internal static readonly MethodInfo ReadArrayHeader = typeof(MessagePackReader).GetRuntimeMethod("ReadArrayHeader", Type.EmptyTypes);

			// Token: 0x04000299 RID: 665
			internal static readonly MethodInfo ReadMapHeader = typeof(MessagePackReader).GetRuntimeMethod("ReadMapHeader", Type.EmptyTypes);
		}

		// Token: 0x02000153 RID: 339
		private static class MessagePackWriterTypeInfo
		{
			// Token: 0x0400029A RID: 666
			internal static readonly TypeInfo WriterTypeInfo = typeof(MessagePackWriter).GetTypeInfo();

			// Token: 0x0400029B RID: 667
			internal static readonly MethodInfo WriteArrayHeader = typeof(MessagePackWriter).GetRuntimeMethod("WriteArrayHeader", new Type[]
			{
				typeof(int)
			});

			// Token: 0x0400029C RID: 668
			internal static readonly MethodInfo WriteInt32 = typeof(MessagePackWriter).GetRuntimeMethod("Write", new Type[]
			{
				typeof(int)
			});

			// Token: 0x0400029D RID: 669
			internal static readonly MethodInfo WriteNil = typeof(MessagePackWriter).GetRuntimeMethod("WriteNil", Type.EmptyTypes);
		}
	}
}
