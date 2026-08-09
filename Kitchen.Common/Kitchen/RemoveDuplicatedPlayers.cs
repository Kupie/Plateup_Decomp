using System;
using System.Collections.Generic;
using Controllers;
using Kitchen.NetworkSupport;
using Unity.Collections;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x020003F2 RID: 1010
	public class RemoveDuplicatedPlayers : GenericSystemBase
	{
		// Token: 0x06000B48 RID: 2888 RVA: 0x0003240C File Offset: 0x0003060C
		protected override void Initialise()
		{
			base.Initialise();
			this.Players = base.GetEntityQuery(new ComponentType[] { typeof(CPlayer) });
		}

		// Token: 0x06000B49 RID: 2889 RVA: 0x0003243C File Offset: 0x0003063C
		protected override void OnUpdate()
		{
			using (NativeArray<CPlayer> nativeArray = this.Players.ToComponentDataArray<CPlayer>(Allocator.Temp))
			{
				using (NativeArray<Entity> nativeArray2 = this.Players.ToEntityArray(Allocator.Temp))
				{
					this.SeenIDs.Clear();
					for (int i = 0; i < nativeArray.Length; i++)
					{
						CPlayer cplayer = nativeArray[i];
						if (this.SeenIDs.Contains(cplayer.ID))
						{
							EventLog.Session.Report<SessionEvent>(SessionEvent.DuplicatePlayersFound, string.Format("{0}, local: {1}", cplayer.ID, cplayer.InputSource == InputSourceIdentifier.Identifier));
							Entity entity = base.EntityManager.CreateEntity(new ComponentType[] { typeof(CDisconnectPlayerEvent) });
							base.EntityManager.SetComponentData<CDisconnectPlayerEvent>(entity, new CDisconnectPlayerEvent
							{
								Player = nativeArray2[i]
							});
						}
						this.SeenIDs.Add(cplayer.ID);
					}
				}
			}
		}

		// Token: 0x06000B4B RID: 2891 RVA: 0x00002661 File Offset: 0x00000861
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
		}

		// Token: 0x04000A42 RID: 2626
		private EntityQuery Players;

		// Token: 0x04000A43 RID: 2627
		private HashSet<int> SeenIDs = new HashSet<int>();
	}
}
