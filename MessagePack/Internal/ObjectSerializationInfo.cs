using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Reflection.Emit;
using System.Runtime.CompilerServices;
using System.Runtime.Serialization;

namespace MessagePack.Internal
{
	// Token: 0x02000064 RID: 100
	internal class ObjectSerializationInfo
	{
		// Token: 0x1700003C RID: 60
		// (get) Token: 0x06000328 RID: 808 RVA: 0x00015117 File Offset: 0x00013317
		// (set) Token: 0x06000329 RID: 809 RVA: 0x0001511F File Offset: 0x0001331F
		public Type Type { get; set; }

		// Token: 0x1700003D RID: 61
		// (get) Token: 0x0600032A RID: 810 RVA: 0x00015128 File Offset: 0x00013328
		// (set) Token: 0x0600032B RID: 811 RVA: 0x00015130 File Offset: 0x00013330
		public bool IsIntKey { get; set; }

		// Token: 0x1700003E RID: 62
		// (get) Token: 0x0600032C RID: 812 RVA: 0x00015139 File Offset: 0x00013339
		public bool IsStringKey
		{
			get
			{
				return !this.IsIntKey;
			}
		}

		// Token: 0x1700003F RID: 63
		// (get) Token: 0x0600032D RID: 813 RVA: 0x00015144 File Offset: 0x00013344
		// (set) Token: 0x0600032E RID: 814 RVA: 0x0001514C File Offset: 0x0001334C
		public bool IsClass { get; set; }

		// Token: 0x17000040 RID: 64
		// (get) Token: 0x0600032F RID: 815 RVA: 0x00015155 File Offset: 0x00013355
		public bool IsStruct
		{
			get
			{
				return !this.IsClass;
			}
		}

		// Token: 0x17000041 RID: 65
		// (get) Token: 0x06000330 RID: 816 RVA: 0x00015160 File Offset: 0x00013360
		// (set) Token: 0x06000331 RID: 817 RVA: 0x00015168 File Offset: 0x00013368
		public bool ShouldUseFormatterResolver { get; private set; }

		// Token: 0x17000042 RID: 66
		// (get) Token: 0x06000332 RID: 818 RVA: 0x00015171 File Offset: 0x00013371
		// (set) Token: 0x06000333 RID: 819 RVA: 0x00015179 File Offset: 0x00013379
		public ConstructorInfo BestmatchConstructor { get; set; }

		// Token: 0x17000043 RID: 67
		// (get) Token: 0x06000334 RID: 820 RVA: 0x00015182 File Offset: 0x00013382
		// (set) Token: 0x06000335 RID: 821 RVA: 0x0001518A File Offset: 0x0001338A
		public ObjectSerializationInfo.EmittableMemberAndConstructorParameter[] ConstructorParameters { get; set; }

		// Token: 0x17000044 RID: 68
		// (get) Token: 0x06000336 RID: 822 RVA: 0x00015193 File Offset: 0x00013393
		// (set) Token: 0x06000337 RID: 823 RVA: 0x0001519B File Offset: 0x0001339B
		public ObjectSerializationInfo.EmittableMember[] Members { get; set; }

		// Token: 0x06000338 RID: 824 RVA: 0x000151A4 File Offset: 0x000133A4
		private ObjectSerializationInfo()
		{
		}

