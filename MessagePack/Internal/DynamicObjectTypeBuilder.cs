using System;
using System.Buffers;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;
using System.Reflection.Emit;
using System.Text.RegularExpressions;
using System.Threading;
using MessagePack.Formatters;

namespace MessagePack.Internal
{
	// Token: 0x02000060 RID: 96
	internal static class DynamicObjectTypeBuilder
	{
		// Token: 0x06000302 RID: 770 RVA: 0x00012EB8 File Offset: 0x000110B8
		public static TypeInfo BuildType(DynamicAssembly assembly, Type type, bool forceStringKey, bool contractless)
		{
			if (DynamicObjectTypeBuilder.ignoreTypes.Contains(type))
			{
				return null;
			}
			ObjectSerializationInfo objectSerializationInfo = ObjectSerializationInfo.CreateOrNull(type, forceStringKey, contractless, false, false);
			if (objectSerializationInfo == null)
			{
				return null;
			}
			if (!type.IsPublic && !type.IsNestedPublic)
			{
				throw new MessagePackSerializationException("Building dynamic formatter only allows public type. Type: " + type.FullName);
			}
			TypeInfo result;
			using (MonoProtection.EnterRefEmitLock())
			{
				DynamicObjectTypeBuilder.<>c__DisplayClass3_0 CS$<>8__locals1 = new DynamicObjectTypeBuilder.<>c__DisplayClass3_0();
				Type type2 = typeof(IMessagePackFormatter<>).MakeGenericType(new Type[]
				{
					type
				});
				TypeBuilder typeBuilder = assembly.DefineType("MessagePack.Formatters." + DynamicObjectTypeBuilder.SubtractFullNameRegex.Replace(type.FullName, string.Empty).Replace(".", "_") + "Formatter" + Interlocked.Increment(ref DynamicObjectTypeBuilder.nameSequence).ToString(), TypeAttributes.Public | TypeAttributes.Sealed, null, new Type[]
				{
					type2
				});
				CS$<>8__locals1.stringByteKeysField = null;
				CS$<>8__locals1.customFormatterLookup = null;
				if (objectSerializationInfo.IsStringKey)
				{
					ConstructorBuilder constructorBuilder = typeBuilder.DefineConstructor(MethodAttributes.Public, CallingConventions.Standard, Type.EmptyTypes);
					CS$<>8__locals1.stringByteKeysField = typeBuilder.DefineField("stringByteKeys", typeof(byte[][]), FieldAttributes.Private | FieldAttributes.InitOnly);
					ILGenerator ilgenerator = constructorBuilder.GetILGenerator();
					DynamicObjectTypeBuilder.BuildConstructor(type, objectSerializationInfo, constructorBuilder, CS$<>8__locals1.stringByteKeysField, ilgenerator);
					CS$<>8__locals1.customFormatterLookup = DynamicObjectTypeBuilder.BuildCustomFormatterField(typeBuilder, objectSerializationInfo, ilgenerator);
					ilgenerator.Emit(OpCodes.Ret);
				}
				else
				{
					ILGenerator ilgenerator2 = typeBuilder.DefineConstructor(MethodAttributes.Public, CallingConventions.Standard, Type.EmptyTypes).GetILGenerator();
					ilgenerator2.EmitLoadThis();
					ilgenerator2.Emit(OpCodes.Call, DynamicObjectTypeBuilder.objectCtor);
					CS$<>8__locals1.customFormatterLookup = DynamicObjectTypeBuilder.BuildCustomFormatterField(typeBuilder, objectSerializationInfo, ilgenerator2);
					ilgenerator2.Emit(OpCodes.Ret);
				}
				MethodBuilder methodBuilder = typeBuilder.DefineMethod("Serialize", MethodAttributes.FamANDAssem | MethodAttributes.Family | MethodAttributes.Final | MethodAttributes.Virtual, null, new Type[]
				{
					typeof(MessagePackWriter).MakeByRefType(),
					type,
					typeof(MessagePackSerializerOptions)
				});
				methodBuilder.DefineParameter(1, ParameterAttributes.None, "writer");
				methodBuilder.DefineParameter(2, ParameterAttributes.None, "value");
				methodBuilder.DefineParameter(3, ParameterAttributes.None, "options");
				ILGenerator il2 = methodBuilder.GetILGenerator();
				DynamicObjectTypeBuilder.BuildSerialize(type, objectSerializationInfo, il2, delegate
				{
					il2.EmitLoadThis();
					il2.EmitLdfld(CS$<>8__locals1.stringByteKeysField);
				}, delegate(int index, ObjectSerializationInfo.EmittableMember member)
				{
					FieldInfo fi;
					if (!CS$<>8__locals1.customFormatterLookup.TryGetValue(member, out fi))
					{
						return null;
					}
					return delegate()
					{
						il2.EmitLoadThis();
						il2.EmitLdfld(fi);
					};
				}, 1);
				MethodBuilder methodBuilder2 = typeBuilder.DefineMethod("Deserialize", MethodAttributes.FamANDAssem | MethodAttributes.Family | MethodAttributes.Final | MethodAttributes.Virtual, type, new Type[]
				{
					DynamicObjectTypeBuilder.refMessagePackReader,
					typeof(MessagePackSerializerOptions)
				});
				methodBuilder2.DefineParameter(1, ParameterAttributes.None, "reader");
				methodBuilder2.DefineParameter(2, ParameterAttributes.None, "options");
				ILGenerator il = methodBuilder2.GetILGenerator();
				DynamicObjectTypeBuilder.BuildDeserialize(type, objectSerializationInfo, il, delegate(int index, ObjectSerializationInfo.EmittableMember member)
				{
					FieldInfo fi;
					if (!CS$<>8__locals1.customFormatterLookup.TryGetValue(member, out fi))
					{
						return null;
					}
					return delegate()
					{
						il.EmitLoadThis();
						il.EmitLdfld(fi);
					};
				}, 1);
				result = typeBuilder.CreateTypeInfo();
			}
			return result;
		}

