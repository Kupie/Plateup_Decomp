using System;
using System.Collections.Generic;

namespace FlyingWormConsole3.LiteNetLib.Utils
{
	// Token: 0x02000050 RID: 80
	public class NetPacketProcessor
	{
		// Token: 0x060002A0 RID: 672 RVA: 0x0000D22F File Offset: 0x0000B42F
		public NetPacketProcessor()
		{
			this._netSerializer = new NetSerializer();
		}

		// Token: 0x060002A1 RID: 673 RVA: 0x0000D258 File Offset: 0x0000B458
		public NetPacketProcessor(int maxStringLength)
		{
			this._netSerializer = new NetSerializer(maxStringLength);
		}

		// Token: 0x060002A2 RID: 674 RVA: 0x0000D282 File Offset: 0x0000B482
		protected virtual ulong GetHash<T>()
		{
			return NetPacketProcessor.HashCache<T>.Id;
		}

		// Token: 0x060002A3 RID: 675 RVA: 0x0000D28C File Offset: 0x0000B48C
		protected virtual NetPacketProcessor.SubscribeDelegate GetCallbackFromData(NetDataReader reader)
		{
			ulong @ulong = reader.GetULong();
			NetPacketProcessor.SubscribeDelegate subscribeDelegate;
			if (!this._callbacks.TryGetValue(@ulong, out subscribeDelegate))
			{
				throw new ParseException("Undefined packet in NetDataReader");
			}
			return subscribeDelegate;
		}

		// Token: 0x060002A4 RID: 676 RVA: 0x0000D2BC File Offset: 0x0000B4BC
		protected virtual void WriteHash<T>(NetDataWriter writer)
		{
			writer.Put(this.GetHash<T>());
		}

		// Token: 0x060002A5 RID: 677 RVA: 0x0000D2CA File Offset: 0x0000B4CA
		public void RegisterNestedType<T>() where T : struct, INetSerializable
		{
			this._netSerializer.RegisterNestedType<T>();
		}

		// Token: 0x060002A6 RID: 678 RVA: 0x0000D2D7 File Offset: 0x0000B4D7
		public void RegisterNestedType<T>(Action<NetDataWriter, T> writeDelegate, Func<NetDataReader, T> readDelegate)
		{
			this._netSerializer.RegisterNestedType<T>(writeDelegate, readDelegate);
		}

		// Token: 0x060002A7 RID: 679 RVA: 0x0000D2E6 File Offset: 0x0000B4E6
		public void RegisterNestedType<T>(Func<T> constructor) where T : class, INetSerializable
		{
			this._netSerializer.RegisterNestedType<T>(constructor);
		}

		// Token: 0x060002A8 RID: 680 RVA: 0x0000D2F4 File Offset: 0x0000B4F4
		public void ReadAllPackets(NetDataReader reader)
		{
			while (reader.AvailableBytes > 0)
			{
				this.ReadPacket(reader);
			}
		}

		// Token: 0x060002A9 RID: 681 RVA: 0x0000D308 File Offset: 0x0000B508
		public void ReadAllPackets(NetDataReader reader, object userData)
		{
			while (reader.AvailableBytes > 0)
			{
				this.ReadPacket(reader, userData);
			}
		}

		// Token: 0x060002AA RID: 682 RVA: 0x0000D31D File Offset: 0x0000B51D
		public void ReadPacket(NetDataReader reader)
		{
			this.ReadPacket(reader, null);
		}

		// Token: 0x060002AB RID: 683 RVA: 0x0000D327 File Offset: 0x0000B527
		public void Send<T>(NetPeer peer, T packet, DeliveryMethod options) where T : class, new()
		{
			this._netDataWriter.Reset();
			this.Write<T>(this._netDataWriter, packet);
			peer.Send(this._netDataWriter, options);
		}

		// Token: 0x060002AC RID: 684 RVA: 0x0000D34E File Offset: 0x0000B54E
		public void SendNetSerializable<T>(NetPeer peer, T packet, DeliveryMethod options) where T : INetSerializable
		{
			this._netDataWriter.Reset();
			this.WriteNetSerializable<T>(this._netDataWriter, packet);
			peer.Send(this._netDataWriter, options);
		}

