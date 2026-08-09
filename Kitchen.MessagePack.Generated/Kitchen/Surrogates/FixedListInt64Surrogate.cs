using System;
using MessagePack;
using Unity.Collections;

namespace Kitchen.Surrogates
{
	// Token: 0x02000003 RID: 3
	[MessagePackObject(false)]
	public struct FixedListInt64Surrogate
	{
		// Token: 0x06000004 RID: 4 RVA: 0x000020C8 File Offset: 0x000002C8
		public static implicit operator FixedListInt64Surrogate(FixedListInt64 v)
		{
			return new FixedListInt64Surrogate
			{
				Data = v.ToArray()
			};
		}

		// Token: 0x06000005 RID: 5 RVA: 0x000020EC File Offset: 0x000002EC
		public static implicit operator FixedListInt64(FixedListInt64Surrogate v)
		{
			FixedListInt64 fixedListInt = default(FixedListInt64);
			foreach (int num in v.Data)
			{
				fixedListInt.Add(in num);
			}
			return fixedListInt;
		}

		// Token: 0x04000003 RID: 3
		[Key(0)]
		public int[] Data;
	}
}
