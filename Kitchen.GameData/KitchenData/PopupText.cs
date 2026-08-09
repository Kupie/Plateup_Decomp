using System;
using System.Collections.Generic;
using System.Linq;

namespace KitchenData
{
	// Token: 0x02000040 RID: 64
	public class PopupText : Localisation
	{
		// Token: 0x060000A5 RID: 165 RVA: 0x0000573C File Offset: 0x0000393C
		public void CopyKeys(PopupText other, bool confirm = false)
		{
			this.Text = new Dictionary<PopupType, PopupDetails>();
			foreach (KeyValuePair<PopupType, PopupDetails> keyValuePair in other.Text)
			{
				this.Text[keyValuePair.Key] = new PopupDetails
				{
					Title = "XXX",
					Description = "XXX"
				};
			}
		}

		// Token: 0x060000A6 RID: 166 RVA: 0x000057C8 File Offset: 0x000039C8
		public override void Export(LocalisationContext context)
		{
			base.SetContext(context);
			foreach (KeyValuePair<PopupType, PopupDetails> keyValuePair in this.Text)
			{
				context.Add(keyValuePair.Key.ToString() + "/TITLE", keyValuePair.Value.Title);
				context.Add(keyValuePair.Key.ToString() + "/DESCRIPTION", keyValuePair.Value.Description);
			}
		}

		// Token: 0x060000A7 RID: 167 RVA: 0x00005880 File Offset: 0x00003A80
		public override void Import(LocalisationContext context)
		{
			base.SetContext(context);
			this.Text = new Dictionary<PopupType, PopupDetails>();
			foreach (PopupType popupType in Enum.GetValues(typeof(PopupType)).Cast<PopupType>())
			{
				this.Text[popupType] = new PopupDetails
				{
					Title = context.Get(popupType.ToString() + "/TITLE"),
					Description = context.Get(popupType.ToString() + "/DESCRIPTION")
				};
			}
		}

		// Token: 0x04000153 RID: 339
		public Dictionary<PopupType, PopupDetails> Text;
	}
}
