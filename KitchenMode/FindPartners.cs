using System;
using System.Collections.Generic;
using Unity.Collections;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x020000C3 RID: 195
	public class FindPartners : GameSystemBase
	{
		// Token: 0x0600012C RID: 300 RVA: 0x000077D1 File Offset: 0x000059D1
		protected override void Initialise()
		{
			base.Initialise();
			this.PartnerSeekers = base.GetEntityQuery(new ComponentType[] { typeof(CAutoPartner) });
		}

		// Token: 0x0600012D RID: 301 RVA: 0x00007804 File Offset: 0x00005A04
		protected override void OnUpdate()
		{
			if (this.PartnerSeekers.IsEmpty)
			{
				return;
			}
			using (NativeArray<Entity> nativeArray = this.PartnerSeekers.ToEntityArray(Allocator.Temp))
			{
				using (NativeArray<CAutoPartner> nativeArray2 = this.PartnerSeekers.ToComponentDataArray<CAutoPartner>(Allocator.Temp))
				{
					this._Assigned.Clear();
					this._GroupTypes.Clear();
					foreach (CAutoPartner cautoPartner in nativeArray2)
					{
						this._Assigned.Add(cautoPartner.GroupID);
						this._GroupTypes.Add(cautoPartner.Type);
					}
					foreach (PartnerType partnerType in this._GroupTypes)
					{
						Entity entity = default(Entity);
						foreach (Entity entity2 in nativeArray)
						{
							CAutoPartner cautoPartner2;
							if (base.Require<CAutoPartner>(entity2, out cautoPartner2) && cautoPartner2.Type == partnerType && !(cautoPartner2.Target != default(Entity)))
							{
								if (!(entity == default(Entity)))
								{
									int num = 1;
									for (int i = 1; i < nativeArray2.Length; i++)
									{
										if (!this._Assigned.Contains(i))
										{
											num = i;
											break;
										}
									}
									base.Set<CAutoPartner>(entity2, new CAutoPartner
									{
										Type = cautoPartner2.Type,
										Target = entity,
										GroupID = num
									});
									base.Set<CAutoPartner>(entity, new CAutoPartner
									{
										Type = cautoPartner2.Type,
										Target = entity2,
										GroupID = num
									});
									return;
								}
								entity = entity2;
							}
						}
					}
				}
			}
		}

		// Token: 0x0600012F RID: 303 RVA: 0x00007AAE File Offset: 0x00005CAE
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
		}

		// Token: 0x04000174 RID: 372
		private EntityQuery PartnerSeekers;

		// Token: 0x04000175 RID: 373
		private HashSet<int> _Assigned = new HashSet<int>();

		// Token: 0x04000176 RID: 374
		private HashSet<PartnerType> _GroupTypes = new HashSet<PartnerType>();
	}
}
