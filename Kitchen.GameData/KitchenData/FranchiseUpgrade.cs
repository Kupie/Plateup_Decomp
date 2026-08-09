using System;
using System.Collections.Generic;
using KitchenData.Localisations;
using UnityEngine;

namespace KitchenData
{
	// Token: 0x02000078 RID: 120
	[CreateAssetMenu(fileName = "FranchiseUpgrade", menuName = "Kitchen/Upgrades/Franchise")]
	public class FranchiseUpgrade : GenericLocalisation, IUpgrade, IHasPrefab
	{
		// Token: 0x0600010E RID: 270 RVA: 0x0000702C File Offset: 0x0000522C
		protected override void InitialiseDefaults()
		{
			if (this.Upgrades == null)
			{
				this.Upgrades = new List<IFranchiseUpgrade>();
			}
		}

		// Token: 0x1700002C RID: 44
		// (get) Token: 0x0600010F RID: 271 RVA: 0x00007041 File Offset: 0x00005241
		int IUpgrade.MaximumUpgradeCount
		{
			get
			{
				return this.MaximumUpgradeCount;
			}
		}

		// Token: 0x1700002D RID: 45
		// (get) Token: 0x06000110 RID: 272 RVA: 0x00007049 File Offset: 0x00005249
		string IUpgrade.UpgradeName
		{
			get
			{
				return this.Name;
			}
		}

		// Token: 0x1700002E RID: 46
		// (get) Token: 0x06000111 RID: 273 RVA: 0x00007051 File Offset: 0x00005251
		string IUpgrade.UpgradeDescription
		{
			get
			{
				return this.Description;
			}
		}

		// Token: 0x1700002F RID: 47
		// (get) Token: 0x06000112 RID: 274 RVA: 0x00007059 File Offset: 0x00005259
		int IUpgrade.ID
		{
			get
			{
				return this.ID;
			}
		}

		// Token: 0x17000030 RID: 48
		// (get) Token: 0x06000113 RID: 275 RVA: 0x00007061 File Offset: 0x00005261
		GameObject IHasPrefab.Prefab
		{
			get
			{
				return this.Prefab;
			}
		}

		// Token: 0x04000275 RID: 629
		public int MaximumUpgradeCount = 1;

		// Token: 0x04000276 RID: 630
		public List<IFranchiseUpgrade> Upgrades;

		// Token: 0x04000277 RID: 631
		public GameObject Prefab;
	}
}