		// Token: 0x06000303 RID: 771 RVA: 0x000131BC File Offset: 0x000113BC
		public static object BuildFormatterToDynamicMethod(Type type, bool forceStringKey, bool contractless, bool allowPrivate)
		{
			DynamicObjectTypeBuilder.<>c__DisplayClass4_0 CS$<>8__locals1 = new DynamicObjectTypeBuilder.<>c__DisplayClass4_0();
			ObjectSerializationInfo objectSerializationInfo = ObjectSerializationInfo.CreateOrNull(type, forceStringKey, contractless, allowPrivate, true);
			if (objectSerializationInfo == null)
			{
				return null;
			}
			DynamicMethod dynamicMethod = new DynamicMethod("Serialize", null, new Type[]
			{
				typeof(byte[][]),
				typeof(object[]),
				typeof(MessagePackWriter).MakeByRefType(),
				type,
				typeof(MessagePackSerializerOptions)
			}, type, true);
			DynamicMethod dynamicMethod2 = null;
			List<byte[]> list = new List<byte[]>();
			CS$<>8__locals1.serializeCustomFormatters = new List<object>();
			CS$<>8__locals1.deserializeCustomFormatters = new List<object>();
			ObjectSerializationInfo.EmittableMember[] members;
			checked
			{
				if (objectSerializationInfo.IsStringKey)
				{
					int num = 0;
					foreach (ObjectSerializationInfo.EmittableMember emittableMember in from x in objectSerializationInfo.Members
					where x.IsReadable
					select x)
					{
						list.Add(Utilities.GetWriterBytes<string>(emittableMember.StringKey, delegate(ref MessagePackWriter writer, string arg)
						{
							writer.Write(arg);
						}, SequencePool.Shared));
						num++;
					}
				}
				foreach (ObjectSerializationInfo.EmittableMember emittableMember2 in from x in objectSerializationInfo.Members
				where x.IsReadable
				select x)
				{
					MessagePackFormatterAttribute messagePackFormatterAttribute = emittableMember2.GetMessagePackFormatterAttribute();
					if (messagePackFormatterAttribute != null)
					{
						IMessagePackFormatter item = ResolverUtilities.ActivateFormatter(messagePackFormatterAttribute.FormatterType, messagePackFormatterAttribute.Arguments);
						CS$<>8__locals1.serializeCustomFormatters.Add(item);
					}
					else
					{
						CS$<>8__locals1.serializeCustomFormatters.Add(null);
					}
				}
				members = objectSerializationInfo.Members;
			}
			for (int i = 0; i < members.Length; i++)
			{
				MessagePackFormatterAttribute messagePackFormatterAttribute2 = members[i].GetMessagePackFormatterAttribute();
				if (messagePackFormatterAttribute2 != null)
				{
					IMessagePackFormatter item2 = ResolverUtilities.ActivateFormatter(messagePackFormatterAttribute2.FormatterType, messagePackFormatterAttribute2.Arguments);
					CS$<>8__locals1.deserializeCustomFormatters.Add(item2);
				}
				else
				{
					CS$<>8__locals1.deserializeCustomFormatters.Add(null);
				}
			}
			ILGenerator il = dynamicMethod.GetILGenerator();
			DynamicObjectTypeBuilder.BuildSerialize(type, objectSerializationInfo, il, delegate
			{
				il.EmitLdarg(0);
			}, delegate(int index, ObjectSerializationInfo.EmittableMember member)
			{
				if (CS$<>8__locals1.serializeCustomFormatters.Count == 0)
				{
					return null;
				}
				if (CS$<>8__locals1.serializeCustomFormatters[index] == null)
				{
					return null;
				}
				return delegate()
				{
					il.EmitLdarg(1);
					il.EmitLdc_I4(index);
					il.Emit(OpCodes.Ldelem_Ref);
					il.Emit(OpCodes.Castclass, CS$<>8__locals1.serializeCustomFormatters[index].GetType());
				};
			}, 2);
			if (objectSerializationInfo.IsStruct || objectSerializationInfo.BestmatchConstructor != null)
			{
				dynamicMethod2 = new DynamicMethod("Deserialize", type, new Type[]
				{
					typeof(object[]),
					DynamicObjectTypeBuilder.refMessagePackReader,
					typeof(MessagePackSerializerOptions)
				}, type, true);
				ILGenerator il = dynamicMethod2.GetILGenerator();
				DynamicObjectTypeBuilder.BuildDeserialize(type, objectSerializationInfo, il, delegate(int index, ObjectSerializationInfo.EmittableMember member)
				{
					if (CS$<>8__locals1.deserializeCustomFormatters.Count == 0)
					{
						return null;
					}
					if (CS$<>8__locals1.deserializeCustomFormatters[index] == null)
					{
						return null;
					}
					return delegate()
					{
						il.EmitLdarg(0);
						il.EmitLdc_I4(index);
						il.Emit(OpCodes.Ldelem_Ref);
						il.Emit(OpCodes.Castclass, CS$<>8__locals1.deserializeCustomFormatters[index].GetType());
					};
				}, 1);
			}
			object obj = dynamicMethod.CreateDelegate(typeof(AnonymousSerializeFunc<>).MakeGenericType(new Type[]
			{
				type
			}));
			object obj2 = (dynamicMethod2 == null) ? null : dynamicMethod2.CreateDelegate(typeof(AnonymousDeserializeFunc<>).MakeGenericType(new Type[]
			{
				type
			}));
			return Activator.CreateInstance(typeof(AnonymousSerializableFormatter<>).MakeGenericType(new Type[]
			{
				type
			}), new object[]
			{
				list.ToArray(),
				CS$<>8__locals1.serializeCustomFormatters.ToArray(),
				CS$<>8__locals1.deserializeCustomFormatters.ToArray(),
				obj,
				obj2
			});
		}

		// Token: 0x06000304 RID: 772 RVA: 0x0001355C File Offset: 0x0001175C
		private static void BuildConstructor(Type type, ObjectSerializationInfo info, ConstructorInfo method, FieldBuilder stringByteKeysField, ILGenerator il)
		{
			il.EmitLoadThis();
			il.Emit(OpCodes.Call, DynamicObjectTypeBuilder.objectCtor);
			int value = info.Members.Count((ObjectSerializationInfo.EmittableMember x) => x.IsReadable);
			il.EmitLoadThis();
			il.EmitLdc_I4(value);
			il.Emit(OpCodes.Newarr, typeof(byte[]));
			int num = 0;
			checked
			{
				foreach (ObjectSerializationInfo.EmittableMember emittableMember in from x in info.Members
				where x.IsReadable
				select x)
				{
					il.Emit(OpCodes.Dup);
					il.EmitLdc_I4(num);
					il.Emit(OpCodes.Ldstr, emittableMember.StringKey);
					il.EmitCall(DynamicObjectTypeBuilder.CodeGenHelpersTypeInfo.GetEncodedStringBytes);
					il.Emit(OpCodes.Stelem_Ref);
					num++;
				}
				il.Emit(OpCodes.Stfld, stringByteKeysField);
			}
		}

		// Token: 0x06000305 RID: 773 RVA: 0x00013680 File Offset: 0x00011880
		private static Dictionary<ObjectSerializationInfo.EmittableMember, FieldInfo> BuildCustomFormatterField(TypeBuilder builder, ObjectSerializationInfo info, ILGenerator il)
		{
			Dictionary<ObjectSerializationInfo.EmittableMember, FieldInfo> dictionary = new Dictionary<ObjectSerializationInfo.EmittableMember, FieldInfo>();
			using (IEnumerator<ObjectSerializationInfo.EmittableMember> enumerator = (from x in info.Members
			where x.IsReadable || x.IsActuallyWritable
			select x).GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					ObjectSerializationInfo.EmittableMember item = enumerator.Current;
					MessagePackFormatterAttribute messagePackFormatterAttribute = item.GetMessagePackFormatterAttribute();
					if (messagePackFormatterAttribute != null)
					{
						if (!messagePackFormatterAttribute.FormatterType.GetInterfaces().Any((Type i) => i.IsGenericType && i.GetGenericTypeDefinition() == typeof(IMessagePackFormatter<>) && i.GenericTypeArguments[0].IsEquivalentTo(item.Type)))
						{
							throw new MessagePackSerializationException(string.Concat(new string[]
							{
								info.Type.FullName,
								".",
								item.Name,
								" is declared as type ",
								item.Type.FullName,
								", but the prescribed ",
								messagePackFormatterAttribute.FormatterType.FullName,
								" does not implement IMessagePackFormatter<",
								item.Type.Name,
								">."
							}));
						}
						FieldBuilder fieldBuilder = builder.DefineField(item.Name + "_formatter", messagePackFormatterAttribute.FormatterType, FieldAttributes.Private | FieldAttributes.InitOnly);
						if (messagePackFormatterAttribute.Arguments != null && messagePackFormatterAttribute.Arguments.Length != 0)
						{
							goto IL_165;
						}
						FieldInfo fieldInfo = ResolverUtilities.FetchSingletonField(messagePackFormatterAttribute.FormatterType);
						if (fieldInfo == null)
						{
							goto IL_165;
						}
						il.EmitLoadThis();
						il.EmitLdsfld(fieldInfo);
						IL_23B:
						il.Emit(OpCodes.Stfld, fieldBuilder);
						dictionary.Add(item, fieldBuilder);
						continue;
						IL_165:
						int value = 52;
						LocalBuilder local = il.DeclareLocal(typeof(MessagePackFormatterAttribute));
						il.Emit(OpCodes.Ldtoken, info.Type);
						il.EmitCall(DynamicObjectTypeBuilder.EmitInfo.GetTypeFromHandle);
						il.Emit(OpCodes.Ldstr, item.Name);
						il.EmitLdc_I4(value);
						if (item.IsProperty)
						{
							il.EmitCall(DynamicObjectTypeBuilder.EmitInfo.TypeGetProperty);
						}
						else
						{
							il.EmitCall(DynamicObjectTypeBuilder.EmitInfo.TypeGetField);
						}
						il.EmitTrue();
						il.EmitCall(DynamicObjectTypeBuilder.EmitInfo.GetCustomAttributeMessagePackFormatterAttribute);
						il.EmitStloc(local);
						il.EmitLoadThis();
						il.EmitLdloc(local);
						il.EmitCall(DynamicObjectTypeBuilder.EmitInfo.MessagePackFormatterAttr.FormatterType);
						il.EmitLdloc(local);
						il.EmitCall(DynamicObjectTypeBuilder.EmitInfo.MessagePackFormatterAttr.Arguments);
						il.EmitCall(DynamicObjectTypeBuilder.EmitInfo.ActivatorCreateInstance);
						il.Emit(OpCodes.Castclass, messagePackFormatterAttribute.FormatterType);
						goto IL_23B;
					}
				}
			}
			return dictionary;
		}

