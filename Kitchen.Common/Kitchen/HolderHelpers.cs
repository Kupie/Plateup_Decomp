using System;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x02000223 RID: 547
	public static class HolderHelpers
	{
		// Token: 0x060006AE RID: 1710 RVA: 0x0001B9F0 File Offset: 0x00019BF0
		public static bool GoHome(EntityManager em, Entity e)
		{
			EntityContext entityContext = new EntityContext(em);
			CHeldBy cheldBy;
			if (!entityContext.Require<CHeldBy>(e, out cheldBy))
			{
				return false;
			}
			if (cheldBy.Holder == Entity.Null)
			{
				return false;
			}
			CHome chome;
			if (!entityContext.Require<CHome>(e, out chome))
			{
				return false;
			}
			if (chome.Holder == Entity.Null || cheldBy.Holder == chome.Holder)
			{
				return false;
			}
			CItemHolder citemHolder;
			if (entityContext.Require<CItemHolder>(chome.Holder, out citemHolder) && citemHolder.HeldItem != Entity.Null && !HolderHelpers.GoHome(em, citemHolder.HeldItem))
			{
				return false;
			}
			entityContext.Set<CItemHolder>(cheldBy.Holder, default(CItemHolder));
			entityContext.Set<CItemHolder>(chome.Holder, e);
			entityContext.Set<CHeldBy>(e, chome.Holder);
			return true;
		}
	}
}
