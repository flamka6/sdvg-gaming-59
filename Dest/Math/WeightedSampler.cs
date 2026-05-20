// DecompilerFi decompiler from Assembly-CSharp.dll class: Dest.Math.WeightedSampler
namespace Dest.Math
{
	public class WeightedSampler
	{
		protected float[] _accum;

		protected float _total;

		protected Rand _rand;

		protected WeightedSampler(Rand rand)
		{
			_rand = rand;
		}

		public WeightedSampler(float[] weights)
		{
			_rand = Rand.Instance;
			Init(weights);
		}

		public WeightedSampler(float[] weights, Rand rand)
		{
			_rand = rand;
			Init(weights);
		}

		protected static int BinarySearch(float[] array, float value)
		{
			int num = 0;
			int num2 = array.Length - 1;
			while (num <= num2)
			{
				int num3 = num + (num2 - num >> 1);
				float num4 = array[num3];
				if (num4 == value)
				{
					return num3;
				}
				if (num4 < value)
				{
					num = num3 + 1;
				}
				else
				{
					num2 = num3 - 1;
				}
			}
			return num;
		}

		protected void Init(float[] weights)
		{
			_accum = new float[weights.Length];
			_accum[0] = weights[0];
			int i = 1;
			for (int num = weights.Length; i < num; i++)
			{
				_accum[i] = _accum[i - 1] + weights[i];
			}
			_total = _accum[_accum.Length - 1];
		}

		public int SampleIndex()
		{
			return BinarySearch(_accum, _rand.NextFloat(0f, _total));
		}
	}
}