		// Token: 0x060002AD RID: 685 RVA: 0x0000D375 File Offset: 0x0000B575
		public void Send<T>(NetManager manager, T packet, DeliveryMethod options) where T : class, new()
		{
			this._netDataWriter.Reset();
			this.Write<T>(this._netDataWriter, packet);
			manager.SendToAll(this._netDataWriter, options);
		}

		// Token: 0x060002AE RID: 686 RVA: 0x0000D39C File Offset: 0x0000B59C
		public void SendNetSerializable<T>(NetManager manager, T packet, DeliveryMethod options) where T : INetSerializable
		{
			this._netDataWriter.Reset();
			this.WriteNetSerializable<T>(this._netDataWriter, packet);
			manager.SendToAll(this._netDataWriter, options);
		}

		// Token: 0x060002AF RID: 687 RVA: 0x0000D3C3 File Offset: 0x0000B5C3
		public void Write<T>(NetDataWriter writer, T packet) where T : class, new()
		{
			this.WriteHash<T>(writer);
			this._netSerializer.Serialize<T>(writer, packet);
		}

		// Token: 0x060002B0 RID: 688 RVA: 0x0000D3D9 File Offset: 0x0000B5D9
		public void WriteNetSerializable<T>(NetDataWriter writer, T packet) where T : INetSerializable
		{
			this.WriteHash<T>(writer);
			packet.Serialize(writer);
		}

		// Token: 0x060002B1 RID: 689 RVA: 0x0000D3F0 File Offset: 0x0000B5F0
		public byte[] Write<T>(T packet) where T : class, new()
		{
			this._netDataWriter.Reset();
			this.WriteHash<T>(this._netDataWriter);
			this._netSerializer.Serialize<T>(this._netDataWriter, packet);
			return this._netDataWriter.CopyData();
		}

		// Token: 0x060002B2 RID: 690 RVA: 0x0000D426 File Offset: 0x0000B626
		public byte[] WriteNetSerializable<T>(T packet) where T : INetSerializable
		{
			this._netDataWriter.Reset();
			this.WriteHash<T>(this._netDataWriter);
			packet.Serialize(this._netDataWriter);
			return this._netDataWriter.CopyData();
		}

		// Token: 0x060002B3 RID: 691 RVA: 0x0000D45D File Offset: 0x0000B65D
		public void ReadPacket(NetDataReader reader, object userData)
		{
			this.GetCallbackFromData(reader)(reader, userData);
		}

		// Token: 0x060002B4 RID: 692 RVA: 0x0000D470 File Offset: 0x0000B670
		public void Subscribe<T>(Action<T> onReceive, Func<T> packetConstructor) where T : class, new()
		{
			this._netSerializer.Register<T>();
			this._callbacks[this.GetHash<T>()] = delegate(NetDataReader reader, object userData)
			{
				T t = packetConstructor();
				this._netSerializer.Deserialize<T>(reader, t);
				onReceive(t);
			};
		}

		// Token: 0x060002B5 RID: 693 RVA: 0x0000D4C0 File Offset: 0x0000B6C0
		public void Subscribe<T, TUserData>(Action<T, TUserData> onReceive, Func<T> packetConstructor) where T : class, new()
		{
			this._netSerializer.Register<T>();
			this._callbacks[this.GetHash<T>()] = delegate(NetDataReader reader, object userData)
			{
				T t = packetConstructor();
				this._netSerializer.Deserialize<T>(reader, t);
				onReceive(t, (TUserData)((object)userData));
			};
		}

		// Token: 0x060002B6 RID: 694 RVA: 0x0000D510 File Offset: 0x0000B710
		public void SubscribeReusable<T>(Action<T> onReceive) where T : class, new()
		{
			this._netSerializer.Register<T>();
			T reference = new T();
			this._callbacks[this.GetHash<T>()] = delegate(NetDataReader reader, object userData)
			{
				this._netSerializer.Deserialize<T>(reader, reference);
				onReceive(reference);
			};
		}

