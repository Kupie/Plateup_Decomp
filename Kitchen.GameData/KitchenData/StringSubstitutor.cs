using System;
using System.Collections.Generic;

namespace KitchenData
{
	// Token: 0x02000046 RID: 70
	public class StringSubstitutor
	{
		// Token: 0x060000B6 RID: 182 RVA: 0x00005BA8 File Offset: 0x00003DA8
		public void Add(StringSubstitution sub)
		{
			foreach (KeyValuePair<string, string> keyValuePair in sub.Active)
			{
				if (sub.IsPriority)
				{
					this.PrioritySubstitutions.Add(keyValuePair.Key, keyValuePair.Value);
				}
				else
				{
					this.Substitutions.Add(keyValuePair.Key, keyValuePair.Value);
				}
			}
		}

		// Token: 0x060000B7 RID: 183 RVA: 0x00005C30 File Offset: 0x00003E30
		public string Parse(string input)
		{
			if (input == null)
			{
				return "";
			}
			foreach (KeyValuePair<string, string> keyValuePair in this.PrioritySubstitutions)
			{
				input = input.Replace(keyValuePair.Key, keyValuePair.Value);
			}
			foreach (KeyValuePair<string, string> keyValuePair2 in this.Substitutions)
			{
				input = input.Replace(keyValuePair2.Key, keyValuePair2.Value);
			}
			return input;
		}

		// Token: 0x04000158 RID: 344
		public Dictionary<string, string> PrioritySubstitutions = new Dictionary<string, string>();

		// Token: 0x04000159 RID: 345
		public Dictionary<string, string> Substitutions = new Dictionary<string, string>();
	}
}
