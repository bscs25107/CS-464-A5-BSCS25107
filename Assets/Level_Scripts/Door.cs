using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.InputSystem;

public class Door : MonoBehaviour
{
    static readonly int OpenId = Animator.StringToHash("Open");

    [SerializeField] Animator animator;
    [SerializeField] Transform player;
    [SerializeField] float range = 3f;
    [SerializeField] float closeDelay = 1.5f;
    [Header("Audio")]
    [SerializeField] SFXplayer sfxPlayer;
    [SerializeField] AudioClip openClip;
    [SerializeField] AudioClip closeClip;
    public bool IsOpen { get; private set; }
    float leftAt = -1f;

    public void SetOpen(bool value)
    {
        IsOpen = value;
        leftAt = -1f;
        animator.SetBool(OpenId, value);
    }

    void Update()
    {
        bool near = (player.position - transform.position).sqrMagnitude <= range * range;

        if (near && !IsOpen && Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame)
        {
            SetOpen(true);
        }

        if (IsOpen && !near)
        {
            if (leftAt < 0f) leftAt = Time.time;
            else if (Time.time - leftAt >= closeDelay) SetOpen(false);
        }
        else if (near)
        {
            leftAt = -1f;
        }
    }

    public void OnDoorSound(string id)
    {
        if (sfxPlayer == null) return;

        if (id == "door-open" && openClip != null)
            sfxPlayer.Play(openClip);   // If your method in SFXplayer.cs has a different name (e.g. PlaySFX), match it here
        else if (id == "door-shut" && closeClip != null)
            sfxPlayer.Play(closeClip);
    }
}