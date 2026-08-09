using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x020004F3 RID: 1267
	public class PerDishPreference : Preference<PerDishPreference.PerDishRecord>
	{
		// Token: 0x170000AF RID: 175
		// (get) Token: 0x06000EDB RID: 3803 RVA: 0x0003F80A File Offset: 0x0003DA0A
		// (set) Token: 0x06000EDC RID: 3804 RVA: 0x000034D0 File Offset: 0x000016D0
		protected override PerDishPreference.PerDishRecord Default
		{
			get
			{
				return new PerDishPreference.PerDishRecord();
			}
			set
			{
			}
		}

		// Token: 0x06000EDD RID: 3805 RVA: 0x0003F811 File Offset: 0x0003DA11
		public PerDishPreference(Pref key, PerDishPreference.PerDishRecord default_value, Action<PerDishPreference.PerDishRecord> action = null)
			: base(key, default_value, action)
		{
		}

		// Token: 0x06000EDE RID: 3806 RVA: 0x0003F81C File Offset: 0x0003DA1C
		public override string SaveAsString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			foreach (KeyValuePair<int, int> keyValuePair in base.Value.Values)
			{
				stringBuilder.Append(string.Format("{0}/{1},", keyValuePair.Key, keyValuePair.Value));
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06000EDF RID: 3807 RVA: 0x0003F8A4 File Offset: 0x0003DAA4
		public override void LoadFromString(string value)
		{
			try
			{
				string[] array = value.Split(new char[] { ',' });
				PerDishPreference.PerDishRecord value2 = base.Value;
				if (value2.Values == null)
				{
					value2.Values = new Dictionary<int, int>();
				}
				base.Value.Values.Clear();
				string[] array2 = array;
				for (int i = 0; i < array2.Length; i++)
				{
					string[] array3 = array2[i].Split(new char[] { '/' });
					if (array3.Length == 2)
					{
						base.Value.SetValueForDish(PerDishPreference.<LoadFromString>g__as_int|6_0(array3[0]), PerDishPreference.<LoadFromString>g__as_int|6_0(array3[1]));
					}
				}
			}
			catch (Exception ex)
			{
				Debug.LogException(ex);
			}
		}

		// Token: 0x06000EE0 RID: 3808 RVA: 0x0003F94C File Offset: 0x0003DB4C
		[CompilerGenerated]
		internal static int <LoadFromString>g__as_int|6_0(string str)
		{
			int num;
			if (int.TryParse(str, out num))
			{
				return num;
			}
			return 0;
		}

		// Token: 0x020004F4 RID: 1268
		public class PerDishRecord
		{
			// Token: 0x06000EE1 RID: 3809 RVA: 0x0003F968 File Offset: 0x0003DB68
			public int ValueForDish(int dish)
			{
				if (this.Values == null)
				{
					return 0;
				}
				int num;
				this.Values.TryGetValue(dish, out num);
				return num;
			}

			// Token: 0x06000EE2 RID: 3810 RVA: 0x0003F98F File Offset: 0x0003DB8F
			public void SetValueForDish(int dish, int value)
			{
				if (this.Values == null)
				{
					this.Values = new Dictionary<int, int>();
				}
				this.Values[dish] = value;
			}

			// Token: 0x04000CAF RID: 3247
			public Dictionary<int, int> Values = new Dictionary<int, int>();
		}
	}
}
