using System;
using System.Collections.Generic;
using System.Net;
using System.Reflection;

namespace FlyingWormConsole3.LiteNetLib.Utils
{
	// Token: 0x02000053 RID: 83
	public class NetSerializer
	{
		// Token: 0x060002BF RID: 703 RVA: 0x0000D6E3 File Offset: 0x0000B8E3
		public void RegisterNestedType<T>() where T : struct, INetSerializable
		{
			this._registeredTypes.Add(typeof(T), new NetSerializer.CustomTypeStruct<T>());
		}

		// Token: 0x060002C0 RID: 704 RVA: 0x0000D6FF File Offset: 0x0000B8FF
		public void RegisterNestedType<T>(Func<T> constructor) where T : class, INetSerializable
		{
			this._registeredTypes.Add(typeof(T), new NetSerializer.CustomTypeClass<T>(constructor));
		}

		// Token: 0x060002C1 RID: 705 RVA: 0x0000D71C File Offset: 0x0000B91C
		public void RegisterNestedType<T>(Action<NetDataWriter, T> writer, Func<NetDataReader, T> reader)
		{
			this._registeredTypes.Add(typeof(T), new NetSerializer.CustomTypeStatic<T>(writer, reader));
		}

		// Token: 0x060002C2 RID: 706 RVA: 0x0000D73A File Offset: 0x0000B93A
		public NetSerializer()
			: this(0)
		{
		}

		// Token: 0x060002C3 RID: 707 RVA: 0x0000D743 File Offset: 0x0000B943
		public NetSerializer(int maxStringLength)
		{
			this._maxStringLength = maxStringLength;
		}

		// Token: 0x060002C4 RID: 708 RVA: 0x0000D760 File Offset: 0x0000B960
		private NetSerializer.ClassInfo<T> RegisterInternal<T>()
		{
			if (NetSerializer.ClassInfo<T>.Instance != null)
			{
				return NetSerializer.ClassInfo<T>.Instance;
			}
			PropertyInfo[] properties = typeof(T).GetProperties(BindingFlags.Instance | BindingFlags.Public | BindingFlags.GetProperty | BindingFlags.SetProperty);
			List<NetSerializer.FastCall<T>> list = new List<NetSerializer.FastCall<T>>();
			foreach (PropertyInfo propertyInfo in properties)
			{
				Type propertyType = propertyInfo.PropertyType;
				Type type = (propertyType.IsArray ? propertyType.GetElementType() : propertyType);
				NetSerializer.CallType callType = (propertyType.IsArray ? NetSerializer.CallType.Array : NetSerializer.CallType.Basic);
				if (propertyType.IsGenericType && propertyType.GetGenericTypeDefinition() == typeof(List<>))
				{
					type = propertyType.GetGenericArguments()[0];
					callType = NetSerializer.CallType.List;
				}
				MethodInfo getMethod = propertyInfo.GetGetMethod();
				MethodInfo setMethod = propertyInfo.GetSetMethod();
				if (!(getMethod == null) && !(setMethod == null))
				{
					NetSerializer.FastCall<T> fastCall = null;
					if (propertyType.IsEnum)
					{
						Type underlyingType = Enum.GetUnderlyingType(propertyType);
						if (underlyingType == typeof(byte))
						{
							fastCall = new NetSerializer.EnumByteSerializer<T>(propertyInfo, propertyType);
						}
						else
						{
							if (!(underlyingType == typeof(int)))
							{
								throw new InvalidTypeException("Not supported enum underlying type: " + underlyingType.Name);
							}
							fastCall = new NetSerializer.EnumIntSerializer<T>(propertyInfo, propertyType);
						}
					}
					else if (type == typeof(string))
					{
						fastCall = new NetSerializer.StringSerializer<T>(this._maxStringLength);
					}
					else if (type == typeof(bool))
					{
						fastCall = new NetSerializer.BoolSerializer<T>();
					}
					else if (type == typeof(byte))
					{
						fastCall = new NetSerializer.ByteSerializer<T>();
					}
					else if (type == typeof(sbyte))
					{
						fastCall = new NetSerializer.SByteSerializer<T>();
					}
					else if (type == typeof(short))
					{
						fastCall = new NetSerializer.ShortSerializer<T>();
					}
					else if (type == typeof(ushort))
					{
						fastCall = new NetSerializer.UShortSerializer<T>();
					}
					else if (type == typeof(int))
					{
						fastCall = new NetSerializer.IntSerializer<T>();
					}
					else if (type == typeof(uint))
					{
						fastCall = new NetSerializer.UIntSerializer<T>();
					}
					else if (type == typeof(long))
					{
						fastCall = new NetSerializer.LongSerializer<T>();
					}
					else if (type == typeof(ulong))
					{
						fastCall = new NetSerializer.ULongSerializer<T>();
					}
					else if (type == typeof(float))
					{
						fastCall = new NetSerializer.FloatSerializer<T>();
					}
					else if (type == typeof(double))
					{
						fastCall = new NetSerializer.DoubleSerializer<T>();
					}
					else if (type == typeof(char))
					{
						fastCall = new NetSerializer.CharSerializer<T>();
					}
					else if (type == typeof(IPEndPoint))
					{
						fastCall = new NetSerializer.IPEndPointSerializer<T>();
					}
					else
					{
						NetSerializer.CustomType customType;
						this._registeredTypes.TryGetValue(type, out customType);
						if (customType != null)
						{
							fastCall = customType.Get<T>();
						}
					}
					if (fastCall == null)
					{
						throw new InvalidTypeException("Unknown property type: " + propertyType.FullName);
					}
					fastCall.Init(getMethod, setMethod, callType);
					list.Add(fastCall);
				}
			}
			NetSerializer.ClassInfo<T>.Instance = new NetSerializer.ClassInfo<T>(list);
			return NetSerializer.ClassInfo<T>.Instance;
		}

