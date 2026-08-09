using System;
using JetBrains.Annotations;
using KitchenData;
using Unity.Entities;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x02000379 RID: 889
	public struct CCustomerSettings : IComponentData
	{
		// Token: 0x17000032 RID: 50
		public float this[PatienceReason reason]
		{
			get
			{
				return this.Patience[reason];
			}
		}

		// Token: 0x06000A0F RID: 2575 RVA: 0x000288FC File Offset: 0x00026AFC
		public readonly void AddPatience(ref CPatience patience, float seconds, bool allow_over = false)
		{
			PatienceValues patience2 = this.Patience;
			float num = seconds / patience2[patience.Reason];
			patience.RemainingTime += num;
			if (!allow_over)
			{
				patience.RemainingTime = Mathf.Clamp(patience.RemainingTime, 0f, patience.StartTime);
				return;
			}
			patience.StartTime = Mathf.Max(patience.RemainingTime, patience.StartTime);
		}

		// Token: 0x06000A10 RID: 2576 RVA: 0x00028964 File Offset: 0x00026B64
		public readonly float RemainingSeconds(CPatience patience)
		{
			float remainingTime = patience.RemainingTime;
			PatienceValues patience2 = this.Patience;
			return remainingTime * patience2[patience.Reason];
		}

		// Token: 0x06000A11 RID: 2577 RVA: 0x0002898C File Offset: 0x00026B8C
		[Pure]
		public CPatience NewPhase(PatienceReason reason)
		{
			bool flag;
			switch (reason)
			{
			case PatienceReason.Thinking:
				flag = false;
				break;
			case PatienceReason.Eating:
				flag = false;
				break;
			case PatienceReason.Seating:
				flag = true;
				break;
			case PatienceReason.Service:
				flag = true;
				break;
			case PatienceReason.WaitForFood:
				flag = true;
				break;
			case PatienceReason.GetFoodDelivered:
				flag = true;
				break;
			case PatienceReason.Queue:
				flag = false;
				break;
			default:
				flag = false;
				break;
			}
			if (flag)
			{
				return new CPatience(reason, 1f, -1f);
			}
			return new CPatience(reason);
		}

		// Token: 0x04000960 RID: 2400
		public PatienceValues Patience;

		// Token: 0x04000961 RID: 2401
		public PatienceValues BasePatience;

		// Token: 0x04000962 RID: 2402
		public OrderingValues Ordering;

		// Token: 0x04000963 RID: 2403
		public OrderingValues BaseOrdering;
	}
}
