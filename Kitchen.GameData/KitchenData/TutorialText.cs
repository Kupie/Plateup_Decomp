using System;
using System.Collections.Generic;
using System.Linq;

namespace KitchenData
{
	// Token: 0x02000047 RID: 71
	public class TutorialText : Localisation
	{
		// Token: 0x060000B9 RID: 185 RVA: 0x00005D10 File Offset: 0x00003F10
		public void CopyKeys(TutorialText other, bool confirm = false)
		{
			this.Text = new Dictionary<TutorialMessage, TutorialDetails>();
			foreach (KeyValuePair<TutorialMessage, TutorialDetails> keyValuePair in other.Text)
			{
				this.Text[keyValuePair.Key] = new TutorialDetails
				{
					Description = "XXX"
				};
			}
		}

		// Token: 0x060000BA RID: 186 RVA: 0x00005D90 File Offset: 0x00003F90
		public override void Export(LocalisationContext context)
		{
			base.SetContext(context);
			foreach (KeyValuePair<TutorialMessage, TutorialDetails> keyValuePair in this.Text)
			{
				context.Add(keyValuePair.Key.ToString(), keyValuePair.Value.Description);
			}
		}

		// Token: 0x060000BB RID: 187 RVA: 0x00005E0C File Offset: 0x0000400C
		public override void Import(LocalisationContext context)
		{
			base.SetContext(context);
			this.Text = new Dictionary<TutorialMessage, TutorialDetails>();
			foreach (TutorialMessage tutorialMessage in Enum.GetValues(typeof(TutorialMessage)).Cast<TutorialMessage>())
			{
				this.Text[tutorialMessage] = new TutorialDetails
				{
					Description = context.Get(tutorialMessage.ToString())
				};
			}
		}

		// Token: 0x0400015A RID: 346
		public Dictionary<TutorialMessage, TutorialDetails> Text;
	}
}