		// Token: 0x060002C5 RID: 709 RVA: 0x0000DAAE File Offset: 0x0000BCAE
		public void Register<T>()
		{
			this.RegisterInternal<T>();
		}

		// Token: 0x060002C6 RID: 710 RVA: 0x0000DAB8 File Offset: 0x0000BCB8
		public T Deserialize<T>(NetDataReader reader) where T : class, new()
		{
			NetSerializer.ClassInfo<T> classInfo = this.RegisterInternal<T>();
			T t = new T();
			try
			{
				classInfo.Read(t, reader);
			}
			catch
			{
				return default(T);
			}
			return t;
		}

		// Token: 0x060002C7 RID: 711 RVA: 0x0000DAFC File Offset: 0x0000BCFC
		public bool Deserialize<T>(NetDataReader reader, T target) where T : class, new()
		{
			NetSerializer.ClassInfo<T> classInfo = this.RegisterInternal<T>();
			try
			{
				classInfo.Read(target, reader);
			}
			catch
			{
				return false;
			}
			return true;
		}

		// Token: 0x060002C8 RID: 712 RVA: 0x0000DB34 File Offset: 0x0000BD34
		public void Serialize<T>(NetDataWriter writer, T obj) where T : class, new()
		{
			this.RegisterInternal<T>().Write(obj, writer);
		}

		// Token: 0x060002C9 RID: 713 RVA: 0x0000DB43 File Offset: 0x0000BD43
		public byte[] Serialize<T>(T obj) where T : class, new()
		{
			if (this._writer == null)
			{
				this._writer = new NetDataWriter();
			}
			this._writer.Reset();
			this.Serialize<T>(this._writer, obj);
			return this._writer.CopyData();
		}

		// Token: 0x0400024E RID: 590
		private NetDataWriter _writer;

		// Token: 0x0400024F RID: 591
		private readonly int _maxStringLength;

		// Token: 0x04000250 RID: 592
		private readonly Dictionary<Type, NetSerializer.CustomType> _registeredTypes = new Dictionary<Type, NetSerializer.CustomType>();

		// Token: 0x0200008A RID: 138
		private enum CallType
		{
			// Token: 0x040002E5 RID: 741
			Basic,
			// Token: 0x040002E6 RID: 742
			Array,
			// Token: 0x040002E7 RID: 743
			List
		}

		// Token: 0x0200008B RID: 139
		private abstract class FastCall<T>
		{
			// Token: 0x060003B4 RID: 948 RVA: 0x0000F72B File Offset: 0x0000D92B
			public virtual void Init(MethodInfo getMethod, MethodInfo setMethod, NetSerializer.CallType type)
			{
				this.Type = type;
			}

			// Token: 0x060003B5 RID: 949
			public abstract void Read(T inf, NetDataReader r);

			// Token: 0x060003B6 RID: 950
			public abstract void Write(T inf, NetDataWriter w);

			// Token: 0x060003B7 RID: 951
			public abstract void ReadArray(T inf, NetDataReader r);

			// Token: 0x060003B8 RID: 952
			public abstract void WriteArray(T inf, NetDataWriter w);

			// Token: 0x060003B9 RID: 953
			public abstract void ReadList(T inf, NetDataReader r);

			// Token: 0x060003BA RID: 954
			public abstract void WriteList(T inf, NetDataWriter w);

			// Token: 0x040002E8 RID: 744
			public NetSerializer.CallType Type;
		}

		// Token: 0x0200008C RID: 140
		private abstract class FastCallSpecific<TClass, TProperty> : NetSerializer.FastCall<TClass>
		{
			// Token: 0x060003BC RID: 956 RVA: 0x0000F73C File Offset: 0x0000D93C
			public override void ReadArray(TClass inf, NetDataReader r)
			{
				string text = "Unsupported type: ";
				Type typeFromHandle = typeof(TProperty);
				throw new InvalidTypeException(text + ((typeFromHandle != null) ? typeFromHandle.ToString() : null) + "[]");
			}

			// Token: 0x060003BD RID: 957 RVA: 0x0000F768 File Offset: 0x0000D968
			public override void WriteArray(TClass inf, NetDataWriter w)
			{
				string text = "Unsupported type: ";
				Type typeFromHandle = typeof(TProperty);
				throw new InvalidTypeException(text + ((typeFromHandle != null) ? typeFromHandle.ToString() : null) + "[]");
			}

			// Token: 0x060003BE RID: 958 RVA: 0x0000F794 File Offset: 0x0000D994
			public override void ReadList(TClass inf, NetDataReader r)
			{
				string text = "Unsupported type: List<";
				Type typeFromHandle = typeof(TProperty);
				throw new InvalidTypeException(text + ((typeFromHandle != null) ? typeFromHandle.ToString() : null) + ">");
			}

			// Token: 0x060003BF RID: 959 RVA: 0x0000F7C0 File Offset: 0x0000D9C0
			public override void WriteList(TClass inf, NetDataWriter w)
			{
				string text = "Unsupported type: List<";
				Type typeFromHandle = typeof(TProperty);
				throw new InvalidTypeException(text + ((typeFromHandle != null) ? typeFromHandle.ToString() : null) + ">");
			}

			// Token: 0x060003C0 RID: 960 RVA: 0x0000F7EC File Offset: 0x0000D9EC
			protected TProperty[] ReadArrayHelper(TClass inf, NetDataReader r)
			{
				ushort @ushort = r.GetUShort();
				TProperty[] array = this.GetterArr(inf);
				array = ((array == null || array.Length != (int)@ushort) ? new TProperty[(int)@ushort] : array);
				this.SetterArr(inf, array);
				return array;
			}

			// Token: 0x060003C1 RID: 961 RVA: 0x0000F830 File Offset: 0x0000DA30
			protected TProperty[] WriteArrayHelper(TClass inf, NetDataWriter w)
			{
				TProperty[] array = this.GetterArr(inf);
				w.Put((ushort)array.Length);
				return array;
			}

