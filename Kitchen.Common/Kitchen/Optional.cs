using System;
using MessagePack;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x0200039C RID: 924
	[MessagePackObject(false)]
	public struct Optional<T> where T : struct, IPackSaved
	{
		// Token: 0x06000A99 RID: 2713 RVA: 0x0002E52C File Offset: 0x0002C72C
		public Optional(EntityContext ctx, Entity e)
		{
			this.Exists = ctx.Require<T>(e, out this.Value);
		}

		// Token: 0x06000A9A RID: 2714 RVA: 0x0002E542 File Offset: 0x0002C742
		public void Apply(EntityContext ctx, Entity e)
		{
			if (!this.Exists)
			{
				return;
			}
			ctx.Set<T>(e, this.Value);
		}

		// Token: 0x06000A9B RID: 2715 RVA: 0x0002E55B File Offset: 0x0002C75B
		public void Apply(EntityContext ctx, Entity e, T def)
		{
			if (this.Exists)
			{
				this.Apply(ctx, e);
				return;
			}
			ctx.Set<T>(e, def);
		}

		// Token: 0x04000964 RID: 2404
		[Key(0)]
		public T Value;

		// Token: 0x04000965 RID: 2405
		[Key(1)]
		public bool Exists;
	}
}
