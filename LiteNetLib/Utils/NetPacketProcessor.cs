using System;
using System.Collections.Generic;

namespace LiteNetLib.Utils
{
	// Token: 0x02000030 RID: 48
	public class NetPacketProcessor
	{
		// Token: 0x060001CE RID: 462 RVA: 0x0000B87F File Offset: 0x00009A7F
		public NetPacketProcessor()
		{
			this._netSerializer = new NetSerializer();
		}

		// Token: 0x060001CF RID: 463 RVA: 0x0000B8AA File Offset: 0x00009AAA
		public NetPacketProcessor(int maxStringLength)
		{
			this._netSerializer = new NetSerializer(maxStringLength);
		}

		// Token: 0x060001D0 RID: 464 RVA: 0x0000B8D8 File Offset: 0x00009AD8
		protected virtual ulong GetHash<T>()
		{
			return NetPacketProcessor.HashCache<T>.Id;
		}

		// Token: 0x060001D1 RID: 465 RVA: 0x0000B8F0 File Offset: 0x00009AF0
		protected virtual NetPacketProcessor.SubscribeDelegate GetCallbackFromData(NetDataReader reader)
		{
			ulong hash = reader.GetULong();
			NetPacketProcessor.SubscribeDelegate action;
			bool flag = !this._callbacks.TryGetValue(hash, out action);
			if (flag)
			{
				throw new ParseException("Undefined packet in NetDataReader");
			}
			return action;
		}

		// Token: 0x060001D2 RID: 466 RVA: 0x0000B92B File Offset: 0x00009B2B
		protected virtual void WriteHash<T>(NetDataWriter writer)
		{
			writer.Put(this.GetHash<T>());
		}

		// Token: 0x060001D3 RID: 467 RVA: 0x0000B93B File Offset: 0x00009B3B
		public void RegisterNestedType<T>() where T : struct, INetSerializable
		{
			this._netSerializer.RegisterNestedType<T>();
		}

		// Token: 0x060001D4 RID: 468 RVA: 0x0000B94A File Offset: 0x00009B4A
		public void RegisterNestedType<T>(Action<NetDataWriter, T> writeDelegate, Func<NetDataReader, T> readDelegate)
		{
			this._netSerializer.RegisterNestedType<T>(writeDelegate, readDelegate);
		}

		// Token: 0x060001D5 RID: 469 RVA: 0x0000B95B File Offset: 0x00009B5B
		public void RegisterNestedType<T>(Func<T> constructor) where T : class, INetSerializable
		{
			this._netSerializer.RegisterNestedType<T>(constructor);
		}

		// Token: 0x060001D6 RID: 470 RVA: 0x0000B96C File Offset: 0x00009B6C
		public void ReadAllPackets(NetDataReader reader)
		{
			while (reader.AvailableBytes > 0)
			{
				this.ReadPacket(reader);
			}
		}

		// Token: 0x060001D7 RID: 471 RVA: 0x0000B994 File Offset: 0x00009B94
		public void ReadAllPackets(NetDataReader reader, object userData)
		{
			while (reader.AvailableBytes > 0)
			{
				this.ReadPacket(reader, userData);
			}
		}

		// Token: 0x060001D8 RID: 472 RVA: 0x0000B9BA File Offset: 0x00009BBA
		public void ReadPacket(NetDataReader reader)
		{
			this.ReadPacket(reader, null);
		}

		// Token: 0x060001D9 RID: 473 RVA: 0x0000B9C6 File Offset: 0x00009BC6
		public void Send<T>(NetPeer peer, T packet, DeliveryMethod options) where T : class, new()
		{
			this._netDataWriter.Reset();
			this.Write<T>(this._netDataWriter, packet);
			peer.Send(this._netDataWriter, options);
		}

		// Token: 0x060001DA RID: 474 RVA: 0x0000B9F1 File Offset: 0x00009BF1
		public void SendNetSerializable<T>(NetPeer peer, T packet, DeliveryMethod options) where T : INetSerializable
		{
			this._netDataWriter.Reset();
			this.WriteNetSerializable<T>(this._netDataWriter, packet);
			peer.Send(this._netDataWriter, options);
		}

