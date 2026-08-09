using System;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x020004EC RID: 1260
	public abstract class Preference<T> : IPreference
	{
		// Token: 0x170000AC RID: 172
		// (get) Token: 0x06000EB5 RID: 3765 RVA: 0x0003F155 File Offset: 0x0003D355
		// (set) Token: 0x06000EB6 RID: 3766 RVA: 0x0003F15D File Offset: 0x0003D35D
		public Pref Key { get; protected set; }

		// Token: 0x170000AD RID: 173
		// (get) Token: 0x06000EB7 RID: 3767 RVA: 0x0003F166 File Offset: 0x0003D366
		// (set) Token: 0x06000EB8 RID: 3768 RVA: 0x0003F16E File Offset: 0x0003D36E
		protected virtual T Default { get; set; }

		// Token: 0x170000AE RID: 174
		// (get) Token: 0x06000EB9 RID: 3769 RVA: 0x0003F177 File Offset: 0x0003D377
		// (set) Token: 0x06000EBA RID: 3770 RVA: 0x0003F17F File Offset: 0x0003D37F
		public T Value
		{
			get
			{
				return this._Value;
			}
			set
			{
				this._Value = value;
				this.Apply();
			}
		}

		// Token: 0x06000EBB RID: 3771 RVA: 0x0003F18E File Offset: 0x0003D38E
		public virtual void Save()
		{
			PlayerPrefs.SetString(this.Key, this.SaveAsString());
		}

		// Token: 0x06000EBC RID: 3772 RVA: 0x0003F1A8 File Offset: 0x0003D3A8
		public virtual void Load()
		{
			if (PlayerPrefs.HasKey(this.Key))
			{
				string @string = PlayerPrefs.GetString(this.Key);
				this.LoadFromString(@string);
				return;
			}
			this.Value = this.Default;
		}

		// Token: 0x06000EBD RID: 3773
		public abstract string SaveAsString();

		// Token: 0x06000EBE RID: 3774
		public abstract void LoadFromString(string value);

		// Token: 0x06000EBF RID: 3775 RVA: 0x0003F1EC File Offset: 0x0003D3EC
		public virtual void Apply()
		{
			if (this.ApplyAction != null)
			{
				this.ApplyAction(this._Value);
			}
		}

		// Token: 0x06000EC0 RID: 3776 RVA: 0x0003F207 File Offset: 0x0003D407
		public Preference(Pref key, T default_value, Action<T> action = null)
		{
			this.Key = key;
			this.Default = default_value;
			this._Value = this.Default;
			this.ApplyAction = action;
		}

		// Token: 0x04000CAB RID: 3243
		public Action<T> ApplyAction;

		// Token: 0x04000CAC RID: 3244
		private T _Value;
	}
}
