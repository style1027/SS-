using System;
using System.CodeDom.Compiler;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Reflection;

namespace SimpleJson.Reflection
{
	// Token: 0x0200000B RID: 11
	[GeneratedCode("reflection-utils", "1.0.0")]
	internal class ReflectionUtils
	{
		// Token: 0x06000091 RID: 145 RVA: 0x00008EC0 File Offset: 0x000070C0
		public static TypeInfo GetTypeInfo(Type type)
		{
			return type.GetTypeInfo();
		}

		// Token: 0x06000092 RID: 146 RVA: 0x00008EC8 File Offset: 0x000070C8
		public static Attribute GetAttribute(MemberInfo info, Type type)
		{
			if (info == null || type == null || !info.IsDefined(type))
			{
				return null;
			}
			return info.GetCustomAttribute(type);
		}

		// Token: 0x06000093 RID: 147 RVA: 0x00008EF0 File Offset: 0x000070F0
		public static Type GetGenericListElementType(Type type)
		{
			foreach (Type implementedInterface in type.GetTypeInfo().ImplementedInterfaces)
			{
				if (ReflectionUtils.IsTypeGeneric(implementedInterface) && implementedInterface.GetGenericTypeDefinition() == typeof(IList<>))
				{
					return ReflectionUtils.GetGenericTypeArguments(implementedInterface)[0];
				}
			}
			return ReflectionUtils.GetGenericTypeArguments(type)[0];
		}

		// Token: 0x06000094 RID: 148 RVA: 0x00008F70 File Offset: 0x00007170
		public static Attribute GetAttribute(Type objectType, Type attributeType)
		{
			if (objectType == null || attributeType == null || !objectType.GetTypeInfo().IsDefined(attributeType))
			{
				return null;
			}
			return objectType.GetTypeInfo().GetCustomAttribute(attributeType);
		}

		// Token: 0x06000095 RID: 149 RVA: 0x00008FA0 File Offset: 0x000071A0
		public static Type[] GetGenericTypeArguments(Type type)
		{
			return type.GetTypeInfo().GenericTypeArguments;
		}

		// Token: 0x06000096 RID: 150 RVA: 0x00008FAD File Offset: 0x000071AD
		public static bool IsTypeGeneric(Type type)
		{
			return ReflectionUtils.GetTypeInfo(type).IsGenericType;
		}

		// Token: 0x06000097 RID: 151 RVA: 0x00008FBC File Offset: 0x000071BC
		public static bool IsTypeGenericeCollectionInterface(Type type)
		{
			if (!ReflectionUtils.IsTypeGeneric(type))
			{
				return false;
			}
			Type genericTypeDefinition = type.GetGenericTypeDefinition();
			return genericTypeDefinition == typeof(IList<>) || genericTypeDefinition == typeof(ICollection<>) || genericTypeDefinition == typeof(IEnumerable<>);
		}

		// Token: 0x06000098 RID: 152 RVA: 0x00009010 File Offset: 0x00007210
		public static bool IsAssignableFrom(Type type1, Type type2)
		{
			return ReflectionUtils.GetTypeInfo(type1).IsAssignableFrom(ReflectionUtils.GetTypeInfo(type2));
		}

		// Token: 0x06000099 RID: 153 RVA: 0x00009024 File Offset: 0x00007224
		public static bool IsTypeDictionary(Type type)
		{
			return typeof(IDictionary<, >).GetTypeInfo().IsAssignableFrom(type.GetTypeInfo()) || (ReflectionUtils.GetTypeInfo(type).IsGenericType && type.GetGenericTypeDefinition() == typeof(IDictionary<, >));
		}

		// Token: 0x0600009A RID: 154 RVA: 0x00009073 File Offset: 0x00007273
		public static bool IsNullableType(Type type)
		{
			return ReflectionUtils.GetTypeInfo(type).IsGenericType && type.GetGenericTypeDefinition() == typeof(Nullable<>);
		}

		// Token: 0x0600009B RID: 155 RVA: 0x00009099 File Offset: 0x00007299
		public static object ToNullableType(object obj, Type nullableType)
		{
			if (obj != null)
			{
				return Convert.ChangeType(obj, Nullable.GetUnderlyingType(nullableType), CultureInfo.InvariantCulture);
			}
			return null;
		}

