using System;
using System.Linq;
using System.Runtime.CompilerServices;
using KitchenData;
using Unity.Collections;
using Unity.Entities;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x0200000A RID: 10
	public class CreateCardSelectors : FranchiseBuilderFirstFrameSystem
	{
		// Token: 0x06000017 RID: 23 RVA: 0x00002654 File Offset: 0x00000854
		public static bool ShouldCreateSelector(CEndgameUnlock unlock)
		{
			if (unlock.FromFranchise)
			{
				return false;
			}
			CardType type = unlock.Type;
			return type == CardType.Default || type == CardType.FranchiseTier || type == CardType.HalloweenTrick;
		}

		// Token: 0x06000018 RID: 24 RVA: 0x00002690 File Offset: 0x00000890
		protected override void OnUpdate()
		{
			Entity singletonEntity = this._SingletonEntityQuery_SEndgameStats_0.GetSingletonEntity();
			this._SingletonEntityQuery_SEndgameStats_0.GetSingleton<SEndgameStats>();
			NativeArray<CEndgameUnlock> nativeArray = base.GetBuffer<CEndgameUnlock>(singletonEntity).ToNativeArray(Allocator.Temp);
			CreateCardSelectors.<>c__DisplayClass1_0 CS$<>8__locals1;
			CS$<>8__locals1.card_row_width = Mathf.Min(10, nativeArray.Count(new Func<CEndgameUnlock, bool>(CreateCardSelectors.ShouldCreateSelector)));
			Vector3 vector = new Vector3(0f, 0f, 2f);
			CS$<>8__locals1.p0 = new Vector3(-1f, 0f, 0f) * (float)CS$<>8__locals1.card_row_width;
			CS$<>8__locals1.p1 = new Vector3(0f, 0f, 2f);
			CS$<>8__locals1.p2 = new Vector3(1f, 0f, 0f) * (float)CS$<>8__locals1.card_row_width;
			int num = 0;
			foreach (CEndgameUnlock cendgameUnlock in nativeArray)
			{
				Unlock unlock;
				if (CreateCardSelectors.ShouldCreateSelector(cendgameUnlock) && GameData.Main.TryGet<Unlock>(cendgameUnlock.UnlockID, out unlock, false) && !(unlock.ParentOption != null))
				{
					Vector3 vector2 = (float)(num / 10) * new Vector3(0.5f, 0f, 2f);
					int num2 = num % 10;
					if (CreateCardSelectors.<OnUpdate>g__is_forced_card|1_0(cendgameUnlock))
					{
						this.CreateCardSource(vector + CreateCardSelectors.<OnUpdate>g__bezier|1_1(num2, ref CS$<>8__locals1) + vector2, cendgameUnlock.UnlockID, true, true);
					}
					else
					{
						this.CreateCardSource(vector + CreateCardSelectors.<OnUpdate>g__bezier|1_1(num2, ref CS$<>8__locals1) + vector2, cendgameUnlock.UnlockID, num < 3, false);
					}
					num++;
				}
			}
			nativeArray.Dispose();
		}

		// Token: 0x06000019 RID: 25 RVA: 0x00002924 File Offset: 0x00000B24
		private void CreateCardSource(Vector3 location, int card, bool selected, bool forced_card = false)
		{
			EntityManager entityManager = base.EntityManager;
			Entity entity = entityManager.CreateEntity(new ComponentType[]
			{
				typeof(CCreateAppliance),
				typeof(CPosition),
				typeof(CItemHolder),
				typeof(CPreventItemTransfer),
				typeof(CCardPedestal),
				typeof(CMaintainInView)
			});
			entityManager.SetComponentData<CCreateAppliance>(entity, new CCreateAppliance
			{
				ID = AssetReference.CardSelector
			});
			entityManager.SetComponentData<CPosition>(entity, new CPosition(location));
			entityManager.SetComponentData<CMaintainInView>(entity, new CMaintainInView
			{
				Radius = 3f
			});
			entityManager.SetComponentData<CCardPedestal>(entity, new CCardPedestal
			{
				IsForcedCard = forced_card,
				CardID = card,
				IsSelected = selected
			});
		}

		// Token: 0x0600001B RID: 27 RVA: 0x00002A45 File Offset: 0x00000C45
		[CompilerGenerated]
		internal static bool <OnUpdate>g__is_forced_card|1_0(CEndgameUnlock unlock)
		{
			return unlock.Type == CardType.FranchiseTier;
		}

		// Token: 0x0600001C RID: 28 RVA: 0x00002A50 File Offset: 0x00000C50
		[CompilerGenerated]
		internal static Vector3 <OnUpdate>g__bezier|1_1(int index, ref CreateCardSelectors.<>c__DisplayClass1_0 A_1)
		{
			if (A_1.card_row_width == 1)
			{
				return Vector3.zero;
			}
			float num = (float)index / (float)(A_1.card_row_width - 1);
			float num2 = 1f - num;
			return num2 * (num2 * A_1.p0 + num * A_1.p1) + num * (num2 * A_1.p1 + num * A_1.p2);
		}

		// Token: 0x0600001D RID: 29 RVA: 0x00002ACC File Offset: 0x00000CCC
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this._SingletonEntityQuery_SEndgameStats_0 = base.GetEntityQuery(new ComponentType[] { ComponentType.ReadOnly<SEndgameStats>() });
		}

		// Token: 0x0400001E RID: 30
		[ReadOnly]
		private EntityQuery _SingletonEntityQuery_SEndgameStats_0;
	}
}
