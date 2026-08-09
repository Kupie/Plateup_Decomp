using System;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x0200004E RID: 78
	public class HidePlayers : PostgameSystemBase
	{
		// Token: 0x060000C3 RID: 195 RVA: 0x00007038 File Offset: 0x00005238
		protected override void Initialise()
		{
			base.Initialise();
			this.VisiblePlayers = base.GetEntityQuery(new EntityQueryDesc[] { new QueryHelper().All(new ComponentType[] { typeof(CPlayer) }).None(new ComponentType[] { typeof(CHideView) }) });
		}

		// Token: 0x060000C4 RID: 196 RVA: 0x000070AC File Offset: 0x000052AC
		protected override void OnUpdate()
		{
			base.EntityManager.AddComponent<CHideView>(this.VisiblePlayers);
		}

		// Token: 0x060000C6 RID: 198 RVA: 0x000070CD File Offset: 0x000052CD
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
		}

		// Token: 0x040000EF RID: 239
		private EntityQuery VisiblePlayers;
	}
}