		// Token: 0x0600009C RID: 156 RVA: 0x000090B1 File Offset: 0x000072B1
		public static bool IsValueType(Type type)
		{
			return ReflectionUtils.GetTypeInfo(type).IsValueType;
		}

		// Token: 0x0600009D RID: 157 RVA: 0x000090BE File Offset: 0x000072BE
		public static IEnumerable<ConstructorInfo> GetConstructors(Type type)
		{
			return type.GetTypeInfo().DeclaredConstructors;
		}

		// Token: 0x0600009E RID: 158 RVA: 0x000090CC File Offset: 0x000072CC
		public static ConstructorInfo GetConstructorInfo(Type type, params Type[] argsType)
		{
			foreach (ConstructorInfo constructor in ReflectionUtils.GetConstructors(type))
			{
				ParameterInfo[] parameters = constructor.GetParameters();
				if (argsType.Length == parameters.Length)
				{
					int num = 0;
					bool flag = true;
					ParameterInfo[] parameters2 = constructor.GetParameters();
					for (int i = 0; i < parameters2.Length; i++)
					{
						if (parameters2[i].ParameterType != argsType[num])
						{
							flag = false;
							break;
						}
					}
					if (flag)
					{
						return constructor;
					}
				}
			}
			return null;
		}

		// Token: 0x0600009F RID: 159 RVA: 0x00009168 File Offset: 0x00007368
		public static IEnumerable<PropertyInfo> GetProperties(Type type)
		{
			return type.GetRuntimeProperties();
		}

		// Token: 0x060000A0 RID: 160 RVA: 0x00009170 File Offset: 0x00007370
		public static IEnumerable<FieldInfo> GetFields(Type type)
		{
			return type.GetRuntimeFields();
		}

		// Token: 0x060000A1 RID: 161 RVA: 0x00009178 File Offset: 0x00007378
		public static MethodInfo GetGetterMethodInfo(PropertyInfo propertyInfo)
		{
			return propertyInfo.GetMethod;
		}

		// Token: 0x060000A2 RID: 162 RVA: 0x00009180 File Offset: 0x00007380
		public static MethodInfo GetSetterMethodInfo(PropertyInfo propertyInfo)
		{
			return propertyInfo.SetMethod;
		}

		// Token: 0x060000A3 RID: 163 RVA: 0x00009188 File Offset: 0x00007388
		public static ReflectionUtils.ConstructorDelegate GetContructor(ConstructorInfo constructorInfo)
		{
			return ReflectionUtils.GetConstructorByReflection(constructorInfo);
		}

		// Token: 0x060000A4 RID: 164 RVA: 0x00009190 File Offset: 0x00007390
		public static ReflectionUtils.ConstructorDelegate GetContructor(Type type, params Type[] argsType)
		{
			return ReflectionUtils.GetConstructorByReflection(type, argsType);
		}

		// Token: 0x060000A5 RID: 165 RVA: 0x0000919C File Offset: 0x0000739C
		public static ReflectionUtils.ConstructorDelegate GetConstructorByReflection(ConstructorInfo constructorInfo)
		{
			return (object[] args) => constructorInfo.Invoke(args);
		}

		// Token: 0x060000A6 RID: 166 RVA: 0x000091C4 File Offset: 0x000073C4
		public static ReflectionUtils.ConstructorDelegate GetConstructorByReflection(Type type, params Type[] argsType)
		{
			ConstructorInfo constructorInfo = ReflectionUtils.GetConstructorInfo(type, argsType);
			if (!(constructorInfo == null))
			{
				return ReflectionUtils.GetConstructorByReflection(constructorInfo);
			}
			return null;
		}

		// Token: 0x060000A7 RID: 167 RVA: 0x000091EA File Offset: 0x000073EA
		public static ReflectionUtils.GetDelegate GetGetMethod(PropertyInfo propertyInfo)
		{
			return ReflectionUtils.GetGetMethodByReflection(propertyInfo);
		}

		// Token: 0x060000A8 RID: 168 RVA: 0x000091F2 File Offset: 0x000073F2
		public static ReflectionUtils.GetDelegate GetGetMethod(FieldInfo fieldInfo)
		{
			return ReflectionUtils.GetGetMethodByReflection(fieldInfo);
		}

