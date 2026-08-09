using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Sirenix.OdinInspector;

namespace KitchenData
{
	// Token: 0x020000FB RID: 251
	public static class EnumHelpers
	{
		// Token: 0x060002A9 RID: 681 RVA: 0x0000B47C File Offset: 0x0000967C
		public static IEnumerable ListFromEnum<T>(Func<T, string> value_lookup = null) where T : Enum
		{
			if (value_lookup == null)
			{
				value_lookup = (T t) => t.ToString("D");
			}
			ValueDropdownList<T> valueDropdownList = new ValueDropdownList<T>();
			string[] names = Enum.GetNames(typeof(T));
			List<T> list = Enum.GetValues(typeof(T)).Cast<T>().ToList<T>();
			for (int i = 0; i < names.Length; i++)
			{
				valueDropdownList.Add(names[i] + " (" + value_lookup(list[i]) + ")", list[i]);
			}
			return valueDropdownList;
		}
	}
}
