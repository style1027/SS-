using System;
using System.Collections.Generic;
using System.Net;
using System.Reflection;
using System.Runtime.Serialization;

namespace LiteNetLib.Utils
{
	// Token: 0x02000033 RID: 51
	public class NetSerializer
	{
		// Token: 0x060001ED RID: 493 RVA: 0x0000BDE9 File Offset: 0x00009FE9
		public void RegisterNestedType<T>() where T : struct, INetSerializable
		{
			this._registeredTypes.Add(typeof(T), new NetSerializer.CustomTypeStruct<T>());
		}

		// Token: 0x060001EE RID: 494 RVA: 0x0000BE07 File Offset: 0x0000A007
		public void RegisterNestedType<T>(Func<T> constructor) where T : class, INetSerializable
		{
			this._registeredTypes.Add(typeof(T), new NetSerializer.CustomTypeClass<T>(constructor));
		}

		// Token: 0x060001EF RID: 495 RVA: 0x0000BE26 File Offset: 0x0000A026
		public void RegisterNestedType<T>(Action<NetDataWriter, T> writer, Func<NetDataReader, T> reader)
		{
			this._registeredTypes.Add(typeof(T), new NetSerializer.CustomTypeStatic<T>(writer, reader));
		}

		// Token: 0x060001F0 RID: 496 RVA: 0x0000BE46 File Offset: 0x0000A046
		public NetSerializer() : this(0)
		{
		}

		// Token: 0x060001F1 RID: 497 RVA: 0x0000BE51 File Offset: 0x0000A051
		public NetSerializer(int maxStringLength)
		{
			this._maxStringLength = maxStringLength;
		}

		// Token: 0x060001F2 RID: 498 RVA: 0x0000BE70 File Offset: 0x0000A070
		private NetSerializer.ClassInfo<T> RegisterInternal<T>()
		{
			bool flag = NetSerializer.ClassInfo<T>.Instance != null;
			NetSerializer.ClassInfo<T> instance;
			if (flag)
			{
				instance = NetSerializer.ClassInfo<T>.Instance;
			}
			else
			{
				Type t = typeof(T);
				PropertyInfo[] props = t.GetProperties(BindingFlags.Instance | BindingFlags.Public | BindingFlags.GetProperty | BindingFlags.SetProperty);
				List<NetSerializer.FastCall<T>> serializers = new List<NetSerializer.FastCall<T>>();
				foreach (PropertyInfo property in props)
				{
					Type propertyType = property.PropertyType;
					Type elementType = propertyType.IsArray ? propertyType.GetElementType() : propertyType;
					NetSerializer.CallType callType = propertyType.IsArray ? NetSerializer.CallType.Array : NetSerializer.CallType.Basic;
					bool flag2 = propertyType.IsGenericType && propertyType.GetGenericTypeDefinition() == typeof(List<>);
					if (flag2)
					{
						elementType = propertyType.GetGenericArguments()[0];
						callType = NetSerializer.CallType.List;
					}
					bool flag3 = Attribute.IsDefined(property, typeof(IgnoreDataMemberAttribute));
					if (!flag3)
					{
						MethodInfo getMethod = property.GetGetMethod();
						MethodInfo setMethod = property.GetSetMethod();
						bool flag4 = getMethod == null || setMethod == null;
						if (!flag4)
						{
							NetSerializer.FastCall<T> serialzer = null;
							bool isEnum = propertyType.IsEnum;
							if (isEnum)
							{
								Type underlyingType = Enum.GetUnderlyingType(propertyType);
								bool flag5 = underlyingType == typeof(byte);
								if (flag5)
								{
									serialzer = new NetSerializer.EnumByteSerializer<T>(property, propertyType);
								}
								else
								{
									bool flag6 = underlyingType == typeof(int);
									if (!flag6)
									{
										throw new InvalidTypeException("Not supported enum underlying type: " + underlyingType.Name);
									}
									serialzer = new NetSerializer.EnumIntSerializer<T>(property, propertyType);
								}
							}
							else
							{
								bool flag7 = elementType == typeof(string);
								if (flag7)
								{
									serialzer = new NetSerializer.StringSerializer<T>(this._maxStringLength);
								}
								else
								{
									bool flag8 = elementType == typeof(bool);
									if (flag8)
									{
										serialzer = new NetSerializer.BoolSerializer<T>();
									}
									else
									{
										bool flag9 = elementType == typeof(byte);
										if (flag9)
										{
											serialzer = new NetSerializer.ByteSerializer<T>();
										}
										else
										{
											bool flag10 = elementType == typeof(sbyte);
											if (flag10)
											{
												serialzer = new NetSerializer.SByteSerializer<T>();
											}
											else
											{
												bool flag11 = elementType == typeof(short);
												if (flag11)
												{
													serialzer = new NetSerializer.ShortSerializer<T>();
												}
												else
												{
													bool flag12 = elementType == typeof(ushort);
													if (flag12)
													{
														serialzer = new NetSerializer.UShortSerializer<T>();
													}
													else
													{
														bool flag13 = elementType == typeof(int);
														if (flag13)
														{
															serialzer = new NetSerializer.IntSerializer<T>();
														}
														else
														{
															bool flag14 = elementType == typeof(uint);
															if (flag14)
															{
																serialzer = new NetSerializer.UIntSerializer<T>();
															}
															else
															{
																bool flag15 = elementType == typeof(long);
																if (flag15)
																{
																	serialzer = new NetSerializer.LongSerializer<T>();
																}
																else
																{
																	bool flag16 = elementType == typeof(ulong);
																	if (flag16)
																	{
																		serialzer = new NetSerializer.ULongSerializer<T>();
																	}
																	else
																	{
																		bool flag17 = elementType == typeof(float);
																		if (flag17)
																		{
																			serialzer = new NetSerializer.FloatSerializer<T>();
																		}
																		else
																		{
																			bool flag18 = elementType == typeof(double);
																			if (flag18)
																			{
																				serialzer = new NetSerializer.DoubleSerializer<T>();
																			}
																			else
																			{
																				bool flag19 = elementType == typeof(char);
																				if (flag19)
																				{
																					serialzer = new NetSerializer.CharSerializer<T>();
																				}
																				else
																				{
																					bool flag20 = elementType == typeof(IPEndPoint);
																					if (flag20)
																					{
																						serialzer = new NetSerializer.IPEndPointSerializer<T>();
																					}
																					else
																					{
																						NetSerializer.CustomType customType;
																						this._registeredTypes.TryGetValue(elementType, out customType);
																						bool flag21 = customType != null;
																						if (flag21)
																						{
																							serialzer = customType.Get<T>();
																						}
																					}
																				}
																			}
																		}
																	}
																}
															}
														}
													}
												}
											}
										}
									}
								}
							}
							bool flag22 = serialzer != null;
							if (!flag22)
							{
								throw new InvalidTypeException("Unknown property type: " + propertyType.FullName);
							}
							serialzer.Init(getMethod, setMethod, callType);
							serializers.Add(serialzer);
						}
					}
				}
				NetSerializer.ClassInfo<T>.Instance = new NetSerializer.ClassInfo<T>(serializers);
				instance = NetSerializer.ClassInfo<T>.Instance;
			}
			return instance;
		}