			// Token: 0x060003C2 RID: 962 RVA: 0x0000F858 File Offset: 0x0000DA58
			protected List<TProperty> ReadListHelper(TClass inf, NetDataReader r, out int len)
			{
				len = (int)r.GetUShort();
				List<TProperty> list = this.GetterList(inf);
				if (list == null)
				{
					list = new List<TProperty>(len);
					this.SetterList(inf, list);
				}
				return list;
			}

			// Token: 0x060003C3 RID: 963 RVA: 0x0000F894 File Offset: 0x0000DA94
			protected List<TProperty> WriteListHelper(TClass inf, NetDataWriter w, out int len)
			{
				List<TProperty> list = this.GetterList(inf);
				if (list == null)
				{
					len = 0;
					w.Put(0);
					return null;
				}
				len = list.Count;
				w.Put((ushort)len);
				return list;
			}

			// Token: 0x060003C4 RID: 964 RVA: 0x0000F8D0 File Offset: 0x0000DAD0
			public override void Init(MethodInfo getMethod, MethodInfo setMethod, NetSerializer.CallType type)
			{
				base.Init(getMethod, setMethod, type);
				if (type == NetSerializer.CallType.Array)
				{
					this.GetterArr = (Func<TClass, TProperty[]>)Delegate.CreateDelegate(typeof(Func<TClass, TProperty[]>), getMethod);
					this.SetterArr = (Action<TClass, TProperty[]>)Delegate.CreateDelegate(typeof(Action<TClass, TProperty[]>), setMethod);
					return;
				}
				if (type != NetSerializer.CallType.List)
				{
					this.Getter = (Func<TClass, TProperty>)Delegate.CreateDelegate(typeof(Func<TClass, TProperty>), getMethod);
					this.Setter = (Action<TClass, TProperty>)Delegate.CreateDelegate(typeof(Action<TClass, TProperty>), setMethod);
					return;
				}
				this.GetterList = (Func<TClass, List<TProperty>>)Delegate.CreateDelegate(typeof(Func<TClass, List<TProperty>>), getMethod);
				this.SetterList = (Action<TClass, List<TProperty>>)Delegate.CreateDelegate(typeof(Action<TClass, List<TProperty>>), setMethod);
			}

			// Token: 0x040002E9 RID: 745
			protected Func<TClass, TProperty> Getter;

			// Token: 0x040002EA RID: 746
			protected Action<TClass, TProperty> Setter;

			// Token: 0x040002EB RID: 747
			protected Func<TClass, TProperty[]> GetterArr;

			// Token: 0x040002EC RID: 748
			protected Action<TClass, TProperty[]> SetterArr;

			// Token: 0x040002ED RID: 749
			protected Func<TClass, List<TProperty>> GetterList;

			// Token: 0x040002EE RID: 750
			protected Action<TClass, List<TProperty>> SetterList;
		}

		// Token: 0x0200008D RID: 141
		private abstract class FastCallSpecificAuto<TClass, TProperty> : NetSerializer.FastCallSpecific<TClass, TProperty>
		{
			// Token: 0x060003C6 RID: 966
			protected abstract void ElementRead(NetDataReader r, out TProperty prop);

			// Token: 0x060003C7 RID: 967
			protected abstract void ElementWrite(NetDataWriter w, ref TProperty prop);

			// Token: 0x060003C8 RID: 968 RVA: 0x0000F99C File Offset: 0x0000DB9C
			public override void Read(TClass inf, NetDataReader r)
			{
				TProperty tproperty;
				this.ElementRead(r, out tproperty);
				this.Setter(inf, tproperty);
			}

			// Token: 0x060003C9 RID: 969 RVA: 0x0000F9C0 File Offset: 0x0000DBC0
			public override void Write(TClass inf, NetDataWriter w)
			{
				TProperty tproperty = this.Getter(inf);
				this.ElementWrite(w, ref tproperty);
			}

			// Token: 0x060003CA RID: 970 RVA: 0x0000F9E4 File Offset: 0x0000DBE4
			public override void ReadArray(TClass inf, NetDataReader r)
			{
				TProperty[] array = base.ReadArrayHelper(inf, r);
				for (int i = 0; i < array.Length; i++)
				{
					this.ElementRead(r, out array[i]);
				}
			}

			// Token: 0x060003CB RID: 971 RVA: 0x0000FA18 File Offset: 0x0000DC18
			public override void WriteArray(TClass inf, NetDataWriter w)
			{
				TProperty[] array = base.WriteArrayHelper(inf, w);
				for (int i = 0; i < array.Length; i++)
				{
					this.ElementWrite(w, ref array[i]);
				}
			}
		}

		// Token: 0x0200008E RID: 142
		private sealed class FastCallStatic<TClass, TProperty> : NetSerializer.FastCallSpecific<TClass, TProperty>
		{
			// Token: 0x060003CD RID: 973 RVA: 0x0000FA52 File Offset: 0x0000DC52
			public FastCallStatic(Action<NetDataWriter, TProperty> write, Func<NetDataReader, TProperty> read)
			{
				this._writer = write;
				this._reader = read;
			}

			// Token: 0x060003CE RID: 974 RVA: 0x0000FA68 File Offset: 0x0000DC68
			public override void Read(TClass inf, NetDataReader r)
			{
				this.Setter(inf, this._reader(r));
			}

			// Token: 0x060003CF RID: 975 RVA: 0x0000FA82 File Offset: 0x0000DC82
			public override void Write(TClass inf, NetDataWriter w)
			{
				this._writer(w, this.Getter(inf));
			}

