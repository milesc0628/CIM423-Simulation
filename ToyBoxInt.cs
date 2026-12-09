using System;
using System.Collections.Generic;
using UnityEngine;

public class ToyBoxInt : MonoBehaviour
{
    [SerializeField] private GameObject bear;
    [SerializeField] private GameObject train;
    [SerializeField] private GameObject dog;
    [SerializeField] private GameObject wagon;
    [SerializeField] private GameObject truck;
    [SerializeField] private GameObject gameWonPopup;

    private enum ToyType
    {
        Bear,
        Train,
        Dog,
        Wagon,
        Truck
    }

    private readonly Dictionary<ToyType, HashSet<Collider>> overlappingColliders =
        new Dictionary<ToyType, HashSet<Collider>>();
    private bool gameWon;

    private void Awake()
    {
        if (bear == null || train == null || dog == null || wagon == null || truck == null)
        {
            Debug.LogError("Assign the bear, train, dog, wagon, and truck objects to ToyBoxInt.", this);
        }

        foreach (ToyType toyType in Enum.GetValues(typeof(ToyType)))
        {
            overlappingColliders.Add(toyType, new HashSet<Collider>());
        }

        if (gameWonPopup != null)
        {
            gameWonPopup.SetActive(false);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        UpdateToyOverlap(other, true);
    }

    private void OnTriggerExit(Collider other)
    {
        UpdateToyOverlap(other, false);
    }

    private void OnCollisionEnter(Collision collision)
    {
        UpdateToyOverlap(collision.collider, true);
    }

    private void OnCollisionExit(Collision collision)
    {
        UpdateToyOverlap(collision.collider, false);
    }

    private void UpdateToyOverlap(Collider toyCollider, bool isOverlapping)
    {
        if (!TryGetToyType(toyCollider, out ToyType toyType))
        {
            return;
        }

        if (isOverlapping)
        {
            overlappingColliders[toyType].Add(toyCollider);
        }
        else
        {
            overlappingColliders[toyType].Remove(toyCollider);
        }

        if (!gameWon && AllToysAreOverlapping())
        {
            gameWon = true;
            if (gameWonPopup == null)
            {
                Debug.LogError("Assign the Game Won popup to ToyBoxInt.", this);
                return;
            }

            gameWonPopup.SetActive(true);
        }
    }

    private bool AllToysAreOverlapping()
    {
        foreach (HashSet<Collider> colliders in overlappingColliders.Values)
        {
            if (colliders.Count == 0)
            {
                return false;
            }
        }

        return true;
    }

    private bool TryGetToyType(Collider toyCollider, out ToyType toyType)
    {
        if (ColliderBelongsTo(toyCollider, bear))
        {
            toyType = ToyType.Bear;
            return true;
        }
        if (ColliderBelongsTo(toyCollider, train))
        {
            toyType = ToyType.Train;
            return true;
        }
        if (ColliderBelongsTo(toyCollider, dog))
        {
            toyType = ToyType.Dog;
            return true;
        }
        if (ColliderBelongsTo(toyCollider, wagon))
        {
            toyType = ToyType.Wagon;
            return true;
        }
        if (ColliderBelongsTo(toyCollider, truck))
        {
            toyType = ToyType.Truck;
            return true;
        }

        toyType = default(ToyType);
        return false;
    }

    private static bool ColliderBelongsTo(Collider toyCollider, GameObject toy)
    {
        return toy != null &&
               (toyCollider.gameObject == toy || toyCollider.transform.IsChildOf(toy.transform));
    }
}