		// Token: 0x060001F3 RID: 499 RVA: 0x0000C22E File Offset: 0x0000A42E
		public void Register<T>()
		{
			this.RegisterInternal<T>();
		}

		// Token: 0x060001F4 RID: 500 RVA: 0x0000C238 File Offset: 0x0000A438
		public T Deserialize<T>(NetDataReader reader) where T : class, new()
		{
			NetSerializer.ClassInfo<T> info = this.RegisterInternal<T>();
			T result = Activator.CreateInstance<T>();
			try
			{
				info.Read(result, reader);
			}
			catch
			{
				return default(T);
			}
			return result;
		}

		// Token: 0x060001F5 RID: 501 RVA: 0x0000C284 File Offset: 0x0000A484
		public bool Deserialize<T>(NetDataReader reader, T target) where T : class, new()
		{
			NetSerializer.ClassInfo<T> info = this.RegisterInternal<T>();
			try
			{
				info.Read(target, reader);
			}
			catch
			{
				return false;
			}
			return true;
		}

		// Token: 0x060001F6 RID: 502 RVA: 0x0000C2C4 File Offset: 0x0000A4C4
		public void Serialize<T>(NetDataWriter writer, T obj) where T : class, new()
		{
			this.RegisterInternal<T>().Write(obj, writer);
		}

		// Token: 0x060001F7 RID: 503 RVA: 0x0000C2D8 File Offset: 0x0000A4D8
		public byte[] Serialize<T>(T obj) where T : class, new()
		{
			bool flag = this._writer == null;
			if (flag)
			{
				this._writer = new NetDataWriter();
			}
			this._writer.Reset();
			this.Serialize<T>(this._writer, obj);
			return this._writer.CopyData();
		}

		// Token: 0x0400013B RID: 315
		private NetDataWriter _writer;

		// Token: 0x0400013C RID: 316
		private readonly int _maxStringLength;

		// Token: 0x0400013D RID: 317
		private readonly Dictionary<Type, NetSerializer.CustomType> _registeredTypes = new Dictionary<Type, NetSerializer.CustomType>();

		// Token: 0x0200005E RID: 94
		private enum CallType
		{
			// Token: 0x0400018F RID: 399
			Basic,
			// Token: 0x04000190 RID: 400
			Array,
			// Token: 0x04000191 RID: 401
			List
		}

		// Token: 0x0200005F RID: 95
		private abstract class FastCall<T>
		{
			// Token: 0x0600028E RID: 654 RVA: 0x0000D156 File Offset: 0x0000B356
			public virtual void Init(MethodInfo getMethod, MethodInfo setMethod, NetSerializer.CallType type)
			{
				this.Type = type;
			}

			// Token: 0x0600028F RID: 655
			public abstract void Read(T inf, NetDataReader r);

			// Token: 0x06000290 RID: 656
			public abstract void Write(T inf, NetDataWriter w);

			// Token: 0x06000291 RID: 657
			public abstract void ReadArray(T inf, NetDataReader r);

			// Token: 0x06000292 RID: 658
			public abstract void WriteArray(T inf, NetDataWriter w);

			// Token: 0x06000293 RID: 659
			public abstract void ReadList(T inf, NetDataReader r);

			// Token: 0x06000294 RID: 660
			public abstract void WriteList(T inf, NetDataWriter w);

			// Token: 0x04000192 RID: 402
			public NetSerializer.CallType Type;
		}

		// Token: 0x02000060 RID: 96
		private abstract class FastCallSpecific<TClass, TProperty> : NetSerializer.FastCall<TClass>
		{
			// Token: 0x06000296 RID: 662 RVA: 0x0000D169 File Offset: 0x0000B369
			public override void ReadArray(TClass inf, NetDataReader r)
			{
				string str = "Unsupported type: ";
				Type typeFromHandle = typeof(TProperty);
				throw new InvalidTypeException(str + ((typeFromHandle != null) ? typeFromHandle.ToString() : null) + "[]");
			}

			// Token: 0x06000297 RID: 663 RVA: 0x0000D196 File Offset: 0x0000B396
			public override void WriteArray(TClass inf, NetDataWriter w)
			{
				string str = "Unsupported type: ";
				Type typeFromHandle = typeof(TProperty);
				throw new InvalidTypeException(str + ((typeFromHandle != null) ? typeFromHandle.ToString() : null) + "[]");
			}

			// Token: 0x06000298 RID: 664 RVA: 0x0000D1C3 File Offset: 0x0000B3C3
			public override void ReadList(TClass inf, NetDataReader r)
			{
				string str = "Unsupported type: List<";
				Type typeFromHandle = typeof(TProperty);
				throw new InvalidTypeException(str + ((typeFromHandle != null) ? typeFromHandle.ToString() : null) + ">");
			}

