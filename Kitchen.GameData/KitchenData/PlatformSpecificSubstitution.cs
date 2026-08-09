using System;
using System.Collections.Generic;
using Platforms;
using UnityEngine;

namespace KitchenData
{
	// Token: 0x0200003F RID: 63
	[CreateAssetMenu(menuName = "Kitchen/Strings/Platform Substitution", fileName = "StringSubstitution", order = 0)]
	public class PlatformSpecificSubstitution : StringSubstitution
	{
		// Token: 0x1700000B RID: 11
		// (get) Token: 0x060000A2 RID: 162 RVA: 0x000056FC File Offset: 0x000038FC
		public override bool IsPriority
		{
			get
			{
				return true;
			}
		}

		// Token: 0x1700000C RID: 12
		// (get) Token: 0x060000A3 RID: 163 RVA: 0x00005700 File Offset: 0x00003900
		public override Dictionary<string, string> Active
		{
			get
			{
				Dictionary<string, string> dictionary;
				if (this.PlatformSubstitutions.TryGetValue(PlatformSettings.CurrentPlatformType, out dictionary))
				{
					return dictionary;
				}
				return this.Substitutions;
			}
		}

		// Token: 0x04000152 RID: 338
		public Dictionary<PlatformType, Dictionary<string, string>> PlatformSubstitutions = new Dictionary<PlatformType, Dictionary<string, string>>();
	}
}
