using System;
using MessagePack;
using Unity.Entities;

namespace Kitchen.Surrogates
{
	// Token: 0x02000002 RID: 2
	[MessagePackObject(false)]
	public struct EntitySurrogate
	{
		// Token: 0x06000001 RID: 1 RVA: 0x00002050 File Offset: 0x00000250
		public static implicit operator Entity(EntitySurrogate v)
		{
			return new Entity
			{
				Index = v.A,
				Version = v.B
			};
		}

		// Token: 0x06000002 RID: 2 RVA: 0x00002080 File Offset: 0x00000280
		public static implicit operator EntitySurrogate(Entity v)
		{
			return new EntitySurrogate
			{
				A = v.Index,
				B = v.Version
			};
		}

		// Token: 0x17000001 RID: 1
		// (get) Token: 0x06000003 RID: 3 RVA: 0x000020B0 File Offset: 0x000002B0
		[IgnoreMember]
		public bool IsNullEntity
		{
			get
			{
				return this.A == 0 && this.B == 0;
			}
		}

		// Token: 0x04000001 RID: 1
		[Key(0)]
		public int A;

		// Token: 0x04000002 RID: 2
		[Key(1)]
		public int B;
	}
}
