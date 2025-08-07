using UnityEngine;

namespace Echo
{
    public enum PickandDropLocationType
    {
        Pickup,
        Dropoff
	}

    public class PickandDropLocations : MonoBehaviour
    {
        [SerializeField] private PickandDropLocationType m_LocationType = PickandDropLocationType.Pickup;
        private PickandDropLocations m_DropLocation;

        //set pickup location type
        public void SetPickupLocation()
        {
            m_LocationType = PickandDropLocationType.Pickup;
			m_DropLocation = NPCManager.Instance.GetRandomLocation(this);
            m_DropLocation.SetDropoffLocation();
		}

		public void SetDropoffLocation()
        {
			m_LocationType = PickandDropLocationType.Dropoff;
		}

		private void OnTriggerEnter2D(Collider2D collision)
		{
			if (collision.gameObject.TryGetComponent(out TopDownCarController car))
            {
                if (m_LocationType == PickandDropLocationType.Pickup)
                {
                    m_DropLocation.gameObject.SetActive(true);
                    NPCManager.Instance.ActiveLocation = m_DropLocation;
					// Handle pickup logic here
					Debug.Log("Player has reached the pickup location.");
                    gameObject.SetActive(false);
				}
				else if (m_LocationType == PickandDropLocationType.Dropoff)
                {
                    // Handle dropoff logic here
                    NPCManager.Instance.SetNewPickupLocation(this);
					Debug.Log("Player has reached the dropoff location.");
                }
			}
			
		}

	}
}
