using System;
using CsvHelper.Configuration.Attributes;

namespace KitchenData
{
	// Token: 0x02000096 RID: 150
	public class LocalisationRow
	{
		// Token: 0x17000045 RID: 69
		// (get) Token: 0x0600017E RID: 382 RVA: 0x00008109 File Offset: 0x00006309
		// (set) Token: 0x0600017F RID: 383 RVA: 0x00008111 File Offset: 0x00006311
		[Name("SourceID")]
		public int SourceID { get; set; }

		// Token: 0x17000046 RID: 70
		// (get) Token: 0x06000180 RID: 384 RVA: 0x0000811A File Offset: 0x0000631A
		// (set) Token: 0x06000181 RID: 385 RVA: 0x00008122 File Offset: 0x00006322
		[Name("SourceName")]
		public string SourceName { get; set; }

		// Token: 0x17000047 RID: 71
		// (get) Token: 0x06000182 RID: 386 RVA: 0x0000812B File Offset: 0x0000632B
		// (set) Token: 0x06000183 RID: 387 RVA: 0x00008133 File Offset: 0x00006333
		[Name("Key")]
		public string Key { get; set; }

		// Token: 0x17000048 RID: 72
		// (get) Token: 0x06000184 RID: 388 RVA: 0x0000813C File Offset: 0x0000633C
		// (set) Token: 0x06000185 RID: 389 RVA: 0x00008144 File Offset: 0x00006344
		[Name("English")]
		public string English { get; set; }

		// Token: 0x17000049 RID: 73
		// (get) Token: 0x06000186 RID: 390 RVA: 0x0000814D File Offset: 0x0000634D
		// (set) Token: 0x06000187 RID: 391 RVA: 0x00008155 File Offset: 0x00006355
		[Name("IsChanged")]
		[BooleanFalseValues("")]
		public bool IsChanged { get; set; }

		// Token: 0x1700004A RID: 74
		// (get) Token: 0x06000188 RID: 392 RVA: 0x0000815E File Offset: 0x0000635E
		// (set) Token: 0x06000189 RID: 393 RVA: 0x00008166 File Offset: 0x00006366
		[Name("French")]
		public string French { get; set; }

		// Token: 0x1700004B RID: 75
		// (get) Token: 0x0600018A RID: 394 RVA: 0x0000816F File Offset: 0x0000636F
		// (set) Token: 0x0600018B RID: 395 RVA: 0x00008177 File Offset: 0x00006377
		[Name("German")]
		public string German { get; set; }

		// Token: 0x1700004C RID: 76
		// (get) Token: 0x0600018C RID: 396 RVA: 0x00008180 File Offset: 0x00006380
		// (set) Token: 0x0600018D RID: 397 RVA: 0x00008188 File Offset: 0x00006388
		[Name("Spanish")]
		public string Spanish { get; set; }

		// Token: 0x1700004D RID: 77
		// (get) Token: 0x0600018E RID: 398 RVA: 0x00008191 File Offset: 0x00006391
		// (set) Token: 0x0600018F RID: 399 RVA: 0x00008199 File Offset: 0x00006399
		[Name("Polish")]
		public string Polish { get; set; }

		// Token: 0x1700004E RID: 78
		// (get) Token: 0x06000190 RID: 400 RVA: 0x000081A2 File Offset: 0x000063A2
		// (set) Token: 0x06000191 RID: 401 RVA: 0x000081AA File Offset: 0x000063AA
		[Name("Russian")]
		public string Russian { get; set; }

		// Token: 0x1700004F RID: 79
		// (get) Token: 0x06000192 RID: 402 RVA: 0x000081B3 File Offset: 0x000063B3
		// (set) Token: 0x06000193 RID: 403 RVA: 0x000081BB File Offset: 0x000063BB
		[Name("PortugueseBrazil")]
		public string PortugueseBrazil { get; set; }

		// Token: 0x17000050 RID: 80
		// (get) Token: 0x06000194 RID: 404 RVA: 0x000081C4 File Offset: 0x000063C4
		// (set) Token: 0x06000195 RID: 405 RVA: 0x000081CC File Offset: 0x000063CC
		[Name("Japanese")]
		public string Japanese { get; set; }

		// Token: 0x17000051 RID: 81
		// (get) Token: 0x06000196 RID: 406 RVA: 0x000081D5 File Offset: 0x000063D5
		// (set) Token: 0x06000197 RID: 407 RVA: 0x000081DD File Offset: 0x000063DD
		[Name("ChineseSimplified")]
		public string ChineseSimplified { get; set; }

		// Token: 0x17000052 RID: 82
		// (get) Token: 0x06000198 RID: 408 RVA: 0x000081E6 File Offset: 0x000063E6
		// (set) Token: 0x06000199 RID: 409 RVA: 0x000081EE File Offset: 0x000063EE
		[Name("ChineseTraditional")]
		public string ChineseTraditional { get; set; }