		// Token: 0x06000306 RID: 774 RVA: 0x00013918 File Offset: 0x00011B18
		private static void BuildSerialize(Type type, ObjectSerializationInfo info, ILGenerator il, Action emitStringByteKeys, Func<int, ObjectSerializationInfo.EmittableMember, Action> tryEmitLoadCustomFormatter, int firstArgIndex)
		{
			ArgumentField argWriter = new ArgumentField(il, firstArgIndex, false);
			checked
			{
				ArgumentField argValue = new ArgumentField(il, firstArgIndex + 1, type);
				ArgumentField argOptions = new ArgumentField(il, firstArgIndex + 2, false);
				if (type.GetTypeInfo().IsClass)
				{
					Label label = il.DefineLabel();
					argValue.EmitLoad();
					il.Emit(OpCodes.Brtrue_S, label);
					argWriter.EmitLoad();
					il.EmitCall(DynamicObjectTypeBuilder.MessagePackWriterTypeInfo.WriteNil);
					il.Emit(OpCodes.Ret);
					il.MarkLabel(label);
				}
				if (type.GetTypeInfo().ImplementedInterfaces.Any((Type x) => x == typeof(IMessagePackSerializationCallbackReceiver)))
				{
					MethodInfo[] array = (from x in type.GetRuntimeMethods()
					where x.Name == "OnBeforeSerialize"
					select x).ToArray<MethodInfo>();
					if (array.Length == 1)
					{
						argValue.EmitLoad();
						il.Emit(OpCodes.Call, array[0]);
					}
					else
					{
						argValue.EmitLdarg();
						il.EmitBoxOrDoNothing(type);
						il.EmitCall(DynamicObjectTypeBuilder.onBeforeSerialize);
					}
				}
				LocalBuilder localBuilder = il.DeclareLocal(typeof(IFormatterResolver));
				argOptions.EmitLoad();
				il.EmitCall(DynamicObjectTypeBuilder.getResolverFromOptions);
				il.EmitStloc(localBuilder);
				if (info.IsIntKey)
				{
					int num = (from x in info.Members
					where x.IsReadable
					select x.IntKey).DefaultIfEmpty(-1).Max();
					Dictionary<int, ObjectSerializationInfo.EmittableMember> dictionary = (from x in info.Members
					where x.IsReadable
					select x).ToDictionary((ObjectSerializationInfo.EmittableMember x) => x.IntKey);
					int value = num + 1;
					argWriter.EmitLoad();
					il.EmitLdc_I4(value);
					il.EmitCall(DynamicObjectTypeBuilder.MessagePackWriterTypeInfo.WriteArrayHeader);
					int num2 = 0;
					for (int i = 0; i <= num; i++)
					{
						ObjectSerializationInfo.EmittableMember member;
						if (dictionary.TryGetValue(i, out member))
						{
							DynamicObjectTypeBuilder.EmitSerializeValue(il, type.GetTypeInfo(), member, num2++, tryEmitLoadCustomFormatter, argWriter, argValue, argOptions, localBuilder);
						}
						else
						{
							argWriter.EmitLoad();
							il.EmitCall(DynamicObjectTypeBuilder.MessagePackWriterTypeInfo.WriteNil);
						}
					}
				}
				else
				{
					int value2 = info.Members.Count((ObjectSerializationInfo.EmittableMember x) => x.IsReadable);
					argWriter.EmitLoad();
					il.EmitLdc_I4(value2);
					il.EmitCall(DynamicObjectTypeBuilder.MessagePackWriterTypeInfo.WriteMapHeader);
					int num3 = 0;
					foreach (ObjectSerializationInfo.EmittableMember emittableMember in from x in info.Members
					where x.IsReadable
					select x)
					{
						argWriter.EmitLoad();
						emitStringByteKeys();
						il.EmitLdc_I4(num3);
						il.Emit(OpCodes.Ldelem_Ref);
						il.Emit(OpCodes.Call, DynamicObjectTypeBuilder.ReadOnlySpanFromByteArray);
						int num4 = CodeGenHelpers.GetEncodedStringBytes(emittableMember.StringKey).Length;
						if (num4 <= 31)
						{
							if (UnsafeMemory.Is32Bit)
							{
								il.EmitCall(typeof(UnsafeMemory32).GetRuntimeMethod("WriteRaw" + num4.ToString(), new Type[]
								{
									typeof(MessagePackWriter).MakeByRefType(),
									typeof(ReadOnlySpan<byte>)
								}));
							}
							else
							{
								il.EmitCall(typeof(UnsafeMemory64).GetRuntimeMethod("WriteRaw" + num4.ToString(), new Type[]
								{
									typeof(MessagePackWriter).MakeByRefType(),
									typeof(ReadOnlySpan<byte>)
								}));
							}
						}
						else
						{
							il.EmitCall(DynamicObjectTypeBuilder.MessagePackWriterTypeInfo.WriteRaw);
						}
						DynamicObjectTypeBuilder.EmitSerializeValue(il, type.GetTypeInfo(), emittableMember, num3, tryEmitLoadCustomFormatter, argWriter, argValue, argOptions, localBuilder);
						num3++;
					}
				}
				il.Emit(OpCodes.Ret);
			}
		}

		// Token: 0x06000307 RID: 775 RVA: 0x00013D64 File Offset: 0x00011F64
		private static void EmitSerializeValue(ILGenerator il, TypeInfo type, ObjectSerializationInfo.EmittableMember member, int index, Func<int, ObjectSerializationInfo.EmittableMember, Action> tryEmitLoadCustomFormatter, ArgumentField argWriter, ArgumentField argValue, ArgumentField argOptions, LocalBuilder localResolver)
		{
			Label label = il.DefineLabel();
			Type type2 = member.Type;
			Action action = tryEmitLoadCustomFormatter(index, member);
			if (action != null)
			{
				action();
				argWriter.EmitLoad();
				argValue.EmitLoad();
				member.EmitLoadValue(il);
				argOptions.EmitLoad();
				il.EmitCall(DynamicObjectTypeBuilder.getSerialize(type2));
			}
			else if (ObjectSerializationInfo.IsOptimizeTargetType(type2))
			{
				if (!type2.GetTypeInfo().IsValueType)
				{
					Label label2 = il.DefineLabel();
					LocalBuilder local = il.DeclareLocal(type2);
					argValue.EmitLoad();
					member.EmitLoadValue(il);
					il.Emit(OpCodes.Dup);
					il.EmitStloc(local);
					il.Emit(OpCodes.Brtrue, label2);
					argWriter.EmitLoad();
					il.EmitCall(DynamicObjectTypeBuilder.MessagePackWriterTypeInfo.WriteNil);
					il.Emit(OpCodes.Br, label);
					il.MarkLabel(label2);
					argWriter.EmitLoad();
					il.EmitLdloc(local);
				}
				else
				{
					argWriter.EmitLoad();
					argValue.EmitLoad();
					member.EmitLoadValue(il);
				}
				if (type2 == typeof(byte[]))
				{
					il.EmitCall(DynamicObjectTypeBuilder.ReadOnlySpanFromByteArray);
					il.EmitCall(DynamicObjectTypeBuilder.MessagePackWriterTypeInfo.WriteBytes);
				}
				else
				{
					il.EmitCall(typeof(MessagePackWriter).GetRuntimeMethod("Write", new Type[]
					{
						type2
					}));
				}
			}
			else
			{
				il.EmitLdloc(localResolver);
				il.Emit(OpCodes.Call, DynamicObjectTypeBuilder.getFormatterWithVerify.MakeGenericMethod(new Type[]
				{
					type2
				}));
				argWriter.EmitLoad();
				argValue.EmitLoad();
				member.EmitLoadValue(il);
				argOptions.EmitLoad();
				il.EmitCall(DynamicObjectTypeBuilder.getSerialize(type2));
			}
			il.MarkLabel(label);
		}