			// Token: 0x060003D0 RID: 976 RVA: 0x0000FA9C File Offset: 0x0000DC9C
			public override void ReadList(TClass inf, NetDataReader r)
			{
				int num;
				List<TProperty> list = base.ReadListHelper(inf, r, out num);
				int count = list.Count;
				for (int i = 0; i < num; i++)
				{
					if (i < count)
					{
						list[i] = this._reader(r);
					}
					else
					{
						list.Add(this._reader(r));
					}
				}
				if (num < count)
				{
					list.RemoveRange(num, count - num);
				}
			}

			// Token: 0x060003D1 RID: 977 RVA: 0x0000FB00 File Offset: 0x0000DD00
			public override void WriteList(TClass inf, NetDataWriter w)
			{
				int num;
				List<TProperty> list = base.WriteListHelper(inf, w, out num);
				for (int i = 0; i < num; i++)
				{
					this._writer(w, list[i]);
				}
			}

			// Token: 0x060003D2 RID: 978 RVA: 0x0000FB38 File Offset: 0x0000DD38
			public override void ReadArray(TClass inf, NetDataReader r)
			{
				TProperty[] array = base.ReadArrayHelper(inf, r);
				int num = array.Length;
				for (int i = 0; i < num; i++)
				{
					array[i] = this._reader(r);
				}
			}

			// Token: 0x060003D3 RID: 979 RVA: 0x0000FB74 File Offset: 0x0000DD74
			public override void WriteArray(TClass inf, NetDataWriter w)
			{
				TProperty[] array = base.WriteArrayHelper(inf, w);
				int num = array.Length;
				for (int i = 0; i < num; i++)
				{
					this._writer(w, array[i]);
				}
			}

			// Token: 0x040002EF RID: 751
			private readonly Action<NetDataWriter, TProperty> _writer;

			// Token: 0x040002F0 RID: 752
			private readonly Func<NetDataReader, TProperty> _reader;
		}

		// Token: 0x0200008F RID: 143
		private sealed class FastCallStruct<TClass, TProperty> : NetSerializer.FastCallSpecific<TClass, TProperty> where TProperty : struct, INetSerializable
		{
			// Token: 0x060003D4 RID: 980 RVA: 0x0000FBAD File Offset: 0x0000DDAD
			public override void Read(TClass inf, NetDataReader r)
			{
				this._p.Deserialize(r);
				this.Setter(inf, this._p);
			}

			// Token: 0x060003D5 RID: 981 RVA: 0x0000FBD3 File Offset: 0x0000DDD3
			public override void Write(TClass inf, NetDataWriter w)
			{
				this._p = this.Getter(inf);
				this._p.Serialize(w);
			}

			// Token: 0x060003D6 RID: 982 RVA: 0x0000FBFC File Offset: 0x0000DDFC
			public override void ReadList(TClass inf, NetDataReader r)
			{
				int num;
				List<TProperty> list = base.ReadListHelper(inf, r, out num);
				int count = list.Count;
				for (int i = 0; i < num; i++)
				{
					TProperty tproperty = default(TProperty);
					tproperty.Deserialize(r);
					if (i < count)
					{
						list[i] = tproperty;
					}
					else
					{
						list.Add(tproperty);
					}
				}
				if (num < count)
				{
					list.RemoveRange(num, count - num);
				}
			}

			// Token: 0x060003D7 RID: 983 RVA: 0x0000FC64 File Offset: 0x0000DE64
			public override void WriteList(TClass inf, NetDataWriter w)
			{
				int num;
				List<TProperty> list = base.WriteListHelper(inf, w, out num);
				for (int i = 0; i < num; i++)
				{
					TProperty tproperty = list[i];
					tproperty.Serialize(w);
				}
			}

			// Token: 0x060003D8 RID: 984 RVA: 0x0000FCA0 File Offset: 0x0000DEA0
			public override void ReadArray(TClass inf, NetDataReader r)
			{
				TProperty[] array = base.ReadArrayHelper(inf, r);
				int num = array.Length;
				for (int i = 0; i < num; i++)
				{
					array[i].Deserialize(r);
				}
			}

			// Token: 0x060003D9 RID: 985 RVA: 0x0000FCDC File Offset: 0x0000DEDC
			public override void WriteArray(TClass inf, NetDataWriter w)
			{
				TProperty[] array = base.WriteArrayHelper(inf, w);
				int num = array.Length;
				for (int i = 0; i < num; i++)
				{
					array[i].Serialize(w);
				}
			}

			// Token: 0x040002F1 RID: 753
			private TProperty _p;
		}

		// Token: 0x02000090 RID: 144
		private sealed class FastCallClass<TClass, TProperty> : NetSerializer.FastCallSpecific<TClass, TProperty> where TProperty : class, INetSerializable
		{
			// Token: 0x060003DB RID: 987 RVA: 0x0000FD1F File Offset: 0x0000DF1F
			public FastCallClass(Func<TProperty> constructor)
			{
				this._constructor = constructor;
			}

			// Token: 0x060003DC RID: 988 RVA: 0x0000FD30 File Offset: 0x0000DF30
			public override void Read(TClass inf, NetDataReader r)
			{
				TProperty tproperty = this._constructor();
				tproperty.Deserialize(r);
				this.Setter(inf, tproperty);
			}

			// Token: 0x060003DD RID: 989 RVA: 0x0000FD64 File Offset: 0x0000DF64
			public override void Write(TClass inf, NetDataWriter w)
			{
				TProperty tproperty = this.Getter(inf);
				if (tproperty != null)
				{
					tproperty.Serialize(w);
				}
			}

			// Token: 0x060003DE RID: 990 RVA: 0x0000FD94 File Offset: 0x0000DF94
			public override void ReadList(TClass inf, NetDataReader r)
			{
				int num;
				List<TProperty> list = base.ReadListHelper(inf, r, out num);
				int count = list.Count;
				for (int i = 0; i < num; i++)
				{
					if (i < count)
					{
						list[i].Deserialize(r);
					}
					else
					{
						TProperty tproperty = this._constructor();
						tproperty.Deserialize(r);
						list.Add(tproperty);
					}
				}
				if (num < count)
				{
					list.RemoveRange(num, count - num);
				}
			}

