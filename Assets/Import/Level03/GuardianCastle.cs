using UnityEngine;
using UnityEngine.SceneManagement;
using Unity.VisualScripting;

public sealed class GuardianCastle : MonoBehaviour
{
    [SerializeField] private Rigidbody2D player;
    [SerializeField] private Camera view;
    [SerializeField] private Collider2D sword;
    [SerializeField] private Behaviour cameraBrain;

    private readonly Sprite[][] art = new Sprite[5][];
    private readonly System.Collections.Generic.List<Bounds> traps = new();
    private SpriteRenderer boss, gate, shard, altar, checkpoint, warning, sky;
    private Rigidbody2D lift;
    private Transform castleRoot;
    private GameObject exitBlock;
    private SpriteRenderer exitGate;
    private Vector2 respawn = new(2, .08f);
    private bool liftOn, saved, swingUsed;
    private int health = 100, bossHealth = 8, stage, attackIndex;
    private float immune, timer, bossClock, attackX, attackWidth;
    private bool striking, landed;
    private const float ArenaLeft = 47, ArenaRight = 68;

    private void Start()
    {
        Time.timeScale = 1;
        castleRoot = new GameObject("Guardian Castle Geometry").transform;
        cameraBrain.enabled = false;
        view.orthographicSize = 5.3f;
        player.position = respawn;
        player.linearVelocity = Vector2.zero;
        player.GetComponent<PlayerPlatform>().platformLayer = LayerMask.GetMask("Ground");
        SetHealth(100);
        ReadAtlas(0, "01_Castle_Terrain", 8, 8, 1);
        ReadAtlas(1, "02_Castle_Props", 4, 4, 2);
        ReadAtlas(2, "03_Gameplay_Ending", 4, 4, 2);
        ReadAtlas(3, "04_Castle_Backgrounds", 1, 4, 63.6f);
        ReadAtlas(4, "05_Guardian_Boss", 6, 4, 4);
        sky = Draw("Night sky", art[3][0], 0, 0, 50, 16, -30);
        Draw("Castle silhouette", art[3][1], 15, 4, 35, 9, -25);
        Draw("Great hall", art[3][2], 34, 6, 28, 10, -24);
        Draw("Guardian chamber", art[3][3], 59, 8, 27, 11, -24);

        Floor(0, 10, 0);
        Floor(15, 28, 0);
        Floor(33, 47, 3);
        Floor(47, 77, 3);
        Block("West wall", new Vector2(-.5f, 3), new Vector2(1, 9));
        Block("East wall", new Vector2(77.5f, 6), new Vector2(1, 9));
        Hazard("Spikes", art[2][0], 7.5f, .3f, 2, .6f);
        Hazard("Spikes", art[2][0], 20, .3f, 2, .6f);
        Hazard("Saw", art[2][1], 25, .65f, 1.25f, 1.3f);
        Hazard("Spikes", art[2][0], 40, 3.3f, 2, .6f);

        var bridge = Draw("Moving platform", art[2][4], 11, -.25f, 2.6f, .5f);
        var bridgeBody = MakePlatform(bridge, new Vector2(2.6f, .5f));
        var mover = bridgeBody.gameObject.AddComponent<MovingPlatform>();
        mover.pointA = Marker("Bridge start", 11, 0);
        mover.pointB = Marker("Bridge end", 14, 0);
        mover.speed = 1.8f;
        lift = MakePlatform(Draw("Chain elevator", art[2][4], 30, -.25f, 3, .5f), new Vector2(3, .5f));
        Draw("Lift chain", art[2][2], 30, 4.9f, .6f, 5, -2);
        Draw("Lift switch", art[2][3], 27, .23f, .9f, .46f);
        for (int x = 3; x < 46; x += 5)
            Draw("Castle decoration", art[1][12 + x % 2], x, x < 30 ? 1.2f : 4.2f, .7f, 1.2f, -3);

        checkpoint = Draw("Checkpoint", art[2][6], 45, 4.25f, 2, 2.5f, -2);
        gate = Draw("Arena entrance", art[1][4], ArenaLeft, 7, 1, 8);
        gate.gameObject.AddComponent<BoxCollider2D>().size = gate.sprite.bounds.size;
        gate.gameObject.SetActive(false);
        exitGate = Draw("Sealed exit", art[1][6], ArenaRight, 6, 1, 6);
        exitBlock = Block("Arena exit", new Vector2(ArenaRight, 7), new Vector2(.6f, 8));
        boss = Draw("Cursed Guardian", art[4][0], 60, 5, 4.4f, 4, 4);
        shard = Draw("Final shard", art[2][8], 60, 4, 1.1f, 1.1f, 6);
        shard.gameObject.SetActive(false);
        altar = Draw("Curse altar", art[2][10], 73, 4.2f, 2.4f, 2.4f);
        warning = Draw("Attack warning", art[2][14], 57, 3.18f, 4, .32f, 3);
        warning.gameObject.SetActive(false);
    }