		// Token: 0x06000308 RID: 776 RVA: 0x00013F10 File Offset: 0x00012110
		private static void BuildDeserialize(Type type, ObjectSerializationInfo info, ILGenerator il, Func<int, ObjectSerializationInfo.EmittableMember, Action> tryEmitLoadCustomFormatter, int firstArgIndex)
		{
			ArgumentField argumentField = new ArgumentField(il, firstArgIndex, true);
			ArgumentField argOptions = new ArgumentField(il, checked(firstArgIndex + 1), false);
			DynamicObjectTypeBuilder.BuildDeserializeInternalTryReadNil(type, il, ref argumentField);
			LocalBuilder localBuilder = il.DeclareLocal(type);
			bool flag = info.ConstructorParameters.Length == 0;
			if (flag)
			{
				DynamicObjectTypeBuilder.BuildDeserializeInternalCreateInstance(type, info, il, localBuilder);
			}
			DynamicObjectTypeBuilder.BuildDeserializeInternalDepthStep(il, ref argumentField, ref argOptions);
			LocalBuilder localLength = DynamicObjectTypeBuilder.BuildDeserializeInternalReadHeaderLength(info, il, ref argumentField);
			LocalBuilder localResolver = DynamicObjectTypeBuilder.BuildDeserializeInternalResolver(info, il, ref argOptions);
			if (info.IsIntKey)
			{
				DynamicObjectTypeBuilder.BuildDeserializeInternalDeserializeEachPropertyIntKey(info, il, tryEmitLoadCustomFormatter, flag, ref argumentField, ref argOptions, localResolver, localBuilder, localLength);
			}
			else
			{
				DynamicObjectTypeBuilder.BuildDeserializeInternalDeserializeEachPropertyStringKey(info, il, tryEmitLoadCustomFormatter, flag, ref argumentField, argOptions, localResolver, localBuilder, localLength);
			}
			DynamicObjectTypeBuilder.BuildDeserializeInternalOnAfterDeserialize(type, info, il, localBuilder);
			DynamicObjectTypeBuilder.BuildDeserializeInternalDepthUnStep(il, ref argumentField);
			il.Emit(OpCodes.Ldloc, localBuilder);
			il.Emit(OpCodes.Ret);
		}

		// Token: 0x06000309 RID: 777 RVA: 0x00013FD4 File Offset: 0x000121D4
		private static void BuildDeserializeInternalDeserializeEachPropertyStringKey(ObjectSerializationInfo info, ILGenerator il, Func<int, ObjectSerializationInfo.EmittableMember, Action> tryEmitLoadCustomFormatter, bool canOverwrite, ref ArgumentField argReader, ArgumentField argOptions, LocalBuilder localResolver, LocalBuilder localResult, LocalBuilder localLength)
		{
			DynamicObjectTypeBuilder.DeserializeInfo[] infoList = DynamicObjectTypeBuilder.BuildDeserializeInternalDeserializationInfoArrayStringKey(info, il, canOverwrite);
			DynamicObjectTypeBuilder.BuildDeserializeInternalDeserializeLoopStringKey(il, tryEmitLoadCustomFormatter, ref argReader, ref argOptions, infoList, localResolver, localResult, localLength, canOverwrite, info);
			if (canOverwrite)
			{
				return;
			}
			DynamicObjectTypeBuilder.BuildDeserializeInternalCreateInstanceWithArguments(info, il, infoList, localResult);
			DynamicObjectTypeBuilder.BuildDeserializeInternalAssignFieldFromLocalVariableStringKey(info, il, infoList, localResult);
		}

		// Token: 0x0600030A RID: 778 RVA: 0x00014018 File Offset: 0x00012218
		private static void BuildDeserializeInternalDeserializeEachPropertyIntKey(ObjectSerializationInfo info, ILGenerator il, Func<int, ObjectSerializationInfo.EmittableMember, Action> tryEmitLoadCustomFormatter, bool canOverwrite, ref ArgumentField argReader, ref ArgumentField argOptions, LocalBuilder localResolver, LocalBuilder localResult, LocalBuilder localLength)
		{
			Label? gotoDefault;
			int maxKey;
			DynamicObjectTypeBuilder.DeserializeInfo[] infoList = DynamicObjectTypeBuilder.BuildDeserializeInternalDeserializationInfoArrayIntKey(info, il, canOverwrite, out gotoDefault, out maxKey);
			DynamicObjectTypeBuilder.BuildDeserializeInternalDeserializeLoopIntKey(il, tryEmitLoadCustomFormatter, ref argReader, ref argOptions, infoList, localResolver, localResult, localLength, canOverwrite, gotoDefault);
			if (canOverwrite)
			{
				return;
			}
			DynamicObjectTypeBuilder.BuildDeserializeInternalCreateInstanceWithArguments(info, il, infoList, localResult);
			DynamicObjectTypeBuilder.BuildDeserializeInternalAssignFieldFromLocalVariableIntKey(info, il, infoList, localResult, localLength, maxKey);
		}

		// Token: 0x0600030B RID: 779 RVA: 0x00014064 File Offset: 0x00012264
		private static void BuildDeserializeInternalAssignFieldFromLocalVariableStringKey(ObjectSerializationInfo info, ILGenerator il, DynamicObjectTypeBuilder.DeserializeInfo[] infoList, LocalBuilder localResult)
		{
			foreach (DynamicObjectTypeBuilder.DeserializeInfo deserializeInfo in infoList)
			{
				if (deserializeInfo.MemberInfo != null && deserializeInfo.IsInitializedLocalVariable != null && !deserializeInfo.MemberInfo.IsWrittenByConstructor)
				{
					Label label = il.DefineLabel();
					il.EmitLdloc(deserializeInfo.IsInitializedLocalVariable);
					il.Emit(OpCodes.Brfalse_S, label);
					if (info.IsClass)
					{
						il.EmitLdloc(localResult);
					}
					else
					{
						il.EmitLdloca(localResult);
					}
					il.EmitLdloc(deserializeInfo.LocalVariable);
					deserializeInfo.MemberInfo.EmitStoreValue(il);
					il.MarkLabel(label);
				}
			}
		}

		// Token: 0x0600030C RID: 780 RVA: 0x000140FC File Offset: 0x000122FC
		private static void BuildDeserializeInternalAssignFieldFromLocalVariableIntKey(ObjectSerializationInfo info, ILGenerator il, DynamicObjectTypeBuilder.DeserializeInfo[] infoList, LocalBuilder localResult, LocalBuilder localLength, int maxKey)
		{
			if (maxKey == -1)
			{
				return;
			}
			Label? label = null;
			Dictionary<int, DynamicObjectTypeBuilder.DeserializeInfo> dictionary = (from x in infoList
			where x.MemberInfo != null && x.MemberInfo.IsActuallyWritable
			select x).ToDictionary((DynamicObjectTypeBuilder.DeserializeInfo x) => x.MemberInfo.IntKey);
			checked
			{
				for (int i = 0; i <= maxKey; i++)
				{
					DynamicObjectTypeBuilder.DeserializeInfo deserializeInfo;
					if (dictionary.TryGetValue(i, out deserializeInfo) && !deserializeInfo.MemberInfo.IsWrittenByConstructor)
					{
						il.EmitLdloc(localLength);
						il.EmitLdc_I4(i);
						if (label == null)
						{
							label = new Label?(il.DefineLabel());
						}
						il.Emit(OpCodes.Ble, label.Value);
						if (info.IsClass)
						{
							il.EmitLdloc(localResult);
						}
						else
						{
							il.EmitLdloca(localResult);
						}
						il.EmitLdloc(deserializeInfo.LocalVariable);
						deserializeInfo.MemberInfo.EmitStoreValue(il);
					}
				}
				if (label != null)
				{
					il.MarkLabel(label.Value);
				}
			}
		}

