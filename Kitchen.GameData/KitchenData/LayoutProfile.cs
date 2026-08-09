using System;
using System.Collections.Generic;
using Kitchen.Layouts;
using UnityEngine;

namespace KitchenData
{
	// Token: 0x0200008F RID: 143
	[CreateAssetMenu(fileName = "LayoutProfile", menuName = "Kitchen/Layout Profile", order = 1)]
	public class LayoutProfile : LocalisedGameDataObject<BasicInfo>, IUpgrade
	{
		// Token: 0x0600015B RID: 347 RVA: 0x00007C40 File Offset: 0x00005E40
		protected override void InitialiseDefaults()
		{
			this.RequiredAppliances = new List<GameDataObject>();
		}

		// Token: 0x0600015C RID: 348 RVA: 0x00007C50 File Offset: 0x00005E50
		public override bool Localise(Locale locale, StringSubstitutor subs)
		{
			if (this.Info == null)
			{
				return false;
			}
			BasicInfo basicInfo = this.Info.Get(locale);
			if (basicInfo == null)
			{
				return false;
			}
			this.Name = subs.Parse(basicInfo.Name);
			this.Description = subs.Parse(basicInfo.Description);
			return true;
		}

		// Token: 0x17000038 RID: 56
		// (get) Token: 0x0600015D RID: 349 RVA: 0x00007CA4 File Offset: 0x00005EA4
		int IUpgrade.MaximumUpgradeCount
		{
			get
			{
				return 1;
			}
		}

		// Token: 0x17000039 RID: 57
		// (get) Token: 0x0600015E RID: 350 RVA: 0x00007CA7 File Offset: 0x00005EA7
		string IUpgrade.UpgradeName
		{
			get
			{
				return this.Name;
			}
		}

		// Token: 0x1700003A RID: 58
		// (get) Token: 0x0600015F RID: 351 RVA: 0x00007CAF File Offset: 0x00005EAF
		string IUpgrade.UpgradeDescription
		{
			get
			{
				return this.Description;
			}
		}

		// Token: 0x1700003B RID: 59
		// (get) Token: 0x06000160 RID: 352 RVA: 0x00007CB7 File Offset: 0x00005EB7
		int IUpgrade.ID
		{
			get
			{
				return this.ID;
			}
		}

		// Token: 0x040002F0 RID: 752
		public LayoutGraph Graph;

		// Token: 0x040002F1 RID: 753
		public int MaximumTables = 3;

		// Token: 0x040002F2 RID: 754
		public List<GameDataObject> RequiredAppliances;

		// Token: 0x040002F3 RID: 755
		public GameDataObject Table;

		// Token: 0x040002F4 RID: 756
		public GameDataObject Counter;

		// Token: 0x040002F5 RID: 757
		public Appliance ExternalBin;

		// Token: 0x040002F6 RID: 758
		public Appliance WallPiece;

		// Token: 0x040002F7 RID: 759
		public Appliance InternalWallPiece;

		// Token: 0x040002F8 RID: 760
		public Appliance StreetPiece;

		// Token: 0x040002F9 RID: 761
		public Season FixedRunSeason;

		// Token: 0x040002FA RID: 762
		[HideInInspector]
		[NonSerialized]
		public string Name = "New Layout";

		// Token: 0x040002FB RID: 763
		[HideInInspector]
		[NonSerialized]
		public string Description = "A new layout type for your restaurants!";
	}
}