			// Token: 0x060003DF RID: 991 RVA: 0x0000FE08 File Offset: 0x0000E008
			public override void WriteList(TClass inf, NetDataWriter w)
			{
				int num;
				List<TProperty> list = base.WriteListHelper(inf, w, out num);
				for (int i = 0; i < num; i++)
				{
					list[i].Serialize(w);
				}
			}

			// Token: 0x060003E0 RID: 992 RVA: 0x0000FE40 File Offset: 0x0000E040
			public override void ReadArray(TClass inf, NetDataReader r)
			{
				TProperty[] array = base.ReadArrayHelper(inf, r);
				int num = array.Length;
				for (int i = 0; i < num; i++)
				{
					array[i] = this._constructor();
					array[i].Deserialize(r);
				}
			}

			// Token: 0x060003E1 RID: 993 RVA: 0x0000FE8C File Offset: 0x0000E08C
			public override void WriteArray(TClass inf, NetDataWriter w)
			{
				TProperty[] array = base.WriteArrayHelper(inf, w);
				int num = array.Length;
				for (int i = 0; i < num; i++)
				{
					array[i].Serialize(w);
				}
			}

			// Token: 0x040002F2 RID: 754
			private readonly Func<TProperty> _constructor;
		}

		// Token: 0x02000091 RID: 145
		private class IntSerializer<T> : NetSerializer.FastCallSpecific<T, int>
		{
			// Token: 0x060003E2 RID: 994 RVA: 0x0000FEC4 File Offset: 0x0000E0C4
			public override void Read(T inf, NetDataReader r)
			{
				this.Setter(inf, r.GetInt());
			}

			// Token: 0x060003E3 RID: 995 RVA: 0x0000FED8 File Offset: 0x0000E0D8
			public override void Write(T inf, NetDataWriter w)
			{
				w.Put(this.Getter(inf));
			}

			// Token: 0x060003E4 RID: 996 RVA: 0x0000FEEC File Offset: 0x0000E0EC
			public override void ReadArray(T inf, NetDataReader r)
			{
				this.SetterArr(inf, r.GetIntArray());
			}

			// Token: 0x060003E5 RID: 997 RVA: 0x0000FF00 File Offset: 0x0000E100
			public override void WriteArray(T inf, NetDataWriter w)
			{
				w.PutArray(this.GetterArr(inf));
			}
		}

		// Token: 0x02000092 RID: 146
		private class UIntSerializer<T> : NetSerializer.FastCallSpecific<T, uint>
		{
			// Token: 0x060003E7 RID: 999 RVA: 0x0000FF1C File Offset: 0x0000E11C
			public override void Read(T inf, NetDataReader r)
			{
				this.Setter(inf, r.GetUInt());
			}

			// Token: 0x060003E8 RID: 1000 RVA: 0x0000FF30 File Offset: 0x0000E130
			public override void Write(T inf, NetDataWriter w)
			{
				w.Put(this.Getter(inf));
			}

			// Token: 0x060003E9 RID: 1001 RVA: 0x0000FF44 File Offset: 0x0000E144
			public override void ReadArray(T inf, NetDataReader r)
			{
				this.SetterArr(inf, r.GetUIntArray());
			}

			// Token: 0x060003EA RID: 1002 RVA: 0x0000FF58 File Offset: 0x0000E158
			public override void WriteArray(T inf, NetDataWriter w)
			{
				w.PutArray(this.GetterArr(inf));
			}
		}

		// Token: 0x02000093 RID: 147
		private class ShortSerializer<T> : NetSerializer.FastCallSpecific<T, short>
		{
			// Token: 0x060003EC RID: 1004 RVA: 0x0000FF74 File Offset: 0x0000E174
			public override void Read(T inf, NetDataReader r)
			{
				this.Setter(inf, r.GetShort());
			}

			// Token: 0x060003ED RID: 1005 RVA: 0x0000FF88 File Offset: 0x0000E188
			public override void Write(T inf, NetDataWriter w)
			{
				w.Put(this.Getter(inf));
			}

			// Token: 0x060003EE RID: 1006 RVA: 0x0000FF9C File Offset: 0x0000E19C
			public override void ReadArray(T inf, NetDataReader r)
			{
				this.SetterArr(inf, r.GetShortArray());
			}

			// Token: 0x060003EF RID: 1007 RVA: 0x0000FFB0 File Offset: 0x0000E1B0
			public override void WriteArray(T inf, NetDataWriter w)
			{
				w.PutArray(this.GetterArr(inf));
			}
		}

		// Token: 0x02000094 RID: 148
		private class UShortSerializer<T> : NetSerializer.FastCallSpecific<T, ushort>
		{
			// Token: 0x060003F1 RID: 1009 RVA: 0x0000FFCC File Offset: 0x0000E1CC
			public override void Read(T inf, NetDataReader r)
			{
				this.Setter(inf, r.GetUShort());
			}

			// Token: 0x060003F2 RID: 1010 RVA: 0x0000FFE0 File Offset: 0x0000E1E0
			public override void Write(T inf, NetDataWriter w)
			{
				w.Put(this.Getter(inf));
			}

			// Token: 0x060003F3 RID: 1011 RVA: 0x0000FFF4 File Offset: 0x0000E1F4
			public override void ReadArray(T inf, NetDataReader r)
			{
				this.SetterArr(inf, r.GetUShortArray());
			}

			// Token: 0x060003F4 RID: 1012 RVA: 0x00010008 File Offset: 0x0000E208
			public override void WriteArray(T inf, NetDataWriter w)
			{
				w.PutArray(this.GetterArr(inf));
			}
		}

