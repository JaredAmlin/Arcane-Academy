using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ParticleCollision : MonoBehaviour
{
    [SerializeField] private ParticleSystem _impactParticleSystem; // Assign your second particle system here in the Inspector
    private List<ParticleCollisionEvent> collisionEvents = new List<ParticleCollisionEvent>();

    private ParticleSystem _ps;
    private int _collisionEvents;
    private Vector3 _spawnPosition;
    private Quaternion _rotation = Quaternion.Euler(-90f, 0f, 0f);

    private void Awake()
    {
        _ps = GetComponent<ParticleSystem>();
    }

    void OnParticleCollision(GameObject other)
    {
        //ParticleSystem ps = GetComponent<ParticleSystem>();
        _collisionEvents = _ps.GetCollisionEvents(other, collisionEvents);

        // Loop through all collision points
        int i = 0;
        while (i < _collisionEvents)
        {
            _spawnPosition = collisionEvents[i].intersection;

            // Move or instantiate the second particle system at the hit position
            if (_impactParticleSystem != null)
            {
                Instantiate(_impactParticleSystem, _spawnPosition, _rotation);
            }

            i++;
        }
    }
}