		// Token: 0x060002B7 RID: 695 RVA: 0x0000D564 File Offset: 0x0000B764
		public void SubscribeReusable<T, TUserData>(Action<T, TUserData> onReceive) where T : class, new()
		{
			this._netSerializer.Register<T>();
			T reference = new T();
			this._callbacks[this.GetHash<T>()] = delegate(NetDataReader reader, object userData)
			{
				this._netSerializer.Deserialize<T>(reader, reference);
				onReceive(reference, (TUserData)((object)userData));
			};
		}

		// Token: 0x060002B8 RID: 696 RVA: 0x0000D5B8 File Offset: 0x0000B7B8
		public void SubscribeNetSerializable<T, TUserData>(Action<T, TUserData> onReceive, Func<T> packetConstructor) where T : INetSerializable
		{
			this._callbacks[this.GetHash<T>()] = delegate(NetDataReader reader, object userData)
			{
				T t = packetConstructor();
				t.Deserialize(reader);
				onReceive(t, (TUserData)((object)userData));
			};
		}

		// Token: 0x060002B9 RID: 697 RVA: 0x0000D5F8 File Offset: 0x0000B7F8
		public void SubscribeNetSerializable<T>(Action<T> onReceive, Func<T> packetConstructor) where T : INetSerializable
		{
			this._callbacks[this.GetHash<T>()] = delegate(NetDataReader reader, object userData)
			{
				T t = packetConstructor();
				t.Deserialize(reader);
				onReceive(t);
			};
		}

		// Token: 0x060002BA RID: 698 RVA: 0x0000D638 File Offset: 0x0000B838
		public void SubscribeNetSerializable<T, TUserData>(Action<T, TUserData> onReceive) where T : INetSerializable, new()
		{
			T reference = new T();
			this._callbacks[this.GetHash<T>()] = delegate(NetDataReader reader, object userData)
			{
				reference.Deserialize(reader);
				onReceive(reference, (TUserData)((object)userData));
			};
		}

		// Token: 0x060002BB RID: 699 RVA: 0x0000D67C File Offset: 0x0000B87C
		public void SubscribeNetSerializable<T>(Action<T> onReceive) where T : INetSerializable, new()
		{
			T reference = new T();
			this._callbacks[this.GetHash<T>()] = delegate(NetDataReader reader, object userData)
			{
				reference.Deserialize(reader);
				onReceive(reference);
			};
		}

		// Token: 0x060002BC RID: 700 RVA: 0x0000D6BE File Offset: 0x0000B8BE
		public bool RemoveSubscription<T>()
		{
			return this._callbacks.Remove(this.GetHash<T>());
		}

		// Token: 0x0400024B RID: 587
		private readonly NetSerializer _netSerializer;

		// Token: 0x0400024C RID: 588
		private readonly Dictionary<ulong, NetPacketProcessor.SubscribeDelegate> _callbacks = new Dictionary<ulong, NetPacketProcessor.SubscribeDelegate>();

		// Token: 0x0400024D RID: 589
		private readonly NetDataWriter _netDataWriter = new NetDataWriter();

		// Token: 0x02000080 RID: 128
		private static class HashCache<T>
		{
			// Token: 0x0600039F RID: 927 RVA: 0x0000F500 File Offset: 0x0000D700
			static HashCache()
			{
				ulong num = 14695981039346656037UL;
				string text = typeof(T).ToString();
				for (int i = 0; i < text.Length; i++)
				{
					num ^= (ulong)text[i];
					num *= 1099511628211UL;
				}
				NetPacketProcessor.HashCache<T>.Id = num;
			}

			// Token: 0x040002CF RID: 719
			public static readonly ulong Id;
		}

		// Token: 0x02000081 RID: 129
		// (Invoke) Token: 0x060003A1 RID: 929
		protected delegate void SubscribeDelegate(NetDataReader reader, object userData);
	}
}
