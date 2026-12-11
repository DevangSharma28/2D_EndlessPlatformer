using UnityEngine;

public class GameFeedback : MonoBehaviour
{
    [SerializeField] ParticleSystem sparks;
    [SerializeField] AudioSource music;
    [SerializeField] AudioSource effects;
    [SerializeField] AudioClip jump;
    [SerializeField] AudioClip coin;
    [SerializeField] AudioClip power;
    [SerializeField] AudioClip hit;

    public void ApplySettings(Progress progress)
    {
        if (progress.music && !music.isPlaying)
            music.Play();
        else if (!progress.music)
            music.Stop();

        effects.mute = !progress.sound;
    }

    public void Coin(Vector3 position)
    {
        Burst(position, new Color(1f, 0.8f, 0.22f), 7);
        effects.PlayOneShot(coin);
    }

    public void Power(Vector3 position, bool shield)
    {
        Burst(position, shield ? new Color(0.4f, 0.92f, 1f) : new Color(1f, 0.49f, 0.21f), 18);
        effects.PlayOneShot(power);
    }

    public void Jump()
    {
        effects.PlayOneShot(jump);
    }

    public void Hit(Progress progress)
    {
        effects.PlayOneShot(hit);
        if (progress.haptics && Application.isMobilePlatform)
            Handheld.Vibrate();
    }

    public void ClearEffects()
    {
        sparks.Clear();
    }

    void Burst(Vector3 position, Color color, int count)
    {
        for (int i = 0; i < count; i++)
        {
            Vector2 velocity = Random.insideUnitCircle * 2.5f;
            var particle = new ParticleSystem.EmitParams
            {
                position = position,
                velocity = new Vector3(velocity.x, velocity.y + 1.1f, 0f),
                startColor = color
            };
            sparks.Emit(particle, 1);
        }
    }
}
