using System;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x02000005 RID: 5
	public class ShowPlayers : PostgameCleanupSystem
	{
		// Token: 0x06000005 RID: 5 RVA: 0x00002544 File Offset: 0x00000744
		protected override void Initialise()
		{
			base.Initialise();
			this.Players = base.GetEntityQuery(new ComponentType[]
			{
				typeof(CPlayer),
				typeof(CHideView)
			});
		}

		// Token: 0x06000006 RID: 6 RVA: 0x00002598 File Offset: 0x00000798
		protected override void OnUpdate()
		{
			base.EntityManager.RemoveComponent<CHideView>(this.Players);
		}

		// Token: 0x06000008 RID: 8 RVA: 0x000025B9 File Offset: 0x000007B9
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
		}

		// Token: 0x04000007 RID: 7
		private EntityQuery Players;
	}
}
