using System;
using UnityEngine;
using UnityEngine.Tilemaps;

[Serializable]
public class CenitalData
{
    public string title;
    public Vector2 size, entrance, vanity, cases, costumes, listener;
    public float corridor, viewHeight, speed, rackCenter, rackWidth, rackLength;
    public float[] racks;
    public Vector2[] papers, patrol;
    public int members;
    public float pickup, spacing, joinRange, sight, viewAngle, patrolSpeed, chaseSpeed;
    public float noticeSeconds, lostSeconds, whistleSeconds, catchRange, hearingPerMember;
}

[Serializable]
public class CenitalArt
{
    public Sprite tile, box, disc, rack, vanity, cases, bundle, lamp, paper;
}

public sealed class CenitalRoom
{
    readonly Transform root;
    readonly CenitalArt art;
    readonly Tile floor;
    readonly Color timber = new Color32(79, 51, 42, 255);
    readonly Color gold = new Color32(244, 194, 97, 255);
    readonly Color shadow = new Color32(26, 19, 40, 85);

    public CenitalRoom(Transform root, CenitalArt art, CenitalData data)
    {
        this.root = root;
        this.art = art;
        var grid = new GameObject("Baldosas", typeof(Grid));
        grid.transform.SetParent(root, false);
        var map = new GameObject("Suelo", typeof(Tilemap), typeof(TilemapRenderer));
        map.transform.SetParent(grid.transform, false);
        map.GetComponent<TilemapRenderer>().sortingOrder = -30;
        floor = ScriptableObject.CreateInstance<Tile>();
        floor.sprite = art.tile;
        floor.colliderType = Tile.ColliderType.None;
        var tiles = map.GetComponent<Tilemap>();
        for (int x = 0; x < data.size.x; x++)
            for (int y = 0; y < data.size.y; y++)
                tiles.SetTile(new Vector3Int(x, y, 0), floor);

        // Soften the pattern without covering the grout and tile motifs.
        Draw("Cal", art.box, data.size / 2, data.size, -29, new Color32(236, 218, 183, 192));
        float w = data.size.x, h = data.size.y;
        foreach (float x in new[] {0, w})
            Wall(new Vector2(x, h / 2), new Vector2(.48f, h));
        foreach (float y in new[] {0, h})
            Wall(new Vector2(w / 2, y), new Vector2(w, .48f));

        Draw("Pasillo", art.box, new Vector2(w / 2, data.corridor / 2),
            new Vector2(w, data.corridor), -25, new Color32(34, 86, 93, 168));
        Vector2 door = new Vector2(data.entrance.x, data.corridor);
        Draw("Umbral", art.box, door, new Vector2(4.4f, .52f), -20, timber);
        for (int i = -2; i <= 2; i++)
            Draw("Tabla", art.box, door + Vector2.right * i * .85f, new Vector2(.81f, .42f),
                -19, new Color32(169, 112, 69, 255));

        foreach (float x in data.racks)
        {
            Vector2 center = new Vector2(x, data.rackCenter);
            Vector2 size = new Vector2(data.rackWidth, data.rackLength);
            Solid("Perchero", center, size);
            for (int i = -1; i <= 1; i++)
            {
                var part = Draw("Disfraces", art.rack, center + Vector2.up * i * size.y / 3,
                    new Vector2(size.y / 3, size.x), 1, Color.white);
                part.transform.rotation = Quaternion.Euler(0, 0, 90);
            }
            foreach (int side in new[] {-1, 1})
                Draw("Remate", art.box, center + Vector2.up * side * size.y / 2,
                    new Vector2(size.x + .1f, .13f), 2, timber);
        }

        for (int i = -1; i <= 1; i++)
        {
            Vector2 table = data.vanity + Vector2.right * i * 3.25f;
            Prop("Tocador", art.vanity, table, new Vector2(3.25f, 1.65f));
            Prop("Taburete", art.disc, table + Vector2.down * 1.25f, Vector2.one * .78f).color = timber;
        }
        Prop("Maletas", art.cases, data.cases, new Vector2(5, 3));
        Prop("Bultos", art.bundle, data.costumes, Vector2.one * 4);

        foreach (float y in new[] {data.corridor, h - .38f})
        {
            Draw("Sombra de viga", art.box, new Vector2(w / 2, y - .23f), new Vector2(w, .28f), -24, shadow);
            Draw("Viga", art.box, new Vector2(w / 2, y), new Vector2(w, .18f), -23, timber);
            for (float x = 1.2f; x < w; x += 4)
            {
                Vector2 bulb = new Vector2(x, y);
                Draw("Luz", art.disc, bulb, Vector2.one * 1.55f, -18, new Color(1, .84f, .35f, .26f));
                Draw("Bombilla", art.lamp, bulb, new Vector2(.39f, .48f), 18, Color.white);
            }
        }
    }

    public SpriteRenderer Draw(string name, Sprite sprite, Vector2 position, Vector2 size, int order, Color color)
    {
        var obj = new GameObject(name);
        obj.transform.SetParent(root, false);
        obj.transform.position = position;
        var bounds = sprite.bounds.size;
        obj.transform.localScale = new Vector3(size.x / bounds.x, size.y / bounds.y, 1);
        var renderer = obj.AddComponent<SpriteRenderer>();
        renderer.sprite = sprite;
        renderer.sortingOrder = order;
        renderer.color = color;
        return renderer;
    }

    void Wall(Vector2 p, Vector2 size)
    {
        Solid("Muro", p, size);
        Draw("Moldura", art.box, p, size, 1, timber);
        Draw("Filete", art.box, p, size * .96f, 2, gold);
    }

    void Solid(string name, Vector2 p, Vector2 size)
    {
        var body = new GameObject(name);
        body.transform.SetParent(root, false);
        body.transform.position = p;
        body.AddComponent<BoxCollider2D>().size = size;
        Draw("Sombra", art.box, p + new Vector2(.12f, -.15f), size, -10, shadow);
    }

    SpriteRenderer Prop(string name, Sprite sprite, Vector2 p, Vector2 size)
    {
        Solid(name, p, size);
        return Draw(name, sprite, p, size, 1, Color.white);
    }

    public void Dispose() => UnityEngine.Object.Destroy(floor);
}