			// Token: 0x06000299 RID: 665 RVA: 0x0000D1F0 File Offset: 0x0000B3F0
			public override void WriteList(TClass inf, NetDataWriter w)
			{
				string str = "Unsupported type: List<";
				Type typeFromHandle = typeof(TProperty);
				throw new InvalidTypeException(str + ((typeFromHandle != null) ? typeFromHandle.ToString() : null) + ">");
			}

			// Token: 0x0600029A RID: 666 RVA: 0x0000D220 File Offset: 0x0000B420
			protected TProperty[] ReadArrayHelper(TClass inf, NetDataReader r)
			{
				ushort count = r.GetUShort();
				TProperty[] arr = this.GetterArr(inf);
				arr = ((arr == null || arr.Length != (int)count) ? new TProperty[(int)count] : arr);
				this.SetterArr(inf, arr);
				return arr;
			}

			// Token: 0x0600029B RID: 667 RVA: 0x0000D268 File Offset: 0x0000B468
			protected TProperty[] WriteArrayHelper(TClass inf, NetDataWriter w)
			{
				TProperty[] arr = this.GetterArr(inf);
				w.Put((ushort)arr.Length);
				return arr;
			}

			// Token: 0x0600029C RID: 668 RVA: 0x0000D294 File Offset: 0x0000B494
			protected List<TProperty> ReadListHelper(TClass inf, NetDataReader r, out int len)
			{
				len = (int)r.GetUShort();
				List<TProperty> list = this.GetterList(inf);
				bool flag = list == null;
				if (flag)
				{
					list = new List<TProperty>(len);
					this.SetterList(inf, list);
				}
				return list;
			}

			// Token: 0x0600029D RID: 669 RVA: 0x0000D2DC File Offset: 0x0000B4DC
			protected List<TProperty> WriteListHelper(TClass inf, NetDataWriter w, out int len)
			{
				List<TProperty> list = this.GetterList(inf);
				bool flag = list == null;
				List<TProperty> result;
				if (flag)
				{
					len = 0;
					w.Put(0);
					result = null;
				}
				else
				{
					len = list.Count;
					w.Put((ushort)len);
					result = list;
				}
				return result;
			}

			// Token: 0x0600029E RID: 670 RVA: 0x0000D328 File Offset: 0x0000B528
			public override void Init(MethodInfo getMethod, MethodInfo setMethod, NetSerializer.CallType type)
			{
				base.Init(getMethod, setMethod, type);
				if (type != NetSerializer.CallType.Array)
				{
					if (type != NetSerializer.CallType.List)
					{
						this.Getter = (Func<TClass, TProperty>)Delegate.CreateDelegate(typeof(Func<TClass, TProperty>), getMethod);
						this.Setter = (Action<TClass, TProperty>)Delegate.CreateDelegate(typeof(Action<TClass, TProperty>), setMethod);
					}
					else
					{
						this.GetterList = (Func<TClass, List<TProperty>>)Delegate.CreateDelegate(typeof(Func<TClass, List<TProperty>>), getMethod);
						this.SetterList = (Action<TClass, List<TProperty>>)Delegate.CreateDelegate(typeof(Action<TClass, List<TProperty>>), setMethod);
					}
				}
				else
				{
					this.GetterArr = (Func<TClass, TProperty[]>)Delegate.CreateDelegate(typeof(Func<TClass, TProperty[]>), getMethod);
					this.SetterArr = (Action<TClass, TProperty[]>)Delegate.CreateDelegate(typeof(Action<TClass, TProperty[]>), setMethod);
				}
			}

			// Token: 0x04000193 RID: 403
			protected Func<TClass, TProperty> Getter;

			// Token: 0x04000194 RID: 404
			protected Action<TClass, TProperty> Setter;

			// Token: 0x04000195 RID: 405
			protected Func<TClass, TProperty[]> GetterArr;

			// Token: 0x04000196 RID: 406
			protected Action<TClass, TProperty[]> SetterArr;

			// Token: 0x04000197 RID: 407
			protected Func<TClass, List<TProperty>> GetterList;

			// Token: 0x04000198 RID: 408
			protected Action<TClass, List<TProperty>> SetterList;
		}

		// Token: 0x02000061 RID: 97
		private abstract class FastCallSpecificAuto<TClass, TProperty> : NetSerializer.FastCallSpecific<TClass, TProperty>
		{
			// Token: 0x060002A0 RID: 672
			protected abstract void ElementRead(NetDataReader r, out TProperty prop);

			// Token: 0x060002A1 RID: 673
			protected abstract void ElementWrite(NetDataWriter w, ref TProperty prop);

			// Token: 0x060002A2 RID: 674 RVA: 0x0000D404 File Offset: 0x0000B604
			public override void Read(TClass inf, NetDataReader r)
			{
				TProperty elem;
				this.ElementRead(r, out elem);
				this.Setter(inf, elem);
			}

			// Token: 0x060002A3 RID: 675 RVA: 0x0000D42C File Offset: 0x0000B62C
			public override void Write(TClass inf, NetDataWriter w)
			{
				TProperty elem = this.Getter(inf);
				this.ElementWrite(w, ref elem);
			}

			// Token: 0x060002A4 RID: 676 RVA: 0x0000D454 File Offset: 0x0000B654
			public override void ReadArray(TClass inf, NetDataReader r)
			{
				TProperty[] arr = base.ReadArrayHelper(inf, r);
				for (int i = 0; i < arr.Length; i++)
				{
					this.ElementRead(r, out arr[i]);
				}
			}

			// Token: 0x060002A5 RID: 677 RVA: 0x0000D48C File Offset: 0x0000B68C
			public override void WriteArray(TClass inf, NetDataWriter w)
			{
				TProperty[] arr = base.WriteArrayHelper(inf, w);
				for (int i = 0; i < arr.Length; i++)
				{
					this.ElementWrite(w, ref arr[i]);
				}
			}
		}

		// Token: 0x02000062 RID: 98
		private sealed class FastCallStatic<TClass, TProperty> : NetSerializer.FastCallSpecific<TClass, TProperty>
		{
			// Token: 0x060002A7 RID: 679 RVA: 0x0000D4CD File Offset: 0x0000B6CD
			public FastCallStatic(Action<NetDataWriter, TProperty> write, Func<NetDataReader, TProperty> read)
			{
				this._writer = write;
				this._reader = read;
			}

