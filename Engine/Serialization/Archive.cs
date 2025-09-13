using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;

namespace Engine.Serialization
{
	// Token: 0x020000A7 RID: 167
	public class Archive
	{
		// Token: 0x17000108 RID: 264
		// (get) Token: 0x060007F6 RID: 2038 RVA: 0x0002A61C File Offset: 0x0002881C
		// (set) Token: 0x060007F7 RID: 2039 RVA: 0x0002A624 File Offset: 0x00028824
		public int Version { get; set; }

		// Token: 0x17000109 RID: 265
		// (get) Token: 0x060007F8 RID: 2040 RVA: 0x0002A62D File Offset: 0x0002882D
		// (set) Token: 0x060007F9 RID: 2041 RVA: 0x0002A635 File Offset: 0x00028835
		public bool UseObjectInfos { get; set; } = true;

		// Token: 0x060007FA RID: 2042 RVA: 0x0002A63E File Offset: 0x0002883E
		protected Archive(int version)
		{
			this.Version = version;
		}

		// Token: 0x060007FB RID: 2043 RVA: 0x0002A658 File Offset: 0x00028858
		public static bool IsTypeSerializable(Type type)
		{
			return Archive.GetSerializeData(type, true).Read != null;
		}

		// Token: 0x060007FC RID: 2044 RVA: 0x0002A67C File Offset: 0x0002887C
		public static void SetTypeSerializationOptions(Type type, bool useObjectInfo, bool autoConstructObject)
		{
			Dictionary<Type, Archive.SerializeData> serializeDataByType = Archive.m_serializeDataByType;
			lock (serializeDataByType)
			{
				Archive.SerializeData serializeData = new Archive.SerializeData
				{
					UseObjectInfo = useObjectInfo,
					AutoConstructObject = autoConstructObject
				};
				Archive.SerializeData value;
				bool flag2 = Archive.m_serializeDataByType.TryGetValue(type, out value);
				if (flag2)
				{
					value.MergeOptionsFrom(serializeData);
				}
				else
				{
					Archive.m_pendingOptionsByType[type] = serializeData;
				}
			}
		}

		// Token: 0x060007FD RID: 2045 RVA: 0x0002A6FC File Offset: 0x000288FC
		protected static Archive.SerializeData GetSerializeData(Type type, bool allowEmptySerializer)
		{
			Dictionary<Type, Archive.SerializeData> serializeDataByType = Archive.m_serializeDataByType;
			Archive.SerializeData result;
			lock (serializeDataByType)
			{
				Archive.SerializeData value;
				bool flag2 = !Archive.m_serializeDataByType.TryGetValue(type, out value);
				if (flag2)
				{
					bool flag3 = type.GetTypeInfo().ImplementedInterfaces.Contains(typeof(ISerializable));
					if (flag3)
					{
						value = Archive.CreateSerializeDataForSerializable(type);
						Archive.AddSerializeData(value);
					}
					else
					{
						Archive.ScanAssembliesForSerializers();
						bool flag4 = !Archive.m_serializeDataByType.TryGetValue(type, out value);
						if (flag4)
						{
							bool isArray = type.IsArray;
							if (isArray)
							{
								TypeInfo value2;
								bool flag5 = Archive.m_genericSerializersByType.TryGetValue(typeof(Array), out value2);
								if (flag5)
								{
									value = Archive.CreateSerializeDataForSerializer(value2.MakeGenericType(new Type[]
									{
										type.GetElementType()
									}).GetTypeInfo(), type, typeof(Array));
									Archive.AddSerializeData(value);
								}
							}
							else
							{
								bool isGenericType = type.GetTypeInfo().IsGenericType;
								if (isGenericType)
								{
									Type genericTypeDefinition = type.GetGenericTypeDefinition();
									TypeInfo value3;
									bool flag6 = Archive.m_genericSerializersByType.TryGetValue(genericTypeDefinition, out value3);
									if (flag6)
									{
										value = Archive.CreateSerializeDataForSerializer(value3.MakeGenericType(type.GenericTypeArguments).GetTypeInfo(), type, type);
										Archive.AddSerializeData(value);
									}
								}
								else
								{
									bool flag7 = type.BaseType != null && Archive.IsTypeSerializable(type.BaseType);
									if (flag7)
									{
										value = Archive.GetSerializeData(type.BaseType, true).Clone();
										value.Type = type;
										value.AutoConstructObject = true;
									}
								}
							}
						}
						bool flag8 = value == null;
						if (flag8)
						{
							value = Archive.CreateEmptySerializeData(type);
							Archive.AddSerializeData(value);
						}
					}
				}
				bool flag9 = !allowEmptySerializer && value.Read == null;
				if (flag9)
				{
					throw new InvalidOperationException("ISerializer suitable for type \"" + type.FullName + "\" not found in any loaded assembly.");
				}
				result = value;
			}
			return result;
		}

