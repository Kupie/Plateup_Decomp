using System;
using MessagePack;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x020004FC RID: 1276
	[MessagePackObject(false)]
	[Serializable]
	public struct SerializableQuaternion
	{
		// Token: 0x06000F08 RID: 3848 RVA: 0x0003FF41 File Offset: 0x0003E141
		[SerializationConstructor]
		public SerializableQuaternion(float X, float Y, float Z, float W)
		{
			this.x = X;
			this.y = Y;
			this.z = Z;
			this.w = W;
		}

		// Token: 0x06000F09 RID: 3849 RVA: 0x0003FF60 File Offset: 0x0003E160
		public SerializableQuaternion(Quaternion quaternion)
		{
			this.x = quaternion.x;
			this.y = quaternion.y;
			this.z = quaternion.z;
			this.w = quaternion.w;
		}

		// Token: 0x06000F0A RID: 3850 RVA: 0x0003FF92 File Offset: 0x0003E192
		public Quaternion ToQuaternion()
		{
			return new Quaternion(this.x, this.y, this.z, this.w);
		}

		// Token: 0x04000CBE RID: 3262
		[Key(0)]
		public float x;

		// Token: 0x04000CBF RID: 3263
		[Key(1)]
		public float y;

		// Token: 0x04000CC0 RID: 3264
		[Key(2)]
		public float z;

		// Token: 0x04000CC1 RID: 3265
		[Key(3)]
		public float w;
	}
}
