using System.Numerics;
using DotTiled;
using DotTiled.Serialization;
using Raylib_cs;

namespace ArcademiaEngine.Examples.TiledPlatformer;

class TiledExampleScene : Scene
{
    Viewport vp;

    Texture2D tileMap;

    Map map;
    TileLayer[] tileLayers;
    Dictionary<string, Texture2D> TilesetTextures;

    // Collision
    CollisionWorld world;
    List<RectangleCollider> GroundColliders = [];

    List<Entity> entities = [];

    public TiledExampleScene() : base("TiledExampleScene")
    {
        // Load tilemap
        tileMap = Raylib.LoadTexture(Resources.GetPath("engine/examples/TiledPlatformer/tilemap_packed.png"));

        var loader = Loader.Default();

        // Load a TMX (XML) or TMJ (JSON) map
        map = loader.LoadMap(Resources.GetPath("engine/examples/TiledPlatformer/sample-map.tmx"));
        tileLayers = map.Layers.OfType<TileLayer>().ToArray();

        TilesetTextures = map.Tilesets.ToDictionary(
                tileset => tileset.Image.Value.Source.Value,
                tileset => Raylib.LoadTexture(Path.Combine(Resources.GetPath("engine/examples/TiledPlatformer"), tileset.Image.Value.Source.Value))
        );

        Inspector.Log($"[TILED] Map Dimensions: {map.Width}x{map.Height} tiles");
        Inspector.Log($"[TILED] Tile Size: {map.TileWidth}x{map.TileHeight} pixels");

        vp = new(map.Width * map.TileWidth, map.Height * map.TileHeight);

        world = new();

        // Load Collisions
        TileLayer layer = map.Layers.FirstOrDefault(l => l.Name == "collision") as TileLayer;

        int width = layer.Width;
        int height = layer.Height;

        if (!layer.Data.HasValue)
            throw new InvalidOperationException("Data is not set.");

        var data = layer.Data.Value;

        world.Update();

        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                var tileGID = layer.GetGlobalTileIDAtCoord(x, y);

                if (tileGID == 0) continue;
                var tileset = map.ResolveTilesetForGlobalTileID(tileGID, out var localTileID);

                if (localTileID == 0)
                {
                    GroundColliders.Add(new RectangleCollider(new Rectangle(x * map.TileWidth, y * map.TileHeight, map.TileWidth, map.TileHeight), CollisionLayer.Ground, CollisionLayer.None, world));
                }
                if (localTileID == 1)
                {
                    GroundColliders.Add(new RectangleCollider(new Rectangle(x * map.TileWidth, y * map.TileHeight, map.TileWidth, map.TileHeight), CollisionLayer.OneWayPlatform, CollisionLayer.None, world));
                }
            }
        }

        SpawnLayer<Spring>("Springs");
        SpawnLayer<Key>("Keys");
        SpawnLayer<Door>("Doors");
        SpawnLayer<Player>("Player");

        foreach (Key key in entities.OfType<Key>())
        {
            key.Doors = entities.OfType<Door>().Where(d => d.DoorID == key.DoorID).ToList();
        }

        Inspector.Log($"[TILED] Loaded {GroundColliders.Count} Ground Tiles");
    }

    ~TiledExampleScene()
    {
        Raylib.UnloadTexture(tileMap);
    }

    public void SpawnLayer<T>(string layerName) where T : Entity
    {
        // You can add layer-specific validation or setup here if needed
        Console.WriteLine($"Instantiating {typeof(T).Name} for layer: {layerName}");


        // Load Player
        if (map.Layers.FirstOrDefault(l => l.Name == layerName) is not ObjectLayer layer)
        {
            Inspector.Error($"[TILED] Could not find Layer {layerName}");
            return;
        }

        foreach (DotTiled.Object tileObject in layer.Objects)
        {
            entities.Add((T)Activator.CreateInstance(typeof(T), world, tileObject));
            Inspector.Log($"[TILED] {typeof(T).Name} Spawned at [{tileObject.X}, {tileObject.Y}]");
        }

    }

    public override void Draw()
    {
        vp.Begin();

        Raylib.ClearBackground(new Color(255, 204, 170)); // #ffccaa

        foreach (TileLayer layer in tileLayers)
        {
            if (layer.Name == "collision") continue;

            int width = layer.Width;
            int height = layer.Height;

            if (!layer.Data.HasValue)
                throw new InvalidOperationException("Data is not set.");

            var data = layer.Data.Value;

            for (int x = 0; x < width; x++)
            {
                for (int y = 0; y < height; y++)
                {
                    var tileGID = layer.GetGlobalTileIDAtCoord(x, y);
                    if (tileGID == 0) continue;

                    var tileset = map.ResolveTilesetForGlobalTileID(tileGID, out var localTileID);
                    var sourceRect = tileset.GetSourceRectangleForLocalTileID(localTileID);

                    var raylibSourceRect = new Rectangle(sourceRect.X, sourceRect.Y, sourceRect.Width, sourceRect.Height);

                    var destinationRect = new Rectangle((x * tileset.TileWidth) + tileset.TileWidth / 2, (y * tileset.TileHeight) + tileset.TileHeight / 2, tileset.TileWidth, tileset.TileHeight);

                    FlippingFlags flags = data.FlippingFlags.Value[y * width + x];

                    float rotation = 0;

                    if (flags.HasFlag(FlippingFlags.FlippedHorizontally)) raylibSourceRect.Width *= -1;
                    if (flags.HasFlag(FlippingFlags.FlippedVertically)) raylibSourceRect.Height *= -1;
                    if (flags.HasFlag(FlippingFlags.FlippedDiagonally)) rotation -= 90;

                    Raylib.DrawTexturePro(
                        TilesetTextures[tileset.Image.Value.Source.Value],
                        raylibSourceRect,
                        destinationRect,
                        new Vector2(map.TileWidth / 2, map.TileHeight / 2),
                        rotation,
                        Color.White
                    );
                }
            }
        }

        foreach (Entity entity in entities) entity.Draw();

        vp.End();
        vp.Draw();
    }

    protected override void Update()
    {
        foreach (Entity entity in entities) entity.Update();
    }
}