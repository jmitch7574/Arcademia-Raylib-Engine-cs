using System.Security.Cryptography.X509Certificates;

using Raylib_cs;

namespace ArcademiaEngine.Core;

/// <summary>
/// Helper class for handing sounds with lots of samples / sounds with need of random sample generation.
/// Used with score collecting, player jumping etc.
/// </summary>
public class RandomSoundCollection
{
    /// <summary>
    /// The sounds this collection can randomly pick from.
    /// </summary>
    private List<Sound> sounds = new();

    /// <summary>
    /// Decides how the random collection is built using a given path.
    /// </summary>
    public enum CollectionType
    {
        /// <summary>
        /// The collection will use a single fully qualified path with pitch modifiers.
        /// </summary>
        SINGLE,

        /// <summary>
        /// The collection will pick a random sound from a series each time it is played.
        /// </summary>
        SERIES
    }

    /// <summary>
    /// Build a random sound collection.
    /// </summary>
    /// <param name="type">Are we building random sounds from a single sound or a series.</param>
    /// <param name="path">The path to the file. If collection type is single, fully qualify the file including extension. Else just include everything before the index ("sounds/jump-0.wav" becomes "sounds/jump")</param>
    /// <param name="extension">If collection type is series, provide the file extension here. All files must use the same extension.</param>
    public RandomSoundCollection(CollectionType type, string path, string? extension = null)
    {
        // == Single file loading.
        if (type == CollectionType.SINGLE)
        {
            sounds = [Raylib.LoadSound(Resources.GetPath(path))];
        }

        // == Series file loading.
        if (type == CollectionType.SERIES)
        {
            // Quick function for getting fully qualified file paths.
            string filePath(int i) => Resources.GetPath($"{path}-{i}{extension}");

            int index = 0;

            // Keep going as long as files keep coming. 0 and 1 are a grace period.
            while (Raylib.FileExists(filePath(index)) || index <= 1)
            {
                if (Raylib.FileExists(filePath(index)))
                {
                    sounds.Add(Raylib.LoadSound(filePath(index)));
                }

                index += 1;
            }
        }
    }

    /// <summary>
    /// Play a random sound from the collection.
    /// </summary>
    public void PlayRandom()
    {
        // Don't attempt to play if no sounds exist.
        if (sounds.Count == 0) return;

        // Pick our sound.
        Sound s = sounds.ElementAt((int)(Time.GameTime * 582) % sounds.Count);

        // If we have a single sound, apply the pitch randomisation.
        if (sounds.Count == 1)
        {
            Raylib.SetSoundPitch(s, 1 + (((Time.GameTime * 582) % 1) - 0.5f) / 5);
        }

        // Play our sound.
        Raylib.PlaySound(s);
    }

    public void SetVolume(float volume)
    {
        foreach (Sound s in sounds)
        {
            Raylib.SetSoundVolume(s, volume);
        }
    }

}