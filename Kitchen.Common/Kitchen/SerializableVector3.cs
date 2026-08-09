using System;
using MessagePack;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x020004FA RID: 1274
	[MessagePackObject(false)]
	[Serializable]
	public struct SerializableVector3
	{
		// Token: 0x06000F02 RID: 3842 RVA: 0x0003FE98 File Offset: 0x0003E098
		[SerializationConstructor]
		public SerializableVector3(float X, float Y, float Z)
		{
			this.x = X;
			this.y = Y;
			this.z = Z;
		}

		// Token: 0x06000F03 RID: 3843 RVA: 0x0003FEAF File Offset: 0x0003E0AF
		public SerializableVector3(Vector3 vector)
		{
			this.x = vector.x;
			this.y = vector.y;
			this.z = vector.z;
		}

		// Token: 0x06000F04 RID: 3844 RVA: 0x0003FED5 File Offset: 0x0003E0D5
		public Vector3 ToVector3()
		{
			return new Vector3(this.x, this.y, this.z);
		}

		// Token: 0x04000CB9 RID: 3257
		[Key(0)]
		public float x;

		// Token: 0x04000CBA RID: 3258
		[Key(1)]
		public float y;

		// Token: 0x04000CBB RID: 3259
		[Key(2)]
		public float z;
	}
}
