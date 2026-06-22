using UnityEngine;

namespace Pickable
{
    public class PickableItem : MonoBehaviour
    {
        private enum ItemType
        {
            Heal,
            Attack,
        }
        
        [SerializeField] private PlayInterfaceSound playInterfaceSound;
        
        [SerializeField] private ItemType itemType;
        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Start()
        {

        }

        // Update is called once per frame
        void Update()
        {

        }

        private void OnTriggerEnter(Collider other)
        {
            if (other.gameObject.CompareTag("Player"))
            {
                switch (itemType)
                {
                    case ItemType.Heal:
                        GameManager.Instance.HealsAmount++;
                        break;
                    case ItemType.Attack:
                        break;
                }
                
                playInterfaceSound.PlayPickUp();
                Destroy(gameObject);
            }
        }
    }
}
