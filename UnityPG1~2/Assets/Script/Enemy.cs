using Unity.VisualScripting;
using UnityEngine;
public class Enemy : MonoBehaviour
{
    /// <summary>
    /// 敵の設定
    /// </summary>
    public  enum MoveType
    {
        Normal,
        Zigzag
    }
    [Header("敵タイプ")]
    public MoveType moveType = MoveType.Normal;

    public int hp = 3;

    public int damage = 1;

    public float moveSpeed = 3f;

    [Header("倒したスコア")]
    public int scoreValue = 10;
    [Header("ジグザグ強さ")]
    public float zigzagAmount = 2f;

    [Header("ジグザグ速さ")]
    public float zigzagSpeed = 5f;
    //プレイヤー情報
    private Transform player;

    private void Start()
    {
        moveSpeed=Random.Range(3f,6f);
        //Tagでオブジェクトを探す
        GameObject p = GameObject.FindGameObjectWithTag("Player");

        //見つかったらプレイヤーに保存
        if(p!=null)
        {
            player = p.transform;
        }
    }

    private void Update()
    {
        if(moveType==MoveType.Normal)
        {
            NomalChase();
        }
        else if(moveType==MoveType.Zigzag)
        {
            ZigzagChase();
        }
    }

    /// <summary>
    /// プレイヤーを追いかける
    /// </summary>
    void NomalChase()
    {
        //プレイヤーが存在しないなら止める
        if (player == null) return;
        {
            //プレイヤー方向を計算
            Vector3 dir = player.position - transform.position;

            //上下移動をなくす
            dir.y = 0f;

            //長さを１にする
            dir.Normalize();

            //プレイヤー方向に移動
            transform.position += dir * moveSpeed * Time.deltaTime;

            //敵を進行方向に進める
            if(dir!=Vector3.zero)
            {
                transform.forward = dir;
            }
        }
    }
    void ZigzagChase()
    {
        if (player == null) return;

        Vector3 dir =player.position- transform.position;
        dir.y = 0f;
        dir.Normalize();

        Vector3 side = Vector3.Cross(dir, Vector3.up);

        float zigzag = Mathf.Sin(Time.time * zigzagSpeed) * zigzagAmount;

        Vector3 moveDir = dir + side * zigzag;

        moveDir .Normalize();

        transform.position += moveDir * moveSpeed * Time.deltaTime;

        if(moveDir!=Vector3.zero)
        {
            transform.forward = moveDir;
        }
    }
    /// <summary>
    /// ダメージ処理
    /// </summary>
    /// <param name="dmg"></param>
    public void TakeDamage(int dmg)
    {
        //HP減らす
        hp -= dmg;

        if (hp <= 0)

        {
            ScoreManager.instance.AddScore(scoreValue);
            Destroy(gameObject);

        }

    }
    /// <summary>
    /// プレイヤー当たり判定
    /// </summary>
    /// <param name="collision"></param>
    private void OnTriggerEnter(Collider other)
    {

        if (other.gameObject.CompareTag("Player"))
        {

            PlayerHP player = other.gameObject.GetComponent<PlayerHP>();

            if (player != null)
            {

                player.TakeDamage(damage);

            }
        }
    }
}
