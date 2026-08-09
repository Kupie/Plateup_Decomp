using System;
using Controllers;
using KitchenData;
using MessagePack;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x02000407 RID: 1031
	[MessagePackObject(false)]
	[Serializable]
	public struct InfoManagerPlayerDetail
	{
		// Token: 0x17000077 RID: 119
		// (get) Token: 0x06000B90 RID: 2960 RVA: 0x00034501 File Offset: 0x00032701
		[IgnoreMember]
		public SourceIdentifier Source
		{
			get
			{
				return this.Identifier;
			}
		}

		// Token: 0x17000078 RID: 120
		// (get) Token: 0x06000B91 RID: 2961 RVA: 0x00034509 File Offset: 0x00032709
		[IgnoreMember]
		public bool IsLocalUser
		{
			get
			{
				return this.Identifier == InputSourceIdentifier.Identifier;
			}
		}

		// Token: 0x06000B92 RID: 2962 RVA: 0x0003451C File Offset: 0x0003271C
		public bool IsChangedFrom(InfoManagerPlayerDetail other)
		{
			return this.ID != other.ID || this.Identifier != other.Identifier || this.MainName != other.MainName || this.SubName != other.SubName || this.Index != other.Index || Math.Abs(this.JoinProgress - other.JoinProgress) > 0.001f || this.Colour != other.Colour || !this.Cosmetics.IsEquivalent(other.Cosmetics);
		}

		// Token: 0x04000A9F RID: 2719
		[Key(0)]
		public int ID;

		// Token: 0x04000AA0 RID: 2720
		[Key(1)]
		public SourceIdentifier Identifier;

		// Token: 0x04000AA1 RID: 2721
		[Key(2)]
		public string MainName;

		// Token: 0x04000AA2 RID: 2722
		[Key(3)]
		public string SubName;

		// Token: 0x04000AA3 RID: 2723
		[Key(4)]
		public int Index;

		// Token: 0x04000AA4 RID: 2724
		[Key(5)]
		public float JoinProgress;

		// Token: 0x04000AA5 RID: 2725
		[Key(6)]
		public Color Colour;

		// Token: 0x04000AA6 RID: 2726
		[Key(7)]
		public DataObjectList Cosmetics;
	}
}
