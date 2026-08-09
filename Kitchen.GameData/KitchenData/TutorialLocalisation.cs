using System;
using System.Collections.Generic;
using Sirenix.Serialization;
using UnityEngine;

namespace KitchenData
{
	// Token: 0x020000A3 RID: 163
	[CreateAssetMenu(fileName = "Tutorial Text Localisation", menuName = "Kitchen/Localisation/Tutorial Text")]
	public class TutorialLocalisation : LocalisationSet<TutorialText>
	{
		// Token: 0x060001CF RID: 463 RVA: 0x00008F58 File Offset: 0x00007158
		protected override void InitialiseDefaults()
		{
		}

		// Token: 0x17000061 RID: 97
		public TutorialDetails this[TutorialMessage i]
		{
			get
			{
				TutorialDetails tutorialDetails;
				if (this.Text.TryGetValue(i, out tutorialDetails))
				{
					return tutorialDetails;
				}
				return default(TutorialDetails);
			}
		}

		// Token: 0x060001D1 RID: 465 RVA: 0x00008F84 File Offset: 0x00007184
		public override bool Localise(Locale locale, StringSubstitutor subs)
		{
			if (this.Info == null)
			{
				return false;
			}
			TutorialText tutorialText = this.Info.Get(locale);
			if (tutorialText == null)
			{
				return false;
			}
			this.Text = new Dictionary<TutorialMessage, TutorialDetails>();
			foreach (KeyValuePair<TutorialMessage, TutorialDetails> keyValuePair in tutorialText.Text)
			{
				this.Text.Add(keyValuePair.Key, new TutorialDetails
				{
					Description = subs.Parse(keyValuePair.Value.Description)
				});
			}
			return true;
		}

		// Token: 0x17000062 RID: 98
		// (get) Token: 0x060001D2 RID: 466 RVA: 0x00009034 File Offset: 0x00007234
		public override LocalisationObject<TutorialText> LocalisationInfo
		{
			get
			{
				return this.Info;
			}
		}

		// Token: 0x0400035E RID: 862
		[OdinSerialize]
		public LocalisationObject<TutorialText> Info;

		// Token: 0x0400035F RID: 863
		[HideInInspector]
		[NonSerialized]
		public Dictionary<TutorialMessage, TutorialDetails> Text;
	}
}
