using System.Collections.Generic;
using SonicDash;
using SonicDash.Player;
using SonicDash.Track;
using UnityEngine;

[ExecuteInEditMode]
public class GlobalBendShader : MonoBehaviour
{
	public static GlobalBendShader Instance;

	public float HorizontalOffset;

	public float VerticalOffset;

	public float DistanceOffset = 10f;

	public float SpeedMultiplier = 1f;

	[SerializeField]
	private Animation m_defaultAnim;

	private Animation m_animator;

	private int m_currentDiff = 1;

	private bool m_firstAnimInRunStarted;

	private AnimationState m_originalAnimationState;

	private List<string> m_allAnimationNames = new List<string>();

	private List<string> m_currentDifficultyAnimationNames = new List<string>();

	private bool m_trackBendSupportedOnDevice = true;

	public float FogStartDistance { get; set; }

	public float FogFadeDistance { get; set; }

	public Color FogColour { get; set; }

	private void Start()
	{
		Instance = this;
		HLEventDispatch.RegisterInterest("ResetRunning", this, HLEventDispatch.Priority.Highest);
		m_animator = GetComponent<Animation>();
		StopAndRegenerate();
		m_trackBendSupportedOnDevice = SupportedFeatures.IsFeatureSupported(SupportedFeatures.FeatureType.TrackBendShader);
		FogStartDistance = 60f;
		FogFadeDistance = 140f;
	}

	private void Update()
	{
		Shader.SetGlobalVector("_FogParameters", new Vector4(FogStartDistance, 1f / FogFadeDistance, 0f, 0f));
		Shader.SetGlobalColor("_FogColor", FogColour);
		if (m_trackBendSupportedOnDevice)
		{
			Shader.EnableKeyword("TRACKBEND_ON");
			Shader.SetGlobalVector("_Bend", new Vector4(HorizontalOffset, VerticalOffset, 1f / DistanceOffset, 0f));
		}
		else
		{
			Shader.DisableKeyword("TRACKBEND_ON");
		}
		if (TracksManager.Instance == null || MonoSingleton<Team>.Instance == null || MonoSingleton<Team>.Instance.CurrentCharacter == null)
		{
			return;
		}
		int difficultyAtCharacterPoint = TracksManager.Instance.GetDifficultyAtCharacterPoint();
		if (difficultyAtCharacterPoint != m_currentDiff)
		{
			m_currentDiff = difficultyAtCharacterPoint;
			GenerateClipsForDifficulty(m_currentDiff);
		}
		float num = SpeedMultiplier * MonoSingleton<Team>.Instance.CurrentCharacter.MainTrackMovementController.SpeedMultiplier;
		if (m_originalAnimationState != null)
		{
			m_originalAnimationState.speed = num;
		}
		if (!m_animator.isPlaying && num != 0f)
		{
			m_animator.Rewind();
			int index = Random.Range(0, m_currentDifficultyAnimationNames.Count);
			m_animator.clip = m_animator.GetClip(m_currentDifficultyAnimationNames[index]);
			if (!m_firstAnimInRunStarted)
			{
				m_originalAnimationState = m_animator[m_animator.clip.name];
				m_originalAnimationState.time = m_originalAnimationState.length * 0.5f;
				m_firstAnimInRunStarted = true;
			}
			m_animator.Play();
		}
	}

	public void StopAndRegenerate(Animation anim = null)
	{
		m_animator.Stop();
		foreach (string allAnimationName in m_allAnimationNames)
		{
			m_animator.RemoveClip(allAnimationName);
		}
		Animation animation = ((!(anim != null)) ? m_defaultAnim : anim);
		if (animation != null)
		{
			foreach (AnimationState item in animation)
			{
				m_animator.AddClip(animation.GetClip(item.name), item.name);
			}
		}
		GenerateClipsNames();
	}

	private void GenerateClipsForDifficulty(int difficulty)
	{
		string value = "_" + difficulty;
		string value2 = "_X";
		m_currentDifficultyAnimationNames.Clear();
		for (int i = 0; i < m_allAnimationNames.Count; i++)
		{
			if (m_allAnimationNames[i].EndsWith(value) || m_allAnimationNames[i].EndsWith(value2))
			{
				m_currentDifficultyAnimationNames.Add(m_allAnimationNames[i]);
			}
		}
		m_animator.clip = m_animator.GetClip(m_currentDifficultyAnimationNames[0]);
	}

	private void GenerateClipsNames()
	{
		m_allAnimationNames.Clear();
		foreach (AnimationState item in m_animator)
		{
			m_allAnimationNames.Add(item.name);
		}
		GenerateClipsForDifficulty(m_currentDiff);
	}

	private void Event_ResetRunning()
	{
		m_animator.Stop();
		m_firstAnimInRunStarted = false;
	}
}
