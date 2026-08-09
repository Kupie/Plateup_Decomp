using System;
using System.Collections.Generic;
using Unity.Collections;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x020003F5 RID: 1013
	public class SetPlayerProfile : GenericSystemBase
	{
		// Token: 0x06000B50 RID: 2896 RVA: 0x000326A0 File Offset: 0x000308A0
		protected override void Initialise()
		{
			base.Initialise();
			this.SetPlayerProfiles = base.GetEntityQuery(new ComponentType[] { typeof(CSetPlayerProfile) });
			this.Players = base.GetEntityQuery(new ComponentType[]
			{
				typeof(CPlayer),
				typeof(CPlayerColour),
				typeof(CPlayerCosmetics)
			});
			base.RequireForUpdate(this.SetPlayerProfiles);
		}

		// Token: 0x06000B51 RID: 2897 RVA: 0x0003273C File Offset: 0x0003093C
		protected override void OnUpdate()
		{
			using (NativeArray<Entity> nativeArray = this.SetPlayerProfiles.ToEntityArray(Allocator.TempJob))
			{
				using (NativeArray<Entity> nativeArray2 = this.Players.ToEntityArray(Allocator.TempJob))
				{
					this.Seen.Clear();
					foreach (Entity entity in nativeArray)
					{
						CSetPlayerProfile csetPlayerProfile;
						if (base.Require<CSetPlayerProfile>(entity, out csetPlayerProfile))
						{
							if (this.Seen.Contains(csetPlayerProfile.PlayerID))
							{
								base.EntityManager.DestroyEntity(entity);
							}
							else
							{
								this.Seen.Add(csetPlayerProfile.PlayerID);
								foreach (Entity entity2 in nativeArray2)
								{
									CPlayer cplayer;
									if (!base.Require<CPlayer>(entity2, out cplayer))
									{
										return;
									}
									if (csetPlayerProfile.PlayerID == cplayer.ID)
									{
										base.SetComponent<CPlayerColour>(entity2, new CPlayerColour
										{
											Color = csetPlayerProfile.Colour
										});
										base.SetComponent<CPlayerCosmetics>(entity2, new CPlayerCosmetics
										{
											Cosmetics = csetPlayerProfile.Cosmetics
										});
										base.EntityManager.DestroyEntity(entity);
										break;
									}
								}
							}
						}
					}
				}
			}
		}

		// Token: 0x06000B53 RID: 2899 RVA: 0x00002661 File Offset: 0x00000861
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
		}

		// Token: 0x04000A48 RID: 2632
		private EntityQuery SetPlayerProfiles;

		// Token: 0x04000A49 RID: 2633
		private EntityQuery Players;

		// Token: 0x04000A4A RID: 2634
		private HashSet<int> Seen = new HashSet<int>();
	}
}
