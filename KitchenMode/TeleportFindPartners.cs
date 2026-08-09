using System;
using System.Collections.Generic;
using Unity.Collections;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x020000D8 RID: 216
	public class TeleportFindPartners : GameSystemBase
	{
		// Token: 0x06000180 RID: 384 RVA: 0x00009F3C File Offset: 0x0000813C
		protected override void Initialise()
		{
			base.Initialise();
			this.Teleporters = base.GetEntityQuery(new ComponentType[]
			{
				typeof(CConveyTeleport),
				typeof(CItemHolder)
			});
		}

		// Token: 0x06000181 RID: 385 RVA: 0x00009F90 File Offset: 0x00008190
		protected override void OnUpdate()
		{
			if (this.Teleporters.IsEmpty)
			{
				return;
			}
			using (NativeArray<Entity> nativeArray = this.Teleporters.ToEntityArray(Allocator.Temp))
			{
				using (NativeArray<CConveyTeleport> nativeArray2 = this.Teleporters.ToComponentDataArray<CConveyTeleport>(Allocator.Temp))
				{
					this.TempAssigned.Clear();
					foreach (CConveyTeleport cconveyTeleport in nativeArray2)
					{
						this.TempAssigned.Add(cconveyTeleport.GroupID);
					}
					Entity entity = default(Entity);
					foreach (Entity entity2 in nativeArray)
					{
						CConveyTeleport cconveyTeleport2;
						if (base.Require<CConveyTeleport>(entity2, out cconveyTeleport2) && !(cconveyTeleport2.Target != default(Entity)))
						{
							if (!(entity == default(Entity)))
							{
								int num = 1;
								for (int i = 1; i < nativeArray2.Length; i++)
								{
									if (!this.TempAssigned.Contains(i))
									{
										num = i;
										break;
									}
								}
								base.Set<CConveyTeleport>(entity2, new CConveyTeleport
								{
									Target = entity,
									GroupID = num
								});
								base.Set<CConveyTeleport>(entity, new CConveyTeleport
								{
									Target = entity2,
									GroupID = num
								});
								break;
							}
							entity = entity2;
						}
					}
				}
			}
		}

		// Token: 0x06000183 RID: 387 RVA: 0x00007AAE File Offset: 0x00005CAE
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
		}

		// Token: 0x040001BB RID: 443
		private EntityQuery Teleporters;

		// Token: 0x040001BC RID: 444
		private HashSet<int> TempAssigned = new HashSet<int>();
	}
}
