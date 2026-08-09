using System;
using Unity.Collections;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x020003F3 RID: 1011
	public class RemovePlayers : GenericSystemBase
	{
		// Token: 0x06000B4C RID: 2892 RVA: 0x000325AF File Offset: 0x000307AF
		protected override void Initialise()
		{
			base.Initialise();
			this.DisconnectPlayers = base.GetEntityQuery(new ComponentType[] { typeof(CDisconnectPlayerEvent) });
		}

		// Token: 0x06000B4D RID: 2893 RVA: 0x000325E0 File Offset: 0x000307E0
		protected override void OnUpdate()
		{
			NativeArray<CDisconnectPlayerEvent> nativeArray = this.DisconnectPlayers.ToComponentDataArray<CDisconnectPlayerEvent>(Allocator.Temp);
			foreach (CDisconnectPlayerEvent cdisconnectPlayerEvent in nativeArray)
			{
				CItemHolder citemHolder;
				if (base.EntityManager.RequireComponent(cdisconnectPlayerEvent.Player, out citemHolder) && base.HasComponent<CHeldBy>(citemHolder.HeldItem))
				{
					base.EntityManager.AddComponent<CReturnItem>(citemHolder.HeldItem);
				}
				base.EntityManager.DestroyEntity(cdisconnectPlayerEvent.Player);
			}
			base.EntityManager.DestroyEntity(this.DisconnectPlayers);
			nativeArray.Dispose();
		}

		// Token: 0x06000B4F RID: 2895 RVA: 0x00002661 File Offset: 0x00000861
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
		}

		// Token: 0x04000A44 RID: 2628
		private EntityQuery DisconnectPlayers;
	}
}