		// Token: 0x02000095 RID: 149
		private class LongSerializer<T> : NetSerializer.FastCallSpecific<T, long>
		{
			// Token: 0x060003F6 RID: 1014 RVA: 0x00010024 File Offset: 0x0000E224
			public override void Read(T inf, NetDataReader r)
			{
				this.Setter(inf, r.GetLong());
			}

			// Token: 0x060003F7 RID: 1015 RVA: 0x00010038 File Offset: 0x0000E238
			public override void Write(T inf, NetDataWriter w)
			{
				w.Put(this.Getter(inf));
			}

			// Token: 0x060003F8 RID: 1016 RVA: 0x0001004C File Offset: 0x0000E24C
			public override void ReadArray(T inf, NetDataReader r)
			{
				this.SetterArr(inf, r.GetLongArray());
			}

			// Token: 0x060003F9 RID: 1017 RVA: 0x00010060 File Offset: 0x0000E260
			public override void WriteArray(T inf, NetDataWriter w)
			{
				w.PutArray(this.GetterArr(inf));
			}
		}

		// Token: 0x02000096 RID: 150
		private class ULongSerializer<T> : NetSerializer.FastCallSpecific<T, ulong>
		{
			// Token: 0x060003FB RID: 1019 RVA: 0x0001007C File Offset: 0x0000E27C
			public override void Read(T inf, NetDataReader r)
			{
				this.Setter(inf, r.GetULong());
			}

			// Token: 0x060003FC RID: 1020 RVA: 0x00010090 File Offset: 0x0000E290
			public override void Write(T inf, NetDataWriter w)
			{
				w.Put(this.Getter(inf));
			}

			// Token: 0x060003FD RID: 1021 RVA: 0x000100A4 File Offset: 0x0000E2A4
			public override void ReadArray(T inf, NetDataReader r)
			{
				this.SetterArr(inf, r.GetULongArray());
			}

			// Token: 0x060003FE RID: 1022 RVA: 0x000100B8 File Offset: 0x0000E2B8
			public override void WriteArray(T inf, NetDataWriter w)
			{
				w.PutArray(this.GetterArr(inf));
			}
		}

		// Token: 0x02000097 RID: 151
		private class ByteSerializer<T> : NetSerializer.FastCallSpecific<T, byte>
		{
			// Token: 0x06000400 RID: 1024 RVA: 0x000100D4 File Offset: 0x0000E2D4
			public override void Read(T inf, NetDataReader r)
			{
				this.Setter(inf, r.GetByte());
			}

			// Token: 0x06000401 RID: 1025 RVA: 0x000100E8 File Offset: 0x0000E2E8
			public override void Write(T inf, NetDataWriter w)
			{
				w.Put(this.Getter(inf));
			}

			// Token: 0x06000402 RID: 1026 RVA: 0x000100FC File Offset: 0x0000E2FC
			public override void ReadArray(T inf, NetDataReader r)
			{
				this.SetterArr(inf, r.GetBytesWithLength());
			}

			// Token: 0x06000403 RID: 1027 RVA: 0x00010110 File Offset: 0x0000E310
			public override void WriteArray(T inf, NetDataWriter w)
			{
				w.PutBytesWithLength(this.GetterArr(inf));
			}
		}

		// Token: 0x02000098 RID: 152
		private class SByteSerializer<T> : NetSerializer.FastCallSpecific<T, sbyte>
		{
			// Token: 0x06000405 RID: 1029 RVA: 0x0001012C File Offset: 0x0000E32C
			public override void Read(T inf, NetDataReader r)
			{
				this.Setter(inf, r.GetSByte());
			}

			// Token: 0x06000406 RID: 1030 RVA: 0x00010140 File Offset: 0x0000E340
			public override void Write(T inf, NetDataWriter w)
			{
				w.Put(this.Getter(inf));
			}

			// Token: 0x06000407 RID: 1031 RVA: 0x00010154 File Offset: 0x0000E354
			public override void ReadArray(T inf, NetDataReader r)
			{
				this.SetterArr(inf, r.GetSBytesWithLength());
			}

			// Token: 0x06000408 RID: 1032 RVA: 0x00010168 File Offset: 0x0000E368
			public override void WriteArray(T inf, NetDataWriter w)
			{
				w.PutSBytesWithLength(this.GetterArr(inf));
			}
		}

		// Token: 0x02000099 RID: 153
		private class FloatSerializer<T> : NetSerializer.FastCallSpecific<T, float>
		{
			// Token: 0x0600040A RID: 1034 RVA: 0x00010184 File Offset: 0x0000E384
			public override void Read(T inf, NetDataReader r)
			{
				this.Setter(inf, r.GetFloat());
			}

			// Token: 0x0600040B RID: 1035 RVA: 0x00010198 File Offset: 0x0000E398
			public override void Write(T inf, NetDataWriter w)
			{
				w.Put(this.Getter(inf));
			}

			// Token: 0x0600040C RID: 1036 RVA: 0x000101AC File Offset: 0x0000E3AC
			public override void ReadArray(T inf, NetDataReader r)
			{
				this.SetterArr(inf, r.GetFloatArray());
			}

			// Token: 0x0600040D RID: 1037 RVA: 0x000101C0 File Offset: 0x0000E3C0
			public override void WriteArray(T inf, NetDataWriter w)
			{
				w.PutArray(this.GetterArr(inf));
			}
		}

		// Token: 0x0200009A RID: 154
		private class DoubleSerializer<T> : NetSerializer.FastCallSpecific<T, double>
		{
			// Token: 0x0600040F RID: 1039 RVA: 0x000101DC File Offset: 0x0000E3DC
			public override void Read(T inf, NetDataReader r)
			{
				this.Setter(inf, r.GetDouble());
			}

			// Token: 0x06000410 RID: 1040 RVA: 0x000101F0 File Offset: 0x0000E3F0
			public override void Write(T inf, NetDataWriter w)
			{
				w.Put(this.Getter(inf));
			}