		// Token: 0x060000A9 RID: 169 RVA: 0x000091FC File Offset: 0x000073FC
		public static ReflectionUtils.GetDelegate GetGetMethodByReflection(PropertyInfo propertyInfo)
		{
			MethodInfo methodInfo = ReflectionUtils.GetGetterMethodInfo(propertyInfo);
			return (object source) => methodInfo.Invoke(source, ReflectionUtils.EmptyObjects);
		}

		// Token: 0x060000AA RID: 170 RVA: 0x00009228 File Offset: 0x00007428
		public static ReflectionUtils.GetDelegate GetGetMethodByReflection(FieldInfo fieldInfo)
		{
			return (object source) => fieldInfo.GetValue(source);
		}

		// Token: 0x060000AB RID: 171 RVA: 0x0000924E File Offset: 0x0000744E
		public static ReflectionUtils.SetDelegate GetSetMethod(PropertyInfo propertyInfo)
		{
			return ReflectionUtils.GetSetMethodByReflection(propertyInfo);
		}

		// Token: 0x060000AC RID: 172 RVA: 0x00009256 File Offset: 0x00007456
		public static ReflectionUtils.SetDelegate GetSetMethod(FieldInfo fieldInfo)
		{
			return ReflectionUtils.GetSetMethodByReflection(fieldInfo);
		}

		// Token: 0x060000AD RID: 173 RVA: 0x00009260 File Offset: 0x00007460
		public static ReflectionUtils.SetDelegate GetSetMethodByReflection(PropertyInfo propertyInfo)
		{
			MethodInfo methodInfo = ReflectionUtils.GetSetterMethodInfo(propertyInfo);
			return delegate(object source, object value)
			{
				methodInfo.Invoke(source, new object[]
				{
					value
				});
			};
		}

		// Token: 0x060000AE RID: 174 RVA: 0x0000928C File Offset: 0x0000748C
		public static ReflectionUtils.SetDelegate GetSetMethodByReflection(FieldInfo fieldInfo)
		{
			return delegate(object source, object value)
			{
				fieldInfo.SetValue(source, value);
			};
		}

		// Token: 0x04000071 RID: 113
		public static readonly object[] EmptyObjects = new object[0];

		// Token: 0x020004D3 RID: 1235
		// (Invoke) Token: 0x06002A1C RID: 10780
		public delegate object GetDelegate(object source);

		// Token: 0x020004D4 RID: 1236
		// (Invoke) Token: 0x06002A20 RID: 10784
		public delegate void SetDelegate(object source, object value);

		// Token: 0x020004D5 RID: 1237
		// (Invoke) Token: 0x06002A24 RID: 10788
		public delegate object ConstructorDelegate(params object[] args);

		// Token: 0x020004D6 RID: 1238
		// (Invoke) Token: 0x06002A28 RID: 10792
		public delegate TValue ThreadSafeDictionaryValueFactory<TKey, TValue>(TKey key);

		// Token: 0x020004D7 RID: 1239
		public sealed class ThreadSafeDictionary<TKey, TValue> : IDictionary<TKey, TValue>, ICollection<KeyValuePair<TKey, TValue>>, IEnumerable<KeyValuePair<TKey, TValue>>, IEnumerable
		{
			// Token: 0x17000757 RID: 1879
			// (get) Token: 0x06002A2B RID: 10795 RVA: 0x00154EA6 File Offset: 0x001530A6
			public ICollection<TKey> Keys
			{
				get
				{
					return this._dictionary.Keys;
				}
			}

			// Token: 0x17000758 RID: 1880
			// (get) Token: 0x06002A2C RID: 10796 RVA: 0x00154EB3 File Offset: 0x001530B3
			public ICollection<TValue> Values
			{
				get
				{
					return this._dictionary.Values;
				}
			}

			// Token: 0x17000759 RID: 1881
			public TValue this[TKey key]
			{
				get
				{
					return this.Get(key);
				}
				set
				{
					throw new NotImplementedException();
				}
			}

			// Token: 0x1700075A RID: 1882
			// (get) Token: 0x06002A2F RID: 10799 RVA: 0x00154ED0 File Offset: 0x001530D0
			public int Count
			{
				get
				{
					return this._dictionary.Count;
				}
			}

			// Token: 0x1700075B RID: 1883
			// (get) Token: 0x06002A30 RID: 10800 RVA: 0x00154EDD File Offset: 0x001530DD
			public bool IsReadOnly
			{
				get
				{
					throw new NotImplementedException();
				}
			}

