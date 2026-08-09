using System;

namespace Kitchen
{
	// Token: 0x020004EB RID: 1259
	public interface IPreference
	{
		// Token: 0x170000AB RID: 171
		// (get) Token: 0x06000EB0 RID: 3760
		Pref Key { get; }

		// Token: 0x06000EB1 RID: 3761
		void Save();

		// Token: 0x06000EB2 RID: 3762
		void Load();

		// Token: 0x06000EB3 RID: 3763
		string SaveAsString();

		// Token: 0x06000EB4 RID: 3764
		void LoadFromString(string value);
	}
}
