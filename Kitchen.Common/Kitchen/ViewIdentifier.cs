using System;
using MessagePack;

namespace Kitchen
{
	// Token: 0x02000563 RID: 1379
	[MessagePackObject(false)]
	[Serializable]
	public struct ViewIdentifier : IEquatable<ViewIdentifier>
	{
		// Token: 0x170000CB RID: 203
		// (get) Token: 0x0600106F RID: 4207 RVA: 0x00045258 File Offset: 0x00043458
		[IgnoreMember]
		public bool IsNullEntity
		{
			get
			{
				return this.Identifier == 0;
			}
		}

		// Token: 0x06001070 RID: 4208 RVA: 0x00045263 File Offset: 0x00043463
		public bool Equals(ViewIdentifier other)
		{
			return this.Identifier == other.Identifier;
		}

		// Token: 0x06001071 RID: 4209 RVA: 0x00045274 File Offset: 0x00043474
		public override bool Equals(object obj)
		{
			if (obj is ViewIdentifier)
			{
				ViewIdentifier viewIdentifier = (ViewIdentifier)obj;
				return this.Equals(viewIdentifier);
			}
			return false;
		}

		// Token: 0x06001072 RID: 4210 RVA: 0x00045299 File Offset: 0x00043499
		public override int GetHashCode()
		{
			return this.Identifier;
		}

		// Token: 0x06001073 RID: 4211 RVA: 0x000452A1 File Offset: 0x000434A1
		public static bool operator ==(ViewIdentifier left, ViewIdentifier right)
		{
			return left.Equals(right);
		}

		// Token: 0x06001074 RID: 4212 RVA: 0x000452AB File Offset: 0x000434AB
		public static bool operator !=(ViewIdentifier left, ViewIdentifier right)
		{
			return !left.Equals(right);
		}

		// Token: 0x06001075 RID: 4213 RVA: 0x000452B8 File Offset: 0x000434B8
		public static implicit operator ViewIdentifier(CLinkedView lv)
		{
			return lv.Identifier;
		}

		// Token: 0x04000DD1 RID: 3537
		[Key(0)]
		public int Identifier;
	}
}