		// Token: 0x06000339 RID: 825 RVA: 0x000151AC File Offset: 0x000133AC
		public static ObjectSerializationInfo CreateOrNull(Type type, bool forceStringKey, bool contractless, bool allowPrivate, bool dynamicMethod)
		{
			ObjectSerializationInfo.<>c__DisplayClass33_0 CS$<>8__locals1 = new ObjectSerializationInfo.<>c__DisplayClass33_0();
			CS$<>8__locals1.type = type;
			CS$<>8__locals1.dynamicMethod = dynamicMethod;
			CS$<>8__locals1.allowPrivate = allowPrivate;
			TypeInfo typeInfo = CS$<>8__locals1.type.GetTypeInfo();
			bool flag = typeInfo.IsClass || typeInfo.IsInterface || typeInfo.IsAbstract;
			CS$<>8__locals1.isClassRecord = (flag && ObjectSerializationInfo.IsClassRecord(typeInfo));
			bool isValueType = typeInfo.IsValueType;
			MessagePackObjectAttribute messagePackObjectAttribute = typeInfo.GetCustomAttributes<MessagePackObjectAttribute>().FirstOrDefault<MessagePackObjectAttribute>();
			DataContractAttribute customAttribute = typeInfo.GetCustomAttribute<DataContractAttribute>();
			if (messagePackObjectAttribute == null && customAttribute == null && !forceStringKey && !contractless)
			{
				return null;
			}
			bool flag2 = true;
			CS$<>8__locals1.intMembers = new Dictionary<int, ObjectSerializationInfo.EmittableMember>();
			CS$<>8__locals1.stringMembers = new Dictionary<string, ObjectSerializationInfo.EmittableMember>();
			checked
			{
				if (forceStringKey || contractless || (messagePackObjectAttribute != null && messagePackObjectAttribute.KeyAsPropertyName))
				{
					flag2 = (!forceStringKey && (messagePackObjectAttribute == null || !messagePackObjectAttribute.KeyAsPropertyName));
					int num = 0;
					using (IEnumerator<IGrouping<string, MemberInfo>> enumerator = (from m in CS$<>8__locals1.type.GetRuntimeProperties().Concat(CS$<>8__locals1.type.GetRuntimeFields().Cast<MemberInfo>()).OrderBy((MemberInfo m) => m.DeclaringType, ObjectSerializationInfo.OrderBaseTypesBeforeDerivedTypes.Instance)
					group m by m.Name).GetEnumerator())
					{
						while (enumerator.MoveNext())
						{
							IEnumerable<MemberInfo> source = enumerator.Current;
							bool flag3 = true;
							foreach (ObjectSerializationInfo.EmittableMember emittableMember in from n in source.Select(new Func<MemberInfo, ObjectSerializationInfo.EmittableMember>(CS$<>8__locals1.<CreateOrNull>g__CreateEmittableMember|1))
							where n != null
							select n)
							{
								MemberInfo memberInfo = emittableMember.PropertyInfo ?? emittableMember.FieldInfo;
								if (flag3)
								{
									flag3 = false;
									emittableMember.StringKey = memberInfo.Name;
								}
								else
								{
									emittableMember.StringKey = memberInfo.DeclaringType.FullName + "." + memberInfo.Name;
								}
								emittableMember.IntKey = num++;
								CS$<>8__locals1.<CreateOrNull>g__AddEmittableMemberOrIgnore|0(flag2, emittableMember, false);
							}
						}
						goto IL_44D;
					}
				}
				bool flag4 = true;
				int num2 = 0;
				foreach (ObjectSerializationInfo.EmittableMember emittableMember2 in from n in ObjectSerializationInfo.GetAllProperties(CS$<>8__locals1.type).Cast<MemberInfo>().Concat(ObjectSerializationInfo.GetAllFields(CS$<>8__locals1.type)).Select(new Func<MemberInfo, ObjectSerializationInfo.EmittableMember>(CS$<>8__locals1.<CreateOrNull>g__CreateEmittableMember|1))
				where n != null
				select n)
				{
					MemberInfo memberInfo2 = emittableMember2.PropertyInfo ?? emittableMember2.FieldInfo;
					KeyAttribute keyAttribute;
					if (messagePackObjectAttribute != null)
					{
						KeyAttribute customAttribute2 = memberInfo2.GetCustomAttribute(true);
						if (customAttribute2 == null)
						{
							throw new MessagePackDynamicObjectResolverException("all public members must mark KeyAttribute or IgnoreMemberAttribute. type:" + CS$<>8__locals1.type.FullName + " member:" + memberInfo2.Name);
						}
						keyAttribute = customAttribute2;
						if (keyAttribute.IntKey == null && keyAttribute.StringKey == null)
						{
							throw new MessagePackDynamicObjectResolverException("both IntKey and StringKey are null. type: " + CS$<>8__locals1.type.FullName + " member:" + memberInfo2.Name);
						}
					}
					else
					{
						DataMemberAttribute customAttribute3 = memberInfo2.GetCustomAttribute(true);
						if (customAttribute3 == null)
						{
							continue;
						}
						keyAttribute = ((customAttribute3.Order != -1) ? new KeyAttribute(customAttribute3.Order) : ((customAttribute3.Name != null) ? new KeyAttribute(customAttribute3.Name) : new KeyAttribute(memberInfo2.Name)));
					}
					emittableMember2.IsExplicitContract = true;
					if (flag4)
					{
						flag4 = false;
						flag2 = (keyAttribute.IntKey != null);
					}
					else if ((flag2 && keyAttribute.IntKey == null) || (!flag2 && keyAttribute.StringKey == null))
					{
						throw new MessagePackDynamicObjectResolverException("all members key type must be same. type: " + CS$<>8__locals1.type.FullName + " member:" + memberInfo2.Name);
					}
					if (flag2)
					{
						emittableMember2.IntKey = keyAttribute.IntKey.Value;
					}
					else
					{
						emittableMember2.StringKey = keyAttribute.StringKey;
						emittableMember2.IntKey = num2++;
					}
					CS$<>8__locals1.<CreateOrNull>g__AddEmittableMemberOrIgnore|0(flag2, emittableMember2, true);
				}
				IL_44D:
				IEnumerator<ConstructorInfo> enumerator3 = null;
				ConstructorInfo constructorInfo = typeInfo.DeclaredConstructors.SingleOrDefault((ConstructorInfo x) => x.GetCustomAttribute(false) != null);
				if (constructorInfo == null)
				{
					enumerator3 = (from x in typeInfo.DeclaredConstructors
					where !x.IsStatic && (CS$<>8__locals1.allowPrivate || x.IsPublic)
					orderby x.GetParameters().Length descending
					select x).GetEnumerator();
					if (enumerator3.MoveNext())
					{
						constructorInfo = enumerator3.Current;
					}
				}
				if (constructorInfo == null && !isValueType)
				{
					throw new MessagePackDynamicObjectResolverException("can't find public constructor. type:" + CS$<>8__locals1.type.FullName);
				}
				CS$<>8__locals1.constructorParameters = new List<ObjectSerializationInfo.EmittableMemberAndConstructorParameter>();
				if (constructorInfo != null)
				{
					IReadOnlyDictionary<int, ObjectSerializationInfo.EmittableMember> readOnlyDictionary = (from x in CS$<>8__locals1.intMembers
					orderby x.Key
					select x).Select((KeyValuePair<int, ObjectSerializationInfo.EmittableMember> x, int i) => new ValueTuple<ObjectSerializationInfo.EmittableMember, int>(x.Value, i)).ToDictionary(([TupleElementNames(new string[]
					{
						"Key",
						"Index"
					})] ValueTuple<ObjectSerializationInfo.EmittableMember, int> x) => x.Item2, ([TupleElementNames(new string[]
					{
						"Key",
						"Index"
					})] ValueTuple<ObjectSerializationInfo.EmittableMember, int> x) => x.Item1);
					ILookup<string, KeyValuePair<string, ObjectSerializationInfo.EmittableMember>> lookup = CS$<>8__locals1.stringMembers.ToLookup((KeyValuePair<string, ObjectSerializationInfo.EmittableMember> x) => x.Key, (KeyValuePair<string, ObjectSerializationInfo.EmittableMember> x) => x, StringComparer.OrdinalIgnoreCase);
					ILookup<string, KeyValuePair<string, ObjectSerializationInfo.EmittableMember>> lookup2 = CS$<>8__locals1.stringMembers.ToLookup((KeyValuePair<string, ObjectSerializationInfo.EmittableMember> x) => x.Value.Name, (KeyValuePair<string, ObjectSerializationInfo.EmittableMember> x) => x, StringComparer.OrdinalIgnoreCase);
					int num3;
					for (;;)
					{
						CS$<>8__locals1.constructorParameters.Clear();
						num3 = 0;
						foreach (ParameterInfo parameterInfo in constructorInfo.GetParameters())
						{
							if (flag2)
							{
								ObjectSerializationInfo.EmittableMember value;
								if (readOnlyDictionary.TryGetValue(num3, out value))
								{
									if ((parameterInfo.ParameterType == value.Type || parameterInfo.ParameterType.GetTypeInfo().IsAssignableFrom(value.Type)) && value.IsReadable)
									{
										CS$<>8__locals1.constructorParameters.Add(new ObjectSerializationInfo.EmittableMemberAndConstructorParameter
										{
											ConstructorParameter = parameterInfo,
											MemberInfo = value
										});
									}
									else
									{
										if (enumerator3 != null)
										{
											constructorInfo = null;
											break;
										}
										goto IL_6F3;
									}
								}
								else
								{
									if (enumerator3 != null)
									{
										constructorInfo = null;
										break;
									}
									goto IL_74F;
								}
							}
							else
							{
								IEnumerable<KeyValuePair<string, ObjectSerializationInfo.EmittableMember>> source2 = lookup[parameterInfo.Name];
								IEnumerable<KeyValuePair<string, ObjectSerializationInfo.EmittableMember>> enumerable = lookup2[parameterInfo.Name];
								int num4 = source2.Count<KeyValuePair<string, ObjectSerializationInfo.EmittableMember>>();
								int num5 = enumerable.Count<KeyValuePair<string, ObjectSerializationInfo.EmittableMember>>();
								int num6 = num4;
								if (num4 == 0 && num5 != 0)
								{
									num6 = num5;
									source2 = enumerable;
								}
								if (num6 != 0)
								{
									if (num6 != 1)
									{
										if (enumerator3 != null)
										{
											constructorInfo = null;
											break;
										}
										goto IL_7CF;
									}
									else
									{
										ObjectSerializationInfo.EmittableMember value = source2.First<KeyValuePair<string, ObjectSerializationInfo.EmittableMember>>().Value;
										if (parameterInfo.ParameterType.IsAssignableFrom(value.Type) && value.IsReadable)
										{
											CS$<>8__locals1.constructorParameters.Add(new ObjectSerializationInfo.EmittableMemberAndConstructorParameter
											{
												ConstructorParameter = parameterInfo,
												MemberInfo = value
											});
										}
										else
										{
											if (enumerator3 != null)
											{
												constructorInfo = null;
												break;
											}
											goto IL_880;
										}
									}
								}
								else
								{
									if (enumerator3 != null)
									{
										constructorInfo = null;
										break;
									}
									goto IL_8D9;
								}
							}
							num3++;
						}
						if (!ObjectSerializationInfo.TryGetNextConstructor(enumerator3, ref constructorInfo))
						{
							goto Block_47;
						}
					}
					IL_6F3:
					ParameterInfo parameterInfo;
					throw new MessagePackDynamicObjectResolverException(string.Concat(new string[]
					{
						"can't find matched constructor parameter, parameterType mismatch. type:",
						CS$<>8__locals1.type.FullName,
						" parameterIndex:",
						num3.ToString(),
						" paramterType:",
						parameterInfo.ParameterType.Name
					}));
					IL_74F:
					throw new MessagePackDynamicObjectResolverException("can't find matched constructor parameter, index not found. type:" + CS$<>8__locals1.type.FullName + " parameterIndex:" + num3.ToString());
					IL_7CF:
					throw new MessagePackDynamicObjectResolverException(string.Concat(new string[]
					{
						"duplicate matched constructor parameter name:",
						CS$<>8__locals1.type.FullName,
						" parameterName:",
						parameterInfo.Name,
						" paramterType:",
						parameterInfo.ParameterType.Name
					}));
					IL_880:
					throw new MessagePackDynamicObjectResolverException(string.Concat(new string[]
					{
						"can't find matched constructor parameter, parameterType mismatch. type:",
						CS$<>8__locals1.type.FullName,
						" parameterName:",
						parameterInfo.Name,
						" paramterType:",
						parameterInfo.ParameterType.Name
					}));
					IL_8D9:
					throw new MessagePackDynamicObjectResolverException("can't find matched constructor parameter, index not found. type:" + CS$<>8__locals1.type.FullName + " parameterName:" + parameterInfo.Name);
					Block_47:
					if (constructorInfo == null)
					{
						throw new MessagePackDynamicObjectResolverException("can't find matched constructor. type:" + CS$<>8__locals1.type.FullName);
					}
				}
				ObjectSerializationInfo.EmittableMember[] source3;
				if (flag2)
				{
					source3 = (from x in CS$<>8__locals1.intMembers.Values
					orderby x.IntKey
					select x).ToArray<ObjectSerializationInfo.EmittableMember>();
				}
				else
				{
					source3 = CS$<>8__locals1.stringMembers.Values.OrderBy(delegate(ObjectSerializationInfo.EmittableMember x)
					{
						DataMemberAttribute dataMemberAttribute = x.GetDataMemberAttribute();
						if (dataMemberAttribute == null)
						{
							return int.MaxValue;
						}
						return dataMemberAttribute.Order;
					}).ToArray<ObjectSerializationInfo.EmittableMember>();
				}
				bool shouldUseFormatterResolver = false;
				foreach (ObjectSerializationInfo.EmittableMemberAndConstructorParameter emittableMemberAndConstructorParameter in CS$<>8__locals1.constructorParameters)
				{
					emittableMemberAndConstructorParameter.MemberInfo.IsWrittenByConstructor = true;
				}
				ObjectSerializationInfo.EmittableMember[] array = (from m in source3
				where m.IsExplicitContract || m.IsWrittenByConstructor || m.IsWritable
				select m).ToArray<ObjectSerializationInfo.EmittableMember>();
				foreach (ObjectSerializationInfo.EmittableMember emittableMember3 in array)
				{
					if (!ObjectSerializationInfo.IsOptimizeTargetType(emittableMember3.Type) && emittableMember3.GetMessagePackFormatterAttribute() == null)
					{
						shouldUseFormatterResolver = true;
						break;
					}
				}
				if (!CS$<>8__locals1.allowPrivate)
				{
					ObjectSerializationInfo.EmittableMember emittableMember4 = (from m in array
					where m.IsProblematicInitProperty && !CS$<>8__locals1.constructorParameters.Any((ObjectSerializationInfo.EmittableMemberAndConstructorParameter cp) => cp.MemberInfo == m)
					select m).FirstOrDefault<ObjectSerializationInfo.EmittableMember>();
					if (emittableMember4 != null)
					{
						emittableMember4.ThrowIfNotWritable();
					}
				}
				return new ObjectSerializationInfo
				{
					Type = CS$<>8__locals1.type,
					IsClass = flag,
					ShouldUseFormatterResolver = shouldUseFormatterResolver,
					BestmatchConstructor = constructorInfo,
					ConstructorParameters = CS$<>8__locals1.constructorParameters.ToArray(),
					IsIntKey = flag2,
					Members = array
				};
			}
		}