			// Token: 0x06000411 RID: 1041 RVA: 0x00010204 File Offset: 0x0000E404
			public override void ReadArray(T inf, NetDataReader r)
			{
				this.SetterArr(inf, r.GetDoubleArray());
			}

			// Token: 0x06000412 RID: 1042 RVA: 0x00010218 File Offset: 0x0000E418
			public override void WriteArray(T inf, NetDataWriter w)
			{
				w.PutArray(this.GetterArr(inf));
			}
		}

		// Token: 0x0200009B RID: 155
		private class BoolSerializer<T> : NetSerializer.FastCallSpecific<T, bool>
		{
			// Token: 0x06000414 RID: 1044 RVA: 0x00010234 File Offset: 0x0000E434
			public override void Read(T inf, NetDataReader r)
			{
				this.Setter(inf, r.GetBool());
			}

			// Token: 0x06000415 RID: 1045 RVA: 0x00010248 File Offset: 0x0000E448
			public override void Write(T inf, NetDataWriter w)
			{
				w.Put(this.Getter(inf));
			}

			// Token: 0x06000416 RID: 1046 RVA: 0x0001025C File Offset: 0x0000E45C
			public override void ReadArray(T inf, NetDataReader r)
			{
				this.SetterArr(inf, r.GetBoolArray());
			}

			// Token: 0x06000417 RID: 1047 RVA: 0x00010270 File Offset: 0x0000E470
			public override void WriteArray(T inf, NetDataWriter w)
			{
				w.PutArray(this.GetterArr(inf));
			}
		}

		// Token: 0x0200009C RID: 156
		private class CharSerializer<T> : NetSerializer.FastCallSpecificAuto<T, char>
		{
			// Token: 0x06000419 RID: 1049 RVA: 0x0001028C File Offset: 0x0000E48C
			protected override void ElementWrite(NetDataWriter w, ref char prop)
			{
				w.Put(prop);
			}

			// Token: 0x0600041A RID: 1050 RVA: 0x00010296 File Offset: 0x0000E496
			protected override void ElementRead(NetDataReader r, out char prop)
			{
				prop = r.GetChar();
			}
		}

		// Token: 0x0200009D RID: 157
		private class IPEndPointSerializer<T> : NetSerializer.FastCallSpecificAuto<T, IPEndPoint>
		{
			// Token: 0x0600041C RID: 1052 RVA: 0x000102A8 File Offset: 0x0000E4A8
			protected override void ElementWrite(NetDataWriter w, ref IPEndPoint prop)
			{
				w.Put(prop);
			}

			// Token: 0x0600041D RID: 1053 RVA: 0x000102B2 File Offset: 0x0000E4B2
			protected override void ElementRead(NetDataReader r, out IPEndPoint prop)
			{
				prop = r.GetNetEndPoint();
			}
		}

		// Token: 0x0200009E RID: 158
		private class StringSerializer<T> : NetSerializer.FastCallSpecific<T, string>
		{
			// Token: 0x0600041F RID: 1055 RVA: 0x000102C4 File Offset: 0x0000E4C4
			public StringSerializer(int maxLength)
			{
				this._maxLength = ((maxLength > 0) ? maxLength : 32767);
			}

			// Token: 0x06000420 RID: 1056 RVA: 0x000102DE File Offset: 0x0000E4DE
			public override void Read(T inf, NetDataReader r)
			{
				this.Setter(inf, r.GetString(this._maxLength));
			}

			// Token: 0x06000421 RID: 1057 RVA: 0x000102F8 File Offset: 0x0000E4F8
			public override void Write(T inf, NetDataWriter w)
			{
				w.Put(this.Getter(inf), this._maxLength);
			}

			// Token: 0x06000422 RID: 1058 RVA: 0x00010312 File Offset: 0x0000E512
			public override void ReadArray(T inf, NetDataReader r)
			{
				this.SetterArr(inf, r.GetStringArray(this._maxLength));
			}

			// Token: 0x06000423 RID: 1059 RVA: 0x0001032C File Offset: 0x0000E52C
			public override void WriteArray(T inf, NetDataWriter w)
			{
				w.PutArray(this.GetterArr(inf), this._maxLength);
			}

			// Token: 0x040002F3 RID: 755
			private readonly int _maxLength;
		}

		// Token: 0x0200009F RID: 159
		private class EnumByteSerializer<T> : NetSerializer.FastCall<T>
		{
			// Token: 0x06000424 RID: 1060 RVA: 0x00010346 File Offset: 0x0000E546
			public EnumByteSerializer(PropertyInfo property, Type propertyType)
			{
				this.Property = property;
				this.PropertyType = propertyType;
			}

			// Token: 0x06000425 RID: 1061 RVA: 0x0001035C File Offset: 0x0000E55C
			public override void Read(T inf, NetDataReader r)
			{
				this.Property.SetValue(inf, Enum.ToObject(this.PropertyType, r.GetByte()), null);
			}

			// Token: 0x06000426 RID: 1062 RVA: 0x00010381 File Offset: 0x0000E581
			public override void Write(T inf, NetDataWriter w)
			{
				w.Put((byte)this.Property.GetValue(inf, null));
			}

			// Token: 0x06000427 RID: 1063 RVA: 0x000103A0 File Offset: 0x0000E5A0
			public override void ReadArray(T inf, NetDataReader r)
			{
				throw new InvalidTypeException("Unsupported type: Enum[]");
			}

			// Token: 0x06000428 RID: 1064 RVA: 0x000103AC File Offset: 0x0000E5AC
			public override void WriteArray(T inf, NetDataWriter w)
			{
				throw new InvalidTypeException("Unsupported type: Enum[]");
			}

