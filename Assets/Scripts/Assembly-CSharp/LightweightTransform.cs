using System;
using UnityEngine;

[Serializable]
public struct LightweightTransform
{
	[SerializeField]
	private Vector3 m_location;

	[SerializeField]
	private Quaternion m_orientation;

	public Vector3 Location
	{
		get
		{
			return m_location;
		}
		set
		{
			m_location = value;
		}
	}

	public Quaternion Orientation
	{
		get
		{
			return m_orientation;
		}
		set
		{
			m_orientation = value;
		}
	}

	public Vector3 Forwards
	{
		get
		{
			return Orientation * Vector3.forward;
		}
	}

	public Vector3 Right
	{
		get
		{
			return Orientation * Vector3.right;
		}
	}

	public Vector3 Up
	{
		get
		{
			return Orientation * Vector3.up;
		}
	}

	public LightweightTransform(Transform fromTransform)
	{
		this = default(LightweightTransform);
		Location = fromTransform.position;
		Orientation = fromTransform.rotation;
	}

	public LightweightTransform(Vector3 pos, Quaternion rot)
	{
		this = default(LightweightTransform);
		Location = pos;
		Orientation = rot;
	}

	public static LightweightTransform Lerp(LightweightTransform from, LightweightTransform to, float factor)
	{
		return new LightweightTransform(Vector3.Lerp(from.Location, to.Location, factor), Quaternion.Lerp(from.Orientation, to.Orientation, factor));
	}

	public void SmoothTowards(LightweightTransform target, float maxPositionBlend, float maxRotation, bool snapRotation)
	{
		Location = Vector3.MoveTowards(Location, target.Location, maxPositionBlend);
		if (snapRotation)
		{
			Orientation = target.Orientation;
		}
		else if (maxRotation > 0f)
		{
			Orientation = Quaternion.RotateTowards(Orientation, target.Orientation, maxRotation);
		}
	}

	public void ApplyTo(Transform t)
	{
		t.position = Location;
		t.rotation = Orientation;
	}
}
