using System;
using UnityEngine;

[Serializable]
public class SfxEntry
{
    public SfxType type;
    public AudioClip[] clips;
    [Range(0f, 1f)] public float volume = 1f;
    public float pitchMin = 1f;
    public float pitchMax = 1f;
    public float cooldown;
    [Range(0f, 1f)] public float chance = 1f;
    public int maxOverlap;
}
