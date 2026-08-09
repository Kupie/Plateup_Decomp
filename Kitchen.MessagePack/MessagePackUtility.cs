using System;
using System.Threading;
using MessagePack;

namespace Kitchen.Serialisation
{
	// Token: 0x02000002 RID: 2
	public static class MessagePackUtility
	{
		// Token: 0x06000001 RID: 1 RVA: 0x00002050 File Offset: 0x00000250
		public static byte[] Serialize<T>(T data, bool force_compression = false)
		{
			return MessagePackUtility.Serialize<T>(data, MessagePackUtility.DefaultOptions, force_compression);
		}

		// Token: 0x06000002 RID: 2 RVA: 0x00002060 File Offset: 0x00000260
		public static T Deserialize<T>(byte[] data, bool force_compression = false)
		{
			T t;
			try
			{
				t = MessagePackUtility.Deserialize<T>(data, MessagePackUtility.DefaultOptions, force_compression);
			}
			catch (MessagePackSerializationException ex)
			{
				try
				{
					t = MessagePackUtility.Deserialize<T>(data, MessagePackUtility.ObsoleteOptionsWithoutAOT, force_compression);
				}
				catch (MessagePackSerializationException)
				{
					throw ex;
				}
			}
			return t;
		}

		// Token: 0x06000003 RID: 3 RVA: 0x000020AC File Offset: 0x000002AC
		private static byte[] Serialize<T>(T data, MessagePackSerializerOptions opts, bool force_compression = false)
		{
			if (force_compression)
			{
				opts = opts.WithCompression(MessagePackCompression.Lz4Block);
			}
			return MessagePackSerializer.Serialize<T>(data, opts, default(CancellationToken));
		}

		// Token: 0x06000004 RID: 4 RVA: 0x000020D8 File Offset: 0x000002D8
		private static T Deserialize<T>(byte[] data, MessagePackSerializerOptions opts, bool force_compression = false)
		{
			if (force_compression)
			{
				opts = opts.WithCompression(MessagePackCompression.Lz4Block);
			}
			return MessagePackSerializer.Deserialize<T>(data, opts, default(CancellationToken));
		}

		// Token: 0x04000001 RID: 1
		public static MessagePackSerializerOptions DefaultOptions;

		// Token: 0x04000002 RID: 2
		public static MessagePackSerializerOptions ObsoleteOptionsWithoutAOT;
	}
}