    private void ReadAtlas(int index, string name, int columns, int rows, float unitWidth)
    {
        var texture = Resources.Load<Texture2D>("GuardianCastle/" + name);
        art[index] = new Sprite[columns * rows];
        for (int row = 0; row < rows; row++)
        for (int column = 0; column < columns; column++)
        {
            int x = Mathf.RoundToInt(texture.width * column / (float)columns);
            int right = Mathf.RoundToInt(texture.width * (column + 1) / (float)columns);
            int y = Mathf.RoundToInt(texture.height * (rows - row - 1) / (float)rows);
            int top = Mathf.RoundToInt(texture.height * (rows - row) / (float)rows);
            art[index][row * columns + column] = Sprite.Create(texture, new Rect(x, y, right - x, top - y),
                Vector2.one * .5f, (right - x) / unitWidth, 0, SpriteMeshType.FullRect);
        }
    }

    private Transform Marker(string label, float x, float y)
    {
        var item = new GameObject(label).transform;
        item.SetParent(castleRoot);
        item.position = new Vector3(x, y);
        return item;
    }

    private SpriteRenderer Draw(string label, Sprite sprite, float x, float y, float width, float height, int order = 0)
    {
        var renderer = Marker(label, x, y).gameObject.AddComponent<SpriteRenderer>();
        renderer.sprite = sprite;
        renderer.sortingOrder = order;
        Fit(renderer, width, height);
        return renderer;
    }

    private static void Fit(SpriteRenderer renderer, float width, float height)
    {
        var size = renderer.sprite.bounds.size;
        renderer.transform.localScale = new Vector3(width / size.x, height / size.y, 1);
    }

    private GameObject Block(string label, Vector2 center, Vector2 size)
    {
        var block = Marker(label, center.x, center.y).gameObject;
        block.layer = LayerMask.NameToLayer("Ground");
        block.AddComponent<BoxCollider2D>().size = size;
        return block;
    }

    private void Floor(int from, int to, float y)
    {
        Block("Stone floor collision", new Vector2((from + to) * .5f, y - .5f), new Vector2(to - from, 1));
        for (int x = from; x < to; x++)
            Draw("Stone floor", art[0][24 + x % 4], x + .5f, y - .5f, 1, 1);
    }

    private Rigidbody2D MakePlatform(SpriteRenderer renderer, Vector2 size)
    {
        var root = Marker(renderer.name + " body", renderer.transform.position.x, renderer.transform.position.y);
        renderer.transform.SetParent(root, true);
        root.gameObject.layer = LayerMask.NameToLayer("Ground");
        root.gameObject.AddComponent<BoxCollider2D>().size = size;
        var body = root.gameObject.AddComponent<Rigidbody2D>();
        body.bodyType = RigidbodyType2D.Kinematic;
        return body;
    }

    private void Hazard(string label, Sprite sprite, float x, float y, float w, float h)
    {
        Draw(label, sprite, x, y, w, h, 2);
        traps.Add(new Bounds(new Vector3(x, y), new Vector3(w * .82f, h, 2)));
    }

