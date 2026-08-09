using System;
using MessagePack;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x020004F9 RID: 1273
	[MessagePackObject(false)]
	[Serializable]
	public struct SerializableColor
	{
		// Token: 0x06000EFF RID: 3839 RVA: 0x0003FE28 File Offset: 0x0003E028
		[SerializationConstructor]
		public SerializableColor(float R, float G, float B, float A)
		{
			this.r = R;
			this.g = G;
			this.b = B;
			this.a = A;
		}

		// Token: 0x06000F00 RID: 3840 RVA: 0x0003FE47 File Offset: 0x0003E047
		public SerializableColor(Color color)
		{
			this.r = color.r;
			this.g = color.g;
			this.b = color.b;
			this.a = color.a;
		}

		// Token: 0x06000F01 RID: 3841 RVA: 0x0003FE79 File Offset: 0x0003E079
		public Color ToColor()
		{
			return new Color(this.r, this.g, this.b, this.a);
		}

		// Token: 0x04000CB5 RID: 3253
		[Key(0)]
		public float r;

		// Token: 0x04000CB6 RID: 3254
		[Key(1)]
		public float g;

		// Token: 0x04000CB7 RID: 3255
		[Key(2)]
		public float b;

		// Token: 0x04000CB8 RID: 3256
		[Key(3)]
		public float a;
	}
}