			// Token: 0x060002A8 RID: 680 RVA: 0x0000D4E5 File Offset: 0x0000B6E5
			public override void Read(TClass inf, NetDataReader r)
			{
				this.Setter(inf, this._reader(r));
			}

			// Token: 0x060002A9 RID: 681 RVA: 0x0000D501 File Offset: 0x0000B701
			public override void Write(TClass inf, NetDataWriter w)
			{
				this._writer(w, this.Getter(inf));
			}

			// Token: 0x060002AA RID: 682 RVA: 0x0000D520 File Offset: 0x0000B720
			public override void ReadList(TClass inf, NetDataReader r)
			{
				int len;
				List<TProperty> list = base.ReadListHelper(inf, r, out len);
				int listCount = list.Count;
				for (int i = 0; i < len; i++)
				{
					bool flag = i < listCount;
					if (flag)
					{
						list[i] = this._reader(r);
					}
					else
					{
						list.Add(this._reader(r));
					}
				}
				bool flag2 = len < listCount;
				if (flag2)
				{
					list.RemoveRange(len, listCount - len);
				}
			}

			// Token: 0x060002AB RID: 683 RVA: 0x0000D59C File Offset: 0x0000B79C
			public override void WriteList(TClass inf, NetDataWriter w)
			{
				int len;
				List<TProperty> list = base.WriteListHelper(inf, w, out len);
				for (int i = 0; i < len; i++)
				{
					this._writer(w, list[i]);
				}
			}

			// Token: 0x060002AC RID: 684 RVA: 0x0000D5DC File Offset: 0x0000B7DC
			public override void ReadArray(TClass inf, NetDataReader r)
			{
				TProperty[] arr = base.ReadArrayHelper(inf, r);
				int len = arr.Length;
				for (int i = 0; i < len; i++)
				{
					arr[i] = this._reader(r);
				}
			}

			// Token: 0x060002AD RID: 685 RVA: 0x0000D61C File Offset: 0x0000B81C
			public override void WriteArray(TClass inf, NetDataWriter w)
			{
				TProperty[] arr = base.WriteArrayHelper(inf, w);
				int len = arr.Length;
				for (int i = 0; i < len; i++)
				{
					this._writer(w, arr[i]);
				}
			}

			// Token: 0x04000199 RID: 409
			private readonly Action<NetDataWriter, TProperty> _writer;

			// Token: 0x0400019A RID: 410
			private readonly Func<NetDataReader, TProperty> _reader;
		}

		// Token: 0x02000063 RID: 99
		private sealed class FastCallStruct<TClass, TProperty> : NetSerializer.FastCallSpecific<TClass, TProperty> where TProperty : struct, INetSerializable
		{
			// Token: 0x060002AE RID: 686 RVA: 0x0000D65B File Offset: 0x0000B85B
			public override void Read(TClass inf, NetDataReader r)
			{
				this._p.Deserialize(r);
				this.Setter(inf, this._p);
			}

			// Token: 0x060002AF RID: 687 RVA: 0x0000D684 File Offset: 0x0000B884
			public override void Write(TClass inf, NetDataWriter w)
			{
				this._p = this.Getter(inf);
				this._p.Serialize(w);
			}

			// Token: 0x060002B0 RID: 688 RVA: 0x0000D6AC File Offset: 0x0000B8AC
			public override void ReadList(TClass inf, NetDataReader r)
			{
				int len;
				List<TProperty> list = base.ReadListHelper(inf, r, out len);
				int listCount = list.Count;
				for (int i = 0; i < len; i++)
				{
					TProperty itm = default(TProperty);
					itm.Deserialize(r);
					bool flag = i < listCount;
					if (flag)
					{
						list[i] = itm;
					}
					else
					{
						list.Add(itm);
					}
				}
				bool flag2 = len < listCount;
				if (flag2)
				{
					list.RemoveRange(len, listCount - len);
				}
			}

			// Token: 0x060002B1 RID: 689 RVA: 0x0000D72C File Offset: 0x0000B92C
			public override void WriteList(TClass inf, NetDataWriter w)
			{
				int len;
				List<TProperty> list = base.WriteListHelper(inf, w, out len);
				for (int i = 0; i < len; i++)
				{
					TProperty tproperty = list[i];
					tproperty.Serialize(w);
				}
			}

			// Token: 0x060002B2 RID: 690 RVA: 0x0000D770 File Offset: 0x0000B970
			public override void ReadArray(TClass inf, NetDataReader r)
			{
				TProperty[] arr = base.ReadArrayHelper(inf, r);
				int len = arr.Length;
				for (int i = 0; i < len; i++)
				{
					arr[i].Deserialize(r);
				}
			}

			// Token: 0x060002B3 RID: 691 RVA: 0x0000D7B4 File Offset: 0x0000B9B4
			public override void WriteArray(TClass inf, NetDataWriter w)
			{
				TProperty[] arr = base.WriteArrayHelper(inf, w);
				int len = arr.Length;
				for (int i = 0; i < len; i++)
				{
					arr[i].Serialize(w);
				}
			}

			// Token: 0x0400019B RID: 411
			private TProperty _p;
		}

		// Token: 0x02000064 RID: 100
		private sealed class FastCallClass<TClass, TProperty> : NetSerializer.FastCallSpecific<TClass, TProperty> where TProperty : class, INetSerializable
		{
			// Token: 0x060002B5 RID: 693 RVA: 0x0000D7FE File Offset: 0x0000B9FE
			public FastCallClass(Func<TProperty> constructor)
			{
				this._constructor = constructor;
			}

			// Token: 0x060002B6 RID: 694 RVA: 0x0000D810 File Offset: 0x0000BA10
			public override void Read(TClass inf, NetDataReader r)
			{
				TProperty p = this._constructor();
				p.Deserialize(r);
				this.Setter(inf, p);
			}

