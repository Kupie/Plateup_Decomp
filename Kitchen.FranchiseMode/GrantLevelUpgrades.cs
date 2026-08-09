using System;
using System.Collections.Generic;
using System.Linq;
using KitchenData;
using Unity.Collections;
using Unity.Entities;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x0200008B RID: 139
	[UpdateBefore(typeof(GrantUpgrades))]
	public class GrantLevelUpgrades : FranchiseSystem
	{
		// Token: 0x0600019B RID: 411 RVA: 0x0000A554 File Offset: 0x00008754
		protected override void Initialise()
		{
			base.Initialise();
			this.GrantedRewards = base.GetEntityQuery(new ComponentType[] { typeof(CUpgrade) });
			base.RequireSingletonForUpdate<SPlayerLevel>();
		}

		// Token: 0x0600019C RID: 412 RVA: 0x0000A58C File Offset: 0x0000878C
		protected override void OnUpdate()
		{
			int level3 = this._SingletonEntityQuery_SPlayerLevel_5.GetSingleton<SPlayerLevel>().Level;
			NativeArray<CUpgrade> nativeArray = this.GrantedRewards.ToComponentDataArray<CUpgrade>(Allocator.Temp);
			IEnumerable<int> enumerable = nativeArray.Select((CUpgrade e) => e.ID);
			nativeArray.Dispose();
			List<int> list = new List<int>();
			foreach (LevelUpgradeSet levelUpgradeSet in base.Data.Get<LevelUpgradeSet>().ToList<LevelUpgradeSet>())
			{
				int level2;
				int level;
				for (level = 0; level < level3; level = level2 + 1)
				{
					foreach (LevelUpgrade levelUpgrade in levelUpgradeSet.Upgrades.Where((LevelUpgrade u) => u.Level == level + 1))
					{
						if (levelUpgrade.Upgrade != null)
						{
							list.Add(levelUpgrade.Upgrade.ID);
						}
					}
					level2 = level;
				}
			}
			foreach (int num in enumerable)
			{
				list.Remove(num);
			}
			foreach (int num2 in list)
			{
				Debug.Log(string.Format("Granting {0}", num2));
				this.ProvideReward(num2);
			}
		}

		// Token: 0x0600019D RID: 413 RVA: 0x0000A820 File Offset: 0x00008A20
		protected void ProvideReward(int upg)
		{
			Entity entity = base.EntityManager.CreateEntity();
			base.EntityManager.AddComponentData<CPersistThroughSceneChanges>(entity, default(CPersistThroughSceneChanges));
			base.EntityManager.AddComponentData<CUpgrade>(entity, new CUpgrade
			{
				ID = upg,
				IsFromLevel = true
			});
		}

		// Token: 0x0600019F RID: 415 RVA: 0x0000A87E File Offset: 0x00008A7E
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this._SingletonEntityQuery_SPlayerLevel_5 = base.GetEntityQuery(new ComponentType[] { ComponentType.ReadOnly<SPlayerLevel>() });
		}

		// Token: 0x0400015C RID: 348
		private EntityQuery GrantedRewards;

		// Token: 0x0400015D RID: 349
		[ReadOnly]
		private EntityQuery _SingletonEntityQuery_SPlayerLevel_5;
	}
}