		/// <devremarks>
		/// Keep this list in sync with ShouldUseFormatterResolverHelper.PrimitiveTypes.
		/// </devremarks>
		// Token: 0x0600033A RID: 826 RVA: 0x00015CF4 File Offset: 0x00013EF4
		internal static bool IsOptimizeTargetType(Type type)
		{
			return type == typeof(short) || type == typeof(int) || type == typeof(long) || type == typeof(ushort) || type == typeof(uint) || type == typeof(ulong) || type == typeof(float) || type == typeof(double) || type == typeof(bool) || type == typeof(byte) || type == typeof(sbyte) || type == typeof(char) || type == typeof(byte[]);
		}

		// Token: 0x0600033B RID: 827 RVA: 0x00015DFA File Offset: 0x00013FFA
		private static IEnumerable<FieldInfo> GetAllFields(Type type)
		{
			if (type.BaseType != null)
			{
				foreach (FieldInfo fieldInfo in ObjectSerializationInfo.GetAllFields(type.BaseType))
				{
					yield return fieldInfo;
				}
				IEnumerator<FieldInfo> enumerator = null;
			}
			foreach (FieldInfo fieldInfo2 in type.GetFields(BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic))
			{
				yield return fieldInfo2;
			}
			FieldInfo[] array = null;
			yield break;
			yield break;
		}