		// Token: 0x060007FE RID: 2046 RVA: 0x0002A904 File Offset: 0x00028B04
		private static void ScanAssembliesForSerializers()
		{
			foreach (Assembly item in from a in TypeCache.LoadedAssemblies
			where !TypeCache.IsKnownSystemAssembly(a)
			select a)
			{
				bool flag = !Archive.m_scannedAssemblies.Contains(item);
				if (flag)
				{
					foreach (TypeInfo definedType in item.DefinedTypes)
					{
						foreach (Type implementedInterface in definedType.ImplementedInterfaces)
						{
							bool flag2 = implementedInterface.IsConstructedGenericType && implementedInterface.GetGenericTypeDefinition() == typeof(ISerializer<>);
							if (flag2)
							{
								bool flag3 = !definedType.IsGenericType || !definedType.IsGenericTypeDefinition;
								if (flag3)
								{
									Type type = implementedInterface.GenericTypeArguments[0];
									bool flag4 = !Archive.m_serializeDataByType.ContainsKey(type);
									if (flag4)
									{
										Archive.SerializeData serializeData = Archive.CreateSerializeDataForSerializer(definedType, type, type);
										bool flag5 = serializeData != null;
										if (flag5)
										{
											Archive.AddSerializeData(serializeData);
										}
									}
								}
								else
								{
									Type type2 = implementedInterface.GenericTypeArguments[0];
									Type key = (type2 == typeof(Array)) ? type2 : type2.GetGenericTypeDefinition();
									Archive.m_genericSerializersByType.Add(key, definedType);
								}
							}
						}
					}
					Archive.m_scannedAssemblies.Add(item);
				}
			}
		}

		// Token: 0x060007FF RID: 2047 RVA: 0x0002AB18 File Offset: 0x00028D18
		private static Archive.SerializeData CreateSerializeDataForSerializable(Type type)
		{
			return (Archive.SerializeData)typeof(Archive).GetTypeInfo().GetDeclaredMethod("CreateSerializeDataForSerializableHelper").MakeGenericMethod(new Type[]
			{
				type
			}).Invoke(null, new object[0]);
		}

		// Token: 0x06000800 RID: 2048 RVA: 0x0002AB64 File Offset: 0x00028D64
		private static Archive.SerializeData CreateSerializeDataForSerializer(TypeInfo serializerType, Type type, Type parameterType)
		{
			MethodInfo methodInfo = serializerType.GetDeclaredMethods("Serialize").FirstOrDefault(delegate(MethodInfo m)
			{
				ParameterInfo[] parameters2 = m.GetParameters();
				return parameters2.Length == 2 && parameters2[0].ParameterType == typeof(InputArchive) && parameters2[1].ParameterType == parameterType.MakeByRefType();
			});
			MethodInfo methodInfo2 = serializerType.GetDeclaredMethods("Serialize").FirstOrDefault(delegate(MethodInfo m)
			{
				ParameterInfo[] parameters = m.GetParameters();
				return parameters.Length == 2 && parameters[0].ParameterType == typeof(OutputArchive) && parameters[1].ParameterType == parameterType;
			});
			bool flag = methodInfo != null && methodInfo2 != null;
			Archive.SerializeData result;
			if (flag)
			{
				object target = Activator.CreateInstance(serializerType.AsType());
				Type delegateType = typeof(Archive.ReadDelegateGeneric<>).MakeGenericType(new Type[]
				{
					parameterType
				});
				Type delegateType2 = typeof(Archive.WriteDelegateGeneric<>).MakeGenericType(new Type[]
				{
					parameterType
				});
				Delegate @delegate = methodInfo.CreateDelegate(delegateType, target);
				Delegate delegate2 = methodInfo2.CreateDelegate(delegateType2, target);
				result = (Archive.SerializeData)typeof(Archive).GetTypeInfo().GetDeclaredMethod("CreateSerializeDataForSerializerHelper").MakeGenericMethod(new Type[]
				{
					type,
					parameterType
				}).Invoke(null, new object[]
				{
					@delegate,
					delegate2
				});
			}
			else
			{
				result = null;
			}
			return result;
		}

		// Token: 0x06000801 RID: 2049 RVA: 0x0002AC90 File Offset: 0x00028E90
		private static Archive.SerializeData CreateSerializeDataForSerializableHelper<T>() where T : ISerializable
		{
			Archive.SerializeData serializeData = Archive.CreateEmptySerializeData(typeof(T));
			bool isValueType = typeof(T).GetTypeInfo().IsValueType;
			if (isValueType)
			{
				serializeData.Read = delegate(InputArchive archive, ref object value)
				{
					T val = (T)((object)value);
					val.Serialize(archive);
					value = val;
				};
			}
			else
			{
				serializeData.Read = delegate(InputArchive archive, ref object value)
				{
					T t = (T)((object)value);
					t.Serialize(archive);
				};
			}
			serializeData.Write = delegate(OutputArchive archive, object value)
			{
				T t = (T)((object)value);
				t.Serialize(archive);
			};
			serializeData.AutoConstructObject = true;
			return serializeData;
		}