    private void FixedUpdate()
    {
        if (liftOn && lift != null && (lift.position.y > -.24f ||
            (Mathf.Abs(player.position.x - 30) < 1.4f && player.position.y < .35f && player.position.y > -.1f)))
            lift.MovePosition(Vector2.MoveTowards(lift.position, new Vector2(30, 2.75f), 1.6f * Time.fixedDeltaTime));
    }

    private void LateUpdate()
    {
        var p = player.position;
        float x = stage == 1 ? 57.5f : Mathf.Clamp(p.x, 8, 70);
        float y = Mathf.Clamp(p.y + 2.5f, 3, 7);
        view.transform.position = new Vector3(x, y, -10);
        sky.transform.position = new Vector3(x * .65f + 10, y);
    }

    private void Update()
    {
        if (stage == 4) return;
        var p = player.position;
        var body = player.GetComponent<BoxCollider2D>().bounds;
        immune -= Time.deltaTime;
        if (p.y < -5)
        {
            Respawn();
            return;
        }
        foreach (var trap in traps)
            if (trap.Intersects(body)) Hurt(20);

        if (Mathf.Abs(p.x - 27) < .7f && p.y < .7f) liftOn = true;
        if (!saved && p.x >= 44 && p.y >= 2.7f)
        {
            saved = true;
            respawn = new Vector2(44.5f, 3.08f);
            checkpoint.sprite = art[2][7];
            SetHealth(100);
        }
        if (stage == 0 && p.x >= ArenaLeft + 1.25f && p.y > 2.7f)
        {
            stage = 1;
            timer = 1;
            gate.gameObject.SetActive(true);
        }
        if (stage == 1) Fight(p, body);
        if (stage == 2)
        {
            timer += Time.deltaTime;
            boss.sprite = art[4][18 + Mathf.Min(5, (int)(timer * 7))];
            if (timer >= .9f && boss.enabled)
            {
                boss.enabled = false;
                shard.transform.position = new Vector3(boss.transform.position.x, 4);
                shard.gameObject.SetActive(true);
            }
            if (shard.gameObject.activeSelf && shard.bounds.Intersects(body))
            {
                stage = 3;
                shard.gameObject.SetActive(false);
            }
        }
        if (stage == 3 && p.x > 71.75f && p.x < 74.25f && p.y < 5)
        {
            stage = 4;
            altar.sprite = art[2][11];
            Draw("Restored star", art[2][9], 73, 6, 1.6f, 1.6f, 8);
            Draw("Sanctuary gate", art[2][15], 75.5f, 5, 2.5f, 4);
            Draw("Broken chains", art[2][13], 70, 3.6f, 2, 1.2f, 6);
            player.linearVelocity = Vector2.zero;
            Time.timeScale = 0;
        }
    }

    private void Fight(Vector2 p, Bounds body)
    {
        bossClock += Time.deltaTime;
        timer -= Time.deltaTime;
        if (!sword.enabled) swingUsed = false;
        var target = new Bounds(boss.transform.position + Vector3.right * .45f, new Vector3(2.4f, 3.4f, 2));
        if (sword.enabled && !swingUsed && sword.bounds.Intersects(target))
        {
            swingUsed = true;
            bossHealth--;
            if (bossHealth == 0)
            {
                stage = 2;
                timer = 0;
                gate.gameObject.SetActive(false);
                warning.gameObject.SetActive(false);
                exitBlock.SetActive(false);
                exitGate.sprite = art[1][7];
                return;
            }
        }
        bool enraged = bossHealth <= 4;
        if (!striking)
        {
            Vector3 position = boss.transform.position;
            float gap = p.x - position.x;
            boss.flipX = gap > 0;
            if (Mathf.Abs(gap) > 2.35f)
            {
                position.x = Mathf.Clamp(Mathf.MoveTowards(position.x, p.x, Time.deltaTime * (enraged ? 3.3f : 2.1f)), 49, 66);
                boss.transform.position = position;
                boss.sprite = art[4][6 + (int)(bossClock * 8) % 6];
            }
            else boss.sprite = art[4][(int)(bossClock * 6) % 6];
            if (timer <= 0 && (Mathf.Abs(gap) < 3.2f || enraged))
            {
                striking = true;
                landed = false;
                timer = enraged ? .63f : .88f;
                attackWidth = enraged && attackIndex++ % 2 == 0 ? 7 : 4;
                attackX = Mathf.Clamp(position.x + Mathf.Sign(gap) * 1.35f, 49, 66);
                warning.transform.position = new Vector3(attackX, 3.16f);
                Fit(warning, attackWidth, .32f);
                warning.gameObject.SetActive(true);
            }
        }
        else
        {
            boss.sprite = art[4][12 + (landed ? Mathf.Clamp(4 + (int)((.24f - timer) * 8), 4, 5) : timer > .4f ? 1 : 3)];
            if (!landed && timer <= 0)
            {
                landed = true;
                timer = .24f;
                if (new Bounds(new Vector3(attackX, 3.65f), new Vector3(attackWidth, 1.3f, 2)).Intersects(body))
                    Hurt(enraged ? 25 : 20);
            }
            else if (landed && timer <= 0)
            {
                striking = false;
                timer = enraged ? .62f : 1.05f;
                warning.gameObject.SetActive(false);
            }
        }
    }