		// Token: 0x0600033C RID: 828 RVA: 0x00015E0A File Offset: 0x0001400A
		private static IEnumerable<PropertyInfo> GetAllProperties(Type type)
		{
			if (type.BaseType != null)
			{
				foreach (PropertyInfo propertyInfo in ObjectSerializationInfo.GetAllProperties(type.BaseType))
				{
					yield return propertyInfo;
				}
				IEnumerator<PropertyInfo> enumerator = null;
			}
			foreach (PropertyInfo propertyInfo2 in type.GetProperties(BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic))
			{
				yield return propertyInfo2;
			}
			PropertyInfo[] array = null;
			yield break;
			yield break;
		}

		// Token: 0x0600033D RID: 829 RVA: 0x00015E1A File Offset: 0x0001401A
		private static bool IsClassRecord(TypeInfo type)
		{
			return type.IsClass && type.GetMethod("<Clone>$", BindingFlags.Instance | BindingFlags.Public) != null;
		}

		// Token: 0x0600033E RID: 830 RVA: 0x00015E36 File Offset: 0x00014036
		private static bool TryGetNextConstructor(IEnumerator<ConstructorInfo> ctorEnumerator, ref ConstructorInfo ctor)
		{
			if (ctorEnumerator == null || ctor != null)
			{
				return false;
			}
			if (ctorEnumerator.MoveNext())
			{
				ctor = ctorEnumerator.Current;
				return true;
			}
			ctor = null;
			return false;
		}

