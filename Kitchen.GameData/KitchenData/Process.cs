using System;
using UnityEngine;

namespace KitchenData
{
	// Token: 0x020000A7 RID: 167
	[CreateAssetMenu(fileName = "Process", menuName = "Kitchen/Process")]
	public class Process : GameDataObject
	{
		// Token: 0x060001D6 RID: 470 RVA: 0x00009054 File Offset: 0x00007254
		protected override void InitialiseDefaults()
		{
		}

		// Token: 0x060001D7 RID: 471 RVA: 0x00009058 File Offset: 0x00007258
		public override bool Localise(Locale locale, StringSubstitutor subs)
		{
			if (this.Info == null)
			{
				return false;
			}
			ProcessInfo processInfo = this.Info.Get(locale);
			this.Icon = subs.Parse(processInfo.Icon);
			return true;
		}

		// Token: 0x04000363 RID: 867
		public GameDataObject BasicEnablingAppliance;

		// Token: 0x04000364 RID: 868
		public int EnablingApplianceCount = 1;

		// Token: 0x04000365 RID: 869
		public Process IsPseudoprocessFor;

		// Token: 0x04000366 RID: 870
		public Process IsCounteractedBy;

		// Token: 0x04000367 RID: 871
		public bool CanObfuscateProgress;

		// Token: 0x04000368 RID: 872
		public bool ReverseProgressBar;

		// Token: 0x04000369 RID: 873
		public bool DrawBadProcessAsMinor;

		// Token: 0x0400036A RID: 874
		public ProcessColourSet OverrideProgressColour;

		// Token: 0x0400036B RID: 875
		[HideInInspector]
		[NonSerialized]
		public string Icon = "!";

		// Token: 0x0400036C RID: 876
		public LocalisationObject<ProcessInfo> Info;
	}
}
