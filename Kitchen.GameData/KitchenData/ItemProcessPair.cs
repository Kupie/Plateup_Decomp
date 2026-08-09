using System;

namespace KitchenData
{
	// Token: 0x02000024 RID: 36
	public readonly struct ItemProcessPair : IEquatable<ItemProcessPair>
	{
		// Token: 0x06000047 RID: 71 RVA: 0x00003A43 File Offset: 0x00001C43
		public ItemProcessPair(int item, int process, bool only_when_wrapped)
		{
			this.Item = item;
			this.Process = process;
			this.OnlyWhenWrapped = only_when_wrapped;
		}

		// Token: 0x06000048 RID: 72 RVA: 0x00003A5A File Offset: 0x00001C5A
		public bool Equals(ItemProcessPair other)
		{
			return this.Item == other.Item && this.Process == other.Process && this.OnlyWhenWrapped == other.OnlyWhenWrapped;
		}

		// Token: 0x06000049 RID: 73 RVA: 0x00003A88 File Offset: 0x00001C88
		public override int GetHashCode()
		{
			return ((-1269987733 * -1521134295 + this.Item.GetHashCode()) * -1521134295 + this.Process.GetHashCode()) * -1521134295 + this.OnlyWhenWrapped.GetHashCode();
		}

		// Token: 0x040000F3 RID: 243
		public readonly int Item;

		// Token: 0x040000F4 RID: 244
		public readonly int Process;

		// Token: 0x040000F5 RID: 245
		public readonly bool OnlyWhenWrapped;
	}
}
