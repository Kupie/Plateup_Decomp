using System;
using System.Collections.Generic;
using KitchenData;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x0200018A RID: 394
	public class LocalisationSpecific : MonoBehaviour
	{
		// Token: 0x0600052C RID: 1324 RVA: 0x00015AA0 File Offset: 0x00013CA0
		private void Awake()
		{
			base.gameObject.SetActive(this.Inverted != this.ShowIfAny.Contains(Localisation.CurrentLocale));
		}

		// Token: 0x04000472 RID: 1138
		public List<Locale> ShowIfAny = new List<Locale>();

		// Token: 0x04000473 RID: 1139
		public bool Inverted;
	}
}