		// Token: 0x060001DB RID: 475 RVA: 0x0000BA1C File Offset: 0x00009C1C
		public void Send<T>(NetManager manager, T packet, DeliveryMethod options) where T : class, new()
		{
			this._netDataWriter.Reset();
			this.Write<T>(this._netDataWriter, packet);
			manager.SendToAll(this._netDataWriter, options);
		}

		// Token: 0x060001DC RID: 476 RVA: 0x0000BA47 File Offset: 0x00009C47
		public void SendNetSerializable<T>(NetManager manager, T packet, DeliveryMethod options) where T : INetSerializable
		{
			this._netDataWriter.Reset();
			this.WriteNetSerializable<T>(this._netDataWriter, packet);
			manager.SendToAll(this._netDataWriter, options);
		}

		// Token: 0x060001DD RID: 477 RVA: 0x0000BA72 File Offset: 0x00009C72
		public void Write<T>(NetDataWriter writer, T packet) where T : class, new()
		{
			this.WriteHash<T>(writer);
			this._netSerializer.Serialize<T>(writer, packet);
		}

		// Token: 0x060001DE RID: 478 RVA: 0x0000BA8B File Offset: 0x00009C8B
		public void WriteNetSerializable<T>(NetDataWriter writer, T packet) where T : INetSerializable
		{
			this.WriteHash<T>(writer);
			packet.Serialize(writer);
		}

		// Token: 0x060001DF RID: 479 RVA: 0x0000BAA8 File Offset: 0x00009CA8
		public byte[] Write<T>(T packet) where T : class, new()
		{
			this._netDataWriter.Reset();
			this.WriteHash<T>(this._netDataWriter);
			this._netSerializer.Serialize<T>(this._netDataWriter, packet);
			return this._netDataWriter.CopyData();
		}

		// Token: 0x060001E0 RID: 480 RVA: 0x0000BAF4 File Offset: 0x00009CF4
		public byte[] WriteNetSerializable<T>(T packet) where T : INetSerializable
		{
			this._netDataWriter.Reset();
			this.WriteHash<T>(this._netDataWriter);
			packet.Serialize(this._netDataWriter);
			return this._netDataWriter.CopyData();
		}

		// Token: 0x060001E1 RID: 481 RVA: 0x0000BB3E File Offset: 0x00009D3E
		public void ReadPacket(NetDataReader reader, object userData)
		{
			this.GetCallbackFromData(reader)(reader, userData);
		}

		// Token: 0x060001E2 RID: 482 RVA: 0x0000BB50 File Offset: 0x00009D50
		public void Subscribe<T>(Action<T> onReceive, Func<T> packetConstructor) where T : class, new()
		{
			this._netSerializer.Register<T>();
			this._callbacks[this.GetHash<T>()] = delegate(NetDataReader reader, object userData)
			{
				T reference = packetConstructor();
				this._netSerializer.Deserialize<T>(reader, reference);
				onReceive(reference);
			};
		}

		// Token: 0x060001E3 RID: 483 RVA: 0x0000BBA4 File Offset: 0x00009DA4
		public void Subscribe<T, TUserData>(Action<T, TUserData> onReceive, Func<T> packetConstructor) where T : class, new()
		{
			this._netSerializer.Register<T>();
			this._callbacks[this.GetHash<T>()] = delegate(NetDataReader reader, object userData)
			{
				T reference = packetConstructor();
				this._netSerializer.Deserialize<T>(reader, reference);
				onReceive(reference, (TUserData)((object)userData));
			};
		}

		// Token: 0x060001E4 RID: 484 RVA: 0x0000BBF8 File Offset: 0x00009DF8
		public void SubscribeReusable<T>(Action<T> onReceive) where T : class, new()
		{
			this._netSerializer.Register<T>();
			T reference = Activator.CreateInstance<T>();
			this._callbacks[this.GetHash<T>()] = delegate(NetDataReader reader, object userData)
			{
				this._netSerializer.Deserialize<T>(reader, reference);
				onReceive(reference);
			};
		}