		// Token: 0x17000053 RID: 83
		// (get) Token: 0x0600019A RID: 410 RVA: 0x000081F7 File Offset: 0x000063F7
		// (set) Token: 0x0600019B RID: 411 RVA: 0x000081FF File Offset: 0x000063FF
		[Name("Korean")]
		public string Korean { get; set; }

		// Token: 0x17000054 RID: 84
		// (get) Token: 0x0600019C RID: 412 RVA: 0x00008208 File Offset: 0x00006408
		// (set) Token: 0x0600019D RID: 413 RVA: 0x00008210 File Offset: 0x00006410
		[Name("Turkish")]
		public string Turkish { get; set; }

		// Token: 0x0600019E RID: 414 RVA: 0x00008219 File Offset: 0x00006419
		public ValueTuple<int, string> HashKey()
		{
			return new ValueTuple<int, string>(this.SourceID, this.Key);
		}

		// Token: 0x0600019F RID: 415 RVA: 0x0000822C File Offset: 0x0000642C
		public bool TranslationsEqual(LocalisationRow other)
		{
			return LocalisationRow.NullEqual(this.English, other.English) && LocalisationRow.NullEqual(this.French, other.French) && LocalisationRow.NullEqual(this.German, other.German) && LocalisationRow.NullEqual(this.Spanish, other.Spanish) && LocalisationRow.NullEqual(this.Polish, other.Polish) && LocalisationRow.NullEqual(this.Russian, other.Russian) && LocalisationRow.NullEqual(this.PortugueseBrazil, other.PortugueseBrazil) && LocalisationRow.NullEqual(this.Japanese, other.Japanese) && LocalisationRow.NullEqual(this.ChineseSimplified, other.ChineseSimplified) && LocalisationRow.NullEqual(this.ChineseTraditional, other.ChineseTraditional) && LocalisationRow.NullEqual(this.Korean, other.Korean) && LocalisationRow.NullEqual(this.Turkish, other.Turkish);
		}

		// Token: 0x060001A0 RID: 416 RVA: 0x0000832C File Offset: 0x0000652C
		private static bool NullEqual(string a, string b)
		{
			if (a == null)
			{
				a = "";
			}
			if (b == null)
			{
				b = "";
			}
			return a.Replace("\r\n", "\n").Trim() == b.Replace("\r\n", "\n").Trim();
		}

		// Token: 0x060001A1 RID: 417 RVA: 0x0000837C File Offset: 0x0000657C
		public string Get(Locale l)
		{
			string text;
			switch (l)
			{
			case Locale.Default:
				text = this.English;
				break;
			case Locale.English:
				text = this.English;
				break;
			case Locale.BlankText:
				text = this.English;
				break;
			case Locale.French:
				text = this.French;
				break;
			case Locale.German:
				text = this.German;
				break;
			case Locale.Spanish:
				text = this.Spanish;
				break;
			case Locale.Polish:
				text = this.Polish;
				break;
			case Locale.Russian:
				text = this.Russian;
				break;
			case Locale.PortugueseBrazil:
				text = this.PortugueseBrazil;
				break;
			case Locale.Japanese:
				text = this.Japanese;
				break;
			case Locale.ChineseSimplified:
				text = this.ChineseSimplified;
				break;
			case Locale.ChineseTraditional:
				text = this.ChineseTraditional;
				break;
			case Locale.Korean:
				text = this.Korean;
				break;
			case Locale.Turkish:
				text = this.Turkish;
				break;
			default:
				throw new ArgumentOutOfRangeException("l", l, null);
			}
			return text;
		}

		// Token: 0x060001A2 RID: 418 RVA: 0x00008460 File Offset: 0x00006660
		public void Set(Locale l, string text)
		{
			switch (l)
			{
			case Locale.Default:
				this.English = text;
				return;
			case Locale.English:
				this.English = text;
				return;
			case Locale.BlankText:
				this.English = text;
				return;
			case Locale.French:
				this.French = text;
				return;
			case Locale.German:
				this.German = text;
				return;
			case Locale.Spanish:
				this.Spanish = text;
				return;
			case Locale.Polish:
				this.Polish = text;
				return;
			case Locale.Russian:
				this.Russian = text;
				return;
			case Locale.PortugueseBrazil:
				this.PortugueseBrazil = text;
				return;
			case Locale.Japanese:
				this.Japanese = text;
				return;
			case Locale.ChineseSimplified:
				this.ChineseSimplified = text;
				return;
			case Locale.ChineseTraditional:
				this.ChineseTraditional = text;
				return;
			case Locale.Korean:
				this.Korean = text;
				return;
			case Locale.Turkish:
				this.Turkish = text;
				return;
			default:
				throw new ArgumentOutOfRangeException("l", l, null);
			}
		}

		// Token: 0x060001A3 RID: 419 RVA: 0x0000852E File Offset: 0x0000672E
		public static LocalisationRow CreateEmpty(int id, string name, string key)
		{
			return new LocalisationRow
			{
				SourceID = id,
				SourceName = name,
				Key = key
			};
		}
	}
}