			// Token: 0x060002B7 RID: 695 RVA: 0x0000D848 File Offset: 0x0000BA48
			public override void Write(TClass inf, NetDataWriter w)
			{
				TProperty p = this.Getter(inf);
				bool flag = p != null;
				if (flag)
				{
					p.Serialize(w);
				}
			}

			// Token: 0x060002B8 RID: 696 RVA: 0x0000D880 File Offset: 0x0000BA80
			public override void ReadList(TClass inf, NetDataReader r)
			{
				int len;
				List<TProperty> list = base.ReadListHelper(inf, r, out len);
				int listCount = list.Count;
				for (int i = 0; i < len; i++)
				{
					bool flag = i < listCount;
					if (flag)
					{
						list[i].Deserialize(r);
					}
					else
					{
						TProperty itm = this._constructor();
						itm.Deserialize(r);
						list.Add(itm);
					}
				}
				bool flag2 = len < listCount;
				if (flag2)
				{
					list.RemoveRange(len, listCount - len);
				}
			}

			// Token: 0x060002B9 RID: 697 RVA: 0x0000D910 File Offset: 0x0000BB10
			public override void WriteList(TClass inf, NetDataWriter w)
			{
				int len;
				List<TProperty> list = base.WriteListHelper(inf, w, out len);
				for (int i = 0; i < len; i++)
				{
					list[i].Serialize(w);
				}
			}

			// Token: 0x060002BA RID: 698 RVA: 0x0000D94C File Offset: 0x0000BB4C
			public override void ReadArray(TClass inf, NetDataReader r)
			{
				TProperty[] arr = base.ReadArrayHelper(inf, r);
				int len = arr.Length;
				for (int i = 0; i < len; i++)
				{
					arr[i] = this._constructor();
					arr[i].Deserialize(r);
				}
			}

			// Token: 0x060002BB RID: 699 RVA: 0x0000D9A0 File Offset: 0x0000BBA0
			public override void WriteArray(TClass inf, NetDataWriter w)
			{
				TProperty[] arr = base.WriteArrayHelper(inf, w);
				int len = arr.Length;
				for (int i = 0; i < len; i++)
				{
					arr[i].Serialize(w);
				}
			}

			// Token: 0x0400019C RID: 412
			private readonly Func<TProperty> _constructor;
		}

		// Token: 0x02000065 RID: 101
		private class IntSerializer<T> : NetSerializer.FastCallSpecific<T, int>
		{
			// Token: 0x060002BC RID: 700 RVA: 0x0000D9DE File Offset: 0x0000BBDE
			public override void Read(T inf, NetDataReader r)
			{
				this.Setter(inf, r.GetInt());
			}

			// Token: 0x060002BD RID: 701 RVA: 0x0000D9F4 File Offset: 0x0000BBF4
			public override void Write(T inf, NetDataWriter w)
			{
				w.Put(this.Getter(inf));
			}

			// Token: 0x060002BE RID: 702 RVA: 0x0000DA0A File Offset: 0x0000BC0A
			public override void ReadArray(T inf, NetDataReader r)
			{
				this.SetterArr(inf, r.GetIntArray());
			}

			// Token: 0x060002BF RID: 703 RVA: 0x0000DA20 File Offset: 0x0000BC20
			public override void WriteArray(T inf, NetDataWriter w)
			{
				w.PutArray(this.GetterArr(inf));
			}
		}

		// Token: 0x02000066 RID: 102
		private class UIntSerializer<T> : NetSerializer.FastCallSpecific<T, uint>
		{
			// Token: 0x060002C1 RID: 705 RVA: 0x0000DA3F File Offset: 0x0000BC3F
			public override void Read(T inf, NetDataReader r)
			{
				this.Setter(inf, r.GetUInt());
			}

			// Token: 0x060002C2 RID: 706 RVA: 0x0000DA55 File Offset: 0x0000BC55
			public override void Write(T inf, NetDataWriter w)
			{
				w.Put(this.Getter(inf));
			}

			// Token: 0x060002C3 RID: 707 RVA: 0x0000DA6B File Offset: 0x0000BC6B
			public override void ReadArray(T inf, NetDataReader r)
			{
				this.SetterArr(inf, r.GetUIntArray());
			}

			// Token: 0x060002C4 RID: 708 RVA: 0x0000DA81 File Offset: 0x0000BC81
			public override void WriteArray(T inf, NetDataWriter w)
			{
				w.PutArray(this.GetterArr(inf));
			}
		}

		// Token: 0x02000067 RID: 103
		private class ShortSerializer<T> : NetSerializer.FastCallSpecific<T, short>
		{
			// Token: 0x060002C6 RID: 710 RVA: 0x0000DAA0 File Offset: 0x0000BCA0
			public override void Read(T inf, NetDataReader r)
			{
				this.Setter(inf, r.GetShort());
			}

			// Token: 0x060002C7 RID: 711 RVA: 0x0000DAB6 File Offset: 0x0000BCB6
			public override void Write(T inf, NetDataWriter w)
			{
				w.Put(this.Getter(inf));
			}

			// Token: 0x060002C8 RID: 712 RVA: 0x0000DACC File Offset: 0x0000BCCC
			public override void ReadArray(T inf, NetDataReader r)
			{
				this.SetterArr(inf, r.GetShortArray());
			}

			// Token: 0x060002C9 RID: 713 RVA: 0x0000DAE2 File Offset: 0x0000BCE2
			public override void WriteArray(T inf, NetDataWriter w)
			{
				w.PutArray(this.GetterArr(inf));
			}
		}

		// Token: 0x02000068 RID: 104
		private class UShortSerializer<T> : NetSerializer.FastCallSpecific<T, ushort>
		{
			// Token: 0x060002CB RID: 715 RVA: 0x0000DB01 File Offset: 0x0000BD01
			public override void Read(T inf, NetDataReader r)
			{
				this.Setter(inf, r.GetUShort());
			}

			// Token: 0x060002CC RID: 716 RVA: 0x0000DB17 File Offset: 0x0000BD17
			public override void Write(T inf, NetDataWriter w)
			{
				w.Put(this.Getter(inf));
			}