		// Token: 0x02000188 RID: 392
		public class EmittableMemberAndConstructorParameter
		{
			// Token: 0x17000060 RID: 96
			// (get) Token: 0x06000752 RID: 1874 RVA: 0x000221A1 File Offset: 0x000203A1
			// (set) Token: 0x06000753 RID: 1875 RVA: 0x000221A9 File Offset: 0x000203A9
			public ObjectSerializationInfo.EmittableMember MemberInfo { get; set; }

			// Token: 0x17000061 RID: 97
			// (get) Token: 0x06000754 RID: 1876 RVA: 0x000221B2 File Offset: 0x000203B2
			// (set) Token: 0x06000755 RID: 1877 RVA: 0x000221BA File Offset: 0x000203BA
			public ParameterInfo ConstructorParameter { get; set; }
		}

		// Token: 0x02000189 RID: 393
		public class EmittableMember
		{
			// Token: 0x06000757 RID: 1879 RVA: 0x000221CB File Offset: 0x000203CB
			internal EmittableMember(bool dynamicMethod)
			{
				this.dynamicMethod = dynamicMethod;
			}

			// Token: 0x17000062 RID: 98
			// (get) Token: 0x06000758 RID: 1880 RVA: 0x000221DA File Offset: 0x000203DA
			public bool IsProperty
			{
				get
				{
					return this.PropertyInfo != null;
				}
			}

