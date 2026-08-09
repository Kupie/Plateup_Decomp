using System;

namespace Kitchen
{
	// Token: 0x02000002 RID: 2
	public interface INetworkSerializer<T>
	{
		// Token: 0x06000001 RID: 1
		byte[] Serialize(T data);

		// Token: 0x06000002 RID: 2
		T Deserialize(byte[] data);
	}
}