    private void Hurt(int damage)
    {
        if (immune > 0) return;
        immune = 1;
        SetHealth(health - damage);
        if (health <= 0) Respawn();
    }

    private void SetHealth(int value)
    {
        health = value;
        Variables.Application.Set("PlayerHealth", value);
        var fill = Variables.Object(player.gameObject).Get<UnityEngine.UI.Image>("FillHealth");
        if (fill != null) fill.fillAmount = value / 100f;
    }

    private void Respawn()
    {
        player.position = respawn;
        player.linearVelocity = Vector2.zero;
        SetHealth(100);
        immune = 1;
        if (stage != 1) return;
        stage = 0;
        bossHealth = 8;
        attackIndex = 0;
        striking = false;
        swingUsed = false;
        boss.transform.position = new Vector3(60, 5);
        boss.sprite = art[4][0];
        gate.gameObject.SetActive(false);
        warning.gameObject.SetActive(false);
    }

    private void OnGUI()
    {
        var scale = Mathf.Min(Screen.width / 960f, Screen.height / 540f);
        GUI.matrix = Matrix4x4.TRS(new Vector3((Screen.width - 960 * scale) / 2, (Screen.height - 540 * scale) / 2),
            Quaternion.identity, Vector3.one * scale);
        string objective = stage switch
        {
            0 => saved ? "Vào đấu trường" : "Vượt bẫy và tìm đường lên đại sảnh",
            1 => bossHealth <= 4 ? "Kẻ canh giữ · Giai đoạn 2" : "Kẻ canh giữ · Giai đoạn 1",
            2 => "Nhặt mảnh cuối cùng",
            3 => "Mang mảnh cuối tới bàn thờ",
            _ => "Lời nguyền đã tan"
        };
        GUI.Box(new Rect(280, 16, 400, 34), objective);
        if (stage == 1)
        {
            GUI.Box(new Rect(330, 55, 300, 19), GUIContent.none);
            GUI.color = new Color(.75f, .32f, .9f);
            GUI.DrawTexture(new Rect(333, 58, 294 * bossHealth / 8f, 13), Texture2D.whiteTexture);
            GUI.color = Color.white;
        }
        if (stage != 4) return;
        GUI.Box(new Rect(230, 164, 500, 210), GUIContent.none);
        var title = new GUIStyle(GUI.skin.label) { alignment = TextAnchor.MiddleCenter, fontSize = 28, fontStyle = FontStyle.Bold };
        var copy = new GUIStyle(GUI.skin.label) { alignment = TextAnchor.MiddleCenter, fontSize = 16, wordWrap = true };
        GUI.Label(new Rect(250, 185, 460, 45), objective, title);
        GUI.Label(new Rect(260, 234, 440, 59), "Mảnh cuối cùng đã hợp nhất. Kẻ canh giữ được tự do, và bình minh trở lại lâu đài.", copy);
        if (GUI.Button(new Rect(375, 310, 210, 42), "Về menu chính"))
        {
            Time.timeScale = 1;
            SceneManager.LoadScene("MainMenu");
        }
    }
}
