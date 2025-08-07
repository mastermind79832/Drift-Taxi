using UnityEngine;

namespace Echo
{
    public class NPCManager : MonoSingletonGeneric<NPCManager>
	{
        [SerializeField] private PickandDropLocations[] m_Locations;

        public PickandDropLocations ActiveLocation;

		private void Start()
		{
            ActivateNextPickup();
		}

		public void ActivateNextPickup()
        {
            if (m_Locations.Length == 0)
            {
                Debug.LogWarning("No locations available to activate.");
                return;
            }
            SetNewPickupLocation(null);
		}


		public PickandDropLocations GetRandomLocation(PickandDropLocations currentLocation)
        {
            if (m_Locations.Length == 0)
            {
                Debug.LogWarning("No locations available.");
                return null;
            }
            if (m_Locations.Length == 1 && m_Locations[0] == currentLocation)
            {
                Debug.LogWarning("Only one location available, returning the same location.");
                return m_Locations[0];
			}

			PickandDropLocations newLocation;
            do
            {
                newLocation = m_Locations[Random.Range(0, m_Locations.Length)];
            } 
            while (newLocation == currentLocation);
            
            return newLocation;
		}

        public void SetNewPickupLocation(PickandDropLocations CurrentDropOffLocation)
        {
            if (m_Locations.Length == 0)
            {
                Debug.LogWarning("No locations available to set a new pickup location.");
                return;
            }
            // Find a new pickup location that is not the current drop-off location
            PickandDropLocations newPickupLocation;
            do
            {
                newPickupLocation = m_Locations[Random.Range(0, m_Locations.Length)];
            } 
            while (newPickupLocation == CurrentDropOffLocation);
            // Set the new pickup location
            newPickupLocation.SetPickupLocation();
            newPickupLocation.gameObject.SetActive(true);

            ActiveLocation = newPickupLocation;
			if (CurrentDropOffLocation != null)
				CurrentDropOffLocation.gameObject.SetActive(false);

		}
    }
}
