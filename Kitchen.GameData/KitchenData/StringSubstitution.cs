using System;
using System.Collections.Generic;
using UnityEngine;

namespace KitchenData
{
	// Token: 0x02000045 RID: 69
	[CreateAssetMenu(menuName = "Kitchen/Strings/Substitution", fileName = "StringSubstitution", order = 0)]
	public class StringSubstitution : KitchenObject
	{
		// Token: 0x1700000D RID: 13
		// (get) Token: 0x060000B2 RID: 178 RVA: 0x00005B70 File Offset: 0x00003D70
		public virtual bool IsPriority
		{
			get
			{
				return false;
			}
		}

		// Token: 0x1700000E RID: 14
		// (get) Token: 0x060000B3 RID: 179 RVA: 0x00005B73 File Offset: 0x00003D73
		public virtual Dictionary<string, string> Active
		{
			get
			{
				return this.Substitutions;
			}
		}

		// Token: 0x060000B4 RID: 180 RVA: 0x00005B7B File Offset: 0x00003D7B
		public void AddEscape()
		{
			this.Substitutions.Add("\\n", "\n");
		}

		// Token: 0x04000157 RID: 343
		public Dictionary<string, string> Substitutions = new Dictionary<string, string>();
	}
}
