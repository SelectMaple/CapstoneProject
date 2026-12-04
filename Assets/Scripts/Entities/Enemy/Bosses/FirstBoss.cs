using UnityEngine;

namespace Veilya
{
    public class FirstBoss : Boss
    {
        enum FirstBossState
        {
            Idle,
            Attack,
            Return
            
        }

        [SerializeField] float idleDuration = 5f;
        [SerializeField] float attackSpeed = 8f;
        [SerializeField] float returnSpeed = 6f;
        [SerializeField] float stopDistance = 0.3f;
        [SerializeField] float maxAttackTime = 1.5f;

        Rigidbody2D firstBossRB;

        FirstBossState currentState = FirstBossState.Idle;

        Vector2 idleStart;
        Vector2 playerPosition;

        float timer = 0f;

        protected override void Start()
        {
            base.Start();

            firstBossRB = GetComponent<Rigidbody2D>();

            if (firstBossRB == null)
            {
                Debug.LogError("FirstBoss needs a Rigidbody");
                enabled = false;
                return;
            }

            idleStart = firstBossRB.position;

        }

        void FixedUpdate()
        {
            switch (currentState)
            {
                case FirstBossState.Idle:
                    Idle();
                    break;

                case FirstBossState.Attack:
                    Attack();
                    break;
                case FirstBossState.Return:
                    Return();
                    break;

            }
        }

        protected override void Update() { }
        

        void Idle()
        {
            timer += Time.fixedDeltaTime;

            if (timer >= idleDuration && target != null)
            {
                playerPosition = target.position;

                currentState = FirstBossState.Attack;
                timer = 0f;
                Debug.Log("BOSS IS ATTACKING!");
            }
        }

        void Attack()
        {
            timer += Time.fixedDeltaTime;

            Vector2 newPosition = Vector2.MoveTowards(firstBossRB.position, playerPosition, attackSpeed * Time.fixedDeltaTime);

            firstBossRB.MovePosition(newPosition);

            if (Vector2.Distance(newPosition, playerPosition) <= stopDistance || timer >= maxAttackTime)
            {
                currentState = FirstBossState.Return;
                timer = 0f;
                Debug.Log("Boss is returning");
            }
        }

        void Return()
        {
            Vector2 newPosition = Vector2.MoveTowards(firstBossRB.position, idleStart, returnSpeed * Time.fixedDeltaTime);

            firstBossRB.MovePosition(newPosition);

            if (Vector2.Distance(newPosition, idleStart) <= stopDistance)
            {
                firstBossRB.position = idleStart;

                currentState = FirstBossState.Idle;
                timer = 0f;

                Debug.Log("Boss has returned to idle");
            }
        }
    }
}