			// Token: 0x060002CD RID: 717 RVA: 0x0000DB2D File Offset: 0x0000BD2D
			public override void ReadArray(T inf, NetDataReader r)
			{
				this.SetterArr(inf, r.GetUShortArray());
			}

			// Token: 0x060002CE RID: 718 RVA: 0x0000DB43 File Offset: 0x0000BD43
			public override void WriteArray(T inf, NetDataWriter w)
			{
				w.PutArray(this.GetterArr(inf));
			}
		}

		// Token: 0x02000069 RID: 105
		private class LongSerializer<T> : NetSerializer.FastCallSpecific<T, long>
		{
			// Token: 0x060002D0 RID: 720 RVA: 0x0000DB62 File Offset: 0x0000BD62
			public override void Read(T inf, NetDataReader r)
			{
				this.Setter(inf, r.GetLong());
			}

			// Token: 0x060002D1 RID: 721 RVA: 0x0000DB78 File Offset: 0x0000BD78
			public override void Write(T inf, NetDataWriter w)
			{
				w.Put(this.Getter(inf));
			}

			// Token: 0x060002D2 RID: 722 RVA: 0x0000DB8E File Offset: 0x0000BD8E
			public override void ReadArray(T inf, NetDataReader r)
			{
				this.SetterArr(inf, r.GetLongArray());
			}

			// Token: 0x060002D3 RID: 723 RVA: 0x0000DBA4 File Offset: 0x0000BDA4
			public override void WriteArray(T inf, NetDataWriter w)
			{
				w.PutArray(this.GetterArr(inf));
			}
		}

		// Token: 0x0200006A RID: 106
		private class ULongSerializer<T> : NetSerializer.FastCallSpecific<T, ulong>
		{
			// Token: 0x060002D5 RID: 725 RVA: 0x0000DBC3 File Offset: 0x0000BDC3
			public override void Read(T inf, NetDataReader r)
			{
				this.Setter(inf, r.GetULong());
			}

			// Token: 0x060002D6 RID: 726 RVA: 0x0000DBD9 File Offset: 0x0000BDD9
			public override void Write(T inf, NetDataWriter w)
			{
				w.Put(this.Getter(inf));
			}

			// Token: 0x060002D7 RID: 727 RVA: 0x0000DBEF File Offset: 0x0000BDEF
			public override void ReadArray(T inf, NetDataReader r)
			{
				this.SetterArr(inf, r.GetULongArray());
			}

			// Token: 0x060002D8 RID: 728 RVA: 0x0000DC05 File Offset: 0x0000BE05
			public override void WriteArray(T inf, NetDataWriter w)
			{
				w.PutArray(this.GetterArr(inf));
			}
		}

		// Token: 0x0200006B RID: 107
		private class ByteSerializer<T> : NetSerializer.FastCallSpecific<T, byte>
		{
			// Token: 0x060002DA RID: 730 RVA: 0x0000DC24 File Offset: 0x0000BE24
			public override void Read(T inf, NetDataReader r)
			{
				this.Setter(inf, r.GetByte());
			}

			// Token: 0x060002DB RID: 731 RVA: 0x0000DC3A File Offset: 0x0000BE3A
			public override void Write(T inf, NetDataWriter w)
			{
				w.Put(this.Getter(inf));
			}

			// Token: 0x060002DC RID: 732 RVA: 0x0000DC50 File Offset: 0x0000BE50
			public override void ReadArray(T inf, NetDataReader r)
			{
				this.SetterArr(inf, r.GetBytesWithLength());
			}

			// Token: 0x060002DD RID: 733 RVA: 0x0000DC66 File Offset: 0x0000BE66
			public override void WriteArray(T inf, NetDataWriter w)
			{
				w.PutBytesWithLength(this.GetterArr(inf));
			}
		}

		// Token: 0x0200006C RID: 108
		private class SByteSerializer<T> : NetSerializer.FastCallSpecific<T, sbyte>
		{
			// Token: 0x060002DF RID: 735 RVA: 0x0000DC85 File Offset: 0x0000BE85
			public override void Read(T inf, NetDataReader r)
			{
				this.Setter(inf, r.GetSByte());
			}

			// Token: 0x060002E0 RID: 736 RVA: 0x0000DC9B File Offset: 0x0000BE9B
			public override void Write(T inf, NetDataWriter w)
			{
				w.Put(this.Getter(inf));
			}

			// Token: 0x060002E1 RID: 737 RVA: 0x0000DCB1 File Offset: 0x0000BEB1
			public override void ReadArray(T inf, NetDataReader r)
			{
				this.SetterArr(inf, r.GetSBytesWithLength());
			}

			// Token: 0x060002E2 RID: 738 RVA: 0x0000DCC7 File Offset: 0x0000BEC7
			public override void WriteArray(T inf, NetDataWriter w)
			{
				w.PutSBytesWithLength(this.GetterArr(inf));
			}
		}

		// Token: 0x0200006D RID: 109
		private class FloatSerializer<T> : NetSerializer.FastCallSpecific<T, float>
		{
			// Token: 0x060002E4 RID: 740 RVA: 0x0000DCE6 File Offset: 0x0000BEE6
			public override void Read(T inf, NetDataReader r)
			{
				this.Setter(inf, r.GetFloat());
			}

			// Token: 0x060002E5 RID: 741 RVA: 0x0000DCFC File Offset: 0x0000BEFC
			public override void Write(T inf, NetDataWriter w)
			{
				w.Put(this.Getter(inf));
			}

			// Token: 0x060002E6 RID: 742 RVA: 0x0000DD12 File Offset: 0x0000BF12
			public override void ReadArray(T inf, NetDataReader r)
			{
				this.SetterArr(inf, r.GetFloatArray());
			}

			// Token: 0x060002E7 RID: 743 RVA: 0x0000DD28 File Offset: 0x0000BF28
			public override void WriteArray(T inf, NetDataWriter w)
			{
				w.PutArray(this.GetterArr(inf));
			}
		}