		// Token: 0x0600030D RID: 781 RVA: 0x0001420C File Offset: 0x0001240C
		private static void BuildDeserializeInternalCreateInstanceWithArguments(ObjectSerializationInfo info, ILGenerator il, DynamicObjectTypeBuilder.DeserializeInfo[] infoList, LocalBuilder localResult)
		{
			ObjectSerializationInfo.EmittableMemberAndConstructorParameter[] constructorParameters = info.ConstructorParameters;
			for (int i = 0; i < constructorParameters.Length; i++)
			{
				ObjectSerializationInfo.EmittableMemberAndConstructorParameter item = constructorParameters[i];
				DynamicObjectTypeBuilder.DeserializeInfo deserializeInfo = infoList.First((DynamicObjectTypeBuilder.DeserializeInfo x) => x.MemberInfo == item.MemberInfo);
				il.EmitLdloc(deserializeInfo.LocalVariable);
				if (!item.ConstructorParameter.ParameterType.IsValueType && deserializeInfo.MemberInfo.IsValueType)
				{
					il.Emit(OpCodes.Box, deserializeInfo.MemberInfo.Type);
				}
			}
			il.Emit(OpCodes.Newobj, info.BestmatchConstructor);
			il.Emit(OpCodes.Stloc, localResult);
		}

		// Token: 0x0600030E RID: 782 RVA: 0x000142B4 File Offset: 0x000124B4
		private static DynamicObjectTypeBuilder.DeserializeInfo[] BuildDeserializeInternalDeserializationInfoArrayStringKey(ObjectSerializationInfo info, ILGenerator il, bool canOverwrite)
		{
			DynamicObjectTypeBuilder.DeserializeInfo[] array = new DynamicObjectTypeBuilder.DeserializeInfo[info.Members.Length];
			checked
			{
				for (int i = 0; i < array.Length; i++)
				{
					ObjectSerializationInfo.EmittableMember item = info.Members[i];
					if (canOverwrite && item.IsActuallyWritable)
					{
						array[i] = new DynamicObjectTypeBuilder.DeserializeInfo
						{
							MemberInfo = item
						};
					}
					else
					{
						bool flag = info.ConstructorParameters.Any((ObjectSerializationInfo.EmittableMemberAndConstructorParameter p) => p.MemberInfo.Equals(item));
						array[i] = new DynamicObjectTypeBuilder.DeserializeInfo
						{
							MemberInfo = item,
							LocalVariable = il.DeclareLocal(item.Type),
							IsInitializedLocalVariable = (flag ? null : il.DeclareLocal(typeof(bool)))
						};
					}
				}
				return array;
			}
		}

		// Token: 0x0600030F RID: 783 RVA: 0x00014380 File Offset: 0x00012580
		private static DynamicObjectTypeBuilder.DeserializeInfo[] BuildDeserializeInternalDeserializationInfoArrayIntKey(ObjectSerializationInfo info, ILGenerator il, bool canOverwrite, out Label? gotoDefault, out int maxKey)
		{
			maxKey = (from x in info.Members
			select x.IntKey).DefaultIfEmpty(-1).Max();
			checked
			{
				int num = maxKey + 1;
				Dictionary<int, ObjectSerializationInfo.EmittableMember> dictionary = info.Members.ToDictionary((ObjectSerializationInfo.EmittableMember x) => x.IntKey);
				gotoDefault = null;
				DynamicObjectTypeBuilder.DeserializeInfo[] array = new DynamicObjectTypeBuilder.DeserializeInfo[num];
				for (int i = 0; i < array.Length; i++)
				{
					ObjectSerializationInfo.EmittableMember emittableMember;
					if (dictionary.TryGetValue(i, out emittableMember))
					{
						if (canOverwrite && emittableMember.IsActuallyWritable)
						{
							array[i] = new DynamicObjectTypeBuilder.DeserializeInfo
							{
								MemberInfo = emittableMember,
								SwitchLabel = il.DefineLabel()
							};
						}
						else
						{
							array[i] = new DynamicObjectTypeBuilder.DeserializeInfo
							{
								MemberInfo = emittableMember,
								LocalVariable = il.DeclareLocal(emittableMember.Type),
								SwitchLabel = il.DefineLabel()
							};
						}
					}
					else
					{
						if (gotoDefault == null)
						{
							gotoDefault = new Label?(il.DefineLabel());
						}
						array[i] = new DynamicObjectTypeBuilder.DeserializeInfo
						{
							SwitchLabel = gotoDefault.Value
						};
					}
				}
				return array;
			}
		}

		// Token: 0x06000310 RID: 784 RVA: 0x000144A8 File Offset: 0x000126A8
		private static void BuildDeserializeInternalDeserializeLoopIntKey(ILGenerator il, Func<int, ObjectSerializationInfo.EmittableMember, Action> tryEmitLoadCustomFormatter, ref ArgumentField argReader, ref ArgumentField argOptions, DynamicObjectTypeBuilder.DeserializeInfo[] infoList, LocalBuilder localResolver, LocalBuilder localResult, LocalBuilder localLength, bool canOverwrite, Label? gotoDefault)
		{
			DynamicObjectTypeBuilder.<>c__DisplayClass17_0 CS$<>8__locals1 = new DynamicObjectTypeBuilder.<>c__DisplayClass17_0();
			CS$<>8__locals1.il = il;
			CS$<>8__locals1.infoList = infoList;
			CS$<>8__locals1.gotoDefault = gotoDefault;
			CS$<>8__locals1.canOverwrite = canOverwrite;
			CS$<>8__locals1.tryEmitLoadCustomFormatter = tryEmitLoadCustomFormatter;
			CS$<>8__locals1.localResolver = localResolver;
			CS$<>8__locals1.localResult = localResult;
			CS$<>8__locals1.key = CS$<>8__locals1.il.DeclareLocal(typeof(int));
			CS$<>8__locals1.switchDefault = CS$<>8__locals1.il.DefineLabel();
			CS$<>8__locals1.reader = argReader;
			CS$<>8__locals1.options = argOptions;
			CS$<>8__locals1.il.EmitIncrementFor(localLength, new Action<LocalBuilder>(CS$<>8__locals1.<BuildDeserializeInternalDeserializeLoopIntKey>g__ForBody|0));
		}

		// Token: 0x06000311 RID: 785 RVA: 0x00014550 File Offset: 0x00012750
		private static void BuildDeserializeInternalDeserializeLoopStringKey(ILGenerator il, Func<int, ObjectSerializationInfo.EmittableMember, Action> tryEmitLoadCustomFormatter, ref ArgumentField argReader, ref ArgumentField argOptions, DynamicObjectTypeBuilder.DeserializeInfo[] infoList, LocalBuilder localResolver, LocalBuilder localResult, LocalBuilder localLength, bool canOverwrite, ObjectSerializationInfo info)
		{
			DynamicObjectTypeBuilder.<>c__DisplayClass18_0 CS$<>8__locals1 = new DynamicObjectTypeBuilder.<>c__DisplayClass18_0();
			CS$<>8__locals1.il = il;
			CS$<>8__locals1.infoList = infoList;
			CS$<>8__locals1.tryEmitLoadCustomFormatter = tryEmitLoadCustomFormatter;
			CS$<>8__locals1.localResolver = localResolver;
			CS$<>8__locals1.localResult = localResult;
			CS$<>8__locals1.canOverwrite = canOverwrite;
			CS$<>8__locals1.automata = new AutomataDictionary();
			checked
			{
				for (int i = 0; i < info.Members.Length; i++)
				{
					CS$<>8__locals1.automata.Add(info.Members[i].StringKey, i);
				}
				CS$<>8__locals1.buffer = CS$<>8__locals1.il.DeclareLocal(typeof(ReadOnlySpan<byte>));
				CS$<>8__locals1.longKey = CS$<>8__locals1.il.DeclareLocal(typeof(ulong));
				CS$<>8__locals1.reader = argReader;
				CS$<>8__locals1.options = argOptions;
				CS$<>8__locals1.il.EmitIncrementFor(localLength, new Action<LocalBuilder>(CS$<>8__locals1.<BuildDeserializeInternalDeserializeLoopStringKey>g__ForBody|0));
			}
		}