		// Token: 0x06000802 RID: 2050 RVA: 0x0002AD48 File Offset: 0x00028F48
		private static Archive.SerializeData CreateSerializeDataForSerializerHelper<T, TParam>(Delegate readDelegate, Delegate writeDelegate)
		{
			Archive.ReadDelegateGeneric<TParam> readDelegateGeneric = (Archive.ReadDelegateGeneric<TParam>)readDelegate;
			Archive.WriteDelegateGeneric<TParam> writeDelegateGeneric = (Archive.WriteDelegateGeneric<TParam>)writeDelegate;
			Archive.SerializeData serializeData = Archive.CreateEmptySerializeData(typeof(T));
			serializeData.Read = delegate(InputArchive archive, ref object value)
			{
				TParam value2 = (value != null) ? ((TParam)((object)value)) : default(TParam);
				readDelegateGeneric(archive, ref value2);
				value = value2;
			};
			serializeData.Write = delegate(OutputArchive archive, object value)
			{
				writeDelegateGeneric(archive, (TParam)((object)value));
			};
			return serializeData;
		}

		// Token: 0x06000803 RID: 2051 RVA: 0x0002ADB0 File Offset: 0x00028FB0
		private static Archive.SerializeData CreateEmptySerializeData(Type type)
		{
			return new Archive.SerializeData
			{
				Type = type,
				UseObjectInfo = (!type.GetTypeInfo().IsValueType && type != typeof(string)),
				IsHumanReadableSupported = HumanReadableConverter.IsTypeSupported(type)
			};
		}

		// Token: 0x06000804 RID: 2052 RVA: 0x0002AE04 File Offset: 0x00029004
		private static void AddSerializeData(Archive.SerializeData serializeData)
		{
			Archive.SerializeData value;
			bool flag = Archive.m_pendingOptionsByType.TryGetValue(serializeData.Type, out value);
			if (flag)
			{
				serializeData.MergeOptionsFrom(value);
			}
			Archive.m_serializeDataByType.Add(serializeData.Type, serializeData);
		}

		// Token: 0x040003B6 RID: 950
		private static HashSet<Assembly> m_scannedAssemblies = new HashSet<Assembly>();

		// Token: 0x040003B7 RID: 951
		private static Dictionary<Type, Archive.SerializeData> m_serializeDataByType = new Dictionary<Type, Archive.SerializeData>();

		// Token: 0x040003B8 RID: 952
		private static Dictionary<Type, Archive.SerializeData> m_pendingOptionsByType = new Dictionary<Type, Archive.SerializeData>();

		// Token: 0x040003B9 RID: 953
		private static Dictionary<Type, TypeInfo> m_genericSerializersByType = new Dictionary<Type, TypeInfo>();

		// Token: 0x0200017D RID: 381
		// (Invoke) Token: 0x06000D42 RID: 3394
		private delegate void ReadDelegateGeneric<T>(InputArchive archive, ref T value);

		// Token: 0x0200017E RID: 382
		// (Invoke) Token: 0x06000D46 RID: 3398
		private delegate void WriteDelegateGeneric<T>(OutputArchive archive, T value);

		// Token: 0x0200017F RID: 383
		// (Invoke) Token: 0x06000D4A RID: 3402
		protected delegate void ReadDelegate(InputArchive archive, ref object value);

		// Token: 0x02000180 RID: 384
		// (Invoke) Token: 0x06000D4E RID: 3406
		protected delegate void WriteDelegate(OutputArchive archive, object value);

		// Token: 0x02000181 RID: 385
		protected class SerializeData
		{
			// Token: 0x06000D51 RID: 3409 RVA: 0x000413D9 File Offset: 0x0003F5D9
			public void MergeOptionsFrom(Archive.SerializeData serializeData)
			{
				this.UseObjectInfo = serializeData.UseObjectInfo;
				this.AutoConstructObject = serializeData.AutoConstructObject;
			}

			// Token: 0x06000D52 RID: 3410 RVA: 0x000413F4 File Offset: 0x0003F5F4
			public Archive.SerializeData Clone()
			{
				return (Archive.SerializeData)base.MemberwiseClone();
			}

			// Token: 0x040006AA RID: 1706
			public Type Type;

			// Token: 0x040006AB RID: 1707
			public bool IsHumanReadableSupported;

			// Token: 0x040006AC RID: 1708
			public Archive.ReadDelegate Read;

			// Token: 0x040006AD RID: 1709
			public Archive.WriteDelegate Write;

			// Token: 0x040006AE RID: 1710
			public bool UseObjectInfo;

			// Token: 0x040006AF RID: 1711
			public bool AutoConstructObject;
		}
	}
}
