using System;
using System.Collections.Generic;
using UnityEngine;

namespace KitchenData
{
	// Token: 0x020000A8 RID: 168
	[CreateAssetMenu(fileName = "Research", menuName = "Kitchen/Research")]
	public class Research : LocalisedGameDataObject<ResearchLocalisation>
	{
		// Token: 0x060001D9 RID: 473 RVA: 0x000090A9 File Offset: 0x000072A9
		protected override void InitialiseDefaults()
		{
			this.RequiredResearch = 1;
			this.EnablesResearchOf = new List<Research>();
			this.RequiresForResearch = new List<Research>();
			this.Rewards = new List<IUpgrade>();
		}

		// Token: 0x060001DA RID: 474 RVA: 0x000090D4 File Offset: 0x000072D4
		public override void SetupForGame()
		{
			if (this.EnablesResearchOf == null)
			{
				this.EnablesResearchOf = new List<Research>();
			}
			if (this.RequiresForResearch == null)
			{
				this.RequiresForResearch = new List<Research>();
			}
			this.EnablesResearchOf.Clear();
			this.RequiresForResearch.Clear();
			if (this.Rewards == null)
			{
				this.Rewards = new List<IUpgrade>();
			}
		}

		// Token: 0x0400036D RID: 877
		public int RequiredResearch;

		// Token: 0x0400036E RID: 878
		public List<IUpgrade> Rewards;

		// Token: 0x0400036F RID: 879
		[HideInInspector]
		public List<Research> EnablesResearchOf;

		// Token: 0x04000370 RID: 880
		[HideInInspector]
		public List<Research> RequiresForResearch;
	}
}
