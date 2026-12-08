using UnityEngine;
using System.Collections;
using System.Collections.Generic;

namespace Veilya
{
    public class ThirdBoss : Boss
    {
        enum ThirdBossState
        {
            IdleState,
            MoveState
        }

        [SerializeField] Transform[] movePosition;
        [SerializeField] float moveSpeed = 4f;
        [SerializeField] float stopDistance = 0.2f;
        [SerializeField] float idleTime = 2f;

        [SerializeField] Projectile projectilePrefab;
        [SerializeField] Transform[] shootPoints;
        [SerializeField] float attackInterval = 0.5f;
        [SerializeField] float attackTime = 3f;
        [SerializeField] float initialAttackInterval = 1f;

        Rigidbody2D bossRB;

        ThirdBossState currentState = ThirdBossState.MoveState;

        int positionIndex;
        float positionTimer;
        string targetTag = "Player";

        protected override void Start()
        {
            base.Start();

            bossRB = GetComponent<Rigidbody2D>();
            weapon = new Weapon();

            if (bossRB == null || movePosition == null ||  movePosition.Length == 0 || projectilePrefab == null || shootPoints == null || shootPoints.Length == 0)
            {
                enabled = false;
                return;
            }

            StartCoroutine(AttackLoop());
        }

        void FixedUpdate()
        {
            if (currentState == ThirdBossState.MoveState)
                MoveToPosition();
            else
                Idle();
        }

        void MoveToPosition()
        {
            Transform position = movePosition[positionIndex];

            Vector2 newPosition = Vector2.MoveTowards(bossRB.position, position.position, moveSpeed * Time.fixedDeltaTime);

            bossRB.MovePosition(newPosition);

            if (Vector2.Distance(newPosition, position.position) <= stopDistance)
            {
                bossRB.MovePosition(position.position);
                currentState = ThirdBossState.IdleState;
                positionTimer = 0f;
            }


        }

        void Idle()
        {
            positionTimer += Time.fixedDeltaTime;
            
            if (positionTimer >= idleTime)
            {
                positionIndex = (positionIndex + 1) % movePosition.Length;
                currentState = ThirdBossState.MoveState;
            }
        }

        public void SetMovePosition(Transform[] positions)
        {
            movePosition = positions;
        }

        IEnumerator AttackLoop()
        {
            yield return new WaitForSeconds(initialAttackInterval);

            while (true)
            {
                yield return StartCoroutine(ShootAttack());
                yield return new WaitForSeconds(attackTime);
            }
        }

        IEnumerator ShootAttack()
        {
            List<Transform> availableShootPoints = new List<Transform>(shootPoints);

            while (availableShootPoints.Count > 0)
            {
                int index = Random.Range (0, availableShootPoints.Count);

                Transform shootPoint = availableShootPoints[index];

                if (shootPoint != null && target != null)
                {
                    int direction = target.position.x < transform.position.x ? -1 : 1;
                    weapon.ShootProjectile(projectilePrefab, shootPoint, direction, targetTag);
                }

                availableShootPoints.RemoveAt(index);

                if (availableShootPoints.Count > 0)
                {
                    yield return new WaitForSeconds(attackInterval);
                }

            }
        }
    }
}
