using UnityEngine;

public class customer : MonoBehaviour
{
    public int plateIndex;          // 0, 1 or 2
    public Transform counterSpot;
    public float speed = 1.5f;
    public float orderDelay = 1f;
    public float sitTime = 5f;      // Seconds seated before leaving

    public AudioClip dingClip;      // Ding SFX
    public float dingVolume = 1f;
    public float spawnDelay = 3f;   // Wait before a replacement customer appears

    [HideInInspector] public bool isClone = false;

    enum State { Delayed, WalkingToCounter, Waiting, WalkingToTable, Seated }
    State state = State.WalkingToCounter;
    Vector3 tableSpot;
    Vector3 startPos;
    Quaternion startRot;

    void Awake()
    {
        // Remembers where spawned, so clones appear in the same place
        startPos = transform.position;
        startRot = transform.rotation;
    }

    void Start()
    {
        // Only replacement customers wait and ding. The first three skip this.
        if (isClone)
        {
            SetVisible(false);
            state = State.Delayed;
            Invoke(nameof(Appear), spawnDelay);
        }
    }

    void Update()
    {
        if (state == State.WalkingToCounter)
        {
            if (MoveTo(counterSpot.position))
            {
                state = State.Waiting;
                Invoke(nameof(PlaceOrder), orderDelay);
            }
        }
        else if (state == State.WalkingToTable)
        {
            if (MoveTo(tableSpot))
            {
                state = State.Seated;
                Invoke(nameof(Leave), sitTime);
            }
        }
    }

    void Appear()
    {
        SetVisible(true);

        if (dingClip != null)
            AudioSource.PlayClipAtPoint(dingClip, counterSpot.position, dingVolume);

        state = State.WalkingToCounter;
    }

    void SetVisible(bool visible)
    {
        foreach (Renderer r in GetComponentsInChildren<Renderer>())
            r.enabled = visible;
    }

    bool MoveTo(Vector3 destination)
    {
        Vector3 target = new Vector3(destination.x, transform.position.y, destination.z);
        transform.position = Vector3.MoveTowards(transform.position, target, speed * Time.deltaTime);
        return Vector3.Distance(transform.position, target) < 0.01f;
    }

    void PlaceOrder()
    {
        gameflow.instance.NewOrder(plateIndex);
    }

    // Called by serveplate when the burger is correct
    public void OrderServed()
    {
        if (state != State.Waiting) return;

        tableSpot = tables.Claim(plateIndex);
        gameflow.instance.ClearOrder(plateIndex);
        state = State.WalkingToTable;

        // Next customer for this plate
        GameObject next = Instantiate(gameObject, startPos, startRot);
        next.GetComponent<customer>().isClone = true;
    }

    void Leave()
    {
        tables.Release(tableSpot);
        Destroy(gameObject);
    }
}