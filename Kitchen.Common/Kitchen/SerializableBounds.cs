using System;
using MessagePack;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x020004FB RID: 1275
	[Serializable]
	public struct SerializableBounds
	{
		// Token: 0x06000F05 RID: 3845 RVA: 0x0003FEEE File Offset: 0x0003E0EE
		public SerializableBounds(Bounds bounds)
		{
			this.center = new SerializableVector3(bounds.center);
			this.size = new SerializableVector3(bounds.size);
		}

		// Token: 0x06000F06 RID: 3846 RVA: 0x0003FF14 File Offset: 0x0003E114
		[SerializationConstructor]
		public SerializableBounds(SerializableVector3 Center, SerializableVector3 Size)
		{
			this.center = Center;
			this.size = Size;
		}

		// Token: 0x06000F07 RID: 3847 RVA: 0x0003FF24 File Offset: 0x0003E124
		public Bounds ToBounds()
		{
			return new Bounds(this.center.ToVector3(), this.size.ToVector3());
		}

		// Token: 0x04000CBC RID: 3260
		[Key(0)]
		public SerializableVector3 center;

		// Token: 0x04000CBD RID: 3261
		[Key(1)]
		public SerializableVector3 size;
	}
}