			// Token: 0x06000429 RID: 1065 RVA: 0x000103B8 File Offset: 0x0000E5B8
			public override void ReadList(T inf, NetDataReader r)
			{
				throw new InvalidTypeException("Unsupported type: List<Enum>");
			}

			// Token: 0x0600042A RID: 1066 RVA: 0x000103C4 File Offset: 0x0000E5C4
			public override void WriteList(T inf, NetDataWriter w)
			{
				throw new InvalidTypeException("Unsupported type: List<Enum>");
			}

			// Token: 0x040002F4 RID: 756
			protected readonly PropertyInfo Property;

			// Token: 0x040002F5 RID: 757
			protected readonly Type PropertyType;
		}

		// Token: 0x020000A0 RID: 160
		private class EnumIntSerializer<T> : NetSerializer.EnumByteSerializer<T>
		{
			// Token: 0x0600042B RID: 1067 RVA: 0x000103D0 File Offset: 0x0000E5D0
			public EnumIntSerializer(PropertyInfo property, Type propertyType)
				: base(property, propertyType)
			{
			}

			// Token: 0x0600042C RID: 1068 RVA: 0x000103DA File Offset: 0x0000E5DA
			public override void Read(T inf, NetDataReader r)
			{
				this.Property.SetValue(inf, Enum.ToObject(this.PropertyType, r.GetInt()), null);
			}

			// Token: 0x0600042D RID: 1069 RVA: 0x000103FF File Offset: 0x0000E5FF
			public override void Write(T inf, NetDataWriter w)
			{
				w.Put((int)this.Property.GetValue(inf, null));
			}
		}

		// Token: 0x020000A1 RID: 161
		private sealed class ClassInfo<T>
		{
			// Token: 0x0600042E RID: 1070 RVA: 0x0001041E File Offset: 0x0000E61E
			public ClassInfo(List<NetSerializer.FastCall<T>> serializers)
			{
				this._membersCount = serializers.Count;
				this._serializers = serializers.ToArray();
			}

			// Token: 0x0600042F RID: 1071 RVA: 0x00010440 File Offset: 0x0000E640
			public void Write(T obj, NetDataWriter writer)
			{
				for (int i = 0; i < this._membersCount; i++)
				{
					NetSerializer.FastCall<T> fastCall = this._serializers[i];
					if (fastCall.Type == NetSerializer.CallType.Basic)
					{
						fastCall.Write(obj, writer);
					}
					else if (fastCall.Type == NetSerializer.CallType.Array)
					{
						fastCall.WriteArray(obj, writer);
					}
					else
					{
						fastCall.WriteList(obj, writer);
					}
				}
			}

			// Token: 0x06000430 RID: 1072 RVA: 0x00010494 File Offset: 0x0000E694
			public void Read(T obj, NetDataReader reader)
			{
				for (int i = 0; i < this._membersCount; i++)
				{
					NetSerializer.FastCall<T> fastCall = this._serializers[i];
					if (fastCall.Type == NetSerializer.CallType.Basic)
					{
						fastCall.Read(obj, reader);
					}
					else if (fastCall.Type == NetSerializer.CallType.Array)
					{
						fastCall.ReadArray(obj, reader);
					}
					else
					{
						fastCall.ReadList(obj, reader);
					}
				}
			}

			// Token: 0x040002F6 RID: 758
			public static NetSerializer.ClassInfo<T> Instance;

			// Token: 0x040002F7 RID: 759
			private readonly NetSerializer.FastCall<T>[] _serializers;

			// Token: 0x040002F8 RID: 760
			private readonly int _membersCount;
		}

		// Token: 0x020000A2 RID: 162
		private abstract class CustomType
		{
			// Token: 0x06000431 RID: 1073
			public abstract NetSerializer.FastCall<T> Get<T>();
		}

		// Token: 0x020000A3 RID: 163
		private sealed class CustomTypeStruct<TProperty> : NetSerializer.CustomType where TProperty : struct, INetSerializable
		{
			// Token: 0x06000433 RID: 1075 RVA: 0x000104F0 File Offset: 0x0000E6F0
			public override NetSerializer.FastCall<T> Get<T>()
			{
				return new NetSerializer.FastCallStruct<T, TProperty>();
			}
		}

		// Token: 0x020000A4 RID: 164
		private sealed class CustomTypeClass<TProperty> : NetSerializer.CustomType where TProperty : class, INetSerializable
		{
			// Token: 0x06000435 RID: 1077 RVA: 0x000104FF File Offset: 0x0000E6FF
			public CustomTypeClass(Func<TProperty> constructor)
			{
				this._constructor = constructor;
			}

			// Token: 0x06000436 RID: 1078 RVA: 0x0001050E File Offset: 0x0000E70E
			public override NetSerializer.FastCall<T> Get<T>()
			{
				return new NetSerializer.FastCallClass<T, TProperty>(this._constructor);
			}

			// Token: 0x040002F9 RID: 761
			private readonly Func<TProperty> _constructor;
		}

		// Token: 0x020000A5 RID: 165
		private sealed class CustomTypeStatic<TProperty> : NetSerializer.CustomType
		{
			// Token: 0x06000437 RID: 1079 RVA: 0x0001051B File Offset: 0x0000E71B
			public CustomTypeStatic(Action<NetDataWriter, TProperty> writer, Func<NetDataReader, TProperty> reader)
			{
				this._writer = writer;
				this._reader = reader;
			}

			// Token: 0x06000438 RID: 1080 RVA: 0x00010531 File Offset: 0x0000E731
			public override NetSerializer.FastCall<T> Get<T>()
			{
				return new NetSerializer.FastCallStatic<T, TProperty>(this._writer, this._reader);
			}

			// Token: 0x040002FA RID: 762
			private readonly Action<NetDataWriter, TProperty> _writer;

			// Token: 0x040002FB RID: 763
			private readonly Func<NetDataReader, TProperty> _reader;
		}
	}
}