			// Token: 0x17000063 RID: 99
			// (get) Token: 0x06000759 RID: 1881 RVA: 0x000221E8 File Offset: 0x000203E8
			public bool IsField
			{
				get
				{
					return this.FieldInfo != null;
				}
			}

			// Token: 0x17000064 RID: 100
			// (get) Token: 0x0600075A RID: 1882 RVA: 0x000221F6 File Offset: 0x000203F6
			// (set) Token: 0x0600075B RID: 1883 RVA: 0x000221FE File Offset: 0x000203FE
			public bool IsWritable { get; set; }

			// Token: 0x17000065 RID: 101
			// (get) Token: 0x0600075C RID: 1884 RVA: 0x00022207 File Offset: 0x00020407
			// (set) Token: 0x0600075D RID: 1885 RVA: 0x0002220F File Offset: 0x0002040F
			public bool IsWrittenByConstructor { get; set; }

			/// <summary>
			/// Gets a value indicating whether the property can only be set by an object initializer, a constructor, or another `init` member.
			/// </summary>
			// Token: 0x17000066 RID: 102
			// (get) Token: 0x0600075E RID: 1886 RVA: 0x00022218 File Offset: 0x00020418
			public bool IsInitOnly
			{
				get
				{
					PropertyInfo propertyInfo = this.PropertyInfo;
					bool? flag;
					if (propertyInfo == null)
					{
						flag = null;
					}
					else
					{
						MethodInfo setMethod = propertyInfo.GetSetMethod(true);
						if (setMethod == null)
						{
							flag = null;
						}
						else
						{
							flag = new bool?(setMethod.ReturnParameter.GetRequiredCustomModifiers().Any((Type modifierType) => modifierType.FullName == "System.Runtime.CompilerServices.IsExternalInit"));
						}
					}
					bool? flag2 = flag;
					return flag2.GetValueOrDefault();
				}
			}