		// Token: 0x0200006E RID: 110
		private class DoubleSerializer<T> : NetSerializer.FastCallSpecific<T, double>
		{
			// Token: 0x060002E9 RID: 745 RVA: 0x0000DD47 File Offset: 0x0000BF47
			public override void Read(T inf, NetDataReader r)
			{
				this.Setter(inf, r.GetDouble());
			}

			// Token: 0x060002EA RID: 746 RVA: 0x0000DD5D File Offset: 0x0000BF5D
			public override void Write(T inf, NetDataWriter w)
			{
				w.Put(this.Getter(inf));
			}

			// Token: 0x060002EB RID: 747 RVA: 0x0000DD73 File Offset: 0x0000BF73
			public override void ReadArray(T inf, NetDataReader r)
			{
				this.SetterArr(inf, r.GetDoubleArray());
			}

			// Token: 0x060002EC RID: 748 RVA: 0x0000DD89 File Offset: 0x0000BF89
			public override void WriteArray(T inf, NetDataWriter w)
			{
				w.PutArray(this.GetterArr(inf));
			}
		}

		// Token: 0x0200006F RID: 111
		private class BoolSerializer<T> : NetSerializer.FastCallSpecific<T, bool>
		{
			// Token: 0x060002EE RID: 750 RVA: 0x0000DDA8 File Offset: 0x0000BFA8
			public override void Read(T inf, NetDataReader r)
			{
				this.Setter(inf, r.GetBool());
			}

			// Token: 0x060002EF RID: 751 RVA: 0x0000DDBE File Offset: 0x0000BFBE
			public override void Write(T inf, NetDataWriter w)
			{
				w.Put(this.Getter(inf));
			}

			// Token: 0x060002F0 RID: 752 RVA: 0x0000DDD4 File Offset: 0x0000BFD4
			public override void ReadArray(T inf, NetDataReader r)
			{
				this.SetterArr(inf, r.GetBoolArray());
			}

			// Token: 0x060002F1 RID: 753 RVA: 0x0000DDEA File Offset: 0x0000BFEA
			public override void WriteArray(T inf, NetDataWriter w)
			{
				w.PutArray(this.GetterArr(inf));
			}
		}

		// Token: 0x02000070 RID: 112
		private class CharSerializer<T> : NetSerializer.FastCallSpecificAuto<T, char>
		{
			// Token: 0x060002F3 RID: 755 RVA: 0x0000DE09 File Offset: 0x0000C009
			protected override void ElementWrite(NetDataWriter w, ref char prop)
			{
				w.Put(prop);
			}

			// Token: 0x060002F4 RID: 756 RVA: 0x0000DE15 File Offset: 0x0000C015
			protected override void ElementRead(NetDataReader r, out char prop)
			{
				prop = r.GetChar();
			}
		}

		// Token: 0x02000071 RID: 113
		private class IPEndPointSerializer<T> : NetSerializer.FastCallSpecificAuto<T, IPEndPoint>
		{
			// Token: 0x060002F6 RID: 758 RVA: 0x0000DE29 File Offset: 0x0000C029
			protected override void ElementWrite(NetDataWriter w, ref IPEndPoint prop)
			{
				w.Put(prop);
			}

			// Token: 0x060002F7 RID: 759 RVA: 0x0000DE35 File Offset: 0x0000C035
			protected override void ElementRead(NetDataReader r, out IPEndPoint prop)
			{
				prop = r.GetNetEndPoint();
			}
		}

		// Token: 0x02000072 RID: 114
		private class StringSerializer<T> : NetSerializer.FastCallSpecific<T, string>
		{
			// Token: 0x060002F9 RID: 761 RVA: 0x0000DE49 File Offset: 0x0000C049
			public StringSerializer(int maxLength)
			{
				this._maxLength = ((maxLength > 0) ? maxLength : 32767);
			}

			// Token: 0x060002FA RID: 762 RVA: 0x0000DE65 File Offset: 0x0000C065
			public override void Read(T inf, NetDataReader r)
			{
				this.Setter(inf, r.GetString(this._maxLength));
			}

			// Token: 0x060002FB RID: 763 RVA: 0x0000DE81 File Offset: 0x0000C081
			public override void Write(T inf, NetDataWriter w)
			{
				w.Put(this.Getter(inf), this._maxLength);
			}

			// Token: 0x060002FC RID: 764 RVA: 0x0000DE9D File Offset: 0x0000C09D
			public override void ReadArray(T inf, NetDataReader r)
			{
				this.SetterArr(inf, r.GetStringArray(this._maxLength));
			}

			// Token: 0x060002FD RID: 765 RVA: 0x0000DEB9 File Offset: 0x0000C0B9
			public override void WriteArray(T inf, NetDataWriter w)
			{
				w.PutArray(this.GetterArr(inf), this._maxLength);
			}

			// Token: 0x0400019D RID: 413
			private readonly int _maxLength;
		}

		// Token: 0x02000073 RID: 115
		private class EnumByteSerializer<T> : NetSerializer.FastCall<T>
		{
			// Token: 0x060002FE RID: 766 RVA: 0x0000DED5 File Offset: 0x0000C0D5
			public EnumByteSerializer(PropertyInfo property, Type propertyType)
			{
				this.Property = property;
				this.PropertyType = propertyType;
			}

			// Token: 0x060002FF RID: 767 RVA: 0x0000DEED File Offset: 0x0000C0ED
			public override void Read(T inf, NetDataReader r)
			{
				this.Property.SetValue(inf, Enum.ToObject(this.PropertyType, r.GetByte()), null);
			}

			// Token: 0x06000300 RID: 768 RVA: 0x0000DF14 File Offset: 0x0000C114
			public override void Write(T inf, NetDataWriter w)
			{
				w.Put((byte)this.Property.GetValue(inf, null));
			}

			// Token: 0x06000301 RID: 769 RVA: 0x0000DF35 File Offset: 0x0000C135
			public override void ReadArray(T inf, NetDataReader r)
			{
				throw new InvalidTypeException("Unsupported type: Enum[]");
			}

			// Token: 0x06000302 RID: 770 RVA: 0x0000DF42 File Offset: 0x0000C142
			public override void WriteArray(T inf, NetDataWriter w)
			{
				throw new InvalidTypeException("Unsupported type: Enum[]");
			}

