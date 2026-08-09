using System;
using System.Collections.Generic;
using Sirenix.Serialization;
using UnityEngine;

namespace KitchenData
{
	// Token: 0x0200009D RID: 157
	[CreateAssetMenu(fileName = "Popup Text Localisation", menuName = "Kitchen/Localisation/Popup Text")]
	public class PopupTextLocalisation : LocalisationSet<PopupText>
	{
		// Token: 0x060001B9 RID: 441 RVA: 0x00008AEB File Offset: 0x00006CEB
		protected override void InitialiseDefaults()
		{
		}

		// Token: 0x17000058 RID: 88
		public PopupDetails this[PopupType i]
		{
			get
			{
				PopupDetails popupDetails;
				if (this.Text.TryGetValue(i, out popupDetails))
				{
					return popupDetails;
				}
				return default(PopupDetails);
			}
		}

		// Token: 0x17000059 RID: 89
		public PopupDetails this[PopupType i, float f]
		{
			get
			{
				PopupDetails popupDetails;
				if (this.Text.TryGetValue(i, out popupDetails))
				{
					return new PopupDetails
					{
						Title = string.Format(popupDetails.Title, f),
						Description = string.Format(popupDetails.Description, f)
					};
				}
				return default(PopupDetails);
			}
		}

		// Token: 0x060001BC RID: 444 RVA: 0x00008B78 File Offset: 0x00006D78
		public override bool Localise(Locale locale, StringSubstitutor subs)
		{
			if (this.Info == null)
			{
				return false;
			}
			PopupText popupText = this.Info.Get(locale);
			if (popupText == null)
			{
				return false;
			}
			this.Text = new Dictionary<PopupType, PopupDetails>();
			foreach (KeyValuePair<PopupType, PopupDetails> keyValuePair in popupText.Text)
			{
				this.Text.Add(keyValuePair.Key, new PopupDetails
				{
					Title = subs.Parse(keyValuePair.Value.Title),
					Description = subs.Parse(keyValuePair.Value.Description)
				});
			}
			return true;
		}

		// Token: 0x1700005A RID: 90
		// (get) Token: 0x060001BD RID: 445 RVA: 0x00008C40 File Offset: 0x00006E40
		public override LocalisationObject<PopupText> LocalisationInfo
		{
			get
			{
				return this.Info;
			}
		}

		// Token: 0x0400033B RID: 827
		[OdinSerialize]
		public LocalisationObject<PopupText> Info;

		// Token: 0x0400033C RID: 828
		[HideInInspector]
		[NonSerialized]
		public Dictionary<PopupType, PopupDetails> Text;
	}
}