			// Token: 0x17000067 RID: 103
			// (get) Token: 0x0600075F RID: 1887 RVA: 0x0002228A File Offset: 0x0002048A
			// (set) Token: 0x06000760 RID: 1888 RVA: 0x00022292 File Offset: 0x00020492
			public bool IsReadable { get; set; }

			// Token: 0x17000068 RID: 104
			// (get) Token: 0x06000761 RID: 1889 RVA: 0x0002229B File Offset: 0x0002049B
			// (set) Token: 0x06000762 RID: 1890 RVA: 0x000222A3 File Offset: 0x000204A3
			public int IntKey { get; set; }

			// Token: 0x17000069 RID: 105
			// (get) Token: 0x06000763 RID: 1891 RVA: 0x000222AC File Offset: 0x000204AC
			// (set) Token: 0x06000764 RID: 1892 RVA: 0x000222B4 File Offset: 0x000204B4
			public string StringKey { get; set; }

			// Token: 0x1700006A RID: 106
			// (get) Token: 0x06000765 RID: 1893 RVA: 0x000222BD File Offset: 0x000204BD
			public Type Type
			{
				get
				{
					if (!this.IsField)
					{
						return this.PropertyInfo.PropertyType;
					}
					return this.FieldInfo.FieldType;
				}
			}

			// Token: 0x1700006B RID: 107
			// (get) Token: 0x06000766 RID: 1894 RVA: 0x000222DE File Offset: 0x000204DE
			// (set) Token: 0x06000767 RID: 1895 RVA: 0x000222E6 File Offset: 0x000204E6
			public FieldInfo FieldInfo { get; set; }

			// Token: 0x1700006C RID: 108
			// (get) Token: 0x06000768 RID: 1896 RVA: 0x000222EF File Offset: 0x000204EF
			// (set) Token: 0x06000769 RID: 1897 RVA: 0x000222F7 File Offset: 0x000204F7
			public PropertyInfo PropertyInfo { get; set; }

			// Token: 0x1700006D RID: 109
			// (get) Token: 0x0600076A RID: 1898 RVA: 0x00022300 File Offset: 0x00020500
			public string Name
			{
				get
				{
					if (!this.IsProperty)
					{
						return this.FieldInfo.Name;
					}
					return this.PropertyInfo.Name;
				}
			}

			// Token: 0x1700006E RID: 110
			// (get) Token: 0x0600076B RID: 1899 RVA: 0x00022321 File Offset: 0x00020521
			public bool IsValueType
			{
				get
				{
					return (this.IsProperty ? this.PropertyInfo.PropertyType : this.FieldInfo.FieldType).IsValueType;
				}
			}

			/// <summary>
			/// Gets or sets a value indicating whether this member is explicitly opted in with an attribute.
			/// </summary>
			// Token: 0x1700006F RID: 111
			// (get) Token: 0x0600076C RID: 1900 RVA: 0x00022348 File Offset: 0x00020548
			// (set) Token: 0x0600076D RID: 1901 RVA: 0x00022350 File Offset: 0x00020550
			public bool IsExplicitContract { get; set; }

			/// <summary>
			/// Gets a value indicating whether a dynamic resolver can write to this property,
			/// going beyond <see cref="P:MessagePack.Internal.ObjectSerializationInfo.EmittableMember.IsWritable" /> by also considering CLR bugs.
			/// </summary>
			// Token: 0x17000070 RID: 112
			// (get) Token: 0x0600076E RID: 1902 RVA: 0x00022359 File Offset: 0x00020559
			internal bool IsActuallyWritable
			{
				get
				{
					return this.IsWritable && (this.dynamicMethod || !this.IsProblematicInitProperty);
				}
			}