			// Token: 0x06000303 RID: 771 RVA: 0x0000DF4F File Offset: 0x0000C14F
			public override void ReadList(T inf, NetDataReader r)
			{
				throw new InvalidTypeException("Unsupported type: List<Enum>");
			}

			// Token: 0x06000304 RID: 772 RVA: 0x0000DF5C File Offset: 0x0000C15C
			public override void WriteList(T inf, NetDataWriter w)
			{
				throw new InvalidTypeException("Unsupported type: List<Enum>");
			}

			// Token: 0x0400019E RID: 414
			protected readonly PropertyInfo Property;

			// Token: 0x0400019F RID: 415
			protected readonly Type PropertyType;
		}

		// Token: 0x02000074 RID: 116
		private class EnumIntSerializer<T> : NetSerializer.EnumByteSerializer<T>
		{
			// Token: 0x06000305 RID: 773 RVA: 0x0000DF69 File Offset: 0x0000C169
			public EnumIntSerializer(PropertyInfo property, Type propertyType) : base(property, propertyType)
			{
			}

			// Token: 0x06000306 RID: 774 RVA: 0x0000DF75 File Offset: 0x0000C175
			public override void Read(T inf, NetDataReader r)
			{
				this.Property.SetValue(inf, Enum.ToObject(this.PropertyType, r.GetInt()), null);
			}

			// Token: 0x06000307 RID: 775 RVA: 0x0000DF9C File Offset: 0x0000C19C
			public override void Write(T inf, NetDataWriter w)
			{
				w.Put((int)this.Property.GetValue(inf, null));
			}
		}

		// Token: 0x02000075 RID: 117
		private sealed class ClassInfo<T>
		{
			// Token: 0x06000308 RID: 776 RVA: 0x0000DFBD File Offset: 0x0000C1BD
			public ClassInfo(List<NetSerializer.FastCall<T>> serializers)
			{
				this._membersCount = serializers.Count;
				this._serializers = serializers.ToArray();
			}

			// Token: 0x06000309 RID: 777 RVA: 0x0000DFE0 File Offset: 0x0000C1E0
			public void Write(T obj, NetDataWriter writer)
			{
				for (int i = 0; i < this._membersCount; i++)
				{
					NetSerializer.FastCall<T> s = this._serializers[i];
					bool flag = s.Type == NetSerializer.CallType.Basic;
					if (flag)
					{
						s.Write(obj, writer);
					}
					else
					{
						bool flag2 = s.Type == NetSerializer.CallType.Array;
						if (flag2)
						{
							s.WriteArray(obj, writer);
						}
						else
						{
							s.WriteList(obj, writer);
						}
					}
				}
			}

			// Token: 0x0600030A RID: 778 RVA: 0x0000E04C File Offset: 0x0000C24C
			public void Read(T obj, NetDataReader reader)
			{
				for (int i = 0; i < this._membersCount; i++)
				{
					NetSerializer.FastCall<T> s = this._serializers[i];
					bool flag = s.Type == NetSerializer.CallType.Basic;
					if (flag)
					{
						s.Read(obj, reader);
					}
					else
					{
						bool flag2 = s.Type == NetSerializer.CallType.Array;
						if (flag2)
						{
							s.ReadArray(obj, reader);
						}
						else
						{
							s.ReadList(obj, reader);
						}
					}
				}
			}

			// Token: 0x040001A0 RID: 416
			public static NetSerializer.ClassInfo<T> Instance;

			// Token: 0x040001A1 RID: 417
			private readonly NetSerializer.FastCall<T>[] _serializers;

			// Token: 0x040001A2 RID: 418
			private readonly int _membersCount;
		}

		// Token: 0x02000076 RID: 118
		private abstract class CustomType
		{
			// Token: 0x0600030B RID: 779
			public abstract NetSerializer.FastCall<T> Get<T>();
		}

		// Token: 0x02000077 RID: 119
		private sealed class CustomTypeStruct<TProperty> : NetSerializer.CustomType where TProperty : struct, INetSerializable
		{
			// Token: 0x0600030D RID: 781 RVA: 0x0000E0C0 File Offset: 0x0000C2C0
			public override NetSerializer.FastCall<T> Get<T>()
			{
				return new NetSerializer.FastCallStruct<T, TProperty>();
			}
		}

		// Token: 0x02000078 RID: 120
		private sealed class CustomTypeClass<TProperty> : NetSerializer.CustomType where TProperty : class, INetSerializable
		{
			// Token: 0x0600030F RID: 783 RVA: 0x0000E0E0 File Offset: 0x0000C2E0
			public CustomTypeClass(Func<TProperty> constructor)
			{
				this._constructor = constructor;
			}

			// Token: 0x06000310 RID: 784 RVA: 0x0000E0F4 File Offset: 0x0000C2F4
			public override NetSerializer.FastCall<T> Get<T>()
			{
				return new NetSerializer.FastCallClass<T, TProperty>(this._constructor);
			}

			// Token: 0x040001A3 RID: 419
			private readonly Func<TProperty> _constructor;
		}

		// Token: 0x02000079 RID: 121
		private sealed class CustomTypeStatic<TProperty> : NetSerializer.CustomType
		{
			// Token: 0x06000311 RID: 785 RVA: 0x0000E111 File Offset: 0x0000C311
			public CustomTypeStatic(Action<NetDataWriter, TProperty> writer, Func<NetDataReader, TProperty> reader)
			{
				this._writer = writer;
				this._reader = reader;
			}

			// Token: 0x06000312 RID: 786 RVA: 0x0000E12C File Offset: 0x0000C32C
			public override NetSerializer.FastCall<T> Get<T>()
			{
				return new NetSerializer.FastCallStatic<T, TProperty>(this._writer, this._reader);
			}

			// Token: 0x040001A4 RID: 420
			private readonly Action<NetDataWriter, TProperty> _writer;

			// Token: 0x040001A5 RID: 421
			private readonly Func<NetDataReader, TProperty> _reader;
		}
	}
}