		// Token: 0x06000312 RID: 786 RVA: 0x00014634 File Offset: 0x00012834
		private static void BuildDeserializeInternalTryReadNil(Type type, ILGenerator il, ref ArgumentField argReader)
		{
			Label label = il.DefineLabel();
			argReader.EmitLdarg();
			il.EmitCall(DynamicObjectTypeBuilder.MessagePackReaderTypeInfo.TryReadNil);
			il.Emit(OpCodes.Brfalse_S, label);
			if (type.GetTypeInfo().IsClass)
			{
				il.Emit(OpCodes.Ldnull);
				il.Emit(OpCodes.Ret);
			}
			else
			{
				il.Emit(OpCodes.Ldstr, "typecode is null, struct not supported");
				il.Emit(OpCodes.Newobj, DynamicObjectTypeBuilder.messagePackSerializationExceptionMessageOnlyConstructor);
				il.Emit(OpCodes.Throw);
			}
			il.MarkLabel(label);
		}

		// Token: 0x06000313 RID: 787 RVA: 0x000146BC File Offset: 0x000128BC
		private static void BuildDeserializeInternalDepthUnStep(ILGenerator il, ref ArgumentField argReader)
		{
			argReader.EmitLdarg();
			il.Emit(OpCodes.Dup);
			il.EmitCall(DynamicObjectTypeBuilder.readerDepthGet);
			il.Emit(OpCodes.Ldc_I4_1);
			il.Emit(OpCodes.Sub_Ovf);
			il.EmitCall(DynamicObjectTypeBuilder.readerDepthSet);
		}

		// Token: 0x06000314 RID: 788 RVA: 0x000146FC File Offset: 0x000128FC
		private static void BuildDeserializeInternalOnAfterDeserialize(Type type, ObjectSerializationInfo info, ILGenerator il, LocalBuilder localResult)
		{
			if (type.GetTypeInfo().ImplementedInterfaces.All((Type x) => x != typeof(IMessagePackSerializationCallbackReceiver)))
			{
				return;
			}
			if (info.IsClass)
			{
				il.EmitLdloc(localResult);
			}
			MethodInfo methodInfo = type.GetRuntimeMethods().SingleOrDefault((MethodInfo x) => x.Name == "OnAfterDeserialize");
			if (methodInfo != null)
			{
				if (info.IsStruct)
				{
					il.EmitLdloca(localResult);
				}
				il.Emit(OpCodes.Call, methodInfo);
				return;
			}
			if (info.IsStruct)
			{
				il.EmitLdloc(localResult);
				il.Emit(OpCodes.Box, type);
			}
			il.EmitCall(DynamicObjectTypeBuilder.onAfterDeserialize);
		}

		// Token: 0x06000315 RID: 789 RVA: 0x000147C0 File Offset: 0x000129C0
		private static LocalBuilder BuildDeserializeInternalResolver(ObjectSerializationInfo info, ILGenerator il, ref ArgumentField argOptions)
		{
			if (!info.ShouldUseFormatterResolver)
			{
				return null;
			}
			LocalBuilder localBuilder = il.DeclareLocal(typeof(IFormatterResolver));
			argOptions.EmitLoad();
			il.EmitCall(DynamicObjectTypeBuilder.getResolverFromOptions);
			il.EmitStloc(localBuilder);
			return localBuilder;
		}

		// Token: 0x06000316 RID: 790 RVA: 0x00014804 File Offset: 0x00012A04
		private static LocalBuilder BuildDeserializeInternalReadHeaderLength(ObjectSerializationInfo info, ILGenerator il, ref ArgumentField argReader)
		{
			LocalBuilder localBuilder = il.DeclareLocal(typeof(int));
			argReader.EmitLdarg();
			il.EmitCall(info.IsIntKey ? DynamicObjectTypeBuilder.MessagePackReaderTypeInfo.ReadArrayHeader : DynamicObjectTypeBuilder.MessagePackReaderTypeInfo.ReadMapHeader);
			il.EmitStloc(localBuilder);
			return localBuilder;
		}

		// Token: 0x06000317 RID: 791 RVA: 0x0001484A File Offset: 0x00012A4A
		private static void BuildDeserializeInternalDepthStep(ILGenerator il, ref ArgumentField argReader, ref ArgumentField argOptions)
		{
			argOptions.EmitLoad();
			il.EmitCall(DynamicObjectTypeBuilder.getSecurityFromOptions);
			argReader.EmitLdarg();
			il.EmitCall(DynamicObjectTypeBuilder.securityDepthStep);
		}

		// Token: 0x06000318 RID: 792 RVA: 0x0001486E File Offset: 0x00012A6E
		private static void BuildDeserializeInternalCreateInstance(Type type, ObjectSerializationInfo info, ILGenerator il, LocalBuilder localResult)
		{
			if (info.IsClass)
			{
				il.Emit(OpCodes.Newobj, info.BestmatchConstructor);
				il.EmitStloc(localResult);
				return;
			}
			il.Emit(OpCodes.Ldloca, localResult);
			il.Emit(OpCodes.Initobj, type);
		}

		// Token: 0x06000319 RID: 793 RVA: 0x000148AC File Offset: 0x00012AAC
		private static void BuildDeserializeInternalDeserializeValueAssignDirectly(ILGenerator il, DynamicObjectTypeBuilder.DeserializeInfo info, int index, Func<int, ObjectSerializationInfo.EmittableMember, Action> tryEmitLoadCustomFormatter, ref ArgumentField argReader, ref ArgumentField argOptions, LocalBuilder localResolver, LocalBuilder localResult)
		{
			Label label = il.DefineLabel();
			ObjectSerializationInfo.EmittableMember memberInfo = info.MemberInfo;
			Type type = memberInfo.Type;
			Action action = tryEmitLoadCustomFormatter(index, memberInfo);
			if (memberInfo.IsActuallyWritable)
			{
				if (localResult.LocalType.IsClass)
				{
					il.EmitLdloc(localResult);
				}
				else
				{
					il.EmitLdloca(localResult);
				}
			}
			else if (info.IsInitializedLocalVariable != null)
			{
				il.EmitLdc_I4(1);
				il.EmitStloc(info.IsInitializedLocalVariable);
			}
			if (action != null)
			{
				action();
				argReader.EmitLdarg();
				argOptions.EmitLoad();
				il.EmitCall(DynamicObjectTypeBuilder.getDeserialize(type));
			}
			else if (ObjectSerializationInfo.IsOptimizeTargetType(type))
			{
				if (!type.GetTypeInfo().IsValueType)
				{
					Label label2 = il.DefineLabel();
					argReader.EmitLdarg();
					il.EmitCall(DynamicObjectTypeBuilder.MessagePackReaderTypeInfo.TryReadNil);
					il.Emit(OpCodes.Brfalse_S, label2);
					il.Emit(OpCodes.Ldnull);
					il.Emit(OpCodes.Br, label);
					il.MarkLabel(label2);
				}
				argReader.EmitLdarg();
				if (type == typeof(byte[]))
				{
					LocalBuilder local = il.DeclareLocal(typeof(ReadOnlySequence<byte>?));
					il.EmitCall(DynamicObjectTypeBuilder.MessagePackReaderTypeInfo.ReadBytes);
					il.EmitStloc(local);
					il.EmitLdloca(local);
					il.EmitCall(DynamicObjectTypeBuilder.ArrayFromNullableReadOnlySequence);
				}
				else
				{
					il.EmitCall(DynamicObjectTypeBuilder.MessagePackReaderTypeInfo.TypeInfo.GetDeclaredMethods("Read" + type.Name).First((MethodInfo x) => x.GetParameters().Length == 0));
				}
			}
			else
			{
				il.EmitLdloc(localResolver);
				il.EmitCall(DynamicObjectTypeBuilder.getFormatterWithVerify.MakeGenericMethod(new Type[]
				{
					type
				}));
				argReader.EmitLdarg();
				argOptions.EmitLoad();
				il.EmitCall(DynamicObjectTypeBuilder.getDeserialize(type));
			}
			il.MarkLabel(label);
			if (memberInfo.IsActuallyWritable)
			{
				memberInfo.EmitStoreValue(il);
				return;
			}
			il.Emit(OpCodes.Pop);
		}