		// Token: 0x060001E5 RID: 485 RVA: 0x0000BC50 File Offset: 0x00009E50
		public void SubscribeReusable<T, TUserData>(Action<T, TUserData> onReceive) where T : class, new()
		{
			this._netSerializer.Register<T>();
			T reference = Activator.CreateInstance<T>();
			this._callbacks[this.GetHash<T>()] = delegate(NetDataReader reader, object userData)
			{
				this._netSerializer.Deserialize<T>(reader, reference);
				onReceive(reference, (TUserData)((object)userData));
			};
		}

		// Token: 0x060001E6 RID: 486 RVA: 0x0000BCA8 File Offset: 0x00009EA8
		public void SubscribeNetSerializable<T, TUserData>(Action<T, TUserData> onReceive, Func<T> packetConstructor) where T : INetSerializable
		{
			this._callbacks[this.GetHash<T>()] = delegate(NetDataReader reader, object userData)
			{
				T pkt = packetConstructor();
				pkt.Deserialize(reader);
				onReceive(pkt, (TUserData)((object)userData));
			};
		}

		// Token: 0x060001E7 RID: 487 RVA: 0x0000BCE8 File Offset: 0x00009EE8
		public void SubscribeNetSerializable<T>(Action<T> onReceive, Func<T> packetConstructor) where T : INetSerializable
		{
			this._callbacks[this.GetHash<T>()] = delegate(NetDataReader reader, object userData)
			{
				T pkt = packetConstructor();
				pkt.Deserialize(reader);
				onReceive(pkt);
			};
		}

		// Token: 0x060001E8 RID: 488 RVA: 0x0000BD28 File Offset: 0x00009F28
		public void SubscribeNetSerializable<T, TUserData>(Action<T, TUserData> onReceive) where T : INetSerializable, new()
		{
			T reference = Activator.CreateInstance<T>();
			this._callbacks[this.GetHash<T>()] = delegate(NetDataReader reader, object userData)
			{
				reference.Deserialize(reader);
				onReceive(reference, (TUserData)((object)userData));
			};
		}

		// Token: 0x060001E9 RID: 489 RVA: 0x0000BD6C File Offset: 0x00009F6C
		public void SubscribeNetSerializable<T>(Action<T> onReceive) where T : INetSerializable, new()
		{
			T reference = Activator.CreateInstance<T>();
			this._callbacks[this.GetHash<T>()] = delegate(NetDataReader reader, object userData)
			{
				reference.Deserialize(reader);
				onReceive(reference);
			};
		}

		// Token: 0x060001EA RID: 490 RVA: 0x0000BDB0 File Offset: 0x00009FB0
		public bool RemoveSubscription<T>()
		{
			return this._callbacks.Remove(this.GetHash<T>());
		}

		// Token: 0x04000138 RID: 312
		private readonly NetSerializer _netSerializer;

		// Token: 0x04000139 RID: 313
		private readonly Dictionary<ulong, NetPacketProcessor.SubscribeDelegate> _callbacks = new Dictionary<ulong, NetPacketProcessor.SubscribeDelegate>();

		// Token: 0x0400013A RID: 314
		private readonly NetDataWriter _netDataWriter = new NetDataWriter();

		// Token: 0x02000054 RID: 84
		private static class HashCache<T>
		{
			// Token: 0x06000279 RID: 633 RVA: 0x0000CF08 File Offset: 0x0000B108
			static HashCache()
			{
				ulong hash = 14695981039346656037UL;
				string typeName = typeof(T).ToString();
				for (int i = 0; i < typeName.Length; i++)
				{
					hash ^= (ulong)typeName[i];
					hash *= 1099511628211UL;
				}
				NetPacketProcessor.HashCache<T>.Id = hash;
			}

			// Token: 0x04000179 RID: 377
			public static readonly ulong Id;
		}

		// Token: 0x02000055 RID: 85
		// (Invoke) Token: 0x0600027B RID: 635
		protected delegate void SubscribeDelegate(NetDataReader reader, object userData);
	}
}
