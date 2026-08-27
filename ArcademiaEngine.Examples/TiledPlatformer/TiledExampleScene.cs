using System.Numerics;

using ArcademiaEngine.Core;

using DotTiled;
using DotTiled.Serialization;

using Raylib_cs;

namespace ArcademiaEngine.Examples.TiledPlatformer;

/// <summary>
/// Example Scene demonstrating how a Platformer Game can be built using Tiled and DotTiled.
/// /// </summary>
class TiledExampleScene : Scene
{
    /// <summary>
    /// Scene viewport, set to the size of the level.
    /// </summary>
    private readonly Viewport viewport;

    /// <summary>
    /// The Map object Loaded from the Tiled .tmx File.
    /// </summary>
    private readonly Map map;

    /// <summary>
    /// A list of all tile layers which exist in the map.
    /// </summary>
    private readonly TileLayer[] tileLayers;

    /// <summary>
    /// Dictionary mapping the Tilemaps used within the .tmx File.
    /// </summary>
    private readonly Dictionary<string, Texture2D> tilesetTextures;

    /// <summary>
    /// Container for all collision objects in our scene.
    /// </summary>
    private readonly CollisionWorld world;

    /// <summary>
    /// Store tile collision.
    /// </summary>
    private readonly List<RectangleCollider> groundColliders = [];

    /// <summary>
    /// A list of game entities.
    /// </summary>
    private readonly List<Entity> entities = [];

    public TiledExampleScene() : base("TiledExampleScene")
    {
        // Get DotTiled loader.
        Loader loader = Loader.Default();

        // Load a TMX (XML).
        map = loader.LoadMap(Resources.GetPath("engine/examples/TiledPlatformer/sample-map.tmx"));

        // Get all Tile layers.
        tileLayers = [.. map.Layers.OfType<TileLayer>()];

        // Compile tilemap textures used in our tilemap.
        tilesetTextures = map.Tilesets.ToDictionary(
                tileset => tileset.Image.Value.Source.Value,
                tileset => Raylib.LoadTexture(Path.Combine(Resources.GetPath("engine/examples/TiledPlatformer"), tileset.Image.Value.Source.Value))
        );

        Inspector.Log($"[TILED] Map Dimensions: {map.Width}x{map.Height} tiles");
        Inspector.Log($"[TILED] Tile Size: {map.TileWidth}x{map.TileHeight} pixels");

        // Initialise viewport with level dimensions.
        viewport = new(map.Width * map.TileWidth, map.Height * map.TileHeight);

        // Create collision world.
        world = new();

        // Load Collisions.
        TileLayer layer = map.Layers.OfType<TileLayer>().First(l => l.Name == "collision");

        int width = layer.Width;
        int height = layer.Height;

        // Load tile collisions.
        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                uint tileGID = layer.GetGlobalTileIDAtCoord(x, y);

                if (tileGID == 0) continue;
                Tileset tileset = map.ResolveTilesetForGlobalTileID(tileGID, out uint localTileID);

                // Split collision types.
                if (localTileID == 0)
                {
                    groundColliders.Add(new RectangleCollider(new Rectangle(x * map.TileWidth, y * map.TileHeight, map.TileWidth, map.TileHeight), CollisionLayer.Ground, CollisionLayer.None, world));
                }
                if (localTileID == 1)
                {
                    groundColliders.Add(new RectangleCollider(new Rectangle(x * map.TileWidth, y * map.TileHeight, map.TileWidth, map.TileHeight), CollisionLayer.OneWayPlatform, CollisionLayer.None, world));
                }
            }
        }

        // Load object layers into entities.
        SpawnLayer<Spring>("Springs");
        SpawnLayer<Key>("Keys");
        SpawnLayer<Door>("Doors");
        SpawnLayer<Player>("Player");

        // Match Keys with Doors.
        foreach (Key key in entities.OfType<Key>())
        {
            key.Doors = [.. entities.OfType<Door>().Where(d => d.DoorID == key.DoorID)];
        }

        Inspector.Log($"[TILED] Loaded {groundColliders.Count} Ground Tiles");
    }

    /// <summary>
    /// Helper function to take generic <see cref="T"/> and a layer name and spawn entities.
    /// </summary>
    /// <param name="layerName">The layer to read data from.</param>
    /// <typeparam name="T">The type of entity to spawn.</typeparam>
    public void SpawnLayer<T>(string layerName) where T : Entity
    {
        // Try get layer.
        if (map.Layers.FirstOrDefault(l => l.Name == layerName) is not ObjectLayer layer)
        {
            Inspector.Error($"[TILED] Could not find Layer {layerName}");
            return;
        }

        // Iterate through objects in layer
        foreach (DotTiled.Object tileObject in layer.Objects)
        {
            // Spawn Entity.
            entities.Add((T)Activator.CreateInstance(typeof(T), world, tileObject));
            Inspector.Log($"[TILED] {typeof(T).Name} Spawned at [{tileObject.X}, {tileObject.Y}]");
        }

    }

    public override void Draw()
    {
        viewport.Begin();

        Raylib.ClearBackground(new Color(255, 204, 170)); // #ffccaa

        // Iterate through tile layers.
        foreach (TileLayer layer in tileLayers)
        {
            // Do not render collision layer.
            if (layer.Name == "collision") continue;

            int width = layer.Width;
            int height = layer.Height;

            Data data = layer.Data.Value;

            for (int x = 0; x < width; x++)
            {
                for (int y = 0; y < height; y++)
                {
                    // Get tile information.
                    uint tileGID = layer.GetGlobalTileIDAtCoord(x, y);
                    if (tileGID == 0) continue;

                    Tileset tileset = map.ResolveTilesetForGlobalTileID(tileGID, out uint localTileID);

                    // Get position and size information from tileset.
                    SourceRectangle sourceRect = tileset.GetSourceRectangleForLocalTileID(localTileID);
                    Rectangle rectangle = new(sourceRect.X, sourceRect.Y, sourceRect.Width, sourceRect.Height);
                    Rectangle destinationRect = new((x * tileset.TileWidth) + tileset.TileWidth / 2, (y * tileset.TileHeight) + tileset.TileHeight / 2, tileset.TileWidth, tileset.TileHeight);

                    // Get rotational information from tileset.
                    FlippingFlags flags = data.FlippingFlags.Value[y * width + x];

                    // Apply rotational information to tile.
                    float rotation = 0;
                    if (flags.HasFlag(FlippingFlags.FlippedHorizontally)) rectangle.Width *= -1;
                    if (flags.HasFlag(FlippingFlags.FlippedVertically)) rectangle.Height *= -1;
                    if (flags.HasFlag(FlippingFlags.FlippedDiagonally)) rotation -= 90;

                    // Draw Tile.
                    Raylib.DrawTexturePro(
                        tilesetTextures[tileset.Image.Value.Source.Value],
                        rectangle,
                        destinationRect,
                        new Vector2(map.TileWidth / 2, map.TileHeight / 2),
                        rotation,
                        Color.White
                    );
                }
            }
        }

        // Draw entities on top of level.
        foreach (Entity entity in entities) entity.Draw();

        viewport.End();
        viewport.Draw();
    }

    protected override void Update()
    {
        foreach (Entity entity in entities) entity.Update();
    }
}