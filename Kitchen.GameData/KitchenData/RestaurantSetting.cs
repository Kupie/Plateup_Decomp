using System;
using System.Collections.Generic;
using KitchenData.Localisations;
using UnityEngine;

namespace KitchenData
{
	// Token: 0x020000AD RID: 173
	[CreateAssetMenu(fileName = "Setting", menuName = "Kitchen/Restaurant Setting")]
	public class RestaurantSetting : GenericLocalisation, IUpgrade
	{
		// Token: 0x060001E0 RID: 480 RVA: 0x000091B8 File Offset: 0x000073B8
		protected override void InitialiseDefaults()
		{
			this.Decorators = new List<IDecorationConfiguration>();
		}

		// Token: 0x060001E1 RID: 481 RVA: 0x000091C5 File Offset: 0x000073C5
		public override void SetupFinal()
		{
			base.SetupFinal();
		}

		// Token: 0x17000064 RID: 100
		// (get) Token: 0x060001E2 RID: 482 RVA: 0x000091CD File Offset: 0x000073CD
		int IUpgrade.MaximumUpgradeCount
		{
			get
			{
				return 1;
			}
		}

		// Token: 0x17000065 RID: 101
		// (get) Token: 0x060001E3 RID: 483 RVA: 0x000091D0 File Offset: 0x000073D0
		string IUpgrade.UpgradeName
		{
			get
			{
				return this.Name;
			}
		}

		// Token: 0x17000066 RID: 102
		// (get) Token: 0x060001E4 RID: 484 RVA: 0x000091D8 File Offset: 0x000073D8
		string IUpgrade.UpgradeDescription
		{
			get
			{
				return this.Description;
			}
		}

		// Token: 0x17000067 RID: 103
		// (get) Token: 0x060001E5 RID: 485 RVA: 0x000091E0 File Offset: 0x000073E0
		int IUpgrade.ID
		{
			get
			{
				return this.ID;
			}
		}

		// Token: 0x0400037A RID: 890
		public WeatherMode WeatherMode;

		// Token: 0x0400037B RID: 891
		public List<IDecorationConfiguration> Decorators;

		// Token: 0x0400037C RID: 892
		public UnlockPack UnlockPack;

		// Token: 0x0400037D RID: 893
		public Unlock StartingUnlock;

		// Token: 0x0400037E RID: 894
		public Dish FixedDish;

		// Token: 0x0400037F RID: 895
		public GameObject Prefab;

		// Token: 0x04000380 RID: 896
		public LayoutProfile ForceLayout;

		// Token: 0x04000381 RID: 897
		public bool AlwaysLight;

		// Token: 0x04000382 RID: 898
		public Season FixedRunSeason;
	}
}
