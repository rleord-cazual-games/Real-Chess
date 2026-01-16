using SonicDash;
using UnityEngine;
using UnityEngine.UI;

namespace Hardlight.UI
{
	[AddComponentMenu("UI/Effects/Better Shadow", 16)]
	public class BetterShadow : Shadow
	{
		public Color betterEffectColor
		{
			get
			{
				return base.effectColor;
			}
			set
			{
				if (!(base.effectColor == value))
				{
					base.effectColor = value;
				}
			}
		}

		protected override void Awake()
		{
			base.Awake();
			Evaluate();
		}

		public void Evaluate()
		{
			if (Application.isPlaying && !SupportedFeatures.IsFeatureSupported(SupportedFeatures.FeatureType.DetailedUI))
			{
				Object.Destroy(this);
			}
		}
	}
}
