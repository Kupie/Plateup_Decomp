using System;
using System.Collections.Generic;
using UnityEngine;

namespace KitchenData
{
	// Token: 0x02000097 RID: 151
	public class LocalisationContext
	{
		// Token: 0x060001A5 RID: 421 RVA: 0x00008552 File Offset: 0x00006752
		public void BeginTrackingScope()
		{
			this.ImportedRows.Clear();
		}

		// Token: 0x060001A6 RID: 422 RVA: 0x00008560 File Offset: 0x00006760
		public void EndTrackingScope()
		{
			List<LocalisationRow> list = new List<LocalisationRow>(this.Rows);
			list.RemoveAll((LocalisationRow e) => this.ImportedRows.Contains(e));
			if (list.Count > 0)
			{
				Debug.LogError(string.Format("Localisation import had {0} missing key(s)", list.Count));
				for (int i = 0; i < list.Count; i++)
				{
					LocalisationRow localisationRow = list[i];
					Debug.LogError(string.Format(" -> [{0}/{1}] {2}/{3}: {4}", new object[] { i, list.Count, localisationRow.SourceID, localisationRow.Key, localisationRow.English }));
				}
				return;
			}
			Debug.LogWarning("All keys imported");
		}

		// Token: 0x060001A7 RID: 423 RVA: 0x00008622 File Offset: 0x00006822
		public LocalisationContext(List<LocalisationRow> rows, GameDataConstructor constructor, List<Locale> locales)
		{
			this.Rows = rows;
			this.Constructor = constructor;
			this.Locales = locales;
		}

		// Token: 0x060001A8 RID: 424 RVA: 0x0000864C File Offset: 0x0000684C
		public void Add(string key, string value)
		{
			foreach (LocalisationRow localisationRow in this.Rows)
			{
				if (localisationRow.SourceID == this.CurrentSourceID && !(key != localisationRow.Key))
				{
					localisationRow.Set(this.CurrentLocale, value);
					return;
				}
			}
			LocalisationRow localisationRow2 = LocalisationRow.CreateEmpty(this.CurrentSourceID, this.CurrentSourceName, key);
			localisationRow2.Set(this.CurrentLocale, value);
			this.Rows.Add(localisationRow2);
		}

		// Token: 0x060001A9 RID: 425 RVA: 0x000086F0 File Offset: 0x000068F0
		public string Get(string key)
		{
			foreach (LocalisationRow localisationRow in this.Rows)
			{
				if (localisationRow.SourceID == this.CurrentSourceID && !(key != localisationRow.Key))
				{
					this.ImportedRows.Add(localisationRow);
					return localisationRow.Get(this.CurrentLocale);
				}
			}
			return "";
		}

		// Token: 0x060001AA RID: 426 RVA: 0x0000877C File Offset: 0x0000697C
		public void GetAll(Dictionary<string, string> result)
		{
			foreach (LocalisationRow localisationRow in this.Rows)
			{
				if (localisationRow.SourceID == this.CurrentSourceID)
				{
					if (result.ContainsKey(localisationRow.Key))
					{
						Debug.LogWarning(string.Format("Found duplicate key for {0} ({1} - {2})", localisationRow.Key, this.CurrentSourceName, this.CurrentSourceID));
					}
					else
					{
						this.ImportedRows.Add(localisationRow);
						result.Add(localisationRow.Key, localisationRow.Get(this.CurrentLocale));
					}
				}
			}
		}

		// Token: 0x060001AB RID: 427 RVA: 0x00008834 File Offset: 0x00006A34
		public int GetMaxSubKeys(string key_start)
		{
			int num = -1;
			foreach (LocalisationRow localisationRow in this.Rows)
			{
				if (localisationRow.SourceID == this.CurrentSourceID && localisationRow.Key.StartsWith(key_start))
				{
					num = Mathf.Max(int.Parse(localisationRow.Key.Split(new char[] { '/' })[1]), num);
				}
			}
			return num + 1;
		}

		// Token: 0x0400031F RID: 799
		public int CurrentSourceID;

		// Token: 0x04000320 RID: 800
		public string CurrentSourceName;

		// Token: 0x04000321 RID: 801
		public Locale CurrentLocale;

		// Token: 0x04000322 RID: 802
		public List<Locale> Locales;

		// Token: 0x04000323 RID: 803
		public List<LocalisationRow> Rows;

		// Token: 0x04000324 RID: 804
		public GameDataConstructor Constructor;

		// Token: 0x04000325 RID: 805
		public HashSet<LocalisationRow> ImportedRows = new HashSet<LocalisationRow>();
	}
}