			/// <summary>
			/// Gets a value indicating whether this member is a property with an <see langword="init" /> property setter
			/// and is declared on a generic class.
			/// </summary>
			/// <remarks>
			/// <see href="https://github.com/neuecc/MessagePack-CSharp/issues/1134">A bug</see> in <see cref="T:System.Reflection.Emit.MethodBuilder" />
			/// blocks its ability to invoke property init accessors when in a generic class.
			/// </remarks>
			// Token: 0x17000071 RID: 113
			// (get) Token: 0x0600076F RID: 1903 RVA: 0x00022378 File Offset: 0x00020578
			internal bool IsProblematicInitProperty
			{
				get
				{
					PropertyInfo propertyInfo = this.PropertyInfo;
					return propertyInfo != null && propertyInfo.DeclaringType.IsGenericType && this.IsInitOnly;
				}
			}

			// Token: 0x06000770 RID: 1904 RVA: 0x000223A4 File Offset: 0x000205A4
			public MessagePackFormatterAttribute GetMessagePackFormatterAttribute()
			{
				if (this.IsProperty)
				{
					return this.PropertyInfo.GetCustomAttribute(true);
				}
				return this.FieldInfo.GetCustomAttribute(true);
			}

			// Token: 0x06000771 RID: 1905 RVA: 0x000223C7 File Offset: 0x000205C7
			public DataMemberAttribute GetDataMemberAttribute()
			{
				if (this.IsProperty)
				{
					return this.PropertyInfo.GetCustomAttribute(true);
				}
				return this.FieldInfo.GetCustomAttribute(true);
			}

			// Token: 0x06000772 RID: 1906 RVA: 0x000223EA File Offset: 0x000205EA
			public void EmitLoadValue(ILGenerator il)
			{
				if (this.IsProperty)
				{
					il.EmitCall(this.PropertyInfo.GetGetMethod(true));
					return;
				}
				il.Emit(OpCodes.Ldfld, this.FieldInfo);
			}

			// Token: 0x06000773 RID: 1907 RVA: 0x00022418 File Offset: 0x00020618
			public void EmitStoreValue(ILGenerator il)
			{
				if (this.IsProperty)
				{
					il.EmitCall(this.PropertyInfo.GetSetMethod(true));
					return;
				}
				il.Emit(OpCodes.Stfld, this.FieldInfo);
			}

			// Token: 0x06000774 RID: 1908 RVA: 0x00022448 File Offset: 0x00020648
			internal void ThrowIfNotWritable()
			{
				if (this.IsProblematicInitProperty && !this.dynamicMethod)
				{
					throw new InitAccessorInGenericClassNotSupportedException(string.Concat(new string[]
					{
						"`init` property accessor ",
						this.PropertyInfo.SetMethod.DeclaringType.FullName,
						".",
						this.PropertyInfo.Name,
						" found in generic type, which is not supported with the DynamicObjectResolver. Use the AllowPrivate variety of the resolver instead. See https://github.com/neuecc/MessagePack-CSharp/issues/1134 for details."
					}));
				}
			}

			// Token: 0x04000343 RID: 835
			private readonly bool dynamicMethod;
		}

		// Token: 0x0200018A RID: 394
		private class OrderBaseTypesBeforeDerivedTypes : IComparer<Type>
		{
			// Token: 0x06000775 RID: 1909 RVA: 0x000224B4 File Offset: 0x000206B4
			private OrderBaseTypesBeforeDerivedTypes()
			{
			}

			// Token: 0x06000776 RID: 1910 RVA: 0x000224BC File Offset: 0x000206BC
			public int Compare(Type x, Type y)
			{
				if (x.IsEquivalentTo(y))
				{
					return 0;
				}
				if (x.IsAssignableFrom(y))
				{
					return -1;
				}
				if (!y.IsAssignableFrom(x))
				{
					return 0;
				}
				return 1;
			}

			// Token: 0x0400034C RID: 844
			internal static readonly ObjectSerializationInfo.OrderBaseTypesBeforeDerivedTypes Instance = new ObjectSerializationInfo.OrderBaseTypesBeforeDerivedTypes();
		}
	}
}