		// Token: 0x0600031A RID: 794 RVA: 0x00014AA8 File Offset: 0x00012CA8
		private static void BuildDeserializeInternalDeserializeValueAssignLocalVariable(ILGenerator il, DynamicObjectTypeBuilder.DeserializeInfo info, int index, Func<int, ObjectSerializationInfo.EmittableMember, Action> tryEmitLoadCustomFormatter, ref ArgumentField argReader, ref ArgumentField argOptions, LocalBuilder localResolver, LocalBuilder localResult)
		{
			Label label = il.DefineLabel();
			ObjectSerializationInfo.EmittableMember memberInfo = info.MemberInfo;
			Type type = memberInfo.Type;
			Action action = tryEmitLoadCustomFormatter(index, memberInfo);
			if (info.IsInitializedLocalVariable != null)
			{
				il.EmitLdc_I4(1);
				il.EmitStloc(info.IsInitializedLocalVariable);
			}
			if (action != null)
			{
				action();
				argReader.EmitLdarg();
				argOptions.EmitLoad();
				il.EmitCall(DynamicObjectTypeBuilder.getDeserialize(type));
			}
			else if (ObjectSerializationInfo.IsOptimizeTargetType(type))
			{
				if (!type.GetTypeInfo().IsValueType)
				{
					Label label2 = il.DefineLabel();
					argReader.EmitLdarg();
					il.EmitCall(DynamicObjectTypeBuilder.MessagePackReaderTypeInfo.TryReadNil);
					il.Emit(OpCodes.Brfalse_S, label2);
					il.Emit(OpCodes.Ldnull);
					il.Emit(OpCodes.Br, label);
					il.MarkLabel(label2);
				}
				argReader.EmitLdarg();
				if (type == typeof(byte[]))
				{
					LocalBuilder local = il.DeclareLocal(typeof(ReadOnlySequence<byte>?));
					il.EmitCall(DynamicObjectTypeBuilder.MessagePackReaderTypeInfo.ReadBytes);
					il.EmitStloc(local);
					il.EmitLdloca(local);
					il.EmitCall(DynamicObjectTypeBuilder.ArrayFromNullableReadOnlySequence);
				}
				else
				{
					il.EmitCall(DynamicObjectTypeBuilder.MessagePackReaderTypeInfo.TypeInfo.GetDeclaredMethods("Read" + type.Name).First((MethodInfo x) => x.GetParameters().Length == 0));
				}
			}
			else
			{
				il.EmitLdloc(localResolver);
				il.EmitCall(DynamicObjectTypeBuilder.getFormatterWithVerify.MakeGenericMethod(new Type[]
				{
					type
				}));
				argReader.EmitLdarg();
				argOptions.EmitLoad();
				il.EmitCall(DynamicObjectTypeBuilder.getDeserialize(type));
			}
			il.MarkLabel(label);
			il.EmitStloc(info.LocalVariable);
		}

		/// <summary>
		/// Helps match parameters when searching a method when the parameter is a generic type.
		/// </summary>
		// Token: 0x0600031B RID: 795 RVA: 0x00014C6C File Offset: 0x00012E6C
		private static bool Matches(MethodInfo m, int parameterIndex, Type desiredType)
		{
			ParameterInfo[] parameters = m.GetParameters();
			return parameters.Length > parameterIndex && parameters[parameterIndex].ParameterType.Name == desiredType.Name && parameters[parameterIndex].ParameterType.Namespace == desiredType.Namespace;
		}

		// Token: 0x04000179 RID: 377
		private static readonly Regex SubtractFullNameRegex = new Regex(", Version=\\d+.\\d+.\\d+.\\d+, Culture=\\w+, PublicKeyToken=\\w+", RegexOptions.Compiled);

		// Token: 0x0400017A RID: 378
		private static int nameSequence = 0;

		// Token: 0x0400017B RID: 379
		private static HashSet<Type> ignoreTypes = new HashSet<Type>
		{
			typeof(object),
			typeof(short),
			typeof(int),
			typeof(long),
			typeof(ushort),
			typeof(uint),
			typeof(ulong),
			typeof(float),
			typeof(double),
			typeof(bool),
			typeof(byte),
			typeof(sbyte),
			typeof(decimal),
			typeof(char),
			typeof(string),
			typeof(Guid),
			typeof(TimeSpan),
			typeof(DateTime),
			typeof(DateTimeOffset),
			typeof(Nil)
		};

		// Token: 0x0400017C RID: 380
		private static readonly Type refMessagePackReader = typeof(MessagePackReader).MakeByRefType();

		// Token: 0x0400017D RID: 381
		private static readonly MethodInfo ReadOnlySpanFromByteArray = typeof(ReadOnlySpan<byte>).GetRuntimeMethod("op_Implicit", new Type[]
		{
			typeof(byte[])
		});

		// Token: 0x0400017E RID: 382
		private static readonly MethodInfo ReadStringSpan = typeof(CodeGenHelpers).GetRuntimeMethod("ReadStringSpan", new Type[]
		{
			typeof(MessagePackReader).MakeByRefType()
		});

		// Token: 0x0400017F RID: 383
		private static readonly MethodInfo ArrayFromNullableReadOnlySequence = typeof(CodeGenHelpers).GetRuntimeMethod("GetArrayFromNullableSequence", new Type[]
		{
			typeof(ReadOnlySequence<byte>?).MakeByRefType()
		});

		// Token: 0x04000180 RID: 384
		private static readonly MethodInfo getFormatterWithVerify = typeof(FormatterResolverExtensions).GetRuntimeMethods().First((MethodInfo x) => x.Name == "GetFormatterWithVerify");

		// Token: 0x04000181 RID: 385
		private static readonly MethodInfo getResolverFromOptions = typeof(MessagePackSerializerOptions).GetRuntimeProperty("Resolver").GetMethod;

		// Token: 0x04000182 RID: 386
		private static readonly MethodInfo getSecurityFromOptions = typeof(MessagePackSerializerOptions).GetRuntimeProperty("Security").GetMethod;

		// Token: 0x04000183 RID: 387
		private static readonly MethodInfo securityDepthStep = typeof(MessagePackSecurity).GetRuntimeMethod("DepthStep", new Type[]
		{
			typeof(MessagePackReader).MakeByRefType()
		});

		// Token: 0x04000184 RID: 388
		private static readonly MethodInfo readerDepthGet = typeof(MessagePackReader).GetRuntimeProperty("Depth").GetMethod;

		// Token: 0x04000185 RID: 389
		private static readonly MethodInfo readerDepthSet = typeof(MessagePackReader).GetRuntimeProperty("Depth").SetMethod;

		// Token: 0x04000186 RID: 390
		private static readonly Func<Type, MethodInfo> getSerialize = (Type t) => typeof(IMessagePackFormatter<>).MakeGenericType(new Type[]
		{
			t
		}).GetRuntimeMethod("Serialize", new Type[]
		{
			typeof(MessagePackWriter).MakeByRefType(),
			t,
			typeof(MessagePackSerializerOptions)
		});

		// Token: 0x04000187 RID: 391
		private static readonly Func<Type, MethodInfo> getDeserialize = (Type t) => typeof(IMessagePackFormatter<>).MakeGenericType(new Type[]
		{
			t
		}).GetRuntimeMethod("Deserialize", new Type[]
		{
			DynamicObjectTypeBuilder.refMessagePackReader,
			typeof(MessagePackSerializerOptions)
		});

		// Token: 0x04000188 RID: 392
		private static readonly ConstructorInfo messagePackSerializationExceptionMessageOnlyConstructor = typeof(MessagePackSerializationException).GetTypeInfo().DeclaredConstructors.First(delegate(ConstructorInfo x)
		{
			ParameterInfo[] parameters = x.GetParameters();
			return parameters.Length == 1 && parameters[0].ParameterType == typeof(string);
		});

