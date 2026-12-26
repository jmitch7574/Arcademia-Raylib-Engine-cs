using System.Numerics;

namespace ArcademiaEngine.Core.Text.Modifiers;

/// <summary>
/// Moves characters up and down in a wave formation.
/// </summary>
[TextTag("shake")]
public class ShakeModifier : TextEffect
{
    /// <summary>
    /// The span of the shakes, or the max distance a character can move from its origin.
    /// </summary>
    /// <value></value>
    public float Amplitude { get; set; } = 1.5f;

    /// <summary>
    /// How fast waves travel throughout the text.
    /// </summary>
    public float Speed { get; set; } = 1.0f;

    static FastNoiseLite noise;

    static ShakeModifier()
    {
        noise = new FastNoiseLite();
        noise.SetNoiseType(FastNoiseLite.NoiseType.Value);
        noise.SetFrequency(1000);
        noise.SetSeed(324520345);
    }

    public override void Modify(ref CharFX fx)
    {
        float noiseDist = (Time.GameTime + fx.GlyphIndex) * Speed;

        float xNoise = noise.GetNoise(0, noiseDist);
        float yNoise = noise.GetNoise(noiseDist, 0);

        fx.Offset = new Vector2(xNoise, yNoise) * Amplitude;
    }
}