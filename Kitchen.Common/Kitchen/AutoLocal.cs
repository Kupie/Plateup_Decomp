using System;
using KitchenData;
using KitchenData.Localisations;
using TMPro;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x02000186 RID: 390
	[RequireComponent(typeof(TextMeshPro))]
	public class AutoLocal : MonoBehaviour
	{
		// Token: 0x17000041 RID: 65
		// (get) Token: 0x06000512 RID: 1298 RVA: 0x000151C8 File Offset: 0x000133C8
		private TextMeshPro Target
		{
			get
			{
				if (this._Target != null)
				{
					return this._Target;
				}
				try
				{
					this._Target = base.GetComponent<TextMeshPro>();
					if (this._Target == null)
					{
						return null;
					}
				}
				catch (Exception ex)
				{
					Debug.LogWarning(string.Format("{0} {1}", base.gameObject.GetGameObjectPath(), ex));
				}
				return this._Target;
			}
		}

		// Token: 0x06000513 RID: 1299 RVA: 0x00015244 File Offset: 0x00013444
		private void Awake()
		{
			this.Set(this.Localisation);
		}

		// Token: 0x06000514 RID: 1300 RVA: 0x00015252 File Offset: 0x00013452
		public void SetColour(Color colour)
		{
			if (this.Target)
			{
				this.Target.color = colour;
			}
		}

		// Token: 0x06000515 RID: 1301 RVA: 0x00015270 File Offset: 0x00013470
		public void Set(GenericLocalisation localisation)
		{
			if (localisation == null)
			{
				return;
			}
			this.Localisation = localisation;
			try
			{
				if (!(this.Target == null))
				{
					TextMeshPro target = this.Target;
					AutoLocal.LocalisationType type = this.Type;
					string text;
					if (type != AutoLocal.LocalisationType.Name)
					{
						if (type != AutoLocal.LocalisationType.Description)
						{
							text = this.Target.text;
						}
						else
						{
							text = this.Localisation.Description;
						}
					}
					else
					{
						text = this.Localisation.Name;
					}
					target.text = text;
				}
			}
			catch (Exception ex)
			{
				Debug.LogWarning(string.Format("{0} {1}", base.gameObject.GetGameObjectPath(), ex));
			}
		}

		// Token: 0x06000516 RID: 1302 RVA: 0x00015314 File Offset: 0x00013514
		public void Set(GenericLocalisationStruct localisation)
		{
			try
			{
				if (!(this.Target == null))
				{
					TextMeshPro target = this.Target;
					AutoLocal.LocalisationType type = this.Type;
					string text;
					if (type != AutoLocal.LocalisationType.Name)
					{
						if (type != AutoLocal.LocalisationType.Description)
						{
							text = this.Target.text;
						}
						else
						{
							text = localisation.Description;
						}
					}
					else
					{
						text = localisation.Name;
					}
					target.text = text;
				}
			}
			catch (Exception ex)
			{
				Debug.LogWarning(string.Format("{0}", ex));
			}
		}

		// Token: 0x0400045D RID: 1117
		public AutoLocal.LocalisationType Type;

		// Token: 0x0400045E RID: 1118
		public GenericLocalisation Localisation;

		// Token: 0x0400045F RID: 1119
		private TextMeshPro _Target;

		// Token: 0x02000187 RID: 391
		public enum LocalisationType
		{
			// Token: 0x04000461 RID: 1121
			Name,
			// Token: 0x04000462 RID: 1122
			Description
		}
	}
}
