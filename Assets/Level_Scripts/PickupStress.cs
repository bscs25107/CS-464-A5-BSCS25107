using System.Collections.Generic;
using UnityEngine;

public class PickupStress : MonoBehaviour
{
    [SerializeField] PickupSpin prefab;
    [SerializeField] float spawnPerSecond = 25f;
    [SerializeField] float lifetime = 1.5f;
    [SerializeField] int prewarm = 48;                 // 25 x 1.5 s = ~38 ek saath zinda
    [SerializeField] Vector3 areaSize = new Vector3(10f, 0f, 10f);
    [SerializeField] bool usePool = true;

    struct Live { public PickupSpin item; public float dieAt; public bool pooled; }

    readonly Stack<PickupSpin> free = new Stack<PickupSpin>(64);
    readonly Queue<Live> live = new Queue<Live>(128);
    float carry;
    float phase;

    void Start()
    {
        for (int i = 0; i < prewarm; i++) Return(Make());   // pehle se bana lo
    }

    PickupSpin Make() => Instantiate(prefab, transform);

    PickupSpin Rent()
    {
        PickupSpin item = free.Count > 0 ? free.Pop() : Make();
        item.gameObject.SetActive(true);
        return item;
    }

    void Return(PickupSpin item)
    {
        item.gameObject.SetActive(false);
        free.Push(item);
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.P)) usePool = !usePool;   // before/after toggle

        // Expired pickups wapas karo (sab ki lifetime same hai, to queue ke aage se)
        while (live.Count > 0 && live.Peek().dieAt <= Time.time)
        {
            Live l = live.Dequeue();
            if (l.pooled) Return(l.item);
            else Destroy(l.item.gameObject);
        }

        // Naye banao
        carry += spawnPerSecond * Time.deltaTime;
        while (carry >= 1f)
        {
            carry -= 1f;
            PickupSpin p = usePool ? Rent() : Make();     // "before" mode: Instantiate har baar
            Vector3 pos = transform.position + new Vector3(
                Random.Range(-areaSize.x, areaSize.x) * 0.5f, 0f,
                Random.Range(-areaSize.z, areaSize.z) * 0.5f);
            p.transform.position = pos;
            phase += 1.1f;
            p.bobPhase = phase;
            live.Enqueue(new Live { item = p, dieAt = Time.time + lifetime, pooled = usePool });
        }
    }
}