		// Token: 0x04000189 RID: 393
		private static readonly MethodInfo onBeforeSerialize = typeof(IMessagePackSerializationCallbackReceiver).GetRuntimeMethod("OnBeforeSerialize", Type.EmptyTypes);

		// Token: 0x0400018A RID: 394
		private static readonly MethodInfo onAfterDeserialize = typeof(IMessagePackSerializationCallbackReceiver).GetRuntimeMethod("OnAfterDeserialize", Type.EmptyTypes);

		// Token: 0x0400018B RID: 395
		private static readonly ConstructorInfo objectCtor = typeof(object).GetTypeInfo().DeclaredConstructors.First((ConstructorInfo x) => x.GetParameters().Length == 0);

		// Token: 0x02000172 RID: 370
		internal static class MessagePackWriterTypeInfo
		{
			// Token: 0x040002E3 RID: 739
			internal static readonly TypeInfo TypeInfo = typeof(MessagePackWriter).GetTypeInfo();

			// Token: 0x040002E4 RID: 740
			internal static readonly MethodInfo WriteMapHeader = typeof(MessagePackWriter).GetRuntimeMethod("WriteMapHeader", new Type[]
			{
				typeof(int)
			});

			// Token: 0x040002E5 RID: 741
			internal static readonly MethodInfo WriteArrayHeader = typeof(MessagePackWriter).GetRuntimeMethod("WriteArrayHeader", new Type[]
			{
				typeof(int)
			});

			// Token: 0x040002E6 RID: 742
			internal static readonly MethodInfo WriteBytes = typeof(MessagePackWriter).GetRuntimeMethod("Write", new Type[]
			{
				typeof(ReadOnlySpan<byte>)
			});

			// Token: 0x040002E7 RID: 743
			internal static readonly MethodInfo WriteNil = typeof(MessagePackWriter).GetRuntimeMethod("WriteNil", Type.EmptyTypes);

			// Token: 0x040002E8 RID: 744
			internal static readonly MethodInfo WriteRaw = typeof(MessagePackWriter).GetRuntimeMethod("WriteRaw", new Type[]
			{
				typeof(ReadOnlySpan<byte>)
			});
		}

		// Token: 0x02000173 RID: 371
		internal static class MessagePackReaderTypeInfo
		{
			// Token: 0x040002E9 RID: 745
			internal static readonly TypeInfo TypeInfo = typeof(MessagePackReader).GetTypeInfo();

			// Token: 0x040002EA RID: 746
			internal static readonly MethodInfo ReadArrayHeader = typeof(MessagePackReader).GetRuntimeMethod("ReadArrayHeader", Type.EmptyTypes);

			// Token: 0x040002EB RID: 747
			internal static readonly MethodInfo ReadMapHeader = typeof(MessagePackReader).GetRuntimeMethod("ReadMapHeader", Type.EmptyTypes);

			// Token: 0x040002EC RID: 748
			internal static readonly MethodInfo ReadBytes = typeof(MessagePackReader).GetRuntimeMethod("ReadBytes", Type.EmptyTypes);

			// Token: 0x040002ED RID: 749
			internal static readonly MethodInfo TryReadNil = typeof(MessagePackReader).GetRuntimeMethod("TryReadNil", Type.EmptyTypes);

			// Token: 0x040002EE RID: 750
			internal static readonly MethodInfo Skip = typeof(MessagePackReader).GetRuntimeMethod("Skip", Type.EmptyTypes);
		}

		// Token: 0x02000174 RID: 372
		internal static class CodeGenHelpersTypeInfo
		{
			// Token: 0x040002EF RID: 751
			public static readonly MethodInfo GetEncodedStringBytes = typeof(CodeGenHelpers).GetRuntimeMethod("GetEncodedStringBytes", new Type[]
			{
				typeof(string)
			});
		}

		// Token: 0x02000175 RID: 373
		internal static class EmitInfo
		{
			// Token: 0x040002F0 RID: 752
			public static readonly MethodInfo GetTypeFromHandle = ExpressionUtility.GetMethodInfo<Type>(Expression.Lambda<Func<Type>>(Expression.Call(null, methodof(Type.GetTypeFromHandle(RuntimeTypeHandle)), new Expression[]
			{
				Expression.Constant(default(RuntimeTypeHandle), typeof(RuntimeTypeHandle))
			}), Array.Empty<ParameterExpression>()));

			// Token: 0x040002F1 RID: 753
			public static readonly MethodInfo TypeGetProperty = ExpressionUtility.GetMethodInfo<Type, PropertyInfo>((Type t) => t.GetTypeInfo().GetProperty(null, BindingFlags.Default));

			// Token: 0x040002F2 RID: 754
			public static readonly MethodInfo TypeGetField = ExpressionUtility.GetMethodInfo<Type, FieldInfo>((Type t) => t.GetTypeInfo().GetField(null, BindingFlags.Default));

			// Token: 0x040002F3 RID: 755
			public static readonly MethodInfo GetCustomAttributeMessagePackFormatterAttribute = ExpressionUtility.GetMethodInfo<MessagePackFormatterAttribute>(Expression.Lambda<Func<MessagePackFormatterAttribute>>(Expression.Call(null, methodof(MemberInfo.GetCustomAttribute(bool)), new Expression[]
			{
				Expression.Constant(null, typeof(MemberInfo)),
				Expression.Constant(false, typeof(bool))
			}), Array.Empty<ParameterExpression>()));

			// Token: 0x040002F4 RID: 756
			public static readonly MethodInfo ActivatorCreateInstance = ExpressionUtility.GetMethodInfo<object>(Expression.Lambda<Func<object>>(Expression.Call(null, methodof(Activator.CreateInstance(Type, object[])), new Expression[]
			{
				Expression.Constant(null, typeof(Type)),
				Expression.Constant(null, typeof(object[]))
			}), Array.Empty<ParameterExpression>()));

			// Token: 0x020001A3 RID: 419
			internal static class MessagePackFormatterAttr
			{
				// Token: 0x0400039A RID: 922
				internal static readonly MethodInfo FormatterType = ExpressionUtility.GetPropertyInfo<MessagePackFormatterAttribute, Type>((MessagePackFormatterAttribute attr) => attr.FormatterType).GetGetMethod();

				// Token: 0x0400039B RID: 923
				internal static readonly MethodInfo Arguments = ExpressionUtility.GetPropertyInfo<MessagePackFormatterAttribute, object[]>((MessagePackFormatterAttribute attr) => attr.Arguments).GetGetMethod();
			}
		}

		// Token: 0x02000176 RID: 374
		private class DeserializeInfo
		{
			// Token: 0x1700005C RID: 92
			// (get) Token: 0x06000709 RID: 1801 RVA: 0x00021757 File Offset: 0x0001F957
			// (set) Token: 0x0600070A RID: 1802 RVA: 0x0002175F File Offset: 0x0001F95F
			public ObjectSerializationInfo.EmittableMember MemberInfo { get; set; }

			// Token: 0x1700005D RID: 93
			// (get) Token: 0x0600070B RID: 1803 RVA: 0x00021768 File Offset: 0x0001F968
			// (set) Token: 0x0600070C RID: 1804 RVA: 0x00021770 File Offset: 0x0001F970
			public LocalBuilder LocalVariable { get; set; }

			// Token: 0x1700005E RID: 94
			// (get) Token: 0x0600070D RID: 1805 RVA: 0x00021779 File Offset: 0x0001F979
			// (set) Token: 0x0600070E RID: 1806 RVA: 0x00021781 File Offset: 0x0001F981
			public LocalBuilder IsInitializedLocalVariable { get; set; }

			// Token: 0x1700005F RID: 95
			// (get) Token: 0x0600070F RID: 1807 RVA: 0x0002178A File Offset: 0x0001F98A
			// (set) Token: 0x06000710 RID: 1808 RVA: 0x00021792 File Offset: 0x0001F992
			public Label SwitchLabel { get; set; }
		}
	}
}
