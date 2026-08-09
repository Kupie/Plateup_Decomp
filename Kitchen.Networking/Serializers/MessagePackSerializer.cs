using System;
using Kitchen.Serialisation;

namespace Kitchen.Serializers
{
	// Token: 0x02000009 RID: 9
	public class MessagePackSerializer<T> : INetworkSerializer<T>
	{
		// Token: 0x06000028 RID: 40 RVA: 0x00002158 File Offset: 0x00000358
		public byte[] Serialize(T data)
		{
			return MessagePackUtility.Serialize<T>(data, true);
		}

		// Token: 0x06000029 RID: 41 RVA: 0x00002161 File Offset: 0x00000361
		public T Deserialize(byte[] data)
		{
			return MessagePackUtility.Deserialize<T>(data, true);
		}
	}
}
