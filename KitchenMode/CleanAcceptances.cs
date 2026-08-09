using System;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x0200041A RID: 1050
	[UpdateInGroup(typeof(PostResolveSatisfactionsGroup), OrderLast = true)]
	public class CleanAcceptances : GameSystemBase
	{
		// Token: 0x06000B87 RID: 2951 RVA: 0x0002FFE4 File Offset: 0x0002E1E4
		protected override void Initialise()
		{
			this.Acceptances = base.GetEntityQuery(new EntityQueryDesc[] { new QueryHelper().Any(new ComponentType[] { typeof(COrderAcceptance) }).None(new ComponentType[] { typeof(CItemTransferAccept) }) });
		}

		// Token: 0x06000B88 RID: 2952 RVA: 0x00030054 File Offset: 0x0002E254
		protected override void OnUpdate()
		{
			base.EntityManager.DestroyEntity(this.Acceptances);
		}

		// Token: 0x06000B8A RID: 2954 RVA: 0x00007AAE File Offset: 0x00005CAE
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
		}

		// Token: 0x04000B09 RID: 2825
		private EntityQuery Acceptances;
	}
}
