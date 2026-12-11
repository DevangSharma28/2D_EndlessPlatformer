using UnityEngine;

[RequireComponent(typeof(Rigidbody2D), typeof(BoxCollider2D))]
public class PlayerController : MonoBehaviour
{
    [SerializeField] GameManager game;
    [SerializeField] RunnerTuning tuning;
    [SerializeField] SpriteRenderer character;
    [SerializeField] Sprite[] runFrames;
    [SerializeField] Sprite jumpFrame;
    [SerializeField] Sprite slideFrame;
    [SerializeField] LayerMask platformLayer;

    readonly ContactPoint2D[] groundContacts = new ContactPoint2D[8];
    readonly Collider2D[] headContacts = new Collider2D[8];
    Rigidbody2D body;
    BoxCollider2D shape;
    ContactFilter2D headFilter;
    float jumpBuffer;
    float slideTime;
    bool sliding;

    public float Distance => body.position.x;

    void Awake()
    {
        body = GetComponent<Rigidbody2D>();
        shape = GetComponent<BoxCollider2D>();
        headFilter = new ContactFilter2D { useLayerMask = true, layerMask = platformLayer };
    }

    public void ResetPlayer()
    {
        jumpBuffer = 0f;
        slideTime = 0f;
        SetSlide(false);
        body.simulated = true;
        body.position = new Vector2(0f, 0.04f);
        body.linearVelocity = Vector2.zero;
        character.sprite = runFrames[0];
        character.color = Color.white;
    }

    public void StopPlayer()
    {
        body.linearVelocity = Vector2.zero;
        body.simulated = false;
    }

    public void QueueJump()
    {
        jumpBuffer = 0.15f;
    }

    public void QueueSlide()
    {
        slideTime = tuning.slideSeconds;
    }

    void FixedUpdate()
    {
        if (!game.IsRunning)
            return;

        if (body.position.y < tuning.fallHeight)
        {
            game.EndRun();
            return;
        }

        bool grounded = IsGrounded();
        bool underPlatform = sliding && !CanStand();
        SetSlide((grounded && slideTime > 0f) || underPlatform);
        slideTime = Mathf.Max(0f, slideTime - Time.fixedDeltaTime);

        Vector2 velocity = body.linearVelocity;
        velocity.x = tuning.runSpeed * game.Powers.SpeedMultiplier;
        if (jumpBuffer > 0f && grounded && !sliding)
        {
            velocity.y = tuning.jumpSpeed;
            jumpBuffer = 0f;
            grounded = false;
            game.PlayJump();
        }
        jumpBuffer = Mathf.Max(0f, jumpBuffer - Time.fixedDeltaTime);
        body.linearVelocity = velocity;

        int frame = Mathf.FloorToInt(Mathf.Max(0f, body.position.x) * 2f) % runFrames.Length;
        character.sprite = sliding ? slideFrame : grounded ? runFrames[frame] : jumpFrame;
        character.color = game.Powers.HasShield ? new Color(0.55f, 0.92f, 1f) : Color.white;
    }

    bool IsGrounded()
    {
        int count = body.GetContacts(groundContacts);
        for (int i = 0; i < count; i++)
        {
            if (groundContacts[i].normal.y > 0.65f)
                return true;
        }
        return false;
    }

    bool CanStand()
    {
        Vector2 head = body.position + Vector2.up * 0.91f;
        return Physics2D.OverlapBox(head, new Vector2(0.56f, 0.69f), 0f, headFilter, headContacts) == 0;
    }

    void SetSlide(bool slide)
    {
        if (sliding == slide && shape.size.y > 0f)
            return;

        sliding = slide;
        float height = sliding ? 0.48f : 1.22f;
        shape.size = new Vector2(0.62f, height);
        shape.offset = new Vector2(0f, height / 2f);
        character.transform.localPosition = Vector3.up * (sliding ? 0.25f : 0.63f);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!game.IsRunning || !other.TryGetComponent(out LevelItem item))
            return;

        if (item.type == LevelItemType.Coin)
        {
            game.CollectCoin(item.transform.position);
            item.gameObject.SetActive(false);
        }
        else if (item.type == LevelItemType.Obstacle && !game.Powers.HasShield)
        {
            game.EndRun();
        }
    }

    void OnTriggerStay2D(Collider2D other)
    {
        if (game.IsRunning && !game.Powers.HasShield &&
            other.TryGetComponent(out LevelItem item) && item.type == LevelItemType.Obstacle)
        {
            game.EndRun();
        }
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        CheckPlatform(collision);
    }

    void OnCollisionStay2D(Collision2D collision)
    {
        CheckPlatform(collision);
    }

    void CheckPlatform(Collision2D collision)
    {
        if (!game.IsRunning || (platformLayer.value & (1 << collision.gameObject.layer)) == 0)
            return;

        for (int i = 0; i < collision.contactCount; i++)
        {
            if (collision.GetContact(i).normal.y > 0.65f)
                return;
        }

        game.EndRun();
    }
}
