using System;
using UnityEngine;
using UnityEngine.AI;

public class EnemyAI : MonoBehaviour
{
    NavMeshAgent _agent;
    Transform _playerLocation;
    Vector3 _home;
    [SerializeField] float _homeRadius;
    [SerializeField] float _attackDistance;

    public bool Frozen;

    bool aggro;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _agent = GetComponent<NavMeshAgent>();
        _playerLocation = GameObject.Find("Player").transform;
        _home = transform.position;
    }

    // Update is called once per frame
    void Update()
    {
        if (aggro)
        {
            MoveToPlayerAndAttack();
        }
        if(Vector3.Distance(transform.position, _playerLocation.position) <= _homeRadius)
        {
            Debug.Log("Player Located");
            aggro = true;
        }
        else
        {
            aggro = false;
            _agent.SetDestination(_home);
        }

        if(Frozen)
        {
            _agent.velocity = Vector3.zero;
        }
    }

    private void MoveToPlayerAndAttack()
    {
        _agent.SetDestination(_playerLocation.position);
        if (Vector3.Distance(transform.position, _playerLocation.position) <= _attackDistance)
        {

        }
    }
}
