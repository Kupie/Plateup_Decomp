using System;
using System.Collections.Generic;

namespace Kitchen
{
	// Token: 0x02000159 RID: 345
	public class Option<T>
	{
		// Token: 0x1400000A RID: 10
		// (add) Token: 0x0600041F RID: 1055 RVA: 0x00011070 File Offset: 0x0000F270
		// (remove) Token: 0x06000420 RID: 1056 RVA: 0x000110A8 File Offset: 0x0000F2A8
		public event EventHandler<T> OnChanged = delegate
		{
		};

		// Token: 0x06000421 RID: 1057 RVA: 0x000110E0 File Offset: 0x0000F2E0
		public Option(List<T> values, T current, List<string> names, Func<T, T, float> comparer = null)
		{
			if (comparer == null)
			{
				comparer = (T a, T b) => (float)(a.Equals(b) ? 0 : 1);
			}
			this.Options = values;
			this.Comparer = comparer;
			this.Names = names;
			this.Chosen = this.GetBestIndex(current);
		}

		// Token: 0x06000422 RID: 1058 RVA: 0x00011160 File Offset: 0x0000F360
		public void SetOptions(List<T> values, List<string> names)
		{
			T t;
			if (this.TryGetChosen(out t))
			{
				this.Options = values;
				this.SetChosen(this.GetBestIndex(t));
			}
			else
			{
				this.Options = values;
				this.SetChosen(0);
			}
			this.Names = names;
		}

		// Token: 0x06000423 RID: 1059 RVA: 0x000111A4 File Offset: 0x0000F3A4
		public int GetBestIndex(T value)
		{
			int num = 0;
			float num2 = 99999f;
			for (int i = 0; i < this.Options.Count; i++)
			{
				T t = this.Options[i];
				float num3 = this.Comparer(value, t);
				if (num3 < num2)
				{
					num = i;
					num2 = num3;
				}
			}
			return num;
		}

		// Token: 0x06000424 RID: 1060 RVA: 0x000111F8 File Offset: 0x0000F3F8
		public T GetOption(int index)
		{
			if (index < 0 || index >= this.Options.Count)
			{
				return default(T);
			}
			return this.Options[index];
		}

		// Token: 0x1700002E RID: 46
		// (get) Token: 0x06000425 RID: 1061 RVA: 0x0001122D File Offset: 0x0000F42D
		public bool IsValidChoice
		{
			get
			{
				return this.Chosen >= 0 && this.Chosen < this.Options.Count;
			}
		}

		// Token: 0x06000426 RID: 1062 RVA: 0x0001124D File Offset: 0x0000F44D
		public bool IsValidIndex(int i)
		{
			return i >= 0 && i < this.Options.Count;
		}

		// Token: 0x06000427 RID: 1063 RVA: 0x00011263 File Offset: 0x0000F463
		public bool TryGetChosen(out T value)
		{
			if (this.IsValidChoice)
			{
				value = this.Options[this.Chosen];
				return true;
			}
			value = default(T);
			return false;
		}

		// Token: 0x06000428 RID: 1064 RVA: 0x00011290 File Offset: 0x0000F490
		public T GetOrDefault(T def)
		{
			T t;
			if (this.TryGetChosen(out t))
			{
				return t;
			}
			return def;
		}

		// Token: 0x06000429 RID: 1065 RVA: 0x000112AA File Offset: 0x0000F4AA
		public void SetChosen(int new_value)
		{
			if (new_value >= 0 && new_value < this.Options.Count)
			{
				this.Chosen = new_value;
				this.OnChanged(this, this.Options[new_value]);
			}
		}

		// Token: 0x040003AB RID: 939
		private List<T> Options;

		// Token: 0x040003AC RID: 940
		public List<string> Names;

		// Token: 0x040003AD RID: 941
		public int Chosen;

		// Token: 0x040003AE RID: 942
		private Func<T, T, float> Comparer;
	}
}
