using UnityEngine;
using UnityEngine.InputSystem;

public class Door : MonoBehaviour
{
    static readonly int OpenId = Animator.StringToHash("Open");

    [SerializeField] Animator animator;
    [SerializeField] Transform player;
    [SerializeField] float range = 3f;
    [SerializeField] float closeDelay = 1.5f;

    public bool IsOpen { get; private set; }
    float leftAt = -1f;

    // Bool sirf yahan likha jata hai: E key, lever, intro, sab isi ko call karein.
    public void SetOpen(bool value)
    {
        IsOpen = value;
        leftAt = -1f;
        animator.SetBool(OpenId, value);
    }

    void Update()
    {
        bool near = (player.position - transform.position).sqrMagnitude <= range * range;
        Debug.Log("dist " + Vector3.Distance(player.position, transform.position) + " near " + near);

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

    // Animation Event target: Door_Open par "door-open", Door_Close par "door-shut"
    public void OnDoorSound(string id)
    {
        // Assignment 04 ka SfxPlayer yahan lagao, apne method ke naam ke mutabiq.
        // Maslan: SfxPlayer.Instance.Play(id);
        Debug.Log("Door sound: " + id);   // test ke baad hata do
    }
}