			// Token: 0x06002A31 RID: 10801 RVA: 0x00154EE4 File Offset: 0x001530E4
			public ThreadSafeDictionary(ReflectionUtils.ThreadSafeDictionaryValueFactory<TKey, TValue> valueFactory)
			{
				this._valueFactory = valueFactory;
			}

			// Token: 0x06002A32 RID: 10802 RVA: 0x00154F00 File Offset: 0x00153100
			public TValue Get(TKey key)
			{
				if (this._dictionary == null)
				{
					return this.AddValue(key);
				}
				TValue value;
				if (!this._dictionary.TryGetValue(key, out value))
				{
					return this.AddValue(key);
				}
				return value;
			}

			// Token: 0x06002A33 RID: 10803 RVA: 0x00154F38 File Offset: 0x00153138
			public TValue AddValue(TKey key)
			{
				TValue val = this._valueFactory(key);
				object @lock = this._lock;
				TValue result;
				lock (@lock)
				{
					if (this._dictionary != null)
					{
						TValue value;
						if (this._dictionary.TryGetValue(key, out value))
						{
							result = value;
						}
						else
						{
							Dictionary<TKey, TValue> dictionary = new Dictionary<TKey, TValue>(this._dictionary);
							dictionary[key] = val;
							this._dictionary = dictionary;
							result = val;
						}
					}
					else
					{
						this._dictionary = new Dictionary<TKey, TValue>();
						this._dictionary[key] = val;
						result = val;
					}
				}
				return result;
			}

			// Token: 0x06002A34 RID: 10804 RVA: 0x00154FDC File Offset: 0x001531DC
			public void Add(TKey key, TValue value)
			{
				throw new NotImplementedException();
			}

			// Token: 0x06002A35 RID: 10805 RVA: 0x00154FE3 File Offset: 0x001531E3
			public bool ContainsKey(TKey key)
			{
				return this._dictionary.ContainsKey(key);
			}

			// Token: 0x06002A36 RID: 10806 RVA: 0x00154FF1 File Offset: 0x001531F1
			public bool Remove(TKey key)
			{
				throw new NotImplementedException();
			}

			// Token: 0x06002A37 RID: 10807 RVA: 0x00154FF8 File Offset: 0x001531F8
			public bool TryGetValue(TKey key, out TValue value)
			{
				value = this[key];
				return true;
			}

			// Token: 0x06002A38 RID: 10808 RVA: 0x00155008 File Offset: 0x00153208
			public void Add(KeyValuePair<TKey, TValue> item)
			{
				throw new NotImplementedException();
			}

			// Token: 0x06002A39 RID: 10809 RVA: 0x0015500F File Offset: 0x0015320F
			public void Clear()
			{
				throw new NotImplementedException();
			}

			// Token: 0x06002A3A RID: 10810 RVA: 0x00155016 File Offset: 0x00153216
			public bool Contains(KeyValuePair<TKey, TValue> item)
			{
				throw new NotImplementedException();
			}

			// Token: 0x06002A3B RID: 10811 RVA: 0x0015501D File Offset: 0x0015321D
			public void CopyTo(KeyValuePair<TKey, TValue>[] array, int arrayIndex)
			{
				throw new NotImplementedException();
			}

			// Token: 0x06002A3C RID: 10812 RVA: 0x00155024 File Offset: 0x00153224
			public bool Remove(KeyValuePair<TKey, TValue> item)
			{
				throw new NotImplementedException();
			}

			// Token: 0x06002A3D RID: 10813 RVA: 0x0015502B File Offset: 0x0015322B
			public IEnumerator<KeyValuePair<TKey, TValue>> GetEnumerator()
			{
				return this._dictionary.GetEnumerator();
			}

			// Token: 0x06002A3E RID: 10814 RVA: 0x0015503D File Offset: 0x0015323D
			IEnumerator IEnumerable.GetEnumerator()
			{
				return this._dictionary.GetEnumerator();
			}

			// Token: 0x04001C38 RID: 7224
			public readonly object _lock = new object();

			// Token: 0x04001C39 RID: 7225
			public readonly ReflectionUtils.ThreadSafeDictionaryValueFactory<TKey, TValue> _valueFactory;

			// Token: 0x04001C3A RID: 7226
			public Dictionary<TKey, TValue> _dictionary;
		}
	}
}
